# Nhật ký sử dụng AI — cập nhật theo công việc thật

| Việc | Công cụ | AI làm gì | Bạn sửa/kiểm tra gì |
|---|---|---|---|
| Lập kế hoạch và tài liệu kỹ thuật | ChatGPT | Đề xuất kiến trúc, luật, task và test theo phản hồi của chủ dự án; Việt hóa tài liệu, bổ sung phương án tự tạo art | Ở bước lập kế hoạch chưa viết code hoặc chạy test Unity |
| Rà soát Foundation | Codex | Kiểm kê Unity, package, Git, đọc tài liệu và đối chiếu luật với API | Chủ dự án yêu cầu hoàn thiện Foundation sau rà soát |
| F01 | Codex | Đồng bộ contract v1, quyền ghi và prompt giao Core, Art, QA. Kiểm tra liên kết, JSON mẫu và dependency | Chưa ghi nhận review diff của chủ dự án |
| F02 · Git | Codex | Khởi tạo main, .gitignore và Assets/_Game. Kiểm tra .meta, GUID, git fsck và danh sách file | Chờ chủ dự án kiểm tra checkout chính |
| F02 · Web | Codex, Unity CLI, Chrome | Build SampleScene trên bản sao và kiểm tra WebGL 2 qua HTTP, xem khung hình, ghi lỗi shader vào TASKS | Chưa có playtest của chủ dự án. Cần kiểm tra lại với gameplay tại R01 |

Thêm dòng thực tế khi làm việc; mục tiêu 5–15 dòng theo đề. Không bịa lỗi, chỉnh sửa hoặc kết quả test. Ghi cách kiểm tra đầu ra AI kể cả khi không phải sửa.
