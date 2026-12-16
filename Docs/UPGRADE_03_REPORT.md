# Car Match · Upgrade 03

**Đang kiểm chứng.** [Tiến độ từng task](UPGRADE_03_STATUS.md) · [Ca kiểm thử](QA_REPORT.md) · [Chuỗi xe và dữ liệu](LEVEL_RESULTS.md) · [Hợp đồng](API_CONTRACT.md).

Nhánh cục bộ `upgrade/03-integration` bắt đầu từ `9a0e10a9478340920294141e26c0b57ff988bf10`. Nguồn Web 02 `fabff2972ce8a3165bae25e278b90b01e81fde70` là tổ tiên, cùng cây game. Giữ lại hai asset của chủ dự án ở checkout develop. Bản kế hoạch được chép riêng tại 2fc695b. Các đường dẫn bằng chứng ghi theo tên nhóm, ví dụ `Presentation/T` là `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade03/T`. Bằng chứng cục bộ nằm ngoài Git.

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
