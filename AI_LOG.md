# Nhật ký sử dụng AI

| Công việc | Công cụ | AI hỗ trợ | Điều chỉnh và kiểm tra thực tế |
|---|---|---|---|
| Thiết kế, F01 và F02 | ChatGPT, Codex, Git, Unity CLI | Tổ chức luật, API và phạm vi nhóm, tạo cấu trúc Git và kiểm tra Web Build Support | Chủ dự án chốt đường bốn hướng, bảy ô và năm màn. Đã đồng bộ JSON mẫu, build SampleScene và ghi cảnh báo shader khi mở qua HTTP trên Chrome. |
| C01 và A01 | Codex, Unity | Tạo mô hình dữ liệu bất biến, bộ kiểm tra JSON và công cụ sinh hình ảnh | Chạy 92 test, sửa kích thước bánh xe và đối chiếu GUID của năm prefab sau khi sinh lại. |
| C02, L01 và V01 | Codex, Unity | Tìm đường BFS, thiết kế ba màn đầu và dựng scene Gameplay | Đối chiếu 4.672 cấu hình tìm đường, 34 lượt trong bốn chuỗi và bố cục trên ảnh render. |
| C03, V02 và C04 | Codex, Unity | Chọn xe, nhóm màu, ghép ba, giải quyết lượt và xét kết quả | Kiểm tra thứ tự khay, 121 EditMode và 39 điều kiện Play Mode với input ảo. Sau C04 đạt 143 EditMode, replay ba thắng và một thua gồm lượt thứ bảy. |
| V03 và L02 | Codex, Unity | Nối giao diện với trạng thái game, thêm màn 4 và 5 | Kiểm tra tám chuỗi gồm 99 lượt, trong đó có ba lần thua đầy khay ở màn 3–5. |
| S01 và S02 | Codex, Unity | Tạo Solver có giới hạn tìm kiếm và hai lệnh kiểm tra trong Editor | Replay năm lời giải qua MoveResolver tới Win trong 69 lượt. Phân biệt hết ngân sách với vô nghiệm. |
| Q01 và Q02 | Codex, Unity Test Framework | Lập ma trận, tự động hóa Play Mode và tăng độ rõ chữ ở 640×308 | Chỉnh chuột ảo trong batch và báo focus cho Input System, UGUI. Kiểm click liên tục, restart, Retry, Next, màn 6 trong RAM, so ảnh và thử 10 vòng resize. |
| R01 và A02 | Codex, Unity, Chrome, Edge | Sửa resize Web, gắn CarVisual và dựng font Car Match Round bằng mã | So ảnh và mã băm font, kiểm tra bảy nhãn tiếng Việt. Đối chiếu 98 lượt trên mỗi trình duyệt từ bằng chứng Release. |
| E01 | Codex, Unity, Mono | Tạo Level Editor cho bản nháp và chặn ghi đè | Bổ sung 12 test. Mở cửa sổ từ menu trong batch, kiểm tra sửa ô, lưu, nạp lại, giải và replay. |
| Chuẩn bị R02 và hồi quy RC | Codex, Git, Node.js, Unity | Kiểm tra clone, tài nguyên, lịch sử, HTTP và test tại `aadf1fc` | Sửa nhận nhầm YAML, so năm mã băm Web đợt 6 và ảnh tám chuỗi. Đối chiếu tên, đạt 173 EditMode và 6 Play Mode. |
| Đóng gói Web và R03 | Codex, Unity, Chrome, Edge | Build từ cùng SHA, điều chỉnh tọa độ thử theo Q02, tạo ZIP và soạn README | QA đối chiếu 196 trạng thái khay và năm mã băm. Kiểm tra bảy liên kết README và 25 cặp nước ở màn 5. Còn cảnh báo WebGL, chưa thử host công khai. |
| [UPGRADE 01](Docs/UPGRADE_01_REPORT.md) | Codex, công cụ sinh ảnh, Unity, Chrome và Edge | Tạo hình Start, xe và bãi 3D, điều phối nhiều xe và đổi đích | Sửa nhịp phát input ảo. Đạt 223 EditMode và 21 Play Mode. Build Web hai lần để sửa lỗi sau đổi tab. Vẫn có thể tự chọn xe khi nhả chuột ở tab khác. |
| [UPGRADE 02](Docs/UPGRADE_02_REPORT.md) | Codex, Unity, Node.js, Chrome và Edge | Nối sảnh, điểm sao, hiệu ứng, Dashboard và Visual Replay, sửa lỗi chọn xe sau đổi tab | Bổ sung CanvasRenderer cho biểu tượng khóa, kiểm 69 lệnh demo không ghi tiến độ. Đạt 290 EditMode và 34 Play Mode. Đóng gói một lần và đối chiếu hai đường đổi tab trên cùng gói. |
| [UPGRADE 03](Docs/UPGRADE_03_REPORT.md) | Codex, Mono, Unity, Node.js, Chrome và Edge | Thêm màn 06, đèn, giao thông, chấm giờ, lưu v2, HUD và Replay. Sửa cảnh báo lưu, hướng xe và test ô chung theo BFS. | Kiểm 425 EditMode, 49 Play Mode, 87 lệnh Replay và 07 bằng JSON. Tiếp tục build bị ngắt, kiểm một gói trên hai trình duyệt. QA đối chiếu 24 ca đổi tab và 40 kết quả cuối màn. Phát lại mốc bấm để xác minh giới hạn bảy lệnh. |
| [UPGRADE 04](Docs/UPGRADE_04_REPORT.md) | Codex, Unity, Node.js, Chrome và Edge | Căn thẻ, sao và chữ, đèn trắng, sọc chắn, cắt xe ngang và bóng | Sửa bóng Mobile RP rồi đo lại 344 cặp, kiểm sinh lại 84 tệp. Đạt 425 EditMode và 49 Play Mode. Một gói Web, sửa kịch bản xe bị chắn và thao tác Tiếp quá sớm, kiểm 24 lần đổi tab. Còn cảnh báo cache. |

Các lượt kiểm tra tự động do Codex thực hiện. Chưa có số liệu playtest trực tiếp của chủ dự án.
