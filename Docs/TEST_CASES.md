# Kế hoạch kiểm chứng

> **Upgrade 03** · Áp dụng [kế hoạch mục 3–12](CARMATCH_UPGRADE_03.md), [API 1.3](API_CONTRACT.md) và [phân công](UPGRADE_03_STATUS.md). Tính giờ từ lệnh hợp lệ đầu tới xe cuối vào ô, giữ sao cũ, thêm màn Nhường đường bằng JSON. Giao thông chỉ điều phối hiển thị. Kiểm T01–T26 trước bàn giao. Chỉ 00 tích hợp vào upgrade/03-integration. Các đợt dưới đây là lịch sử.

> **Upgrade 02** · Áp dụng [kế hoạch II và III](CARMATCH_UPGRADE_02.md), [quyền ghi và tiến độ](UPGRADE_02_STATUS.md) cùng [hợp đồng 1.2](API_CONTRACT.md). Chơi vào sảnh. Sao theo lệnh thắng. Demo chỉ trong Editor. Các đợt trước là lịch sử. Chỉ 00 tích hợp vào upgrade/02-integration.

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · K01–K11 là điều kiện bắt buộc trước Web. P01 kiểm tra chống lặp, nhận nhiều xe hợp lệ và phân xử đường. P05 đo bảy anchor thay vì pixel UI. Test bắt đầu bằng Chơi. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

Các ca dưới đây bắt đầu ở trạng thái NOT RUN. Build rỗng F02 chỉ kiểm chứng hạ tầng. QA ghi bằng chứng, môi trường và build/commit vào `Docs/QA_REPORT.md`. Tách fixture khỏi màn phát hành. Ghi tiền tố theo ngữ cảnh khi trùng mã, ví dụ luật R01, task R01 và test R01.

Core phụ trách U01–U17 và U23–U26. Solver phụ trách U18–U22. QA kiểm tra tích hợp và tổng hợp P/W, phối hợp Art và Presentation cho nhóm A, Release cho test clone. Trước V03 và L02, QA chỉ chuẩn bị biểu mẫu.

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
| U23 | Hai exit ngắn bằng nhau, chạy lại cùng state | BFS trên, phải, dưới, trái, đường gồm start và exit, ID hợp lệ tăng dần |
| U24 | JSON thiếu x, y hoặc car id so với cùng dữ liệu có giá trị 0 | Thiếu bị từ chối, giá trị 0 hợp lệ nếu thỏa các ràng buộc khác |
| U25 | Khởi tạo fixture cô lập, fixture còn khay khi hết board, khay đầy đồng thời hết đường | Lần lượt Deadlock, ResidualHolder và HolderFull. Fixture bất thường tạo trực tiếp trong Domain |
| U26 | Nước ghép ba và nước bị từ chối | Snapshot trước match giữ đủ ID, state cuối đã dồn. Nước sai giữ state và không có danh sách hiệu ứng |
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
