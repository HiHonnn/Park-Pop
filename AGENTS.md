# AGENTS.md — Park & Pop Prototype

## Bối cảnh
- Bài cá nhân Game Builder của VNGGames Launchpad; Unity 6.3 LTS (6000.3.10f1), C#, Unity Web, hình ảnh 2.5D.
- Hạn nộp 17:00 ngày 18/12/2026 (GMT+7); mục tiêu sẵn sàng nộp 12:00 cùng ngày. Khoảng 36 giờ làm việc của chủ dự án, điều chỉnh theo thời gian thực còn lại.
- Bắt buộc: đúng cơ chế chính, thắng/thua/chơi lại, 5 màn khó dần, dữ liệu màn tách code, repo công khai, link Web chơi được, README một trang và 5–15 dòng nhật ký AI thực tế.
- Garage, booster, tự sinh màn và animation đồng thời không thuộc MVP.
- Toàn bộ hình ảnh ưu tiên tự tạo bằng Codex thông qua code Unity; không tải asset bên ngoài hoặc trích xuất từ game gốc. Art Direction và Asset Pipeline là tài liệu chính thức.

## Đọc trước khi làm
Đọc `Docs/GAME_DESIGN.md`, `Docs/ARCHITECTURE.md`, `Docs/API_CONTRACT.md`, `Docs/TASKS.md` và tài liệu liên quan đến task. Với hình ảnh đọc thêm `Docs/ART_DIRECTION.md` và `Docs/ASSET_PIPELINE.md`. Chủ dự án duyệt thay đổi luật và contract. Không xem cấu hình minh họa hoặc ước tính là kết quả kiểm thử.

## Quy tắc làm việc
- Trao đổi, báo cáo, tài liệu bằng tiếng Việt; tên class, method, biến, đường dẫn và trường JSON bằng tiếng Anh. Một task được giao mỗi lần; xác định file sở hữu, dependency và điều kiện nghiệm thu.
- Domain là C# thuần; không phụ thuộc UnityEngine, GameObject, animation, physics, hệ thống file hoặc input ngẫu nhiên. Solver và gameplay dùng chung hàm chuyển trạng thái.
- ID xe ổn định, không dùng lại trong cùng màn. Không sửa trạng thái đầu vào khi mô phỏng. Tách cấu hình màn khỏi trạng thái runtime.
- Một gameplay scene. Giữ file `.meta`. Presentation sở hữu Scene và gameplay prefab; Art chỉ tạo asset/prefab hình ảnh trong thư mục riêng. Chỉ Release sửa Packages/ProjectSettings sau khi phối hợp.
- Dùng branch/worktree riêng cho task ghi code song song nếu có thể. Task phụ thuộc bắt đầu từ commit đã tích hợp. Không reset, ghi đè hay âm thầm merge công việc khác. Chủ dự án review diff và test trên Unity checkout chính.
- Không sao chép code/hình ảnh game gốc. Không tự tải tài nguyên bên ngoài. Nếu có ngoại lệ về sau, cần chủ dự án duyệt và ghi nguồn/license. Không thêm dependency không cần thiết.
- Công cụ tạo asset chỉ chạy trong Editor, có thể chạy lại an toàn, không ghi đè asset chỉnh tay, không sửa Scene hoặc Domain. Giữ GUID/.meta của asset đã sử dụng.
- Không tuyên bố compile, test, build, deploy, playtest hoặc render thành công nếu chưa thực hiện. Ghi đóng góp AI và chỉnh sửa/kiểm tra thật vào AI_LOG.md.

## Báo cáo hoàn thành
Task ID; trạng thái (xong/bị chặn/cần review); branch/commit gốc; file thay đổi; giải pháp; kiểm chứng thực sự đã chạy và kết quả; vấn đề còn lại; thao tác Unity Editor cần chủ dự án làm; task được mở khóa. Không tự bắt đầu task ngoài phạm vi.
