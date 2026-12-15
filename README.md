# Car Match

Game Builder · VNGGames Launchpad · Bài cá nhân. Web và mã nguồn chưa có URL công khai.

Nhấp vào xe có đường ra. Khay tự nhóm màu và xóa bộ ba. Dọn sạch bàn và khay để thắng. Bạn thua nếu 7 ô vẫn đầy sau khi ghép.

## 1. Vì sao chọn game này?

Mỗi lượt cần tính cả đường đi lẫn chỗ trống. Khi chỉ còn hai ô, có nên lấy xe khác màu để mở đường cho chiếc còn thiếu của bộ ba?

## 2. Đã làm được/chưa làm được gì?

RC `aadf1fc` đạt 173/173 ca EditMode. Kiểm thử Web tự động cục bộ trên từng trình duyệt (Chrome, Edge) đã thắng 5 màn trong 69 lượt, thua màn 3 sau 7 lượt và chạy thêm 22 lượt trong iframe. Đã thử chơi lại giữa chuyển động, chuyển màn và toàn màn hình.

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

- **Unity 6.3 LTS** · Dùng `6000.3.10f1`, mở [Gameplay](Assets/_Game/Scenes/Gameplay.unity) và nhấn Play.
- **Web** · Cài Web Build Support. Trong Build Profiles → Web, chỉ bật Gameplay rồi chọn Build And Run. Qua HTTP, trả `Content-Encoding: br` cho tệp Brotli và `Content-Type: application/wasm` cho `.wasm.br`.
- **Thêm màn** · Trong `Tools/Car Match/Solver/Level Editor`, chỉ mở và lưu JSON nháp ngoài `Assets` và `Resources`. Đặt `id` và `order` riêng, chọn **Kiểm tra** rồi **Giải và replay**. Chọn **Lưu bản mới**, chép tệp vào [Resources/Levels](Assets/_Game/Resources/Levels/). Chạy **Validate All Levels** và **Solve All Levels** từ menu Solver rồi build lại Web.

## Nguồn tài nguyên

Codex tạo xe và vật liệu bằng [CarMatchArtGenerator](Assets/_Game/Editor/Art/CarMatchArtGenerator.cs). Chủ dự án duyệt tích hợp. [Car Match Round](Assets/_Game/Scripts/UI/CarMatchRound.ttf) tự dựng bằng mã, 235 glyph tại `b518532`. [Package Unity](Packages/manifest.json) gồm URP, Input System và uGUI. [Nhật ký AI](AI_LOG.md).
