using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Cart;
using TnEcoffe.Application.Dtos.Common;
using TnEcoffe.Application.Dtos.Sales;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Entities.Sales;

namespace TnEcoffe.Application.Services;

internal sealed class OrderService(
    ICartService cart,
    ISettingsService settings,
    IRepository<Product> products,
    IRepository<Order> orders,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IOrderService
{
    private const string CodePrefix = "TN";
    private const int MaxDaysAhead = 7;
    private const int PrepareMinutes = 15;
    private const int LastPickupBeforeClose = 30;

    public async Task<PickupSlotsDto> GetPickupSlotsAsync(DateOnly? date, CancellationToken ct = default)
    {
        var now = VietnamTime.Now(clock);
        var today = DateOnly.FromDateTime(now);
        var day = date ?? today;

        if (day < today || day > today.AddDays(MaxDaysAhead))
            return new PickupSlotsDto(day, false, []);

        var hours = await settings.GetDayHoursAsync(day, ct);
        if (hours is null)
            return new PickupSlotsDto(day, false, []);

        var slots = TimeSlots.Build(hours.Open, hours.Close, LastPickupBeforeClose, day, now.AddMinutes(PrepareMinutes));
        var canPickupNow = day == today
            && now >= day.ToDateTime(hours.Open)
            && now.AddMinutes(PrepareMinutes) <= day.ToDateTime(hours.Close);

        return new PickupSlotsDto(day, canPickupNow, slots.Select(s => s.ToString("HH:mm")).ToList());
    }

    public Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
        => unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var pickupAt = await ResolvePickupAsync(request, token);
            await EnsureAvailableAsync(request, token);

            var variantIds = request.Items.Select(i => i.VariantId).Distinct().ToList();
            var found = await products.Query()
                .Include(p => p.Variants)
                .Where(p => p.Variants.Any(v => variantIds.Contains(v.Id)))
                .ToListAsync(token);

            var lookup = found
                .SelectMany(p => p.Variants, (product, variant) => (product, variant))
                .ToDictionary(x => x.variant.Id);

            var order = new Order(
                await CreateCodeAsync(token), request.CustomerName, PhoneNumber.Normalize(request.Phone), request.Note, pickupAt);

            foreach (var item in request.Items)
            {
                var (product, variant) = lookup[item.VariantId];
                variant.DecreaseStock(item.Quantity);
                order.AddItem(product.Id, variant.Id, product.Name, variant.Name, variant.Price, item.Quantity, item.Note);
            }

            await orders.AddAsync(order, token);
            await unitOfWork.SaveChangesAsync(token);

            return ToDto(order);
        }, ct);

    public async Task<OrderDto> LookupAsync(LookupRequest request, CancellationToken ct = default)
        => ToDto(await FindAsync(request, ct));

    public Task<OrderDto> CancelAsync(LookupRequest request, CancellationToken ct = default)
        => unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var order = await FindAsync(request, token);
            order.CancelByCustomer();

            var quantities = order.Items.GroupBy(i => i.VariantId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
            var variantIds = quantities.Keys.ToList();
            var found = await products.Query()
                .Include(p => p.Variants)
                .Where(p => p.Variants.Any(v => variantIds.Contains(v.Id)))
                .ToListAsync(token);

            foreach (var variant in found.SelectMany(p => p.Variants).Where(v => quantities.ContainsKey(v.Id)))
                variant.IncreaseStock(quantities[variant.Id]);

            await unitOfWork.SaveChangesAsync(token);

            return ToDto(order);
        }, ct);

    private async Task<DateTime?> ResolvePickupAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var slots = await GetPickupSlotsAsync(request.PickupDate, ct);

        if (request.PickupDate is null)
        {
            return slots.CanPickupNow
                ? null
                : throw new BadRequestException(
                    "Quán đang đóng cửa, vui lòng chọn giờ lấy khác.", ErrorCodes.Order.PickupTimeInvalid);
        }

        if (!slots.Slots.Contains(request.PickupTime!))
            throw new BadRequestException(
                "Giờ lấy này không còn nhận, vui lòng chọn giờ khác.", ErrorCodes.Order.PickupTimeInvalid);

        VietnamTime.TryParseTime(request.PickupTime, out var time);
        return VietnamTime.ToUtc(request.PickupDate.Value, time);
    }

    private async Task EnsureAvailableAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var quote = await cart.QuoteAsync(
            new CartQuoteRequest(request.Items.Select(i => new CartItemRequest(i.VariantId, i.Quantity)).ToList()), ct);

        if (quote.Lines.Any(l => l.Status != CartLineStatus.Available))
            throw new ConflictException(
                "Có món vừa hết hoặc ngừng bán. Vui lòng kiểm tra lại giỏ hàng.", ErrorCodes.Order.ItemUnavailable);

        if (quote.Subtotal != request.ExpectedTotal)
            throw new ConflictException(
                "Giá vừa thay đổi. Vui lòng kiểm tra lại tổng tiền.", ErrorCodes.Order.PriceChanged);
    }

    private async Task<string> CreateCodeAsync(CancellationToken ct)
    {
        while (true)
        {
            var code = PublicCode.Create(CodePrefix);
            if (!await orders.Query().AnyAsync(o => o.Code == code, ct))
                return code;
        }
    }

    private async Task<Order> FindAsync(LookupRequest request, CancellationToken ct)
    {
        var code = PublicCode.Normalize(request.Code);
        var phone = PhoneNumber.Normalize(request.Phone);

        return await orders.Query().Include(o => o.Items).FirstOrDefaultAsync(o => o.Code == code && o.Phone == phone, ct)
            ?? throw new NotFoundException("Không tìm thấy đơn. Bạn kiểm tra lại mã và số điện thoại nhé.");
    }

    private static OrderDto ToDto(Order order) => new(
        order.Code,
        order.Status,
        order.CustomerName,
        order.Phone,
        order.Note,
        order.PickupAt,
        order.CreatedAt,
        order.Total,
        order.CanCustomerCancel,
        order.Items
            .OrderBy(i => i.SortOrder)
            .Select(i => new OrderItemDto(i.ProductName, i.VariantName, i.UnitPrice, i.Quantity, i.LineTotal, i.Note))
            .ToList());
}
