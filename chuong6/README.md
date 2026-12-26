# Ch06 — Testing, Docker và CI/CD

![CI](https://github.com/axinvidai1236-ctrl/IN421109-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)

Bài tập Ch06 — Testing, Docker và CI/CD: EduHub Production-Ready (HĐ1.3). Mã nguồn EduHub kế thừa Ch05 (JWT, Argon2id, Identity, QR check-in, cùng handler Club, Event, Registration).

## Danh sách nhiệm vụ

### Nhiệm vụ 1 — Unit test (`EduHub.Tests`, coverage từ 50%)

- [x] `Clubs/CreateClubCommandTests.cs`
- [x] `Events/CreateEventCommandTests.cs`
- [x] `Events/CheckInTests.cs`
- [x] `Registrations/RegisterForEventTests.cs`

### Nhiệm vụ 2 — Integration test

- [x] `Integration/ClubsApiTests.cs`: GET /api/clubs (200), POST /api/clubs (201), GET /api/clubs/{id} không tồn tại (404)

### Nhiệm vụ 3 — Dockerfile

- [x] `EduHub.API/Dockerfile`: multi-stage (sdk Alpine rồi aspnet Alpine)

### Nhiệm vụ 4 — Docker Compose

- [x] `docker-compose.yml`: đọc biến từ `.env`, thêm healthcheck cho `api` và `postgres`

### Nhiệm vụ 5 — GitHub Actions

- [x] `.github/workflows/ci.yml`: job `push-image` (build → test → push image)
- [x] Thêm huy hiệu CI vào README

## Lệnh thường dùng

```bash
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/html" -reporttypes:Html

docker build -f EduHub.API/Dockerfile -t eduhub-api .
cp .env.example .env
docker compose up -d --build
curl http://localhost:8080/healthz
```

## Nộp bài

Làm trên nhánh riêng, commit theo Conventional Commits, mở Pull Request về `main` với mô tả what, why, how to test.
