# Park & Pop

Tên hiển thị chính thức là **Park & Pop**. Dùng `ParkAndPop` cho tên kỹ thuật của mẫu Web và `park-and-pop` khi cần tên kho trên GitHub. Tên thư mục, khóa dữ liệu, namespace và đường dẫn bằng chứng cũ được giữ để các bản trước vẫn dùng được. Các báo cáo trước khi đổi tên ghi lại kết quả của từng bản gốc.

Unity 6.3 LTS `6000.3.10f1`, Universal 3D, Web. Giữ tài liệu ở root. Mục tiêu sẵn sàng nộp 12:00 ngày 18/12/2026 GMT+7, hạn chót 17:00.

## Trước khi nhận việc

1. Đọc [AGENTS.md](AGENTS.md), [luật](Docs/GAME_DESIGN.md), [kiến trúc](Docs/ARCHITECTURE.md), [API v1](Docs/API_CONTRACT.md) và [task](Docs/TASKS.md).
2. Mở [phân quyền và prompt](Docs/THREADS.md) để chọn đúng task, đường dẫn, branch và điều kiện nghiệm thu. Đọc [test](Docs/TEST_CASES.md) cùng tài liệu chuyên môn. Art và Presentation cùng dùng [pipeline](Docs/ASSET_PIPELINE.md) và [định hướng hình ảnh](Docs/ART_DIRECTION.md).
3. Dùng `develop` làm nhánh chính trong suốt quá trình phát triển. Tạo branch/worktree riêng cho từng task song song từ SHA của `develop` đã tích hợp đủ dependency. Giữ .meta và không commit cache hoặc bản build. Chủ dự án duyệt tích hợp và thay đổi contract.
4. Tích hợp các task đã duyệt vào `develop` và kiểm thử tại đó. Chỉ tích hợp `develop` vào `main` khi toàn bộ công việc của bản nộp đã hoàn tất và chủ dự án duyệt bản cuối.

## Thứ tự giao việc

- Sau F01 và F02, mở C01, V01, A01 độc lập. QA có thể soạn biểu mẫu trước Q01. V01 làm scene và placeholder, không gọi API chưa có.
- Sau C01, mở C02, C03 và L01. C04 cần cả C02 và C03. V02 cần C02 và V01. Không chờ art để thử gameplay.
- Sau C04, có thể mở S01. V03 còn cần V02, L02 còn cần L01. Q01 thực thi cần V03 và L02. Xem TASKS cho toàn bộ các mốc Web và release.

Scene mẫu chỉ phục vụ thử hạ tầng. Ví dụ JSON trong API chưa phải dữ liệu phát hành. Giữ README_TEMPLATE.md đến khi có kết quả thật. Gửi báo cáo từng task cho Coordinator để cập nhật AI_LOG.md. Không tự mở rộng Garage, animation đồng thời hoặc Editor P2.
