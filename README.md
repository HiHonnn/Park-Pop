# Park & Pop

Game Builder · VNGGames Launchpad · Bài cá nhân. Web và mã nguồn chưa có URL công khai.

**Park & Pop** là game giải đố với sáu màn chơi. Chọn xe có đường ra để đưa xe vào bãi. Ba xe cùng màu sẽ biến mất. Dọn sạch sân và bãi để thắng. Nếu cả bảy chỗ vẫn đầy sau khi ghép, bạn thua.

## 1. Vì sao chọn game này?

Mỗi lượt cần tính cả đường đi lẫn chỗ trống. Khi chỉ còn hai ô, có nên lấy xe khác màu để mở đường cho chiếc còn thiếu của bộ ba?

## 2. Đã làm được/chưa làm được gì?

Màn 6 có xe chạy ngang. Game lưu tiến độ, chấm sao theo thời gian và cho phép tắt âm thanh ở sảnh. [Báo cáo Upgrade 05](Docs/UPGRADE_05_REPORT.md) ghi kết quả trước khi đổi tên game, gồm 428 ca EditMode, 56 ca Play Mode và sáu màn trên Chrome, Edge. Bản Web thử còn bảy lỗi trong báo cáo build và đôi khi mất tiếng nhấn Chơi đầu tiên.

Chữ phụ còn nhỏ ở 640×360. Cảnh báo shader và WebGL chưa cản trở các lượt chơi. Chưa thử trên điện thoại thật.

## 3. Vì sao màn 5 khó hơn màn 1?

| Màn | Bàn | Xe | Màu | Đi được ngay | Ô khay tối đa trong chuỗi mẫu |
|---|---|---|---|---|---|
| 1 | 5×5 | 6 | 2 | 6/6 | 2/7 ô |
| 5 | 9×9 | 24 | 5 | 3/24 | 6/7 ô |

Màn 5 dự kiến khó hơn vì phải mở đường đúng thứ tự. Từ trạng thái sau lượt 11 của [chuỗi thắng mẫu](Docs/LEVEL_RESULTS.md), 22/25 cặp nước tiếp theo làm đầy khay. Chưa có số liệu người chơi.

## 4. Nếu thêm một tuần, làm gì trước?

Quan sát người mới chơi, ghi số lần thử lại và nước làm đầy khay để điều chỉnh vị trí xe chắn đường.

## Chạy và thêm màn

- **Unity 6.3 LTS** · Dùng `6000.3.10f1`, mở [Gameplay](Assets/_Game/Scenes/Gameplay.unity) và nhấn Play. Tên trên màn hình bắt đầu và trong Player Settings → Product Name là **Park & Pop**.
- **Web** · Cài Web Build Support. Trong Build Profiles → Web, chỉ bật Gameplay rồi chọn Build And Run. Qua HTTP, trả `Content-Encoding: br` cho tệp Brotli và `Content-Type: application/wasm` cho `.wasm.br`.
- **Thêm màn** · Trong `Tools/Park & Pop/Solver/Level Editor`, chỉ mở và lưu JSON nháp ngoài `Assets` và `Resources`. Đặt `id` và `order` riêng, chọn **Kiểm tra** rồi **Giải và replay**. Chọn **Lưu bản mới**, chép tệp vào [Resources/Levels](Assets/_Game/Resources/Levels/). Chạy **Validate All Levels** và **Solve All Levels** từ menu Solver rồi build lại Web.

## Nguồn tài nguyên

Codex tạo xe và vật liệu bằng [công cụ tạo xe](Assets/_Game/Editor/Art/CarMatchArtGenerator.cs). Chủ dự án duyệt tích hợp. [Phông chữ của dự án](Assets/_Game/Scripts/UI/CarMatchRound.ttf) tự dựng bằng mã, 235 glyph tại `b518532`. [Package Unity](Packages/manifest.json) gồm URP, Input System và uGUI. [Nhật ký AI](AI_LOG.md).
