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

Thêm dòng thực tế khi làm việc; mục tiêu 5–15 dòng theo đề. Không bịa lỗi, chỉnh sửa hoặc kết quả test. Ghi cách kiểm tra đầu ra AI kể cả khi không phải sửa.
