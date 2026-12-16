# Kết quả thiết kế, replay và chấm sao sáu màn

## U3-B · Nhóm 04 · Đo thời gian bằng Mono · 17/12/2026

**PROVISIONAL · 0 mẫu người chơi trên từng màn 01–06.** Giữ nguyên ngưỡng sao và lịch giao thông. Cả sáu màn đều đạt được ba mức sao trên cùng lời giải. Màn 06 có lượt đạt 3 sao sau đúng một đợt phải đợi. Đây là kết quả mô phỏng theo [§3.5](CARMATCH_UPGRADE_03.md) tại `9b5054a4f3889581484c460ebcd8d3ff3d9acc39`. Chưa đủ căn cứ kết luận độ khó với người mới.

### Cùng lời giải, chỉ đổi thời điểm chọn xe cuối

Tính từ lệnh hợp lệ đầu tại giây 0. Với `base`, chọn mỗi giây một xe. Với `atT3` và `atT2`, giữ nguyên tất cả lệnh trước xe cuối, chủ động đợi đến đúng giây T3 hoặc T2 mới bấm xe cuối. Đồng hồ vẫn chạy trong lúc đợi. Ba cột kết quả là giây chốt khi xe cuối đỗ, làm tròn tới 0,01 giây theo [API 1.3](API_CONTRACT.md). Mỗi ca có 0 lần bấm sai và 0 lần bị từ chối.

| ID | Xe | T3 / T2 (giây) | `base` · 3 sao | `atT3` · 2 sao | `atT2` · 1 sao |
|---|---:|---:|---:|---:|---:|
| `level_01` | 6 | 8 / 14 | 6,00 | 9,00 | 15,00 |
| `level_02` | 9 | 12 / 20 | 9,14 | 13,14 | 21,14 |
| `level_03` | 12 | 16 / 26 | 13,03 | 17,71 | 27,71 |
| `level_04` | 18 | 23 / 36 | 18,86 | 24,86 | 37,86 |
| `level_05` | 24 | 32 / 48 | 25,27 | 33,43 | 49,43 |
| `level_06` | 18 | 28 / 42 | 20,43 | 30,00 | 44,00 |

[Stars.json](../Assets/_Game/Resources/Scoring/Stars.json) v2 khai báo riêng sáu ID. Hai ca biên bổ sung ở 01 bấm xe cuối lúc 7,00 và 7,01 giây, chốt đúng 8,00 và 8,01 giây, lần lượt 3 và 2 sao.

| ID | Chuỗi thắng từ `Release.csv` của U3-S đã chạy lại | Đỉnh bãi sau ghép |
|---|---|---:|
| `level_01` | `0 1 2 3 4 5` | 2 |
| `level_02` | `0 1 2 3 4 5 7 6 8` | 6 |
| `level_03` | `0 1 2 3 4 5 8 6 7 9 10 11` | 6 |
| `level_04` | `0 1 2 3 4 5 8 6 7 9 10 11 12 13 14 15 16 17` | 6 |
| `level_05` | `0 1 2 3 4 5 7 6 8 10 9 11 14 12 13 16 15 17 18 19 20 21 22 23` | 6 |
| `level_06` | `0 1 2 3 4 5 8 6 7 9 10 11 12 13 14 15 16 17` | 6 |

**Nhánh thua 06** dùng `0 1 2 3 4 5 6` ở nhịp 1 giây. Lượt 7 lúc 6,00 giây chọn 6 thay cho 8, bãi `0 4 1 5 2 6 3` đầy 7 ô, còn 11 xe trên sân. Kết quả `Lose/HolderFull`, 0 sao, không ghi hồ sơ. Đã có một cảnh báo, chưa có xe cắt ngang.

### Màn 06 · Chờ ở vạch và thời điểm chốt

[Traffic.json](../Assets/_Game/Resources/Scoring/Traffic.json) v1 chỉ bật cho 06. Xe `Compact` đi `LeftToRight`. Báo lần đầu sau 5 giây, cảnh báo 2 giây, cắt ngang 1,4 giây khi làn trống, mở 6 giây trước cảnh báo tiếp theo. Màn 01–05 không có đợt hay thời gian chờ giao thông.

Đếm riêng sự kiện cảnh báo, lần xe ngang thực sự vào làn và đợt có xe phải đợi. Một cảnh báo có thể kết thúc sớm khi xe cuối đã vào làn. Thời gian chờ giao thông là hợp các khoảng từ `Waiting` với lý do `Traffic` tại vạch đến `CrossExit`. Hai xe đợi đồng thời chỉ tính một lần. Cột xe 17 tính riêng phần chờ giao thông của xe cuối. Số giây chờ dưới đây làm tròn đến mili giây.

| Ca | Cảnh báo | Xe ngang | Đợt có chờ | Chờ chung (s) | Xe 17 (s) | Giây chốt / sao |
|---|---:|---:|---:|---:|---:|---:|
| `base` | 2 | 2 | 2 | 1,803 | 0,030 | 20,43 / 3 |
| `atT3` | 3 | 3 | 2 | 1,803 | 0 | 30,00 / 2 |
| `atT2` | 5 | 4 | 2 | 1,803 | 0 | 44,00 / 1 |
| `oneWait` | 2 | 2 | 1 | 0,773 | 0 | 20,90 / 3 |
| `before` | 3 | 2 | 2 | 2,359 | 0 | 26,60 / 3 |
| `after` | 3 | 3 | 3 | 3,603 | 1,244 | 28,04 / 2 |

- **Chờ đồng thời.** Trong `base`, xe 6 chờ từ 8,012858 đến 8,785785 giây. Đợt hai, xe 16 đợi từ 17,155715 và xe 17 từ 18,155715 đến khi mở lúc 18,185785. Xe 17 còn xếp hàng đến 19,581499. Tổng thời gian của xe 17 tại vạch là 1,425784 giây, trong đó 0,030070 giây do đóng đường. Thắng logic lúc 17,000000, chốt và ghi điểm khi đỗ lúc 20,425784.
- **Một đợt có chờ.** Trong `oneWait`, chọn 16 xe đầu như `base`, lùi hai lệnh cuối đến giây 17,50 và 18,50. Chỉ xe 6 phải nhường đường ở đợt đầu. Đợt hai không làm xe nào phải chờ. Vẫn đạt 3 sao.
- **Vào sớm tránh một đợt.** Trong `before` và `after`, chọn 17 xe đầu cách nhau 1,40 giây. Chọn xe 17 ở giây 24,60 thì vào làn lúc 25,755715, trước khi đóng lúc 25,80 theo lịch. Chọn ở giây 24,80 thì tới vạch lúc 25,955715, chờ tới 27,20 và đỗ lúc 28,044285. Chỉ đổi một lệnh 0,20 giây làm thời gian chốt tăng 1,444285 giây.

### Khuyến nghị và độ tin cậy

- Giữ ngưỡng 01 để thử với người mới. Cùng lời giải ở nhịp 1,50 giây/lệnh chốt 8,50 giây được 2 sao, nhịp 2,50 giây/lệnh chốt 13,50 giây vẫn được 2 sao. Cần quan sát lượt đầu để đánh giá khả năng đạt 3 sao.
- Với 06, thử 20 nhịp từ 0,60 đến 2,50 giây, cách nhau 0,10 giây. Cả 20 đều phát cảnh báo và có xe phải chờ. Ở 0,60 và 0,70 giây, hàng đợi đủ 7 lệnh nên lần lượt từ chối 3 và 1 lần bấm mỗi lượt. Thử lại cùng ID ở nhịp kế tiếp đều thắng. Nhịp 1,40 giây chốt 25,80 giây (3 sao), 1,50 giây chốt 28,09 giây (2 sao). Đây là nhịp đặt trước, chưa biết phân bố nhịp bấm của người chơi.
- Kết quả lặp lại ở hai tần số mô phỏng. Độ tin cậy về trải nghiệm người chơi còn thấp. Khi có thể, thu ít nhất 5 lượt thắng thật mỗi màn, gồm lần đầu, bình thường và nhanh. Ghi SHA, cỡ cửa sổ, lệnh sai, đợt thấy, khoảng chờ và kết quả. Tách lượt đợi chủ đích. Nếu người chơi thường xuyên bị dồn chờ, thử kéo dài pha mở trước khi nới ngưỡng và chỉ đổi một biến mỗi lần.

### Căn cứ và giới hạn

Từ clone Level Design, chạy `pwsh -NoProfile -File ../U3-B-level/Run.ps1`. Mono 6.13 và Roslyn đi kèm Unity 6000.3.10f1 chạy mã Domain, Data, Application, CarView, BoardView và ParkingBayView tại SHA trên. Dùng phần khởi tạo và đối tượng giả của nhóm 03 trong `H/FinalMono` cho Unity, HUD, đọc JSON từ đĩa và hồ sơ RAM. Chọn bằng ID qua GameController, kiểm từng lượt với MoveResolver. Không có cửa sổ, không đo tốc độ render hoặc thời gian tìm xe bằng mắt.

58 kịch bản × 2 tần số mô phỏng (30 và 60 Hz) cho 116 lượt, 114 thắng và 2 thua chủ đích, 1.766 lệnh được nhận. Cả 58 cặp khớp chuỗi sự kiện và thời gian. Đối chiếu sáu mã băm cấu hình theo ID và sáu JSON màn với CSV của nhóm 05 sau khi quy về CRLF trong bộ nhớ. Bản 06 trong clone dùng LF. Giữ nguyên tệp trên đĩa.

Bằng chứng cục bộ trong `Builds/Upgrade03/U3-B-level/` gồm `Run.log`, `Inputs.csv`, `Solutions.txt`, `Samples.csv`, `Trace.csv`, `Rounds.csv` và `Waits.csv`. Nhóm 04 chưa chạy Unity Editor, Web hoặc DFS trong lượt này. Nhóm 06 kiểm Unity độc lập, 00 đối chiếu trong báo cáo chung.

## U3-L · Nhường đường và sao theo thời gian · 16/12/2026

**PROVISIONAL · 0 lượt thắng của người chơi ở từng màn 01–06.** Số liệu dưới đây đến từ cấu hình và replay logic trên Core U3-C tại `67c5f8710768a2f4074771d34225af9a38f1347d`. Chưa đo thời gian chơi, số đợt gặp hoặc thời gian chờ. Các mục từ U2-L trở xuống lưu kết quả của các phiên bản trước.

### Thời gian và giao thông

[Stars.json](../Assets/_Game/Resources/Scoring/Stars.json) v2 tra đúng `levelId` theo [API v1.3](API_CONTRACT.md) và [§3.4](CARMATCH_UPGRADE_03.md). Mỗi ngưỡng tính bằng phần trăm giây (cs), gồm cả giá trị biên. Khi thắng, lấy mức cao nhất thỏa điều kiện, trên T2 được 1 sao. Đang chơi hoặc thua được 0 sao.

| ID | Xe | T3 (cs) | T2 (cs) | T3 / T2 (giây) | Giao thông |
|---|---:|---:|---:|---:|---|
| `level_01` | 6 | 800 | 1400 | 8 / 14 | Tắt |
| `level_02` | 9 | 1200 | 2000 | 12 / 20 | Tắt |
| `level_03` | 12 | 1600 | 2600 | 16 / 26 | Tắt |
| `level_04` | 18 | 2300 | 3600 | 23 / 36 | Tắt |
| `level_05` | 24 | 3200 | 4800 | 32 / 48 | Tắt |
| `level_06` | 18 | 2800 | 4200 | 28 / 42 | Bật |

Mỗi ID có dòng riêng. ID hợp lệ mới chưa có dòng dùng mặc định 3000 / 5000 cs và tắt giao thông. Với 06, các mốc thắng giả lập 28,00 / 28,01 / 42,00 / 42,01 giây lần lượt được 3 / 2 / 2 / 1 sao.

[Traffic.json](../Assets/_Game/Resources/Scoring/Traffic.json) v1 chỉ có `level_06`, xe `Compact` đi `LeftToRight`. Lịch sau tính từ lệnh hợp lệ đầu tiên theo §4.2, chưa đo trong game.

| Trường | ms | Hành vi dự kiến |
|---|---:|---|
| `firstWarningMs` | 5000 | Bắt đầu báo ở giây 5. |
| `warningMs` | 2000 | Vẫn cho qua khi cảnh báo. Chạm vạch đúng giây 7 phải đợi, xe đã vào được đi nốt. |
| `crossingMs` | 1400 | Xe ngang chỉ vào khi làn trống. Người chơi vẫn có thể chọn xe hợp lệ lúc chờ. |
| `openAfterCrossingMs` | 6000 | Mở lại khi đuôi xe ngang ra hết. Từ lúc này tính 6 giây đến lần báo tiếp. |

Nếu làn trống ở giây 7 thì mở lại ở 8,4 và báo tiếp ở 14,4. Nếu làn trống lúc 7,3 thì hai mốc thành 8,7 và 14,7. Đồng hồ chạy đến khi xe thắng cuối cùng tới ô, không cộng phạt cố định theo số đợt.

### Màn 06 · Bố cục và lựa chọn

[level_06.json](../Assets/_Game/Resources/Levels/level_06.json) theo schema v1, order 6, bãi 7 ô. Sân logic 9×9 có 81 ô gồm 26 tường, 18 xe, 3 cửa và 34 ô trống khác. Hai hàng dưới cùng thông suốt. Ba cửa ở `(1,0) (4,0) (7,0)`. Khi hiển thị 9×11, sân dịch lên 2 hàng, đường ngang ở y = 1 và bảy ô đỗ ở y = 0.

Theo §4.1, đổi cột và hàng đếm từ 1 ở góc trái trên thành `x = cột − 1`, `y = 9 − hàng`. Mỗi ô xe ghi ID và màu theo ký hiệu A = Red (6), B = Blue (6), C = Green (3), D = Yellow (3).

| Hàng bản phác | y | x = 1 | x = 4 | x = 7 | x có tường |
|---|---:|---|---|---|---|
| 1 | 8 | 15A | 16A | 17B | — |
| 2 | 7 | 12A | 13B | 14B | 2, 3, 5, 6 |
| 3 | 6 | 9B | 10C | 11D | 2, 3, 5, 6 |
| 4 | 5 | — | — | — | — |
| 5 | 4 | 6C | 7D | 8A | 0, 2, 3, 5, 6, 8 |
| 6 | 3 | 3D | 4A | 5B | 0, 2, 3, 5, 6, 8 |
| 7 | 2 | 0A | 1B | 2C | 0, 2, 3, 5, 6, 8 |
| 8–9 | 1–0 | — | — | — | — |

Ban đầu đi được 3 xe `0 1 2`, còn 15 xe bị chặn. Giữ ba lối đều để người mới dễ đọc đường khi học tín hiệu, giảm 6 xe so với 05. Đi lặp trái → giữa → phải hai hàng rồi chọn tiếp bên trái sẽ thua. Cần nhìn cặp đỏ và đổi thứ tự. Sau khi lấy xe 8, hàng ngang y = 5 thông ra cửa phải, số lựa chọn tăng từ 3 lên 9 (`6 7 9 10 11 12 14 15 17`). Cả hai chuỗi có đường thẳng tới cửa logic ở mỗi lượt, dài 2–8 bước trên chuỗi thắng. Đường đến ô đỗ còn phụ thuộc vị trí chèn.

### Hai nhánh đã replay bằng Core

- **Thắng** với `0 1 2 3 4 5 8 6 7 9 10 11 12 13 14 15 16 17`. Đỉnh sau ghép 6/7, kết thúc sân và bãi đều rỗng.
- **Thua** với `0 1 2 3 4 5 6`. Đỉnh sau ghép 7/7, còn 11 xe trên sân. Xe 6 chỉ tạo cặp xanh lá, bãi đầy với phân bố 2A, 2B, 2C, 1D.

Sau lượt 6, cả `6 7 8` đều đi được. Thử hai lệnh trên cùng trạng thái gốc không làm đổi trạng thái đó. Lượt 7A chèn đủ 7 ô rồi ghép ba xe đỏ trước khi xét đầy, còn 4 ô đã dùng. Lượt 7B kết thúc do `HolderFull`, lệnh tiếp trả `GameOver`. Các lượt 8–18 nối từ 7A. Ô chèn đếm từ 1 bên trái, các dãy ID ghi theo thứ tự trong bãi.

| Lượt | Xe | Ô chèn | ID sau chèn | ID ghép | ID sau ghép | Ô dùng | Xe trên sân | Kết quả |
|---|---:|---:|---|---|---|---:|---:|---|
| 1 | 0 | 1 | `0` | — | `0` | 1 | 17 | Playing |
| 2 | 1 | 2 | `0 1` | — | `0 1` | 2 | 16 | Playing |
| 3 | 2 | 3 | `0 1 2` | — | `0 1 2` | 3 | 15 | Playing |
| 4 | 3 | 4 | `0 1 2 3` | — | `0 1 2 3` | 4 | 14 | Playing |
| 5 | 4 | 2 | `0 4 1 2 3` | — | `0 4 1 2 3` | 5 | 13 | Playing |
| 6 | 5 | 4 | `0 4 1 5 2 3` | — | `0 4 1 5 2 3` | 6 | 12 | Playing |
| 7A | 8 | 3 | `0 4 8 1 5 2 3` | `0 4 8` | `1 5 2 3` | 4 | 11 | Playing |
| 7B | 6 | 6 | `0 4 1 5 2 6 3` | — | `0 4 1 5 2 6 3` | 7 | 11 | Lose / HolderFull |
| 8 | 6 | 4 | `1 5 2 6 3` | — | `1 5 2 6 3` | 5 | 10 | Playing |
| 9 | 7 | 6 | `1 5 2 6 3 7` | — | `1 5 2 6 3 7` | 6 | 9 | Playing |
| 10 | 9 | 3 | `1 5 9 2 6 3 7` | `1 5 9` | `2 6 3 7` | 4 | 8 | Playing |
| 11 | 10 | 3 | `2 6 10 3 7` | `2 6 10` | `3 7` | 2 | 7 | Playing |
| 12 | 11 | 3 | `3 7 11` | `3 7 11` | ∅ | 0 | 6 | Playing |
| 13 | 12 | 1 | `12` | — | `12` | 1 | 5 | Playing |
| 14 | 13 | 2 | `12 13` | — | `12 13` | 2 | 4 | Playing |
| 15 | 14 | 3 | `12 13 14` | — | `12 13 14` | 3 | 3 | Playing |
| 16 | 15 | 2 | `12 15 13 14` | — | `12 15 13 14` | 4 | 2 | Playing |
| 17 | 16 | 3 | `12 15 16 13 14` | `12 15 16` | `13 14` | 2 | 1 | Playing |
| 18 | 17 | 3 | `13 14 17` | `13 14 17` | ∅ | 0 | 0 | Win |

### Kiểm chứng U3-L và bàn giao

- Chạy `pwsh -NoProfile -File ../U3-L/Verify.ps1` từ clone `Builds/Upgrade03/Source` của Level Design. Mono 6.13 và Roslyn đi kèm Unity 6000.3.10f1 biên dịch Domain, Data và chương trình kiểm riêng. Có cảnh báo CS1701 giữa Newtonsoft.Json và tham chiếu netstandard 2.0/2.1.
- `LevelRepository.LoadFromJson` nạp 6/6 tệp theo đầu vào đảo thứ tự. Đúng ID, order, số xe và sức chứa. Năm JSON 01–05 khớp cả Git blob và từng byte checkout của SHA gốc theo bộ lọc Git của clone. Giữ nguyên `Stars.json.meta`. Ba GUID của màn 06, Stars và Traffic đều duy nhất trong Assets.
- `LevelRulesCatalog.Parse` và `For` đọc đúng sáu dòng và lịch. ID mới chỉ thử trong bộ nhớ. Từ chối đúng 9 cấu hình thiếu hoặc sai. `TimeStarPolicy` đạt 24 ca biên thắng, 12 ca chưa thắng hoặc thua và 2 ca làm tròn.
- Mỗi chuỗi bắt đầu bằng `PuzzleRules.CreateInitialState`. `MoveResolver.TryApplyMove` và `Pathfinder` xác nhận 8 chuỗi cũ từ `ParkingReplayTests` (99 lượt) và 2 chuỗi 06 (25 lượt). Tổng 124 lượt, trong đó 87 lượt thuộc 6 chuỗi thắng. Trên 06, 1.932 lần đối chiếu từng xe còn lại với từng ô đỗ trước mỗi lượt đều khớp khả năng đi và đích đến.
- Bằng chứng cục bộ cho 05 và 06 nằm trong `Builds/Upgrade03/U3-L/`, gồm `Routes.txt`, `Replay.csv`, `Hashes.csv`, `checks.log` và `compile.log`. Đây là replay chuỗi chọn tay, chưa chạy DFS, Unity, hoạt ảnh hoặc Web. Chờ 05 kiểm độc lập và 06 kiểm tích hợp. U3-B cần đo lượt chơi thật, tách lượt cố tình chờ, kiểm khả năng thấy cảnh báo và đạt 3 sao sau một lần chờ.

## Lịch sử U2-L · Ngưỡng sao theo ID · 16/12/2026

**Với cách chấm theo bước của UPGRADE 02, mọi lần thắng đều đạt 3 sao.** Gọi N là số xe ban đầu, S là số lệnh chọn xe hợp lệ được nhận trong riêng lần chơi này và M là số lệnh tối thiểu để thắng. Sau k lệnh còn N − k xe trên sân. Mỗi lệnh lấy đúng một xe, không sinh thêm xe. Muốn thắng phải dọn hết cả sân lẫn bãi. Replay thắng chứng minh mỗi màn dưới đây có lời giải, do đó **S = M = N**. Đỉnh bãi, thời gian, xe bị chặn và các lần chơi trước không tham gia tính điểm.

Ở U2-L, `Stars.json` dùng `version = 1` theo [API v1.2](API_CONTRACT.md) và [mục II.D2](CARMATCH_UPGRADE_02.md). Tra theo `id` của màn, độc lập với `order`. Hai số nguyên `a` và `b` là mức dư so với M, thỏa `0 ≤ a < b`. Với lần thắng, `S − M` từ 0 đến a được 3 sao, trên a đến b được 2 sao, trên b được 1 sao. Thua hoặc bỏ lượt nhận 0 sao. Nếu thắng mà S khác N, cần báo lỗi đếm và không ghi kỷ lục.

| ID | Thử thách thiết kế | M | (a, b) | S cho 3 sao | S cho 2 sao | S cho 1 sao | Replay thắng đã kiểm |
|---|---|---:|---|---:|---:|---:|---|
| `level_01` | Ghép ba cùng màu | 6 | (0, 1) | 6 | 7 | ≥ 8 | 6 bước · 3 sao |
| `level_02` | Mở đường qua khe tường | 9 | (0, 1) | 9 | 10 | ≥ 11 | 9 bước · 3 sao |
| `level_03` | Chọn màu khi bãi gần đầy | 12 | (0, 2) | 12 | 13–14 | ≥ 15 | 12 bước · 3 sao |
| `level_04` | Phối hợp hai nhánh để ghép liên tiếp | 18 | (1, 3) | 18–19 | 20–21 | ≥ 22 | 18 bước · 3 sao |
| `level_05` | Nhìn trước hai lượt với năm màu | 24 | (2, 4) | 24–26 | 27–28 | ≥ 29 | 24 bước · 3 sao |

**Mọi giá trị S lớn hơn M trong bảng chỉ dùng để thử hàm quy đổi**, kể cả 19 bước ở màn 4 và 25–26 bước ở màn 5. Người chơi hiện không thể thắng với 1 hoặc 2 sao. Nếu thay đổi luật lấy xe, cần xác minh lại M.

### Kiểm chứng U2-L

Tại SHA gốc `27b4face75aa05fb965cae012a3d9645e49eec2f`, chạy `pwsh -NoProfile -File ../Checks/Verify.ps1` từ clone LevelDesign trong `Builds/Upgrade02/Source`. Biên dịch Domain và Data trong bộ nhớ. Bằng chứng cục bộ tại `Builds/Upgrade02/Checks/U2-L.log`.

- **Dữ liệu thật.** Nạp bằng `LevelRepository.LoadFromJson`. Năm ID khớp một phần tử cấu hình mỗi ID. Đối chiếu thứ tự, số xe, SHA-256 của tệp và chuỗi lời giải với `U2-S.json` của Solver. Phát lại bằng `MoveResolver.TryApplyMove` từ trạng thái mới, kiểm tra số xe còn lại sau mỗi lệnh rồi gọi `StarScoring.Calculate`. Cả 5 chuỗi Solver thắng sau tổng cộng 69 lệnh, tương ứng 15/15 sao nếu người chơi thắng đủ bộ. Tám chuỗi P04 riêng khớp 99 lệnh. Ba nhánh `Lose/HolderFull` ở màn 3–5 đều được 0 sao.
- **Dữ liệu giả lập.** Hàm chấm đúng 26 mẫu thắng từ S = M đến M + b + 2 trên năm cấu hình. Cả 20 mẫu sai đều bị từ chối, gồm S < M khi thắng, a âm, a = b và a > b. Mười mẫu `Playing` hoặc `Lose` trả 0. Hai mẫu thắng 12 bước với đỉnh bãi giả lập 3 và 5 đều được 3 sao.
- **ID mới.** Khi thiếu ID trong bảng, dùng mặc định `(0, 1)`. Thử tra cứu trong bộ nhớ với `level_future`, M = 15 và S lần lượt 15, 16, 17 cho 3, 2, 1 sao. Không thêm màn giả. U2-T cần kiểm tra lại việc đọc `Scoring/Stars` bằng `JsonUtility`, áp dụng mặc định và lưu tiến độ trong game. U2-L chưa chạy Unity, Web hoặc DFS mới.

## UPG-L · Nối sân với bảy ô đỗ · 16/12/2026

**Giữ nguyên cả năm JSON.** Mỗi màn có một cửa ở đáy và cả hàng đáy trống liên tục. Có thể nối xuống làn từ mọi ô của hàng này trong phạm vi puzzle gốc. Màn 5 có những lượt cần đi qua cửa giữa do tường và xe còn trên sân. Không cần ép mọi xe qua cửa giữa ở bất kỳ màn nào.

### Bảng chuyển đổi theo [API v1.1](API_CONTRACT.md) và [mục 3](CARMATCH_UPGRADE_01.md)

Tọa độ tính từ 0, gốc dưới trái. Bù theo thứ tự trái / phải / trên. `W` là chiều rộng lẻ nhỏ nhất ≥ cả 7 và chiều rộng gốc. Bù cột dư bên phải, bù một hàng trên nếu chiều cao gốc chẵn. Từ ô logic `(x,y)`, cộng `(bù trái,2)` cho mọi xe, tường và cửa. Hàng đáy logic `y=0` thành `y=2`, làn ngang trống chiếm toàn bộ `y=1`, bãi ở `y=0`.

| ID / order | Gốc | Bù | Puzzle sau bù | Sân cuối | Cửa logic → hiển thị | x đáy logic → x nối tại y=2 | x đỗ / x tường ở bãi |
|---|---|---|---|---|---|---|---|
| level_01 / 1 | 5×5 | 1/1/0 | 7×5 | 7×7 | (2,0) → (3,2) | 0–4 → 1–5 | 0–6 / không |
| level_02 / 2 | 6×6 | 0/1/1 | 7×7 | 7×9 | (2,0) → (2,2) | 0–5 → 0–5 | 0–6 / không |
| level_03 / 3 | 7×7 | 0/0/0 | 7×7 | 7×9 | (3,0) → (3,2) | 0–6 → 0–6 | 0–6 / không |
| level_04 / 4 | 8×8 | 0/1/1 | 9×9 | 9×11 | (3,0) → (3,2) | 0–7 → 0–7 | 1–7 / 0 và 8 |
| level_05 / 5 | 9×9 | 0/0/0 | 9×9 | 9×11 | (4,0) → (4,2) | 0–8 → 0–8 | 1–7 / 0 và 8 |

Ô đỗ số 1–7 có chỉ số `i=0…6`, tâm `((W−7)/2+i,0)`. Đếm từ trái và từ trên theo số 1, các cột đỗ là 1–7 ở màn 1–3 và 2–8 ở màn 4–5. Hai hàng cuối lần lượt là 6/7, 8/9, 8/9, 10/11, 10/11. Tường bù chỉ nằm trong phần puzzle. Ví dụ màn 1 có thể tới ô đỗ 1 bằng cách xuống làn tại x=1 rồi sang x=0, không đi qua tường tại (0,2).

| Màn | ID xe | y logic thấp nhất của xe / tường | Tường gốc + bù puzzle | Xe / tường trên đáy gốc | ID đi được lúc đầu | Đi được / tổng | Bị chặn |
|---|---|---|---:|---|---|---:|---:|
| 1 | 0–5 | 1 / không có | 0 + 10 | 0 / 0 | 0–5 | 6/6 | 0 |
| 2 | 0–8 | 1 / 3 | 5 + 13 | 0 / 0 | 0–5 | 6/9 | 3 |
| 3 | 0–11 | 3 / 4 | 9 + 0 | 0 / 0 | 0–3 | 4/12 | 8 |
| 4 | 0–17 | 2 / 2 | 26 + 17 | 0 / 0 | 0, 1 | **2/18** | 16 |
| 5 | 0–23 | 1 / 1 | 30 + 0 | 0 / 0 | 0, 1, 2 | **3/24** | 21 |

Màn 4 và 5 cùng hiển thị 9×11 nhưng khác đường vào đáy. Ở màn 4, hàng logic y=2 chỉ hở tại x=1,6. Bên dưới còn hàng y=1 trống suốt 8 cột. Màn 5 có tường tại x=1–3 và 5–7 trên cả hai hàng y=1,2, chỉ hở ở x=0,4,8. Mở thêm điểm nối ở dưới vẫn giữ các nút chặn này.

### Vì sao không đổi nước đi và cách tính đường ngắn nhất

1. Cả 35 ô đáy gốc đều không có xe hoặc tường lúc đầu. `MoveResolver.TryApplyMove` chỉ loại ID khỏi `RemainingCarIds`, không sinh hay di dời xe trong puzzle. Vì thế đoạn đáy chứa cửa vẫn trống trong mọi trạng thái logic đạt được. Xe đang chạy có thể tạm chiếm đường vật lý, cần điều phối riêng theo mục 4 của đề bài.
2. Đường cũ tới cửa đã chạm đoạn này. Ngược lại, từ một điểm bất kỳ trên đoạn, đi ngang giữa các ô kề trống luôn tới cửa cũ. Hai điều kiện đi được tương đương. Tập ID hợp lệ và deadlock giữ nguyên. Với cùng ID được chọn, luật khay và xét kết quả cũng giữ nguyên. Không dùng làn để quay lại puzzle. Không áp dụng kết luận cho đáy có vật cản hoặc cửa khác biên nếu chưa chứng minh lại.
3. Dùng trạng thái **trước** khi lấy xe. Với mỗi x logic trên đoạn, gọi d(x) là số bước BFS trong puzzle tới (x,0). Đặt b là x hiển thị của ô giữ chỗ. Chọn giá trị nhỏ nhất của `d(x) + 1 + abs(x + OffsetX − b) + 1`. Hai bước dọc là xuống làn và vào ô. Mọi đường hợp lệ phải qua một điểm nối, và từ đó đi ngang trên làn trống đạt đúng cận này. Phá hòa theo BFS trên, phải, dưới, trái tính trên toàn đường. Không cộng thêm một chặng bắt buộc qua cửa cũ.

Ví dụ ở lượt đầu màn 4, xe 0 đi từ (1,4) hiển thị thẳng tới ô 1 tại (1,0) trong 4 bước. Ép qua (3,2) rồi tới cùng đích mất 8 bước. Màn 5, xe 0 tới ô 1 trong 4 bước thay vì 10 qua (4,2). Xe 1 ở trục giữa lại phải qua (4,2) ở lượt 2.

### Đối chiếu tám chuỗi và điểm giữa

Dùng nguyên [bảng chuỗi ID L02](#nhật-ký-nạp-và-replay-l02--15122026) bên dưới. Đích mỗi xe là vị trí của ID trong `HolderAfterInsert` ngay khi nhận lệnh. Các tổng dưới đây tính số cạnh với đích này cố định, chưa tính đổi đích, dồn bãi hoặc chờ xe. Cột “qua cửa” đếm đường ngắn nhất được chọn có chạm cửa cũ. Tâm biên là `(W/2 lấy phần nguyên,2)`, tâm làn có cùng x ở y=1. “Bắt buộc” đếm lượt mà chặn riêng tâm biên trên bản sao làm mất mọi đường tới ô đỗ đó.

| Màn | Kết quả | Lượt | Đỉnh sau ghép | Bước ép qua cửa → ngắn nhất | Qua cửa | Qua tâm biên | Bắt buộc | Qua tâm làn |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | Win | 6 | 2 | 42 → 36 | 0 | 0 | 0 | 3 |
| 2 | Win | 9 | 3 | 59 → 55 | 4 | 1 | 0 | 3 |
| 3 | Win | 12 | 6 | 121 → 105 | 0 | 0 | 0 | 6 |
| 3 | Lose/HolderFull | 7 | 7 | 69 → 53 | 0 | 0 | 0 | 2 |
| 4 | Win | 18 | 6 | 202 → 182 | 2 | 1 | 0 | 9 |
| 4 | Lose/HolderFull | 10 | 7 | 102 → 96 | 1 | 1 | 0 | 5 |
| 5 | Win | 24 | 6 | 244 → 226 | 14 | 14 | 10 | 14 |
| 5 | Lose/HolderFull | 13 | 7 | 113 → 99 | 7 | 7 | 5 | 7 |

- **Màn 1 và 3** không chạm tâm biên trong các chuỗi này. Cả năm màn đều có xe đi ngang qua tâm làn hoặc rẽ tại đó để vào ô giữa.
- **Màn 2 và 4** có cửa cũ lệch trái một cột so với tâm sau bù. Xe 1 ở lượt 5 màn 2 và xe 6 ở lượt 8 cả hai nhánh màn 4 đi qua tâm biên theo thứ tự BFS. Bỏ điểm này vẫn có đường dài bằng nhau.
- **Màn 5** trùng cửa và tâm biên. Trên nhánh thắng, các ID `1 4 7 10 13 16 22 23 21 18` buộc qua đó vì tường và xe còn lại ngăn đường vòng ra hai mép. ID 20 ở lượt cuối có đường vòng dài hơn. Với ID 3, 9, 12, BFS chọn qua tâm trong số các đường ngắn bằng nhau. Trên nhánh thua, các ID `1 4 7 10 13` buộc qua tâm. Đây là điểm trên đường đi, không cần dừng hoặc đặt mũi tên đích.

### Căn cứ và giới hạn UPG-L

Tại `805ea932008b81b1999465a37f97340259e6ca78`, chạy `pwsh -NoProfile -File Builds/Upgrade01/UPG-L/Verify.ps1` trong worktree LevelDesign. Probe cục bộ biên dịch Data và Domain của SHA gốc trong bộ nhớ, nạp năm JSON bằng `LevelRepository.LoadFromJson`. Bằng chứng cục bộ trong `Builds/Upgrade01/UPG-L/` gồm `Summary.txt`, `Routes.csv` (đường từng lượt), `SHA256.csv`, `Probe.cs` và lệnh trên. Thư mục này không đưa vào Git.

- Tạo trạng thái mới cho mỗi chuỗi trên bản gốc và bản sao dùng đoạn đáy làm tập cửa. So `GetLegalMoves`, replay bằng `TryApplyMove` và so ID còn lại, thứ tự trước ghép, bộ ba, khay cuối mỗi lượt, trạng thái và lý do. Khớp 5 chuỗi thắng, 3 chuỗi thua, 99 lượt kể cả tiền tố lặp.
- Trên bản sao hiển thị, mỗi lần cho phép vào đúng một đích từ làn. Dùng `Pathfinder.FindExitPath` của SHA gốc để kiểm tra mọi ID còn trên sân trước mỗi lượt với 7 đích. Cả 7.329 phép thử khớp tập đi được gốc, gồm 2.408 đi được và 4.921 bị chặn. Với từng xe được chọn, 693/693 độ dài tới bảy đích khớp giá trị nhỏ nhất tính từ BFS tới từng ô đáy.
- Đây là số liệu đối chiếu cho UPG-C, UPG-P và UPG-S. SHA gốc chưa có `ParkingLayout` và `FindParkingPath`. Chưa chạy hai API mới, Solver, Unity, Play Mode hoặc Web trong UPG-L. Cần đối chiếu lại với mã tích hợp trước khi kết luận K01–K03.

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
