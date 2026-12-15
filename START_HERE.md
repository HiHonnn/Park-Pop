# Bắt đầu tại đây

Sao chép nội dung thư mục này vào root Unity Git project của bạn (không đặt trong Assets). Đây là bộ tài liệu khởi động, không phải Unity project đã triển khai. Đọc GAME_DESIGN và API_CONTRACT; duyệt/chỉnh trước khi Codex viết code. Giữ README_TEMPLATE riêng đến khi biết kết quả thật.

Hai giờ đầu: tạo Unity project (Universal 3D), cài/kiểm tra Web module, Git, đưa docs vào root, xác nhận contract và build rỗng trên browser. Bắt đầu F01/F02 rồi C01. Không yêu cầu tất cả thread code ngay. Khi Core API tích hợp, mở Presentation, Level Design và Solver theo TASKS. Art có thể làm độc lập sau F01/F02 bằng prompt trong ASSET_PIPELINE; không đợi model để test logic.

Những giả định không do chủ dự án xác nhận (xe một ô, exit tường minh, ô tường, deadlock, animation tuần tự) là quyết định prototype, cần duyệt nhanh. JSON chỉ minh họa, chưa chạy. Không có asset game, code gameplay hoặc kết quả test trong gói.

## Prompt Coordinator
Bạn là Technical Coordinator của Car Match. Đọc AGENTS.md và toàn bộ Docs; kiểm tra project; rà mâu thuẫn, dependency, critical path; chốt API và prefab contract với tôi; phân file từng thread; chuẩn bị giao F01/F02/C01 và A01. Báo cáo bằng tiếng Việt, chưa viết gameplay code. Không đổi luật, không mở rộng Garage hoặc tính năng P2 trước bản ổn định.

## Prompt Core
Đọc AGENTS.md, GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS. Thực hiện C01 theo contract đã duyệt; giữ Domain C# thuần, không phụ thuộc hình ảnh. Báo file, test thực sự chạy, blocker và việc cần làm trong Unity. Không tự làm C02 nếu chưa được giao.
