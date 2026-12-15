# API Contract dùng chung v0.1

Contract đề xuất để chủ dự án duyệt trước khi code song song. Có thể điều chỉnh tên method trước khi khóa; sau khi khóa, mọi thay đổi phải phối hợp. Đây là đặc tả, chưa phải code đã compile.

## JSON schema v1
Dùng các field DTO public có thể serialize bằng JsonUtility. Màu là chuỗi JSON, parse và kiểm tra thành enum Domain. Gốc tọa độ ở góc dưới trái, x sang phải, y lên trên; chỉ số từ 0.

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
Chỉ là ví dụ cấu hình, chưa chạy Unity hoặc phát hành. Tường dùng object x/y. Exit là ô đường đi được trên biên board, không có xe đỗ. Màu ban đầu: Red, Blue, Green, Yellow, Purple. Capacity 7 cho màn chính, có thể cấu hình khác trong test. MVP v1 không có field Garage.

## Domain contract (chữ ký kiểu C#)
```
PuzzleState CreateInitialState(LevelDefinition level)
PathResult FindExitPath(LevelDefinition level, PuzzleState state, int carId)
IReadOnlyList<int> GetLegalMoves(LevelDefinition level, PuzzleState state)
MoveResult TryApplyMove(LevelDefinition level, PuzzleState state, int carId)
GameStatus EvaluateStatus(LevelDefinition level, PuzzleState state)
SolverResult Solve(LevelDefinition level, PuzzleState start, SearchOptions options)
```
- Cell: value type với x/y và so sánh theo giá trị.
- LevelDefinition: kích thước, tường, exit, định nghĩa xe, capacity bất biến/chỉ đọc. Tách runtime state.
- PuzzleState: ID xe còn lại, danh sách holder có thứ tự (ID/màu), trạng thái logic. Không tham chiếu Unity object. TryApplyMove không sửa input; trả state mới độc lập hoặc state không đổi nếu từ chối.
- PathResult: found, danh sách ô theo thứ tự gồm start và exit, lý do thất bại. Thứ tự duyệt neighbor ổn định; BFS truy ngược parent; loại tường/ngoài biên/ô bị chiếm trừ start của xe. Có thể tối ưu chỉ kiểm tra reachability sau khi đúng.
- MoveResult: valid, failure reason, selected car ID, path, holder snapshot sau chèn hoặc insertion index, matched car IDs, resulting state, status. View suy ra vị trí đích từ snapshot. Nước sai không có hiệu ứng logic.
- GameStatus: Playing, Win, Lose. Lý do thua: HolderFull, Deadlock, ResidualHolder (khi phù hợp). Loading/Resolving thuộc Application.
- SolverResult: Solvable / Unsolvable / LimitReached, solution car IDs, visited states, cache hits, elapsed ms, peak holder usage (sau match, ghi rõ). Có thể ghi thêm mức trước match.
- SearchOptions: max states, time limit, cancellation tùy chọn. Vượt giới hạn phải truyền kết quả chưa biết; không cache nhánh chưa duyệt hết như đã chứng minh vô nghiệm.

## Validation
Kiểm tra schema version, kích thước/capacity dương và có giới hạn, ID duy nhất, màu hợp lệ, tọa độ trong biên, không trùng/chồng tường/xe/exit, exit trên biên, tổng xe mỗi màu chia hết 3, ít nhất một xe và một exit. Dữ liệu đúng cấu trúc khác với màn có lời giải. Lỗi chỉ rõ level và phần tử sai. Deadlock ban đầu có thể là fixture đúng cấu trúc nhưng vô nghiệm.

## Solver key
Với xe cố định và tự ghép ba, ID xe còn lại + số xe từng màu trong khay là khóa logic an toàn nếu thứ tự khay không ảnh hưởng luật. Dùng ID đã sort và số lượng hoặc bitmask có ánh xạ ID→index; không shift theo ID tùy ý. Cache riêng từng màn. Không lấy tham chiếu list mutable làm key. Nếu thêm Garage, key và transition phải chứa vị trí/ID xe sinh ra, chỉ số hàng đợi.

## Prefab hình ảnh
Xem `ASSET_PIPELINE.md` để biết kích thước, pivot, hướng forward và quyền sở hữu file. Đây là contract Presentation–Art, không thêm dependency vào Domain.
