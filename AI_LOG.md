# Nhật ký sử dụng AI

| Công việc | Công cụ | AI hỗ trợ | Điều chỉnh và kiểm tra thực tế |
|---|---|---|---|
| Thiết kế và F01 | ChatGPT, Codex | Tổ chức luật chơi, kiến trúc, hợp đồng API và phạm vi của từng nhóm | Chủ dự án chốt đường đi bốn hướng, khay bảy ô và phạm vi năm màn. Đã đồng bộ JSON mẫu với đặc tả. |
| F02 | Codex, Git, Unity CLI | Khởi tạo Git, cấu trúc dự án và kiểm tra Web Build Support | Build thử SampleScene, mở qua HTTP trên Chrome và ghi nhận cảnh báo shader. |
| C01 và A01 | Codex, Unity | Tạo mô hình dữ liệu bất biến, bộ kiểm tra JSON và công cụ sinh hình ảnh | Chạy 92 test, sửa kích thước bánh xe và đối chiếu GUID của năm prefab sau khi sinh lại. |
| C02, L01 và V01 | Codex, Unity | Tìm đường BFS, thiết kế ba màn đầu và dựng scene Gameplay | Đối chiếu 4.672 cấu hình tìm đường, 34 lượt trong bốn chuỗi và bố cục trên ảnh render. |
| C03 và V02 | Codex, Unity | Nhóm màu, ghép bộ ba, chọn xe và phản hồi khi bị chặn | Kiểm tra thứ tự khay, 121 ca EditMode và 39 điều kiện Play Mode bằng input ảo. |
| C04 | Codex, Unity | Giải quyết từng lượt và xét thắng, đầy khay, kẹt đường | 143 ca EditMode đạt. Replay ba đường thắng và một đường thua, kiểm tra xe thứ bảy tạo bộ ba. |
| V03 và L02 | Codex, Unity | Nối giao diện với trạng thái game, thêm màn 4 và 5 | Kiểm tra tám chuỗi gồm 99 lượt, trong đó có ba lần thua đầy khay ở màn 3–5. |
| S01 và S02 | Codex, Unity | Tạo Solver có giới hạn tìm kiếm và hai lệnh kiểm tra trong Editor | Replay năm lời giải qua MoveResolver tới Win trong 69 lượt. Phân biệt hết ngân sách với vô nghiệm. |
| Q01 | Codex, Unity Test Framework | Lập ma trận test và tự động hóa Play Mode | Chỉnh cách gửi chuột ảo trong batch. Kiểm tra click liên tục, restart khi đang chạy, Retry, Next và màn 6 trong bộ nhớ. |
| R01 và A02 | Codex, Unity, Chrome, Edge | Sửa resize Web, gắn CarVisual và dựng font Car Match Round bằng mã | So ảnh và mã băm font, kiểm tra bảy nhãn tiếng Việt. Đối chiếu 98 lượt trên mỗi trình duyệt từ bằng chứng Release. |
| Q02 | Codex, Unity | Tăng độ rõ chữ trên canvas 640×308 | So ảnh trước và sau, thử 10 vòng resize. Sửa phép thử focus để báo sự kiện cho cả Input System và UGUI. |
| E01 | Codex, Unity, Mono | Tạo Level Editor cho bản nháp và chặn ghi đè | Bổ sung 12 test. Mở cửa sổ từ menu trong batch, kiểm tra sửa ô, lưu, nạp lại, giải và replay. |
| Chuẩn bị R02 và hồi quy RC | Codex, Git, Node.js, Unity | Kiểm tra clone, tài nguyên, lịch sử, HTTP và test tại `aadf1fc` | Sửa nhận nhầm YAML, so năm mã băm Web đợt 6 và ảnh tám chuỗi. Đối chiếu tên, đạt 173 EditMode và 6 Play Mode. |
| Đóng gói Web và R03 | Codex, Unity, Chrome, Edge | Build từ cùng SHA, điều chỉnh tọa độ thử theo Q02, tạo ZIP và soạn README | QA đối chiếu 196 trạng thái khay và năm mã băm. Kiểm tra bảy liên kết README và 25 cặp nước ở màn 5. Còn cảnh báo WebGL, chưa thử host công khai. |
| [UPGRADE 01](Docs/UPGRADE_01_REPORT.md) | Codex, công cụ sinh ảnh, Unity, Chrome và Edge | Tạo hình Start, xe và bãi 3D, điều phối nhiều xe và đổi đích | Sửa nhịp phát input ảo. Đạt 223 EditMode và 21 Play Mode. Build Web hai lần để sửa lỗi sau đổi tab. Vẫn có thể tự chọn xe khi nhả chuột ở tab khác. |

Các lượt kiểm tra tự động do Codex thực hiện. Chưa có số liệu playtest trực tiếp của chủ dự án.
