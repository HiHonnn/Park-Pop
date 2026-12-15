# Quy trình Codex tự tạo asset

## Phương án chính
Codex viết C# Editor Tool để tạo tài nguyên thực sự trong Unity: mesh `.asset` hoặc primitive ghép, material `.mat`, visual prefab `.prefab`, texture/sprite PNG nếu cần. Không yêu cầu AI tạo ảnh trực tiếp, không phụ thuộc Text-to-3D, Blender, API trả phí hoặc model tải ngoài. Với hình ảnh 2D đơn giản, tạo PNG bằng Texture2D/EncodeToPNG hoặc code vẽ hình; import sprite bằng Editor. Tạo hình phức tạp bằng công cụ chuyên biệt chỉ khi chủ dự án duyệt và công cụ thực sự có sẵn. Không tuyên bố Codex đã tạo/render asset trước khi chạy công cụ và xem kết quả.

## Contract giữa Art và Presentation (đề xuất, duyệt tại F01)
- 1 ô grid = 1 Unity unit mặc định; world (x,0,y), +Y lên, +Z là hướng đầu xe. Pivot root tại tâm ô trên mặt đất; local rotation identity, scale 1.
- CarVisual footprint mục tiêu khoảng 0.70 x 0.82 unit trên XZ, cao khoảng 0.45; toàn bộ chi tiết phải nằm gọn, ưu tiên khoảng trống để rẽ 90 độ. Kiểm tra cả lúc xoay và góc camera. Đây là thông số khởi đầu, không phải luật Domain.
- CarVisual chỉ chứa MeshRenderer/MeshFilter hoặc child primitives; không chứa gameplay script, Rigidbody hoặc collider. Nếu dùng CreatePrimitive, bỏ collider tự sinh. Presentation sở hữu CarRoot, CarView, collider chọn xe và VisualRoot; quay/lắc VisualRoot hoặc root theo cách không đổi logic.
- Thân xe có renderer/slot riêng nhận màu. Tạo năm shared material theo palette; Presentation gán sharedMaterial hoặc MaterialPropertyBlock phù hợp, không gọi renderer.material liên tục. Kính/bánh/đèn dùng material chung; không recolor tất cả xe cùng lúc do sửa shared asset ngoài ý muốn.
- Tường, road, exit, holder là visual prefab; Presentation spawn theo JSON và position. Art không tự sửa Gameplay Scene. Holder slot theo vị trí View xác định, luôn có đủ 7 slot; xe vào khay có thể scale riêng.

## Danh sách asset cần tạo
| Asset | Kỹ thuật | Mức |
|---|---|---|
| CarVisual | Thân + cabin + kính + 4 bánh bằng primitive hoặc mesh bo góc đơn giản | P0 |
| CarBody materials | 5 màu, URP shader tương thích Web | P0 |
| RoadTile / WallVisual | Cube/plane hoặc mesh đơn giản | P0 |
| ExitVisual | Vạch/mũi tên tự tạo | P0 |
| HolderSlotVisual | Khối/nền ô chứa, 7 ô do Presentation bố trí | P0 |
| UI icons | Restart, Next, Retry, Check, Close; code vẽ PNG/sprite hoặc hình UGUI | P1 |
| Background | Material phẳng hoặc gradient texture nhỏ | P1 |
| Match VFX | Particle/scale/pop đơn giản, không ảnh ngoài | P1 |
| GarageVisual | Chỉ khi Garage được duyệt sau release candidate | P2 |

## Công cụ Editor
Tên đề xuất: `CarMatchArtGenerator.cs`, đặt `Assets/_Game/Editor/Art/`. Menu `Tools/Car Match/Art/Generate Base Assets` và tùy chọn `Open Preview` nếu đủ giờ. Sinh asset vào `Assets/_Game/Art/Generated/` (Meshes, Materials, Textures, Sprites), prefab hình ảnh vào `Assets/_Game/Prefabs/Art/`. Không đưa UnityEditor vào runtime, không chỉnh Packages/ProjectSettings, Scene hoặc file module khác.

- Dùng AssetDatabase/PrefabUtility chỉ trong Editor, đường dẫn cố định. Tạo asset mới khi chưa có; chạy lại không xóa/ghi đè asset chỉnh tay hoặc phá GUID. Với cập nhật, báo rõ diff, giữ reference và cần chủ dự án duyệt nếu thay asset có sẵn. Không xóa thư mục Generated hàng loạt.
- Kiểm tra shader URP có sẵn; nếu không tìm thấy báo lỗi rõ, không tự cài package. Mesh tự sinh cần normals/bounds đúng; tránh nhiều polygon/texture lớn. PNG icon nhỏ, alpha trong suốt khi cần, import Sprite (2D and UI) đúng settings. Không cần texture cho thân xe nếu material đủ.
- Chủ dự án chạy menu, xem preview bằng camera Unity, kiểm tra model/palette, chụp screenshot cho Codex nếu không có quyền xem Editor. Chỉ báo pass khi đã kiểm tra thật. Commit source generator, asset và `.meta`. Không commit Library hoặc build cache. Bản Web dùng asset đã sinh, không chạy Editor Tool.

## Thời lượng và nghiệm thu
A01 tối đa 1 giờ owner: tạo visual tối thiểu; A02 tối đa 1 giờ owner: tích hợp/chỉnh hình ảnh và test Web. Nếu A01 chậm, dùng cube từ V01; không chặn Core/Presentation. Có thể chuyển giờ E01 (Editor tùy chọn) sang art nếu đã có Solver và bản nộp ổn định, không lấy giờ buffer.

A01 đạt khi có model một kiểu với 5 màu, road/wall/holder/exit, đúng pivot/forward/footprint, không có gameplay logic. A02 đạt khi gắn vào game, dễ phân biệt màu, không lỗi material/mesh, không regression khi click/di chuyển/match và Web chạy thật. Test A01–A05 trong TEST_CASES.md.

## Prompt khởi tạo 07 – Art & Asset Pipeline
Bạn là Technical Artist phụ trách toàn bộ asset tự tạo của Car Match. Đọc AGENTS.md, GAME_DESIGN, ARCHITECTURE, API_CONTRACT, ART_DIRECTION, ASSET_PIPELINE và TASKS. Chỉ làm A01 sau khi F01/F02 và prefab contract được duyệt. Không tải model, texture, icon hay package bên ngoài. Không dùng asset game gốc.

Hãy viết Unity C# Editor Tool tạo một model xe đồ chơi 2.5D nguyên bản từ primitive hoặc mesh, năm material thân xe, kính/bánh/đèn, road, wall, exit và holder slot theo contract. Tạo asset/prefab thật bằng AssetDatabase/PrefabUtility, menu chạy lại an toàn, giữ GUID. Nếu bo góc tốn thời gian dùng primitive. Tách visual khỏi gameplay; không sửa Scene, Domain, Solver, Packages, ProjectSettings. Chỉ chỉnh Art/Generated, Prefabs/Art, Editor/Art. Nếu cần icon 2D thì đề xuất cách tự vẽ bằng code cho A02, không mở rộng A01.

Trước khi code báo file sẽ tạo và cách kiểm tra. Sau khi code báo cách chạy menu, asset dự kiến/đã sinh, kết quả compile/test thực tế, screenshot/kiểm tra còn thiếu và bước tích hợp cho Presentation. Không báo đã tạo asset nếu mới viết script chưa chạy Unity. Dừng sau A01.

## Ghi nhận nguồn và AI
Ghi asset nào được Codex tạo bằng code, phần chủ dự án kiểm tra/chỉnh, tên generator và đường dẫn. Ghi vào AI_LOG.md trong 5–15 dòng tổng của cả project; ghi Credits trong README. Nếu có ngoại lệ tài nguyên bên ngoài được duyệt (kể cả font có license riêng), ghi nguồn/license thực tế; không tự nhận toàn bộ asset đã được tạo nếu chưa làm.
