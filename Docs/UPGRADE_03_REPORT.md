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
