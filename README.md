# Ô ăn quan

Trò chơi dân gian trên Windows. Bạn có thể đấu với máy hoặc chơi cùng một người khác trên cùng máy tính.

## Cài đặt và mở trò chơi

Trên GitHub, mở thư mục gốc của dự án ở nhánh đang xem, chọn **Code → Download ZIP** rồi giải nén. Nếu đã có mã nguồn, bạn có thể bỏ qua bước này.

Cài .NET 8 SDK trên Windows. Mở PowerShell tại thư mục chứa `AI.csproj` rồi chạy lần lượt hai lệnh sau.

```powershell
dotnet restore AI.csproj
dotnet run --project AI.csproj
```

Nếu dùng Visual Studio, cài thành phần **.NET desktop development**, mở `AI.sln` và nhấn **F5**.

## Chơi ván đầu tiên

1. Chọn **Hướng dẫn** để xem luật, sau đó chọn **Đã hiểu** để quay về.
2. Chọn **Bắt đầu** và chọn chế độ chơi.
   - **Một người** — Nhập tên và chọn **Dễ**, **Trung Bình** hoặc **Khó**.
   - **Hai người** — Nhập tên của cả hai người chơi.
3. Nhấn **Bắt đầu**. Khi đến lượt, chọn một ô dân còn quân ở phía mình rồi bấm mũi tên trái hoặc phải để chọn hướng rải.
4. Theo dõi điểm và lượt chơi trên màn hình. Ở chế độ một người, chờ máy đi xong trước khi chọn ô tiếp theo.

## Cách trò chơi tính điểm

Bàn cờ có 10 ô dân và 2 ô quan. Sau khi bạn chọn hướng, chương trình rải quân, xét các ô tiếp theo để xác định quân được ăn rồi đổi lượt. Mỗi dân được 1 điểm và mỗi quan được 10 điểm.

Ván chơi kết thúc khi cả hai ô quan đều trống. Mỗi bên thu số dân còn lại trên hàng của mình trước khi trò chơi tổng kết điểm.

## Nếu không nghe thấy âm thanh

Kiểm tra nút **Âm thanh** ở màn hình chính và thiết bị phát của Windows. Khi chuyển trò chơi sang máy khác, hãy chép cả thư mục đầu ra, bao gồm thư mục `Sounds` chứa các tệp WAV.
