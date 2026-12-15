# L01 · Ba màn đầu

## Kiểm tra dữ liệu đã chạy

- Ba tệp JSON dùng schema v1, mỗi màn có khay 7 ô. Biên dịch mã Domain và Data của C01 trong bộ nhớ bằng PowerShell rồi gọi `LevelRepository.LoadFromJson` với ba tệp theo thứ tự 3, 2, 1. Kết quả `Success = true`, 0 lỗi, trả về `level_01`, `level_02`, `level_03` theo order 1, 2, 3 với 6, 9, 12 xe tương ứng.
- Ngày 15/12/2026, chạy Unity `6000.3.10f1` ở chế độ batch trong worktree `CarMatch-LevelDesign` bằng `unity run` với lệnh `script eval` trong bộ nhớ. Cả `LevelRepository.LoadFromJson` và `LevelRepository.LoadAll()` qua Resources thật đều trả `Success = true`. Kết quả của cả hai khớp ID, order, kích thước, số xe trong bảng dưới và sức chứa 7. Unity thoát với mã 0. Ba GUID do Editor tạo không trùng trong `Assets`.
- Đối chiếu ID và màu của bốn chuỗi với JSON. Không có ID lạ hay lặp trong từng chuỗi. Mỗi chuỗi thắng dự kiến dùng đủ ID của màn. Bước này chưa kiểm tra đường đi hoặc kết quả nước đi.

## Dự tính thủ công

Các chuỗi dưới đây được đọc từ tọa độ trong JSON và tính bằng tay theo [luật P0](GAME_DESIGN.md). **Chưa replay qua C04, chưa chạy Solver và chưa playtest.** Chưa có thời gian chơi, số lần thử lại hay kết luận về độ khó thực tế.

| Màn / order | Bàn | Xe / màu | ID đi được lúc đầu | ID bị chặn lúc đầu | Đỉnh khay trên nhánh thắng |
|---|---|---|---|---|---|
| [level_01](../Assets/_Game/Resources/Levels/level_01.json) / 1 | 5×5 | 6 / 2 | 6 xe (0–5) | 0 xe | 2/7 |
| [level_02](../Assets/_Game/Resources/Levels/level_02.json) / 2 | 6×6 | 9 / 3 | 6 xe (0–5) | 3 xe (6–8) | 3/7 |
| [level_03](../Assets/_Game/Resources/Levels/level_03.json) / 3 | 7×7 | 12 / 4 | 4 xe (0–3) | 8 xe (4–11) | 6/7 |

Mỗi ký hiệu khay ghi các xe từ trái sang phải **sau khi ghép và dồn** ở một lượt. Đỉnh khay cũng tính ở thời điểm này. `R` là đỏ, `B` xanh dương, `G` xanh lá, `Y` vàng và `∅` là khay trống. Mỗi chuỗi bắt đầu với khay trống.

### 1 · First Match

Mục tiêu là giúp người chơi nhận ra bộ ba ngay từ lượt đầu. Hai cột đơn sắc nằm hai bên đường trống ở `x = 2`. Mọi xe đều có thể rẽ thẳng vào đường giữa và xuống lối ra `(2,0)`. Gợi ý ngắn cho người chơi là “Chọn ba xe cùng màu để dọn khay”.

| Lượt | ID chọn theo thứ tự | Khay sau từng lượt |
|---|---|---|
| 1–3 | `0 1 2` | `R → RR → ∅` |
| 4–6 | `3 4 5` | `B → BB → ∅` |

Chuỗi `0 1 2 3 4 5` dự kiến thắng ở lượt 6. Có thể bắt đầu từ cột xanh dương. Với hai màu, khay sau ghép giữ tối đa 4 xe kể cả khi chọn xen kẽ.

### 2 · Find the Exit

Mục tiêu là nhìn ra xe chắn đường khi thiếu một xe đỏ để ghép. Hàng tường ở `y = 3` chỉ hở tại `(2,3)`, nơi xe 5 đang đỗ. Có thể thử chọn xe 7 trước khi lấy xe 5 để quan sát phản hồi chặn sau khi có gameplay. Lần thử này không tính vào chuỗi thắng.

| Lượt | ID chọn theo thứ tự | Khay sau từng lượt | Đường mở hoặc bộ ba |
|---|---|---|---|
| 1–2 | `0 3` | `R → RR` | Xe đỏ 7 vẫn bị chặn. |
| 3–4 | `5 7` | `RRB → B` | Xe 5 mở đường thẳng cho 7 xuống `(2,0)`. Lấy 7 ghép đỏ và mở ô `(2,4)` cho cả 6 và 8. |
| 5–6 | `1 8` | `BB → ∅` | Ghép xanh dương. |
| 7–9 | `2 4 6` | `Y → YY → ∅` | Ghép vàng, dự kiến thắng. |

Trong chuỗi `0 3 5 7 1 8 2 4 6`, số xe bị chặn giảm từ 3 xuống 2 rồi 0 sau khi lần lượt lấy 5 và 7. Ba màu chỉ giữ được tối đa 6 xe sau ghép, nên không có nhánh thua do đầy khay.

### 3 · Traffic Jam

Mục tiêu là cân nhắc màu của xe sắp mở khi khay gần đầy. Ba dải tường chia bãi thành bốn làn. Từ trái sang phải, thứ tự xe từ miệng làn vào trong là `0 → 4 → 8`, `1 → 5 → 9`, `2 → 6 → 10` và `3 → 7 → 11`. Mỗi làn thông ra khoảng trống phía dưới dẫn đến `(3,0)`.

Hai nhánh có chung sáu lượt đầu. Khi ấy khay chứa các ID `[0, 5, 1, 4, 2, 3]` và các xe có thể chọn là `6, 7, 8, 9`.

| Nhánh | Lượt | ID chọn theo thứ tự | Khay sau từng lượt |
|---|---|---|---|
| Chung | 1–6 | `0 1 2 3 4 5` | `R → RB → RBG → RBGY → RBBGY → RRBBGY` |
| Thắng | 7–9 | `8 7 11` | `BBGY → BBGGY → GGY` |
| Thắng | 10–12 | `9 6 10` | `Y → YY → ∅` |
| Thua | 7 | `7` | `RRBBGGY` |

- **Thắng dự kiến** với `0 1 2 3 4 5 8 7 11 9 6 10`. Ở lượt 7, xe 8 tạo `RRRBBGY` trước ghép. Bộ đỏ `[0, 5, 8]` rời khay, còn 4 xe. Lấy 7 sau đó để mở xe 11 và ghép xanh dương. Lượt 12 dọn hết bàn và khay.
- **Thua dự kiến** với `0 1 2 3 4 5 7`. Ở lượt 7, xe 7 chỉ là xe xanh lá thứ hai. Khay đủ 7 xe, không có bộ ba và bàn còn 5 xe. Kỳ vọng `Lose/HolderFull`.

Khi có C04, replay từng chuỗi từ trạng thái mới, đối chiếu lượt 7 với U09 và U10 trong [TEST_CASES](TEST_CASES.md). Khi có gameplay, kiểm tra thêm phản hồi chặn ở màn 2 và ghi thời gian cùng số lần thử từng màn.
