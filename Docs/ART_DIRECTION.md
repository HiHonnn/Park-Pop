# Định hướng hình ảnh — Casual 2.5D Toy Cars

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · Áp dụng mục 5 của đề bài cho Start, mẫu xe vát cạnh, nền sân, làn đường và bãi 3D. Bỏ khay màu Canvas trong bản nâng cấp. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

## Mục tiêu
Tạo phong cách riêng bằng Codex, không sử dụng model tải ngoài. Xe đồ chơi nhỏ, thân bo góc, màu sáng, kính xanh nhạt, bánh tối, đèn đơn giản. Không sao chép hình dáng/biểu cảm nhận diện riêng của game gốc. Ưu tiên đọc được puzzle và chạy Web ổn định hơn chi tiết model.

## Palette khởi đầu
| Vai trò | HEX |
|---|---|
| Red | #EF5350 |
| Blue | #4285E9 |
| Green | #65C65D |
| Yellow | #FFD34E |
| Purple | #AC70E5 |
| Kính | #DCE8F3 |
| Bánh xe | #343B51 |
| Background | #DCE7DF |
| Road | #4B526A |
| Wall | #F0E1C9 |
| Holder | #343B51 |

Điều chỉnh sau khi nhìn trên bản Web thật. Không dùng màu làm dấu hiệu duy nhất cho trạng thái bị chặn/đi được; có thể thêm biểu tượng hoặc highlight rõ ràng. Giữ bảng màu gắn đúng enum Domain (không tự thêm màu gameplay mới).

## Camera và môi trường
- Universal 3D (URP), Orthographic, góc X khoảng 65°, Y=0° là điểm bắt đầu. Presentation fit theo board + holder/UI, tỉ lệ dọc 9:16 nhưng hỗ trợ resize/fullscreen.
- Một Directional Light, ambient, bóng nhẹ nếu hiệu năng đủ; không phụ thuộc post-processing.
- Mặt đường phẳng, tường thấp không che xe, exit có dấu hiệu rõ ràng, holder 7 ô dễ đếm. Ít chi tiết trang trí.
- UI rounded đơn giản: Level, Restart, tiến độ, Win/Lose, Next/Retry; ưu tiên font dễ đọc, biểu tượng tự tạo.

## Thứ tự hình ảnh
1. Greybox cube màu để test gameplay ngay.
2. Model xe nguyên bản một kiểu thân dùng nhiều màu; wall/road/holder/exit; camera/ánh sáng.
3. Polish nếu còn giờ: kính, đèn, bánh, outline/highlight, VFX match, icon UI và background đơn giản.

## Điều kiện dừng
Tại A01, primitive ghép thành xe là đủ; không bắt buộc mesh bo góc. Tại A02, chỉ chỉnh có giá trị đọc game. Không mất giờ Solver/QA/build để làm mesh chi tiết, nhiều biến thể xe, texture nặng hoặc cinematic.
