# Trung Nguyên E-Coffee Gia Viên

Dự án cá nhân để **học lập trình**: web giới thiệu quán cà phê, trang quản trị và bán hàng F&B tại quán.
Trả lời bằng **tiếng Việt**. Cập nhật lần cuối: 23/12/2026, vừa xong Bước 1.

## Cấu trúc

| Thư mục | Là gì | Cổng | Repo riêng |
|---|---|---|---|
| `TN-ECOFFE/` | API .NET 10, Clean Architecture, PostgreSQL | 5230 | github.com/ngxuantien/TnEcoffe |
| `FE/TN-ECOFFE-WEB/` | Web khách, Angular 21, SSR | 4200 | github.com/ngxuantien/TN-ECOFFE-WEB |
| `FE/TN-ECOFFE-ADMIN/` | Quản trị và bán hàng, Angular 21, không SSR, zoneless | 4300 | github.com/ngxuantien/TN-ECOFFE-ADMIN |

File này nằm trong repo `TnEcoffe`. Thư mục gốc chứa ba dự án không phải repo git, ở đó chỉ có một `CLAUDE.md` trỏ tới file này. Mỗi bước làm trên nhánh `feature/...` tách từ `develop`.

Chạy: `dotnet run --project TnEcoffe.Api` (trong `TN-ECOFFE`), `npm start` (trong từng FE).

## Cài trên máy mới

Cần có: Git, .NET SDK 10, Node 24, PostgreSQL 17.

1. Tải ba dự án về đúng cấu trúc, chạy trong thư mục gốc mới (ví dụ `trung-nguyen-e-coffe`):

```powershell
git clone -b feature/staff https://github.com/ngxuantien/TnEcoffe.git TN-ECOFFE
git clone -b develop https://github.com/ngxuantien/TN-ECOFFE-WEB.git FE/TN-ECOFFE-WEB
git clone -b feature/staff https://github.com/ngxuantien/TN-ECOFFE-ADMIN.git FE/TN-ECOFFE-ADMIN
Set-Content CLAUDE.md '@TN-ECOFFE/CLAUDE.md'
```

Phải chỉ rõ nhánh vì `master` là nhánh mặc định nhưng đã cũ. Khi `feature/staff` đã gộp thì đổi thành `develop`. Repo ADMIN chưa có nhánh `develop` trên GitHub, cần tạo từ `feature/staff`.

2. Trong `TN-ECOFFE`, tạo khóa JWT mới và khai báo DB (sửa cổng, mật khẩu theo máy):

```powershell
$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
dotnet user-secrets set "Jwt:SigningKey" ([Convert]::ToBase64String($b)) --project TnEcoffe.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=tn_ecoffe;Username=postgres;Password=MAT_KHAU" --project TnEcoffe.Api
```

3. Tạo DB rồi chạy API. Dữ liệu mẫu tự thêm vào khi DB trống:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project TnEcoffe.Infrastructure --startup-project TnEcoffe.Api
dotnet run --project TnEcoffe.Api
```

4. Trong từng thư mục FE: `npm install` rồi `npm start`.
5. Mở `http://localhost:4300`, nhập mã cài đặt trong log API để tạo tài khoản chủ quán.

## Quy tắc bắt buộc

- **Không tự chạy migration vào DB thật.** Tạo file migration, thử trên DB riêng, rồi đưa lệnh cho chủ dự án tự chạy. Nhắc áp migration trước khi chạy API.
- **Không commit mật khẩu, khóa.** Khóa JWT nằm trong User Secrets.
- **Không tự xóa file** chủ dự án tạo; báo để họ tự xóa.
- Chỉ commit, push khi được yêu cầu. Không tắt tiến trình ở cổng 4200, 4300, 5230 của họ.
- Code **không viết comment**.
- Component Angular luôn tách `.ts` và `.html`, không viết template trong ts, kể cả component nhỏ.
- Code ngắn, đúng chuẩn, không thêm thứ chưa cần dùng.

## Cách làm việc

Làm **từng bước một**, theo thứ tự BE rồi FE. Xem lời nhắn để biết ai viết code:

- "đưa code", "cho phần X": in code ra chat để chủ dự án tự gõ, chia phần nhỏ, phần nào cũng build được.
- "làm luôn", "thêm vào": viết thẳng vào dự án, không in lại code ra chat.

Mỗi bước cần có:
1. Chốt nghiệp vụ bằng vài gạch đầu dòng trước khi viết.
2. Build, chạy thử API và giao diện trên DB riêng, gồm cả trường hợp lỗi và màn hình điện thoại 375px.
3. Chỉ ra 2-3 file cốt lõi nên đọc, giải thích **vì sao** làm vậy, và hỏi 3 câu kiểu "bỏ dòng này thì hỏng gì?".
4. Cập nhật mục Tiến độ trong file này.

Để tiết kiệm lượt dùng: chỉ đọc file liên quan tới bước đang làm, dùng file mẫu bên dưới thay vì đọc cả dự án.

## Tiến độ

- [x] **Bước 1. Đăng nhập, phân quyền, nhân viên.** BE và ADMIN đã push nhánh `feature/staff`, kiểm tra xem đã gộp vào `develop` chưa.
- [ ] **Bước 2. Quản lý đặt bàn** (làm tiếp từ đây)
- [ ] Bước 3. Thực đơn
- [ ] Bước 4. Khu vực và bàn
- [ ] Bước 5. Gọi món
- [ ] Bước 6. Ca, thanh toán, in phiếu
- [ ] Bước 7. Màn pha chế
- [ ] Bước 8. Báo cáo

Hết Bước 3 là quản trị dùng được cho web giới thiệu. Hết Bước 6 là bán trọn được một đơn.

## Đã chốt

- Web khách **chỉ giới thiệu**, có đặt bàn và tra cứu bằng số điện thoại. Không giỏ hàng, không đặt món online, không giao hàng.
- Không topping. Gọi món chỉ có size, ghi chú, số lượng.
- 2 vai trò: chủ quán (`owner`), nhân viên (`staff`). Không mở rộng thành SaaS.
- Người đầu tiên thành chủ quán bằng mã cài đặt in trong log API. Chủ quán tạo nhân viên, máy chủ sinh mật khẩu tạm, bắt đổi khi đăng nhập lần đầu.
- Một tài khoản đăng nhập được nhiều máy cùng lúc.

Đề xuất, **chưa được xác nhận, hỏi lại khi làm tới**:
- Nhân viên được xử lý đặt bàn và bán hàng; chỉ chủ quán sửa thực đơn, giá, xem doanh thu.
- Uống xong mới trả tiền; bán tại bàn và mang đi.
- Tiền mặt và chuyển khoản QR, nhân viên tự xác nhận đã nhận tiền.
- Hủy đơn phải ghi lý do.

## Quy ước BE

Domain (luật nghiệp vụ) → Application (service, DTO, validator) → Infrastructure (EF, bảo mật) → Api (controller).

- Luật nghiệp vụ đặt trong entity và ném `DomainException`. Service ném `NotFoundException`, `ConflictException`, `ForbiddenException`, `BadRequestException` kèm `ErrorCodes`. `ExceptionMiddleware` đổi ra mã HTTP.
- Mọi API trả `BaseResponse<T>`: `success`, `data`, `message`, `errorCode`, `errors`. Enum ra dạng `snake_case`.
- Kiểm tra dữ liệu bằng FluentValidation, `ValidationFilter` tự chạy.
- `IRepository` để ghi, `IReadRepository` để đọc. Lưu bằng `IUnitOfWork`; nhiều việc phải cùng thành công thì dùng `ExecuteInTransactionAsync`.
- Danh sách dài dùng `PagedRequest` và `ToPagedResultAsync`.
- Tiền là `long`, đơn vị đồng. Giờ lưu UTC, đổi giờ Việt Nam bằng `VietnamTime`; lấy giờ hiện tại từ `TimeProvider`.
- Hai người sửa cùng lúc: cột `Version` (xmin) làm lệnh lưu sau báo `ConflictException`.
- API quản trị nằm ở `/api/admin/...`, gắn `[Authorize(Policy = ...)]`. Mới có `Policies.Owner`; Bước 2 cần thêm `Policies.Staff` (cả hai vai trò, vẫn chặn người còn dùng mật khẩu tạm).

Mẫu để làm theo: `StaffController`, `StaffService`, `StaffDtos`, `StaffValidators`.

## Quy ước FE quản trị

- `core/` (api, auth, http), `layouts/`, `shared/` (components, pipes, validators), `features/<tên>/` gồm `data-access/` (models, api) và mỗi trang hoặc hộp thoại một thư mục, không có cấp `pages/`.
- Alias: `@core`, `@shared`, `@layouts`, `@features`, `@env`.
- Signals, `rxResource` để tải dữ liệu, reactive forms `nonNullable`, OnPush, `input()` và `output()`.
- Trang gọi API, component con chỉ nhận dữ liệu và phát sự kiện.
- Có sẵn: `app-field`, `app-password-input`, `app-form-error`, `app-dialog`, `app-confirm-dialog`, `app-logo`, pipe `initials`, hàm `getErrorMessage`.
- Tiện ích CSS trong `styles.css`: `btn btn-dark btn-outline form-input card badge avatar nav-item`. Màu lấy từ `@theme`, không viết mã màu mới.
- Icon: `@lucide/angular`, import từng icon, dùng `<svg lucideMenu size="18"></svg>`.
- Trang mới: thêm route con trong khối `path: ''` của `app.routes.ts` và mục menu trong `admin-layout.html`.

Mẫu để làm theo: `features/staff/`.

Thiết kế gốc: https://claude.ai/artifact/Bj1Wok2k6Ss5DQwzU4HZay (tài khoản khác có thể không mở được). Bố cục theo đó, màu đổi theo `@theme`.

## Bảo mật đăng nhập (đừng làm hỏng)

- Access token 15 phút, chỉ giữ trong bộ nhớ FE. Refresh token trong cookie HttpOnly `tn_admin_rt`, lưu dạng băm, xoay vòng, có 30 giây ân hạn cho nhiều tab.
- `SecurityStamp` kiểm tra ở mỗi request. Khóa hay cấp lại mật khẩu phải thu hồi cả refresh token.
- FE chặn trang chỉ để tiện dùng, **BE luôn phải tự kiểm tra quyền**.
- Không trả mật khẩu băm, giá vốn hay thông tin khách ra API công khai.

## Kế hoạch từng bước

### Bước 2. Quản lý đặt bàn
Có sẵn: `Reservation`, `FloorArea`, `ReservationService` (phía khách), trạng thái `Pending, Confirmed, Seated, Completed, Cancelled, NoShow`.

- Danh sách phân trang, lọc theo ngày, trạng thái, số điện thoại; lượt chờ xác nhận nổi lên trước.
- Chuyển trạng thái, viết thành hàm trong `Reservation`:
  - `Pending` → `Confirmed`, `Cancelled`
  - `Confirmed` → `Seated`, `Cancelled`, `NoShow` (chỉ khi đã qua giờ hẹn)
  - `Seated` → `Completed`
  - Mọi hướng khác báo lỗi.
- Quán hủy phải ghi lý do (thêm cột, cần migration).
- Nhân viên tự thêm lượt đặt khi khách gọi điện, vẫn kiểm tra sức chứa.
- Báo ngay khi có khách đặt: SignalR, hub chỉ cho người đã đăng nhập, gửi **sau khi** lưu DB thành công. Mất kết nối thì tự nối lại và tải lại danh sách.
- Tách service quản trị riêng, không sửa service phía khách.
- Cần thử: hai nhân viên bấm cùng lúc, nhân viên xác nhận đúng lúc khách hủy.
- Học được: máy trạng thái, phân trang, SignalR.

### Bước 3. Thực đơn
Có sẵn: `Category`, `Product`, `ProductVariant` (size), `ProductImage`. Ảnh hiện mới là link Cloudinary có sẵn, chưa có phần tải lên.

- Danh mục: thêm, sửa, ẩn, sắp thứ tự. Danh mục còn món thì không xóa được.
- Món: thêm, sửa, ẩn; nhiều size, mỗi size một giá; đúng một size mặc định; slug không trùng.
- Nút "Tạm hết" nhân viên cũng bấm được. Chọn món nổi bật cho trang chủ.
- Tải ảnh lên Cloudinary qua BE, giới hạn loại và dung lượng, khóa để trong User Secrets.
- Học được: form lồng nhau (`FormArray`), tải file, xóa mềm.

### Bước 4. Khu vực và bàn
- Thêm entity `DiningTable`: tên, số chỗ, thuộc một `FloorArea`, đang dùng hay không.
- Quản lý khu vực và bàn, sơ đồ bàn theo khu vực. Gán bàn khi khách đặt chỗ đến.
- Bàn đang có đơn mở thì không xóa, không ẩn được.
- Học được: quan hệ bảng, ràng buộc trong DB.

### Bước 5. Gọi món
Bảng `sales.orders` cũ làm cho đặt online (bắt buộc tên và số điện thoại, trạng thái khác). Cần sửa bằng migration; xem DB có đơn cũ không trước khi sửa.

- Đơn mới: `Open`, `Paid`, `Voided`; loại tại bàn hoặc mang đi; tên khách không bắt buộc.
- Mỗi bàn chỉ có **một đơn mở**, chặn bằng unique index có điều kiện trong DB.
- Giá lấy từ DB, không tin giá FE gửi lên. Lưu lại tên và giá món lúc gọi, sau này đổi giá không ảnh hưởng đơn cũ.
- Gọi thêm, sửa số lượng, bỏ món, chuyển bàn, hủy đơn có lý do.
- Hàng đóng gói thì trừ tồn kho, hủy thì cộng lại.
- Màn bán hàng cho máy tính bảng: nút to, ít bước.
- Học được: transaction, tranh chấp dữ liệu.

### Bước 6. Ca, thanh toán, in phiếu
- Entity `Shift` (tiền đầu ca, tiền đếm cuối ca, chênh lệch) và `Payment` (tiền mặt, chuyển khoản).
- Cả quán một ca mở tại một thời điểm. Chưa mở ca thì không thu tiền được. Còn đơn mở thì không chốt ca.
- Chống thu hai lần: khóa đơn khi thu, unique trong DB, FE gửi kèm mã chống trùng.
- QR chuyển khoản theo số tiền đơn; tiền thừa tính ở BE.
- In phiếu 80mm từ trình duyệt. Đây **không phải hóa đơn điện tử**.
- Học được: xử lý tiền, idempotency.

### Bước 7. Màn pha chế
- Mỗi món trong đơn có trạng thái chờ, đang làm, xong. Dùng lại SignalR của Bước 2.
- Hủy món đang làm phải báo sang pha chế.

### Bước 8. Báo cáo
- Doanh thu theo ngày, theo cách thanh toán, món bán chạy, giờ đông khách. Chỉ tính đơn `Paid`, chia ngày theo giờ Việt Nam. Chỉ chủ quán xem.

## Việc còn treo

- Chủ quán quên mật khẩu chưa có cách lấy lại: cần một lệnh khôi phục chạy trên máy chủ.
- Chuỗi kết nối DB trong `appsettings.json`: bỏ mật khẩu ra, chỉ để trong User Secrets.
- Cấu hình production (địa chỉ API, CORS, HTTPS) chưa có, chưa đưa lên mạng.
- Chưa có project unit test.

## Câu mở đầu cho phiên mới

> Đọc CLAUDE.md. Làm Bước 2, phần BE trước. Chốt nghiệp vụ với tôi rồi mới viết code.

Mỗi bước nên mở một phiên chat mới để đỡ tốn lượt dùng.
