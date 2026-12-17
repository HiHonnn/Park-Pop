# API Contract v1.3 · Park & Pop

## Upgrade 03

[Thiết kế đã duyệt](CARMATCH_UPGRADE_03.md) mục 3–9 và phần này thay thế chấm bước, lưu lúc Win logic, cấu hình v1 và các quy ước cũ mâu thuẫn. Giữ luật puzzle, ID, BFS, DFS, 7 ô, giới hạn 120 ms, tối đa 7 lệnh chưa trình diễn, nhóm màu theo seq, bảo vệ đổi tab và một scene. [Trạng thái](UPGRADE_03_STATUS.md).

### 02 và 04 · Luật theo dữ liệu

- Trong CarMatch.Domain, hàm thuần static `long TimeStarPolicy.ToCentiseconds(long activeUs)` làm tròn gần nhất nửa lên, an toàn tới long.MaxValue. `int TimeStarPolicy.Calculate(GameStatus status, long scoreCs, int threeStarCs, int twoStarCs)` trả 0 nếu chưa thắng, 3 khi ≤ T3, 2 khi ≤ T2 còn lại 1. Từ chối thời gian âm, status không hợp lệ và ngưỡng ngoài 0 < T3 < T2 bằng ArgumentException hoặc lớp con. Không dùng StarScoring trong game.
- CarMatch.Data cung cấp static `LevelRulesCatalog Parse(string starsJson, string trafficJson, IEnumerable<string> levelIds)` và `LevelRulesCatalog Load(IEnumerable<string> levelIds)` trên LevelRulesCatalog. Load đọc đích danh TextAsset Scoring/Stars và Scoring/Traffic. `LevelRules For(string levelId)` tra ordinal trong danh mục đã nạp. LevelRules bất biến có int ThreeStarCs, TwoStarCs, bool UsesDefault và TrafficConfig Traffic (null nếu ID không có lịch). TrafficConfig có int FirstWarningMs, WarningMs, CrossingMs, OpenAfterCrossingMs cùng string Vehicle, Direction. ID chuỗi "0" hợp lệ. Không suy ID từ chỉ số.
- Schema đúng mục 6.1, Stars phiên bản 2, Traffic phiên bản 1. Không nhận tệp thiếu, khóa trùng, sai kiểu, trường lạ, ID trùng hoặc ngoài bộ, số ms không dương, enum ngoài Compact và LeftToRight. Lỗi cấu hình ném FormatException nêu tệp, trường và ID nếu có. Application báo lỗi và cho quay lại, không ghi điểm. Thiếu ngưỡng riêng cho ID mới thì dùng mặc định trong Stars và cảnh báo tại nơi dùng. Bảng thật đủ sáu ID, 01–05 giữ nguyên JSON màn. Dữ liệu thử 07 nằm ngoài Resources phát hành, kiểm cả có và không có lịch. Chuyển schema ở L và T, không đóng gói ở mốc trung gian.

### 03 và 06 · Phiên, thời gian, lưu

- GameController quản lý Ready → Running → Finishing → Result. RunClock nhận nguồn thời gian đơn điệu thay được khi test. Bắt đầu đúng lệnh hợp lệ đầu, không cộng thời gian ẩn. Tập lý do modal, mất focus, ẩn tab dừng chung chuyển động, lịch, cooldown và đồng hồ. Đặt lại mốc khi tiếp tục, bảo toàn MouseFocusGuard. Không làm tròn từng khung. Chia đoạn tại biên sự kiện kể cả khung dài. Cùng mốc lệnh sai khác tối đa một tick mô phỏng.
- Đánh dấu một lần tới ô theo (generation, seq). Sau cả Win logic và sự kiện tới ô cuối mới chốt RunOutcome, trước hiệu ứng ghép. Chỉ chuyển sang cs một lần, cùng số để tính sao, hiển thị và lưu. Cho phép hủy trong Finishing. Lượt thua, bỏ, restart, callback cũ và demo không ghi. Trace chỉ khi thử theo mục 5. Để QA thay nguồn thời gian và kho lưu trong RAM, không đưa fixture vào player.
- LevelProgress đọc CarMatch.Progress.v2 trước. Khi thiếu thì nhập CarMatch.Progress.v1 chỉ đọc, bảo toàn sao và quyền mở theo levelId. JSON v2 dùng version, lastWonId, dấu nhập v1 và records với levelId, won, preservedStars, hasTime, bestTimeCs (long), bestTimeStars. Kỷ lục mới độc lập với sao cũ. Lấy thời gian nhỏ nhất và sao cao nhất, không suy thời gian từ bước. Chưa có giờ thì hasTime=false. Kiểm đọc lại khi nhập. Bảo vệ bản v2 hỏng bằng bản sao trước phục hồi, nếu không thể bảo vệ thì chỉ lưu trong phiên và cảnh báo. Không đụng hồ sơ thật trong test.

### 03, 07 và 05 · Làn, hình ảnh và Replay

- TrafficCycle thuần trong Application dùng cùng thời gian hoạt động từ lệnh đầu. Cảnh báo vẫn cho qua. Đóng trước nếu đầu xe chạm vạch cùng lúc, đã vào thì giữ quyền đến khi đuôi rời. Chỉ cấp khi đảm bảo đường ra. Xe ngang chỉ vào khi trống, mở lại khi đuôi ra trước khi cấp quyền cùng mốc. Lịch tiếp từ thời điểm mở thật. Không cấp bù, không xuyên, không dựa vào collider. Dừng đợt mới khi hết nhu cầu, hoàn tất an toàn khi thua. Chờ không ảnh hưởng tính hợp lệ. Hoãn thay đổi đích gây cản đường theo mục 4.4.
- 07 giao cụm đèn hai đầu, sprite nút và biển, xe ngang trung tính không collider. 03 giữ neo Body và hướng +Z, quản lý chuyển động, HUD, sảnh và kết quả theo mục 7–8. Không hiển thị bước. Giữ bảy ô và vạch đồng nhất.
- Giữ API demo v1.2 dưới UNITY_EDITOR, không overload tên gọi reflection. Khi cần truyền cấu hình dùng tên riêng `void BeginDemoWithRules(LevelDefinition level, LevelRules rules)`. 05 xác thực nguồn màn và cấu hình đi kèm trước replay, vô hiệu khi đổi. 03 chạy thời gian mô phỏng, cùng hệ số cho xe và lịch. Pause dừng mọi tiến độ, Next Step hoàn tất đúng một bước kể cả thời gian chờ. Restart xóa lịch cũ, Stop hủy phiên. Không đọc ghi hồ sơ thật, không đưa demo vào Web. Giữ N và kiểm chứng lệnh tối thiểu trong công cụ, không suy ra thời gian tối ưu.

## Lịch sử v1.2

## Upgrade 02

[Quyết định đã duyệt](CARMATCH_UPGRADE_02.md) thay phần vào màn 1, HUD, tiến độ và demo dưới đây. Giữ luật, DFS, ID và một scene Gameplay. Chơi mở Sảnh. Bảng xác nhận rời tạm ngừng đúng phiên, hủy thì tiếp tục. Thắng đã chốt ưu tiên luồng kết quả. Dùng Pathfinder.GetLegalMoves khi đổi trạng thái, không tính lại mỗi khung.

- 02 cung cấp `CarMatch.Domain.StarScoring.Calculate(GameStatus status, int steps, int minimum, int a, int b)` trả int 0–3 theo D2. Sai tham số hoặc Win mà S < M báo ArgumentException hoặc lớp con. 04 cung cấp duy nhất Resources/Scoring/Stars.json dạng `{"version":1,"levels":[{"id":"level_01","a":0,"b":1}]}` với đủ năm ID theo D2. 03 đọc bằng JsonUtility, ID lạ dùng (0,1), chặn cấu hình sai. Không đặt cấu hình trong Levels.
- 03 dùng seq của phiên làm S ngay khi chấp nhận lệnh. Thắng cần S = N = số xe ban đầu. Chụp kết quả và lưu một lần khi logic thắng. Sai số liệu phải cảnh báo và không ghi kỷ lục. Chỉ hiện kết quả sau khi trình diễn xong. Dùng PlayerPrefs khóa CarMatch.Progress.v1, JSON version 1 gồm lastWonId và danh sách records theo levelId, bestStars, bestSteps, won. Thứ tự hiển thị và mở khóa theo danh mục thật. Lỗi lưu vẫn cho chơi trong RAM. QA dùng dữ liệu riêng, không ghi đè tiến độ thật.
- 05 giữ Solver Editor-only. Bản giải gắn levelId, dấu SHA-256 nội dung, phiên bản luật carmatch-v1 và chuỗi ID đã replay logic. Chỉ chứng nhận M khi replay Win và S = N. Dashboard không gọi lại DFS mỗi lần vẽ. Phiên demo chỉ trong Editor, bỏ qua input thường và toàn bộ lưu.
- Application nằm trong Assembly-CSharp. Để tránh phụ thuộc ngược, 03 cung cấp trên GameController dưới UNITY_EDITOR các thành viên public sau cho 05 gọi qua reflection. `void BeginDemo(LevelDefinition level)`, `bool TryDemoMove(int id)`, `void HighlightDemo(int id)` (-1 để bỏ), `void SetDemoPlayback(bool paused, float speed)`, `void EndDemo()`. Thuộc tính chỉ đọc `bool DemoReady` (đã ổn định và qua cooldown), `bool DemoSettled` (kể cả cuối), `PuzzleState DemoState`, `int DemoStep`, `int DemoSession`. 03 chặn stale session và dùng chung nhận lệnh, chỉ đổi tốc độ cục bộ. 05 điều khiển bước, pause giữa bước, kết quả, kiểm tra state với replay từng bước, lỗi và vòng đời Play Mode. Không thay scene đang sửa, không tự thoát Play Mode của người dùng. Không đưa điểm nối demo vào Web.
- 07 giữ Body, VisualRoot, hướng +Z, bổ sung neo Exhaust và cụm ReadyLights mặc định tắt. 03 chỉ rung phần hình con. Khói giới hạn số hạt, chỉ bật khi gốc đang chạy thật tới bãi, dừng khi chờ hoặc dồn và dọn khi đổi phiên. Giao diện asset chi tiết theo bàn giao 07.

## 0. Hợp đồng UPGRADE 01 · v1.1

Trong đợt [UPGRADE 01](CARMATCH_UPGRADE_01.md), phần này thay thế quy ước khóa input suốt Resolving, tự vào màn và khay Canvas ở mục 4 của MVP. Các phần dữ liệu, luật chuyển trạng thái, ưu tiên kết quả, ID, API cũ và Solver giữ nguyên.

### Bố trí và đường đi · Core

- Kiểu công khai thuần C# trong CarMatch.Domain. `new ParkingLayout(int width, int height)` nhận kích thước puzzle gốc. Thuộc tính int `Width`, `Height` là toàn bộ sân đã bù kể cả hai hàng mới. `OffsetX` là số cột bù trái. `Cell ToDisplay(Cell logical)` cộng (OffsetX, 2). `Cell Slot(int index)` lấy chỉ số 0–6, trả tâm đỗ ở y=0. Làn y=1. Preview Editor, runtime và test dùng chung kiểu này. Chỉ puzzle gốc được ghi JSON.
- `Pathfinder.FindParkingPath(LevelDefinition level, PuzzleState state, int carId, int slotIndex)` trả `PathResult`. Đầu vào là trạng thái **trước** nước đi. Đường thành công gồm các Cell **hiển thị** từ xe qua puzzle tới làn và kết thúc tại Slot. Hàm phục vụ hình ảnh, không thay thế FindExitPath, GetLegalMoves hoặc TryApplyMove. Giữ BFS và điều kiện hợp lệ cũ. Chỉ dùng đoạn liên tục trống từ đầu trên biên dưới nối với exit. Tối thiểu tổng chiều dài đến slot, phá hòa theo thứ tự BFS v1. Nếu xe chỉ tới được cửa bên không nối được tới làn, FindParkingPath ném InvalidOperationException. Presentation báo lỗi và cho Thử lại, Solver cảnh báo riêng, không tự mở đường. Khi đang chạy đổi đích từ waypoint an toàn, không sửa trạng thái cũ.
- W lẻ nhỏ nhất ≥ max(7, width), H puzzle lẻ nhỏ nhất ≥ height. Cột bù lẻ dư đặt bên phải, hàng bù đặt trên. Sân cuối cao H + 2. W/H lẻ là quy ước tạo màn mới trong Editor. Không thay validator v1 hoặc từ chối fixture cũ.

### Lệnh, hiển thị và test · Presentation và QA

- Một Gameplay scene. OnEnable ở Start, chặn thao tác dưới màn phủ cho tới khi nhấn Chơi và thả. Giữ luồng LoadError. Mỗi lần Restart, Retry, Next hoặc unload tăng phiên trước khi hủy toàn bộ hiệu ứng và hàng đợi. Giữ GameController và các điểm vào Restart, Next, LoadLevels cho kiểm thử.
- Giới hạn một lần nhấn mới mỗi frame, 120 ms giữa lệnh hợp lệ và tối đa bảy lệnh chưa trình diễn. Click bị chặn chỉ lắc, không giữ chỗ. Không tự nhận lại click bị loại. State dự kiến bước đúng một lần qua MoveResolver cho mỗi lệnh. Lưu seq, phiên, ID, đường, HolderAfterInsert, MatchedCarIds và ResultingState. HUD đọc RemainingCarIds của state dự kiến.
- Chốt nhóm ở lệnh ghép hoặc kết thúc. Trong nhóm hiện hành, vị trí theo thứ tự ID trước ghép. Đổi mọi đích bị ảnh hưởng ngay, kể cả xe đang chạy hoặc đã đỗ. Nhóm sau dùng state sau ghép và chờ bên ngoài bãi cho tới khi dồn xong. Nhận lệnh khi các xe trước đang chạy nếu còn hợp lệ. Hai xe độc lập cùng tiến, giữ ô và cạnh tới khi đã rời, không vượt tại đoạn hẹp, vào bãi theo seq. Dịch phải giải phóng từ phải sang trái, dồn theo chiều ngược hoặc thành khối. Không teleport.
- Logic kết thúc thì chặn ngay. UI kết quả đợi trình diễn đúng thứ tự, đủ ba xe tại bãi mới xóa đồng thời rồi dồn trái. Hủy callback cũ theo phiên. Chỉ đổi phép chiếu khi resize. Dùng quan sát chỉ đọc nội bộ hoặc reflection trong test, không đưa fixture, phím tắt test hoặc assembly Editor vào runtime. GameController cung cấp PendingCount, MatchCount, MotionStage, ReservedIndex(id), IsMoving(id), IsWaiting(id) và IsParked(id) cho quan sát nội bộ. state và presentedState tách theo seq và presentedSeq, generation định danh phiên. Khi đang nhận xe, phase vẫn là Playing. Resolving chỉ chờ trình diễn kết quả cuối.
- Bảy anchor thật, xe dùng CarVisual/Body, tắt chọn xe đã nhận. 07 giữ pivot, hướng +Z, chân trên XZ và năm shared material cũ. 03 sở hữu scene, collider, UGUI và vạch đỗ dạng mesh. 07 cung cấp Sprite `Art/Generated/Sprites/StartHero.png` 1024×512 RGBA nền trong và `PlayButton.png` 512×160 RGBA viền 40/32, không chữ. 03 gắn trong V, dùng hình tạm ở M. Không sử dụng HolderSlotVisual UI cũ cho bãi. Xem mục 3–5 và K01–K11 của đề bài cho chi tiết.

## Đặc tả nền v1.0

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
