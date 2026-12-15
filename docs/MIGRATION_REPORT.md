# Đánh giá chuyển đổi · Ô ăn quan

**Ô ăn quan · 15/12/2026 · qa/cloudflare-readiness**

[Nguồn master](https://github.com/Nawertyz/O_An_Quan/commit/955687f33b5c4b6ae00babbd96c02a21f8ecd1d8) `955687f33b5c4b6ae00babbd96c02a21f8ecd1d8`
[Mã được kiểm tra](https://github.com/Nawertyz/O_An_Quan/commit/573d5d8266e940f154ebde9fc7ad655fb10998d6) `573d5d8266e940f154ebde9fc7ad655fb10998d6`

Chưa xác minh CI cho bản này.

## Kiến trúc

Ứng dụng WinForms .NET 8 trên Windows. Program.cs mở frmMain. SoundManager quản lý nhạc nền và hiệu ứng NAudio.

## Phạm vi thử nghiệm

Không chuyển UI, vòng lặp trò chơi hoặc trình phát WAV lên Workers. Không thấy database máy chủ trong dự án.

Trên Windows cài .NET 8 SDK. Chạy `dotnet build AI.csproj` rồi `dotnet run --project AI.csproj`. Giữ thư mục Sounds cùng bản phát hành.

## Điều kiện còn thiếu

Windows có thiết bị âm thanh. Kiểm tra phát lặp, tắt bật, đổi màn hình, thiết bị bị ngắt, hai người chơi và chơi với máy.

Chưa chuyển production. Xem [đối soát](DATA_RECONCILIATION.md) và [phục hồi](ROLLBACK_GUIDE.md).
