# Ô Ăn Quan | Kiểm thử luật chơi

Nhánh này chỉ chứa mã xử lý luật và bộ kiểm thử độc lập bằng .NET 8. Giao diện Windows, âm thanh và tài nguyên hình ảnh không nằm trong nhánh QA. Nhánh master vẫn lưu ứng dụng ban đầu.

## Chạy kiểm thử

```sh
dotnet run --project tests/OAnQuan.Tests
```

[Báo cáo kiểm thử](docs/test-run-2026-12-17.txt) ghi nhận 12/12 bài đạt. Trong 2.000 ván mô phỏng, bộ kiểm thử kiểm tra tổng quân trên bàn và quân đã ăn, đồng thời kiểm tra điều kiện kết thúc. Bộ kiểm thử này không đánh giá giao diện Windows.
