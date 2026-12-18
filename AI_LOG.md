# Park & Pop · Nhật ký sử dụng AI

Tôi dùng ChatGPT để lập kế hoạch và thảo luận về thiết kế. Codex viết phần lớn mã trong Unity và chạy kiểm thử tự động. Sau mỗi giai đoạn, tôi chơi thử, xem lại video và quyết định những điểm cần chỉnh sửa.

| Việc | Công cụ | AI làm gì | Phần tôi phụ trách |
|---|---|---|---|
| Lập kế hoạch | ChatGPT | Phân tích đề bài, đề xuất cấu trúc dự án và sắp xếp thứ tự triển khai. | Chọn Unity, nền tảng Web và đồ họa 2.5D. Ưu tiên năm màn đầu và tách dữ liệu màn khỏi mã. |
| Tổ chức công việc song song | ChatGPT, Codex, Git Worktree | Đề xuất phạm vi chỉnh sửa tệp và soạn hướng dẫn bàn giao giữa các cuộc hội thoại Codex. | Phân chia công việc trên 7 worktree. Giao một cuộc hội thoại Codex làm điều phối viên (Coordinator) để theo dõi tiến độ và tích hợp mã. |
| Tìm đường cho xe | ChatGPT, Codex | Viết thuật toán tìm đường ra khỏi sân, tránh tường và các xe khác. | Chốt luật di chuyển theo bốn hướng và hiệu ứng lắc nhẹ khi bấm vào xe bị chặn. |
| Đưa bãi đỗ vào sân chơi | ChatGPT, Codex | Dựng bãi bảy chỗ, xếp xe theo màu, ghép ba xe cùng màu và dồn các xe còn lại. | Chọn đặt bãi ngay trên sân và cho các xe cùng màu đỗ cạnh nhau. |
| Chọn nhiều xe liên tiếp | Codex | Lập hàng chờ, giữ trước chỗ đỗ và cập nhật đích đến khi xe trong bãi đổi vị trí. | Chốt cách chọn xe liên tiếp mà không cần đợi xe trước đỗ xong. |
| Thiết kế các màn | ChatGPT, Codex | Soạn tệp JSON cho từng màn, kiểm tra bố cục và thử các chuỗi chọn xe dẫn đến thắng hoặc thua. | Định hướng độ khó tăng dần trong năm màn đầu. Giữ độ khó giải đố ở màn 6 vừa phải để người chơi làm quen với cơ chế nhường đường. |
| Kiểm tra lời giải | ChatGPT, Codex | Viết công cụ tìm thứ tự chọn xe để thắng và kiểm tra lại từng nước theo luật của game. | Chọn thêm bảng tổng hợp lời giải và chế độ phát lại từng bước. |
| Phân tích độ khó màn 5 | ChatGPT, Codex | So sánh ba chiến thuật chọn xe và thử 225 phương án hoán đổi màu giữa hai xe trên cùng một bố cục. | Đề xuất kiểm tra tỷ lệ thắng khi ưu tiên xe cùng màu và phân tích các tình huống sau lượt thứ bảy. Chọn phương án cân bằng cho màn 4 và 5 sau khi chơi thử. |
| Tính sao | ChatGPT, Codex | Phân tích số lượt chọn xe trong các cách giải và triển khai cách chấm sao theo thời gian. | Đổi tiêu chí tính sao từ số bước sang thời gian hoàn thành màn. |
| Thêm thử thách nhường đường | ChatGPT, Codex | Tạo biển cảnh báo, xe chạy ngang và cơ chế chờ đến khi đường thông. | Đề xuất cho xe chạy ngang ở màn 6. Chốt cách xử lý để xe tự chờ trong khi người chơi vẫn có thể chọn xe khác. |
| Hình ảnh và chuyển động | Codex, công cụ tạo ảnh | Tạo ảnh mở đầu, dựng mô hình xe và xử lý hiệu ứng đèn, thân xe và bóng ở mép đường. | Phát hiện đèn bị lệch và xe lộ ngoài sân. Chốt cách căn đèn, đổi ánh sáng sang trắng và che dần xe ở hai mép sân. |
| Giao diện và bảng kết quả | Codex | Chỉnh sảnh chọn màn, bảng thắng, bảng thua và hộp xác nhận về sảnh. | Bỏ dòng kỷ lục và gợi ý thời gian trên bảng thắng. Chốt kiểu nút bo góc và bố cục hai nút bằng nhau trên bảng thua và hộp xác nhận. |
| Âm thanh | ChatGPT, Codex | Hỗ trợ tạo bộ hiệu ứng âm thanh, gắn 9 hiệu ứng với các sự kiện trong game và xây dựng hệ thống phát nhạc nền, điều chỉnh âm lượng. | Chọn hiệu ứng cho từng thao tác và bản nhạc nền *Cozy Puzzle In-Game 1* của MintoDog. Sau khi nghe thử, tôi yêu cầu tăng âm lượng hiệu ứng để người chơi nhận biết từng thao tác rõ hơn. |
| Kiểm tra bản Web | Codex | Kiểm tra đổi tab, chơi lại và lưu tiến độ trên Chrome và Edge. Sửa mẫu HTML và mô phỏng quá trình tải để kiểm tra dấu & trong tên Park & Pop. | Ưu tiên sửa lỗi xe tự chạy khi nhả chuột ở tab khác. Dùng chung một bản Web để kiểm tra trên cả hai trình duyệt. |
| Kiểm thử và tổng kết | ChatGPT, Codex, Unity | Chạy kiểm thử tự động trong Unity, đạt 435/435 ca EditMode và 62/62 ca Play Mode. Xác minh lời giải của cả sáu màn và hỗ trợ tổng hợp tài liệu. | Chơi thử, đánh giá trải nghiệm, xác định những điểm còn hạn chế và biên tập tài liệu trước khi nộp. |

Tỷ lệ thắng ở màn 5 được tính bằng cách duyệt toàn bộ các trạng thái có thể đạt được theo từng chiến thuật chọn xe. Tôi chưa có số liệu từ người chơi mới.
