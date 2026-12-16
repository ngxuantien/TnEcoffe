using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TnEcoffe.Domain.Entities.Booking;
using TnEcoffe.Domain.Entities.Content;
using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Infrastructure.Persistence.Seed;

public static class DevContentSeeder
{
    public static async Task SeedDevContentAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await db.Set<FloorArea>().AnyAsync(ct))
        {
            db.AddRange(
                new FloorArea("Tầng trệt", "Gần quầy pha, rộn ràng", 30, 1),
                new FloorArea("Tầng 2", "Yên tĩnh, có ổ cắm", 24, 2),
                new FloorArea("Ban công", "Ngoài trời, thoáng gió", 12, 3));
        }

        if (!await db.Set<Page>().AnyAsync(ct))
            db.AddRange(BuildPages());

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<Page> BuildPages()
    {
        yield return Create(PageKind.About, "about", "Câu chuyện của quán",
            "Một góc cà phê phin để ngồi lâu, làm việc, hoặc chỉ để nghỉ một chút.", 1, """
            ## Vì sao là cà phê phin
            Một ly cà phê ngon không cần vội. Mỗi phin được pha riêng khi khách gọi, đủ chậm để hạt nở hết, đủ nóng để giữ vị đắng thật của cà phê Việt.

            ## Hạt cà phê
            Quán dùng hạt rang vừa, không tẩm hương liệu, giữ vị đắng và hậu ngọt tự nhiên. Bạn có thể mua hạt rang, cà phê bột và phin tại trang Cửa hàng.

            ## Không gian
            Có chỗ rộn ràng để gặp bạn bè và góc yên tĩnh để làm việc. Bạn đặt bàn trước để tới nơi là có chỗ.
            """);

        yield return Create(PageKind.Policy, "pickup", "Nhận hàng tại quán", "Cách đặt trước và ghé lấy.", 1, """
            ## Đặt và nhận hàng
            Hiện quán nhận đơn lấy tại quán, chưa giao tận nơi.

            - Chọn "Lấy ngay" khi quán đang mở cửa, hoặc chọn ngày giờ trong 7 ngày tới.
            - Đồ uống được pha sát giờ bạn hẹn để giữ vị ngon.
            - Khi tới quán, bạn đọc mã đơn hoặc số điện thoại đã đặt.

            ## Kiểm tra khi nhận
            Bạn kiểm tra món, size và số lượng ngay tại quầy. Nếu có sai sót, quán làm lại hoặc đổi ngay.
            """);

        yield return Create(PageKind.Policy, "returns", "Đổi trả và hủy đơn", "Khi nào được hủy, đổi hoặc trả.", 2, """
            ## Hủy đơn
            Bạn tự hủy được ở trang Tra cứu khi quán chưa xác nhận đơn. Sau khi quán đã xác nhận, vui lòng gọi điện cho quán.

            ## Đồ uống
            Nếu đồ uống sai món hoặc có vấn đề về chất lượng, bạn báo ngay tại quầy để quán làm lại.

            ## Sản phẩm đóng gói
            Quán đổi sản phẩm bị lỗi hoặc giao nhầm khi bao bì còn nguyên và bạn còn mã đơn.
            """);

        yield return Create(PageKind.Policy, "payment", "Thanh toán", "Các cách trả tiền hiện có.", 3, """
            ## Trả tiền tại quán
            Hiện quán nhận thanh toán khi bạn tới lấy hàng. Trang web không yêu cầu thẻ hay chuyển khoản trước.

            ## Giá
            Tổng tiền trên đơn là giá tại thời điểm bạn đặt. Quán đổi giá sau đó thì đơn của bạn không bị ảnh hưởng.
            """);

        yield return Create(PageKind.Policy, "privacy", "Bảo mật thông tin", "Quán dùng thông tin của bạn vào việc gì.", 4, """
            ## Thông tin quán lưu
            - Họ tên và số điện thoại khi bạn đặt hàng, đặt bàn hoặc gửi lời nhắn.
            - Email khi bạn đăng ký nhận ưu đãi hoặc điền trong lời nhắn.

            ## Dùng để làm gì
            Quán dùng để xác nhận đơn, giữ bàn và trả lời bạn. Quán không bán thông tin này cho bên khác.

            ## Giỏ hàng
            Giỏ hàng được lưu trên trình duyệt của bạn, không cần tài khoản.

            ## Yêu cầu xóa thông tin
            Bạn gửi lời nhắn ở trang Giới thiệu hoặc gọi cho quán để yêu cầu xóa thông tin.
            """);
    }

    private static Page Create(PageKind kind, string slug, string title, string summary, int sortOrder, string content)
    {
        var text = content.ReplaceLineEndings("\n");
        var page = new Page(kind, slug, title, text);
        page.Update(slug, title, summary, text, sortOrder, isPublished: true);
        return page;
    }
}
