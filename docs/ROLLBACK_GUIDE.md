# Phục hồi · Ô ăn quan

Không chuyển production trong đợt này. Giữ [mốc gốc](https://github.com/Nawertyz/O_An_Quan/commit/955687f33b5c4b6ae00babbd96c02a21f8ecd1d8) để dựng lại bản so sánh ở môi trường biệt lập. Nếu cần rút bản QA, ngừng phát hành và tạo revert theo từng commit trên nhánh riêng. Không ghi đè nhánh gốc hoặc khôi phục secret đã lộ.

Windows có thiết bị âm thanh. Kiểm tra phát lặp, tắt bật, đổi màn hình, thiết bị bị ngắt, hai người chơi và chơi với máy.

Trước khi đổi hệ thống, lưu cấu hình riêng, bản dữ liệu, tài nguyên và phiên bản ứng dụng. Thử phục hồi ở môi trường cách ly rồi chạy [các ca đối chiếu](TRACEABILITY_MATRIX.md). Nếu có ghi mới sau chuyển đổi, tạm khóa ghi có phê duyệt, xuất chênh lệch, đối chiếu khóa và lịch sử, nhập có kiểm soát rồi xác nhận kết quả trước khi chuyển lưu lượng về. Chưa diễn tập rollback production.
