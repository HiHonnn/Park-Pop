# Kiến trúc kỹ thuật

> **Upgrade 03** · Áp dụng [kế hoạch mục 3–12](CARMATCH_UPGRADE_03.md), [API 1.3](API_CONTRACT.md) và [phân công](UPGRADE_03_STATUS.md). Tính giờ từ lệnh hợp lệ đầu tới xe cuối vào ô, giữ sao cũ, thêm màn Nhường đường bằng JSON. Giao thông chỉ điều phối hiển thị. Kiểm T01–T26 trước bàn giao. Chỉ 00 tích hợp vào upgrade/03-integration. Các đợt dưới đây là lịch sử.

> **Upgrade 02** · Áp dụng [kế hoạch II và III](CARMATCH_UPGRADE_02.md), [quyền ghi và tiến độ](UPGRADE_02_STATUS.md) cùng [hợp đồng 1.2](API_CONTRACT.md). Chơi vào sảnh. Sao theo lệnh thắng. Demo chỉ trong Editor. Các đợt trước là lịch sử. Chỉ 00 tích hợp vào upgrade/02-integration.

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · GameController quản lý phiên, thứ tự lệnh, state dự kiến và phiên bản đã trình diễn. Presentation điều phối quyền chiếm ô, đường đi và đích. Domain cung cấp ParkingLayout và đường hiển thị, giữ nguyên luật. Bãi đỗ 3D thay HolderView Canvas. Mục Đồng thời bên dưới là lịch sử MVP. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

## Các module
- Domain: LevelDefinition, Cell, CarDefinition, PuzzleState, PuzzleRules, Pathfinder, HolderRules, MoveResolver, MoveResult. C# thuần, xác định (deterministic), không phụ thuộc UnityEngine. BFS kiểm tra đường đi; resolver là nguồn luật duy nhất.
- Data: JSON DTO có thể serialize, LevelRepository, LevelValidator; chuyển DTO thành domain definition. Unity TextAsset trong Resources/Levels. Sắp xếp theo order tường minh; từ chối trùng order/ID. Không truy cập hệ thống file tại runtime.
- Application: GameController quản lý state hiện tại và vòng đời (Loading, Playing, Resolving, Win, Lose), restart, next và điều phối view. Dùng generation token để bỏ qua callback thuộc phiên cũ.
- Presentation: BoardView, CarView, CarAnimator, HolderView, HUD/ResultPanel. Chuyển grid (x,y) thành world (x,0,y) với cùng origin và cell size. Camera Orthographic nghiêng, fit board và vùng UI an toàn; nhận click/tap bằng Input System, chọn xe bằng raycast, lọc layer collider, bỏ qua click UI. Animation đi theo đường BFS rồi đường hiển thị vào holder. Physics không quyết định gameplay.
- Art: tạo mesh, material, texture/sprite và visual prefab bằng Editor Tool; không sở hữu collider chọn xe, gameplay script hoặc logic. Presentation lắp visual prefab dưới VisualRoot. Xem ASSET_PIPELINE.
- Solver: DFS/backtracking, ghi nhớ state đã chứng minh thua, giới hạn tìm kiếm, trả chuỗi ID. Chỉ dùng transition Domain. Editor Tool hiện kết quả. Solver chỉ dùng trong Editor ở v1.
- Editor: menu Validate All Levels / Solve All Levels; EditorWindow tạo grid tùy chọn sau bản ổn định. Tách script Editor khỏi Web compilation.
- Tests: EditMode cho domain/data/solver, PlayMode tích hợp nếu khả thi, test thủ công trình duyệt thật.

## Thư mục Foundation
```
Assets/_Game/
  Scripts/Domain/
  Scripts/Data/
  Scripts/Application/
  Scripts/Presentation/
  Scripts/UI/
  Scripts/Solver/
  Editor/Art/
  Editor/Solver/
  Tests/EditMode/{Domain,Data,Solver,Integration}/
  Tests/PlayMode/
  Resources/Levels/
  Scenes/
  Prefabs/Art/
  Art/Generated/
```
Git giữ thư mục lá bằng `.gitkeep` và giữ nguyên mọi `.meta` do Unity tạo. Đường dẫn và quyền ghi theo [THREADS.md](THREADS.md).

## Assembly và namespace

- C01 tạo `CarMatch.Domain.asmdef` (noEngineReferences) và `CarMatch.Data.asmdef` (tham chiếu Domain), ở đúng thư mục module. Namespace trùng tên assembly. Nếu cần dùng Newtonsoft.Json, Data tham chiếu DLL sẵn có, không đổi Packages.
- S01 dùng `CarMatch.Solver` phụ thuộc Domain, chỉ Editor và không dùng UnityEngine. Công cụ Editor/Solver gọi Solver và Data. Tách Editor/Art, không tham chiếu Solver.
- Presentation dùng namespace `CarMatch.Application`, `CarMatch.Presentation`, `CarMatch.UI`. V01 có thể dùng assembly mặc định và placeholder. Nếu tách assembly cho test tích hợp, giữ phụ thuộc một chiều và tránh tham chiếu ngược vào Assembly-CSharp.
- Mỗi nhóm EditMode sở hữu một test asmdef `CarMatch.Tests.EditMode.<TênThưMục>`, chỉ Editor, bật Test Assemblies, tham chiếu module cần kiểm tra. QA quản lý `CarMatch.Tests.PlayMode` khi có test PlayMode. Không tạo asmdef chung trên toàn bộ Scripts/Tests. Chỉ tạo khi task cần.

## Tích hợp
Data → LevelDefinition đã kiểm tra → PuzzleState mới → GameController → MoveResolver → kết quả → view. Solver dùng cùng definition/state/resolver. Domain không tham chiếu data, application, editor hoặc view. Data và application có thể tham chiếu domain; editor/tests có thể tham chiếu runtime và solver. Một scene với board/UI sinh động theo dữ liệu. UI hỗ trợ web desktop nhúng dọc, resize/fullscreen.

## Đồng thời
MVP khóa input khi xử lý animation. Chưa cần slot reservation. Nếu nâng cấp đồng thời phải quy định thứ tự nhận thao tác, đặt trước đường/hiển thị va chạm, đặt trước khay, hiển thị match và hủy khi restart; không làm trước. Chủ dự án merge/test ở Unity checkout chính, tránh nhiều thread sửa Scene.
