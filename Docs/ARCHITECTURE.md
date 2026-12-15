# Kiến trúc kỹ thuật

## Các module
- Domain: LevelDefinition, Cell, CarDefinition, PuzzleState, PuzzleRules, Pathfinder, MoveResolver, MoveResult. C# thuần, xác định (deterministic), không phụ thuộc UnityEngine. BFS kiểm tra đường đi; resolver là nguồn luật duy nhất.
- Data: JSON DTO có thể serialize, LevelRepository, LevelValidator; chuyển DTO thành domain definition. Unity TextAsset trong Resources/Levels. Sắp xếp theo order tường minh; từ chối trùng order/ID. Không truy cập hệ thống file tại runtime.
- Application: GameController quản lý state hiện tại và vòng đời (Loading, Playing, Resolving, Win, Lose), restart, next và điều phối view. Dùng generation token để bỏ qua callback thuộc phiên cũ.
- Presentation: BoardView, CarView, CarAnimator, HolderView, HUD/ResultPanel. Chuyển grid (x,y) thành world (x,0,y) với cùng origin và cell size. Camera Orthographic nghiêng, fit board và vùng UI an toàn; chọn xe bằng raycast, lọc layer collider, bỏ qua click UI. Animation đi theo đường BFS rồi đường hiển thị vào holder. Physics không quyết định gameplay.
- Art: tạo mesh, material, texture/sprite và visual prefab bằng Editor Tool; không sở hữu collider chọn xe, gameplay script hoặc logic. Presentation lắp visual prefab dưới VisualRoot. Xem ASSET_PIPELINE.
- Solver: DFS/backtracking, ghi nhớ state đã chứng minh thua, giới hạn tìm kiếm, trả chuỗi ID. Chỉ dùng transition Domain. Editor Tool hiện kết quả. Solver không nhất thiết nằm trong Web runtime.
- Editor: menu Validate All Levels / Solve All Levels; EditorWindow tạo grid tùy chọn sau bản ổn định. Tách script Editor khỏi Web compilation.
- Tests: EditMode cho domain/data/solver, PlayMode tích hợp nếu khả thi, test thủ công trình duyệt thật.

## Thư mục đề xuất
```
Assets/_Game/
  Scripts/Domain/
  Scripts/Data/
  Scripts/Application/
  Scripts/Presentation/
  Scripts/UI/
  Scripts/Solver/
  Editor/Art/
  Tests/EditMode/
  Tests/PlayMode/
  Resources/Levels/
  Scenes/
  Prefabs/Art/
  Art/Generated/
```
Chỉ dùng assembly definition khi giúp đơn giản dependency và test. Domain độc lập, test được; không tách class cho mọi trách nhiệm nhỏ.

## Tích hợp
Data → LevelDefinition đã kiểm tra → PuzzleState mới → GameController → MoveResolver → kết quả → view. Solver dùng cùng definition/state/resolver. Domain không tham chiếu data, application, editor hoặc view. Data và application có thể tham chiếu domain; editor/tests có thể tham chiếu runtime và solver. Một scene với board/UI sinh động theo dữ liệu. UI hỗ trợ web desktop nhúng dọc, resize/fullscreen.

## Đồng thời
MVP khóa input khi xử lý animation. Chưa cần slot reservation. Nếu nâng cấp đồng thời phải quy định thứ tự nhận thao tác, đặt trước đường/hiển thị va chạm, đặt trước khay, hiển thị match và hủy khi restart; không làm trước. Chủ dự án merge/test ở Unity checkout chính, tránh nhiều thread sửa Scene.
