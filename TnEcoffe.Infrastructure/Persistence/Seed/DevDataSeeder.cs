using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Infrastructure.Persistence.Seed;

/// <summary>
/// Dữ liệu mẫu cho môi trường dev (giá chỉ để thử giao diện).
/// Chỉ chạy khi DB chưa có danh mục nào; tạo qua method của entity nên vẫn đi qua kiểm tra nghiệp vụ.
/// </summary>
public static class DevDataSeeder
{
    public static async Task SeedDevDataAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Set<Category>().IgnoreQueryFilters().AnyAsync(ct))
            return;

        var coffee = new Category(ProductKind.Drink, "Cà phê", "ca-phe", null, 1);
        var tea = new Category(ProductKind.Drink, "Trà", "tra", null, 2);
        var blended = new Category(ProductKind.Drink, "Đá xay", "da-xay", null, 3);
        var cake = new Category(ProductKind.Drink, "Bánh", "banh", null, 4);
        var beans = new Category(ProductKind.Retail, "Cà phê đóng gói", "ca-phe-dong-goi", null, 1);
        var tools = new Category(ProductKind.Retail, "Dụng cụ pha", "dung-cu-pha", null, 2);

        db.AddRange(coffee, tea, blended, cake, beans, tools);

        var products = new List<Product>();

        void Drink(Category c, string name, string slug, string sku, string desc,
            long medium, long? large = null, int? featuredOrder = null)
        {
            var p = new Product(c, name, slug, sku, desc);
            p.AddVariant("M", "Vừa", medium, isDefault: true);
            if (large is not null)
                p.AddVariant("L", "Lớn", large.Value, isDefault: false);
            if (featuredOrder is not null)
                p.SetFeatured(true, featuredOrder);
            products.Add(p);
        }

        void Food(Category c, string name, string slug, string sku, string desc, long price)
        {
            var p = new Product(c, name, slug, sku, desc);
            p.AddVariant("STD", "Phần", price, isDefault: true);
            products.Add(p);
        }

        Drink(coffee, "Cà phê phin đen", "ca-phe-phin-den", "CF-DEN", "Phin truyền thống, đậm vị, hậu ngọt nhẹ.", 29000, 35000, 1);
        Drink(coffee, "Bạc xỉu", "bac-xiu", "CF-BACXIU", "Nhiều sữa, ít cà phê, dịu và béo.", 35000, 41000, 2);
        Drink(coffee, "Cà phê muối", "ca-phe-muoi", "CF-MUOI", "Lớp kem muối mằn mặn phủ trên nền phin.", 39000, 45000);
        Drink(tea, "Trà đào cam sả", "tra-dao-cam-sa", "TEA-DAO", "Trà đen ủ lạnh, đào miếng, thơm sả.", 39000, 45000, 3);
        Drink(tea, "Trà sen vàng", "tra-sen-vang", "TEA-SEN", "Trà ô long, hạt sen, lớp kem sữa.", 45000);
        Drink(blended, "Cà phê đá xay", "ca-phe-da-xay", "BL-CAPHE", "Phin xay cùng đá, kem tươi, bột cacao.", 45000, 52000, 4);
        Drink(blended, "Matcha đá xay", "matcha-da-xay", "BL-MATCHA", "Matcha, sữa tươi, thạch trân châu.", 49000);
        Food(cake, "Bánh flan caramel", "banh-flan-caramel", "CK-FLAN", "Flan hấp mềm, caramel đắng nhẹ.", 25000);
        Food(cake, "Croissant bơ", "croissant-bo", "CK-CROISSANT", "Nướng mỗi sáng, ăn kèm cà phê đen.", 32000);

        var roasted = new Product(beans, "Cà phê hạt rang mộc", "ca-phe-hat-rang-moc", "RT-HAT", "Rang vừa, không tẩm hương liệu.");
        roasted.AddVariant("250G", "250g", 95000, true, initialStock: 40, weightGrams: 250);
        roasted.AddVariant("500G", "500g", 180000, false, initialStock: 30, weightGrams: 500);
        roasted.AddVariant("1KG", "1kg", 340000, false, initialStock: 10, weightGrams: 1000);
        roasted.SetFeatured(true, 1);

        var ground = new Product(beans, "Cà phê bột pha phin", "ca-phe-bot-pha-phin", "RT-BOT", "Xay sẵn độ mịn hợp với phin.");
        ground.AddVariant("500G", "500g", 160000, true, initialStock: 25, weightGrams: 500);
        ground.SetFeatured(true, 2);

        var filter = new Product(tools, "Phin nhôm", "phin-nhom", "RT-PHIN", "Phin nhôm truyền thống.");
        filter.AddVariant("STD", "Size 2–4 ly", 65000, true, initialStock: 20, weightGrams: 150);
        filter.SetFeatured(true, 3);

        var gift = new Product(beans, "Hộp quà cà phê", "hop-qua-ca-phe", "RT-QUA", "Ba gói 250g trong hộp giấy kraft.");
        gift.AddVariant("STD", "3 gói 250g", 290000, true, initialStock: 15, weightGrams: 800);
        gift.SetFeatured(true, 4);

        products.AddRange([roasted, ground, filter, gift]);

        db.AddRange(products);
        await db.SaveChangesAsync(ct);
    }
}
