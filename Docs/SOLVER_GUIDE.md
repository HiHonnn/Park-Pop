# Solver Dashboard và Visual Replay

Dùng Unity **6000.3.10f1** với checkout `upgrade/03-integration`. Chờ Unity biên dịch xong và để Editor ở Edit Mode. Công cụ chạy cục bộ trong Unity. Người chơi trên Web chỉ thấy game.

## Giải và kiểm tra

1. Chọn **Tools → Park & Pop → Solver → Dashboard**. Mặc định cửa sổ đọc thư mục `Assets/_Game/Resources/Levels`. Có thể chọn **Đổi thư mục JSON** để dùng bộ bản nháp riêng bên ngoài project. **Màn dự án** trở về danh mục gốc.
2. Nhấn **Validate All** để đọc lại và kiểm tra cấu trúc. Sau đó nhấn **Solve All**. Theo dõi số màn đã xử lý trên bảng. **Hủy** có hiệu lực giữa hai màn. Để thử riêng một màn, chọn dòng và nhấn **Solve Selected**.
3. Chọn dòng có lời giải và cột **Replay** ghi **Win**. Xem chuỗi **ID xe** ở dưới bảng. ID 0 hợp lệ. **Copy Solution** chép chuỗi theo đúng thứ tự. **Export CSV** ghi bảng UTF-8 vào tệp mới ngoài `Assets`, ví dụ trong `Builds`.
4. Khi JSON, danh mục hoặc luật thay đổi, chạy lại **Solve All**. Công cụ kiểm tra nội dung bằng SHA-256 cùng phiên bản luật. Mở lại hoặc tải lại cửa sổ sau khi Unity nạp lại mã có thể cần giải lại.

| Quan sát | Cách hiểu |
|---|---|
| Solvable và Replay Win | DFS đã tìm thấy một chuỗi thắng. Game đã chạy lại chuỗi bằng luật logic. |
| Unsolvable | Đã xét hết khả năng mà không có lời giải. |
| LimitReached | Chưa kết luận. Giới hạn mặc định là 100.000 trạng thái và 5.000 ms mỗi màn. Tăng ngân sách và giải lại dòng đó nếu cần. |
| Hủy, lỗi dữ liệu hoặc lỗi replay | Mở dòng để xem chi tiết. Sửa trên bản nháp và xác minh lại trước khi trình diễn. |

Mỗi lệnh hợp lệ đưa đúng một xe khỏi sân và xe không quay lại. Để thắng phải đưa hết N xe đi nên mọi lời giải thắng có đúng N lệnh. Cột tối thiểu được chứng minh theo luật này. **Đỉnh bãi** đo số xe sau ghép trong chuỗi tìm được. DFS dừng ở lời giải đầu và không tối ưu đỉnh bãi.

## Nhường đường ở màn 6

1. Từ **Màn dự án**, chạy **Solve All**. Sáu dòng thật có 6, 9, 12, 18, 24 và 18 xe, tổng 87. Chọn `level_06`. Lời giải đã kiểm là `0 1 2 3 4 5 8 6 7 9 10 11 12 13 14 15 16 17`. ID 8 ở lượt thứ bảy ghép với 0 và 4.
2. Ghi lại hồ sơ trước khi chạy. Thoát Play Mode tự mở rồi chọn **Replay Solution**. Nhấn **Play** ở 1×. Từ lệnh đầu, biển báo xuất hiện sau 5 giây mô phỏng, đóng đường ở giây thứ 7. Xe ngang đi trong 1,4 giây sau khi làn đã trống. Mỗi lần mở đường, còn 6 giây tới cảnh báo kế. Với nhịp tự động, có đợt xe của bạn đã qua vạch hoặc chưa tới vạch.
3. **Pause** khi có xe đợi. Kiểm tra xe và lịch cùng dừng. Nhấn **Next Step** một lần để hoàn tất lệnh dở dang, kể cả phần chờ đường mở. Khi đã ở ranh giới bước, nút này chạy thêm đúng một lệnh. So ba tốc độ 0.5×, 1× và 2×. **Restart Replay** đưa cả lịch và xe về đầu. **Stop** trước và sau khi thắng để kiểm tra hồ sơ vẫn giữ nguyên.
4. Dùng **Export CSV** để lưu `SolutionCarIds`, `Sha256` và `ConfigSha256`. Khi JSON màn, bảng giờ hoặc lịch đổi, hãy giải lại. Solver chứng minh số lệnh tối thiểu. Muốn đánh giá sao theo giờ, cần chơi có bấm dồn và đo thời điểm xe cuối tới ô.

### Thử dữ liệu tách biệt

Qua **Đổi thư mục JSON**, chọn thư mục `Levels` có thư mục `Scoring` ngang cấp. Đặt từng JSON màn trong `Levels` và hai bảng `Stars.json`, `Traffic.json` trong `Scoring`. Với bộ thử của 00, chọn lần lượt `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Fixture07-81b7d12/On/Levels` và `Off/Levels` cùng thư mục cha của On. Giải lại mỗi lần và chọn `qa_seven`. Cả hai biến thể có 3 xe và ngưỡng 11, 17 giây. Bản On cảnh báo từ giây 1, đóng sau 0,5 giây, chạy ngang trong 0,9 giây rồi mở ít nhất 2 giây. Bản Off không có lịch. Trở lại **Màn dự án** và giải lại sáu màn. Giữ bộ thử ngoài Assets.

## Demo một phút ở màn 3

1. Ghi lại sao và kỷ lục hiện tại ở sảnh rồi thoát Play Mode. Trong Dashboard chạy **Solve All**, chọn `level_03` và chỉ vào **12 lệnh**, **Replay Win**.
2. Nhấn **Replay Solution**. Để Game View và cửa sổ **Park & Pop · Replay** cạnh nhau. Phiên mở ở **Bước 0/12** và tô sáng xe tiếp theo. Dùng nút trong cửa sổ Replay để điều khiển, tránh nút Pause chung của Unity.
3. Chọn **0.5×**, bấm **Play** rồi **Pause** ở bước 6. Có thể dùng **Restart Replay** và nhấn **Next Step** sáu lần, đợi xe dừng hẳn sau mỗi lần để đến đúng ranh giới. Nếu tạm dừng giữa đường, **Next Step** chỉ hoàn tất lệnh đang chạy.
4. Khi bước 6 đã ổn định, kiểm tra ID tiếp theo là **8**. Nhấn **Next Step** một lần. Nhóm `[0,5,8]` biến mất trước khi xét đầy bãi. Bãi còn `[1,4,2,3]` và bộ đếm ở **7/12**.
5. Chuyển sang **1×** hoặc **2×**, nhấn **Play** đến **Win · Đã xác minh**. **Restart Replay** quay lại bước 0. **Stop** hoặc đóng cửa sổ để kết thúc phiên do công cụ mở. Vào game lại và đối chiếu tiến độ ban đầu.

Chuỗi chuẩn của màn 3 là `0,1,2,3,4,5,8,6,7,9,10,11`. Muốn xem nhánh thua, chơi thủ công và chọn 7 thay cho 8 ở lượt thứ bảy. Dashboard chỉ phát chuỗi đã thắng.

## Khi cần đối chiếu

- Nếu nút phát chưa sáng, chọn lại dòng sau khi giải. Thoát Play Mode do bạn mở trước khi yêu cầu phiên riêng. Chờ Unity biên dịch và nhập tài nguyên xong.
- Nếu phiên dừng vì sai ID, thay đổi nguồn hoặc lệch trạng thái, xem **Window → General → Console**, lọc `[Replay]`. Đối chiếu bước, ID xe và dữ liệu nguồn trước khi giải lại.
- Ba mục cũ trong **Tools → Park & Pop → Solver** vẫn dùng được. **Validate All Levels** kiểm tra dữ liệu, **Solve All Levels** ghi kết quả vào Console với `[Solve]`. **Level Editor** mở bản sao JSON ngoài dự án để kiểm tra và giải trong bộ nhớ.
