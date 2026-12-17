# Thiết kế game — Park & Pop Prototype

> **Upgrade 03** · Áp dụng [kế hoạch mục 3–12](CARMATCH_UPGRADE_03.md), [API 1.3](API_CONTRACT.md) và [phân công](UPGRADE_03_STATUS.md). Tính giờ từ lệnh hợp lệ đầu tới xe cuối vào ô, giữ sao cũ, thêm màn Nhường đường bằng JSON. Giao thông chỉ điều phối hiển thị. Kiểm T01–T26 trước bàn giao. Chỉ 00 tích hợp vào upgrade/03-integration. Các đợt dưới đây là lịch sử.

> **Upgrade 02** · Áp dụng [kế hoạch II và III](CARMATCH_UPGRADE_02.md), [quyền ghi và tiến độ](UPGRADE_02_STATUS.md) cùng [hợp đồng 1.2](API_CONTRACT.md). Chơi vào sảnh. Sao theo lệnh thắng. Demo chỉ trong Editor. Các đợt trước là lịch sử. Chỉ 00 tích hợp vào upgrade/02-integration.

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · R07 và dòng trình tự bên dưới mô tả MVP. Đợt này vào Start trước màn 1. Chấp nhận liên tiếp theo state dự kiến, giữ chỗ ngay trong bãi 3D. Ghép và trình diễn theo thứ tự đã chốt, cho phép nhiều xe di chuyển theo mục 4 của đề bài. R01–R06, R08–R09 không đổi. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

## Phạm vi và căn cứ
Chủ dự án xác nhận: xe bị chặn lắc nhẹ; xe đi được theo bốn hướng nếu có đường trống; khay 7 ô đầy mà không tạo bộ ba thì thua; Garage chỉ làm sau khi có 5 màn ổn định; hình ảnh 2.5D. Phân tích video trước đó cho thấy tự ghép bộ ba, tự nhóm màu và xe thứ 7 tạo bộ ba thì không thua do đầy khay. Đây là luật thống nhất cho prototype, không khẳng định giống hoàn toàn cách game gốc triển khai nội bộ.

## Luật P0
- R01: Grid logic hình chữ nhật. Mỗi xe đang đỗ chiếm một ô. Tường là ô bị chặn. Ô lối thoát khai báo tường minh. Exit là ô trống trên biên board.
- R02: Click/tap xe; BFS tìm đường qua 4 ô kề từ vị trí xe đến bất kỳ lối thoát nào, tránh tường và các xe khác. Không đi chéo. Ô xuất phát của chính xe được coi là đi được. Lối thoát phải là ô đường trống.
- R03: Không có đường: không thay đổi logic; lắc xe nhẹ. Có thể highlight xe đi được (tùy chọn).
- R04: Nước đi hợp lệ loại đúng một xe khỏi board, chèn ngay sau xe cuối của nhóm cùng màu trong holder; nếu chưa có nhóm màu, thêm cuối. Giữ thứ tự tương đối nhóm khác.
- R05: Sau khi chèn, nếu đủ ba xe màu đó thì loại đúng ba xe và dồn khay. Mỗi nước đi tạo tối đa một bộ ba.
- R06: Xét lúc tạo state và sau match. Ưu tiên Win khi board và khay rỗng, sau đó Lose/HolderFull nếu khay đầy, Lose/ResidualHolder nếu hết xe trên board nhưng khay còn xe, Lose/Deadlock nếu còn xe mà không còn đường đi. ResidualHolder là dấu hiệu dữ liệu bất thường. Các trường hợp khác là Playing.
- R07: Chuyển trạng thái logic đồng bộ, nguyên tử. MVP khóa nhận chọn xe mới trong lúc animation đang xử lý; animation ngắn, feedback rõ. Restart mọi lúc phải hủy callback/tween cũ; chỉ Next khi Win. Thắng màn cuối hiện hoàn thành game.
- R08: Restart tạo state mới từ dữ liệu màn bất biến; thêm màn 6 không sửa gameplay code, chỉ thêm dữ liệu và build Web lại.
- R09: MVP không có timer, booster, Garage hoặc yêu cầu lưu tiến độ lâu dài. Chơi liền mạch đủ 5 màn.

## Trình tự nước đi
Kiểm tra status rồi ID → tìm đường → loại xe khỏi board → chèn holder → loại bộ ba → xác định kết quả → hiển thị xe đi ra, dồn khay và match → mở input hoặc hiện kết quả. Nước không hợp lệ không thay đổi state.

## Tùy chọn sau khi có bản sẵn sàng nộp
Garage (FIFO màu cố định, một ô spawn; phải chốt thời điểm sinh và khả năng nhìn thấy màu TRƯỚC khi viết code); di chuyển đồng thời; hint; Level Editor GUI. Mỗi mở rộng cần điều kiện nghiệm thu mới và kiểm tra lại trạng thái Solver. Giữ bản ổn định.

## Hình ảnh
Phong cách đồ chơi 2.5D nguyên bản, xe low-poly tự tạo bằng code, camera Orthographic nghiêng, mặt đường phẳng, tường thấp, màu tương phản, khay và UI kết quả bằng UGUI. Mesh 3D và hướng xoay chỉ là hiển thị. Không sao chép art game gốc. Có thể thêm biểu tượng/nhãn màu để dễ nhận diện. Xem ART_DIRECTION và ASSET_PIPELINE.
