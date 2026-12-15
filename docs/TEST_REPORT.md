# Kết quả kiểm tra · Ô ăn quan

**Ô ăn quan · 15/12/2026 · qa/cloudflare-readiness**

[Nguồn master](https://github.com/Nawertyz/O_An_Quan/commit/955687f33b5c4b6ae00babbd96c02a21f8ecd1d8) `955687f33b5c4b6ae00babbd96c02a21f8ecd1d8`
[Mã được kiểm tra](https://github.com/Nawertyz/O_An_Quan/commit/573d5d8266e940f154ebde9fc7ad655fb10998d6) `573d5d8266e940f154ebde9fc7ad655fb10998d6`

Chưa xác minh CI cho bản này.

Linux x64. Công cụ áp dụng theo dự án gồm Node 24.24.0, Python 3.12.16, .NET 8, PostgreSQL 17.12 và Miniflare 5.20261208.1. Mẫu riêng, không truy cập dữ liệu production.

3 nhóm kiểm tra có mã, 2 PASS, 0 FAIL, 1 BLOCKED. Tỷ lệ đạt trong nhóm đã chạy 100.0%. Tỷ lệ thực thi nhóm 66.7%. Không dùng các tỷ lệ này để suy ra độ bao phủ hệ thống.

## Chiến lược

Trên Windows cài .NET 8 SDK. Chạy `dotnet build AI.csproj` rồi `dotnet run --project AI.csproj`. Giữ thư mục Sounds cùng bản phát hành.

Ưu tiên các ca trong [ma trận](TRACEABILITY_MATRIX.md). Chặn phát hành nếu còn ca bắt buộc chưa đạt hoặc thiếu bằng chứng thực tế. Chưa có mutation score hay phép đo p95 production. Coverage chỉ áp dụng khi log có ghi.

## Trích log đã lọc

```text
AI -> O_An_Quan/bin/Debug/net8.0-windows/AI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.62
```

Windows có thiết bị âm thanh. Kiểm tra phát lặp, tắt bật, đổi màn hình, thiết bị bị ngắt, hai người chơi và chơi với máy.
