# Kết quả thiết kế và replay năm màn · L01 và L02

## Nhật ký nạp và replay L02 · 15/12/2026

**5 màn nạp thành công, 8 chuỗi đúng kết quả, 99 lượt hợp lệ.** Trong worktree `CarMatch-LevelDesign` trên `levels/l02`, biên dịch Domain và Data từ SHA `965215aa27f3386431dbc03eb0da140bb3426a37` trong bộ nhớ bằng PowerShell. Nạp năm JSON thật theo thứ tự ngược bằng `LevelRepository.LoadFromJson`. Kết quả `Success=True, Errors=0, Count=5`, trả đúng order 1–5. Tất cả dùng schema v1, khay 7 ô, ID màn và order duy nhất, ID xe duy nhất trong mỗi màn.

| Màn / order | Bàn | Xe | Số xe từng màu | Đi được ban đầu | Bị chặn ban đầu | Ô thông ra cửa |
|---|---|---:|---|---|---|---:|
| [level_01](../Assets/_Game/Resources/Levels/level_01.json) / 1 | 5×5 | 6 | R3 B3 | 6 (0–5) | 0 | 25/25 |
| [level_02](../Assets/_Game/Resources/Levels/level_02.json) / 2 | 6×6 | 9 | R3 B3 Y3 | 6 (0–5) | 3 (6–8) | 31/31 |
| [level_03](../Assets/_Game/Resources/Levels/level_03.json) / 3 | 7×7 | 12 | R3 B3 G3 Y3 | 4 (0–3) | 8 (4–11) | 40/40 |
| [level_04](../Assets/_Game/Resources/Levels/level_04.json) / 4 | 8×8 | 18 | R6 B6 G3 Y3 | 2 (0–1) | 16 (2–17) | 38/38 |
| [level_05](../Assets/_Game/Resources/Levels/level_05.json) / 5 | 9×9 | 24 | R6 B6 G6 Y3 P3 | 3 (0–2) | 21 (3–23) | 51/51 |

`Pathfinder.GetLegalMoves` xác nhận các ID ban đầu trên bàn có đủ xe. Để kiểm tra tường riêng, giữ nguyên kích thước, tường và cửa, lần lượt đặt một xe duy nhất trên từng ô đường trong bộ nhớ rồi gọi `Pathfinder.FindExitPath`. Cả 185 ô ngoài tường đều thông ra cửa, tính cả 5 ô cửa. Không có vùng bị cô lập.

Mỗi chuỗi ID chọn bằng tay bắt đầu từ `PuzzleRules.CreateInitialState` mới, trạng thái `Playing`, khay trống. Từng lượt gọi `MoveResolver.TryApplyMove`, kiểm tra ID đi được, `Valid`, đường kết thúc tại cửa và số xe trên bàn giảm đúng một. Lượt tiếp theo dùng `ResultingState`. Đỉnh khay tính trên trạng thái đầu và sau mỗi lần ghép, dồn, kể cả lượt kết thúc.

| Màn | Chuỗi ID đã replay | Lượt | Đỉnh khay | Bàn / khay cuối | Trạng thái / lý do |
|---|---|---:|---:|---:|---|
| 1 | `0 1 2 3 4 5` | 6 | 2 | 0 / 0 | Win/None |
| 2 | `0 3 5 7 1 8 2 4 6` | 9 | 3 | 0 / 0 | Win/None |
| 3 | `0 1 2 3 4 5 8 7 11 9 6 10` | 12 | 6 | 0 / 0 | Win/None |
| 3 | `0 1 2 3 4 5 7` | 7 | 7 | 5 / 7 | Lose/HolderFull |
| 4 | `0 1 2 3 4 5 8 6 7 10 9 12 11 14 13 15 16 17` | 18 | 6 | 0 / 0 | Win/None |
| 4 | `0 1 2 3 4 5 8 6 7 11` | 10 | 7 | 8 / 7 | Lose/HolderFull |
| 5 | `0 1 2 3 4 5 7 6 8 10 9 11 14 13 16 12 22 23 21 18 15 17 19 20` | 24 | 6 | 0 / 0 | Win/None |
| 5 | `0 1 2 3 4 5 7 6 8 10 9 13 11` | 13 | 7 | 11 / 7 | Lose/HolderFull |

**Phạm vi kiểm tra.** L01 đã chạy `LoadAll()` cho ba màn đầu trong Unity 6000.3.10f1. L02 giữ Unity đóng, chưa chạy `LoadAll()` cho năm màn, Solver hay playtest. Các kết quả trên đo logic Domain. Độ khó bên dưới là dự kiến, chưa có số liệu thời gian hay số lần thử lại.

## Mục tiêu và diễn biến khay

Đọc khay từ trái sang phải sau từng lượt. `R` là đỏ, `B` xanh dương, `G` xanh lá, `Y` vàng, `P` tím và `∅` là khay trống.

### 1 · First Match

Mục tiêu là giúp người chơi nhận ra bộ ba ngay từ lượt đầu. Hai cột đơn sắc nằm hai bên đường trống ở `x = 2`. Mọi xe đều có thể rẽ thẳng vào đường giữa và xuống lối ra `(2,0)`. Gợi ý ngắn cho người chơi là “Chọn ba xe cùng màu để dọn khay”.

| Lượt | ID chọn theo thứ tự | Khay sau từng lượt |
|---|---|---|
| 1–3 | `0 1 2` | `R → RR → ∅` |
| 4–6 | `3 4 5` | `B → BB → ∅` |

Chuỗi đã thắng ở lượt 6. Có thể bắt đầu từ cột xanh dương. Với hai màu, khay sau ghép giữ tối đa 4 xe kể cả khi chọn xen kẽ.

### 2 · Find the Exit

Mục tiêu là nhìn ra xe chắn đường khi thiếu một xe đỏ để ghép. Hàng tường ở `y = 3` chỉ hở tại `(2,3)`, nơi xe 5 đang đỗ. Có thể thử chọn xe 7 trước khi lấy xe 5 để quan sát phản hồi chặn sau khi có gameplay. Lần thử này không tính vào chuỗi thắng.

| Lượt | ID chọn theo thứ tự | Khay sau từng lượt | Đường mở hoặc bộ ba |
|---|---|---|---|
| 1–2 | `0 3` | `R → RR` | Xe đỏ 7 vẫn bị chặn. |
| 3–4 | `5 7` | `RRB → B` | Xe 5 mở đường thẳng cho 7 xuống `(2,0)`. Lấy 7 ghép đỏ và mở ô `(2,4)` cho cả 6 và 8. |
| 5–6 | `1 8` | `BB → ∅` | Ghép xanh dương. |
| 7–9 | `2 4 6` | `Y → YY → ∅` | Ghép vàng và thắng. |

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

Ở lượt 7, xe 8 tạo `RRRBBGY` trước ghép. Bộ đỏ `[0, 5, 8]` rời khay, còn `[1, 4, 2, 3]` và tiếp tục `Playing`. Nếu chọn xe 7 thay cho 8, đây mới là xe xanh lá thứ hai, khay đầy và thua. Hai kết quả tương ứng U09 và U10 trong [TEST_CASES](TEST_CASES.md).

### 4 · Chain Reaction

Mục tiêu là mở đúng nhánh để ghép liên tiếp. Hai đường vào thay cho bốn làn mở sẵn ở màn 3. Bên trái phải lấy `0 → 2 → 4` để tiếp cận 6 và 7. Bên phải cần `1 → 3 → 5` để tiếp cận 8 và 9. Mỗi bên có một phần của bộ ba mà bên kia cần.

| Nhánh | Lượt | ID chọn theo thứ tự | Khay sau từng lượt |
|---|---|---|---|
| Chung | 1–6 | `0 1 2 3 4 5` | `R → RB → RBB → RBBY → RBBYG → RRBBYG` |
| Chung | 7–9 | `8 6 7` | `BBYG → BBYYG → BBYYGG` |
| Thắng | 10–12 | `10 9 12` | `YYGG → YY → ∅` |
| Thắng | 13–18 | `11 14 13 15 16 17` | `R → RR → ∅ → B → BB → ∅` |
| Thua | 10 | `11` | `BBYYGGR` |

Lượt 9 lấy xe 7 mở xe đỏ 11. Lấy ngay 11 để tiến sâu vào nhánh này sẽ thua vì bộ đỏ vừa rời khay ở lượt 7. Đã thử cả bốn lựa chọn ở lượt 10. Các xe 9, 10, 12 đều ghép được, riêng 11 làm đầy khay. Chọn `10 → 9 → 12` dọn ba bộ liên tiếp rồi mới lấy 11.

### 5 · Traffic Master

Mục tiêu là nhìn trước hai lượt khi có năm màu. Hai đường vòng nối hai bên với trục giữa. Sau `0 1 2 3 4 5`, lấy 7 ở giao điểm `(4,3)` vừa ghép đỏ vừa mở 10, 22 và 23. Ở nửa sau, lấy 22 từ phía trong mở 21, rồi 21 mở 18 mà chưa cần lấy 15 ở đầu kia của đường vòng trái.

| Nhánh | Lượt | ID chọn theo thứ tự | Khay sau từng lượt |
|---|---|---|---|
| Chung | 1–6 | `0 1 2 3 4 5` | `R → RP → RPB → RPBG → RRPBG → RRPBGY` |
| Chung | 7–11 | `7 6 8 10 9` | `PBGY → PBBGY → PBBGGY → PGGY → PGGYY` |
| Thắng | 12–15 | `11 14 13 16` | `PPGGYY → PPYY → PPYYR → YYR` |
| Thắng | 16–20 | `12 22 23 21 18` | `YYRB → YYRBB → YYRRBB → YYBB → BB` |
| Thắng | 21–24 | `15 17 19 20` | `BBG → G → GG → ∅` |
| Thua | 12–13 | `13 11` | `PGGYYR → PPGGYYR` |

**Quyết định ở lượt 12.** Khay đang là `PGGYY`. Chọn 11 mở xe xanh lá 14 để ghép `[3, 8, 14]` ở lượt 13. Nếu lấy 13 để mở xe tím 16 trước, khay vẫn còn một chỗ và trạng thái vẫn là `Playing`. Nhưng cả năm xe đi được tiếp theo (11, 12, 16, 22, 23) đều không thể ghép. Chọn 11 lúc này đã muộn một lượt.

Đã thử riêng cả 25 cặp lượt 12–13 từ cùng 11 lượt đầu bằng C04, ngoài 99 lượt trong bảng replay. Chỉ `11 → 14`, `12 → 15` và `23 → 20` còn `Playing` sau lượt 13. Các cặp còn lại đều `Lose/HolderFull`. Trong ba cặp này, chỉ chuỗi đi qua `11 → 14` đã được replay tới thắng.

## Chờ kiểm tra trong Unity

Sau tích hợp, kiểm tra `LoadAll()` và luồng Next tới màn 5 với V03. Khi playtest, ghi thời gian và số lần thử lại từng màn, kiểm tra phản hồi chặn ở màn 2, khả năng nhìn ra hai nhánh ở màn 4 và lựa chọn trước khi đầy khay ở màn 5. Đối chiếu độ khó thực tế của màn 5 với màn 1 trước khi chốt.
