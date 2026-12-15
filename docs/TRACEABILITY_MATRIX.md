# Test cases và truy vết · Ô ăn quan

Các mục là tiêu chí kỹ thuật suy ra từ mã và phạm vi kiểm tra. Mã yêu cầu chỉ dùng trong hồ sơ này. Minh chứng tại [Test Report](TEST_REPORT.md).

| ID | Chức năng | Nguồn | Ca | Thao tác | Kỳ vọng | Thực tế | Trạng thái | Lỗi |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| R1-1 | Build | AI.csproj | T1-1 | dotnet build -p:EnableWindowsTargeting=true | 0 lỗi | 0 lỗi, 0 cảnh báo | PASS | — |
| R1-2 | Tài nguyên | Sounds | T1-2 | Đọc WAV và so khớp bản build | Đủ 4 WAV | 4/4 trùng | PASS | — |
| R1-3 | Âm thanh | SoundManager.cs | T1-3 | Phát lặp và chuyển thiết bị Windows | Không lặp khi đã dừng | Linux không có WinForms | BLOCKED | — |
