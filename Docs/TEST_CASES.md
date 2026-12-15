# Kế hoạch kiểm chứng

Ban đầu: NOT RUN (chưa chạy). Ghi kết quả thật, môi trường và build/commit. Fixture test tách khỏi màn phát hành.

| ID | Tình huống | Kỳ vọng |
|---|---|---|
| U01 | Đường thẳng trống | Đến exit hợp lệ |
| U02 | Đường phải rẽ | BFS tìm đường vuông góc |
| U03 | Tường/xe khác chặn hết | Không có đường, state không đổi |
| U04 | Lấy xe chặn | Xe bị chặn trước đó có thể trở nên hợp lệ |
| U05 | Nhiều exit/biên | Đến exit khai báo bất kỳ, không ra ngoài biên |
| U06 | ID sai hoặc đã lấy | Từ chối, state không đổi |
| U07 | Chèn xe vào nhóm màu | Cùng màu liền nhau, các nhóm khác giữ thứ tự |
| U08 | Xe thứ 3 cùng màu | Loại đúng 3, dồn khay |
| U09 | Khay 6 xe, xe thứ 7 tạo bộ ba | Còn 4 xe, không thua HolderFull |
| U10 | Khay 6 xe, xe thứ 7 không match | Thua HolderFull |
| U11 | Xe cuối tạo bộ ba cuối | Win, board và khay rỗng |
| U12 | Còn xe nhưng hết đường | Thua Deadlock theo luật prototype |
| U13 | Thao tác khi đã kết thúc | Từ chối |
| U14 | Mô phỏng nhánh | State cha và nhánh khác không đổi |
| U15 | JSON sai/thiếu trường bắt buộc | Báo lỗi hữu ích |
| U16 | Trùng ID, chồng ô, màu/exit sai, số xe/màu không chia hết 3 | Validator từ chối |
| U17 | Load/sort màn, thêm file thứ 6 | Đúng thứ tự, không sửa gameplay code |
| U18 | Fixture có lời giải | Solver trả chuỗi ID thắng |
| U19 | Fixture vô nghiệm | Unsolvable chỉ sau khi duyệt đầy đủ |
| U20 | Ngân sách tìm kiếm rất nhỏ | LimitReached, không phải Unsolvable |
| U21 | Replay kết quả Solver qua MoveResolver | Win, không có nước sai |
| U22 | Cùng state qua các thứ tự hợp lệ khác nhau | Key cache tương đương nếu luật cho phép |
| P01 | Click nhanh/đúp khi resolving | Không lấy trùng hoặc tràn khay |
| P02 | Click xe bị chặn | Lắc, khay/board không đổi |
| P03 | Restart khi xe/match đang animation | State mới, bỏ callback cũ |
| P04 | Win/lose/restart/next và hoàn thành cuối | UI và state đúng một lần |
| P05 | Resize, nhúng dọc, fullscreen | Board/khay dễ nhìn, click đúng xe |
| W01 | Mở Web đã host trên browser sạch | Không lỗi console nghiêm trọng, không cần đăng nhập |
| W02 | Chơi cả 5 màn, cố tình thua/restart | Luồng end-to-end hoạt động |
| W03 | Chrome/Edge, resize/fullscreen | Không lỗi input/layout |
| R01 | Clone repo công khai | Đủ Assets, .meta, Packages, ProjectSettings; không lộ bí mật |

## Kiểm tra hình ảnh bổ sung
| ID | Tình huống | Kỳ vọng |
|---|---|---|
| A01 | Tạo visual prefab và gắn dưới VisualRoot | Pivot, forward, footprint đúng contract; không chứa gameplay logic |
| A02 | Chạy lại công cụ tạo asset | Không mất reference/GUID, không ghi đè chỉnh tay hoặc sinh bản trùng ngoài ý muốn |
| A03 | Xem đủ 5 màu ở kích thước nhỏ | Phân biệt rõ, không có material hồng hoặc thiếu texture |
| A04 | Xe rẽ, lắc, vào khay, match | Không xuyên tường rõ rệt, hình ảnh không làm thay đổi state |
| A05 | Build Web có art | Shader/material/sprite hoạt động; không đưa UnityEditor vào runtime |

Ghi chú Solver: DFS thử nước hợp lệ (có thể ưu tiên nước tạo bộ ba); chỉ cache nhánh đã chứng minh thua; kiểm tra giới hạn giữa các lần mở rộng; trả LimitReached nếu chưa duyệt hết. Chạy trong Editor với ngân sách hữu hạn; tránh block vô hạn. Kiểm tra replay độc lập.
