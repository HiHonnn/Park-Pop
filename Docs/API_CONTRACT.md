# API Contract v1.0 · Car Match

Mốc giao việc F01. Đây là đặc tả để các thread triển khai. Mọi thay đổi luật, chữ ký công khai, schema hoặc prefab cần chủ dự án duyệt và cập nhật tài liệu trước khi tích hợp. Mỗi task chỉ tạo phần API được giao.

## 1. Dữ liệu màn (C01, L01, L02)

Một file UTF-8 `Assets/_Game/Resources/Levels/<id>.json` cho mỗi màn. Đọc qua `Resources.LoadAll<TextAsset>("Levels")`. Ví dụ sau chỉ minh họa schema, chưa phải màn phát hành.

```json
{
  "schemaVersion": 1,
  "id": "level_01",
  "order": 1,
  "displayName": "First Match",
  "width": 5,
  "height": 5,
  "holderCapacity": 7,
  "walls": [],
  "exits": [{"x": 2, "y": 0}],
  "cars": [
    {"id": 0, "color": "Red", "x": 0, "y": 3},
    {"id": 1, "color": "Red", "x": 1, "y": 3},
    {"id": 2, "color": "Red", "x": 2, "y": 3},
    {"id": 3, "color": "Blue", "x": 3, "y": 3},
    {"id": 4, "color": "Blue", "x": 4, "y": 3},
    {"id": 5, "color": "Blue", "x": 4, "y": 4}
  ]
}
```

Tất cả trường trong ví dụ bắt buộc, đúng kiểu, phân biệt hoa thường và không nhận null. Không chấp nhận trường lạ, khóa trùng, số viết dưới dạng chuỗi, số thực thay cho số nguyên hoặc phần tử mảng null. Không có Garage. Các giới hạn kỹ thuật dưới đây dành cho v1.

| Trường | Ràng buộc |
|---|---|
| `schemaVersion` | Số nguyên 1 |
| `id`, `displayName` | Chuỗi khác rỗng sau khi bỏ khoảng trắng hai đầu. ID không chứa khoảng trắng hay dấu phân cách đường dẫn, duy nhất trong bộ màn, so sánh ordinal |
| `order` | Int32 dương, duy nhất trong bộ màn. Sắp tăng dần, cho phép khoảng trống |
| `width`, `height` | Mỗi chiều 1–64. Kiểm tra trước khi cấp phát grid |
| `holderCapacity` | Bằng 7 trong JSON màn chơi. Fixture Domain có thể dùng 1–64 |
| `walls`, `exits` | Mảng đối tượng chỉ có `x`, `y`. Cho phép `walls: []`. Ít nhất một exit, nằm trên biên |
| `cars` | 1 đến `width * height - walls.Count - exits.Count` xe. Mỗi màu xuất hiện có số lượng chia hết cho 3 |
| `cars[].id` | Int32 từ 0, duy nhất trong màn, có thể thưa, không tái sử dụng hoặc dùng trực tiếp làm chỉ số mảng |
| `cars[].color` | Chuỗi đúng một trong `Red`, `Blue`, `Green`, `Yellow`, `Purple` |
| `x`, `y` | Số nguyên, gốc dưới trái. 0 ≤ x < width, 0 ≤ y < height. Không lặp hoặc chồng bất kỳ tường, xe, exit nào |

Data sở hữu DTO public field kiểu camelCase và việc parse. Kiểm tra cấu trúc JSON trước khi gán giá trị mặc định để phân biệt thiếu `id/x/y` với 0 hợp lệ. Có thể dùng trình đọc JSON đã có trong lock (`com.unity.nuget.newtonsoft-json`) trong Data để kiểm tra token và khóa trùng. Nếu dùng JsonUtility để ánh xạ, vẫn cần bước kiểm tra trên. Không thêm package hoặc đưa thư viện JSON vào Domain.

```csharp
// CarMatch.Data · public static
LevelLoadResult LevelValidator.Parse(string sourceName, string json)
LevelLoadResult LevelRepository.LoadAll()
LevelLoadResult LevelRepository.LoadFromJson(IReadOnlyDictionary<string, string> sources)
```

- `sourceName` là tên nguồn để báo lỗi. Trong `sources`, key là tên nguồn và value là nội dung. Parse trả đúng một màn khi thành công. Hai hàm load dùng chung kiểm tra từng file và toàn bộ tập, từ chối tập rỗng, trùng ID hoặc order và tên nguồn trùng khi nạp Resources.
- `LevelLoadResult` có `bool Success`, `IReadOnlyList<LevelDefinition> Levels`, `IReadOnlyList<string> Errors`. Thành công trả danh sách theo order, lỗi rỗng. Thất bại trả danh sách màn rỗng, từng lỗi nêu nguồn, ID nếu đọc được, đường dẫn trường (ví dụ `cars[2].x`) và lý do. Không âm thầm bỏ màn lỗi. Application hiển thị lỗi tải và khóa chọn xe.
- Validator chỉ xác nhận dữ liệu. Màn bắt đầu deadlock hợp lệ về cấu trúc. Test fixture đặt ngoài Resources phát hành.

## 2. Kiểu dùng chung (CarMatch.Domain)

C01 tạo kiểu giá trị, định nghĩa và trạng thái chỉ đọc. Tên dưới đây là thuộc tính public. Constructor các kiểu đầu vào nhận đối số theo thứ tự liệt kê. Mọi danh sách là `IReadOnlyList<T>`, luôn khác null. Sao chép phòng vệ cả dữ liệu đầu vào lẫn snapshot. Không để lộ tham chiếu có thể sửa qua ép kiểu.

| Kiểu | Dữ liệu và ý nghĩa |
|---|---|
| `Cell` | readonly struct, `int X, Y`, so sánh và hash theo cả hai tọa độ |
| `CarColor` | enum theo thứ tự năm màu trong schema |
| `CarDefinition` | `int Id`, `CarColor Color`, `Cell Position` |
| `LevelDefinition` | `string Id`, `int Order`, `string DisplayName`, `int Width, Height, HolderCapacity`, `IReadOnlyList<Cell> Walls`, `IReadOnlyList<Cell> Exits`, `IReadOnlyList<CarDefinition> Cars`. Tra cứu `CarDefinition GetCar(int carId)` với ID thuộc màn |
| `GameStatus` | enum `Playing, Win, Lose` |
| `LoseReason` | enum `None, HolderFull, Deadlock, ResidualHolder` |
| `MoveFailure` | enum `None, GameOver, UnknownCar, AlreadyRemoved, Blocked` |
| `PuzzleState` | `IReadOnlyList<int> RemainingCarIds` tăng dần, `IReadOnlyList<int> HolderCarIds` theo thứ tự khay, `GameStatus Status`, `LoseReason LoseReason`. Màu lấy theo ID từ level |

`LevelDefinition.GetCar` ném `KeyNotFoundException` nếu ID lạ. Resolver kiểm tra ID trước khi tra để trả `UnknownCar` cho thao tác người chơi. C01 cung cấp constructor trạng thái cho fixture và các module Domain, không cần BFS để hoàn thành C01. C04 là nơi tạo state bắt đầu dùng cho gameplay và Solver, bao gồm xét deadlock ngay khi tải. ID đã match biến mất khỏi cả hai danh sách.

## 3. Chuyển trạng thái (public static)

```csharp
// C02
PathResult Pathfinder.FindExitPath(LevelDefinition level, PuzzleState state, int carId)
IReadOnlyList<int> Pathfinder.GetLegalMoves(LevelDefinition level, PuzzleState state)
// C03
HolderResult HolderRules.Insert(LevelDefinition level, IReadOnlyList<int> holderCarIds, int carId)
// C04
PuzzleState PuzzleRules.CreateInitialState(LevelDefinition level)
GameStatus PuzzleRules.EvaluateStatus(LevelDefinition level, PuzzleState state)
MoveResult MoveResolver.TryApplyMove(LevelDefinition level, PuzzleState state, int carId)
```

### C02 · Đường đi

- Kiểm tra theo thứ tự trạng thái đã kết thúc, ID không thuộc màn, ID đã lấy, không có đường. Trả lần lượt `GameOver`, `UnknownCar`, `AlreadyRemoved`, `Blocked`. Thành công trả `None`.
- BFS từ ô xe được chọn. Duyệt **trên, phải, dưới, trái** theo delta (0,1), (1,0), (0,-1), (-1,0). Không đi chéo, xuyên tường, ra biên hoặc xuyên xe khác. Dừng ở exit đầu tiên lấy khỏi hàng đợi.
- `PathResult` có `bool Found`, `MoveFailure Failure`, `IReadOnlyList<Cell> Path`. Đường thành công gồm cả start và exit theo chiều đi. Thất bại trả đường rỗng.
- `GetLegalMoves` trả ID hợp lệ tăng dần, rỗng nếu đã kết thúc. C04 dùng trạng thái tạm Playing khi kiểm tra khả năng đi, tránh gọi vòng giữa BFS và xét kết quả.

### C03 · Khay

Đầu vào là khay hợp lệ còn chỗ và một ID mới. Chèn ngay sau xe cuối cùng màu, hoặc cuối khay nếu màu mới. Nếu nhóm đạt ba, loại ba ID theo thứ tự trong khay và dồn trái, giữ nguyên thứ tự còn lại.

`HolderResult` có ba danh sách int gồm `HolderAfterInsert` (trước match), `MatchedCarIds` (0 hoặc 3 ID), `HolderAfterMatch` (đã dồn). Không xét thắng/thua tại đây.

Ví dụ minh họa U09 với các ID 10, 12, 3 cùng màu đỏ. Khay đầu `[10, 12, 8, 5, 21, 9]` có hai xe đỏ và bốn xe màu khác. Chọn 3 cho `HolderAfterInsert = [10, 12, 3, 8, 5, 21, 9]`, `MatchedCarIds = [10, 12, 3]`, `HolderAfterMatch = [8, 5, 21, 9]`. Presentation dùng vị trí 2, không sắp xếp ID khay.

### C04 · Kết quả nguyên tử

- Khởi tạo đủ ID, khay rỗng, xét kết quả ngay. Dùng chung một phép đánh giá cho khởi tạo, `EvaluateStatus` và resolver. Xét theo thứ tự sau match hoặc lúc khởi tạo, dựa trên nội dung state, không tin cờ cũ.
  1. Board và khay rỗng → Win.
  2. Khay đạt capacity → Lose/HolderFull.
  3. Board rỗng còn khay → Lose/ResidualHolder, báo dữ liệu bất thường.
  4. Còn xe và không có đường đi cho bất kỳ xe nào → Lose/Deadlock.
  5. Còn lại → Playing. Win và Playing luôn có LoseReason.None.
- `MoveResult` có `bool Valid`, `MoveFailure Failure`, `int SelectedCarId`, `IReadOnlyList<Cell> Path`, hai danh sách int `HolderAfterInsert`, `MatchedCarIds`, `PuzzleState ResultingState`. Thuộc tính `GameStatus Status` và `LoseReason LoseReason` đọc từ ResultingState.
- Nước sai giữ nguyên state và ID yêu cầu, các danh sách hiệu ứng rỗng. Chỉ Blocked gây lắc. Nước đúng loại đúng một xe, áp dụng C03, xét kết quả, trả state mới độc lập. Xe thứ 7 ghép ba còn 4 xe. Không sửa state cha hay nhánh khác.

## 4. Application, Presentation và Art

V01 dùng placeholder độc lập. V02 dùng C02 và fixture ngoài dữ liệu phát hành. V03 nối GameController với LoadAll, CreateInitialState và TryApplyMove. Chỉ nhận thao tác chọn xe khi Playing. Áp dụng state ngay, chuyển Application sang Resolving để chạy đường đi, chèn theo vị trí SelectedCarId trong HolderAfterInsert, match rồi đồng bộ HolderCarIds cuối. Hiện kết quả một lần hoặc mở input. Loading và Resolving chỉ thuộc Application.

Restart luôn hủy animation, tăng generation, bỏ callback cũ và dựng lại từ cùng definition. Next chỉ sau Win, lấy màn kế theo danh sách đã sort. Màn cuối hiện hoàn thành. Input System bỏ click lên UI. Cấu trúc prefab, tên renderer, màu và khay UGUI theo [ASSET_PIPELINE.md](ASSET_PIPELINE.md). Không tham chiếu visual trong Domain.

## 5. Solver (S01, S02)

```csharp
// CarMatch.Solver · public static
SolverResult PuzzleSolver.Solve(LevelDefinition level, PuzzleState start, SearchOptions options)
```

- `SearchOptions(int maxStates, int timeLimitMs)` với hai giới hạn dương, thuộc tính MaxStates, TimeLimitMs. `SolverResult` có `SolverStatus Status` (Solvable, Unsolvable, LimitReached), `IReadOnlyList<int> SolutionCarIds`, `int VisitedStates, CacheHits, PeakHolderUsage`, `long ElapsedMs`.
- DFS dùng GetLegalMoves và TryApplyMove. Đếm state mở rộng khi chưa trúng cache. Kiểm tra ngân sách trước mỗi lần mở rộng. Chỉ kết luận vô nghiệm sau khi duyệt đầy đủ. Hết ngân sách khi còn nhánh chưa biết trả LimitReached, không cache nhánh đó là thua.
- Cache riêng mỗi màn, khóa bất biến gồm ID còn lại đã sắp xếp và số xe khay theo từng màu. Nếu dùng bitmask phải ánh xạ ID sang index và hỗ trợ màn lớn hơn một word. Không shift trực tiếp theo ID.
- Chỉ trả chuỗi ID khi tìm thấy lời giải. Đo đỉnh khay trên đường thắng gồm state đầu và các state sau match, bằng 0 nếu chưa có lời giải. S02 replay độc lập qua resolver và xác nhận Win.
