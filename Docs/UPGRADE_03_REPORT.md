# Park & Pop · Upgrade 03

**Đã nghiệm thu cục bộ 15/15 task.** Chưa phát hiện lỗi P0/P1 trong phạm vi đã kiểm. [Tiến độ từng task](UPGRADE_03_STATUS.md) · [Ca kiểm thử](QA_REPORT.md) · [Chuỗi xe và dữ liệu](LEVEL_RESULTS.md) · [Hợp đồng](API_CONTRACT.md).

Nhánh cục bộ `upgrade/03-integration` bắt đầu từ `9a0e10a9478340920294141e26c0b57ff988bf10`. Nguồn Web 02 `fabff2972ce8a3165bae25e278b90b01e81fde70` là tổ tiên, cùng cây game. Giữ lại hai asset của chủ dự án ở checkout develop. Bản kế hoạch được chép riêng tại 2fc695b. Các đường dẫn bằng chứng ghi theo tên nhóm, ví dụ `Presentation/T` là `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade03/T`. Bằng chứng cục bộ nằm ngoài Git.

## Chơi thử trên máy dự án

[Mở game](http://127.0.0.1:8693/) · [Thử khung hẹp](http://127.0.0.1:8693/embed.html) · [Ảnh và clip](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Gallery.html) · [Hướng dẫn Solver và Replay](SOLVER_GUIDE.md). Nếu chưa mở được trang, dùng lệnh trong mục [Gói Web dùng chung](#gói-web-dùng-chung).

1. Dùng cùng trình duyệt và cùng địa chỉ khi kiểm tra lưu. Thắng 01–05 để mở 06. Ở màn 06, thử ngắm bàn cờ, bấm nền và chọn xe đang bị chặn. Đồng hồ phải đứng ở 00:00 cho tới khi chọn được xe đầu tiên.
2. Khi xe ngang qua, bấm thêm xe ở hai lối. Quan sát đèn, khói lúc phanh và thứ tự đi tiếp. Mở xác nhận về sảnh, đổi tab rồi quay lại. Xe chỉ đi tiếp sau khi đóng xác nhận. Thử giữ chuột trên nền, sang tab khác nhả chuột rồi quay lại rê qua xe. Đừng bấm cho tới khi đã kiểm xem xe có tự chạy không.
3. Thử về sảnh giữa lượt, sau đó thắng lại, tải lại trang, cuộn từ các thẻ cuối về 01. So thời gian và số sao. Hãy ghi lại thời gian thắng đầu tiên, thời gian tốt nhất và số lần phải chơi lại, nhất là màn 05–06. Ghi thêm nếu khó nhận ra biển báo, xe được phép đi hoặc chữ ở màn hình hẹp.
4. Trong Unity Hub, mở đúng thư mục `C:/Users/hoang/.codex/worktrees/upgrade-03-integration/CarMatch` bằng 6000.3.10f1. Vào **Tools**, chọn **Solver → Dashboard** trong menu của game để kiểm **Solve All** và thử tạm dừng lúc xe đang chờ. Checkout ở ổ E vẫn là develop.

<details>
<summary>Gợi ý hai nhánh ở lượt thứ bảy của màn 06</summary>

Chọn hàng ba xe sát bãi nhất từ trái sang phải, rồi làm tương tự với hàng ngay trên. Ở hàng tiếp theo, xe xanh lá bên trái sẽ làm đầy bãi. Thử lại và chọn xe đỏ bên phải để ghép ba đỏ. Sau đó chọn trái, giữa của hàng này rồi lần lượt từng hàng từ dưới lên, trái sang phải. Nếu đang đủ bảy lệnh chờ, đợi có chỗ và chọn lại chiếc chưa đi.

</details>

## Sao, thời gian và hồ sơ

Lệnh hợp lệ đầu tiên bắt đầu đồng hồ. Chờ xe qua đường tính vào thời gian chơi. Hộp xác nhận rời sân, mất focus và ẩn tab tạm dừng cùng phiên. Mỗi lệnh cần một lần tới ô. Khi logic thắng và đủ lượt tới ô thì chốt thời gian trước hiệu ứng ghép. Kết quả, so ngưỡng và kỷ lục dùng cùng giá trị làm tròn đến 0,01 giây.

| Màn | Số xe | Tối đa để nhận 3 sao | Tối đa để nhận 2 sao |
|---|---:|---:|---:|
| 01 | 6 | 8 giây | 14 giây |
| 02 | 9 | 12 giây | 20 giây |
| 03 | 12 | 16 giây | 26 giây |
| 04 | 18 | 23 giây | 36 giây |
| 05 | 24 | 32 giây | 48 giây |
| 06 | 18 | 28 giây | 42 giây |

Thắng chậm hơn vẫn được 1 sao. **PROVISIONAL** do chưa có mẫu người chơi thật trong đợt này. Bảng [Stars.json](../Assets/_Game/Resources/Scoring/Stars.json) tra theo ID. Khi thiếu hàng riêng cho ID mới, mặc định 30 và 50 giây, kèm cảnh báo.

Ví dụ trong `Presentation/T/migration.json`, năm màn đã thắng với 15 sao từ v1 được nhập theo ID vào `CarMatch.Progress.v2`. Mỗi màn có preservedStars = 3, hasTime = false, bestTimeStars = 0. Số 0 trong bestTimeCs khi đó chỉ là giá trị lưu trữ. Sảnh tính 5/6 và 15/18. Lần thắng mới bắt đầu lập kỷ lục thời gian riêng. Game giữ v1, kiểm tra đọc lại sau ghi và sao lưu bản v2 lỗi trước phục hồi. Khi không thể ghi an toàn, chỉ lưu trong phiên.

## Màn 06 · Nhường đường

Sân 9×9 có ba cửa, 26 ô tường và bốn màu. [Traffic.json](../Assets/_Game/Resources/Scoring/Traffic.json) chỉ bật cho `level_06`. Cảnh báo sau 5 giây và đóng sau 2 giây cảnh báo. Xe trong làn đi hết trước khi xe ngang đi từ trái sang phải trong 1,4 giây. Tính 6 giây mở kể từ lúc đuôi xe ngang ra hết trước cảnh báo tiếp. Không cộng phạt cho mỗi đợt.

- Thử thắng bằng ID `0 1 2 3 4 5 8 6 7 9 10 11 12 13 14 15 16 17`. Lượt 7 ghép [0,4,8] và còn [1,5,2,3].
- Thử thua bằng ID `0 1 2 3 4 5 6`. Bãi [0,4,1,5,2,6,3] đầy, trên sân còn 11 xe.
- Hai nhánh này được 04 chạy qua luật thật tại d93629c. Xem `LevelDesign/U3-L/Replay.csv` và `Verify.log` với 124 lệnh trên 10 nhánh, bao gồm 99 lệnh cũ. Năm JSON trước giữ nguyên.

## Kiểm tra thành phần trước tích hợp đầy đủ

| Nguồn | Điều đã kiểm tra | Bằng chứng |
|---|---|---|
| ea4ae0d | Mono 132/132 Domain, 165/165 Data. Đối chiếu 500.000 mẫu làm tròn, kể cả giới hạn số nguyên. 28,004 và 28,005 giây cho 28,00 và 28,01. | CoreGameplay/U3-C · Domain.xml, Data.xml, verify.log |
| 55efed8 | Unity sinh lại hai lượt giữ 80 tệp. Đã xem ảnh ở cỡ nhỏ và bảng 05. Cả 54 fileID cũ và 83 giá trị minMaxState của xe được giữ. | ArtAsset · Pass1.txt, Pass2.txt, Before35.png, After35.png, UI.png, Board05-640.png |
| 7a8fad0 | Probe Mono dùng lớp Unity mô phỏng, 5.601 đối chiếu, 0 lần gọi PlayerPrefs. Hai chuỗi có ghép và dịch ô khớp trace ở 30, 60 fps và khung dài. Node kiểm 8 chuỗi DOM mô phỏng. | Presentation/T · Probe.log, TimingHashes.txt, Focus.log, QA.md |

Mốc T dùng bảng thử riêng và năm màn cũ. Các phép đo thành phần không cộng vào số ca Unity tích hợp.

## Kiểm tra giao thông, chuyển động và tiến độ

- Ở `Presentation/G/drain.csv`, đường đóng lúc 7,000 giây. Xe 1 đã vào nên đi tiếp. Đuôi xe ra lúc 7,300. Ô tô ngang đi từ 7,300 đến 8,700. Xe 2 tự vào ngay lúc 8,700. Thời điểm này do bộ thử đặt lệnh và đo qua GameController trên Mono.
- Sau chỉnh chuyển động, `Presentation/V/MonoFinal/Win-60-0-True.csv` đo lượt thắng còn xe cuối bị chặn. Xem các sự kiện LogicWin, Waiting, CrossExit, Parked, Finish. Logic thắng lúc 35,200071 giây. Xe đợi từ 36,355786 đến 36,700071 và chốt khi đỗ lúc 37,544356 giây. Lượt bấm dồn ở `burst-Win-60.csv` mất 22,741424 giây và có hai đợt xe ngang. Đây là ca tự động có chủ đích.
- 00 kiểm riêng 30 trace Mono với 2.110 dòng sự kiện của V. Kiểm thứ tự lệnh, giới hạn bảy lệnh, giờ tăng, quyền qua đường, thời lượng xe ngang và chốt điểm. Xem `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/V-mono-final.csv`.
- `Presentation/V/Before` và `Presentation/V/Final` là ảnh và số đo trong Unity, trước khi làm giao diện H. Trên 6.470 mẫu xe sau sửa có 1.422 mẫu di chuyển bật đèn và 787 mẫu chờ không phát thêm khói. Có 2.130 cặp vị trí và góc cùng mốc trùng nhau ở 30 và 60 fps. Đã sửa xe quay theo ô cũ khi đích đổi lúc chờ. Mô hình hộp chữ nhật bao xe 3 và 5 cho thấy khả năng chạm góc, nên 03 đã đo trực tiếp đỉnh mesh trong Unity. Khoảng hở nhỏ nhất trong 123 mẫu là 0,009508 ô. Xem `Analysis.log`, `clearance.csv` và `L6-30-09633333-turn35.png`. Phép đo chỉ bao phủ đoạn đã lấy mẫu.
- QA phát hiện T08 khi sao lưu v2 hỏng không thành công và có bản ghi v1 thiếu trường. Thông báo thiếu trường che cảnh báo chỉ lưu trong phiên. Tại f549827, ưu tiên cảnh báo lưu tạm và giữ v2 gốc. Xem `QA/Q0-prep/Controller2.log`, `Presentation/T-fix/Before.log`, `After.log` và `Presentation/V/Base/play.xml` (8/8 ca chọn lọc).
- Lần thử Play Mode của 03 trước H có 18/20 ca đạt. Hai ca G03 và K08 vẫn kiểm đèn tắt khi xe chạy hoặc chờ, trái với mục 8.1. Log probe V còn có ngoại lệ của UnityEditor.Search.SearchDatabase lúc khởi động cả trước và sau sửa. Không dùng kết quả thử chọn lọc để thay kiểm tra đầy đủ.

## Solver Dashboard

Tại d97793c, Unity chạy 94/94 EditMode nhóm Solver. Dashboard qua menu Editor đạt 45 phép đối chiếu. Cả sáu màn đều có lời giải Win qua MoveResolver với 6, 9, 12, 18, 24, 18 lệnh. Tổng 87 gồm 69 lệnh cho năm màn cũ. CSV có SHA-256 nguồn màn và cấu hình. Khi nội dung màn, bảng sao hoặc lịch đổi, cần giải lại trước khi dùng kết quả. Xem `Solver/SVerify/Solver1.xml`, `Checks.txt`, `Release.csv`, `Trace.csv` và `Limit.csv`. Số lệnh tối thiểu không cho biết thời gian tối ưu.

Fixture `qa_seven` có ID xe 42, 7, 81. Solver kiểm được cả ba biến thể trong RAM. Hai biến thể dùng ngưỡng 11 và 17 giây với lịch tắt hoặc lịch riêng 1000/500/900/2000 ms. Biến thể còn lại dùng ngưỡng dự phòng. Mỗi lần nạp lại Resources đều chỉ có sáu màn thật.

## Giao diện và hồ sơ

Tại 8f77d3d, kiểm tra 11 tệp khớp với bản thử. Unity 6000.3.10f1 thực hiện 1.664 phép đối chiếu trong 578 khung ở 640×308, 640×360, 1280×720, 360×640 và 390×648. Kiểm 98 ảnh và 478 sự kiện bằng `node Check.cjs Final` trong `Presentation/H`. Trong log khởi động vẫn có ngoại lệ UnityEditor.Search như trước. `Presentation/H/Play/play.xml` đạt 15/15 Play Mode chọn lọc. Số liệu này chỉ áp dụng cho Editor.

- Trong `Presentation/H/Final`, mở `640x308-100min.png` để xem đồng hồ ba chữ số phút và bảy gạch, `640x308-warning6.png` để xem chín gạch và cảnh báo, `390x648-held.png` để xem xe chờ. Lúc hết xe trên sân, HUD phân biệt đang đỗ với đợi xe qua. Mũi tên vàng ở vị trí đỗ chỉ đích đến.
- So `390x648-result1.png`, `390x648-result2.png`, `390x648-result3.png` và `390x648-record.png`. Ảnh `390x648-legacy5.png` cho thấy màn 1 vẫn có ba sao cũ sau lượt mới 16,50 giây. Các màn chưa lập kỷ lục có nhãn riêng.
- Xem `390x648-manualDown.png`, `390x648-manualUp.png` và `trace.csv` để đối chiếu cuộn tới thẻ 9–10 và quay lại chọn màn 1. Lượt 06 đầu mất 37,54 giây, đạt 2 sao, tổng 17/18 ở `390x648-six.png`. Chơi lại màn 5, nhấn Màn tiếp rồi hoàn thành 06 trong 21,00 giây nâng tổng lên 18/18. Xem `390x648-next6.png`, `390x648-three6.png` và `390x648-full.png`. Bốn thẻ chờ chỉ dùng cho bố cục.

## Đo giờ và thử thêm một màn bằng JSON

Tại 9b5054a, 04 và 06 dùng cùng luật với đầu vào tự động. Xem [các kịch bản theo nhịp bấm](LEVEL_RESULTS.md) và các bảng `LevelDesign/U3-B-level/Samples.csv`, `QA/B-9b5054a/Base/samples.csv`. 00 kiểm lại từ trace bằng `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/verifyB.mjs`, đối chiếu cấu hình, số xe, thời điểm đỗ, Finish, số lần ghi và số sao từng lượt.

| Mẫu | Thực hiện | Kết quả |
|---|---|---|
| Mono, 30 và 60 Hz mô phỏng | 58 kịch bản × 2, 1.766 lệnh, 9.196 sự kiện | 114 thắng, 2 thua đúng dự kiến. Mỗi màn có đủ 1, 2, 3 sao. Ở nhịp 600 ms có 3 lần từ chối khi đủ 7 lệnh chờ. Bấm lại cùng ID khi còn chỗ vẫn thắng. |
| Unity Play Mode 500×800, đồng hồ thử | 31 lượt, 453 lệnh, 2.346 sự kiện | 31 thắng. Thay thời gian bấm cuối màn 6 cho kết quả 16,43 / 30,10 / 44,10 giây tương ứng 3 / 2 / 1 sao. |
| Unity, ca xe cuối đợi | `level_06-last` | Thắng logic 16,530000 giây. Xe cuối chờ giao thông 0,387684 giây rồi chốt khi đỗ ở 18,917684 giây. Đạt 3 sao. |

Trong mô phỏng Mono với 17 lệnh đầu cách nhau 1,40 giây, chọn xe cuối ở 24,60 giây thì chốt 26,60 giây. Chọn ở 24,80 giây gặp đợt đóng tiếp và chốt 28,04 giây. Chủ dự án nên thử xem cảnh báo có đủ rõ để lường trước khác biệt này. Giữ lịch và ngưỡng ban đầu. Chưa có lượt chơi thật để đánh giá độ khó.

**Fixture cách ly.** Từ hai thư mục `On` và `Off` ở [hướng dẫn Solver](SOLVER_GUIDE.md), 06 đưa 7 màn và 2 bảng vào Resources bản thử. Cả 9 hash JSON trong từng biến thể khớp bộ của 00. Hai danh sách 86 tệp C# kể cả mã đo giống nhau. Probe mở Gameplay trong Play Mode, gọi LevelRepository.LoadAll, dùng GameController với kho RAM, gửi ID 42, 7 và 81 lúc 0, 1,5 và 1,7 giây rồi nạp lại sảnh. Kết quả trong `QA/B-9b5054a/{On,Off}/Play.xml`, `trace.csv`, `samples.csv` và ảnh `qa_seven-*.png`.

- On cảnh báo lúc 1 giây, xe ngang chạy 1,5–2,4 giây, đỗ xong 3,517142 giây. Off không có cảnh báo hoặc xe ngang và đỗ xong 2,928572 giây. Cả hai đều hồi phục 7/7 màn và 21/21 sao khi nạp lại.
- Cả hai biến thể đạt 2 sao ở 11,96 giây và 1 sao ở 17,96 giây. Sáu lượt này cùng 31 lượt trên nằm trong ba lượt chạy probe, mỗi lượt có một test Unity. Không cộng số mẫu vào tổng test hồi quy. Bộ 07 nằm ngoài nhánh tích hợp.

## Visual Replay trên Unity

Xem [hướng dẫn thao tác](SOLVER_GUIDE.md). Mã chạy tại 7e3c8f1 ghép API riêng cho phiên demo ở 44d2650 với kiểm tra nguồn và cấu hình ở e1a69ff. Bản nháp độc lập không có bảng đi qua BeginDemo. Bản có bảng dùng BeginDemoWithRules. Đây là công cụ Editor.

- `Solver/RVerify/EditMode.xml` đạt 106/106 ca Solver. Ở lượt Play đầu có 14 ngoại lệ UnityEditor.Search lúc khởi động lại và ảnh cửa sổ bị cắt. 05 điều chỉnh thời điểm đo và chụp trong probe, giữ nguyên mã game. Lượt Play thứ hai chạy lại 14/14 kịch bản, thoát 0, không thấy ngoại lệ trong Play2.log. Đây là các phiên do công cụ kiểm điều khiển, tách khỏi tổng Play Mode của Unity Test Runner.
- Tại `Solver/RVerify/Run-f5e1ed48`, 00 so độc lập Solve-1.csv và Events-1 đến Events-6. Cả 87 lần nhận và 87 lần đỗ cùng thứ tự với lời giải. Ở màn 06, xe 8 chờ 1,175713 giây, xe 10 chờ 1,329999 giây. Xem Waits.csv. Hai fixture 07 cùng thắng theo thứ tự 7, 42, 81. Ở On, xe 81 chờ 0,472928 giây. Off không có lượt chờ. Thứ tự Solver khác chuỗi thử QA và cả hai đều hợp lệ.
- Với đồng hồ mô phỏng, Pause ở 1× giữ xe đứng yên và xe ngang tại 30% hành trình trong bốn khung ở 7,42 giây. Next Step hoàn tất bước 2 rồi dừng ở 8,98 giây. 0,5× và 2× cũng dừng đúng bước. Kiểm riêng khởi động lại, Stop và tải lại mã trong lúc chờ. 14 cặp tệp trước và sau có hash tương ứng trùng nhau, kho RAM ghi nhận 0 lần đọc và 0 lần ghi. Xem trace.txt, Profiles.csv, Dashboard.png, ReplayWindow.png, Waiting06.png và Storage.png.
- [Thư viện ảnh cục bộ](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Gallery.html) trỏ đến ảnh gốc ở từng thư mục bằng chứng. Nếu di chuyển thư mục, có thể mở từng ảnh theo đường dẫn trong báo cáo.

## Nghiệm thu Editor trước Web

Trên Unity 6000.3.10f1, QA chạy từng bộ với `-batchmode -runTests -testPlatform EditMode` rồi `PlayMode`. Bản thử là `cd8e22c10653f4b914505b9b2e8bd48e92a61ca6`. 00 đã so độc lập 395 tệp Assets, Packages và ProjectSettings với nguồn Web `030010f42d5a6d8036e0461f804fa3229bd6d51a`. Cùng cây Git, 195 GUID duy nhất, giữ năm JSON 01–05. Hai thay đổi tự sinh của Unity chỉ ở bản thử. Dùng `QA/Q-010c072/Final/Candidate.txt` và `CandidateVerified.csv` cho lần cuối. Head.txt trong cùng thư mục ghi lần chuẩn bị trước.

| Bộ kiểm | Kết quả cuối | Đối chiếu Upgrade 02 |
|---|---|---|
| EditMode | 425/425 | 290 mục tiêu cũ, thêm 135. Tám chuỗi giữ nguyên và thêm tham số. Ba tên đổi theo danh mục sáu màn và bản nháp. |
| Play Mode | 49/49 | 34 mục tiêu cũ, thêm 15. U17 dùng màn 7 thử thay cho màn 6 đã thành màn thật. |
| P04 | 87 lệnh thắng và 37 lệnh thua | Thử cả hai nhánh màn 6 và giữ kiểm tra deadlock. |
| T04, T16, T17 | Chốt 18,917684 giây ở 30 Hz, 60 Hz và khung dài, chênh 0 µs | So với cùng dấu thời gian đầu vào. |

Cả hai XML ở `QA/Q-010c072/Final/Run` không có ca bỏ qua. Lần đầu 9b81a57 đạt 46/49 Play Mode. Kiểm chuyển động cần lấy vị trí ngay sau khi nhận lệnh rồi đối chiếu lát kế. Nhãn mở khóa chuyển từ Chơi sang thời gian 3 sao. Lần hai b95c7f7 đạt 48/49. Với thứ tự 0,1,2,3, xe 3 phải đợi tại (4,3) trước ô chung (4,2). Đổi thứ tự 0,1,3,2 cho ba đầu xe cùng đến vạch. Đã tách hai trường hợp và kiểm cả hai. Chi tiết ở [ma trận QA](QA_REPORT.md) và `QA/Q-010c072/Paths/Mono.log`.

**Hiệu năng trong Editor.** Probe riêng ghi 2.880 khoảng khung ở bốn cỡ với camera render vào texture. Xem `QA/Q-010c072/Final/G10/Comparison.csv`. Với màn 05 tĩnh, trung vị 2,664–3,223 ms và p95 3,572–4,734 ms. Cấp phát trung vị của cả phép đo tăng 8.626 → 9.578 byte mỗi khung. Màn 06 khi chờ và nhả hàng có p95 3,529–4,558 ms. Không khoảng nào vượt 16,67 ms. Chưa tách phần cấp phát riêng của game khỏi chi phí đo trong Editor.

**Clip giao thông.** Mở `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Lane-06.apng` trong trình duyệt. 139 ảnh Unity từ 4,80 đến 11,70 giây, cách nhau 50 ms mô phỏng. 00 kiểm dữ liệu nén của từng khung trùng với ảnh gốc trong `Final/G10/Images`. Xem positions.csv cùng thư mục. Lệnh 2 đã giữ làn lúc 6,80 giây. Khi đường đóng lúc 7 giây, xe đang trong làn tiếp tục đi. Lúc 7,35 giây thấy xe ngang và các lệnh 5–7 được nhận trong lúc đóng. Lúc 8,75 giây đã thấy lệnh 3 vào làn. Mốc trong ảnh có độ phân giải 50 ms.

## Gói Web dùng chung

- Nguồn đã duyệt `030010f42d5a6d8036e0461f804fa3229bd6d51a`. Thư mục kết quả `E:/VNGGAME/CarMatch-Release/Builds/Upgrade03/030010f42d5a6d8036e0461f804fa3229bd6d51a/`. Thư mục Web chứa nội dung chạy. Tệp `CarMatch-Upgrade03-030010f.zip` có SHA-256 `937CCD37643279D5CCAC0C80729A5183162A8A281FBB9C8CAA5EAA64619527C1`.
- **Hai lần gọi BuildPlayer, một gói hoàn chỉnh.** Lần đầu bị ngắt trong lúc tối ưu WebAssembly, chỉ còn Web.data.br. Hai tiến trình 59024 và 2648 đã kết thúc, không có mã thoát thành công hoặc gói có thể chạy. Xem Interrupted/Web.log, Interrupted/one-call.txt và Interrupted/Web. Lần tiếp tục giữ cùng mã và cache Bee, đối chiếu lại 395 tệp từ archive. Xem Interrupted/verified-files.txt, one-call.txt, Web.log và report.txt. Lần này Unity thoát 0, Succeeded, 0 lỗi và 0 cảnh báo, 11 phút 37,65 giây theo BuildReport. Không sửa game giữa hai lần.
- **Kiểm tra độc lập của 00.** So SHA-256 cả năm tệp ZIP, đĩa và HTTP thô. WebAssembly.validate đạt. Đọc 92 khối UnityFS, đối chiếu sáu JSON màn và hai bảng với Git sau chuẩn hóa xuống dòng. Đúng một scene Gameplay theo BuildReport. Trong 111 assembly, các assembly game là Assembly-CSharp, CarMatch.Domain và CarMatch.Data. Không có Solver, Editor hoặc test. Không thấy fixture, các hàm điều khiển demo hoặc SampleScene. Script và log tại `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/` gồm Preflight.ps1, PreWeb.log, WebAudit.mjs, Package.ps1 và Package-proof.log.
- **Chơi trên máy này.** Khi máy chủ chạy, mở [trang trực tiếp](http://127.0.0.1:8693/) hoặc [iframe cùng nguồn](http://127.0.0.1:8693/embed.html). Nếu chưa chạy, dùng lệnh sau trong PowerShell và giữ cửa sổ này mở. Dừng bằng Ctrl+C. Script chỉ phục vụ các tệp của gói và trang thử trên loopback. Không mở trực tiếp index.html từ đĩa.

```powershell
node "E:/VNGGAME/CarMatch-Release/Builds/Upgrade03/030010f42d5a6d8036e0461f804fa3229bd6d51a/host.mjs"
```

Cổng 8693 là origin thử riêng. Hồ sơ lưu ở nguồn Web khác không tự xuất hiện ở đây. Không xóa hồ sơ cá nhân để kiểm tra.

## Chơi trên Web · kiểm theo từng lần bấm

Ở trang chính, mỗi trình duyệt chạy sáu chuỗi thắng với 87 lệnh, thua có chủ đích ở lượt 7 của màn 03 và thử lại. 00 chạy `Campaign.mjs` trong thư mục điều phối để đối chiếu ID, ghép màu và bảy chỗ, mã băm ảnh đã lưu, quy tắc thời gian trong Stars.json và bản ghi nạp lại. Đối chiếu 37 phép kiểm trong mỗi thư mục `Chrome-campaign` và `Edge-campaign`. Cả hai cùng đạt 18/18 sao và mở lại màn 6 sau khi tải trang. Mốc dưới đây là số giây làm tròn từ bản lưu của lượt tự động thắng, không phải số liệu chơi thử thủ công.

| Trình duyệt | 01 | 02 | 03 | 04 | 05 | 06 |
|---|---:|---:|---:|---:|---:|---:|
| Chrome | 4,50 | 6,95 | 11,99 | 14,54 | 27,19 | 20,87 |
| Edge | 4,52 | 6,92 | 12,22 | 14,50 | 27,46 | 20,87 |

**Bấm dồn màn 5.** Lượt Chrome đầu gửi 24 lần bấm liên tiếp nhưng còn hai xe, xem `Chrome-web/win5.png`. 00 phát lại đúng thời điểm tương đối của 24 lần bấm từ moves.ndjson trên GameController trong Mono. Ở cả 30 và 60 Hz, hàng đợi đủ bảy lệnh lúc 11,169 giây với xe 18 và 12,941 giây với xe 19. Hai lần bấm bị từ chối. Bấm lại hai xe khi còn chỗ thì thắng và chỉ ghi một lần. Xem `Builds/Coordination/Upgrade03/Burst05/Run.log` tại checkout chính. Đây là đối chiếu bằng mô phỏng. Gói Web không ghi biến nội bộ này. Các lượt hoàn chỉnh cho bãi thêm thời gian nhận xe và dùng nguyên gói cũ.

**Điểm cần phân biệt khi thử T01.** Mục 1 và 4.3 yêu cầu chỉ dẫn trước giờ chơi. T01 ghi “không có biển”. 00 giữ biển hướng dẫn tĩnh trước giờ. Không có vòng đếm ngược hay xe cắt ngang vào lúc này. Sau lệnh được nhận đầu tiên, biển tắt. Tới giây thứ 5 mới có cảnh báo động. Nếu hiểu “không có biển” là không được vẽ cả hình hướng dẫn, giao diện khác câu chữ đó. Xem `Chrome-campaign-focus/idle10.png`, `warningA.png` và `crossing.png`.

### Kết quả nhóm 01 và kiểm tra chéo của 00

[Xem báo cáo Release](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade03/030010f42d5a6d8036e0461f804fa3229bd6d51a/U3-W.md) và [ảnh và video](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade03/030010f42d5a6d8036e0461f804fa3229bd6d51a/gallery.html). Các đường dẫn dưới đây tính từ thư mục Web dùng chung cấp SHA, cùng cấp với report.txt. 00 chạy lại verify.mjs với từng trình duyệt và tính lại các phân vị từ perf.ndjson.

| Kiểm tra trên máy Windows | Chrome 159.0.8154.59 | Edge 159.0.4402.55 |
|---|---|---|
| Kiểm tra trạng thái của 7 lượt nghiệm thu | 93/93 | 93/93 |
| Đổi tab khi chưa tính giờ, lúc có xe ngang và khi mở xác nhận | 5/5 trực tiếp, 5/5 iframe | 5/5 trực tiếp, 5/5 iframe |
| Nhập hồ sơ cũ 5 màn và tải lại | 5/6, 15/18, mở 06 | 5/6, 15/18, mở 06 |
| Thắng lại màn 1 chậm rồi nhanh hơn | 16,58 s → 10,39 s | 16,61 s → 10,38 s |
| Lưu 1 rồi 2 sao mới, giữ kỷ lục cũ | 3 sao cũ còn nguyên | 3 sao cũ còn nguyên |
| Toàn màn hình từ 05, 06, sảnh iframe và 06 trong iframe | Vào và thoát, 1920×1028 | Vào và thoát, 1920×1028 |

- Dùng `Chrome-campaign` và `Edge-campaign` cho lượt chính. Các thư mục có đuôi `-focus` và `-embed` chứa events.ndjson, outside.ndjson cùng ảnh. Giữ chuột trên nền, đổi tab rồi nhả ở tab khác. Quay lại và rê qua xe không tự chọn. Qua nền rồi bấm thực một lần chọn đúng một xe. Với modal còn mở, quay lại vẫn dừng. Hai trạng thái trước lượt đầu và lúc xe cắt ngang đều có bằng chứng. Bộ ghi có đăng ký trùng, kiểm số lần bấm theo thời điểm và tọa độ, đồng thời so ảnh và sự kiện tin cậy trên cả hai tab.
- Thư mục `-iframe` có bằng chứng cuộn tay, chọn lại 01, chơi lại và mở 06. Iframe cùng nguồn 390×700 chứa canvas 390×648. Video lấy từ canvas trong `Chrome-campaign-clip/traffic.webm` và `Edge-campaign-clip/traffic.webm`. Có cả ảnh trước cảnh báo, khi chờ và khi nhả xe.
- Hồ sơ thử ở cổng 8694 riêng. Nhóm 01 chạy Upgrade 02 qua 69 lệnh thắng trên mỗi trình duyệt rồi đổi sang gói 03 tại cùng origin. Đọc progress.ndjson trong `Chrome-v1`, `Edge-v1b` và hai thư mục `-migrate`. Lượt Edge-v1 đầu không hoàn tất, giữ riêng log. Trước lần chơi mới, năm bản ghi v2 có hasTime=false. V1 còn nguyên sau cả hai lượt chơi mới và tải lại.
- T26 ghi 3.840 khoảng requestAnimationFrame trong 16 mẫu có focus. Mỗi trình duyệt ở 640×308, 640×360, 1280×720, 360×640 có 120 khoảng cho màn 05 tĩnh và 360 cho màn 06 có giao thông. Trung vị 6,9 ms, p95 7,0 ms và không có khoảng trên 16,67 ms trong cả 16 mẫu. Bảng so với 02 ở U3-W.md, số đo gốc ở perf.ndjson của lượt chính và `-frames`. Đây là nhịp callback của trình duyệt. Chưa đo riêng FPS nội bộ hoặc cấp phát C# trên Web.
- Trong lượt nghiệm thu của 01 không có ngoại lệ JavaScript hay tải mạng thất bại. Mỗi lần tải còn 3 thông báo ERROR Shader cho CoreCopy, StencilDitherMaskSeed, HDRDebugView và 6 INVALID_ENUM như mốc 02. Mỗi lượt chính hoặc iframe có hai chu kỳ fullscreen ghi 8 INVALID_OPERATION và 4 cảnh báo framebuffer. Còn thông báo AudioContext và JS_FileSystem_Sync. Lượt chính hai trình duyệt báo lưu Web.data.br vào cache thành công. Chưa thấy lỗi hiển thị hoặc hỏng tiến độ do các thông báo trên. Xem summary.csv, console.ndjson và ảnh. Không suy rộng sang GPU khác, điện thoại thật, iframe khác nguồn hoặc host công khai.

### Kiểm tra độc lập của nhóm 06

Dùng cùng gói, bốn hồ sơ thử riêng. Trong `E:/VNGGAME/CarMatch-QA/Builds/Upgrade03/W-030010f/` xem Audit.txt, Terminals.csv, Verified.csv và các thư mục sau. Mỗi lượt có 87 lệnh ở sáu nhánh thắng và 37 lệnh ở bốn nhánh thua 03–06, kèm thử lại và tải lại. Không cộng lệnh thử đổi tab vào hai số này.

| Lượt | Ảnh PNG | HTTP 200 | Đổi tab | Sau tải lại |
|---|---:|---:|---:|---|
| `Chrome-direct-full-1797448359305` | 234 | 10 | 6/6 | 6/6 màn, 18/18 sao, chọn lại 01 |
| `Edge-direct-full-1797449042328` | 234 | 10 | 6/6 | 6/6 màn, 18/18 sao, chọn lại 01 |
| `Chrome-iframe-full-1797449386132` | 230 | 12 | 6/6 | 6/6 màn, 18/18 sao, chọn lại 01 |
| `Edge-iframe-full-1797448702203` | 230 | 12 | 6/6 | 6/6 màn, 18/18 sao, chọn lại 01 |

00 kiểm lại bằng `ReviewQA.mjs`, `CheckSequence.mjs` và `CheckOutcomes.ps1` trong thư mục điều phối. Nguồn đối chiếu ở qa-runs.txt, kết quả ở Sequences.log, Outcomes.log và Final-audit.log.

- Kiểm SHA-256 của 928 ảnh. Cả 496 lệnh và danh sách ID dự kiến trong bãi ở moves.ndjson khớp Replay.csv của nhóm 04. Kiểm riêng 40 ảnh kết quả theo hash và số sao đo từ hình. Có 24 lần thắng ba sao và 16 lần thua chủ đích. ID trong trace là kịch bản bấm, không đọc được biến nội bộ từ ảnh.
- Trong bốn lượt, 24 lần giữ nền rồi nhả chuột ở tab khác đều ghi được thứ tự ẩn → nhả tại tab phụ → hiện lại. Ở nhánh A không có lần nhấn mới, nhánh B có đúng một lần. 17 mốc chụp trong mỗi lượt nằm trong các pha dự kiến qua ba đợt giao thông khi đường trống. Các mốc chụp không thay thế phép thử biên bằng đồng hồ giả.
- Trên trang trực tiếp, 06 có ảnh bốn cỡ canvas yêu cầu. Đổi về 640×308 lúc xe chờ rồi trở lại 390×648. Ở iframe, thay kích thước cửa sổ ngoài vẫn giữ canvas 390×648. Lượt 06 xác nhận cờ bật và tắt fullscreen với viewport mô phỏng. Dùng ảnh và kích thước của 01 để kiểm khung toàn màn hình 1920×1028.
- Từng trình duyệt có thêm một lượt trên trang trực tiếp. Sau đổi tab, lần bấm mới vào Chơi lại trả về sáu xe, đồng hồ 00:00. Bấm Sảnh mở xác nhận. Chạm mô phỏng nhận một xe. Xem hai thư mục `*-direct-variants-*`, ảnh 016, 018, 020 và [ma trận T01–T26](QA_REPORT.md).

## Kết luận và phạm vi đã kiểm

- Không còn task bị chặn. Trong các lượt đo, chưa thấy xe kẹt hoặc xuyên nhau, tự chọn xe sau khi nhả chuột ở tab khác, mất hồ sơ, tính sai sao hay chốt giờ trước khi xe cuối đỗ. Giao thông giữ thứ tự lệnh, nhóm màu và bảy ô. Khi đủ bảy lệnh chờ, lần nhấn tiếp theo có thể bị từ chối. HUD bỏ số bước và chữ “Ghép 3 xe”, giữ chỉ dấu đích, dùng vạch đều và các nút bo tròn.
- **Cần người chơi đánh giá** độ khó và mức sao tạm, cảm giác khi hai xe sít nhau, khả năng nhận ra đèn và khói trên sân nhỏ cùng sự khác nhau giữa biển hướng dẫn và cảnh báo. Ở 640×308 các chi tiết xe rất nhỏ. Khi kiểm console hãy tải, vào và thoát fullscreen, rồi tải lại. Theo dõi cảnh báo đồ họa và lưu nêu trên ở mức P2.
- **Giới hạn** gồm lỗi ghi và dữ liệu hỏng chỉ gây thử trong Editor, chưa kiểm toàn bộ tổ hợp màu xe, trạng thái nút và thiết bị trên Web. Chưa kiểm âm thanh bằng tai, dữ liệu chơi tay, GPU khác, điện thoại thật, host công khai và iframe khác nguồn. Không dùng số đo tự động để kết luận đã cân bằng game.

## Các mốc bàn giao

| Mốc | Thời điểm địa phương GMT+7 | Commit |
|---|---|---|
| Lưu kế hoạch | 16/12/2026 23:22 | 2fc695b |
| Tích hợp giao diện | 17/12 00:31 | 9b5054a |
| Xong Replay và cân chỉnh thử | 17/12 00:46 | 010c072 |
| Xác nhận kiểm thử Editor, chọn nguồn Web | 17/12 01:17 | 030010f42d5a6d8036e0461f804fa3229bd6d51a |
| Đã nhập báo cáo QA và chốt U3-W | 17/12 02:38 | ae7b15a3885ba9d5a3e683ab3bbef397a52a4228 |

Chỉ thay tài liệu sau SHA nguồn Web. Xem SHA của bản báo cáo ở dòng U3-END trong [bảng điều phối](UPGRADE_03_STATUS.md). Commit chốt bảng là HEAD bàn giao. Để tra lại sau khi có các thay đổi khác, dùng `git log -1 --format=%H --grep="^U3-END · chốt 15/15" upgrade/03-integration`. [Nhật ký kiểm cuối](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Final-audit.log) lưu SHA đầy đủ sau tài liệu.

Checkout tích hợp sạch. Giữ nguyên main b86ce59 và develop 9a0e10a, hai asset sửa tay và bản kế hoạch chưa theo dõi ở develop. Đã so lại hash ba tệp đó và ZIP RC. Không thay AGENTS.md, các task R02/R03/BUF, Packages hay ProjectSettings. Không nhập nhánh vào develop hoặc main, không push, không phát hành.
