# Quy trình Codex tự tạo asset

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · Cho phép hình nguyên bản tạo bằng AI ở ngoài Assets trước khi import Sprite. Giữ GUID, pivot, Body và material. Bảy vạch đỗ trong world thay UI HolderSlotVisual. Không tải tài nguyên ngoài. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

## Phương án chính
Codex viết C# Editor Tool để tạo tài nguyên thực sự trong Unity: mesh `.asset` hoặc primitive ghép, material `.mat`, visual prefab `.prefab`, texture/sprite PNG nếu cần. Không yêu cầu AI tạo ảnh trực tiếp, không phụ thuộc Text-to-3D, Blender, API trả phí hoặc model tải ngoài. Với hình ảnh 2D đơn giản, tạo PNG bằng Texture2D/EncodeToPNG hoặc code vẽ hình; import sprite bằng Editor. Tạo hình phức tạp bằng công cụ chuyên biệt chỉ khi chủ dự án duyệt và công cụ thực sự có sẵn. Không tuyên bố Codex đã tạo/render asset trước khi chạy công cụ và xem kết quả.

## Contract giữa Art và Presentation · v1.0
- 1 ô grid = 1 Unity unit mặc định; world (x,0,y), +Y lên, +Z là hướng đầu xe. Pivot root tại tâm ô trên mặt đất; local rotation identity, scale 1.
- CarVisual footprint mục tiêu khoảng 0.70 x 0.82 unit trên XZ, cao khoảng 0.45; toàn bộ chi tiết phải nằm gọn, ưu tiên khoảng trống để rẽ 90 độ. Kiểm tra cả lúc xoay và góc camera. Đây là thông số khởi đầu, không phải luật Domain.
- CarVisual chỉ chứa MeshRenderer/MeshFilter hoặc child primitives; không chứa gameplay script, Rigidbody hoặc collider. Nếu dùng CreatePrimitive, bỏ collider tự sinh. Presentation sở hữu CarRoot, CarView, collider chọn xe và VisualRoot; quay/lắc VisualRoot hoặc root theo cách không đổi logic.
- `CarVisual/Body` là child trực tiếp mang MeshRenderer với slot 0 cho màu thân. Cabin/kính/bánh/đèn dùng renderer riêng. Năm file `Art/Generated/Materials/CarBody_<Color>.mat` theo đúng tên màu trong API. Presentation gán sharedMaterial theo xe, không sửa shared asset khi chơi.
- Đặt `CarVisual.prefab`, `RoadTile.prefab`, `WallVisual.prefab`, `ExitVisual.prefab` và `HolderSlotVisual.prefab` tại `Assets/_Game/Prefabs/Art/`. Visual không có logic hoặc collider. Road, wall và exit dùng cùng quy ước grid với xe. Exit hướng +Z tại rotation identity, Presentation xoay theo biên.
- `HolderSlotVisual` là prefab UGUI với RectTransform và Image, pivot (0.5,0.5), raycastTarget=false. Không tạo Canvas, EventSystem hoặc layout. HolderView của Presentation quản lý Canvas, tạo 7 slot và đặt biểu tượng theo đúng thứ tự `HolderCarIds`, kể cả khi ID không tăng dần. V01/V03 dùng Image màu tạm nếu thiếu Art. Art không chỉnh gameplay scene.

## Danh sách asset cần tạo
| Asset | Kỹ thuật | Mức |
|---|---|---|
| CarVisual | Thân + cabin + kính + 4 bánh bằng primitive hoặc mesh bo góc đơn giản | P0 |
| CarBody materials | 5 màu, URP shader tương thích Web | P0 |
| RoadTile / WallVisual | Cube/plane hoặc mesh đơn giản | P0 |
| ExitVisual | Vạch/mũi tên tự tạo | P0 |
| HolderSlotVisual | Nền Image UGUI, 7 ô do Presentation bố trí | P0 |
| UI icons | Restart, Next, Retry, Check, Close; code vẽ PNG/sprite hoặc hình UGUI | P1 |
| Background | Material phẳng hoặc gradient texture nhỏ | P1 |
| Match VFX | Particle/scale/pop đơn giản, không ảnh ngoài | P1 |
| GarageVisual | Chỉ khi Garage được duyệt sau release candidate | P2 |

## Công cụ Editor
Tên file `CarMatchArtGenerator.cs`, đặt `Assets/_Game/Editor/Art/`. Menu `Tools/Park & Pop/Art/Generate Base Assets` và tùy chọn `Open Preview` nếu đủ giờ. Sinh asset vào `Assets/_Game/Art/Generated/` (Meshes, Materials, Textures, Sprites), prefab hình ảnh vào `Assets/_Game/Prefabs/Art/`. Không đưa UnityEditor vào runtime, không chỉnh Packages/ProjectSettings, Scene hoặc file module khác.

- Dùng AssetDatabase/PrefabUtility chỉ trong Editor, đường dẫn cố định. Tạo asset mới khi chưa có; chạy lại không xóa/ghi đè asset chỉnh tay hoặc phá GUID. Với cập nhật, báo rõ diff, giữ reference và cần chủ dự án duyệt nếu thay asset có sẵn. Không xóa thư mục Generated hàng loạt.
- Kiểm tra shader URP có sẵn; nếu không tìm thấy báo lỗi rõ, không tự cài package. Mesh tự sinh cần normals/bounds đúng; tránh nhiều polygon/texture lớn. PNG icon nhỏ, alpha trong suốt khi cần, import Sprite (2D and UI) đúng settings. Không cần texture cho thân xe nếu material đủ.
- Chủ dự án chạy menu, xem preview bằng camera Unity, kiểm tra model/palette, chụp screenshot cho Codex nếu không có quyền xem Editor. Chỉ báo pass khi đã kiểm tra thật. Commit source generator, asset và `.meta`. Không commit Library hoặc build cache. Bản Web dùng asset đã sinh, không chạy Editor Tool.

## Đèn xe mặc định sau Upgrade 04

Mở `Assets/_Game/Prefabs/Art/CarVisual.prefab` trong Prefab Mode. Giữ `Body/ReadyLights` tắt. Chọn một trong bốn khối đèn dưới `Body`, mở material ở cuối Inspector rồi chỉnh **Surface Inputs → Emission → HDR**. Chọn màu và kéo **Intensity**. Để chỉnh kích thước và vị trí từng khối, dùng Transform ngay trên khối đó.

| Khối | Material trong `Assets/_Game/Art/Generated/Materials` | Mức xem trong prefab |
|---|---|---|
| HeadlightLeft, HeadlightRight | HeadlightLens.mat | Đèn trắng khi xe đã sẵn sàng |
| TailLightLeft, TailLightRight | BrakeLens.mat | Đèn đỏ khi phanh hết mức |

Hai bên cùng cặp và mọi màu xe dùng chung material. Base Map là màu kính khi tắt. Xe chạy ngang dùng vật liệu riêng. Không bật Bloom hoặc thêm nguồn sáng. Giữ dấu chọn Emission để shader hỗ trợ phát sáng. Lưu bằng Ctrl+S.

Trong game, CarView chỉnh `_EmissionColor` qua MaterialPropertyBlock của từng mặt kính. Xe bị chặn hoặc đã đỗ có mức phát sáng bằng 0. Khi mở đường, đèn trước tăng đến 100%, đèn sau đến 20% mức HDR. Xe chạy giữ đèn, xe phanh tăng đèn sau đến 100%. Có thể tinh chỉnh HDR ngay trong Play Mode, thay đổi trên material có thể được giữ khi thoát. Thử màn 5 khi mở đường và màn 6 khi chờ xe ngang.

## Quầng đèn cũ để đối chiếu trong Prefab Mode

Các bước sau chỉ dùng để xem lại lớp quầng cũ. CarView luôn tắt lớp này khi khởi tạo xe trong game.

1. Thoát Play Mode. Mở `Assets/_Game/Prefabs/Art/CarVisual.prefab`, chọn `Body → ReadyLights` và bật đối tượng để xem trước. Chọn `RearLights` bên dưới nếu chỉnh đèn sau.
2. Dùng bảng **Quầng đèn trước** hoặc **Quầng đèn sau** trong Inspector. Có thể mở bảng riêng tại **Tools → Park & Pop → Art → Chỉnh quầng đèn**. Bảng chỉ hoạt động với prefab, mesh và material của xe chính.
3. Chọn **Đối xứng** để chỉnh hai bên cùng lúc, hoặc **Trái** hay **Phải** để chỉnh riêng. Khi nhập số ở chế độ đối xứng, bên phải là mẫu. Thay đổi tiếp theo sẽ phản chiếu cả vị trí, kích thước và độ sáng sang trái.
4. Kéo chấm xanh trong Scene trên mặt XZ hoặc nhập X ngang, Y cao, Z dọc theo Body. Chỉnh chiều rộng X và chiều dài Z của quầng. Giữ Y cao hơn mặt kính một chút để tránh nhấp nháy. Giữ nguyên Transform của ReadyLights vì đèn sau cũng nằm dưới nó.
5. Độ sáng 0 ẩn quầng, 1 dùng mức gốc, trên 1 tăng sáng chủ yếu ở rìa nếu tâm đã trắng. Dùng **Ctrl+Z** để hoàn tác hoặc **Mặc định U4** để đưa các thông số bên đang chọn về giá trị gốc.
6. Bấm **Lưu quầng đèn** cho cặp đang chỉnh trước khi chuyển sang cặp kia. Tắt lại ReadyLights rồi lưu prefab. Kiểm tra xe bị chặn và xe vừa được mở đường ở màn 5, xe phanh ở màn 6.

Thay đổi áp dụng cho mọi màu xe. Công cụ sửa hai vùng bốn đỉnh trên mesh tương ứng trong `Art/Generated/Meshes`. Lần đầu chỉnh độ sáng khác 1, công cụ dùng màu đỉnh và chuyển material cùng tên trong `Art/Generated/Materials` sang URP Particles/Unlit để nhân với texture và màu động của xe. Giữ cả mesh và material khi đưa thay đổi vào Git. Nút mặc định phục hồi hình dạng và độ sáng, vẫn giữ shader hỗ trợ màu đỉnh.

## Thời lượng và nghiệm thu
A01 tối đa 1 giờ owner: tạo visual tối thiểu; A02 tối đa 1 giờ owner: tích hợp/chỉnh hình ảnh và test Web. Nếu A01 chậm, dùng cube từ V01; không chặn Core/Presentation. Có thể chuyển giờ E01 (Editor tùy chọn) sang art nếu đã có Solver và bản nộp ổn định, không lấy giờ buffer.

A01 đạt khi có model một kiểu với 5 màu, road/wall/holder/exit, đúng pivot/forward/footprint, không có gameplay logic. A02 đạt khi gắn vào game, dễ phân biệt màu, không lỗi material/mesh, không regression khi click/di chuyển/match và Web chạy thật. Test A01–A05 trong TEST_CASES.md.

## Bàn giao A01
Dùng prompt 07 tại [THREADS.md](THREADS.md). Kiểm tra A01–A03 ở mức asset. A04–A05 cần bản tích hợp gameplay và Web.

## Ghi nhận nguồn và AI
Ghi asset nào được Codex tạo bằng code, phần chủ dự án kiểm tra/chỉnh, tên generator và đường dẫn. Ghi vào AI_LOG.md trong 5–15 dòng tổng của cả project; ghi Credits trong README. Nếu có ngoại lệ tài nguyên bên ngoài được duyệt (kể cả font có license riêng), ghi nguồn/license thực tế; không tự nhận toàn bộ asset đã được tạo nếu chưa làm.
