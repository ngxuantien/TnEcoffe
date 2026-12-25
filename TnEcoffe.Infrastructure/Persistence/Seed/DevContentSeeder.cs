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
        yield return Create(PageKind.Policy, "booking", "Đặt bàn và hủy bàn", "Cách giữ chỗ và đổi ý.", 1, """
            ## Đặt bàn
            Bạn gửi yêu cầu trên trang Đặt bàn. Bàn được chốt khi quán gọi điện xác nhận.

            ## Hủy hoặc đổi giờ
            Bạn tự hủy được ở trang Tra cứu đặt bàn trước giờ hẹn. Muốn đổi giờ, bạn hủy rồi đặt lại hoặc gọi cho quán.
            """);

        yield return Create(PageKind.Policy, "privacy", "Bảo mật thông tin", "Quán dùng thông tin của bạn vào việc gì.", 2, """
            ## Thông tin quán lưu
            - Họ tên và số điện thoại khi bạn đặt bàn.
            - Email khi bạn đăng ký nhận ưu đãi.

            ## Dùng để làm gì
            Quán dùng để giữ bàn và liên hệ với bạn. Quán không bán thông tin này cho bên khác.

            ## Yêu cầu xóa thông tin
            Bạn gọi điện hoặc nhắn Zalo cho quán để yêu cầu xóa thông tin.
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
