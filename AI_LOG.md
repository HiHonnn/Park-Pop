# Nhật ký sử dụng AI — cập nhật theo công việc thật

| Việc | Công cụ | AI làm gì | Bạn sửa/kiểm tra gì |
|---|---|---|---|
| Lập kế hoạch và tài liệu kỹ thuật | ChatGPT | Đề xuất kiến trúc, luật, task và test theo phản hồi của chủ dự án; Việt hóa tài liệu, bổ sung phương án tự tạo art | Ở bước lập kế hoạch chưa viết code hoặc chạy test Unity |
| Rà soát Foundation | Codex | Kiểm kê Unity, package, Git, đọc tài liệu và đối chiếu luật với API | Chủ dự án yêu cầu hoàn thiện Foundation sau rà soát |
| F01 | Codex | Đồng bộ contract v1, quyền ghi và prompt giao Core, Art, QA. Kiểm tra liên kết, JSON mẫu và dependency | Chưa ghi nhận review diff của chủ dự án |
| F02 · Git | Codex | Khởi tạo main, .gitignore và Assets/_Game. Kiểm tra .meta, GUID, git fsck và danh sách file | Chờ chủ dự án kiểm tra checkout chính |
| F02 · Web | Codex, Unity CLI, Chrome | Build SampleScene trên bản sao và kiểm tra WebGL 2 qua HTTP, xem khung hình, ghi lỗi shader vào TASKS | Chưa có playtest của chủ dự án. Cần kiểm tra lại với gameplay tại R01 |
| QA chuẩn bị Q01 | Codex | Lập ma trận truy vết 9 luật và 40 ca kiểm thử, biểu mẫu bằng chứng và phân loại lỗi | Đã đối chiếu tài liệu và cấu trúc báo cáo, chưa thực thi kiểm thử. |
| C01 · Domain và nạp màn | Codex, Unity EditMode | Core triển khai kiểu bất biến và kiểm tra JSON v1. Coordinator review commit `215c5f2`, chạy lại 92/92 ca đạt trong worktree Core, gồm U15–U17 và U24 | Chủ dự án duyệt tích hợp vào `develop`. Cần kiểm tra LoadAll với màn thật sau L01. |
| A01 | Codex, Unity Editor | Tạo generator C#, mesh xe đồ chơi nguyên bản, palette URP và năm visual prefab. Phát hiện và sửa kích thước bánh xe, kiểm tra render năm màu, GUID, reference và khả năng giữ chỉnh sửa khi sinh lại. | Chủ dự án duyệt tích hợp. Chờ Presentation kiểm tra trong gameplay và trên Web. |
| Tích hợp C01 và A01 | Codex, Git, Unity Editor | Tích hợp trên `develop`, chạy 92/92 ca EditMode đạt. Kiểm tra năm prefab, ghi nhận metadata URP tự sinh và đối chiếu mã băm trước/sau khi chạy lại generator. | Chủ dự án chọn `develop` làm nhánh tích hợp, giữ `main` cho bản cuối. Chưa playtest gameplay. |
| C02 và L01 | Codex, Unity EditMode, PowerShell | Core triển khai tìm đường, Level Design tạo màn 1–3. Coordinator đọc XML 110/110 ca đạt, đối chiếu hai hàm tìm đường trên 4.672 cấu hình xe còn lại và kiểm tra đường đi của 34 lượt trong bốn chuỗi. | Chờ C03 và C04 để kiểm tra khay, thắng và thua, nhất là hai lựa chọn ở lượt bảy màn 3. |
| V01 | Codex, Unity Editor | Presentation tạo Gameplay.unity, CarRoot và giao diện tạm. Coordinator đối chiếu log bố cục 8/8 và xem hai ảnh render từ camera và UI. | Chờ chủ dự án xác nhận Game View sau tích hợp. Chưa thử tương tác hoặc Web. |
| Tích hợp đợt 2 | Codex, Git, Unity Editor | Tích hợp C02, L01, V01 vào develop. Chạy lại EditMode đạt 110/110 trên checkout chính. Trên bản sao af83f99, mở Gameplay, kiểm tra 144 đối tượng, nạp đủ ba màn qua LoadAll và xác nhận đường đi của 34 lượt. | Chủ dự án duyệt tích hợp. Còn chờ kiểm tra Game View và replay qua resolver sau C04. |
| C03, V02 và tích hợp đợt 3 | Codex, Unity, PowerShell | Core triển khai khay, Presentation dựng bàn thử và xử lý chọn xe. Coordinator tích hợp trên develop, chạy lại 121/121 ca EditMode và 39/39 điều kiện Play Mode với thiết bị nhập ảo. Đối chiếu đường đi và khay trong 34 lượt L01. | Chủ dự án duyệt tích hợp. Cần xác nhận thắng/thua qua C04, Game View với chuột thật và Web. |
| C04 và tích hợp đợt 4 | Codex, Unity, PowerShell | Core triển khai xử lý nước đi và đánh giá thắng, thua. Coordinator review 0e1a321 và tích hợp tại 48f9e50. Cả worktree Core và checkout chính đạt 143/143 ca EditMode. Replay 34 lượt từ JSON thật xác nhận ba chuỗi thắng và một nhánh thua do đầy khay. | Chủ dự án duyệt tích hợp. Chờ kiểm tra cùng giao diện V03 và trên Web. |

Thêm dòng thực tế khi làm việc; mục tiêu 5–15 dòng theo đề. Không bịa lỗi, chỉnh sửa hoặc kết quả test. Ghi cách kiểm tra đầu ra AI kể cả khi không phải sửa.
