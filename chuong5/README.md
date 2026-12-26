# Chương 5 — Authentication và Security: JWT + QR Check-in (EduHub)

Ứng dụng EduHub xây dựng theo kiến trúc 4 lớp (`EduHub.Domain`, `EduHub.Application`, `EduHub.Infrastructure`, `EduHub.API`) cùng bộ kiểm thử `EduHub.Tests`, tập trung vào xác thực, phân quyền và điểm danh bằng mã QR có chữ ký HMAC.

## Chạy thử

```bash
cd chuong5
docker compose up -d postgres            # PostgreSQL 16, DB "eduhub"
dotnet build
dotnet user-secrets set "JwtSettings:Secret" "chuoi-ngau-nhien-it-nhat-32-ky-tu-abcdef" --project EduHub.API
dotnet test                              # 22 unit test
dotnet run --project EduHub.API          # mở http://localhost:5050/swagger
```

Có thể thay `user-secrets` bằng biến môi trường `JwtSettings__Secret` (xem `.env.example`). Không commit secret thật.

## Tài khoản mẫu

Lần chạy đầu API tự tạo bảng và seed dữ liệu mẫu:

- **Admin:** `admin@eduhub.local` / `Admin@123` (vai trò `Admin`)
- **Member:** `member@eduhub.local` / `Member@123` (vai trò `Member`)
- **Organizer:** `organizer@eduhub.local` / `Organizer@123` (vai trò `Member` + claim `permission = qr.issue`)

## Endpoint chính

| Method | URL | Quyền |
|---|---|---|
| `POST` | `/api/auth/register` | Công khai (Identity kiểm tra độ mạnh mật khẩu & trùng email) |
| `POST` | `/api/auth/login` | Công khai → `{ accessToken, refreshToken, expiresIn, tokenType }` |
| `POST` | `/api/auth/refresh` | Công khai → xoay vòng refresh token, trả cặp token mới |
| `POST` | `/api/auth/logout` | Thu hồi refresh token (`204`) |
| `GET` | `/api/auth/me` | Đăng nhập — trả các claim trong access token |
| `GET` | `/api/clubs`, `/api/events` | Đăng nhập (`401` nếu thiếu token) |
| `POST` / `DELETE` | `/api/clubs`, `DELETE /api/events/{id}` | Policy `AdminOnly` (`403` nếu là Member) |
| `POST` | `/api/events/{id}/register` | Đăng nhập |
| `POST` | `/api/events/{id}/generate-qr` | Policy `CanIssueQr` (Admin hoặc claim `qr.issue`) — QR hạn 15 phút |
| `POST` | `/api/events/{id}/checkin` | Đăng nhập — `400` QR sai/hết hạn/sai sự kiện, `403` chưa đăng ký, `409` trùng |

## Nội dung chính đã triển khai

- **Argon2id** (`64 MB`, `4` vòng lặp, `2` luồng, salt `16` byte, so sánh hằng thời gian `CryptographicOperations.FixedTimeEquals`) và tích hợp vào ASP.NET Core Identity qua `IdentityArgon2Hasher`.
- **JWT access token + refresh token rotation** (DB chỉ lưu SHA-256 của refresh token; phát hiện dùng lại token đã thu hồi thì thu hồi toàn bộ phiên của người dùng).
- **ASP.NET Core Identity, role, claim và Policy** (`AdminOnly`, `CanIssueQr`, `MapInboundClaims = false`, `RoleClaimType = "role"`).
- **QR check-in HMAC-SHA256** (hạn 15 phút, kiểm tra chữ ký trước khi đọc payload, kiểm tra đúng sự kiện, đã đăng ký và chống check-in trùng).
- **Bảo mật HTTP**: CORS giới hạn origin (`Cors:AllowedOrigins`), HSTS & HTTPS redirection ngoài môi trường Development, rate limiting cho nhóm `auth` (`10`/phút) và `checkin` (`20`/phút).
- **Unit test** (`EduHub.Tests`): 22 test cho `LoginCommand`, `Argon2PasswordHasher`, `RefreshToken`, `QrTokenService` và `CheckInService`.
