# Upgrade 05 · QA 06

## U5-Q0 · Mốc trước khi thay bảng và nối âm

Ngày 17/12/2026, nhánh `upgrade/05-integration`, nguồn test `926d704f1344e356ec8970a4e00c966c7e044862`. Đã đặt 9 tệp WAV chờ nhập trong worktree. Unity sinh metadata trong lượt này, 00 chốt phần nhập tại `d056bffd3b3bb4e6eb1e07a959716349ee0d3cec`. Chưa nối âm vào game trong mốc đối chiếu này.

- Unity 6000.3.10f1 batch Play Mode đạt **6/6** ca chọn lọc, không bỏ qua. Xem thư mục cục bộ `Builds/Upgrade05/QA/Q0` trong worktree tích hợp, gồm `command.txt`, `Unity.log`, `Results.xml`. Đặt biến `CARMATCH_QA_EVIDENCE` trỏ tới thư mục `Before` của lượt thử. Có 45 PNG và 6 tệp `run.csv`. Mỗi ca sử dụng kho tiến độ trong RAM, không ghi hồ sơ người chơi.
- Đã xem ảnh 500×800 trước sửa. Trong `Before/G06_Driving-*`, ảnh `*paused-Driving.png` có nền góc vuông và hai nút khác độ rộng. Trong `Before/P04_*`, ảnh `*level_03-Lose.png` có hai nút xếp dọc. Ảnh `*level_01-Win.png` và `*level_06-Win.png` còn dòng kỷ lục và gợi ý cải thiện.
- `P04_*/run.csv` có 10 lượt, 87 lệnh trong sáu lượt thắng và 37 lệnh trong bốn lượt thua từ màn 3 đến 6. Màn 6 có hai nhánh sau 0–5, chọn 6 đầy bãi hoặc 8 rồi đi tiếp. Trong `T04_*/run.csv`, xe 17 chốt ở 18.917.684 µs cả ba lượt. `T12_*` kiểm bảy lệnh chờ. `T02_*` ghi cả hai phía của ngưỡng sao.
- Ở nguồn cũ, `GameplayTests.cs` dòng 383, 397–398, `LobbyProgressTests.cs` dòng 164–171 và `RunTimeTests.cs` dòng 139, 228 phụ thuộc dòng kỷ lục trong bảng kết quả. Kỳ vọng U5 kiểm không còn hai dòng cũ, giữ giờ hiện tại, dữ liệu kỷ lục, sao và cảnh báo lỗi lưu. Mốc so sánh U4 là 425 EditMode và 49 Play Mode.

## U5-Q · Nghiệm thu trong Editor

**Đạt bộ kiểm Editor** ngày 17/12/2026 tại `4748512a2651edcd3416300ecc594413a840b06b`. 00 chạy tuần tự, 06 đọc kết quả, đối chiếu trace và xem ảnh. Unity 6000.3.10f1 EditMode **428/428**, Play Mode **56/56**, mỗi bộ đều không lỗi và không skip. So với U4 thêm 3 ca `SfxPlayerTests` và 7 ca `U5_*` trong `GameplayTests`. Có sửa các kỳ vọng trực tiếp liên quan hai dòng cũ và bổ sung kiểm đếm âm vào ca dồn xe và giao thông. Giữ kiểm dữ liệu kỷ lục.

Bằng chứng cục bộ nằm trong `Builds/Upgrade05/QA/Q` của worktree tích hợp. Hai bộ có tệp `.cmd.txt`, `.xml` và `.log`. Đặt `CARMATCH_QA_EVIDENCE` tới thư mục kết quả riêng khi chạy Play Mode. Trong lượt này `After` có 272 PNG cùng các bảng `run.csv`. Dùng tên ca làm tiền tố thư mục. Đối chiếu sáu ca với Q0 trùng toàn bộ **240** lệnh theo phiên, màn, thứ tự và ID xe. `G06_Driving`, `T02`, `T04` và `T12` trùng từng dòng CSV. `G06_Waiting` chênh 1 µs ở thời điểm đầu vào và các mốc liên quan. `P04_AllEightRoutes*` dùng nhịp click thực của bộ thử nên thời lượng thay đổi, số lệnh và kết quả từng màn vẫn trùng. Kiểm thời gian cố định ở R04 riêng.

| Mục | Kết quả quan sát và giới hạn |
|---|---|
| P01–P02 | Ảnh `U5-confirm-*` và `U5-lose-*` cho thấy khung kem bo góc, viền, bóng, nền sau tối. Xác nhận có đúng Tiếp tục và Về sảnh. Cả hai bảng đều chia đều hàng nút vàng và bạc hà. Sáu dòng `U5-PAIR` ghi cùng kích thước mỗi nút, lần lượt 167,72 × 57,60 px ở 1280×720, 119,42 × 37,95 ở 640×308 và 139,10 × 44,20 ở 390×648. Raycast cách hai biên trái phải 1 px phía trong trúng đúng nút, phía ngoài không trúng nút. |
| P03–P04 | `G06_*` kiểm tạm dừng, tiếp tục hoặc hủy phiên khi đang chạy, đợi, xếp lại, ghép, dồn. `P04_*` thử đầy bãi và fixture mất hết đường đi cả trước và sau Chơi lại. `U5_P01*` bấm Về sảnh sau khi thua. Có đúng 7 lệnh, 7 tiếng đỗ ở bộ ghi, 11 xe còn trên sân, một lệnh âm thua. |
| P05–P06 | `T02_*`, `T07_*`, `P04_*` và `G07_*` kiểm 1–3 sao, giờ lượt hiện tại, giữ thành tích nhanh hơn, nhập v1 một lần, tải lại v2, lỗi ghi và cảnh báo chỉ lưu trong phiên. Không còn hai dòng thành tích trong các bảng thắng. Xem `*level_01-Win.png`, `*level_06-Win.png` và `*score-*.png`. Màn cuối chỉ còn Chơi lại và Về sảnh. |
| S01, S10, S11 | Có đúng 9 WAV trong Assets, SHA-256/16 đối chiếu với bảng U5, GUID khác nhau, khớp từng trường clip trong Gameplay. Clip mono 44.100 Hz đã nạp, hai nguồn 2D giữ nguyên qua 10 lần Chơi lại, một listener bật. Fixture bỏ tạm car_select trong RAM ghi đúng một cảnh báo, hai lệnh vẫn đi và đỗ, khôi phục clip rồi chọn tiếp có âm ở bộ ghi. |
| S02–S05 | Nhấn Chơi và chọn thẻ mở mỗi lần một click. Thao tác cuộn để chạm thẻ khóa và thẻ tương lai không phát. Màn 5 thử ID 4, lắc đúng một lần khi bấm lặp, chọn 1 để mở đường, lệnh ở 119.999 µs bị bỏ qua, ở 120.000 µs được nhận. `T12_*` kiểm lệnh thứ tám khi còn bảy xe chờ. `K07_*` có 7 chọn, 6 đỗ, 1 ghép, không thêm tiếng khi dịch ô. |
| S06–S08 | Màn 6 im trước lượt đầu. `U5_S06_*` ghi cảnh báo tại 5.000.000 và 14.673.399 µs, xe qua tại 7.273.399 và 16.673.399 µs, thắng sau khi đợi xe qua. `T10_*` không phát lúc làn còn bận ở 7 s, chỉ phát lúc xe vào ở 7,3 s. `T06_Focus*` tạm dừng giữa chuyến qua, không phát trùng khi trở lại. `T05_T16_*` thử khởi động lại lúc cảnh báo, về sảnh khi chờ, thua lúc có xe ngang. Đổi tab thật cần bằng chứng Web. |
| S09 | `U5_S02_*` kiểm trạng thái loa, nhãn và nút, tắt dừng cả hai nguồn, nạp lại tùy chọn qua bộ nhớ giả, thắng màn 1 khi tắt, bật lại chọn xe và giữ nguyên hồ sơ. Xem `U5-sound-on-*` và `U5-sound-off.png`. Lưu thật qua tải lại trình duyệt kiểm riêng trên Web. |
| R01 | Màn 6 sau 0–5, chọn 8 để ghép và còn [1,5,2,3], chọn 6 ở lượt khác thì thua. Trong `P04_AllEightRoutes*` ghi 124 chọn, 92 đỗ và 32 ghép, 6 thắng và 4 thua. |
| R02 | `U5_R02_*` gọi DashboardCatalog giải tất cả từ JSON thật, xem sáu dòng `U5-SOLVE` tổng 87 ID. Dùng ReplaySession và DemoController thật trong Gameplay, Next, Play, Pause khi xe ngang đang chạy ở bước 7, tiếp tục đến thắng 18/18. Không đọc/ghi hồ sơ hoặc gọi âm trong đoạn demo. Hai click ở đầu log của ca thuộc bước chuẩn bị trước demo. Có ảnh `U5-replay-next`, `U5-replay-pause`, `U5-replay-win`. Không bấm cửa sổ Dashboard bằng tay. |
| R03 | Xem ảnh sảnh đã cuộn, loa dọc và ngang, xe, đèn, sọc và cắt mép trái trong ảnh replay. Ở 640×308 chữ nhãn loa nhỏ nhưng vẫn tách khỏi tiêu đề và các thẻ. Cần kiểm cả hai mép ở tốc độ thực trên Web. |
| R04 | `U5_S06_*` chạy cùng 18 lệnh màn 6 ở 30 và 60 Hz, bật rồi tắt âm. Bốn lượt có cùng thứ tự và thời điểm các sự kiện theo phép so U4, trừ các mẫu Waiting lặp theo khung. Mỗi lượt có 6 ghép, 2 xe ngang, chốt đúng 18.917.684 µs và cùng số sao. Khi tắt không ghi tiếng nào. |

**Phân biệt bằng chứng âm thanh.** `U5-AUDIO` trong PlayMode.log là lệnh phát qua bộ ghi sau khi xét clip, cài đặt và trạng thái. Phần lớn ca mô phỏng, không suy âm lượng hoặc chất lượng từ số lần gọi. Ca `U5_S02_S08_S09_LobbyAndReload` cho phép chạy tiếp đến `PlayOneShot` trên nguồn Unity. 06 không đo tín hiệu hoặc nghe đầu ra Editor batch. Mốc này không thay cho kết quả nghe, đo Web hoặc chơi tay.

## U5-W · Âm thanh Web cục bộ ngày 17/12/2026

**Đã đo đủ 9/9 nhóm âm trên bốn lượt. Lần nhấn Chơi đầu tiên im ở cả bốn.** Cả bốn lượt đều có tiếng từ thao tác Tiếp tục. Chưa thấy một thao tác phát hai tiếng trong PCM. 06 đối chiếu bản ghi do bộ thử Web thu, chưa nghe trực tiếp qua thiết bị.

Nguồn `4748512a2651edcd3416300ecc594413a840b06b`, ZIP chẩn đoán SHA-256 `E9DF798D7E8B9EA2C99932161C4F9BAAE72AAB9930F5053C5388FCAAADF95496` theo `preflight.txt` trong `Series-D03`, `Series-D04` và `Series-D05`. Chrome 159.0.8154.60 và Edge 159.0.4402.55 chạy trực tiếp và trong iframe cùng nguồn. D01 và D02 dừng giữa chừng, loại khỏi bảng. AudioWorklet ghi PCM mono 48 kHz sau gain, trước loa. Không mất khối hoặc cắt đỉnh trong 20 bản ghi. `reenabled` gồm cả đoạn im đã ghi ở `mute`, không cộng dồn thời lượng.

### Từ thao tác tới tín hiệu

Mỗi `campaign` ghi 165 thao tác và 16 chuỗi chọn xe. Sau khi loại lần Chơi đầu im và ghép các đoạn thuộc cùng thao tác, còn 304 sự kiện dự kiến có âm gồm 32 nút, 125 chọn, 1 chặn, 90 đỗ, 35 ghép, 5 cảnh báo, 5 xe ngang, 9 thắng và 2 thua. Trong 33 lần bấm nút, lần Chơi đầu có offset vượt độ dài clip đã giải mã 0,1160625 s. Không có mẫu khác 0 trước khi bấm Tiếp tục. Không có click cho thẻ khóa, giữ chuột đổi tab hoặc nút fullscreen HTML. Các cột thời gian tính bằng giây theo đồng hồ Web Audio.

| Lượt | Thời lượng | Đỉnh PCM | Offset Chơi | Mẫu khác 0 đầu tiên | Start | Stop ngay | Đoạn còn lại | Đoạn đạt ngưỡng gốc |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Chrome-direct-D03 | 296,021 | 0,22999 | 3,979 | 7,802 | 609 | 304 | 304 | 288 |
| Chrome-iframe-D04 | 275,115 | 0,27970 | 3,720 | 5,770 | 609 | 304 | 304 | 285 |
| Edge-direct-D05 | 283,819 | 0,22514 | 3,804 | 7,711 | 609 | 303 | 305 | 282 |
| Edge-iframe-D05 | 273,920 | 0,22514 | 3,802 | 5,770 | 609 | 302 | 306 | 286 |

06 so từng `start` với `stop`, offset và mốc nhận thao tác trong `actions.ndjson`, `moves.ndjson`. Bỏ offset đã hết clip và lệnh có `stop.when` (nếu thiếu dùng `stop.t`) không muộn hơn `max(t, when)`. Các bảng đếm đoạn. Sau khi gộp những đoạn cùng clip trỏ tới cùng mẫu, số dạng sóng riêng đạt ngưỡng gốc lần lượt là **288, 285, 282 và 284**. Giữ các ngưỡng Release cho tương quan với nguồn > 0,52, tương quan mix > 0,42 và gain > 0,006. Bảng dưới là số đoạn đạt ngưỡng gốc trên số đoạn còn lại. Gain là hệ số ở đoạn phát chính tại nút Web Audio, làm tròn hai chữ số.

| Clip | Gain | Chrome trực tiếp | Chrome iframe | Edge trực tiếp | Edge iframe |
|---|---:|---:|---:|---:|---:|
| ui_click | 0,45 | 32/32 | 32/32 | 32/32 | 32/32 |
| car_select | 0,30 | 114/125 | 112/125 | 110/126 | 112/126 |
| car_blocked | 0,40 | 1/1 | 1/1 | 1/1 | 1/1 |
| car_park | 0,22 | 87/90 | 85/90 | 84/90 | 85/90 |
| match_three | 0,60 | 35/35 | 35/35 | 35/35 | 35/35 |
| traffic_warning | 0,50 | 5/5 | 5/5 | 5/5 | 5/5 |
| traffic_pass | 0,45 | 3/5 | 4/5 | 4/5 | 4/5 |
| level_win | 0,60 | 9/9 | 9/9 | 9/9 | 9/9 |
| level_lose | 0,60 | 2/2 | 2/2 | 2/2 | 3/3 |

**Kiểm chồng âm riêng.** 06 đối chiếu WAV nguồn với đoạn tham chiếu rõ trong PCM, rồi lần lượt trừ các dạng sóng chồng nhau theo thời điểm, offset và giới hạn dừng. Mỗi lượt có 302/304 sự kiện khớp một lần ở tương quan > 0,90 và hệ số tương đối trong (0,90, 1,10), gồm đủ 125 lần chọn. Đây là phép kiểm bổ sung dùng lại mẫu tham chiếu của chính lượt đó. Giữ nguyên các số đo gốc trong bảng.

**Tám lần đỗ sát tiếng thua.** Tham chiếu thua trong từng lượt có lẫn tiếng đỗ. Ở Edge iframe, trừ mẫu lẫn cả hai tiếng cho hệ số đỗ 1,43 nhưng tương quan chỉ 0,845, dưới ngưỡng 0,90 của phép kiểm chồng âm. Có thể kiểm chéo vì bảy lần hai tiếng trùng mốc và lần cuối trong Edge iframe lệch 256 mẫu. Khi căn theo tiếng thua và lấy hiệu hai bản ghi, kết quả khớp với một tiếng đỗ đơn trừ đi chính nó dịch 256 mẫu, tương quan 0,9999988, hệ số 0,999976. Lấy mẫu thua từ nhóm có độ lệch khác để tách ngược tiếng đỗ. Cả 8/8 lần khớp một tiếng đỗ ở tương quan > 0,999996 và sai số tối đa 1 đơn vị PCM16. Xem `Overlap-QA.json`.

**Edge trực tiếp, màn 2, lệnh thứ sáu chọn xe 8.** Bộ đếm ghi hai đoạn 159 và 160 cho cùng thao tác. Đoạn đầu dừng sau 128 mẫu, đoạn sau tiếp tục ở offset 128 mẫu. Sau khi trừ tiếng ghép 158, toàn bộ 128 mẫu đầu và 384 mẫu tiếp theo bằng 0. Mẫu chọn đối chứng có 486 mẫu đầu im. Đoạn 160 khớp một tiếng chọn, tương quan 0,9999995. Trừ tiếng này còn sai khác tối đa một đơn vị PCM16. Điều này giải thích 126 đoạn cho 125 thao tác.

**Edge iframe.** Lệnh thứ tư màn 2 chọn xe 7. Đoạn 151 có 256 mẫu im. Đoạn 152 tiếp tục ở offset 512 mẫu, khớp chính xác phần còn lại của một tiếng chọn. Có thể mất một phần đầu rất ngắn. Lúc thua màn 6, đoạn 519 còn hệ số 0,22 và dừng sau 128 mẫu. Đoạn 520 dùng 0,60 từ offset 256 mẫu. Trước đoạn 520 chỉ có tiếng đỗ. Hai cặp này đều đạt ngưỡng ở cả hai đoạn do trỏ vào cùng tín hiệu trong cửa sổ tìm kiếm. 112 đoạn chọn tương ứng 111 dạng sóng riêng và 3 đoạn thua tương ứng 2 dạng sóng riêng.

### Ngắt âm và lưu tùy chọn

- **S08.** Ba khoảng ẩn tab mỗi lượt, trước lệnh đầu, ở hộp thoại và lúc xe ngang, đều có PCM bằng 0 tới lệnh tiếp theo sau khi hiện lại. Khi ngắt giữa tiếng thắng, cảnh báo và hai lượt xe ngang, trừ click UI nếu có rồi kiểm đến lệnh mới. Cả 16 lần đều không còn mẫu dư. Các đoạn ngắn 151, 159 và 519 khi thay nguồn đã được kiểm riêng như trên.
- **S09.** Thời lượng đoạn vừa tắt (`toggle`) và đoạn sau khi tải lại (`mute`) lần lượt là 14,165 và 13,141 s ở Chrome trực tiếp, 14,336 và 13,397 s trong Chrome iframe, 14,080 và 13,312 s ở Edge trực tiếp, 14,251 và 13,397 s trong Edge iframe. Mọi mẫu đều bằng 0. `toggle` chỉ có lệnh Chơi đầu quá offset. `mute` không có start. Bật lại có 15 dạng sóng riêng gồm 2 click, 6 chọn, 4 đỗ, 2 ghép và 1 thắng. Sau khi tải lại có đúng 1 click Chơi trên mỗi lượt.
- **Edge trực tiếp khi bật lại.** Lệnh 0 yêu cầu dừng ngay nhưng đồng hồ khi ghi stop đã tiến 256 mẫu. 512 mẫu trước lệnh 1 đều im. Cả hai lệnh trỏ cùng mẫu 651392. Trừ một click đối chứng còn đúng 0.
- **Giới hạn của D03.** Lượt tắt tiếng dừng vì trùng tên ảnh `silent-lobby.png`. Dùng `Chrome-direct-D03-mute/toggle.wav` và ba phép đo sau trong `Chrome-direct-D03-resume` từ cùng hồ sơ thử. Bỏ bản ghi dở `partial`.

Bằng chứng tại `E:/VNGGAME/CarMatch-Release/Builds/Upgrade05/Checks/` theo tên lượt, gồm `*-info.json`, `*-mix.json`, `*.wav` và nhật ký thao tác. Phân tích của 06 trong `Builds/Upgrade05/QA/` của worktree U5 gồm `Signal-audit.mjs`, `Stop-check.cjs`, `Burst-check.cjs` và `*-QA.json`. Xem `Edge-direct-D05-burst-QA.json` cho đoạn ngắn lẫn tiếng ghép và `Overlap-check.cjs` cho phép đối chiếu giữa các lượt.

### U5-W · Đối chiếu bổ sung của 00

- Xác nhận bằng ảnh và pixel ở 16 cặp nút theo `panels-U5.csv`, chênh 0 px. 767 khung làn trong bốn CSV `edges-*`, mọi outerDelta bằng 0. Thử trực tiếp ở ba khổ, iframe 390 × 700 cùng nguồn và fullscreen. Chữ nhỏ ở 640 × 308. Sao vàng trên thẻ gợi ý vàng khó phân biệt hơn trên nền kem.
- `audit.mjs` giữ kết quả 17/21 từng môi trường. Bốn mục đỏ gồm click Chơi đầu và ba phép đếm thô chọn, kết quả và bật lại. Đối chiếu đoạn âm và mẫu PCM ở trên giải thích ba phép đếm. Cả bốn lần giữ Chơi 250 ms trên hồ sơ mới có tín hiệu ngay ở click đầu. Xem `*-Hold250/hold-mix.json`.
- 00 đã nghe bốn đoạn `highlights.wav` dưới thư mục lượt chính, gồm 9 loại âm và thao tác nhanh. Tiếng đỗ nhẹ hơn ghép, cảnh báo và tiếng xe ngang phân biệt được, chưa nghe vỡ rõ. Đã nghe bản ghi Web trước loa. CHƯA NGHE qua thiết bị vật lý. Không đánh dấu đạt cho mọi lần phát.
- **P06 · Hồ sơ cũ.** Chrome trực tiếp trên loopback riêng 8796 dùng U2 đã build để tạo hồ sơ v1, sau đó phục vụ nguyên năm tệp U5 cùng origin. `Chrome-direct-Legacy05` và `Chrome-direct-Upgrade05` lưu bằng chứng. 5 màn đã thắng, 15 sao được giữ, mở màn 6. Không tạo thời gian giả cho thành tích cũ. Bảng màn 1 hiện 00:18,30 một sao rồi 00:12,19 hai sao. Sau reload còn bestTimeCs 1219, bestTimeStars 2 và preservedStars 3. Hồ sơ v2 mới kiểm riêng qua reload ở cả bốn tổ hợp.
- Xem [báo cáo](UPGRADE_05_REPORT.md) về 7 lỗi build và log gốc. ZIP chẩn đoán chỉ dùng thử cục bộ.

# Upgrade 04 · QA 06 · Phương án A

**U4-Q0 · Chuẩn bị ngày 17/12/2026.** Đã nhận U4-00 tại `1c71353cd7db4098d96227880701ca271e944dd3`, nhánh `upgrade/04-q0`. Theo [mục 1–9](CARMATCH_UPGRADE_04.md), [trạng thái](UPGRADE_04_STATUS.md) và [API v1.3](API_CONTRACT.md). Chỉ thay hình ảnh. U4-S và S01–S04 **SKIPPED_BY_SCOPE**, không nhập âm, không thêm loa, không có lượt nghe.

**U4-Q · Đạt phần Editor ngày 17/12/2026.** QA 06 trên `upgrade/04-q`, gốc tích hợp `65b0452d3e50298c4caadaee68b84591caba7a43`, commit test đã chạy `87493bbc2416a70ca30d7eba42007f3515c227a5`. EditMode **425/425** và Play Mode **49/49**, không skip, không đổi danh sách so với 03. Chưa thấy lỗi P0/P1 trong phạm vi kiểm. Kết quả Web trên gói 20c0d65 được ghi riêng ở mục U4-W bên dưới.

## Hồ sơ thử và mốc đối chiếu

- Thư mục cục bộ `E:/VNGGAME/CarMatch-QA/Builds/Upgrade04/Q0/` có README.md, profiles.tsv, Profiles.log, U3-tests.csv, U3-lane.csv, Nearby03.tsv, T04-input.csv, Web03.tsv và công cụ đo. Tám ảnh 01–08.webp tại `E:/VNGGAME/CarMatch/Builds/Upgrade04/Input/References/` chỉ dùng đọc yêu cầu. 01–03 cho thẻ, 04 cho đèn, 05 cho popup, 06 cho HUD, 07 cho làn, 08 cho mẫu sọc. Không nhập vào dự án.
- Mỗi ca lấy riêng một nhóm khóa trong profiles.tsv. Gắn MemoryProgress bằng InstallStorage → SetKeyedProgressStorage trước LoadLobby. Kiểm khóa `other=keep`, không ghi v1, đếm lần ghi v2, nạp lại chính kho đó rồi bỏ khi hết ca. Không chạm PlayerPrefs thật. Mỗi lượt Web dùng hồ sơ trình duyệt thử mới, chỉ dùng lại cùng origin và hồ sơ trong bước reload/chuyển phiên bản.
- 06 đã biên dịch công cụ ngoài dự án bằng Mono đi kèm Unity 6000.3.10f1 trên Windows. Dùng LevelProgress và kiểu dữ liệu của SHA nền, thay API PlayerPrefs bằng hàm báo lỗi nếu bị gọi. Đã kiểm nạp lại 7/7 bộ dữ liệu dưới đây. Thời gian là số dựng cho fixture, chưa đo người chơi. Đây chỉ là kiểm tra dữ liệu Q0.

| Hồ sơ | Dữ liệu đầu vào | Sảnh dự kiến |
|---|---|---|
| fresh | Không có khóa v1/v2 | 0/6, 0/18, đề xuất 01 |
| one | 01 thắng 405 cs | 1/6, 3/18, mở 02 |
| mixed | 01–03 lần lượt 1650, 1550, 1055 cs | 1/2/3 sao, 6/18, 04 mở, 05–06 khóa, 07–10 chờ |
| five | 01–05 ba sao có thời gian | 5/6, 15/18, Tiếp tục vào 06 |
| legacy | Chỉ v1, 5 bản ghi đảo thứ tự theo ID | Nhập một lần, 15/18, chưa có giờ, mở 06 |
| preserved | V1 và v2 đã nhập, chơi 01 được 1 sao | Sảnh giữ 3 sao cho 01, 15/18. Popup lượt chậm hiển thị 1 sao |
| full | Sáu kỷ lục ba sao, vừa thắng 06 | 6/6, 18/18, Chơi lại 06, vẫn chọn lại 01 |

**Nền 03.** Git không có diff Assets, Packages, ProjectSettings giữa SHA nền với Editor `cd8e22c10653f4b914505b9b2e8bd48e92a61ca6` và Web `030010f42d5a6d8036e0461f804fa3229bd6d51a`. Q0 đọc lại XML trong `../../Upgrade03/Q-010c072/Final/Run/` (tính từ Q0), 425 EditMode và 49 Play Mode đạt, không skip. Đối chiếu hash 252 PNG Run và 928 PNG bốn lượt full tại `../../Upgrade03/W-030010f/`. P05 cho bốn cỡ, G03-driving và K08-braking cho chuyển động, T04 cho xe cuối. Web 03 có 24/24 ca đổi tab. Các số trên chỉ thuộc 03.

## Ma trận nghiệm thu theo mục 8

06 kiểm độc lập. Cột nhóm chỉ nơi nhận lỗi. P dùng Play Mode với đồng hồ kiểm soát khi cần, E dùng EditMode, D dùng Dashboard/Replay, W dùng Web. Ảnh Editor dùng mốc gameplay. Ảnh Web dùng kích thước canvas và mốc lấy mẫu. Cùng mã V trong các đợt trước không thay thế ca dưới đây.

| ID | Môi trường · nhóm | Cách thử và bằng chứng | Kỳ vọng | Kết quả 04 |
|---|---|---|---|---|
| V01 | P/W · 03 | fresh, chụp đầu/cuối danh sách, bấm từng loại thẻ | 01 ba sao rỗng. 02–06 khóa đúng điều kiện, 07–10 Sắp ra mắt. Đủ mười thẻ, chỉ 01 chơi được | PASS P · G01 và lobby-fresh. 0/18, 01 mở với ba sao kem, 02–06 khóa theo màn trước, 07–10 chờ. Bấm thẻ khóa không vào chơi. |
| V02 | P/W · 03 | one, mixed, preserved. Mở khóa, thắng, quay lại nhiều lần, chụp đủ bốn trạng thái | Hai hàng, ba vị trí sao rõ trên vàng và kem, không nền chữ nhật, mục tiêu hay kỷ lục. Không sót khóa, nội dung hoặc listener. Tổng sao còn nền | PASS P · lobby-mixed có 1/2/3 sao, 04 mở, tổng 6/18. Best không nền, không nhãn cũ. T07 giữ sao v1. Trên thẻ vàng đã thắng, sao vàng phân biệt nhờ viền nâu. Xem lobby-won. |
| V03 | P/W · 03 | Đo thẻ 1, 6, 10 ở rộng và hẹp theo Layout.tsv | Tâm tiêu đề và hàng dưới theo mặt nút bỏ bóng, sai số làm tròn 1–2 px. Khóa riêng bên phải, không đè chữ | PASS P · After/Audit.txt đo 540 thẻ kể cả các lần lặp. Sai lệch tâm ngang tối đa 0,005 px theo rect làm tròn. Khung khóa gần nhất chạm ranh khung tiêu đề, không đè nét chữ. Xem five-down, thẻ 10. |
| V04 | P/W · 03 | Thắng 03 và 06, chơi chậm hơn, thử legacy và preserved. Chụp kết quả 1/2/3 sao và Hoàn thành | Hàng sao không nền, giữ thẻ kem, animation, giờ và kỷ lục. Popup dùng sao lượt mới, sảnh dùng sao tốt nhất. Giữ “Đã giữ thành tích trước đây” | PASS P · result1/2/3 lần lượt 16,50 / 11,50 / 4,34 s. win03 đạt 13,09 s, giữ 10,55 s. complete6 đạt 21,00 s, 3 sao. legacy-slower hiện 1 sao và câu bảo lưu. Không thấy nền đen sau sao. |
| V05 | P/W · 03 | Sảnh, Tiếp tục, Màn tiếp, Chơi lại, reload. So chữ và phần trống | Không còn “3 sao trong” ở thẻ hay HUD. Trước lệnh hợp lệ đầu tiên 00:00. Giữ đếm xe, Đợi xe qua, Đang đỗ… và lỗi lưu | PASS P · P04, U17, T01, T07, ready1 và intro6. Nạp lại kho RAM, vào, đi tiếp và thử lại đều khởi đầu 00:00. Không còn nhãn mục tiêu trong 191 khung. T04 và G07 còn thông báo đỗ, đợi, lỗi lưu. |
| V06 | P/W · 03 | five vào 06, chờ 10 s, bấm nền/xe chặn rồi chọn 0. Chụp hướng dẫn, lúc 5 s, khi chữ biến mất | Biển trước lệnh đầu tĩnh. Câu hướng dẫn và cảnh báo không chạm bóng HUD hoặc sân, tối đa hai dòng, không nhảy sân | PASS P · T01 không tính giờ khi chờ 10 s, bấm nền hoặc xe 3 bị chặn. After/Measure.txt ghi 18 ảnh intro6, warning6 và warning699. Khe trên ≥4 px, dưới ≥6 px, mép trên sân không đổi theo pha. |
| V07 | P/W · 03/07 | Cận cùng xe đỏ tắt/bật, kính/lõi/quầng hai bên. Kiểm năm màu, bốn hướng, rung, rẽ, chờ, dồn, đỗ, so GUID/fileID qua hai lượt sinh của 07 | Lõi trắng giữa kính, cùng neo thân, hậu/phanh đỏ. Bị chặn không có quầng, sẵn sàng/chạy/chờ sáng, đỗ tắt. 640×308 vẫn phân biệt được. Khói, collider và camera giữ nguyên | PASS P + đối chiếu 07 · Lamp.png so cùng xe đỏ, lõi trắng sát kính, hậu đỏ. Cặp 640×308 đổi 86 pixel. G03 và K08 kiểm trạng thái. 07 chụp năm màu × bốn hướng, rung, rẽ, chờ và đỗ. Hai lượt sinh giữ 84/84 tệp, 58 fileID. |
| V08 | P/W · 03 | Chụp 6,99 s, 7 s, Draining, Crossing, Open với đường trống và có xe thoát | Thanh đỏ trắng chéo nằm trên vạch cũ, gọn trong đường, không đè đèn. Bật khi đóng đến khi mở lại. Xe đã vào được ra hết. Giữ vạch giữa làn, bảy ô, không collider mới | PASS P · warning699 chưa có sọc. closed700 và drain700 có sọc. Với xe đang thoát, Crossing từ 7,314357 đến 8,714357 s, mở ra hết sọc. Đường trống mở lúc 8,4 s. Chỉ 2 hàng màu ở 640×308, xem lưu ý dưới. |
| V09 | P · 03 | Đồng hồ giả, ba cặp khung mỗi đầu ở 25/50/75% chiều dài xe, so với giữa làn và khung đối chứng | Chỉ thấy phần trong lòng đường, đủ màu, không rò bánh, kính, đèn, bóng hay quầng. Xem phép đo dưới | PASS P qua ảnh 03 · SixEdges.png và Diff-*.tsv. Trước sửa, cả 30 mẫu hai mép trên năm cỡ đều lộ 78–1.296 pixel. Sau sửa, chênh ngoài biên tối đa 1/255. Mũi và đuôi hiện từng phần. |
| V10 | P/W · 03 | Clip trọn đợt và chuỗi khung trước vào, giữa, sau ra. Xem từng khung hai mép | Mũi vào trước, ra trước, đuôi khuất cuối. Không bật/tắt nguyên xe, thu nhỏ, mờ toàn xe, bóng ma, mất biển hay thủng nền | PASS P qua Film của 03 · 87 khung mỗi pipeline. Xem trực tiếp 0–13, 73–86 và 4 khung giữa mỗi chuỗi. Đo tâm vùng tương phản khi qua, bước lớn nhất 7,35 px ở 1280×720. Không thấy bật nguyên xe, mờ toàn xe hoặc bóng ma. |
| V11 | P/W · 03/01 | Khi đang ở mỗi mép, lần lượt resize, fullscreen, modal, đổi tab rồi tiếp tục, restart. Lưu ảnh ngay khung đầu, trace hai tab | Cắt bám bản đồ, không chớp, không bù giờ, nhân đôi hay tự chọn. Restart xóa lượt cũ | PASS P · left/right-edge ở 7,058452 và 8,341548 s. Modal, focus mô phỏng, resume, đổi 360×640 rồi 1920×1080 giữ seq=1, không bù giờ. Khung rộng đầu và ổn định cùng số pixel đổi, ngoài biên ≤1/255. Restart về 0. Xem V11 phần Web về fullscreen và tab thật. |
| V12 | E/P/W · 03 | 06 chọn 0 1 2 3 4 5 rồi 8, lượt khác kết thúc bằng 6. So seq, khay sau ổn định, ảnh Retry | 8 ghép [0,4,8], còn [1,5,2,3]. 6 thua đầy bảy ô, còn 11 xe. Giữ giới hạn 120 ms, bảy lệnh chờ | PASS E/P · T15_T21 và P04. Sau 0–5, chọn 8 ghép [0,4,8], khay [1,5,2,3]. Chọn 6 thua HolderFull, còn 11 xe. Retry rồi thắng. Xem Seventh.png và Routes.log. T01 nhận 0 và 120.000 µs, loại 119.999 µs. |
| V13 | E/P · 03 | Phát T04-input.csv ở 30/60 Hz và khung dài. So Waiting, LaneEnter, Parked, Finish, lần ghi và sao | ID 17 chờ từ 17,685715 s, vào làn 18,073399 s, chốt 18,917684 s (1892 cs, 3 sao) đúng một lần khi đỗ. Không chốt theo khung xe ngang vừa khuất | PASS P · Suite/T04*/run.csv và LastCar.txt. 30/60 Hz và khung dài đều chờ, vào làn và đỗ đúng ba mốc bên trái. Mỗi lượt Finish một lần, 1892 cs, 3 sao, một lần ghi. Không chốt sớm khi còn 17 xe đã đỗ. |
| V14 | E/P/D · 03/05 | Solve All, Replay 06, Pause/Next khi chờ. 07 riêng có và không lịch, so hash kho trước/sau | 6/6 thắng, 87 lệnh. Replay không lưu, camera và mép dùng kích thước thật, không phụ thuộc ID. Fixture không vào bản phát hành | PASS E và đối chiếu 05 · Solve-6 đủ 6 Win/87 lệnh. 06 đỗ 18/18, Pause/Next giữ 7,42 s trong 4 khung rồi chạy tiếp. Fixture 07 rộng 7 ô, ngưỡng 1100/1700 cs, cả On và Off thắng bằng ID 7 → 42 → 81. Hash kho trước/sau không đổi. |
| V15 | P/W · 03/01 | five, legacy, full, reload, cuộn tay trong iframe xuống 09–10 rồi về 01, chụp trước/sau và chọn 01 | 5/6 và 15/18 rồi 6/6 và 18/18, huy hiệu còn nền, không cắt tên hoặc cướp cuộn. 01 chọn đúng một lần | PASS P · five, legacy 5/6 và 15/18, full 6/6 và 18/18. 390×648 kéo ảo five/full xuống thẻ 10 rồi về đầu, chọn 01 một lần mỗi lượt, 6 xe và 00:00. Xem five-up/down/one và full-up/down/one. Xem V15 phần Web về cuộn iframe. |
| S01 | Nút và input | Phương án A | Ngoài phạm vi | SKIPPED_BY_SCOPE |
| S02 | Đỗ, ghép và kết quả | Phương án A | Ngoài phạm vi | SKIPPED_BY_SCOPE |
| S03 | Giao thông và loa | Phương án A | Ngoài phạm vi | SKIPPED_BY_SCOPE |
| S04 | Nghe thử Web | Phương án A | Ngoài phạm vi | SKIPPED_BY_SCOPE |

## Bằng chứng và giới hạn U4-Q

QA 06 kiểm trên Windows 11 từ 13:10 đến 13:16 GMT+7, Unity 6000.3.10f1, Direct3D 11 và RTX 3060 Laptop. Dùng bản sao Trial trên ổ C, lưu riêng đầu vào Q0 và cache gói thiếu DLL. Unity tái tạo cache gói. Không sửa manifest hoặc cấu hình. Đối chiếu 401/401 blob của `git archive` tại HEAD test, không có tệp ngoài danh mục trước mỗi suite. Chạy `Unity.exe -batchmode -projectPath <Trial> -runTests -testPlatform <EditMode|PlayMode> -testResults <Suite>/<mode>.xml -logFile <Suite>/<mode>.log` lần lượt, đặt `CARMATCH_QA_EVIDENCE` tới Suite. Lệnh, PID và thời gian GMT+7 có trong `Suite/process.txt`.

- Đường dẫn dưới đây tính từ `E:/VNGGAME/CarMatch-QA/Builds/Upgrade04/Q-65b0452/`. `Suite/Compare.txt` và hai bảng *-cases.csv đối chiếu tên đầy đủ cùng số lần xuất hiện với XML 03. `Suite/<tên ca>-<UTC>/` có run.csv, motion.tsv và ảnh tùy ca. Input System dùng thiết bị ảo. Hồ sơ v1/v2 nằm trong RAM.
- Sau khi thoát suite, QA chép riêng probe Q0 vào Trial rồi chạy `-executeMethod U4QaCapture.Run`. Đồng hồ giả, gọi chọn theo ID, thao tác nút và kéo bằng chuột ảo. Ảnh RenderTexture ở 640×308, 640×360, 1280×720, 1911×870, 360×640, 390×648 và riêng V11 có 1920×1080. So `../Q0/Before/Run01/` trên `ada3ca2074a4892d80288850a60a6944882a20ce` với `After/`. Đối chiếu hồ sơ, trạng thái, kích thước, seq, giờ, đợt, số lần ghi và điểm. Ảnh được đặt tên theo cỡ và nhãn ở bảng. Đo tọa độ bằng rect.tsv và đo điểm ảnh trên PNG gốc.
- 03 chụp `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade04/V/{Edges,WebQuality}` trên PC_RPAsset và Mobile_RPAsset trong Editor. Đối chiếu 375 mục final.sha256 với archive QA. Ngoài hai tệp test, chỉ CrossingClip.cs khác xuống dòng, khớp nội dung sau chuẩn hóa. Mã 3fb54e7 và 65b0452 có cùng cây game. 03 cắt tam giác theo hai mặt phẳng mép làn, tách bóng chiếu, lùi biên bóng 0,15 và tắt DepthNormals ở vật liệu mép để tránh tràn bóng. Đợt InitialMobile trước sửa từng lệch 8/255.
- 06 đọc lại 172 mẫu CSV mỗi pipeline, đo độc lập 62 cặp PNG còn lưu mỗi pipeline và giải mã Film/000–086 của cả hai. Không có PNG đối chứng riêng cho tất cả 344 mẫu. So RGB cùng tick khi bật/tắt renderer, tách 1 px sát viền. CSV PC có 295 điểm chênh ngoài biên trên 61 mẫu, Mobile có 332 điểm trên 67 mẫu. Biên độ tối đa ±1/255, cũng gặp khi xe giữa làn. Không mất điểm tương phản ≥50/255 so với InitialPC và InitialMobile trên các cặp đo lại. Ở sáu mốc 1280×720 PC, trung vị kênh yếu nhất của phần trắng tương phản cao là 235–237 so với 230–236 của 03. Không coi mọi pixel trong sân là giống hệt. Xem EdgeAudit.log, EdgePairs.csv, Diff-*.tsv, Film.csv và hai ảnh *-Film.png.
- 07 cung cấp `E:/VNGGAME/CarMatch-ArtAsset/Builds/Upgrade04/`. QA đối chiếu BeforeOn, AfterOn, AfterGrid112, VerifyFinal.log và Verification.txt. 05 chạy V14 trên `65b0452`, QA kiểm 38/38 SHA-256 tại `E:/VNGGAME/CarMatch-Solver/Builds/Upgrade04/V14-65b0452d/`. Xem Solve-6.csv, Replay.csv, Clip.csv, Checks.log và V14.txt của QA. Không tính các lần chạy của 03, 05, 07 là QA chơi lại.

## Thay đổi test U4-Q

- `GameplayTests.cs` U17 kiểm màn 07 khóa rồi mở, chơi lại, thắng và trở về danh mục sáu màn. Thay kiểm nhãn gợi ý đã bỏ bằng kiểm UsesDefault và ThreeStarCs = 3000 ở rules thật. CheckLobby kiểm sao rỗng của 07 và thẻ tương lai. Không sửa dữ liệu phát hành.
- `LobbyProgressTests.cs` V01–05 kiểm cả Best và Rating không Graphic nền, đúng ba Star. Lòng kem (255,252,240) viền (70,88,108), lòng vàng (255,211,78) viền (146,86,12), alpha 255. Tách sao tốt nhất và lượt mới, giữ giờ, kỷ lục, bảo lưu, lỗi lưu và nền tổng sao. Kiểm Hint của thẻ khóa, bỏ Hint/Legacy/BestTime trên thẻ mở, không còn mục tiêu trên HUD. Giữ G03, K08, P05, TrafficTests, giới hạn 120 ms, bảy lệnh chờ và kiểm hai đầu đèn.

## Lưu ý từ Editor

- **Thanh chắn 640×308.** Khi đóng, hai hàng y=252–253 tính từ 0 có đủ đỏ và trắng theo phép đo vùng giữa ảnh. Ở 1280×720 có 7 hàng y=588–594. Mục 4.2 gợi ý thử khoảng 3 px nếu còn khe an toàn. Ảnh drain700 vẫn thấy sọc và xe thoát, chưa coi đây là lỗi chặn. Kiểm thêm độ rõ khi thu nhỏ và sao đạt màu vàng trên thẻ vàng.
- **Ngoại lệ Editor.** Cả hai log suite không có ngoại lệ Search. Lượt chụp riêng gặp một ArgumentOutOfRangeException khi khởi tạo chỉ mục, `After/Capture.log` dòng 482–490, stack UnityEditor.Search.SearchDatabase → SearchInit.IndexationOnStartup, không có mã game trong stack. Tương tự Q0. Dòng 493 và 506 ghi hết 3.237 kiểm tra nội bộ qua 850 khung, exit 0. Không cộng kiểm tra probe vào tổng suite. Unity tự sinh SceneTemplateSettings.json trong Trial khi chạy Play Mode. 401 tệp nguồn vẫn khớp sau chạy.
- **Giới hạn.** 252 PNG suite, 43 run.csv và 13 motion.tsv. 191/191 ảnh probe khớp mốc Q0 trong After/Audit.txt và After/Photos.tsv. Đã xem các ảnh mẫu, không đánh giá thị giác thủ công toàn bộ ảnh. Xem Overview.png, Road.png, Lamp.png, SixEdges.png, Seventh.png. V11 dùng callback focus và đổi RenderTexture. V15 dùng chuột ảo. Các thao tác trình duyệt được kiểm riêng ở U4-W.

## U4-W · Nghiệm thu Web cục bộ ngày 17/12/2026

**Đạt trong phạm vi đã kiểm trên loopback.** QA 06, nhánh `upgrade/04-w-qa`, gốc và nguồn Web `20c0d656169ff6cf81ec832ef21587625d8df3ec`. Báo cáo Editor tại `015f857f1c62ff16f4967942855fe84efdb5c2f4`. Cùng cây Assets, Packages, ProjectSettings với lượt Editor 87493bb. Không phát hiện P0/P1 ở các ca đã quan sát. Còn cảnh báo cache và giới hạn lấy mẫu bên dưới. U4-S và S01–S04 **SKIPPED_BY_SCOPE**, không tích hợp SFX, không có nút loa, chưa nghe thử âm nào.

### Gói, môi trường và cách kiểm lại

- 01 tạo một bản Unity 6000.3.10f1 tại `E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/` (gọi là thư mục 01). `CarMatch-Upgrade04-20c0d65.zip` 15.787.338 byte, SHA-256 `A21EB2124A68E4D05F3E36AF9505C72C612C9935D0AD76D168C690EA4283CCBA`. 06 so nguồn 401/401 tệp, hash ZIP và 5/5 tệp trùng ZIP, Web, GET HTTP và zip.csv. HTTP 200, đúng MIME, ba tệp Brotli giải nén được, WASM hợp lệ. UnityFS khớp sáu JSON màn, Stars và Traffic. Không thấy fixture 07. Xem PackageReview.md, recheck-*.json, SourceCheck.log, Package04.log. 06 không build lại.
- [Chơi trực tiếp](http://127.0.0.1:8695/) và [iframe cùng nguồn](http://127.0.0.1:8695/embed.html). 01 phục vụ embed.html riêng. Khi host đã dừng và cổng trống, mở PowerShell tại thư mục 01 và chạy `node .\host.mjs`. Trong lượt này giữ host đang chạy. Chưa xác minh host công khai.
- 06 chạy trên Windows 11, 14:11–14:40 GMT+7. Chrome 159.0.8154.60 và Edge 159.0.4402.55 thật, mỗi lượt một hồ sơ thử mới, chỉ dùng lại khi reload. Điều khiển tự động qua CDP, gửi sự kiện chuột và wheel, đổi tab thật, mô phỏng viewport DPR 1. Không có lượt chơi tay, chạm trên điện thoại hoặc đo người chơi. Trace gắn thời điểm gửi input và chụp ảnh, không có đồng hồ giả trong Web.
- Bằng chứng nhỏ tại `E:/VNGGAME/CarMatch-QA/Builds/Upgrade04/W-20c0d65/`. Chạy `node Web04C.mjs --run Chrome direct full <SHA-256>` cho lượt đầu, `QA04B.mjs` cùng cú pháp cho các lượt sau. Dùng Visual.cjs, Lane.cjs, Audit.cjs, Summary.cjs và Final04.cjs kiểm ảnh, trace hai tab, giờ, khay, chuỗi ID và cache. Browser06.csv ghi số đo theo hồ sơ, Check01.log và V11-01.log đối chiếu 01.
- Ảnh và log tại `C:/Users/hoang/AppData/Local/Temp/CarMatch-U4W-QA-20c0d65/`. Trong `Runs/<lượt>/` xem run, photos, moves, both, schedule, network, console và cache nếu có (đuôi .ndjson), Audit.txt, Summary.log, measured.ndjson và edge-pixels.csv cho lượt full. 1.174 PNG full và 76 PNG ratings khớp SHA-256 trong log. Đã xem ảnh mẫu và dải hai mép, không chấm tay từng PNG.

| Lượt 06 trong Runs | PNG | Lệnh theo chuỗi | A/B | Mốc 06 | Cache.put lỗi / số lần tải |
|---|---:|---:|---:|---:|---:|
| Chrome-direct-full-1797491501857 | 309 | 124 | 6/6 | 17/17 | 0/2 |
| Edge-direct-full-1797492012518 | 317 | 124 | 6/6 | 17/17 | 0/2 |
| Chrome-iframe-full-1797492382256 | 274 | 124 | 6/6 | 17/17 | 0/2 |
| Edge-iframe-full-1797492735741 | 274 | 124 | 6/6 | 17/17 | 1/2 |
| Chrome-direct-ratings-1797493090173 | 38 | 27 | — | — | 1/1 |
| Edge-direct-ratings-1797493165305 | 38 | 27 | — | — | 1/1 |

**Lượt công cụ bị loại.** `Edge-direct-full-1797491873194`, QA04.mjs, 34 lệnh, 55 ảnh. Nhịp 480 ms, đợi 3,5 s cuối chuỗi rồi bấm Tiếp quá sớm. 055-L4-loss-ready.png còn “Đang đỗ...” màn 3. Kiểm bàn đầu màn 4 chặn đúng. Giữ issues.ndjson và queue.log. Chạy lại từ hồ sơ mới, dùng nhịp Chrome 880 ms và đợi 5,2 s, giữ nguyên chuỗi và điều kiện kiểm. Không tính lượt lỗi vào bảng.

### Kết quả Web bổ sung cho ma trận V

Mỗi lượt full thắng 01–06 theo 6 + 9 + 12 + 18 + 24 + 18 = 87 lệnh, thua 03–06 theo 7 + 10 + 13 + 7 = 37 lệnh rồi chơi lại. Đối chiếu moves với Wins/Losses của GameplayTests và ảnh kết quả. Mọi lượt thắng full có ba sao. 01 cung cấp U4-W.md, visual.txt, close.txt, các thư mục Chrome/Edge-campaign* và Chrome-retest-lights. 06 đối chiếu 268/268 kiểm tra và 260/260 hash ảnh có trong các lượt 01 được dùng. Không cộng các ca đó vào số của 06.

| ID | Kết quả và nguồn chứng cứ |
|---|---|
| V01–V03 | **PASS W**. fresh-lobby có 0/18, 01 ba ô rỗng, 02–06 khóa, 07–10 chờ. rating-3-lobby đủ bốn trạng thái, tổng 6/18, 04 mở, không có nền tối, giờ hay mục tiêu trên thẻ. 01 đo tâm chữ Màn 1/6/10 tại 360×640 lệch −0,4/+0,4/−0,1 px. 06 đo trên thẻ vàng màn 6 sau hoàn thành, lần lượt 81/72/67 pixel viền nâu trong ba vùng sao trước và sau reload cả bốn lượt. |
| V04 | **PASS W trên các mẫu**. ChromeRating.png và EdgeRating.png ghi 1/2/3 sao ở 01–03. Chrome 16,56 / 15,89 / 12,74 s, Edge 16,56 / 15,90 / 12,73 s. complete-once và ảnh thắng 03 có giờ, kỷ lục và sao trực tiếp trên popup. 01 kiểm nhập v1 từ 02 trên origin thử riêng, 15/18 chưa có giờ, chơi 01 chậm rồi nhanh hơn nhận 1 rồi 2 sao, vẫn giữ 3 sao cũ và câu bảo lưu. Chưa có lượt Web riêng phá kỷ lục rồi chơi chậm hơn ở 03 và 06. |
| V05–V06 | **PASS W**. Vào từ sảnh, Tiếp tục, Màn tiếp, Retry và sau reload đều bắt đầu 00:00. Không thấy nhãn mục tiêu cũ. unlocked6 → idle10 → empty10 → blocked10 giữ giờ và biển tĩnh. first-valid6 bắt đầu tính giờ. notice6 và schedule-* cho thấy chữ có khoảng hở, cảnh báo đúng pha. |
| V07 | **PASS W qua mẫu 06 và cận cảnh 01**. 05 bấm 4 bị 1 chắn, còn 24 xe, khay trống. Sau 0 và 1, vùng kính trước của 4 tại x=184–205, y=414–419 chuyển từ 0 lên 25 pixel sáng (cả ba kênh >193) trên Edge trực tiếp và hai iframe. Xem light-five-initial, light-five-blocked, light-cleared4. 01 kiểm riêng 1 rồi 4, đèn trước trắng, sau đỏ, có ảnh rung, chạy, rẽ, đỗ. Chrome-campaign-lights dùng sai xe 01, loại lượt này, Chrome-retest-lights và Edge-campaign-lights đều 10/10. Không suy rộng ảnh Web cho mọi tư thế. |
| V08 | **PASS W theo pha**. 68/68 mốc trong ba đợt mỗi lượt, trễ chụp tối đa 88 ms so với mốc sau input. closed6 có xe chờ, drained thông đường. Thanh khi đóng có 2 hàng y=252–253 tại 640×308 và 5 hàng y=493–497 tại 390×648. Sọc nhỏ vẫn mảnh. 6,99/7,00 s chính xác thuộc Editor. |
| V09–V10 | **PASS P, Web xác nhận trên mẫu**. Strip06.png gồm 206 khung ở hai mép. Khi có sọc, 101 khung 390×648 và 47 khung 640×308 có chênh RGB ngoài biên tối đa 0 so với lúc xe ở giữa làn cùng lượt, loại 1 px sát mép. Mũi vào dần, đuôi khuất cuối. Không thấy xe bật nguyên khối hay bóng dư. 01 có chrome-edges.html, edge-edges.html với sáu mốc xấp xỉ mỗi trình duyệt và *-campaign-clip/traffic.webm. 06 đối chiếu bảng 01, 697/1.393 và 758/1.502 khung đo được, delta 0 tại bốn cột lấy mẫu. Không thay phép đo 25/50/75% bằng đồng hồ giả và đối chứng renderer trong Editor. |
| V11 | **PASS W theo quan sát**. 06 giữ ở (8,8), nhả tab khác, trở lại. A rê thẳng không chọn, B qua nền bấm mới một lần. 24/24 trace hợp lệ ở Ready, hai mép lúc xe qua và modal. Modal giữ nguyên, không nhận lệnh qua lớp phủ. Thử trực tiếp 640×308, 640×360, 1280×720, 360×640. iframe 390×700 có canvas 390×648, khi trang ngoài lên 405×755 canvas giữ cỡ, đổi vị trí. Vào/thoát fullscreen có sự kiện và ảnh nhưng viewport 06 vẫn mô phỏng. 01 đo riêng fullscreen 1920×1080, canvas 1920×1028. V11-01.log kiểm 20/20 tổ hợp hai mép × resize, modal, blur, fullscreen, restart × hai trình duyệt. Lượt fullscreen sát mép của 01 giới hạn 640×360. Không loại trừ một khung lỗi nằm giữa các lần chụp. |
| V12 | **PASS W**. 06 chọn 0–5 rồi 6, cả bốn ảnh L6-loss-7-id6 cho RRBBGGY và thua, Retry về 18 xe. Chọn 8 thay 6 còn 11 xe, ba ảnh sau 3,55 s cho BBGY---. Chrome trực tiếp chụp khi xe còn chạy, không tính ảnh đó là khay ổn định. 01 có parked, loss6 và retry6 ở cả hai trình duyệt, lưu không đổi. Web nhận diện theo màu, ID bên trong đã kiểm Editor. |
| V13–V14 | **Giữ kết quả Editor và Replay 05**. Web xác nhận luồng thắng và hoàn thành đủ sáu màn. Không dùng thời gian Web để khẳng định chốt 30/60 Hz, không chạy Solver, Pause/Next hay fixture 07 trong gói. |
| V15 | **PASS W**. ChromeFrame.png, EdgeFrame.png và five/complete/six-down, up, select1. Với 5/6 và 15/18, 6/6 và 18/18 rồi reload, cả bốn lượt cuộn xuống thấy 09–10, cuộn lên đọc được tên, chọn đúng 01 một lần, 6 xe và 00:00. 12/12 chuỗi cuộn và chọn. Tổng sao có nền. So vùng sảnh y=0–525 trước/sau reload, lệch tối đa 1/255 mỗi kênh. |

### Cảnh báo chuyển 00 và 01

- **P2 · cache tài nguyên**, nguồn 20c0d65. Mở gói trên hồ sơ thử trống, chơi đến sảnh rồi reload, xem console, mạng và Cache Storage. 06 tái hiện `Cache.put() encountered a network error` khi reload Edge iframe (07:37:56 UTC) và ngay lần tải đầu ở hai lượt ratings. Tổng 3/10 lượt tải được chấm. Edge iframe vẫn có khóa Web.data.br từ lần đầu, không chứng minh nội dung đã cập nhật. Hai hồ sơ ratings không có khóa. Chrome trực tiếp chỉ có log loader báo lưu cả hai lần, không dò khóa. Cả tám lần tải full đều HTTP 200, fromDiskCache=false. Sáu lần có số đo Resource Timing đều truyền lại 5.694.422 byte nén, kể cả khi có khóa. Có thể tốn băng thông khi tải lại. 4/4 lượt vẫn giữ 18/18 sao.
- 01 ghi lỗi cache 4/4 lượt tải chính mỗi trình duyệt. Trong Chrome-check và Edge-check, thử riêng 03 và 04 trên hồ sơ mới đều gặp 2/2 mỗi gói mỗi trình duyệt. Chưa xác định nguyên nhân hoặc quy cho thay đổi hình ảnh. Không thấy lỗi MIME, giải nén, mất tiến độ hay request thất bại trong các lượt full 06.
- Mỗi lượt full 06 có hai lần tải, 6 dòng `ERROR: Shader`, 12 INVALID_ENUM, 4 INVALID_OPERATION, 2 framebuffer, 1 JS_FileSystem_Sync và 45–46 AudioContext, cùng mức đã ghi ở 03. Không thấy exception JS, shader hồng, che sân, kẹt, sai kết quả hay tự bấm trong phạm vi kiểm. Tiếp tục theo dõi cảnh báo khi 00 bàn giao thử nội bộ.

---

# Q01 · Báo cáo kiểm thử Car Match

**Q01 · Hồi quy Web ngày 16/12/2026** · [Kết quả Web](#web-q01) trên `9c2d1c7` dựa trên bằng chứng Release. QA đã xác minh HTTP và đối chiếu kết quả. Lượt chơi độc lập của QA bị chặn.

**Mốc Editor ban đầu** · `qa/q01` từ `develop` tại `5dee3cbc79ede732207fe827c18267d2710b0733` (V03, L02, S01). EditMode 157/157 và Play Mode 6/6 đạt với input ảo.

## Phạm vi và bằng chứng

- Worktree `E:\VNGGAME\CarMatch-QA`, Windows 11 x64 10.0.26300, Unity 6.3 LTS `6000.3.10f1`, Editor batch, gameplay V03 trước tích hợp A02. QA dùng năm màn trong Resources và [tám chuỗi của Level Design](LEVEL_RESULTS.md). Không dùng kết quả kiểm tra của checkout khác để tính số ca QA đạt.
- Trước khi chuyển nhánh, `qa/prepare` ở `b86ce597a58a75e2de6eb573ff123ba81775e95d` chỉ có bản nháp chưa theo dõi. Không có Unity Editor mở worktree QA, nhánh đích hoặc file báo cáo trong cây đích. Kiểm tra tổ tiên `2459386` trả 0. Bản nháp trước/sau chuyển nhánh và bản sao `%TEMP%\CarMatch-QA-prepare-420a9d99-09ab-4a18-9146-83a44c73e528.md` cùng SHA-256 `E18AA210D3A4C45CD647AC2762DC3998939B3C4E466461DC4A95EE5CA99880A2`.
- Bằng chứng cục bộ trong `%TEMP%\CarMatch-Q01-420a9d99\`. Đối chiếu từng ID U bằng tên test trong XML, từng ca P bằng tên phương thức và dòng `Q01` trong log. Mã test tại [GameplayTests.cs](../Assets/_Game/Tests/PlayMode/GameplayTests.cs) và [ResultCounter.cs](../Assets/_Game/Tests/PlayMode/ResultCounter.cs).
- Để tái hiện từ commit Q01, đóng Unity của worktree, chạy lần lượt hai lượt dưới đây ở root với Unity 6000.3.10f1. Chọn thư mục bằng chứng mới để giữ các lượt cũ.

```powershell
$editor = 'E:\Hub\Editor\6000.3.10f1\Editor\Unity.exe'
$out = Join-Path $env:TEMP ("CarMatch-Q01-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path $out | Out-Null
$env:CARMATCH_QA_EVIDENCE = $out
foreach ($mode in 'EditMode','PlayMode') {
    $argsUnity = @('-batchmode','-projectPath',(Get-Location).Path,'-runTests','-testPlatform',$mode,
                   '-testResults',"$out\$mode.xml",'-logFile',"$out\$mode.log")
    $run = Start-Process -FilePath $editor -ArgumentList $argsUnity -WindowStyle Hidden -Wait -PassThru
    if ($run.ExitCode -ne 0) { throw "Kiểm tra $out\$mode.log" }
}
```

| Lượt | Thời điểm GMT+7 | Môi trường / bằng chứng | Kết quả |
|---|---|---|---|
| E | 15/12/2026 23:54:46 | Editor, `EditMode.xml` và `EditMode.log` | PASS 157/157, mã 0, không bỏ qua. Data 88, Domain 55, Solver 14 |
| P lần 1 | 15/12 23:55:41 | `PlayMode.xml`, `PlayMode.log` | FAIL 6/6, mã 2. Input ảo chưa điều khiển được scene |
| P lần 2 | 15/12 23:57:59 | `PlayMode2.xml`, `PlayMode2.log` | PASS 6/6, mã 0, không bỏ qua |
| E lần cuối | 15/12 23:59:04 | `EditMode-final.xml`, `EditMode-final.log` | PASS 157/157, mã 0, không bỏ qua |
| P lần cuối | 16/12 00:02:28 | `PlayMode-final.xml`, `PlayMode-final.log`, bốn ảnh PNG của P05 | PASS 6/6, mã 0, không bỏ qua |

Unity tự cập nhật `Assets/Settings/Mobile_RPAsset.asset` từ phiên bản 12 lên 13 và tạo `ProjectSettings/SceneTemplateSettings.json`. Git cũng báo `EditorBuildSettings.asset`, `ProjectSettings.asset`, `ShaderGraphSettings.asset` trong ProjectSettings. Hash nội dung thô của cả ba khớp index. QA giữ nguyên các file ngoài phạm vi và không đưa vào commit. Log có cảnh báo LicensingClient, Unity vẫn chạy hết các ca.

## Dữ liệu người chơi và bàn giao

QA đã đề nghị chủ dự án ghi thời gian từ lúc vào màn đến thắng, số lượt chơi gồm cả lượt thắng và nhận xét khi tự chơi không xem chuỗi. Tách lượt cố tình thua khỏi số lần thử của người chơi. Chưa có số liệu thao tác thật. Thời gian chạy Test Runner và số nước tự động không đo độ khó.

| Màn | Thời gian / số lần thử của chủ dự án | Nội dung cần đối chiếu | Trạng thái |
|---|---|---|---|
| 1 | — / — | Nhận ra bộ ba và lối ra | NOT RUN |
| 2 | — / — | Nhận biết xe 5 chặn xe 7 | NOT RUN |
| 3 | — / — | Chọn xe khi khay đã có sáu xe | NOT RUN |
| 4 | — / — | Tìm thứ tự mở hai nhánh | NOT RUN |
| 5 | — / — | Dự tính nước tiếp theo và so với màn 1 | NOT RUN |

Màn 1 có 6 xe, 2 màu và màn 5 có 24 xe, 5 màu. So sánh định lượng qua replay ở bảng dưới. Kết luận màn 5 khó hơn đối với người chơi vẫn chờ chủ dự án. Kết quả Web có CarVisual và font mới được ghi riêng ở phần hồi quy.

## P · Gameplay.unity trong Play Mode

QA nạp scene bằng `EditorSceneManager.LoadSceneAsyncInPlayMode`, dùng chuột và cảm ứng **ảo** qua Input System, EventSystem, collider và UGUI. Mọi chọn xe, Restart, Retry và Next đều đi qua tọa độ màn hình. Test dùng reflection để đọc state và gọi LoadLevels cho fixture. Thời gian mô phỏng cố định 1/30 giây mỗi frame. Mỗi nước đối chiếu với `MoveResolver.TryApplyMove`, ID trên board, thứ tự, màu và vị trí icon, HUD, phase, trạng thái và lý do thua.

| Test | Cách tái hiện | Quan sát trong lượt đạt | Kết quả |
|---|---|---|---|
| P01 | Màn 1 click xe 2 hai lần rồi xe 3 khi đang chạy. Ở lượt 7 màn 3 lặp click trên xe đã chọn rồi click xe còn lại (7 hoặc 8) | Chỉ nhận xe đầu tiên. Không nhận thêm xe khi đang xử lý, cả hai khay cuối đúng ID | PASS |
| P02 | Màn 2 chọn 0, 3, chạm xe 7 bằng cảm ứng ảo, sau đó click 5, 7 | VisualRoot dịch rồi về đúng chỗ, board và khay không đổi khi bị chặn. Lấy 5 mở đường cho 7, ghép đỏ còn [5] | PASS |
| P03 | Màn 1 Restart khi 2 đang chạy, khi 0 trượt vào khay và lúc phóng to bộ ba cuối sau 0–5 | Mỗi lần khôi phục 6 xe, khay trống. Chờ qua hiệu ứng cũ, không hiện bảng Win cũ và nhận nước mới | PASS |
| P04 | Tám chuỗi ở dưới, Retry sau ba lần thua và sau hoàn thành, Next sau các màn 1–4 | Mỗi kết quả chỉ bật panel một lần. Next ẩn khi thua và sau khi hoàn thành. Retry ở màn 5 trở lại đúng màn 5 | PASS |
| P04 · Deadlock | Nạp fixture 3×3, tường kín hàng giữa, ba xe đỏ phía trên, exit dưới. Chưa chọn xe đã xét trạng thái, sau đó Retry | Lose/Deadlock ngay cả hai lần, mỗi lần bật bảng kết quả một lần | PASS |
| P05 | RenderTexture 360×640 và 800×450, đổi khi xe 0 màn 5 trượt vào khay. Thử nút Restart, phủ UI tạm lên xe 0 màn 1, gỡ rồi click lại | Bảy ô, tâm xe, nút Restart nằm trong khung. UI chặn click lên xe, gỡ UI chọn được xe. Đổi kích thước giữa lúc trượt vẫn tiếp nhận nước kế tiếp | PASS RenderTexture, xem riêng P05 Web |

### Đối chiếu với LEVEL_RESULTS

Từ màn 1, chạy `P04_AllEightRoutesRetryNextAndCompleteOnce` theo thứ tự dưới đây. Màn 3–5 cố tình thua trước, bấm Chơi lại rồi thắng. Đối chiếu log với [LEVEL_RESULTS](LEVEL_RESULTS.md) khớp 8/8 chuỗi và 99 nước hợp lệ. Không tính click bị từ chối, chạm thử hoặc fixture riêng. Đỉnh khay đo sau ghép. Cột panel là tổng số lần `ResultPanel.OnEnable` ghi nhận qua component đếm trong ca này.

| Màn | ID theo thứ tự | Nước | Đỉnh khay | Bàn / khay cuối | Kết quả thực tế | Panel | So với L02 |
|---|---|---|---|---|---|---|---|
| 1 | `0 1 2 3 4 5` | 6 | 2 | 0 / 0 | Win/None | 1 | PASS |
| 2 | `0 3 5 7 1 8 2 4 6` | 9 | 3 | 0 / 0 | Win/None | 2 | PASS |
| 3 | `0 1 2 3 4 5 7` | 7 | 7 | 5 / 7 | Lose/HolderFull | 3 | PASS |
| 3 | `0 1 2 3 4 5 8 7 11 9 6 10` | 12 | 6 | 0 / 0 | Win/None | 4 | PASS |
| 4 | `0 1 2 3 4 5 8 6 7 11` | 10 | 7 | 8 / 7 | Lose/HolderFull | 5 | PASS |
| 4 | `0 1 2 3 4 5 8 6 7 10 9 12 11 14 13 15 16 17` | 18 | 6 | 0 / 0 | Win/None | 6 | PASS |
| 5 | `0 1 2 3 4 5 7 6 8 10 9 13 11` | 13 | 7 | 11 / 7 | Lose/HolderFull | 7 | PASS |
| 5 | `0 1 2 3 4 5 7 6 8 10 9 11 14 13 16 12 22 23 21 18 15 17 19 20` | 24 | 6 | 0 / 0 | Win/None | 8 | PASS |

Màn 3 từ khay `[0,5,1,4,2,3]`, xe 8 ghép `[0,5,8]` còn `[1,4,2,3]` và tiếp tục Playing. Xe 7 đưa khay lên `[0,5,1,4,2,7,3]` và thua. Màn 5 chỉ hiện “Hoàn thành!” ở lần bật thứ tám, đúng thông báo vượt cả 5 màn, không có Next. Đếm lần panel hiện, không đo số lần gọi hàm nội bộ.

Ảnh P05 đã xem gồm `level_01-360x640.png`, `level_01-800x450.png`, `level_05-360x640.png`, `level_05-800x450.png`. Bàn, HUD và khay không bị cắt ở hai tỷ lệ. P05 nạp riêng JSON màn 5 thành bộ một màn nên HUD trong hai ảnh đó ghi “Màn 1/1”. Luồng năm màn thật kiểm tra riêng ở P04. Lượt Editor này chưa kiểm tra toàn bộ mép collider, kéo cửa sổ Game View, chuột vật lý, cảm ứng thiết bị hay fullscreen trình duyệt.

### U17 và P04 · Màn 6 tách biệt

**PASS trong bộ nhớ.** `U17_P04_SixthLevelInMemoryOnly` lấy năm TextAsset thật, thêm nguồn `00_qa` có ID `qa_six`, order 6 và ba xe xanh lá ID thưa. `LoadFromJson` trả đủ sáu màn. Nạp qua LoadLevels, chơi liền năm chuỗi thắng, dùng Next từ màn 5 sang 6, chọn 42 và Restart. Chọn `42 7 81` thắng, đỉnh khay 2, bảng hoàn thành sáu màn xuất hiện ở lần bật thứ sáu. `LoadAll()` từ Resources vẫn trả đúng năm màn. Không ghi JSON mới. Chưa thử đóng gói sáu file Resources hoặc build Web sáu màn.

## Ma trận truy vết

Tiền tố ở đầu cột áp dụng cho mọi mã trong cột. Ví dụ **luật R01** quy định grid, **test R01** kiểm tra clone, **task R01** bàn giao Web MVP. Tương tự, test A01/A02 khác task A01/A02. Dấu — là không có ca trực tiếp. W02 kiểm tra luồng chơi, không chứng minh chi tiết thuật toán. E và P là hai lượt Editor ban đầu. W là quan sát giao diện Web qua bằng chứng Release, giới hạn ở các ca đã ghi trong phần hồi quy.

| Luật | Nội dung cần quan sát | Test U | Test P | Test W | Test A | Đã kiểm tra ở |
|---|---|---|---|---|---|---|
| R01 | Một xe mỗi ô, tường, exit trống trên biên | U03, U05, U15, U16, U24 | P05 | W03 | A01, A04 | E, P, W |
| R02 | BFS bốn hướng, đường hợp lệ, ID và thứ tự ổn định | U01–U06, U23 | P02, P05 | W02, W03 | A04 | E, P, W |
| R03 | Chỉ lắc khi bị chặn, không đổi state | U03, U04, U06, U26 | P02 | W02 | A04 | E, P, W |
| R04 | Lấy đúng một ID, chèn đúng nhóm, giữ thứ tự | U07, U14, U26 | P01, P04 | W02 | A01, A03, A04 | E, P, W |
| R05 | Ghép đúng ba, dồn trái trước khi xét kết quả | U08–U11, U26 | P01, P03, P04 | W02 | A04 | E, P, W |
| R06 | Win, HolderFull, ResidualHolder, Deadlock, Playing | U09–U13, U25, U18–U21 (hỗ trợ) | P04 | W02 | — | E, P, W |
| R07 | Nguyên tử, khóa chọn, restart, Next và kết thúc | U06, U13, U14, U26 | P01–P05 | W01–W03 | A04, A05 | E, P, W |
| R08 | Tạo lại state, nạp theo order, mở rộng bằng dữ liệu | U14–U17, U24 | P03, P04 | W02 (bản riêng) | — | E, P |
| R09 | Năm màn liền mạch, đúng phạm vi MVP | U17, U21 (hỗ trợ) | P04, P05 | W01–W03 | A03, A05 | E, P, W |

| Kiểm tra hỗ trợ | Liên hệ với luật | Giới hạn bằng chứng | Đã kiểm tra ở |
|---|---|---|---|
| Test U22 | R04–R06 | Kiểm tra cache trên fixture của Solver | E |
| Test A02 | R01, R09 | Bảo toàn asset và reference khi sinh lại, không xác nhận luật grid | NOT RUN |
| Test R01 · clone repo | R08, R09 | Kiểm tra khả năng lấy đủ mã, dữ liệu và asset để tái hiện năm màn. Dùng P04/U17 trên clone để xác nhận hành vi | NOT RUN |

## U · Đối chiếu kiểm thử module

Core phụ trách U01–U17 và U23–U26. Solver phụ trách U18–U22. Số trong ngoặc là số tên ca có chứa mã tương ứng ở lượt E, có ca dùng chung nhiều mã. Một số ca Foundation không có mã U. Fixture Domain, chuỗi JSON lỗi và nguồn giả nằm ngoài Resources phát hành.

| Test | Task cần có | Fixture và bước làm | Kỳ vọng | Trạng thái |
|---|---|---|---|---|
| U01 | C02 | Chọn xe trên đường thẳng trống đến exit | Path từ ô xe tới exit, gồm hai đầu | PASS (1) |
| U02 | C02 | Dùng đường phải rẽ để tránh tường và xe | Tìm đường ngắn nhất theo bốn hướng | PASS (1) |
| U03 | C02, C04 | Chặn bằng tường hoặc xe khác, thử lối chéo | Blocked, đường rỗng, state giữ nguyên | PASS (2) |
| U04 | C02, C04 | Thử xe sau, lấy xe chắn rồi thử lại xe sau | Từ bị chặn thành đi được | PASS (1) |
| U05 | C02 | Đặt nhiều exit, có ô biên trống gần hơn nhưng không là exit. Tìm đường | Dừng ở exit khai báo đến được, không vượt biên | PASS (2) |
| U06 | C02, C04 | Khi Playing, gửi ID lạ rồi ID đã lấy | UnknownCar rồi AlreadyRemoved, không đổi state | PASS (10) |
| U07 | C03 | Chèn màu có sẵn ở giữa, sau đó thử màu mới | Sau ID cuối cùng màu hoặc cuối khay, nhóm khác giữ thứ tự | PASS (4) |
| U08 | C03 | Thêm xe thứ ba vào nhóm giữa khay | Đúng ba ID theo thứ tự khay biến mất, dồn trái một lần | PASS (3) |
| U09 | C03, C04 | Từ khay [0,5,1,4,2,3], chọn 8 | Ghép ba, còn bốn, Playing khi còn nước | PASS (3) |
| U10 | C03, C04 | Từ cùng trạng thái ban đầu, chọn ID 7 | Đủ bảy, không ghép, Lose/HolderFull | PASS (2) |
| U11 | C04 | Khay có hai xe cùng màu xe cuối board. Lấy xe đó | Cả hai danh sách rỗng, Win/None | PASS (1) |
| U12 | C04 | Lấy xe cuối đi được, còn cụm cách ly | Lose/Deadlock ngay sau nước đi | PASS (1) |
| U13 | C04 | Sau Win và Lose, thử cả ID lạ và ID đã lấy | GameOver ưu tiên, không có nước hợp lệ hoặc hiệu ứng | PASS (3) |
| U14 | C01, C04 | Lưu state cha, mô phỏng hai nhánh khác nhau, đối chiếu lại từng snapshot | Cha, definition và nhánh kia không bị sửa | PASS (1) |
| U15 | C01 | Parse JSON hỏng, thiếu trường, sai kiểu, khóa thừa/trùng, null. Nạp tập rỗng và tập lẫn file lỗi | Từ chối toàn bộ, chỉ rõ nguồn, ID nếu đọc được, trường và lý do | PASS (45) |
| U16 | C01 | Tách mẫu trùng ID xe/màn, trùng order, chồng ô, ngoài biên, sai màu, exit trong lòng, capacity khác 7, số xe/màu sai | Từng mẫu bị từ chối, không bỏ qua màn lỗi | PASS (32) |
| U17 | C01, L02 cho dữ liệu thật | Nạp nguồn đảo thứ tự, order có khoảng trống, thêm nguồn thứ sáu. Đối chiếu LoadAll trên bộ thật và LoadFromJson với nguồn giả | Nạp đủ theo order tăng, không phụ thuộc tên file, không sửa gameplay | PASS (5) |
| U18 | S01 | Giải fixture có lời giải, ghi ngân sách và số state | Solvable và có chuỗi ID | PASS (3) |
| U19 | S01 | Thử màn vô nghiệm và trạng thái kết thúc | Unsolvable sau khi hết nhánh, chuỗi rỗng | PASS (2) |
| U20 | S01 | Giới hạn số state và thời gian trên cây còn nhánh chưa biết | LimitReached khi bị cắt, không cache nhánh chưa rõ là thua | PASS (7) |
| U21 | S01 | Khởi tạo lại và replay lời giải Solver ở màn 1–3. Lượt Editor ban đầu chưa gồm màn 4–5 | Tất cả hợp lệ và kết thúc Win | PASS (3) |
| U22 | S01 | Đi hai thứ tự hợp lệ cùng tập ID còn lại và số xe khay từng màu, so khóa trong cùng màn | Solver ghi nhận cache hit cho hai đường tương đương trong cùng màn | PASS (1) |
| U23 | C02 | Hai exit đồng khoảng cách, ID thưa. Lặp tìm đường và liệt kê nước | Duyệt trên, phải, dưới, trái. Path ổn định gồm hai đầu, ID hợp lệ tăng dần | PASS (5) |
| U24 | C01 | So từng bản thiếu x, y, id xe với bản giá trị 0 hợp lệ | Phân biệt thiếu với 0, chỉ bản thiếu bị loại | PASS (6) |
| U25 | C04 | Tạo màn cách ly, board rỗng còn khay, khay đầy kèm hết đường | Deadlock, ResidualHolder, ưu tiên HolderFull khi khay đầy | PASS (4) |
| U26 | C04 | Ghi kết quả nước ghép và nước sai, so ID, đường, khay trước/sau ghép | Snapshot chèn đủ ID, state cuối đã dồn. Nước sai giữ ID yêu cầu và state, mọi danh sách hiệu ứng rỗng | PASS (2) |

<a id="web-q01"></a>

## Hồi quy Web cục bộ · 16/12/2026 · Q01

**Bản kết hợp `9c2d1c70044cc5925ce1fac6994af005ebd4e557` đạt W01–W03, P05 và A05 trong phạm vi Release đã thử trên Chrome và Edge.** QA đã đối chiếu bằng chứng. Lượt chơi độc lập của QA là **BLOCKED**. Host công khai và thiết bị cảm ứng thực tế vẫn **NOT RUN**.

### Ai đã kiểm tra gì

| Nguồn | Phạm vi và kết quả |
|---|---|
| QA trực tiếp · HTTP | PASS tại `http://127.0.0.1:8193/` lúc 02:12 GMT+7. GET index, loader, data, framework và WASM đều 200. SHA-256 của 5/5 phản hồi khớp file trong Web và `hashes.txt`. Ba file .br có Content-Encoding br, MIME lần lượt là application/octet-stream, application/javascript và application/wasm. Loader JS không nén. |
| QA trực tiếp · chơi độc lập | **BLOCKED** khi mở `/embed.html` trong Chrome ẩn danh. Computer Use không xác minh được quyền truy cập URL nên đã dừng trước khi xác nhận gameplay. Không thử lại phiên này. Không tính lượt này vào kết quả chơi hoặc kết luận trang bị lỗi. |
| Release trực tiếp | Build Unity 6000.3.10f1 từ git archive của SHA kết hợp. Chạy WebGL 2 trên Windows với hồ sơ riêng, viewport desktop DPR 1, không ép CSS, chuột tự động qua DevTools. Thu ảnh, log và CSV cho trang chính, iframe cùng nguồn, fullscreen và ca lỗi nạp riêng. |
| QA đối chiếu | Kiểm tra XML, log build và HTTP, đối chiếu ảnh trước/sau, đếm lại bản ghi mạng, bố cục và cảnh báo. So ID trong `actions.ndjson` với [LEVEL_RESULTS](LEVEL_RESULTS.md), tính lại khay theo màu từ năm JSON tại SHA nguồn rồi so từng ô với cột Colors của `verification.csv`. Khớp 98 lượt trên mỗi trình duyệt. Đã kiểm tra đủ 92 đường dẫn ảnh trong `ANH.md` và xem các ảnh đại diện. |
| Coordinator đối chiếu độc lập | `E:\VNGGAME\CarMatch\Builds\Integration\6581a91\Handoff\WebReview.txt` ghi cùng kết quả XML, hash, HTTP, bố cục, chuỗi chọn và thứ tự màu. Đây là lần kiểm lại dữ liệu Release, không cộng thêm lượt chơi. |

### Ba bản và hai lỗi đã sửa

Thư mục gốc của bằng chứng Release là `E:\VNGGAME\CarMatch-Release\Builds\R01\`. Các đường dẫn dưới đây tính từ thư mục này. Hai bản đầu dùng xe placeholder và font cũ, chưa kiểm chứng A05 cho CarVisual.

| SHA thực sự build | Kết quả cục bộ | Bằng chứng |
|---|---|---|
| `64deccaa74debd09eb30b25c7e95a3ccc5b3b853` | W01 tải được, W02 khớp số ô 76/76 mỗi trình duyệt. W03/P05 lỗi tràn ngang, UI Unity mất ký tự tiếng Việt. | `MVP/R01.md`, `Chrome-solo` và `Edge-focused` trong MVP, xem `pixels.csv`, `actions.ndjson` và ảnh. Không dùng ảnh ép CSS để xác nhận resize. |
| `6a910ee752dcc3eb6485733086d29e749180d987` | W01 tải được, W02 khớp 76/76 mỗi trình duyệt. W03/P05 đạt 373/373 mẫu bố cục tổng cộng, còn lỗi chữ. | `W03/R01-W03.md`, `W03/layout.csv`. Đối chiếu khay ở `W03/Chrome-replay` và `W03/Edge-full`. Loại đoạn Chrome-full từ L4-09 do mất focus. |
| `9c2d1c70044cc5925ce1fac6994af005ebd4e557` | Giữ bản sửa resize, tích hợp CarVisual và CarMatchRound. Không tái hiện hai lỗi trên các ảnh và số đo đã kiểm. | `Wave6-9c2d1c7/R01-Wave6.md`, `ANH.md`, `audit.txt`, `moves.txt`. HEAD riêng của Release vẫn là `6a910ee`. |

- **WEB-01 · P1 · Release · resize.** Trên `64decca`, thu cửa sổ desktop xuống 500×800. Canvas vẫn 960×600 tại x = −230, có cuộn ngang, nút fullscreen ngoài vùng nhìn. Xem `MVP/Chrome-solo/04-narrow.png`. So với `W03/Chrome-full/start.png` và `Wave6-9c2d1c7/Chrome-full/start.png` cùng viewport, canvas 500×748 tại (0,0), đủ khay, nút và thanh HTML 52 px. Đạt lại từ `6a910ee`.
- **WEB-02 · P1 · Presentation · chữ tiếng Việt.** Mở màn 1 rồi chọn 0, 1, 2, 3, 4, 5. `MVP/Chrome-solo/L1-06.png` và `W03/Edge-full/L1-06.png` hiện “Chi li”, “Màn tip”. Ở `9c2d1c7`, ảnh `L1-06.png` trong cả hai thư mục full hiện “Chơi lại”, “Màn tiếp”, “Bạn đã dọn hết xe.” HUD, “Thua rồi!”, “Khay đã đầy.” và “Hoàn thành!” đều có dấu. Chữ “Toàn màn hình” và “Thu nhỏ” ở thanh HTML không dùng để xác nhận font Unity.

### Kết quả Release đã chạy và QA đã đối chiếu · 9c2d1c7

Các đường dẫn tiếp theo nằm trong `Wave6-9c2d1c7\`. Xem `Chrome-full` và `Edge-full` cho lượt chính. Mỗi cột là một trình duyệt, đơn vị đếm được ghi theo từng ca.

| Test | Chrome 159.0.8154.59 | Edge 159.0.4402.55 | Quan sát và bằng chứng |
|---|---|---|---|
| W01 · tải local | PASS 11/11 | PASS 11/11 | Hai lần tải gồm trang chính và trang nhúng, 11 phản hồi 200 và 11 sự kiện tải xong mỗi trình duyệt. Không có request thất bại hoặc ngoại lệ JS chưa xử lý. Màn 1/5 có 6 xe, không yêu cầu đăng nhập. Xem `network.ndjson`, `console.ndjson`, `start.png`. |
| W02 · trang chính | PASS 76/76 nước | PASS 76/76 nước | 69 nước thắng qua 5 màn, 4 lần Màn tiếp, thêm 7 nước thua màn 3. Restart khi xe 2 đang chạy trả lại 6 xe, khay trống. Màn 5 hiện hoàn thành, chỉ còn Chơi lại, bấm để về 24 xe. Xem `moving.png`, `restart.png`, `L5-24.png`, `end5.png`, `retry5.png`. |
| W02 · iframe | PASS 22/22 nước | PASS 22/22 nước | Thắng màn 1 và 2, thua màn 3 rồi chơi lại. Tách khỏi 76 nước trên trang chính. Xem `proof-embed.png`, `frameLoss-07.png`, `frame-retry.png`. |
| W03 · resize và fullscreen | PASS 154/154 + 15/15 | PASS 154/154 + 15/15 | 154 mẫu bố cục hợp lệ, vùng cuộn bằng viewport. Thêm 15 mẫu từ ba vòng bật, đo native, thoát và đặt lại khung 500×800, 360×640, 960×540. Xem `verification.csv` trong các thư mục full và `actions.ndjson` trong `Chrome-narrow`, `Edge-narrow`. |
| P05 · bố cục và input Web | PASS 153/153 mẫu khay | PASS 153/153 mẫu khay | Từ 154 ảnh loại riêng `moving.png` khi đo khay. Chọn xe 3 rồi 4 ở hai biên màn 2, khay đỏ rồi vàng, Restart xóa cả hai. Đạt ở bốn kích thước cửa sổ, iframe và fullscreen từ cả hai trang. Xem `edge360-right.png`, `screen-right.png`, `frameScreen-right.png`. |
| A05 · art và chữ | PASS local | PASS local | Màn 5 phân biệt đỏ, xanh dương, xanh lá, vàng, tím. Xe, khay và UI hiện đủ, không thấy material hồng. Ba ô đỏ ở `match-10.png` biến mất tại `L1-03.png`. Xem `five-colors.png`, `proof-art.png`, `shake.csv` và `packed.txt`. |

**Hai nhánh xe thứ 7.** Màn 3 chọn `0 1 2 3 4 5 7` làm đầy khay `RRBBGGY`, không có Next. Sau Chơi lại, cùng sáu nước đầu rồi chọn 8 ghép đỏ, còn `BBGY` và chơi tiếp. Xem `loss3-07.png`, `retry3.png`, `L3-07.png`. Kết luận đầy khay dựa trên chuỗi ID và UI. Hai nhánh thua màn 4–5 thuộc lượt Editor trước đó.

**Kích thước quan sát.** Canvas 360×588, 500×748, 960×488 và 640×308 tương ứng với viewport 360×640, 500×800, 960×540 và 640×360. Iframe 390×700 có canvas 390×648. Fullscreen 1920×1080 có canvas 1920×1028. Thoát trực tiếp về 1124×785 trên Chrome, 1116×788 trên Edge. Thoát từ iframe về 390×700.

**Build và dữ liệu.** `source.txt`, `EditMode.xml`, `EditMode.log`, `report.txt` và `Web.log` xác nhận Release đạt 161/161 EditMode, không bỏ qua, build Succeeded với 0 lỗi và 0 cảnh báo trong BuildReport. Chỉ bật Gameplay, template PROJECT:CarMatch, bảy nhãn dùng CarMatchRound. Theo `transport.txt` và `packed.txt`, WASM hợp lệ, năm JSON và font 116704 byte khớp nguồn, có CarVisual cùng năm material. Danh sách 111 assembly runtime không có UnityEditor, test hoặc Solver.

### Cảnh báo và giới hạn

- Cả hai trình duyệt ghi `focus=false` ở start và embed trước lần click đầu. Chrome còn mất focus ở `size360-enter` và `size360-native` trong `Chrome-narrow/actions.ndjson`. Fullscreen vẫn đúng, thoát được và lấy lại focus. Chưa thử chọn xe ngay lúc mất focus. Chữ Unity ở 640×360 nhỏ dù không bị cắt, xem `seven640.png`.
- Mỗi lượt full gồm hai lần tải. Trên từng trình duyệt có 6 log ERROR Shader cho CoreCopy, StencilDitherMaskSeed và HDRDebugView, 12 INVALID_ENUM, 8 INVALID_OPERATION drawBuffers và 4 cảnh báo framebuffer, cùng số lượng với `6a910ee`. AudioContext bị chặn trước tương tác 14 lần trên Chrome, 17 lần trên Edge rồi resume sau thao tác ở cả hai lần tải. Chưa thấy ảnh hưởng đến gameplay trên máy đo. Không suy rộng cho GPU khác.
- **Ca lỗi riêng tại cổng 8194.** Release đổi order màn 1 từ 1 thành 0 trong phản hồi RAM. Cả hai trình duyệt hiện “Không thể tải màn” và nút “Thử lại” của Unity. Sau một click, mỗi console có hai cảnh báo “Thứ tự phải dương” và hộp lỗi còn hiện vì nguồn vẫn sai. Chưa thử phục hồi khi nguồn đã sửa. Xem `fixture.txt`, `Chrome-fault` và `Edge-fault` với ảnh `load-error-ui.png`, `load-error-retry.png` và log. Năm hash Web giữ nguyên sau thử.
- **NOT RUN** cho URL công khai, iframe khác nguồn, chuột vật lý, cảm ứng trên thiết bị thật và playtest có đo thời gian. Bằng chứng trình duyệt desktop dùng input tự động. Chưa có bằng chứng triển khai công khai hoặc nghiệm thu R02.

**Test R01 · clone repo công khai · NOT RUN.** Release phụ trách, QA đối chiếu khi có URL công khai của task R02. Clone ẩn danh vào thư mục sạch, ghi URL và SHA so với bản bàn giao. Kiểm tra Assets, các .meta, Packages, ProjectSettings, năm JSON và reference. Rà soát nội dung công khai để phát hiện bí mật hoặc cache bị đưa vào repo. Import bằng đúng Unity, mở scene gameplay, kiểm tra LoadAll và chơi thử. Kỳ vọng không cần file cục bộ ngoài repo để khôi phục dự án, không thiếu script/asset/GUID, không lộ bí mật. Lưu log đã che thông tin nhạy cảm, ảnh và mã lượt. Ghi riêng kết quả chạy lại U17/P04 nếu thực hiện đầy đủ.

## A · Kiểm tra hình ảnh trong Editor

Art phụ trách asset, Presentation phụ trách tích hợp, QA đối chiếu hình ảnh. Ghi rõ phần đã kiểm ở prefab và phần đã xem trong game. Test A05 ở bảng Web.

| Test | Task cần có | Fixture và bước làm | Kỳ vọng / bằng chứng | Trạng thái |
|---|---|---|---|---|
| A01 | A01, bản gắn VisualRoot cần Presentation | Xem prefab và instance dưới VisualRoot, xoay 90°, kiểm tra Inspector và HolderSlotVisual | Pivot tâm ô trên mặt đất, +Z, scale 1, gọn trong ô. Body trực tiếp, slot 0. Không script gameplay, Rigidbody, collider trên visual. Slot UGUI pivot giữa, không chặn raycast | NOT RUN |
| A02 | A01 | Trên bản sao, lưu GUID, số asset, reference và mẫu chỉnh tay. Chạy Generate Base Assets hai lần, so diff | Không nhân bản, mất reference, đổi GUID hoặc ghi đè chỉnh tay. Lưu log và diff | NOT RUN |
| A03 | A01, tích hợp để xem khay thật | So Red, Blue, Green, Yellow, Purple ở kích thước nhỏ trên board và khay | Nhìn phân biệt năm màu, đúng enum, không hồng hoặc thiếu texture. Chụp cùng khung hình | NOT RUN |
| A04 | V03 và art đã tích hợp | Quay video xe rẽ sát tường, lắc, đi vào nhóm giữa khay rồi match | Không xuyên tường rõ rệt. Hình và thứ tự ID khớp resolver, hiệu ứng không sửa state | NOT RUN |

## Phát hiện và việc còn chờ

| Mã / mức | Phụ trách | Tái hiện và tác động | Xử lý và bằng chứng |
|---|---|---|---|
| QA-01 · P1 công cụ kiểm thử | QA | Lượt P đầu chạy batch, gửi chuột ảo trực tiếp. Năm ca vẫn Playing thay vì Resolving, ca deadlock chỉ có một lần hiện panel sau khi thử Retry. Chưa đủ để kết luận lỗi gameplay | Dùng bản sao InputSettings trong RAM cho Game View không có focus, gửi vị trí trước khi bấm và xác minh trạng thái nút. Khôi phục setting gốc sau mỗi ca. Lượt P thứ hai đạt 6/6 |
| Theo dõi môi trường | Coordinator / Release | Unity tự ghi file khi nhập project như mô tả đầu báo cáo | Đối chiếu SHA và chỉ lấy commit QA. Không tích hợp thay đổi cấu hình cục bộ |

Chưa phát hiện lỗi gameplay P0/P1 mới qua bằng chứng đã kiểm. Hai lỗi giao diện cũ và giới hạn của lượt Web được ghi trong [phần hồi quy](#web-q01). Chưa có dữ liệu thiết bị thật hoặc clone công khai.

**Ưu tiên lỗi đề xuất** dùng để phân loại phát hiện, tách khỏi ưu tiên task.

| Mức | Tác động và ví dụ | Xử lý dự kiến |
|---|---|---|
| P0 | Sai luật, thua oan ở xe thứ 7, mất/nhân xe, restart hỏng state, không thể hoàn thành năm màn, Web không vào được, repo thiếu dữ liệu bắt buộc hoặc lộ bí mật | Báo ngay chủ dự án và module liên quan, đề nghị chặn bản nộp, kiểm tra lại ca lỗi và luồng chính trên bản sửa |
| P1 | Có cách tiếp tục nhưng khó thao tác, layout lệch khi resize, khó phân biệt màu, phản hồi bị chặn không rõ | Giao module sửa và chạy lại trên môi trường bị ảnh hưởng. Nâng P0 nếu cản trở chơi hoặc sai luật |
| P2 | Lỗi thẩm mỹ nhỏ, không ảnh hưởng nhận biết, luật hoặc thao tác | Ghi nhận để cân nhắc sau khi luồng chính ổn định |

| Mã lỗi / mức | Test, luật / mã lượt | Người nhận / điều kiện tái hiện | Bước, chuỗi ID / tần suất | Kỳ vọng / thực tế / bằng chứng | SHA hoặc build sửa / lượt kiểm tra lại | Trạng thái kiểm tra lại |
|---|---|---|---|---|---|---|
| … | … | … | … | … | … | NOT RUN |

## Phiếu bổ sung cho lượt kiểm tra tiếp theo

Tạo một phiếu môi trường cho mỗi lượt. Nối từng dòng kết quả với phiếu bằng mã lượt. Tách dòng theo test, biến thể, màn, trình duyệt và lần chạy lại. Các bảng trong báo cáo cung cấp người phụ trách, dependency, fixture, bước và kỳ vọng mặc định.

| Mã lượt | Người chạy / ngày giờ GMT+7 | Branch / SHA kiểm thử / thay đổi cục bộ | Unity / OS / thiết bị / input | Build ID / SHA nguồn / URL | Browser + phiên bản / chế độ / viewport / zoom | Bộ màn / phiên bản art | Trạng thái |
|---|---|---|---|---|---|---|---|
| … | … | … | … | … | … | … | NOT RUN |

| Mã lượt | Test / biến thể / level ID | Fixture, chuỗi ID và thao tác thực tế | Kỳ vọng | Quan sát, state / reason | Bằng chứng (link, file, mốc thời gian) | Lỗi / lần chạy lại | Trạng thái |
|---|---|---|---|---|---|---|---|
| … | … | … | … | … | … | … | NOT RUN |

- Môi trường dự kiến là Unity 6.3 LTS `6000.3.10f1`, EditMode cho U, Play Mode cho P, Editor cho A01–A04, Web thật cho W và A05. Ghi phiên bản thực tế. Ghi “không áp dụng” kèm lý do cho trường không dùng.
- Bằng chứng U gồm báo cáo Test Runner, log và snapshot ID trước/sau. P/A cần ảnh hoặc video có thời điểm thao tác, Console và trạng thái đối chiếu khi có. Web cần URL, ảnh/video, Console và Network. Clone cần URL, SHA, log import và danh sách thiếu nếu có. Che thông tin nhạy cảm.
- `NOT RUN` khi chưa chạy. Khi thực thi, chỉ ghi `PASS` nếu đủ bằng chứng khớp kỳ vọng, `FAIL` khi có sai lệch, `BLOCKED` khi không thể hoàn tất và ghi rõ nguyên nhân. Không suy kết quả giữa các build hoặc từ ví dụ. Giữ lịch sử khi kiểm tra lại.

## UPG-Q0 · Kế hoạch nghiệm thu UPGRADE 01

**NOT RUN · 16/12/2026 · 06 QA**. Gốc `805ea932008b81b1999465a37f97340259e6ca78` sau UPG-00. Chỉ lập kế hoạch theo [mục 3–7](CARMATCH_UPGRADE_01.md), [API v1.1 mục 0](API_CONTRACT.md) và [TEST_CASES](TEST_CASES.md). Các phần trước là lịch sử MVP. Chưa có SHA ứng viên kiểm thử, bản build, ảnh hay số đo mới.

- `UPG-*` là task. K01–K11 là tiêu chí trước Web. U/P/W/A là mã kiểm thử cũ. R01–R09 ở GAME_DESIGN là luật. Áp dụng v1.1 cho Start, nhận lệnh liên tiếp và bãi 3D thay các giả định MVP của R07. Giữ luật Domain, thứ tự ID và ưu tiên kết quả.
- Q1 cần Q0 và P. 06 chuẩn bị test tích hợp, Play Mode khi được giao, ghi riêng phần chờ F. Q2 cần V, Q1 và S đã tích hợp trên cùng SHA. 06 tổng hợp kết quả, chuyển lỗi đúng chủ sở hữu. 00 quyết định mở W sau khi đủ K và hết lỗi nghiêm trọng. **Không build Web từ UPG-00 tới hết Q2**.
- Các số đếm dưới đây là mốc lịch sử `aadf1fc`. Đối chiếu tĩnh cây `Assets/_Game/Tests` tại SHA gốc cho thấy cùng nguồn test. Không dùng kết quả cũ để đánh dấu ứng viên.

### Truy vết 173 EditMode và 6 Play Mode

Mọi dòng dưới đây chờ thực thi theo cột K. Khi đối chiếu XML, tính cả từng bộ tham số. K11 bao trùm toàn bảng.

| Nhóm EditMode cũ | Số ca | Giữ và mở rộng | K |
|---|---:|---|---|
| LevelRepositoryTests 5 + LevelValidatorTests 83 | 88 | U15–U17, U24. Schema, thứ tự, dữ liệu sai, thiếu trường so với 0, fixture nhỏ, thêm màn trong RAM. Không siết validator cũ theo quy ước thiết kế mới | K01, K03, K05 |
| CoreFoundationTests 4 + PathfinderTests 18 | 22 | U01–U06, U14, U23. Giữ ID, snapshot, đường logic và phá hòa. So thêm đường tới bãi theo đích | K01–K03, K08 |
| HolderRulesTests 11 + MoveResolverTests 22 | 33 | U07–U14, U25–U26. Chèn, bộ ba, ưu tiên kết thúc, nước sai không hiệu ứng, dữ liệu trước và sau ghép | K03, K04, K07 |
| PuzzleSolverTests 12 + SolverMenuTests 6 | 18 | U18–U22, S02. DFS, cache, giới hạn, Validate/Solve All và replay độc lập | K02, K03 |
| LevelDraftTests | 12 | E01. Giữ ID thưa, hình học, bảo vệ file, xử lý lỗi, validate và solve. Thêm đối chiếu preview với dữ liệu lưu | K01, K03 |

| GameplayTests cũ · mỗi dòng một ca | Điều phải giữ và cách chuyển | K |
|---|---|---|
| `P01_P03_DoubleClickAndRestartDuringTravelAndMatch` | Chống trùng, hủy khi chạy, chèn, ghép. Đo theo lệnh được nhận và chuyển động thật. Xe khác hợp lệ có thể chạy đồng thời | K06–K09 |
| `P02_BlockedTouchShakeAndUnlock` | Màn 2 chạm 7, lắc rồi về chỗ, 5 mở đường cho 7. So seq, HUD, chỗ giữ và thời điểm rời ô | K02, K06, K08 |
| `P04_AllEightRoutesRetryNextAndCompleteOnce` | Qua Chơi, giữ tám chuỗi, số panel, hai nhánh thứ 7, Retry, Next và hoàn thành. Chờ trình diễn xong trước khi so ảnh cuối | K03–K05, K09 |
| `P04_DeadlockAtLoadAndRestart` | Giữ fixture isolated 3×3, tường kín y=1, cửa (1,0). Deadlock ngay khi khởi tạo và sau Retry. Tách lỗi dữ liệu | K03, K05 |
| `U17_P04_SixthLevelInMemoryOnly` | Nạp `qa_six` order 6 bằng LoadFromJson, Next từ 5, bấm 42 rồi Restart, thắng bằng 42,7,81. Sau đó LoadAll vẫn đúng 5 | K01, K03, K05 |
| `P05_ResizeAndHitTest` | Giữ 360×640, 800×450, lớp UI chặn rồi thả và đổi kích thước khi xe 0 màn 5 trượt rồi bấm 1. Đo thêm bảy anchor | K06, K10, W03 |

**Điểm cần đổi khi triển khai.** Ở SHA gốc `GameController.OnEnable` gọi Restart, `SelectCar` khóa khi Resolving. `OpenGameplay`, `Move`, `CheckView` và `Resize` đang dựa vào trạng thái cũ hoặc `HolderView` với icons, slots và displayed. Sau nâng cấp phải vào qua Chơi và nhả, chỉ tách bước nạp fixture khi cần. Giữ đầu vào qua Input System và bộ đếm kết quả. Đo tiến độ theo phiên, seq, xe và đích. Chờ 03 bàn giao tên điểm quan sát P/F. Chỉ đọc nội bộ hoặc reflection trong test, không giả định tên field, không đưa probe vào runtime.

### Ma trận K01–K11

06 đối chiếu độc lập. Cột phụ trách ghi thread cung cấp tính năng hoặc bằng chứng. Môi trường dự kiến Unity 6000.3.10f1, scene Gameplay. Từng biến thể cần một dòng thực thi riêng.

| Mã | Phụ trách · cần | Thao tác và tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|
| K01 | 02, 04, 05 · C/L/S | EditMode. Dùng `ParkingLayout` cho 5 JSON và mẫu 11×9 theo bảng dưới. So runtime, preview E01, lưu và nạp hai lần. Chỉ lưu puzzle logic, không sửa hai hàng tự sinh. Màn mới chẵn hoặc hẹp cần gợi ý kích thước lẻ hợp lệ, màn cũ vẫn nạp | NOT RUN |
| K02 | 02, 04 · C/L | EditMode. So GetLegalMoves từng tiền tố replay với v1 trên cùng dữ liệu. Từ state **trước** lệnh, so FindExitPath và FindParkingPath cho đích 0–6 theo hai hệ tọa độ. Kiểm tra chặn, cửa cạnh, hòa đường và lối tắt giả theo bảng dưới | NOT RUN |
| K03 | 02, 04, 05, 06 · C/L/S | EditMode. Validate/Solve All 5 màn rồi replay từng lời giải từ state mới qua MoveResolver. Đối chiếu riêng tám chuỗi chuẩn, ba nhánh thua, fixture 6. Giữ Unsolvable khác LimitReached, snapshot cha không đổi | NOT RUN |
| K04 | 02, 03, 06 · C/P/F | EditMode và Play Mode. Hai phiên màn 3 cùng tiền tố, tách ID 8 và 7 như dưới. So trước ghép, sau ghép, đích, khóa lệnh và thời điểm panel | NOT RUN |
| K05 | 03, 06 · M/P/F/V | Play Mode. Start chỉ có Car Match, minh họa và Chơi, ẩn HUD/kết quả. Bấm giữ, bấm lặp và thả, vào màn 1 đúng một lần, không chọn xuyên. Thua 3–5 rồi Retry đúng màn, Next sau thắng 1–4. Tám kết quả, hoàn thành một lần, ẩn Next, Retry lại 5. Thử isolated và JSON lỗi qua LoadLevels, LoadError khóa xe, báo nguồn lỗi, thử lại với dữ liệu tốt | NOT RUN |
| K06 | 03, 06 · P/F | Play Mode. Cùng frame, đúp, giữ, hai ngón, chuột sinh từ touch, xe đang chạy/đỗ và UI. Tối đa một lệnh/frame, không phát lại click bị loại. Dùng A/B và biên thời gian bên dưới, chứng minh có chuyển động đồng thời | NOT RUN |
| K07 | 03, 06 · P/F | Play Mode. A–F chậm/nhanh, B đang chạy/đã đỗ, F trước/sau dồn, thêm G cùng màu B. So từng ID, nhóm, đích, hiệu ứng và bãi cuối theo bảng fixture | NOT RUN |
| K08 | 03, 06 · P/F | Play Mode. Hai đường chung nút, hành lang hẹp, xe sau gần hơn, 5 mở 7, bãi gần đầy, F đúng lúc dồn và đầy hàng đợi. Kiểm quyền ô/cạnh, chờ, thứ tự vào bãi và kết quả bằng lượt chậm | NOT RUN |
| K09 | 03, 06 · P/F | Play Mode. Restart riêng khi chạy, chờ đường, đổi đích, chèn, ghép, dồn và sắp hiện kết quả. Kiểm tra thêm Retry, Next hợp lệ, unload và nạp lại. Phiên tăng trước hủy, xóa đích, hàng đợi, đồng hồ và hiệu ứng. Đợi quá thời gian còn lại đo ở lượt đối chứng rồi bấm lại. Không callback cũ, mất xe, popup muộn hay click ma | NOT RUN |
| K10 | 03, 07, 06 · V/A | Game View. Màn 1 và 5 ở 640×308, 640×360, 1280×720, 360×640 và hồi quy P05. So Start, HUD, năm màu, bảy vạch, xe đang tới và đã đỗ. Resize giữa lượt chỉ đổi phép chiếu, bấm đúng xe sau đó. Kiểm A01–A04 theo hướng dẫn ảnh | NOT RUN |
| K11 | 06 · Q2 sau V/Q1/S | Chạy trọn EditMode rồi Play Mode trên cùng SHA, lưu XML, log và exit code riêng. So fullname kể cả tham số với 173 + 6. Lập danh sách giữ, đổi tên, tách, thêm, thiếu kèm lý do và ca thay thế. Báo fail, skip, inconclusive, trùng tên và khoảng trống. Không giảm coverage để giữ số đếm | NOT RUN |

### Mốc đối chiếu K01–K05

Kích thước gốc và cửa lấy từ JSON tại SHA gốc. ID mở đầu theo [LEVEL_RESULTS](LEVEL_RESULTS.md). Cột hiển thị là **kỳ vọng tính theo v1.1**, tọa độ từ 0. Không phải số đo runtime.

| Màn | Puzzle | Cửa logic | ID đi được đầu / tổng xe | Bù trái, phải, trên | Width × Height | x đỗ |
|---|---|---|---|---|---|---|
| 1 | 5×5 | (2,0) | 0–5 / 6 | 1,1,0 | 7×7 | 0–6 |
| 2 | 6×6 | (2,0) | 0–5 / 9 | 0,1,1 | 7×9 | 0–6 |
| 3 | 7×7 | (3,0) | 0–3 / 12 | 0,0,0 | 7×9 | 0–6 |
| 4 | 8×8 | (3,0) | 0–1 / 18 | 0,1,1 | 9×11 | 1–7 |
| 5 | 9×9 | (4,0) | 0–2 / 24 | 0,0,0 | 9×11 | 1–7 |
| Mẫu RAM | 11×9 | (5,0) | Theo fixture | 0,0,0 | 11×11 | 2–8 |

- `ToDisplay(x,y) = (x + OffsetX,y + 2)`. Làn y=1 trống, không spawn. `Slot(i)` ở y=0, x=(Width−7)/2+i với i=0…6. Ngoài 7 ô là tường. Không dùng kích thước hiển thị làm đầu vào save/load.
- Lưu danh sách ID hợp lệ tăng dần trên bản gốc trước khi so từng state với ứng viên. Với xe hợp lệ, kiểm đường logic nối xe tới exit, đường hiển thị từ ToDisplay tới Slot qua làn. Từng bước kề cạnh, không xuyên xe hay tường. Chỉ nối ở đoạn đáy trống **từ đầu** liên thông với exit. Kiểm chiều dài toàn tuyến đến ô và hòa theo trên, phải, dưới, trái bằng mẫu đường biết trước. Ví dụ 7×7 trống, cửa (3,0), xe (1,3), đích Slot(1) cùng cột, kỳ vọng 5 cạnh từ (1,5) đến (1,0). Dùng mẫu Domain riêng cho một xe. Thêm tường chia đáy, xe cản từ đầu, cửa bắt buộc và cửa cạnh không nối được. Báo rõ chỗ phải qua tâm hoặc không thể nối, không cho làn tạo nước đi mới.
- K03 so hai tập riêng. Năm lời giải Solver cần replay tới Win, tổng 69 lượt. Ghi ID thực, ngân sách, số trạng thái và đỉnh bãi. Tám chuỗi cố định theo bảng ID trong LEVEL_RESULTS gồm 5 thắng 6/9/12/18/24 lượt, đỉnh sau dồn 2/3/6/6/6 và 3 thua màn 3/4/5 ở lượt 7/10/13, còn 5/8/11 xe, bãi 7. Tổng 99 lượt. So từng snapshot, trạng thái và lý do. Không ép Solver chọn đúng một chuỗi thắng. Giữ thứ tự xét Win → HolderFull → ResidualHolder → Deadlock → Playing.
- K04 sau `0 1 2 3 4 5` có `[0,5,1,4,2,3]`. Bấm 8 được `HolderAfterInsert=[0,5,8,1,4,2,3]`, `MatchedCarIds=[0,5,8]`, còn `[1,4,2,3]`, Playing/None. Bấm 7 từ cùng tiền tố được `[0,5,1,4,2,7,3]`, không ghép, Lose/HolderFull. Cả hai nhánh còn 5 xe trên sân. Nhánh thua thử lệnh thứ 8 ngay khi logic kết thúc và khi hiện panel, đều bị từ chối. Nhánh ghép thử lệnh hợp lệ kế tiếp khi nhóm cũ chưa dồn xong.

### Fixture đường dài và cách đo K06–K09

**Thiết kế đề xuất, NOT RUN.** Chỉ tạo trong RAM ở Q1. `qa_long`, schema 1, order 1 trong tập riêng, displayName Long, 11×31, capacity 7, không tường, cửa (5,0). Dành các cột trống dài phía dưới cho A và B. Bảng dùng số ô từ 1, chữ là bí danh ID, B là Blue.

| Lệnh | ID · màu · (x,y) logic | Đích từ trái sang phải | Mốc phải quan sát |
|---|---|---|---|
| A | 10 · Red · (2,28) | A | Giữ ô 1 ngay trong frame nhận |
| B | 21 · Blue · (4,28) | A B | Giữ ô 2 khi A chưa đỗ, hai xe cùng tiến |
| C | 32 · Red · (6,28) | A C B | B từ 2 → 3, C nhận 2. Thử B còn chạy và B đã đỗ |
| D | 43 · Yellow · (8,28) | A C B D | Màu mới lấy 4 |
| E | 54 · Red · (10,28) | A C E B D | E nhận 3, B → 4, D → 5. Chốt nhóm, chưa xóa A/C |
| Ghép | 10,32,54 | B D | Đủ ba xe đã đỗ, hiệu ứng một lần, xóa cùng lúc, B → 1 và D → 2 |
| F | 65 · Purple · (0,28) | B D F | Thử khi E đang chạy, đúng lúc dồn và ngay sau dồn. F giữ ô 3 ở nhóm sau, không đè E |
| G | 76 · Blue · (1,28) | B G D F | Sau dồn và F, thêm xe màu B. Chèn sau B, dịch D/F → 3/4, không ghép |

Bổ sung H 87 Blue (0,30), I 98 và J 109 Yellow (2,30), (4,30), K 120 và L 131 Purple (6,30), (8,30). Mỗi màu ba xe, ID thưa. Sau A–F còn 6 xe trên sân, bãi `[21,43,65]`. Sau G còn 5 xe, bãi `[21,76,43,65]`. So từng nhánh nhanh với cùng chuỗi chậm từ phiên mới. Nếu không bắt được thời điểm cần đo, ghi thiếu bằng chứng và điều chỉnh độ dài fixture trong giới hạn schema.

1. **Nhịp bấm.** Ghi thời điểm nhấn, nhả và nhận bằng đồng hồ đơn điệu cùng frame. Thử hai lệnh hợp lệ ở các khoảng thực dưới 120 ms, đúng 120 ms nếu đo được và 150–200 ms. Dưới ngưỡng không nhận B, từ ngưỡng được nhận nếu khác frame và đủ điều kiện. Không suy từ thời gian hẹn. Thử click bị chặn rồi lệnh hợp lệ, không tốn seq, chỗ hay nhịp do click bị chặn. Xóa trạng thái giữ khi mất focus. Kiểm tra tới lúc rảnh để loại trừ lệnh bị phát lại.
2. **Chứng minh song song.** Lấy mẫu world XZ của root A và B cùng frame liên tiếp với camera cố định. Cả hai cùng tăng quãng tiến dọc đường trong cùng khoảng đo, trước khi A đỗ. Ghi sai số theo đơn vị ô và độ trôi lúc đứng yên. Hai cờ đang chạy, rung VisualRoot hoặc hai chỗ sáng riêng lẻ chưa đủ. Bấm C lúc B đang tiến rồi lặp ở phiên B đứng yên. So đích ngay lúc nhận và đường thực từ waypoint an toàn tiếp theo.
3. **Hai nhóm và sức chứa.** Mỗi lệnh hợp lệ có một seq, một lần áp dụng resolver cho state dự kiến, một lần giảm HUD theo RemainingCarIds. Ghi riêng HolderAfterInsert, MatchedCarIds, ResultingState, đích từng nhóm, ô vật lý và seq đã trình diễn. Không tính lại luật lúc xe tới. Khi F bấm sớm, đích nhóm sau chưa chiếm bãi hoặc vẽ đè nhóm trước. Thử riêng A–G liên tiếp khi cả 7 còn chưa trình diễn, sau đó bấm H đủ nhịp. Báo bận, không nhận lệnh thứ 8, không tự chạy khi rảnh. Khi có chỗ, chỉ xét lần bấm mới. Tách giới hạn này khỏi HolderFull.
4. **Xung đột và hủy.** Thêm biến thể chung nút, cổ chai một ô, đường xe sau ngắn hơn và xe vừa mở đường. Theo từng frame ghi ô cũ, ô kế, hướng cạnh, quyền làn, ID chờ và lý do. Không dùng chung ô, đi ngược trên cùng cạnh, vượt seq ở đoạn hẹp hoặc giữ làn khi đang chờ chính làn đó. Dịch phải từ phải sang trái, dồn trái theo chiều ngược hoặc cả khối giữ khoảng cách. Khi không tiến, lưu trace từ mốc cuối có chuyển động cùng timeout đã chọn theo đường và tốc độ. Không teleport. K09 ghi phiên trước/sau và kiểm lại cả sau thời điểm callback cũ đáng lẽ chạy.

### Hình ảnh, Web và bằng chứng

K10 kiểm CarVisual/Body, pivot trên XZ, hướng +Z, shared material theo màu, xe được nhận lệnh tắt chọn và raycast. Đối chiếu bàn giao A01–A02 của 07 gồm hai lượt generator giữ GUID, StartHero 1024×512 và PlayButton 512×160 RGBA viền 40/32. A03–A04 xem năm màu ở màn 5, xe rẽ, lắc, đỗ và ghép. Chiếu bảy anchor thật lên màn hình, đo khoảng cách xe đứng yên đến đích, kiểm bounds, viền chữ U, dấu giữ chỗ ngoài màu, không hồng shader hay HUD che sân. Bỏ đo pixel giữa slot Canvas. So trước/sau ở Start, xe qua cửa và màn 5 theo video mốc 00:00, 00:49.5–00:50.2 và 01:27.5 nếu có nguồn. Phân biệt RenderTexture với Game View và thao tác thật.

**UPG-W chỉ sau Q2 đạt.** 01 cung cấp một gói loopback từ SHA sạch đã chốt hoặc dùng lại artifact được xác minh đúng nguồn, cấu hình và runtime. 06 kiểm độc lập cùng gói. Tách kết quả từng browser và người thực hiện.

| Ca | Cách đo sau khi 00 mở W | Chrome | Edge |
|---|---|---|---|
| W01 · 01 + 06 | Xác nhận SHA, BuildReport, kích thước, hash ZIP và file, scene Gameplay duy nhất, 5 JSON, font, không có fixture/test/Editor. Profile sạch, HTTP, MIME, nén, WASM, Network, Console, vào Start không cần đăng nhập | NOT RUN | NOT RUN |
| W02 · 06 | Chơi một lần rồi nhả. Bấm nhanh, kiểm chèn đổi đích trên xe thật, Restart khi chạy. Thắng đủ 5 màn, hai nhánh lượt 7 màn 3, Retry/Next, hoàn thành một lần. Đối chiếu timestamp, ID và ảnh với Editor | NOT RUN | NOT RUN |
| W03 / P05 · 06 | Resize dọc/ngang, iframe cục bộ, fullscreen vào/ra, mất/nhận focus lúc giữ chuột, bấm biên trước/sau. Ghi viewport, canvas, DPR, vị trí click, focus, không click ma hoặc lệch đích | NOT RUN | NOT RUN |
| A05 · 01 + 06 | So HUD, chữ có dấu, viền, sprite, năm màu, shader và dung lượng với số liệu RC lịch sử. Tách cảnh báo shader ẩn, WebGL và AudioContext đã biết khỏi lỗi mới, ghi ảnh hưởng thực tế | NOT RUN | NOT RUN |

Lỗi server, cache, thao tác hoặc script thì thử lại cùng gói. Chỉ 01 build lại nếu lỗi chặn thuộc nội dung, có SHA sửa và test liên quan đạt. Ghi lý do và số lần. Cùng lỗi còn sau sửa thì báo blocker. Không deploy, không đưa fixture vào gói. Loopback không xác nhận host công khai, iframe khác nguồn, thiết bị thật hay GPU khác.

**Phiếu thực thi dùng từ Q1.** Mỗi biến thể và mỗi lần thử lại giữ một dòng riêng. Ghi rõ QA trực tiếp, Release cung cấp hay QA đối chiếu, input ảo hay tay thật. Lưu cục bộ ngoài Assets tại `Builds/Upgrade01/<SHA>/<task>/<ca>/<thời điểm>/`. Không commit ảnh hoặc log.

| Ca · người · nguồn | SHA · build/hash · môi trường | Fixture · ID · bước · kỳ vọng | Thời điểm ISO 8601 có múi giờ · frame · ms | Thực tế · số lần · sai lệch | Bằng chứng · ưu tiên · thread | Trạng thái |
|---|---|---|---|---|---|---|
| Chờ giao thực thi | Chưa có | Theo từng dòng trên | Chưa đo | Chưa chạy | Chưa có | NOT RUN |

- Ghi OS, Unity, API đồ họa, FPS, kích thước và phiên bản browser nếu áp dụng. Gắn log, XML, ảnh và clip với cùng phiên, seq, nhóm và ID. Chụp có timestamp trước/sau bấm, A/B cùng tiến, B đổi đích, E tới bãi, ghép, dồn, F vào và G chèn, cả lúc di chuyển lẫn đứng yên. Giữ ảnh lỗi và mốc phục hồi, che dữ liệu nhạy cảm.
- Báo P0 ngay cho 00 khi sai luật, mất/nhân xe, kẹt, hỏng phiên hoặc chặn tiến trình. P1 khi vẫn chơi được nhưng input, đích, HUD hoặc màu gây nhầm. Chuyển 02 luật/đường, 03 phiên/hiển thị, 04 dữ liệu, 05 solver/preview, 07 asset, 01 gói Web, 06 công cụ đo. Đính kèm SHA, bước tái hiện, mong đợi, thực tế và tần suất.
- Chưa có điểm quan sát P/F thực tế, kết quả timing, đo xung đột, ảnh ứng viên hay kiểm thử Web trong Q0. Không suy độ an toàn mọi lịch bấm từ một clip hoặc một FPS. Không xác nhận thao tác tay bằng input ảo. Thiếu bằng chứng giữ NOT RUN, gặp trở ngại ghi BLOCKED và nguyên nhân. Tách sai lệch FAIL khỏi lỗi công cụ. Chỉ ghi PASS sau khi đủ căn cứ cho đúng biến thể và SHA.

## UPG-Q1 · Bàn giao test cho Q2

**Đã viết và biên dịch ngoài Unity. K01–K11 trong Unity và Web đều NOT RUN.** Gốc `952f09a4d43353d790550392591449b1d81ebbe4` sau P và Q0. Branch `upgrade/01-q1`. Chờ F, V và SHA ứng viên tích hợp của 00. Không thay đổi API, gameplay, dữ liệu, scene hoặc cấu hình.

### Đối chiếu với bộ cũ

Đếm tĩnh theo thuộc tính test và bộ tham số, so tên lớp, phương thức và số lần xuất hiện với XML `aadf1fc`. Không mất phương thức hay giảm số trường hợp cũ. Chưa xác nhận Test Runner nhận đủ từng fullname. Không thêm Ignore, Explicit hoặc bỏ qua khi thiếu tính năng.

| Bộ | Mốc cũ | Có thêm trước Q1 | Q1 bổ sung | Dự kiến từ mã nguồn | Kết quả Unity |
|---|---:|---:|---:|---:|---|
| EditMode | 173 | 40 (8 Data, 17 Domain, 15 LevelPreview) | 10 Integration | 223 | NOT RUN |
| Play Mode | 6 | 0 | 15 | 21 | NOT RUN |

| Mã | Cách kiểm tra đã chuẩn bị | Phần cần xác nhận trên ứng viên |
|---|---|---|
| K01–K04 | `Integration.ParkingReplayTests` đối chiếu tập ID hợp lệ **trước từng nước** với Domain v1 tại `805ea93`, tổng cạnh đến đích lúc nhận theo UPG-L, 5 lời giải Solver và hai nhánh lượt 7 từ cùng state cha. Dùng cùng các ca hình học, 7 đích, preview và lưu/nạp của C/S | Đúng 5 màn qua Resources, 69 lượt Solver và 99 lượt P04. Không gộp số đếm hai tập |
| K04–K05 | Giữ cả 6 tên GameplayTests cũ. Qua UI Start bằng nhấn, giữ và thả Chơi, kiểm tra generation. Thay so khay Canvas bằng ID, màu Body, anchor, collider, bóng và trạng thái đã trình diễn. Giữ Deadlock, màn 6 RAM, Retry, Next, bảng kết quả và thêm LoadError. ID 8 cho nhận lệnh 7 tiếp trong khi chưa ghép xong, ID 7 gây thua từ chối lệnh thứ 8 | Chỉ một lần hoàn thành, kết quả chờ trình diễn, đúng chuỗi và lý do. Thông báo đầy bãi theo GameHud mới |
| K06–K08 | `ConcurrentParkingTests.cs` dùng A–G của Q0, H thử lệnh thứ 8 khi 7 lệnh chưa trình diễn. Hai ngón cùng frame, giữ, click lặp, dưới ngưỡng, A/B cách 150–200 ms, B đang chạy và đã đỗ, F lúc E đang chạy, lúc dồn và sau dồn. Màn 2 kiểm 5 mở 7. Biến thể cổ chai chỉ mở x=5 ở y=1…5 và chuyển B về (9,6) | Kiểm input ảo tại 30 Hz mô phỏng, không nhận lệnh trễ. Xem trace và ảnh xác nhận ít nhất hai khoảng A/B cùng tiến, thứ tự vào bãi, thay đích, ghép một lần và dồn đúng |
| K09 | Restart lúc chạy, dịch xe đã đỗ, chờ, đổi đích, ghép bộ cuối, dồn có lệnh kế và sau khi logic thua trước popup. Thử OnDisable, bật lại và nạp lại scene khi xe đang đi | Không có callback cũ sau khoảng chờ. Xác minh mốc hủy so với frame thực, nhất là chuyển pha ngắn |
| K10 | `P05_ResizeAndHitTest` dùng RenderTexture có Start và màn 1/5 ở bốn cỡ K10, giữ 800×450, UI chặn rồi thả click, resize khi xe đang đi. Kiểm giới hạn HUD, tâm xe, 7 anchor, vạch và vật liệu | Xem lại ảnh V và Game View thật cho độ rõ chữ, màu, viền, che khuất. Không suy kết quả bằng tay từ RenderTexture |
| K11 | Chuẩn bị đối chiếu XML theo fullname, bộ tham số, số lượng từng phương thức, trùng tên, lỗi, skip và inconclusive | 06 chạy trọn hai bộ trên cùng SHA khi 00 giao Q2. So XML, log, mã thoát, ảnh và các ca bổ sung. Giải trình mọi chênh lệch |

### Kiểm chứng ngoài Unity và cách lấy bằng chứng

- Dùng `NetCoreRuntime/dotnet.exe DotNetSdkRoslyn/csc.dll -noconfig @<assembly>.rsp` của 6000.3.10f1, tham chiếu Unity và package sẵn có. Biên dịch lại Domain, Data, Solver, EditMode.Integration và PlayMode từ nguồn, năm mã thoát 0. Reflection không kiểm được các field/property của F ở bước biên dịch.
- Kiểm nhẹ bằng PowerShell nạp DLL thuần. Tám chuỗi khớp 99 tập ID và 5 Win / 3 Lose, tổng cạnh từng chuỗi theo thứ tự bảng L02 là 36, 55, 105, 53, 182, 96, 226, 99. Hai fixture 12 xe qua LevelValidator. Sau A–G bãi là `[21,76,43,65]`, thêm H còn `[43,65]`. Biến thể hẹp có đường A/B dài 36/14 cạnh. Đây là kiểm tra dữ liệu và luật, chưa đo chuyển động.
- Tại worktree QA, `Builds/Upgrade01/Q1/` giữ compile.txt, Inventory.txt, v1.txt, RouteCheck.txt, fixtures.txt và Check-K11.ps1. Kiểm tra âm bằng XML lịch sử phát hiện đúng thiếu 50 và 15 ca so với danh sách dự kiến. Khi có XML mới chạy `Check-K11.ps1 -Candidate <thư mục chứa EditMode.xml và PlayMode.xml>`. Đây là công cụ cục bộ ngoài repo.
- Q2 dùng Unity `-batchmode -projectPath <bản sao ứng viên> -runTests -testPlatform <EditMode hoặc PlayMode> -testResults <xml> -logFile <log>` tuần tự, giữ đồ họa cho Play Mode. Đặt `CARMATCH_QA_EVIDENCE` tới thư mục bằng chứng mới ngoài Assets. Tên PNG có UTC, frame, phiên, seq và mốc thao tác. `GameplayObservations.cs` lấy mẫu ở cuối render camera, ghi motion.tsv cho ca theo dõi với thời gian mô phỏng và thời gian thực, seq đã nhận/đã diễn, stage, ID, XZ, đích 0–6, chuyển động, chờ, đỗ, số lần ghép.
- Theo P/QA.md và F/QA.md, đo bận bằng PendingCount, seq và presentedSeq. ReservedIndex có thể thuộc nhóm kế, còn Bay.reservations chỉ là nhóm hiện hành. Không dựa vào tên Resolving. Thiếu điểm quan sát trên P riêng lẻ phải chờ F. Test cờ và số liệu vị trí bổ trợ nhau.
- Giới hạn của phép đo tự động gồm ngưỡng phát hiện tâm xe sát nhau dưới 0,5 ô khi nội suy giữa hai frame, bước nhảy trên 1,01 ô/frame, tâm vào ô tường và timeout chờ hội tụ. Không chứng minh mọi va chạm mesh hoặc mọi lịch bấm. Chưa đo đúng biên 120 ms trên thiết bị thật, chuột do hệ điều hành tổng hợp từ touch, focus thật, ảnh hay FPS thực tế. Không có build Web ở Q1.

## U2-Q0 · Kế hoạch kiểm thử Upgrade 02

**Ma trận lập ở U2-Q0, cập nhật kết quả Editor tại U2-Q.** Căn cứ [kế hoạch II–III](CARMATCH_UPGRADE_02.md), [API v1.2](API_CONTRACT.md), [phân công](UPGRADE_02_STATUS.md) và [các chuỗi cũ](LEVEL_RESULTS.md). Gốc sau U2-00 là `989c10d80e4a60421c469b01d46d3d2c8ce0ea68`, nhánh `upgrade/02-q0`. Các kết quả phía trên thuộc đợt trước.

### U2-Q · Kết quả Editor ngày 16/12/2026 (GMT+7)

06 chạy tại `upgrade/02-q`, SHA `fabff2972ce8a3165bae25e278b90b01e81fde70`, sau tích hợp H, V, T và R. **Đạt phần Editor.** Chưa ghi nhận P0/P1 mới trên Editor. P1 đổi tab vẫn mở. Các cột thao tác và kỳ vọng là kế hoạch Q0. Cột kết quả chỉ ghi phạm vi có bằng chứng. G11, G12 và mọi phần Web đều **NOT RUN** trong U2-Q.

- Bằng chứng QA cục bộ ngoài Git tại `E:/VNGGAME/CarMatch-QA/Builds/Upgrade02/Q-fabff29/`. Xem `U2-Q.md`, `Evidence.csv`, `Archive.csv` và `Source.csv`. Đối chiếu 349 blob Git và hash bản sao archive trước mỗi bộ. Unity 6000.3.10f1 batch, Windows 11, Ryzen 7 5800HS, RTX 3060 Laptop, D3D11. QA dùng input ảo trên Gameplay.unity và bộ nhớ riêng qua SetProgressStorage.
- `Run/EditMode.xml` đạt 290/290. PlayMode PID 53012 gián đoạn trước XML, chỉ giữ log và ảnh. Xác nhận tiến trình đã thoát, nạp lại archive và chạy toàn bộ. `PlayRetry/PlayMode.xml` đạt 34/34. Hai lượt đủ có log cùng tên, mã thoát 0, không lỗi, bỏ qua hay inconclusive. So fullname kể cả tham số với `Builds/Upgrade01/Q2-225c19b/`, thêm 67 EM và 13 PM, không mất tên. Xem `*-cases.csv`, `*-changes.csv`. Không tính probe và lượt của các nhóm khác vào tổng.
- `PlayRetry/Images/` có 199 PNG theo UTC và 13 motion.tsv. `Pictures.csv`, `Motion.csv`, `Clicks.csv` ghi 43.680 dòng quan sát xe trên 3.858 khung tính theo ca và các lần nhấn. Giữ cooldown 120 ms và khoảng nhấn nhanh 150–200 ms đo theo input. `Routes.csv` trích riêng P04 từ XML, khớp ID, kết quả, đỉnh, xe còn và bãi của tám chuỗi trong LEVEL_RESULTS.
- Đối chiếu 03 tại `CarMatch-Presentation/Builds/Upgrade02/T/Run2/`. Không tái hiện lỗi thiếu CanvasRenderer trên Lock sau sửa HudIcon. `T-Search.txt` là stack lập chỉ mục UnityEditor.Search.SearchDatabase của 03, không có frame game. `T-emit.txt` ghi 0/17.342 mẫu vừa phát khói vừa chờ hoặc đỗ. Đây là số liệu trước tích hợp R. Cảnh báo dịch vụ cấp phép không ngăn hoàn tất QA. Các cảnh báo đọc, ghi và thiếu schemaVersion đến từ fixture chủ động.
- Đối chiếu 05 tại `CarMatch-Solver/Builds/Upgrade02/DVerify/` và `RVerify/Run1/`, `RVerify/Reload/`. `Replay.csv` so Full69.json với Release.csv và năm hash JSON. `Demo.csv` kiểm số lần ghi và cặp dữ liệu. QA không thao tác trực tiếp cửa sổ Dashboard, không xác nhận mọi biến thể hồ sơ thật hay clip liên tục.
- G10 chạy riêng sau hai suite. `G10/G10.xml`, `G10/Environment.txt`, `G10/probe.diff`, `G10/Deltas.csv` và ảnh r1/r2. So với `G10-d908345/Run1/` cùng máy, thiết lập và probe, chỉ đổi cách vào màn và cô lập lưu. Màn 5 đứng yên, 24 xe, hai lượt xuôi/ngược, mỗi cỡ mỗi lượt bỏ 90 khung rồi đo 180. Trung vị và p95 theo ms cho 360 mẫu/cỡ như sau.

| Cỡ RenderTexture | Trung vị trước → sau | p95 trước → sau |
|---|---:|---:|
| 640×308 | 4,086 → 3,563 | 7,898 → 7,388 |
| 640×360 | 3,630 → 3,374 | 6,173 → 7,158 |
| 1280×720 | 4,120 → 3,222 | 8,068 → 6,697 |
| 360×640 | 4,679 → 2,665 | 7,571 → 5,616 |

Theo dõi p95 ở 640×360 tăng 15,96%. Không khoảng nào trong 1.440 mẫu mới vượt 16,67 ms. Cấp phát trung bình khoảng 8.628 byte/khung gồm Editor và runner. Chưa đo tải dài, nhiều lần Restart hay hiệu năng Web. Ảnh G10 ghi 5/5, đọc được chữ có dấu, năm màu và bảy vạch, HUD không che sân. P05 dùng màn 5 đơn lẻ nên hiện 1/1. Đèn và khói nhỏ ở 640×308. Kiểm lại trên Web và thiết bị thật.

### Phạm vi, mốc so sánh và cách ghi

- U2 là task, G là ca nghiệm thu mới, K là ca hồi quy [Upgrade 01](CARMATCH_UPGRADE_01.md), P01–P05 là test tích hợp cũ. P1 ở đây là mức lỗi. 06 chịu trách nhiệm đối chiếu từng hàng. Cột “Phối hợp” chỉ nhóm sở hữu chức năng. 02 phụ trách luật và điểm, 03 giao diện và input, 04 cấu hình sao, 05 Solver, 07 hình ảnh, 01 gói Web. 00 duyệt SHA và tích hợp.
- **U2-Q0** chỉ kiểm kê tĩnh. Đợi U2-H tích hợp trước khi điều chỉnh test vào màn. **U2-Q** cần Q0, R và F đã tích hợp. Trên một SHA, chạy Unity 6000.3.10f1 với `-batchmode -projectPath <bản sao QA> -runTests -testPlatform <EditMode|PlayMode> -testResults <xml> -logFile <log>`, lần lượt EditMode rồi PlayMode. Đặt `CARMATCH_QA_EVIDENCE` vào thư mục riêng của lượt chạy. Chỉ một lượt Unity nặng tại một thời điểm. Đối chiếu thêm Game View và thao tác Editor.
- **U2-W** cần Q đạt, F đã kiểm tra sơ bộ và 00 duyệt SHA. 01 build một gói, 01 và 06 chạy độc lập, ưu tiên G11 trước G12. Chưa có gói hoặc thiếu quyền điều khiển thì ghi phần bị chặn, giữ các ô chưa thử ở NOT RUN. Không dùng kiểm tra Node, ảnh cũ hoặc kết quả 01 để đóng P1.
- Lưu ngoài Git tại `Builds/Upgrade02/<SHA>/<người chạy>/<môi trường>/<lượt>/`. Gắn mỗi kết luận với SHA nguồn, SHA-256 gói nếu có, UTC và múi giờ, phiên bản công cụ, OS/GPU, kích thước canvas, DPR, zoom, thiết bị, nguồn input, người thực hiện, log và ảnh gốc. Đối chiếu hash ảnh với log cùng lượt. Tách bằng chứng QA trực tiếp, QA đọc lại và nhóm khác thực hiện. Không gộp lượt module vào tổng tích hợp.

| Phiếu thực thi (nhân bản cho từng biến thể) | Người, ngày giờ, môi trường, SHA/build | Dữ liệu đầu, bước, kỳ vọng | Thực tế, thời điểm, bằng chứng | Kết quả, mức lỗi, nhóm xử lý |
|---|---|---|---|---|
| ID G/K, nhánh, số lần | Chờ chạy | Theo hàng tương ứng bên dưới | Chưa có | NOT RUN |

Khi sai, lưu bước tái hiện tối thiểu, tần suất, trạng thái trước/sau, điều kiện khôi phục và SHA cần kiểm lại. Ưu tiên P0 nếu mất dữ liệu thật, không khởi động hoặc không thể hoàn thành luồng chính. P1 cho tự chọn, mất lệnh đầu, sai luật, sai điểm, demo ghi tiến độ hoặc callback cũ tác động phiên mới. P2 cho lỗi trình bày cục bộ không cản thao tác. Báo nhóm sở hữu và 00. Không tự miễn trừ. Ca nhiều biến thể phải ghi từng kết quả và phần thiếu.

### Bảo toàn danh mục trước khi đổi Sảnh

Đã so Git tree của Assets, Packages và ProjectSettings với `225c19b1d5443c938ec8c3510235d61e5c53ce7f`. Cả ba trùng. Đọc XML lịch sử trong `Builds/Upgrade01/Q2-225c19b/`, kiểm tên đầy đủ kể cả tham số và so số thuộc tính Test, TestCase, UnityTest theo namespace, lớp và phương thức trong nguồn tại gốc. Không lệch số ca theo phương thức. Cột cuối ghi kết quả Test Runner trên ứng viên U2-Q, gồm cả ca bổ sung.

| Bộ | Danh mục giữ lại | Số ca lịch sử | Đợt này |
|---|---|---:|---|
| EditMode.Data | LevelRepositoryTests 5, LevelValidatorTests 83, ParkingReplayTests 8 | 96 | PASS 98/98 |
| EditMode.Domain | CoreFoundationTests 4, HolderRulesTests 11, MoveResolverTests 22, ParkingTests 17, PathfinderTests 18 | 72 | PASS 96/96 |
| EditMode.Integration | ParkingReplayTests gồm 8 chuỗi, 1 Solver và 1 cặp nhánh lượt 7 | 10 | PASS 11/11 |
| EditMode.Solver | LevelDraftTests 12, LevelPreviewTests 15, PuzzleSolverTests 12, SolverMenuTests 6 | 45 | PASS 85/85 |
| PlayMode.GameplayTests | 6 trong GameplayTests.cs và 15 trong ConcurrentParkingTests.cs, dùng chung GameplayObservations và ResultCounter | 21 | PASS 34/34 |

- Mốc K11 mới là **223 + 21** tên đầy đủ phân biệt hoa thường, bao gồm 173 + 6 cũ. Giữ cả tham số, hành vi và độ chặt từng kiểm tra. So đa tập fullname và số lần theo phương thức. Báo mất, thêm, trùng, đổi tên hoặc đổi tham số cùng ánh xạ và lý do. Tên mới không bù tên mất. Kiểm exit, XML root, từng case, log, không skip, Ignore, Explicit, inconclusive hay lỗi. Không suy đạt từ tổng số.
- Tại QA, `Builds/Upgrade02/Q0-989c10d/` lưu EditMode-baseline.csv, PlayMode-baseline.csv, hai danh sách *-names.txt, Static.txt, Trees.txt, K11-historical.txt, Routes-source.csv và HistoricalInputs.csv. Script cũ `Builds/Upgrade01/Q1/Check-K11.ps1` còn chạy được trên XML lịch sử, không thiếu tên nhưng chỉ lấy 173 + 6 làm mốc fullname và so danh sách phương thức cố định. Khi thêm ca phải đối chiếu thêm mốc mới, tách ca bổ sung và giữ nguyên script cũ.
- Sau H, rà UnitySetUp của GameplayTests, K09_UnloadCancelsAndReturnsToStart, Retry sau LoadError, CheckFresh, P05 và LoadFixture. Đổi kỳ vọng nhả Chơi vào thẳng Playing sang kiểm Sảnh rồi chọn thẻ thật bằng UI. Giữ thử giữ/hủy, không xuyên, chỉ một phiên gameplay sau khi chọn, không tăng seq do UI. Dùng tiến độ QA riêng để mở màn cần thử. Test khóa/mở phải đi đúng luồng. Không ép field để vượt khóa. Rà phép đo thân xe đứng yên vì có rung phần con, vẫn kiểm root, collider và kết thúc lắc. Chưa sửa test ở Q0.

### Dữ liệu và quan sát dùng chung

- **Danh mục thật** chỉ đọc 5 tệp level_01–05 trong `Assets/_Game/Resources/Levels`. So SHA-256 trước/sau với nguồn, danh mục và dữ liệu runtime. Tệp sao `Resources/Scoring/Stars.json` phiên bản 1 có đúng năm ID theo D2, tách khỏi Levels. Đối chiếu ID, không dùng chỉ số mảng thay ID.
- **Màn 6** dùng lại U17_P04_SixthLevelInMemoryOnly. Sao chép văn bản 5 màn vào dictionary mới, thêm khóa nguồn `00_qa`, id `qa_six`, order 6, lưới 3×3, cửa (1,0), capacity 7, ba xe Green 42,7,81 ở (0,2),(1,2),(2,2). Gọi LevelRepository.LoadFromJson trong test, chuyển danh mục tới phiên QA và Dashboard thử qua điểm nạp đã xác minh. Không thêm file vào Assets. Một biến thể đổi order 6 thành 10 để thử khoảng trống. Nếu công cụ chưa nhận danh mục ngoài, báo thiếu điểm nạp cho 05 và ghi BLOCKED riêng. LoadAll vẫn trả 5.
- **Mẫu lỗi và chuyển động** giữ `qa_broken` với JSON {}, `isolated` là deadlock hợp lệ bị tường ngang cách cửa, `qa_long` và NarrowBoard của K06–09 trong mã test. ID 0 là hợp lệ. Bản nháp CSV hoặc JSON tạm chỉ nằm ngoài Assets. EditMode.Integration giới hạn Editor, PlayMode dùng TestAssemblies và các tệp hiện có bọc UNITY_EDITOR. Phải kiểm tra rò rỉ ở gói cuối.
- **Lưu trữ** dùng tài khoản/môi trường QA cô lập hoặc kho lưu thay thế chỉ trong test. Bản sao project vẫn có thể dùng chung PlayerPrefs nếu trùng company/product. Không thử trên tiến độ thật, không DeleteAll. Với Web dùng profile tạm riêng theo người và trình duyệt. Ghi phiên bản, lastWonId và records theo levelId, won, bestStars, bestSteps của `CarMatch.Progress.v1`, trạng thái khóa có tồn tại, dữ liệu thô và hash trước/sau, giữ một khóa đối chứng. Có cả hồ sơ trống, đã thắng một phần và hoàn tất.
- **Trace** ghi thời gian đơn điệu lúc nhấn/nhả/nhận và frame, generation, seq (= S), presentedSeq, PendingCount, MotionStage, MatchCount, ID, ReservedIndex, đường và vị trí root XZ, trạng thái đợi/đỗ, board, bãi trước/sau ghép, lý do từ chối hoặc thua, HUD và số lần ghi. So từng lệnh với MoveResolver, so presentedState ở đúng mốc trình diễn. Ảnh có timestamp trước, trong và sau chuyển pha. Không dùng số khung cố định thay thời điểm input.

### Ma trận G01–G19

EM là EditMode, PM là Play Mode trong Gameplay, ED là thao tác Editor, W là Web chung. Ghi kết quả riêng theo môi trường. Các số trong bảng là kỳ vọng.

| Ca | Nơi thử · phối hợp | Dữ liệu và thao tác | Kỳ vọng và bằng chứng cần thu | Kết quả U2-Q |
|---|---|---|---|---|
| G01 | PM/W · 03 | Hồ sơ trống, giữ rồi hủy Chơi, nhả hợp lệ, bấm khóa thật và thẻ tương lai, chọn màn 1 | Sảnh mở một lần, 0/5 và 0/15, chỉ màn 1 mở. Thẻ khóa nêu điều kiện, thẻ sắp ra mắt không tải. Không xuyên, ảnh Sảnh và trace S=0 | PASS PM · G01 khóa và thẻ 6 không mở, 0/5 và 0/15, không nhân đôi đăng ký. W NOT RUN |
| G02 | PM · 03/07 | Màn 2 nhận 0,3. Bấm 7 bị chặn nhiều lần rồi chọn 5 mở 7. So GetLegalMoves, quay cận đèn và thân | Trước mở chỉ lắc khi chạm, không đèn, S=2. Sau mở hai đèn sáng, rung nhẹ lệch pha, root và hitbox cố định. Nhận 7 tắt rung và đèn. Không nhấp nháy mỗi cooldown, không dò đường mỗi frame | PASS PM · P02 chặn 7, nhận 5 rồi 7 sáng đèn và chọn được. Chưa đo riêng độ lệch pha rung |
| G03 | PM/W · 02/03/07 | Màn 1 bấm 0,3,1 cách 150–200 ms, xen lần trùng và bị từ chối. Lặp K07–08 để bắt dừng chờ và góc cua | Đỏ, đỏ, xanh đúng [0,1,3], S=3. Đổi đích không tăng S. Ảnh và trace neo Exhaust đúng đuôi, chỉ phát khói khi root tiến tới bãi, tắt khi đợi, đỗ, dịch, ghép, dồn | PASS PM · 0,3,1 cách 161,32 và 161,98 ms. Bãi [0,1,3], nhấn trùng vẫn 3 bước. W NOT RUN |
| G04 | EM/PM/W · 02/03 | Màn 3 chạy hai phiên với 0,1,2,3,4,5 rồi 8 hoặc 7 | Cả hai S=7. ID 8 ghép trước xét thua, còn [1,4,2,3], tiếp tục. ID 7 thua HolderFull, 0 sao lượt này. Trace K04 | PASS EM/PM · ID 8 tiếp tục, ID 7 thua khi còn 5 xe. W NOT RUN |
| G05 | PM · 03 | Thắng màn 1 hai lần, lần sau xen input bị từ chối. Thử callback lặp và sai phiên, thêm mẫu bị chặn mô tả dưới bảng | Mỗi lần thắng S=6, 3 sao. Một lần chốt mỗi phiên, Sảnh 1/5 và 3/15, chỉ mở thêm màn 2. Đếm lần ghi và callback, ảnh kết quả | PASS PM · Thắng thật hai lần, 6 bước và 3 sao mỗi lần. Chặn xe bằng fixture RAM riêng, callback lặp không ghi thêm |
| G06 | PM · 03 | Bấm Sảnh khi chạy, chờ, đổi đích, ghép, dồn. Mỗi pha thử cả hủy và xác nhận, vào lại ngay. Thử lúc logic đã thắng | Modal chặn nền, tạm dừng đúng khung. Hủy giữ phiên, S và hàng đợi. Xác nhận đổi phiên trước dọn, không vết khói, chỗ giữ hay callback muộn, S mới 0. Đã chốt thắng ưu tiên kết quả, không mất bản ghi | PASS PM · Bảy G06 gồm cả dịch và lắc. Tạm dừng, tiếp tục, thoát và vào lại sạch. Không đếm từng hạt sau hủy |
| G07 | PM/W · 03 | Thắng lần lượt, thử Tiếp tục sau mỗi màn, qua 5 rồi tải lại cùng origin/profile. Chơi lại màn 3 và thua. Thử bản ghi hỏng, sai version và lỗi lưu cô lập | Mở theo thứ tự thật, 5/5 và 15/15, cuối không có Next, về Sảnh được. Khi đủ màn, Chơi lại chọn lastWonId hợp lệ hoặc màn cuối. Không hạ kỷ lục, không mở thẻ tương lai. Lỗi lưu có báo, chơi tiếp trong RAM, không hại khóa khác. So dữ liệu và ảnh trước/sau reload | PASS PM trong RAM · 15/15, giữ kỷ lục, thử đọc lỗi và từ chối ghi. Reload trình duyệt NOT RUN |
| G08 | EM/PM/ED · 03/04/05 | Nạp bộ sáu RAM, vượt 5 màn, chọn 6, bấm 42, Restart rồi 42,7,81 | Thẻ thật thay thẻ chờ, mở sau 5. Tổng từ 0/6 và 0/18 tới 6/6 và 18/18, ID lạ dùng (0,1). Sau thử danh mục thật vẫn 5. So hash và G12 | PASS EM/PM · Thắng qa_six bằng 42,7,81. Đối chiếu 05 trên bộ sáu riêng. Kiểm gói W NOT RUN |
| G09 | EM/PM · 02/03/05 | Chạy K01–11, Solver và 8 chuỗi, so mốc XML, thử deadlock, đường chung, hàng đợi và hủy | Đủ danh mục, đúng 69 lượt Solver và 99 lượt P04 ở hai bộ riêng. Giữ ngưỡng 120 ms, giải trình mọi lệch bằng XML, trace | PASS EM/PM · Không mất test cũ. Năm Win 69 lệnh, P04 khớp đủ 99 |
| G10 | PM/ED/W · 03/07 | Sảnh và màn 5 tại 640×308, 640×360, 1280×720, 360×640. Cuộn, resize giữa lượt và fullscreen. So K10 | Chữ, khóa, 5 màu, đèn, khói và 7 vạch rõ. HUD không che xe. Thu ảnh và số đo hiệu năng cùng điều kiện | PASS Editor · Đo bốn cỡ màn 5, đối chiếu ảnh cuộn của 03. Fullscreen và W NOT RUN |
| G11 | W · 01/03 | Chạy quy trình P1 bên dưới trước các ca dài. Tách chuột và cảm ứng | Đúng từng kết quả A/B, không mất lần nhấn mới. Lưu DOM cả hai tab và ảnh, ghi thiết bị riêng | NOT RUN Web · P1 mở. 03 mới thử trace JS và DOM |
| G12 | W · 01/03/05 | Cùng gói, Chrome và Edge, trực tiếp và iframe. Chơi 5 màn, thua 3, Retry, Next, Chơi lại, lưu, reload, resize, fullscreen và thoát | 69 lượt thắng + 7 lượt thua mỗi đường đủ, kết quả cuối đúng một lần. Lưu đúng theo origin. Kiểm gói, mạng và log theo mục Web | NOT RUN · Chờ giao U2-W trên gói chung |
| G13 | ED · 05 | Thử ba menu cũ và Dashboard trên 5 rồi 6 màn, ID 0 và ID thưa. Validate All, Solve All, Solve Selected, mở dòng, Copy Solution, Export CSV | Đếm động, chuỗi đúng thứ tự, số xe, trạng thái, lượt, đỉnh quan sát, M và căn cứ, replay, số state và thời gian khớp log. CSV UTF-8 ngoài Assets có đơn vị, escape dấu phẩy và ngoặc kép đúng. Vẽ lại không chạy DFS. JSON không đổi | PASS đối chiếu 05 · Dashboard 5 và 6 màn, CSV, chuỗi trước clipboard. Chưa kiểm clipboard hệ điều hành |
| G14 | EM/ED · 05 | Thử isolated, qa_broken, giới hạn cực thấp trên màn cần nhiều bước, hủy giữa batch, chạy lại. Đổi bản nháp, ID, hash, luật hoặc tạo replay lệch | Phân biệt Unsolvable đã duyệt hết, lỗi dữ liệu, LimitReached chưa kết luận, hủy và lỗi replay. Tiếp tục dòng độc lập khi có thể, không giữ kết quả sai nguồn. Không chứng nhận M hay cho replay bản cũ. Lưu log và ảnh nút | PASS EM và đối chiếu 05 · LimitReached, hủy, retry, lỗi dữ liệu, vô nghiệm và chặn kết quả cũ |
| G15 | ED/PM · 03/05 | Replay Solution cả 5 màn. Thử Play, Pause giữa bước và sau bước 6 màn 3, Next Step, Restart Replay, Stop, 0.5×/1×/2× | Tô sáng ID kế. Pause giữ khung. Next chỉ hoàn tất bước dở hoặc đúng một bước mới rồi dừng khi ổn định. Lượt 7 ID 8 còn 4 xe ở bãi. Restart về 0, không bỏ bước, đủ chuỗi mới Win. Lưu clip và trace từng bước | PASS đối chiếu 05 · 69 bước, 5 Win. Pause, SingleStep ID 8, còn 4 xe ở bãi, Restart, Stop và ba tốc độ |
| G16 | ED/PM/W · 03/05 | Thử demo với hồ sơ trống và có kỷ lục, chọn tay, đóng giữa bước, Stop, thoát Play Mode, reload mã, ID sai, callback cũ, mở lại | Không ghi tiến độ, sửa scene hoặc để callback cũ. Lỗi nêu màn, vị trí bước, ID và lý do. Xem quy trình cô lập bên dưới và loại công cụ khỏi Web ở G12 | PASS Editor theo 05 · 12 cặp trước/sau trùng hash, ghi 0 lần. Có ID sai, phiên cũ và reload mã. Loại demo khỏi W NOT RUN |
| G17 | EM · 02/04 | Thử StarScoring.Calculate với mẫu biên D2, số âm, đảo hoặc trùng ngưỡng, Win với S nhỏ hơn M. Đối chiếu tệp sao và cấu hình lỗi | Điểm 3/2/1 đúng hai biên đóng, 0 nếu thua. Tham số sai ném ArgumentException hoặc lớp con. Cấu hình sai bị chặn. Lưu bộ tham số, kết quả và exception | PASS EM · 22 ca G17 về biên điểm và tham số sai. Mức 1–2 sao chỉ dùng dữ liệu giả lập |
| G18 | EM/PM · 02/03 | So hai mẫu thắng S=M=12 có đỉnh giả định 3 và 5. Thua, Retry, thoát, vào lại từ Sảnh, thử lưu kết quả kém hơn bằng dữ liệu thử | Hai mẫu đều 3 sao. Đỉnh không tham gia công thức. Không cộng bước cũ hoặc hạ kỷ lục. Phiên mới S=0, bỏ lượt không có sao | PASS EM/PM · Hai đỉnh giả lập 3 và 5 cùng 3 sao. Thua, Retry và thoát không cộng bước cũ |
| G19 | EM/PM/ED · 02/03/05 | Với từng lời giải thật, phát theo ID, đối chiếu từng lần nhận ở phiên chơi và phiên demo, kể cả lệnh cuối | Mỗi lệnh lấy đúng một xe. Tổng 69, S từng màn 6/9/12/18/24. Thắng thật mỗi màn 3 sao, demo chỉ báo kết quả kiểm tra. So bước, HUD, trace và lưu | PASS PM và đối chiếu 05 · S = 6/9/12/18/24, 3 sao mỗi màn. Demo tách khỏi lưu |

**G05 có giới hạn dữ liệu.** Trong level_01 thật, cả sáu xe nằm ở x=1 hoặc 3 sát cột x=2 thông đến cửa (2,0). Việc lấy xe chỉ mở thêm đường. Không thể tạo Blocked theo BFS trên màn này. Ghi riêng phần bất khả thi, không đồng nhất Blocked với nhấn trùng. Chạy hai lượt thắng thật 0,1,2,3,4,5 và kiểm callback lặp. Để thử chính xác tình huống sáu xe có chặn, dùng bản sao RAM riêng ID thử có thêm tường (0,3), (1,4), (2,3) quanh xe 2. Xác minh bằng GetLegalMoves trước, bấm 2 khi 1 còn chắn, sau đó thắng bằng sáu ID trên. Đối chứng thêm G02 trên màn 2 thật. Báo ba nguồn kết quả riêng cho 00.

**Điểm và lưu.** Dùng `StarScoring.Calculate(status, S, M, a, b)`. Với Win và d = S − M, thử d tại 0, a, a+1, b, b+1. Hai đầu 0 và a cho 3 sao, a+1 và b cho 2 sao, b+1 cho 1 sao. Kiểm thêm a âm, b âm, a=b, a>b và S<M. Chặn lưu khi S khác N dù hàm thuần có thể tính điểm. Kiểm trao sao tại logic Win, ghi một lần theo phiên, chờ hết trình diễn mới hiện bảng. Thua, bỏ lượt và replay không được ghi thắng.

| ID | N và M kỳ vọng nếu replay Win | a,b | S mẫu cho 3 sao | S mẫu cho 2 sao | S mẫu cho 1 sao |
|---|---:|---|---|---|---|
| level_01 | 6 | 0,1 | 6 | 7 | 8 |
| level_02 | 9 | 0,1 | 9 | 10 | 11 |
| level_03 | 12 | 0,2 | 12 | 13,14 | 15 |
| level_04 | 18 | 1,3 | 18,19 | 20,21 | 22 |
| level_05 | 24 | 2,4 | 24,26 | 27,28 | 29 |

Mỗi lệnh nhận lấy đúng một xe khỏi sân, không sinh hoặc trả lại xe. Chỉ khi replay thắng và S=N mới chứng nhận M=N. **Mọi lượt thắng thật hiện nay đều 3 sao.** S>N trong bảng chỉ là tham số giả lập. DFS tìm lời giải đầu tiên, không chứng minh tối ưu đỉnh bãi.

**Cô lập Visual Replay.** Giữ một scene thử với thay đổi chưa lưu. Chụp scene đang mở, dirty flag, hash file, phiên chơi, tiến độ và khóa đối chứng trước, trong, sau demo và sau mở lại. Kiểm cả khi chưa có khóa tiến độ và khi hồ sơ có kỷ lục thấp hơn. Theo dõi số lần gọi lưu bằng bộ đếm của kho QA hoặc breakpoint tại điểm ghi, yêu cầu **0** kể cả khi thắng, callback lặp và hủy giữa bước. Dữ liệu cuối bằng nhau chưa chứng minh không từng ghi. Nếu thiếu quan sát số lần ghi, để phần đó chưa xác minh.

- Kiểm levelId, SHA-256 nội dung, phiên bản `carmatch-v1` và replay logic thắng trước khi cho phát. Qua reflection Editor trên GameController, quan sát BeginDemo, HighlightDemo (−1 để bỏ), TryDemoMove theo ID, SetDemoPlayback và EndDemo. Chỉ gửi khi DemoReady, tăng DemoStep khi nhận, so DemoState với từng state đã replay, dùng DemoSettled kể cả ở cuối. Theo dõi DemoSession khi khởi động lại. Chặn chọn tay, không thay tốc độ toàn game, không dừng phiên Play Mode do người dùng mở.
- Dùng riêng chuỗi minh họa màn 3 `0 1 2 3 4 5 8 6 7 9 10 11` sau khi xác minh logic. Chuỗi P04 có đuôi `8 7 11 9 6 10`, giữ cả hai. Không đổi thứ tự DFS. Lưu clip từ Dashboard tới Win, so lại hồ sơ, scene, input, callback, khói và hiệu ứng khi mở lại.

### Ma trận hồi quy K01–K11

| Ca | Nơi thử · liên kết | Cách tái hiện và tiêu chí giữ lại | Kết quả U2-Q |
|---|---|---|---|
| K01 | EM/ED · G09,13 | 5 màn và mẫu 5×5, 6×6, 7×7, 8×8, 9×9, 11×9. Kiểm kích thước hiển thị lẻ, bù hai hàng, bảy đích y=0, làn y=1 không spawn. Preview, lưu nạp bản nháp E01 không bù lặp | PASS EM · Kiểm lưới, làn, đích và round-trip bằng test Editor |
| K02 | EM · G02,09 | So tập GetLegalMoves trước từng nước và khoảng cách đường theo ParkingReplayTests. BFS bốn hướng không xuyên tường hoặc xe, không mở lối tắt. Đường trình diễn từ state trước đi qua cửa hợp lệ và làn đến đúng slot | PASS EM · ParkingReplayTests đối chiếu nước hợp lệ và đường tới bảy đích trên tám chuỗi |
| K03 | EM · G08,09,19 | Validate/Solve 5 màn và replay 8 chuỗi bảng dưới. So ID, số xe, đỉnh, lý do thua, cạnh và bãi. Thử bộ sáu trong bộ nhớ. Giữ riêng Solver và P04 | PASS EM/PM · Xem Routes.csv và Replay.csv. Chuỗi Solver và P04 có thể khác thứ tự |
| K04 | EM/PM · G04 | Từ cùng sáu lệnh, 8 tạo [0,5,8] rồi Playing, thử tiếp 7 trước khi trình diễn xong. Nhánh 7 thua với 5 xe còn trên sân, thử lệnh 8 bị từ chối, không tăng S | PASS EM/PM · Sau 8 còn [1,4,2,3], nhận 7 trước khi diễn xong. Nhánh thua chặn lệnh sau |
| K05 | PM · G01,05,07 | Start → Chơi → Sảnh → thẻ 1. Thử LoadError và Thử lại, isolated thua Deadlock ngay khi nạp và sau Retry. P04 đủ 8 kết quả, chỉ Next khi thắng còn màn, hoàn thành 5 đúng một lần, Retry ở 5 | PASS PM · Qua Sảnh, thử lỗi tải, deadlock, Retry, Next và hoàn thành đúng một lần |
| K06 | PM · G03,09,11 | qa_long, click đúp, cùng frame, hai ngón, giữ, click xe chạy và UI. Một nhấn mới/frame, thử dưới 120 ms, đúng 120 ms nếu đo được và 150–200 ms khác frame. Không phát lại lệnh bị từ chối. A/B giữ hai ô, cùng tiến qua các khoảng đo XZ trước khi A đỗ | PASS PM · Dưới 120 ms bị từ chối. A/B cách 166,37 ms, cùng tiến 140 khung. Chưa đo đúng điểm 120,000 ms |
| K07 | PM · G03,09 | Lặp bảng A–G của UPG-Q0 ở trên với B đang chạy và B đã đỗ. A C B, sau E ghép A/C/E đúng một lần. F khi E chạy, lúc dồn và sau dồn. Sau F là [21,43,65], sau G xanh là [21,76,43,65]. Không trùng ID hay đích cùng nhóm | PASS PM · B đang chạy và đã đỗ, F vào nhóm kế, G cạnh B, cuối [21,76,43,65] |
| K08 | PM · G03,04,09 | NarrowBoard, chung nút/cạnh, xe sau đường ngắn, màn 2 mở 7, bãi sắp đầy, nhận ngay khi dồn. Thử 7 lệnh chưa trình diễn rồi H thứ 8. Không vượt ở cổ chai, xuyên, kẹt hoặc nhận H trễ. Thử lại bằng lần nhấn mới khi đủ điều kiện. So với chuỗi chậm | PASS PM · Tối đa 7 lệnh chờ, chặn lệnh 8. Khoảng cách nhỏ nhất ghi được 1,000 đơn vị |
| K09 | PM · G06,09 | Restart khi chạy, chờ, đổi đích, dịch, ghép, dồn và trước bảng kết quả. Thử disable, bật lại, unload. Kiểm generation trước khi dọn, đợi qua thời gian công việc cũ. Không callback, popup, hạt, lệnh hay chỗ giữ sót, không mất kết quả đã chốt | PASS PM · P01/P03, K09 và G06 kiểm hủy, unload, vào lại và callback cũ |
| K10 | PM/ED/W · G10,12 | P05 tại bốn cỡ G10 và 800×450. Kiểm Start, Sảnh, màn 1/5, HUD, 7 vạch, chữ có dấu và vật liệu. UI che thì chặn, bỏ che chọn đúng. Đổi cỡ khi 0 chạy giữ phiên và state, sau đó nhận 1. Tách RenderTexture khỏi Game View và Web thật | PASS RenderTexture · P05 đổi 800×450 khi 0 chạy, nhận 1. Game View thủ công và W NOT RUN |
| K11 | EM/PM · G09 | Lấy XML và log đầy đủ cùng SHA. So 223 + 21 theo quy tắc đầu mục. Lưu danh sách ca mới và mọi chênh lệch có lý do, không chạy chọn lọc để kết luận toàn bộ | PASS · 290 EM và 34 PM, đủ 223 + 21 tên cũ, không skip |

**Mốc P04 và K03.** Đã so tĩnh tám dãy ID trong LEVEL_RESULTS với ParkingReplayTests.cs của Integration và GameplayTests.cs của PlayMode. U2-Q đã phát lại đủ tám chuỗi. Mỗi ô ghi số lệnh / đỉnh sau ghép / tổng cạnh tới đích khi nhận. Năm chuỗi thắng có 69 lệnh, ba chuỗi HolderFull có 30, tổng P04 là 99. Màn 1–2 không có nhánh đầy bãi trong bộ thật. So riêng năm lời giải Solver mới, giữ nguyên giới hạn và báo sai khác.

| Màn | Win | Lose/HolderFull | Xe còn khi thua |
|---|---|---|---|
| 1 | 6 / 2 / 36 | — | — |
| 2 | 9 / 3 / 55 | — | — |
| 3 | 12 / 6 / 105 | 7 / 7 / 53 | 5 |
| 4 | 18 / 6 / 182 | 10 / 7 / 96 | 8 |
| 5 | 24 / 6 / 226 | 13 / 7 / 99 | 11 |

Đo hiệu năng màn 5 trước và sau trên cùng máy, cùng chế độ Editor, thiết lập, camera, kích thước, chuỗi và khoảng lấy mẫu sau làm nóng. Ghi trung vị và p95 thời gian khung hình, GC/frame, material, hạt và đối tượng sau nhiều Restart. Kiểm khói không che màu và số lượng không tăng mãi. Đo riêng Web nếu có dữ liệu cũ tương đương. Không suy hiệu năng từ ảnh, không tự đặt ngưỡng đạt cho số đo chưa chốt.

### G11 · P1 đổi tab trên Chromium, ca chặn nghiệm thu

**Công cụ tại Q0.** Windows có Chrome 159.0.8154.59 và Edge 159.0.4402.55 theo metadata tệp, Node v24.18.0 có WebSocket. Chưa mở trình duyệt. Trong Builds/Upgrade01 của QA còn Q2-225c19b/Focus-replay.cjs và Focus-events.json, W-225c19b/Analyze.mjs, BuildSource.cjs, Inspect.mjs, Pixels.mjs, Timeline.mjs cùng Focus.csv và Timeline.csv. Sáu script Node qua kiểm cú pháp. Focus-replay chỉ mô phỏng listener, thử lọc kéo cũ. Nhóm W đọc gói và bằng chứng có sẵn, dùng mốc hash, đường dẫn và tọa độ cũ. Chưa có bộ lái Chromium độc lập dùng được ngay trong các script QA đã rà. Không lấy hash cả ảnh cũ làm chuẩn vì HUD và xe nay có thể chuyển động.

1. **Trước Web**, đối chiếu U2-F với trace cũ, mô phỏng mất mouseup, blur canvas/window, visibilitychange, trở lại rồi nhấn ngay, di chuột buttons=0 và kéo buttons=1. Kiểm cả dọn listener, chuột, touch và UI. Chỉ đủ kiểm tra sơ bộ. Ở U2-W, 06 tự thực hiện lượt riêng bằng Chrome và Edge cài sẵn qua CDP cục bộ trong profile QA tạm hoặc bằng tay. Dùng phiên QA tách khỏi 01, tuần tự để không tranh focus. Không gọi hàm gameplay, chỉnh trang hay can thiệp guard. Giữ cùng URL gói và cùng SHA-256 với 01, ghi phiên bản trình duyệt thực lúc chạy.
2. **Mỗi biến thể nạp mới** ở màn 1 sau Sảnh, kiểm 6 xe, bảy ô trống, Bước 0. Dùng cửa sổ 500×800 nếu phù hợp, đo lại canvas và tâm xe 0 bằng ảnh. (187,429) là mốc cũ, không dùng nếu lệch. Nhấn trái tại (8,8) đã xác nhận là nền trống, giữ khoảng 350 ms, qua tab phụ, xác nhận game hidden/blur và tab phụ focus, nhả ở tab phụ. Kiểm pointerup/mouseup ở tab phụ khi game ẩn. Trở lại, đợi khoảng 600 ms và thử thêm nhánh thao tác ngay.
3. **A — chỉ rê thẳng** tới xe 0, không bấm. Bắt ảnh trước, lúc di chuyển và sau khi đủ thời gian xe có thể đỗ. Không có down mới, không được nhích xe ra đường, sáng vạch giữ, tăng bước hay đổi bãi. Còn 6 xe, 0 chỗ giữ/đỗ, S=0. Nếu đã tự chạy, giữ bằng chứng FAIL, không dùng lượt này thay cho B.
4. **B — đi qua nền rồi bấm**. Sau nhả ngoài ở phiên khác, rê qua nhiều điểm nền cách khoảng 70 ms rồi tới xe, kiểm vẫn 6/0/0. Nhấn trái mới và nhả một lần. Phải còn 5 xe, đúng một chỗ giữ rồi một xe đỏ ở ô đầu, S=1. Thử riêng Chơi lại và Sảnh làm thao tác mới đầu tiên sau trở lại. Mỗi nút nhận ngay một lần, Restart về 6/0/0, Sảnh mở xác nhận đúng một lần, không bấm xuyên.
5. **Đối chứng** giữ trái khi quay về, kéo đến xe rồi nhả trên xe, sau đó bấm mới. Thử nhả trong game trước khi đi, kéo không blur, đổi tab không nhấn, mất sự kiện nhả, bấm nhanh hợp lệ và thao tác chạm. Không chọn do kéo, không nuốt bấm đầu, không nhân đôi lệnh. Tách touch giả lập với thiết bị thật.
6. **Bằng chứng độc lập** lưu hành động, DOM hai tab và ảnh timestamp theo từng ca. Ghép theo UTC epoch, kiểm thứ tự bằng thời gian đơn điệu từng tab, ghi target, tọa độ, pointerId/type, button, buttons, which, down/up/click, blur/focus, visibility, isTrusted và HUD. CDP có thể tách trạng thái nút theo session. isTrusted không chứng minh chuột vật lý. Nếu thiếu dấu nhả hoặc sai focus, tách lỗi công cụ, giữ log và làm lại phiên sạch. Khi DOM đúng nhưng game sai, ghi FAIL trên môi trường đó, chưa quy nguyên nhân. Đọc log 01 sau khi hoàn tất lượt QA, tách vị trí đo và mọi bất đồng. Chỉ đóng P1 sau khi cả 01 và 06 có bằng chứng độc lập đạt trên cả hai trình duyệt.

| Người và môi trường | A | B | Restart lần đầu | Sảnh lần đầu | Đối chứng giữ, nhả và chạm |
|---|---|---|---|---|---|
| 06 · Chrome | PASS · 6/0/0 | PASS · 5/1/1 | PASS | PASS | PASS · chạm mô phỏng |
| 06 · Edge | PASS · 6/0/0 | PASS · 5/1/1 | PASS | PASS | PASS · chạm mô phỏng |
| 01 · Chrome | PASS · 6/0/0 | PASS · 5/1/1 | PASS | PASS | PASS · chạm mô phỏng |
| 01 · Edge | PASS · 6/0/0 | PASS · 5/1/1 | PASS | PASS | PASS · chạm mô phỏng |

### G12 · Kiểm tra nội dung và giới hạn Web

- So HEAD nguồn, hash archive, BuildReport, scene Gameplay, log, hash ZIP và danh mục file. GET trang chính và từng tài nguyên thực do loader yêu cầu, kiểm HTTP, MIME, Content-Encoding và giải nén theo cấu hình. So byte runtime và SHA-256 năm JSON, kiểm Stars tách riêng. Rà assembly, mã demo, Solver, Dashboard, test và dấu fixture. Đối chiếu cả báo cáo đóng gói lẫn nội dung giải nén.
- Mỗi trình duyệt lưu network, console, ảnh, chuỗi ID và thời gian. So theo cùng số lần tải. Mốc lịch sử 225c19b cho hai lần tải mỗi trình duyệt có 6 thông báo shader, 12 INVALID_ENUM, 8 INVALID_OPERATION và 4 cảnh báo framebuffer. Kiểm AudioContext trước/sau tương tác và lỗi mới riêng. Mốc cũ không phải ngưỡng cho phép lỗi.
- Ghi riêng trang trực tiếp, iframe cùng origin, fullscreen vào/ra và tải lại ở cùng origin. Localhost chưa chứng minh host công khai, iframe khác origin hay thiết bị thật. Không suy kết quả các môi trường này từ CDP hoặc XML.

### U2-W · QA 06 kiểm độc lập ngày 16/12/2026 (GMT+7)

Nguồn `fabff2972ce8a3165bae25e278b90b01e81fde70`. Clone tài liệu từ `6adc660dac292cd2c72924c224500abc195170e1`. Một gói `CarMatch-Upgrade02-fabff29.zip` của 01, SHA-256 `327AAF2E48D2F808FB5CD7742F3965A346AFE2A2E4F6E6A381CD7ED5D1A3734F`. QA chạy riêng bằng Node 24 và CDP, profile tạm mới cho mỗi lượt dài. Trang trực tiếp `http://127.0.0.1:8593/` và `/embed.html` cùng origin. Các kết quả U2-Q phía trên giữ trạng thái tại thời điểm kiểm Editor.

**G11 · QA trực tiếp.** Bằng chứng ngoài Git tại `E:/VNGGAME/CarMatch-QA/Builds/Upgrade02/W-fabff29/`. Xem `Focus-verified.csv`, `FocusReview.cjs`, `events.ndjson` và `outside.ndjson` của từng lượt, `photos.ndjson` có timestamp và SHA-256. Chrome 159.0.8154.59 dùng `Chrome-1797424651174` và `Chrome-1797424843201`. Edge 159.0.4402.55 dùng `Edge-1797424690989` cho đối chứng và nút, `Edge-1797424977631` cho A, B và chạm. Kiểm ảnh đầu từng ca có đủ 6 xe, 0 bước và bãi trống.

- Canvas 360×640, nhấn trái tại (8,8), giữ 370–384 ms đến khi ẩn ở A/B. Cả hai trình duyệt ghi blur, hidden, pointerup và mouseup ở tab phụ đang có focus rồi visible và focus ở game. Tách mouseup tổng hợp của guard. A rê thẳng tới (135,361) sau 618 ms trên Chrome và 611 ms trên Edge, không có lần nhấn mới, vẫn 6/0/0. B qua nền sau 615 và 607 ms, trước bấm vẫn 6/0/0, một lần nhấn mới giữ đúng một ô rồi đỗ xe 0 màu đỏ, còn 5 xe và 1 bước.
- Mỗi trình duyệt đạt 11 ca gồm A, B, giữ qua tab, nhả trong game trước khi đi, kéo trong game, mất nhả cũ, bấm ngay khi trở về, Chơi lại, Sảnh, chạm giả lập và bấm thường. Chơi lại từ 5/1/1 về 6/0/0. Sảnh mở xác nhận lần đầu. Hai đối chứng thêm cũng đạt, gồm chuyển tab không giữ và hai lần nhấn nhanh cách 197,4 ms trên Chrome, 181,3 ms trên Edge, còn 4 xe, bãi đỏ/xanh, 2 bước. CDP và sự kiện trusted không chứng minh thiết bị vật lý.
- Loại hai lượt đầu `Chrome-1797424605445` và `Edge-1797424624142` vì chỉ blur, không hidden. Công cụ chuyển sang chuẩn bị tab nền rồi kích hoạt tab cùng cửa sổ. Lượt `Edge-1797424690989` có A còn ở Sảnh và touch chưa có focus. Đã giữ log và ảnh, chạy lại A/B và touch trong profile mới. Hai ca bổ sung được chấm từ trace và ảnh riêng vì bộ lọc ban đầu giả định luôn có lần nhấn trước khi rời tab.

**G08, G16 và nội dung G12 · PASS kiểm gói.** QA tự so 349/349 tệp trong source.tar với bản nghiệm thu Editor. Kiểm SHA nguồn trong tar, SHA-256 ZIP và năm GET khớp từng byte với năm mục ZIP. HTTP 200, MIME HTML, JavaScript, octet-stream và WebAssembly phù hợp. Ba tài nguyên .br có Content-Encoding br và giải nén được. WebAssembly.validate đạt. Log build của 01 và trích xuất BuildReport ghi Succeeded, 0 lỗi, 0 cảnh báo, một Gameplay.unity.

QA giải 90 khối UnityFS, tìm thấy đúng byte của năm JSON, Stars.json và CarMatchRound.ttf. Không có assembly Editor, Solver, test hoặc NUnit trong 111 assembly. Không thấy chuỗi nhận dạng fixture, level_06 và API demo đã rà. Đây là đối chiếu danh mục và byte thực tế, không suy từ số thẻ Sảnh. Xem `source-match.txt`, `build-summary.txt`, `package.json.txt` (ZIP và HTTP trước giải UnityFS), `Runtime-extended.json` (offset và hash sau giải UnityFS).

**G07, G10, G12 · QA chơi tự động trên Web cục bộ.** Mỗi dòng dùng profile riêng. Số lượt chính gồm năm chuỗi thắng P04 (6 + 9 + 12 + 18 + 24) và nhánh thua màn 3 (0,1,2,3,4,5,7). Sau reload chạy thêm 7 lệnh thua để kiểm kỷ lục, không cộng vào chuỗi chính.

| Trình duyệt và trang | Thư mục bằng chứng | Win + Lose | Reload, thua lại, cuộn về đầu và mở màn 1 |
|---|---|---|---|
| Chrome trực tiếp | `Chrome-direct-full-1797425044653` | 69 + 7 | 5/5, 15/15, PASS |
| Chrome iframe | `Chrome-iframe-full-1797425238494` | 69 + 7 | 5/5, 15/15, PASS |
| Edge trực tiếp | `Edge-direct-full-1797425432272` | 69 + 7 | 5/5, 15/15, PASS |
| Edge iframe | `Edge-iframe-full-1797425626432` | 69 + 7 | 5/5, 15/15, PASS |

- Mỗi lượt có `actions.ndjson`, `photos.ndjson`, `network.ndjson`, `console.ndjson`, `audio.ndjson` và `analysis.json`. Dùng ảnh, DOM và tọa độ thực đối chiếu với ID. Ảnh 037 thua đầy bãi, 038 Chơi lại về 12 xe và 0 bước. Ở lần chơi lại, chọn xe 8 tại bước 7 vẫn chơi được và 052 thắng màn 3. 105–106 thấy một bảng Hoàn thành, 24 bước và 3 sao, sau đó 107 về Sảnh. Không đếm callback nội bộ từ Web. Ảnh chụp khi xe đang đi hoặc ghép có thể khác bãi dự kiến sau khi ổn định. Không dùng màu bãi đang chuyển động để kết luận sai luật.
- G10/K10 trực tiếp có canvas 640×308, 640×360, 1280×720 và 360×640, kiểm Sảnh và màn 5. Năm màu, đèn và bảy ô phân biệt được. Chữ có dấu hiển thị, đèn và khói nhỏ ở cỡ thấp. 078–079 bấm nút Toàn màn hình và Thu nhỏ, đối chiếu fullscreenElement. Viewport CDP giữ kích thước khi fullscreen. 081 đổi kích thước khi xe 0 di chuyển, giữ lượt rồi nhận xe tiếp. Với iframe cố định 390×700, canvas **390×648** do chân trang 52 px. Tên tệp 074–077 ghi cỡ yêu cầu bên ngoài, không phải bốn cỡ canvas trong iframe.
- **Ghi chú UI cho 03, mức thấp.** Sau khi thắng đủ năm màn rồi về Sảnh hoặc reload cùng profile và bấm Chơi, sảnh cuộn tới màn 5. Hàng đầu bị cắt một phần ở mép trên. Ảnh 110 và 113 ghi vị trí ban đầu, 114 sau cuộn, 122–123 thua lại rồi về Sảnh vẫn 15/15, 124 đọc đủ tên và sao hàng đầu, 125 chọn được màn 1, còn 6 xe và 0 bước. Có thể khôi phục bằng cuộn. Chưa coi là mất dữ liệu hoặc chặn chơi. Kiểm lưu theo UI trong cùng origin, không đọc trực tiếp khóa PlayerPrefs, chưa đo đóng rồi mở lại trình duyệt.

**Đối chiếu ngoại tuyến của 06.** `Web-runs.csv`, `Counts.txt` và `Web-checks.json` tổng hợp bốn lượt. Kiểm hash 500/500 ảnh. Mỗi lượt ghi 99 pointerdown trên canvas, đối chiếu 70 trạng thái xe còn trên sân và 6 kết quả cuối trong 76 bước chính. `pair.csv` ở hai thư mục Edge cho thấy 76/76 vùng HUD hoặc kết quả trùng từng pixel với Chrome trên từng loại trang. Edge iframe lấy lại focus trước khi bấm xe 8 màn 3 (`issues.ndjson`), không thiếu lệnh. Khi so ảnh khác thời điểm, phép so tuyệt đối `noDowngrade` ở trang trực tiếp và `saved`, `returnToOne` ở iframe trả false. Sai khác tối đa 1 đơn vị mỗi kênh màu tại vùng so. Đọc lại chữ, số sao, xe và bước trên ảnh xác nhận trạng thái đúng. Giữ kết quả so tuyệt đối trong log.

**Console và mạng.** Mỗi lượt gồm hai lần tải, HTTP 200, không ghi nhận ngoại lệ JS. Có 6 thông báo lỗi shader (CoreCopy, StencilDitherMaskSeed, HDRDebugView), 12 INVALID_ENUM như mốc 225c19b, 4 INVALID_OPERATION liên quan drawBuffers và 2 cảnh báo framebuffer so với 8 và 4 ở mốc cũ. Thao tác khác nhau nên chưa kết luận cải thiện. Mỗi lượt có một cảnh báo JS_FileSystem_Sync sắp bị loại bỏ và hai lần UnityCache báo Cache.put() thất bại với Web.data.br dù tải thành công. Có thể phải tải lại data. AudioContext bị trì hoãn trước tương tác (37 thông báo trực tiếp, 38 trong iframe), sau đó chuyển từ suspended sang running cả hai lần tải. Chưa đánh giá âm thanh bằng tai.

**Đối chiếu 01 sau khi 06 hoàn tất lượt riêng.** Xem `E:/VNGGAME/CarMatch-Release/Builds/Upgrade02/fabff2972ce8a3165bae25e278b90b01e81fde70/` gồm `U2-W.md`, `p1.txt`, `audit.txt`, các thư mục Chrome-P1 và Edge-P1. 01 dùng viewport 500×800, canvas 500×748, xe 0 tại (187,429), ghi 22 trạng thái P1 mỗi trình duyệt. A sau 620/622 ms vẫn 6/0/0, B sau 627/614 ms tới lần rê đầu rồi bấm một lần được 5/1/1 theo thứ tự Chrome/Edge. Có nhả ở tab phụ, tách sự kiện guard tại (−32,−32). Chơi lại và Sảnh nhận lần đầu. Kết quả khớp 06. 01 kiểm 105 trạng thái mỗi trình duyệt, thắng 69 lệnh và thua 7 lệnh trên trang trực tiếp, thử nhanh iframe. Chỉ 06 chạy đủ năm màn trong cả hai iframe theo các lượt trên. 01 cũng thấy hàng đầu bị khuất và cảnh báo cache.

**Kết luận U2-W của 06.** G11 PASS trên Chrome và Edge ở cả hai nhóm, đề nghị 00 xem xét đóng P1. G07 lưu và tải lại, G08 và G16 phần kiểm gói, G10 phần bố cục và thao tác, G12 phần luồng chơi và phân phối cục bộ đạt trong phạm vi trên. Theo dõi G10 cho 03 ở mức P2 về vùng cuộn. Chưa thấy P0/P1 khác trong các lượt hợp lệ. Chờ 01 so hiệu năng Web G10 với bản cũ. Chưa kiểm host công khai, iframe khác origin, chuột vật lý và cảm ứng thật. Không chạy lại Editor ở U2-W.

## Upgrade 03 · U3-Q0, U3-Q và U3-W · QA 06

**Mốc lập kế hoạch Q0.** Cơ sở giao việc `7b9f32dbff514dfb9d076e26a40034c38e513ebc` trên `upgrade/03-q0`, sau U3-00. Theo [hợp đồng v1.3](API_CONTRACT.md) và [mục 3–14](CARMATCH_UPGRADE_03.md). T01–T26 là ca nghiệm thu, U3-* là task. K, G, P và U bên dưới dẫn về mục tiêu hồi quy cũ. Khi có khác biệt về đồng hồ, chốt thắng, lưu và số màn, áp dụng v1.3. Không đổi luật puzzle, DFS hay giới hạn input.

### Nền 02 và danh sách cần cập nhật

- Nguồn Web 02 `fabff2972ce8a3165bae25e278b90b01e81fde70` là tổ tiên của SHA giao. Không có diff ở Assets, Packages, ProjectSettings. Tại Q0 vẫn là **5 màn**, Stars v1, chưa có Traffic. Giữ nguyên [báo cáo 02](UPGRADE_02_REPORT.md) và kết quả U2-Q, U2-W phía trên.
- Đã đối chiếu theo tên đầy đủ và kết quả XML với CSV ở `E:/VNGGAME/CarMatch-QA/Builds/Upgrade02/Q-fabff29/` gồm `Run/EditMode.xml` (290/290) và `PlayRetry/PlayMode.xml` (34/34). Đây là lịch sử 02. Lưu danh sách đối chiếu tại `E:/VNGGAME/CarMatch-QA/Builds/Upgrade03/Q0/` gồm `History.csv`, `EditMode-inventory.csv`, `PlayMode-inventory.csv` và danh mục Git `Resources.txt`. Ở Q, ghép từng tên cũ với ca giữ, đổi hoặc thay thế, ghi lý do và ca mới riêng. Báo tổng theo assembly, không im lặng bỏ, skip hay chỉ so số xanh.
- Mốc hồi quy gồm K01–11, G01–19, P01–05, tám chuỗi 99 lệnh (thắng 6+9+12+18+24, thua 7+10+13 ở 03–05). Solver thắng 69 lệnh là phần giao với các chuỗi trên. Đổi tab P1 đã đóng ở 02. P2 còn lại là hàng đầu sảnh bị khuất trong iframe sau 15/15. Phải đo lại cả hai.

| Tệp hoặc nhóm ca cũ | Thay đổi dự kiến khi có API thật | Đối chiếu |
|---|---|---|
| 06 · Integration/ParkingReplayTests.cs (11 ca) | Sửa LoadReleaseData để nhận đủ 06. Giữ tám bộ ID, mask hợp lệ, khoảng cách, đỉnh bãi và K04 cùng state cha. Mở K03 từ 69 lên 69 + N06. G18/G19 vẫn kiểm số lệnh bằng N, đỉnh bãi không quyết định sao. Thay phép chấm bước bằng cùng giờ khác đỉnh và cùng chuỗi khác giờ | T02–04, T15–17, T21 |
| 06 · GameplayTests.cs, ResultCounter.cs | Sửa số màn, P04, Next, panel, Retry và mốc ghi. 05 chưa phải cuối. Giữ 8 panel cũ và thêm thua/thắng 06 nếu chạy nối tiếp. Đổi U17_P04_SixthLevelInMemoryOnly sang 07 để tránh trùng order 6 | T04–05, T15–16, T20–21 |
| 06 · LobbyProgressTests.cs | G01–03, G05, G07–08, G18. Chụp vị trí cuộn trước TapCard vì helper tự căn giữa thẻ. Tách CheckSteps thành kiểm seq và HUD giờ. CheckRecord, CheckWinDetails, CheckLobby kiểm thời gian, sao 1–3, tổng động, kỷ lục, bản ghi lỗi và chuyển phiên. Tách số lần lưu lúc nhập với lúc chơi | T01–08, T19–20 |
| 06 · ConcurrentParkingTests.cs, ExitDuringMotionTests.cs, GameplayObservations.cs | Giữ K04–09, P01–03, G06, A–F và G, nhấn 150–200 ms theo timestamp input, hai chạm, mọi pha thoát/hủy. Thêm chờ đường, Finishing, modal lồng focus. Giữ K10–11, P05, đường, vạch và hit test khi resize | T04–06, T09–14, T17–19, T24 |
| Chủ sở hữu khác | 02 rà StarScoringTests (24), Data/ParkingReplayTests và StepReplayTests. 03 rà StarThresholds, GameController và LevelProgress. 05 rà qa_six ở LevelPreviewTests, danh mục trong PuzzleSolverTests, MinimumMoves, Dashboard, ReplaySession, CSV và vô hiệu kết quả cũ | T02–03, T07–08, T21–23 |

### Thiết kế fixture và phép đo

**Giờ và trace.** Chờ 03 công bố điểm tiêm RunClock và kho RAM. Dùng nguồn đơn điệu giả tính bằng µs nguyên, đặt mốc trước Ready. Phát cùng danh sách (thời điểm, input, ID) qua đường nhận lệnh thật. Tạo các thời lượng khác nhau bằng chờ có kiểm soát sau lệnh đầu. Kiểm biên tuyệt đối ở hàm thuần, ghi riêng mốc thực tế của xe trong Play Mode. Chỉ tiến thời gian, không ép state, pha, sao hoặc vị trí. Tick thứ n ở ⌊n × 1 000 000 / fps⌋ µs, không cộng dồn số đã làm tròn. Tách kiểm lịch thuần với khung dài nguyên vẹn khỏi kiểm tích hợp có lấy ảnh. Dựng kỳ vọng độc lập từ đoạn hoạt động trừ hợp các khoảng dừng. Tại lần tới ô cuối dùng thương chia 10 000 cộng 1 nếu dư ≥ 5 000, tránh tràn. Chỉ làm tròn một lần. Kiểm bằng đúng cs cho kết quả, sao và hồ sơ.

Ghi timestamp thật, tick, session/generation, levelId, commandId/seq, vehicleId, activeUs, lý do dừng, phase, event, queueDepth, assignedSlot, occupiedLaneCount, vị trí đầu/đuôi, ô/cạnh giữ, đường còn lại, presentedSeq, state, số sự kiện đến và số lần ghi. Ghép ảnh với lúc nhận/từ chối, cảnh báo, đóng, chờ, vào/ra làn, đầu/đuôi xe ngang, mở, đỗ, Win logic, chốt và ghép. Tách sự kiện thử khỏi log phát hành. Nếu thiếu điểm quan sát, ghi BLOCKED cho phép đo đó. Ảnh cuối riêng lẻ không đủ xác nhận thứ tự trong một khung.

**Hồ sơ.** Mỗi ca một kho RAM dạng khóa → chuỗi, gắn trước lần đọc đầu, có khóa canh ngoài game. Ghi nhật ký đọc/ghi, byte và hash trước/sau, tạo lại controller với cùng kho để thử reload. Tách `CarMatch.Progress.v1`, `CarMatch.Progress.v2` và bản sao v2 hỏng. Thử lỗi đọc, từ chối ghi, đọc lại sai và lỗi sao lưu riêng. Điểm tiêm cũ `SetProgressStorage(Func<string>, Action<string>)` chưa đủ phân biệt khóa. Không fallback PlayerPrefs thật, không xóa toàn bộ. Web dùng profile thử mới từng nhánh, giữ đúng origin khi nhập/tải lại và chỉ nạp v1 thử theo cách được duyệt. Nếu chưa tạo được v1 đúng origin, ghi thiếu chứng cứ Web migration. Replay dùng kho theo dõi riêng, không đọc hoặc ghi hồ sơ thật.

**Màn 06 dự kiến theo mục 4.1.** Dùng cặp (hàng,cột) tính từ 1 ở góc trên trái, ánh xạ sang (x,y) = (cột−1,9−hàng) nếu giữ 9×9. Chờ 04/05 giao ID thật, hash, hai chuỗi qua resolver và kết quả Solver trước khi đóng T16. Không dùng ký hiệu màu làm ID.

1. Lần lượt hàng 7 rồi 6, mỗi hàng cột 2,5,8 → A B C D A B, bãi A A B B C D.
2. Nhánh thắng từ cùng tiền tố. Chọn (5,8) A, bãi bảy trước ghép, còn B B C D. Chọn (5,2), (5,5), rồi hàng 3,2,1 mỗi hàng cột 2,5,8. Dự kiến Win sau 18 lệnh, sân và bãi trống.
3. Nhánh thua. Thay lệnh 7 bằng (5,2) C → A A B B C C D, HolderFull, còn 11 xe. Kiểm state cha không đổi. Chạy cả hai nhánh với xe kịp qua và phải đợi, không suy thắng từ bản phác.

**Màn 07 chỉ trong bộ nhớ.** Sau L, sao chép sáu nguồn vào dictionary mới, thêm JSON dưới khóa sắp trước 01, nạp bằng `LevelRepository.LoadFromJson`. Dùng `LevelRulesCatalog.Parse` với toàn bộ ID và bản sao hai bảng. Thử riêng từng biến thể, giữ nguyên luật sáu màn. Không đưa fixture vào Resources, scene, gói Web hay dữ liệu thật.

```json
{"schemaVersion":1,"id":"qa_seven","order":7,"displayName":"QA Seven","width":3,"height":3,"holderCapacity":7,"walls":[],"exits":[{"x":1,"y":0}],"cars":[{"id":42,"color":"Green","x":0,"y":2},{"id":7,"color":"Green","x":1,"y":2},{"id":81,"color":"Green","x":2,"y":2}]}
```

- A và B dùng Stars v2 thêm `{"levelId":"qa_seven","threeStarCs":1100,"twoStarCs":1700}`. Thử 1100/1101/1700/1701 cs → 3/2/2/1. A không thêm lịch, Traffic phải null. B thêm vào Traffic v1 `{"levelId":"qa_seven","firstWarningMs":1000,"warningMs":500,"crossingMs":900,"openAfterCrossingMs":2000,"vehicle":"Compact","direction":"LeftToRight"}`. Đóng ở 1,5 s, mở sớm nhất 2,4 s nếu trống, thử chọn trong lúc đóng. Đây là ngưỡng và lịch riêng của QA.
- C bỏ dòng sao 07, vẫn giữ tệp Stars, đặt mặc định thử 3000/5000 cs. Kiểm UsesDefault, cảnh báo và biên riêng. Với A/B kiểm không dùng mặc định. Từ 0/7, 0/21, thắng 06 mới mở 07, chọn 42 rồi restart, chơi 42,7,81, hoàn thành một lần. Kiểm 7/7, 21/21 với lượt đủ sao. Bỏ bộ thử, nạp mới còn sáu màn, thẻ 07 chờ, không rò lịch hoặc hồ sơ.

### Ma trận T01–T26

06 thực hiện hoặc kiểm chứng độc lập. Cột nhóm ghi nơi nhận lỗi. E = EditMode, P = Play Mode, D = Dashboard/Replay Editor, W = Web. E/P dùng Unity 6000.3.10f1 trên bản sao SHA kiểm, D đối chiếu theo kết quả nhóm 05. U3-B sau H và S. Q0, R và B đã tích hợp trước Q. Kết quả theo mục 12 ở dưới. Kết quả W ngày 17/12 ở cuối mục này, tách phần chạy của 01 và 06.

| ID | Môi trường · nhóm | Thao tác | Kỳ vọng và bằng chứng cần giữ | Trạng thái và kết quả |
|---|---|---|---|---|
| T01 | P/W · 03 | Mở 06, chờ 10 s, bấm nền, UI, xe bị chặn rồi xe hợp lệ | Ready 00:00, không cảnh báo động. Giữ biển hướng dẫn tĩnh theo §4.3. Lệnh đầu duy nhất mở đồng hồ và lịch cùng mốc 0. Sai sau đó không dừng giờ. Trace input và HUD | **PASS Editor · PASS W theo §1 và §4.3** · T01 · 10 giây ảo, nền và xe 3 bị chặn vẫn Ready, không Accepted. Xe 0 mở giờ ở 0, xe 1 được nhận ở 120000 µs. QA trên Web vào màn 06, chờ hơn 10 s, bấm nền rồi xe 4 bị chặn. Giờ 00:00, không đếm ngược, biển hướng dẫn tĩnh vẫn hiện. Xem giải thích bên dưới. |
| T02 | E/P · 02/03 | Cùng chuỗi thắng, điều khiển giờ tại đích theo mẫu T3/T2 = 2800/4200 cs. Thử 2800, 2801, 4200, 4201 và lặp theo cấu hình thật | 3/2/2/1 sao, chưa thắng 0. Kết quả, sao và bản lưu cùng số. 29,40 s thiếu 1,40 s để đạt 3 sao. XML, ảnh và RAM | **PASS** · Integration T02 cùng lời giải 06 ở 2800/2801/4200/4201 cs cho 3/2/2/1. Play T02 đi hết 01, kiểm HUD, kỷ lục và ghi thật vào RAM ở hai biên của 01. |
| T03 | E/P · 02/03 | Thử 28 004 000 và 28 005 000 µs, nhiều đoạn lẻ, long.MaxValue, số âm, status sai và ngưỡng đảo | 28,00 và 28,01 tương ứng 3 và 2 sao ở T3=28 s. Không tràn, đầu vào sai báo ArgumentException hoặc lớp con. XML và bảng đổi đơn vị | **PASS** · Integration T03 kiểm 28004000 và 28005000 µs cho 2800/2801 cs. Play T03 kiểm biên 8 giây, Domain TimeStarPolicy kiểm đầu vào lỗi và tràn. |
| T04 | P · 03 | Canh nhận lệnh thắng trước đóng, đầu xe cuối đến sau đóng. Lặp khi không chờ, đảo thứ tự báo Win/đỗ cùng tick, lặp callback và kéo dài hiệu ứng | Win logic chỉ khóa chọn, Finishing vẫn tính giờ và lịch, chưa ghi. Đủ mọi (generation,seq) tới ô mới chốt và ghi đúng một lần trước ghép. Không cộng dịch ô, hiệu ứng hay dư khung. Trace, ảnh và nhật ký ghi | **PASS** · T04_T16_T17 · 06 thắng logic 16,530000 s, đóng 16,673399, xe 17 chờ 17,685715–18,073399. Không ghi sớm. Đỗ và Finish tại 18,917684 s, trước Matching. 1892 cs, 3 sao, callback lặp và thêm 5 giây vẫn một lần ghi. |
| T05 | P · 03 | Thua lúc xe ngang đã vào, bỏ khi chờ, restart khi có biển, chạy, ghép và Finishing, gửi lại callback phiên cũ | Thua dừng đợt mới, thoát an toàn. Không ghi, không sót xe, giữ chỗ, sao hay biển. Phiên mới về 0. Trace hai phiên và hash | **PASS** · T05 và P01/P03 · bỏ giữa Finishing, restart lúc cảnh báo và ghép, về sảnh khi đang chờ, gọi RecordWin phiên cũ, thua khi đang đi ngang. Không ghi thêm, qua hết rồi dừng. K09/G06 kiểm hủy các pha cũ. |
| T06 | P/W · 03 | Modal lúc xe ngang đi nửa đường, blur và ẩn tab, đổi thứ tự gỡ từng lý do rồi tiếp tục | Còn một lý do vẫn dừng giờ, lịch, cooldown, chuyển động, quyền và hàng đợi. Che sân, không bù delta, không nhận click cũ. So ảnh và tick trước/sau | **PASS Editor · PASS W** · T06 · modal giữa đợt lúc 7,700000 s, mất focus, ẩn rồi gỡ dần. Giữ nguyên vị trí, hàng và giờ qua 10 giây ảo. Sau tiếp tục chỉ tăng 1 µs, cấp lúc 8,4 s. Ca còn lại kiểm cooldown 119999/120000 µs. 06 giữ xác nhận khi đổi tab giữa đợt. Ảnh làn đứng yên đến khi bấm Tiếp tục chơi, xe đi tiếp, không bù thời gian ẩn. Tick và thứ tự gỡ từng lý do được kiểm trong Editor. |
| T07 | P/W · 03 | Nhập v1 đủ 01–05, mỗi màn 3 sao, đảo thứ tự records. Đọc lại v2, thắng lại 01 ở 1401 rồi 1400 cs theo ngưỡng mẫu 800/1400, reload | Chỉ nhập một lần theo ID, v1 nguyên, hasTime=false ban đầu, 5/6 và 15/18, mở 06. Lượt mới 1 rồi 2 sao, bestTimeCs=1400, bestTimeStars=2, preservedStars=3. Sảnh giữ 3, kết quả phân biệt thành tích cũ. Ảnh và bản ghi thử | **PASS Editor · PASS W qua 01** · T07 · nhập ngược 5/6, 15/18 một lần. Chơi 01 tại 1401, 1400, 1401 cs. Giữ ba sao cũ, best 1400 cs và hai sao mới. V1 nguyên, đọc lại v2 mở 06. 01 chuyển hồ sơ vật lý, 06 kiểm lại log và ảnh. V1 giữ nguyên. Mốc 1401/1400 cs là phép thử Editor, trên Web dùng thời gian thực. |
| T08 | E/P/W · 02/03 | Hồ sơ mới, v1 thiếu, ID chuỗi "0", v2 hợp lệ khác v1, v2 hỏng và các lỗi kho riêng. Qua 05 rồi 06 | Ưu tiên v2, bảo vệ byte hỏng trước phục hồi. Nếu không bảo vệ hoặc lưu được thì cảnh báo và chơi trong RAM. V1 và khóa khác nguyên. Mới chỉ mở 01, thắng 05 mở 06. Nhật ký và ảnh | **PASS Editor · W một phần** · T08, G01, G07 và P04 · hồ sơ mới, ID 0, v2 hỏng, từ chối sao lưu/ghi, cảnh báo phiên, ưu tiên v2, tiếp tục theo lastWonId. Qua 05 có Next tới 06. Chỉ kho RAM. 06 kiểm hồ sơ trống, mở khóa và tải lại v2. 01 kiểm chuyển v1 thật. Chưa gây lỗi lưu, hỏng byte hay đảo ID trên Web. |
| T09 | E/P · 03 | Đầu xe tới vạch khi đường ra trống ở 4,999 / 5,000 / 6,999 / 7,000 s. Bấm 6,8 tới 7,1. Xin qua đúng lúc đuôi ngang ra | Mở / báo vẫn cho qua / được vào / đóng trước. Lệnh sớm đến muộn vẫn chờ. Khi mở xử lý đuôi ra trước cấp quyền. Trace đầu xe và quyền, không suy từ click | **PASS** · T09 · đo tới vạch 298572 µs. Xe 1 vào lúc 4,999 / 5 / 6,999 s. Tới đúng 7 hoặc 7,1 thì chờ. Tới đúng 8,4 s được vào sau CrossExit cùng mốc. |
| T10 | P · 03 | Xe thứ nhất vào trước 7 s, đuôi ra 7,3 s, xe hai sát vạch. Đổi đích phụ thuộc khi xe đầu còn trong làn | Giữ quyền xe đầu, hoãn đổi đích gây cản. Xe sau dừng, ngang chỉ chiếm 7,3–8,7 s, báo sau 14,7. Không xuyên, trace và clip | **PASS** · T10 · xe 1 vào 6,784215, vẫn giữ đường khi nhận xe 4. Đích logic 2, giữ ô vật lý 1 đến khi đỗ. Xe 2 đợi. LaneExit và CrossEnter ở 7,3, mở 8,7, báo tiếp 14,7 s. |
| T11 | E/P · 03 | Để sân còn xe, làn trống, chạy ba đợt, sau đó cho qua hết | Mẫu báo/đóng/mở ở 5/7/8,4 rồi 14,4/16,4/17,8 rồi 23,8/25,8/27,2 s. Giờ đúng thời gian thực hoạt động, không phạt, không chồng hoặc sinh thêm khi hết nhu cầu. CSV | **PASS** · T11 · ba đợt trống đúng 5/7/8,4 rồi 14,4/16,4/17,8 rồi 23,8/25,8/27,2 s. Không phát sinh Waiting. Kiểm thêm HUD 99:59 và 100:00. |
| T12 | P · 03 | Đóng đường, bấm từ hai cửa, hai xe chung ngõ hẹp và xe vừa mở khóa. Thử khi chưa có đoạn ra an toàn | Giữ ô và cạnh kể cả xe chưa biến mất, đầu xe sau vạch, không khói mới. Không khóa chéo, không cấp khi chưa thể thoát. Tự nhả theo seq và khoảng cách, không nhảy. Trace và clip | **PASS** · T12 và K08 · lượt 0,1,2,3 có xe 3 chờ ô chung, 4 và 5 chờ phía sau. Lượt 0,1,3,2 cả ba xe tới vạch. Không phát khói mới ở xe 1. Gỡ chặn đúng thứ tự, đủ sự kiện vào, ra và đỗ. |
| T13 | E/P · 03 | Đỏ, Xanh, Đỏ lúc Xanh chờ. Thêm Đỏ ghép. Lặp trên qa_long với A–F (10,21,32,43,54,65), B chạy hoặc đã đỗ, G=76 cùng màu B sau dồn | Xanh từ ô 1 sang 2 rồi 3 trước ghép, về 0 sau dồn (đếm từ 0). Giữ đích theo ID và nhóm, đủ ba tại bãi mới xóa. Nhóm sau không vào sớm. So HolderAfterInsert, MatchedCarIds, vị trí và dấu đích | **PASS** · T13 · xanh 1 từ ô 1 → 2 → 3 lúc chờ, về 0 sau dồn. Đợi đủ xe mới ghép và nhận nhóm sau. K06/K07 kiểm B đang chạy, đã đỗ, F và G. |
| T14 | P · 03 | Nhấn trùng, hai chạm cùng frame, thử 119/120/121 ms riêng, nhấn nhanh 150–200 ms, đủ bảy pending nhưng còn Playing rồi thử lệnh 8 lúc đóng | Tối đa một/frame, cách ≥120 ms, tối đa 7 pending. Đủ chỗ vẫn nhận khi đóng. Đầy báo đợi, không giữ thêm ô, không tự phát lại. Ghi thời gian input và seq | **PASS** · T14 · từ chối 119 ms, nhận 120 và 121 ms. Bảy pending khi đang đóng, thử xe 7 hợp lệ không tăng seq, không giữ ô, không phát lại. K06 kiểm nhiều chạm, nhấn giữ và nhịp 150–200 ms. |
| T15 | E/P · 02/03 | Màn 03 từ 0–5 rẽ 8 hoặc 7. Thử riêng deadlock ngay khởi tạo và restart | 8 ghép [0,5,8] còn [1,4,2,3], 7 thua HolderFull. Deadlock không cần click, đường tạm đóng không gây thua. XML và state | **PASS** · P04 và Integration · màn 03 chọn 8 ghép còn [1,4,2,3], chọn 7 thua đầy. Deadlock khi nạp và sau restart. T14 đóng đường còn Playing. |
| T16 | E/P/W · 04/05/03 | Hai nhánh 06 ở trên, phát lại ID thật với hai lịch input hai phía mốc đóng. Thử bấm xe ngang | Từng lệnh khớp resolver về legal, đường, bãi, ghép, còn lại và kết quả. Xe ngang không ID puzzle, không chiếm ô hay tăng seq. Tách thời gian và đợt chờ. CSV, trace và ảnh | **PASS Editor · PASS hai nhánh W** · P04, T05_T16, T04_T16_T17 và T06 · màn 06 chọn 8 đi tiếp còn [1,5,2,3], chọn 6 thua đầy. Đối chiếu resolver ở từng lệnh. Bấm xe ngang không tăng seq, không collider. 06 kiểm hai chuỗi bằng ảnh và kết quả Web. 01 có nhịp bấm khác ở lượt clip. Kiểm nội bộ từng lệnh và bấm xe ngang thuộc Editor. |
| T17 | E/P · 03 | Cùng mốc input và lộ trình ở 30/60 fps. Chèn một khung 6,95→7,15 s, thêm khung vượt nhiều mốc và khung vượt lúc đỗ cuối | Chia đúng thứ tự sự kiện, không vượt sai hoặc xử lý hai lần. Đo chênh activeUs so với lịch chuẩn và giữa hai lượt, tối đa một tick mô phỏng đã ghi rõ, không tự dùng thời lượng khung dài làm sai số. Đối chiếu trace và mẫu chuyển động | **PASS** · T04_T16_T17 · chia lát 30/60 Hz và khung dài 6,95 → 7,15 s, khung vượt lúc đỗ. Cùng mốc lệnh, thứ tự và timestamp sự kiện chính bằng nhau, chênh Finish 0 µs. Không so số lần trace Waiting trung gian. |
| T18 | P/W · 03/07 | Sân 7×7 và 9×9, mọi màu, cùng xe bị chặn, sẵn sàng, chạy, cua, hãm, chờ, nhả và đỗ | Cặp ảnh hai đầu theo +Z. Bị chặn nghỉ, sẵn sàng sáng cả hai, không mất sáng lúc đi, phanh rõ, khói đúng đuôi chỉ khi chạy. Không rung collider, không xuyên tường. Clip 30/60 fps | **PASS mẫu Editor và W** · G03, K08, T12 và chuỗi ảnh 06 · kiểm renderer trước/sau, tăng tỷ lệ sáng đèn sau lúc phanh, khói và collider. Xem ảnh P05 7 và 9 cột. Chưa quay video tốc độ thật từng màu ở mọi pha. Ảnh Web cho thấy màu, đèn và chuyển trạng thái xe. Đèn và khói nhỏ khi canvas 640×308. Chưa bao phủ từng màu ở mọi pha trên Web. |
| T19 | P/W · 03/07 | So mục 7 ảnh 2–7 ở rộng/hẹp. Kiểm 00:00, 99:59, vượt 99 phút, chờ cuối và kết quả | Không nhãn bước, tối thiểu hay Ghép 3 xe. Đang đỗ/Đợi xe qua đúng pha. Đủ 7/9 gạch đều, không mũi tên làn, giữ đích. So đèn và hướng xe. Nút Sảnh, hai nút modal và Chơi lại có mặt và bóng bo đều, chữ đủ dấu, vùng bấm, hover và disabled đúng, không click xuyên. Ảnh và hit test | **PASS mẫu Editor và W** · P05 kiểm bốn cỡ, mặt bãi, UI chắn raycast, đổi cỡ khi đang chạy. Ảnh T04, T06, T11 và H cho thấy nhãn chờ, đồng hồ dài, nút modal đủ dấu, bảy ô, vạch ngang không mũi tên. 06 kiểm nhãn, nút, giao thông, modal và tương tác. Đồng hồ trên 99 phút chỉ thử trong Editor, chưa kiểm hết biến thể hover/disabled trên Web. |
| T20 | P/W · 03 | Sảnh mới, nhập 15 sao, qua 05, qua 06 và đủ 18. Iframe 390×700 chụp trước mọi chỉnh cuộn, thẻ gợi ý, cuộn đầu và chọn 01 | 10 thẻ gồm 6 thật, 07–10 chờ. Tổng và khóa đúng, 05 có Màn tiếp, 06 Hoàn thành một lần, Retry và Sảnh hoạt động. Ghi riêng nếu hàng đầu còn khuất dù cuộn được. Ảnh trước/sau | **PASS Editor và W** · G01, P04, T07 và H · mười thẻ, bốn thẻ chờ, tổng 15/18 rồi 18/18, 05 đi tiếp, 06 hoàn thành một lần, Retry và Sảnh. 06 kiểm iframe 390×700 trên cả hai trình duyệt. Hàng đầu đọc đủ, cuộn đến 09–10 và về đầu, chọn lại 01 sau 05, sau 06 và sau tải lại. |
| T21 | E/D/P · 04/05/06 | Solve All, xuất CSV, replay qua MoveResolver, chạy lại tám chuỗi cũ và thử 07 riêng | Sáu thắng 69 + N06 (87 nếu N06=18), mỗi thắng S=N, không suy giờ tối ưu. LimitReached chưa kết luận. 07 nạp không sửa mã rồi trở lại sáu. XML và CSV ID | **PASS Editor** · P04 · 87 lệnh thắng và 37 lệnh thua gồm 99 lệnh cũ. U17 thử 07 trong RAM, restart rồi thắng, nạp lại sáu. B kiểm JSON 07 bật/tắt riêng. Đối chiếu CSV Replay của 05. |
| T22 | D/P · 03/05 | Replay sáu màn ở 0,5×/1×/2×. Pause khi đường đóng, Next Step, Restart, Stop, reload mã, đổi nguồn hoặc lịch thử | Dừng cả xe và lịch, bước đơn vượt chờ đúng một lệnh rồi dừng. Tốc độ đồng bộ, dọn phiên, vô hiệu bản cũ, cuối khớp Solver. Không ghi tiến độ. Log, ảnh, hash và đếm truy cập | **PASS đối chiếu 05** · Đọc Replay.csv, Audit1.txt, kiểm 14 cặp hash. Sáu thắng, 87 nhận và 87 đỗ. Ba tốc độ, Pause/Next, Restart/Stop và reload theo bằng chứng 05. QA chạy lại EditMode Solver, không tự thao tác Dashboard. |
| T23 | E/P · 02/04/03 | Bảng thật và biến thể 07. Sai version, trùng khóa/ID, ID ngoài bộ, thiếu tệp/trường, trường lạ, sai kiểu/đơn vị, ms ≤0, ngưỡng đảo, sai xe/hướng | Sáu ngưỡng, chỉ 06 có lịch. Vắng dòng khác thiếu tệp. FormatException nêu tệp, trường, ID nếu có. UI báo, quay về được, không ghi, không chấm theo bước. XML và thông báo | **PASS Editor** · Data và Integration T23 kiểm bảng thật, schema, dữ liệu sai, thiếu cấu hình riêng, mặc định và 07. Play T23 nạp thiếu catalog, báo Stars và level_02, về sảnh được, không ghi. |
| T24 | W · 01/06/03 | Lặp A/B cả trước khởi động và khi có giao thông theo quy trình dưới. Thử thêm nút đầu tiên | Không tự nhận lệnh, Ready vẫn 0, đang chạy không bù giờ. B nhận đúng một lệnh. Trace hai tab, ảnh HUD, xe và bãi | **PASS W** · 06 kiểm A/B độc lập trước giờ chạy, giữa đợt xe ngang và khi giữ xác nhận. Đối chiếu hai tab với ảnh và trace. Xem mục U3-W. |
| T25 | W · 01/06 | Từ mới qua sáu màn, thử thua 03–06, Retry, reload v2, v1→v2, fullscreen vào/ra và resize lúc xe chờ/đi ngang. Kiểm gói | Đúng tiến độ, một đồng hồ, không nhảy đường, lệch collider hoặc nhân đôi xe. Chỉ Gameplay, sáu màn và bảng đúng, không fixture, Solver, Dashboard, test hay Replay. Hash, network, console, ảnh | **PASS W cục bộ** · 06 qua sáu màn, thua 03–06, Retry, fullscreen, resize, tải lại v2. 01 chạy chuyển v1. 06 kiểm gói và đối chiếu độc lập. |
| T26 | P/W · 06/01/03 | Lặp phép đo 05 tĩnh cùng điều kiện 02. Tách 06 lúc chờ đông, đi ngang và tự nhả | CSV số mẫu, trung vị, p95, max, khung dài, CPU và cấp phát nếu đo được. Xem clip giật và truy nguyên, không gộp Editor với Web | **PASS đo Editor · đã đo W qua 01** · Xem bảng T26 và CSV riêng. Màn 05 so với 02, 06 đo riêng lúc chờ và nhả. Không suy tốc độ Web từ Editor. 06 tính lại khoảng rAF của 01. Xem mục U3-W, chưa đo cấp phát C# trên Web. |

### Quy trình thực hiện khi được giao

- **T04, T09, T17 trước.** Dùng đường cố định, đo từ nhận tới vạch ở lượt mở để đặt mốc input, sau đó xác nhận lại thời điểm đầu xe thực sự tới vạch. Kiểm tie chính xác bằng thời gian giả tại bộ phân xử. Nếu chỉ quan sát được hai khung kẹp quanh mốc thì chưa chứng minh trường hợp bằng nhau. So mốc đỗ cuối với giờ chốt, không dùng thời điểm panel xuất hiện. Gặp kẹt phải lưu ảnh, quyền và đường còn lại trước khi hủy. Không cho xe xuyên bằng timeout.
- **U3-B, 04 + 06.** Ngưỡng thử T3/T2 (cs) theo thứ tự 01–06 là 800/1400, 1200/2000, 1600/2600, 2300/3600, 3200/4800, 2800/4200. Lịch mẫu 06 theo ms là 5000/2000/1400/6000. Tất cả PROVISIONAL, Q0 không có mẫu chơi mới. Chụp hash cấu hình thực rồi tính lại kỳ vọng nếu B đổi dữ liệu. Mục tiêu ≥5 lượt thắng tay/màn nếu khả thi, tách lần đầu, thường, nhanh, cố tình chờ và tự động. Ghi số lần thử kể cả thua, ID, SHA, viewport, thời gian, sao, số đợt thấy/phải đợi, khoảng đợi trên đường cuối, bấm sai và thiết bị. Không cộng trùng thời gian nhiều xe cùng chờ. Kiểm 01 dễ tiếp cận, 06 có cảnh báo và còn khả năng đạt 3 sao sau một lần chờ.
- **T24–25.** Hai nhóm chạy độc lập trên Chrome và Edge, trang trực tiếp và iframe cùng origin. Bốn cỡ canvas trực tiếp theo bảng dưới và iframe 390×700. Ghi kích thước canvas thực, DPR và focus. Đo lại tâm xe, (8,8) chỉ dùng nếu là nền. Mỗi A/B bắt đầu từ ảnh hợp lệ riêng. Giữ trái khoảng 350 ms, đổi tab, xác nhận blur/hidden, pointerup và mouseup ở tab phụ đang focus, tách sự kiện giả của guard. Trở lại game, đợi khoảng 600 ms từ focus. A rê thẳng lên xe, B rê qua nền rồi bấm mới một lần. Màn 01 A vẫn 6 xe, 0 ô, 00:00. B còn 5 xe, 1 ô, một lần khởi động. Khi giao thông đang chạy, so số lệnh tăng 0/1 và thời gian hoạt động với trace. Thử riêng giữ qua tab, nhả trong game, kéo, mất nhả, bấm ngay, Chơi lại/Sảnh đầu tiên, chạm mô phỏng và bấm thường. Tách CDP với thiết bị thật. Sai focus hoặc thiếu trace thì giữ log công cụ, chạy lại đúng gói.
- **Gói và môi trường.** So SHA duyệt, BuildReport, manifest, hash ZIP, HTTP GET, MIME, Brotli theo cấu hình, byte JSON và assembly. Chuẩn hóa console theo số lần tải, đối chiếu shader, INVALID_ENUM, INVALID_OPERATION, framebuffer, AudioContext, JS_FileSystem_Sync và Cache.put của 02. Ghi riêng lỗi mới, lưu thất bại và cảnh báo. Localhost không chứng minh host công khai, thiết bị thật hay iframe khác origin.
- **T26.** Nền 02 từ [G10](UPGRADE_02_REPORT.md) và `Q-fabff29/G10/Summary.csv`. Sau warmup đo màn 05 còn 24 xe, cùng máy, GPU, chế độ và kích thước. Editor batch với RenderTexture, 2 × 180 khoảng mỗi cỡ, đếm >16,67 và >33,33 ms. Web 120 khoảng requestAnimationFrame có focus mỗi cỡ và trình duyệt, đếm thêm >10 ms. Ghi chênh lệch theo cặp. Nhịp gọi vẽ không phải FPS nội bộ. 06 không có mốc tương đương ở 02, đo thành nhóm riêng. Thiếu số liệu ghi chưa đo.

| Cỡ | Editor 02 p50 / p95 ms | Chrome 02 Hz | Edge 02 Hz |
|---|---|---|---|
| 640×308 | 3,563 / 7,388 | 143,97 | 139,36 |
| 640×360 | 3,374 / 7,158 | 143,95 | 144,02 |
| 1280×720 | 3,222 / 6,697 | 143,97 | 143,97 |
| 360×640 | 2,665 / 5,616 | 143,97 | 143,99 |

### U3-Q · 06 kiểm Editor ngày 17/12/2026

**Phạm vi.** Nhận Q0, R, B từ `010c0729f74692572f0281ce131fba3899110879`. Kết quả E/P trực tiếp trong ma trận dùng `cd8e22c10653f4b914505b9b2e8bd48e92a61ca6` trên `upgrade/03-q`. Không thay mã game. 00 đã giao U3-W sau tích hợp. Không dùng kết quả 02 thay cho Web 03.

**Nguồn và môi trường.** Thư mục Q là `E:/VNGGAME/CarMatch-QA/Builds/Upgrade03/Q-010c072/`. Các đường dẫn Q tính từ đây. `Final/Candidate.txt` và `Final/CandidateVerified.csv` ghi cây và SHA256. Xuất git archive từ commit test, đối chiếu 395/395 blob sau chuẩn hóa xuống dòng, dùng bản sao cache Library riêng. Editor tự ghi lại Mobile_RPAsset.asset và xuống dòng ProjectSettings.asset trong bản sao thử. Xem Final/AfterTarget.csv, AfterEdit.csv, AfterPlay.csv. Không sửa cấu hình trong Git. Cây để 00 đối chiếu gồm Assets `9b3a8119ec3d9b2d2479295261d4b36c6705341a`, Packages `980c183a207f472efa2bab551de4da8c550ceebd`, ProjectSettings `ed4293e99be789489fa38dc971d098277f047a39`.

- Windows 11, Ryzen 7 5800HS, RTX 3060 Laptop, D3D11, Unity 6000.3.10f1 batchmode. Lệnh `Unity.exe -batchmode -projectPath <Trial> -runTests -testPlatform <EditMode|PlayMode> -testResults <xml> -logFile <log>`. Xem `Final/Run/*-command.txt`, XML, log và mã thoát từng lần. Hai bộ đầy đủ không lọc test, không thêm probe. Scene Gameplay thật, Input System chuột/chạm ảo, callback focus mô phỏng, giờ giả cho ca biên và kho khóa RAM. Không đọc ghi hồ sơ thật.
- Tại `9b81a57b438b9de9d21d660a9596ef688645b348`, `Run/` giữ nguyên 425/425 EditMode và 46/49 PlayMode. Ba lỗi kỳ vọng của test. K06/K07 kiểm Moving ngay trong lát nhận, motion.tsv cho thấy B vừa giữ ô nhưng chưa có thời gian dịch chuyển. Chuyển kiểm B và E sang đúng lát kế, thêm so vị trí thật. T12 đòi xe 3 đã tới vạch ngay 7,721 s khi trace còn đang đi. Nay kiểm cả trước và sau tới vạch, vẫn thử lệnh thứ tám trong pha đóng. U17 đòi “Chơi” ở thẻ mở. H hiển thị “3 sao trong 00:30,00” theo mặc định của Stars. Đổi đúng nhãn, giữ chọn, chơi, khởi động lại và nạp lại.
- Ở `b95c7f76f924cf24944f6b9ed35109fd1d19dfd6`, `Verified/Run/` đạt 425/425 và 48/49. T12 còn sai vì suy đường từ cửa xuất phát. Dùng Mono với Pathfinder thật (`Paths/Mono.log`) và trace Waiting 7,955286 s sau năm cạnh từ 7,241000 s. Xe 3 đã đến (4,3) và chờ ô (4,2). Tách thêm biến thể 0,1,3,2 cho ba xe độc lập cùng tới vạch. Giữ yêu cầu cả hai biến thể. `3646b62` là mốc chuẩn bị, chưa chạy Editor. Sau khi chốt tọa độ, xuất lại archive, kiểm đủ hash, chạy chọn lọc T12 trong `Final/Target/` rồi kiểm cả hai bộ.
- Kết quả chạy lại tại `Final/Run/` lấy từ EditMode.xml, PlayMode.xml và hai log. **425/425 EditMode** gồm Domain 132, Data 165, Integration 22, Solver 106. **49/49 PlayMode**, không skip. Danh sách từng ca và ánh xạ nằm ở `*-cases.csv` và `*-mapping.csv`. EditMode giữ 279 tên, 8 biến thể đường cũ thêm số xe đi được ban đầu, 3 ca Solver đổi Sixth thành Draft/External hoặc Five thành Six, thêm 135. PlayMode giữ 33 tên, chuyển U17 sang fixture thứ bảy, thêm 15. Không mất mục tiêu cũ. G17 kiểm hàm chấm bước lịch sử riêng, game chấm theo thời gian.
- `Final/Run/Images/<tên test>-<UTC>/` giữ PNG, run.csv và motion.tsv cho ca theo dõi vị trí. `Checks.txt` ghi thời điểm nhấn, hai cụm đèn và đường đi. `Events.csv` nhóm trace theo ca và generation. Đối chiếu độc lập thứ tự làn, độ sâu hàng và mỗi Finish với lần đỗ cuối. P04 chạy 10 nhánh gồm 8 nhánh 02 và hai nhánh 06. Dùng mốc input của B để so 30/60 và khung dài. Tần số này là bước mô phỏng, không phải tốc độ render. Phạm vi PASS chỉ gồm biến thể ghi ở cột thực tế. Chưa thử mọi hoán vị callback, cảm ứng vật lý, thiết bị thật hay người chơi lần đầu.
- **Bằng chứng khác SHA.** B của 06 tại `../B-9b5054a/` dùng `9b5054a4f3889581484c460ebcd8d3ff3d9acc39`. Xem Handoff.md, Base/On/Off, Summary.csv và Traffic.csv cho 31 thắng 01–06, 6 thắng 07 cùng mã, khác lịch. 0 lượt thủ công, hiệu chỉnh PROVISIONAL. R của 05 tại `E:/VNGGAME/CarMatch-Solver/Builds/Upgrade03/RVerify/`, Run-4bdc76ca, đối chiếu thêm `R-check.csv` của 06. Audit1 của 05 tách 14 ngoại lệ SearchInit.IndexationOnStartup trong Editor. T18–20 dùng thêm ảnh của 03 tại `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade03/H/Final/` và `V/After/`. V trước H còn nhãn cũ, chỉ dùng đối chiếu đèn và xe. H có ảnh hẹp, rộng, modal và sảnh. Phần này chỉ tính kết quả trước U3-W.

### T26 · Số đo Editor và bằng chứng hình ảnh

Sau hai bộ đầy đủ, thêm G10BaselineProbe.cs riêng vào Trial, chỉ chạy G10BaselineProbe.IdleLevel5. Xem Final/G10/PlayMode.xml (1/1), PlayMode.log, Comparison.csv và Images/Environment.txt. Giữ cùng máy, URP PC, vsync 0, không ép tốc độ, RenderTexture, 90 khung làm nóng, mỗi cỡ hai vòng theo thứ tự ngược nhau. Tính lại từ CSV gốc 02 với cùng trung vị và p95 theo thứ hạng làm tròn lên bằng Final/perf-rank.cjs. Mỗi ô ghi p50 / p95 theo ms của khoảng giữa khung Editor. Màn 05 tĩnh có 24 xe, 360 khoảng mỗi cỡ. Màn 06 có 180 khoảng mỗi pha và cỡ, bảy lệnh chờ rồi tự nhả. Dùng đồng hồ giả cho lịch xe, đo khoảng khung thực bằng Stopwatch. Riêng 06 chưa có nền tương ứng ở 02.

| Cỡ | 05 nền 02 | 05 bản 03 | Chênh p95 của 05 | 06 chờ và xe ngang | 06 nhả |
|---|---|---|---|---|---|
| 1280×720 | 3,222 / 6,697 | 3,223 / 4,734 | −1,963 | 2,829 / 3,529 | 2,793 / 3,863 |
| 640×308 | 3,563 / 7,388 | 2,890 / 4,053 | −3,335 | 3,415 / 4,557 | 3,101 / 3,854 |
| 640×360 | 3,374 / 7,158 | 2,952 / 3,944 | −3,214 | 2,980 / 4,233 | 3,123 / 4,056 |
| 360×640 | 2,665 / 5,616 | 2,664 / 3,572 | −2,044 | 3,276 / 4,492 | 3,354 / 4,239 |

- 2.880 khoảng của 03 có đủ lượt vẽ. Không khoảng nào vượt 16,67 hoặc 33,33 ms, không ghi nhận GC collection. Max 05 là 7,9573 ms, 06 là 6,5742 ms. Main Thread p95 cao nhất 4,7190 ms. **Theo dõi cấp phát** ở 05, trung vị tăng 8.626 → 9.578 byte/khung (+952, khoảng 11%). 06 là 9.538 byte/khung. Đây là bộ đếm toàn Editor, chưa quy nguyên nhân cho một lớp hay suy ra mức tăng trên Web. Hai lượt ngắn chưa đủ kết luận cải thiện lâu dài.
- Sau đo mới bật trace và chụp 139 PNG 960×720 trong Final/G10/Images, từ lane-04800000.png đến lane-11700000.png, cách nhau 50 ms mô phỏng. Đối chiếu events.csv với positions.csv. Xe 1 vào lúc 6,798572 s, đuôi nhả lúc 7,314357 s mới có xe ngang. Nhận 3, 5, 8 ở 7,7 / 7,9 / 8,1 s. Xe 2 qua ngay khi mở 8,714357 s. Xem các mốc 06950000, 08000000 và 08900000. Probe này chọn theo ID. Thao tác ở T12 dùng Input System ảo.
- Bộ PlayMode đầy đủ có 252 PNG, 43 run.csv, 13 motion.tsv. Xem Final/Review.txt, Final/Run/Images.csv, T04 waiting-60 và win-60, T12 seven-waiting và three-fronts, T11 clock-6000000000, G03-driving, K08-braking, P05. T12 xe 1 có alpha trước/sau 0,120/0,077 khi sẵn sàng rồi 1,000/1,000 khi chờ. G03 ghi ba lần nhấn với hai khoảng 167,95 và 167,18 ms. Không tính khoảng cố tình đợi đỗ vào ca nhấn nhanh.
- Nhật ký có cảnh báo xác thực chữ ký Licensing Client và cập nhật cấp phép. Các tiến trình cuối trả 0. Không thấy lỗi runtime P0/P1 trong phần đã kiểm. Ở thời điểm khóa Editor, T24–25 chưa chạy. Xem kết quả Web riêng bên dưới. Bản sao Final/Trial còn probe cục bộ, không dùng để đóng gói.

### U3-W · 06 kiểm độc lập Web ngày 17/12/2026

**Cơ sở.** 00 duyệt `030010f42d5a6d8036e0461f804fa3229bd6d51a`. Cây Assets, Packages và ProjectSettings không khác SHA kiểm U3-Q `cd8e22c`. 06 không chạy lại Editor, không build. 01 tạo gói bằng Unity 6000.3.10f1. Lượt tối ưu WASM trước bị ngắt, 01 giữ riêng trong Interrupted. Chỉ dùng đầu ra thành công sau khi 00 cho tiếp tục. Xem `LastBuild.buildreport`, `report.txt`, `Web.log` của 01. Summary báo 0 lỗi và 0 cảnh báo build, tách khỏi console trình duyệt.

- Thư mục 01 là `E:/VNGGAME/CarMatch-Release/Builds/Upgrade03/030010f42d5a6d8036e0461f804fa3229bd6d51a/`. ZIP `CarMatch-Upgrade03-030010f.zip` SHA-256 `937CCD37643279D5CCAC0C80729A5183162A8A281FBB9C8CAA5EAA64619527C1`.
- Thư mục 06 là `E:/VNGGAME/CarMatch-QA/Builds/Upgrade03/W-030010f/`. 06 so ZIP, Web trên đĩa và GET qua [trang trực tiếp](http://127.0.0.1:8693/) của 01. 5/5 tệp cùng hash, HTTP 200, đúng MIME, ba tệp .br có Content-Encoding br. [Trang nhúng](http://127.0.0.1:8693/embed.html) cùng nguồn, ngoài ZIP. Xem `Verified.csv`, `Package.cjs`, `Package.txt`.
- 06 giải Brotli, kiểm WebAssembly.validate, đọc UnityFS. Sáu màn, Stars và Traffic khớp byte bản sao build và khớp clone QA sau chuẩn hóa CRLF/LF. Chỉ Gameplay được xử lý. Đối chiếu 111 assembly, báo cáo đóng gói và `runtime.txt` của 01, không thấy test dự án, Solver, Dashboard, Replay hay fixture 07 trong player. So thêm `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Package-proof.log` của 00.

**Cách tái hiện của 06.** Windows, Node 24.18.0, Chrome 159.0.8154.59 và Edge 159.0.4402.55. Chạy tuần tự `node Web03.mjs --run <Chrome|Edge> <direct|iframe> full <SHA256>` trong thư mục 06. Mỗi lượt dùng hồ sơ thử mới. Chuột qua CDP, tab trình duyệt thật, DPR xấp xỉ 1. Các ID lấy từ GameplayTests.cs của SHA được giao. `moves.ndjson` là lệnh gửi và khay dự kiến. 06 kiểm riêng kết quả bằng PNG, trace hai tab và việc vào màn kế tiếp. Không suy trạng thái bên trong game từ số click.

| Thư mục lượt của 06 | PNG | Kỷ lục 01 → 06 sau tải lại (giây) | Kết quả |
|---|---:|---|---|
| `Chrome-direct-full-1797448359305` | 234 | 5,45 · 8,13 · 12,74 · 17,03 · 24,02 · 18,64 | 6/6 · 18/18 |
| `Edge-iframe-full-1797448702203` | 230 | 5,48 · 8,14 · 12,73 · 17,03 · 24,01 · 18,64 | 6/6 · 18/18 |
| `Edge-direct-full-1797449042328` | 234 | 5,46 · 8,15 · 12,75 · 17,05 · 24,05 · 18,64 | 6/6 · 18/18 |
| `Chrome-iframe-full-1797449386132` | 230 | 5,45 · 8,14 · 12,75 · 17,02 · 23,98 · 18,64 | 6/6 · 18/18 |

- **T01 và T11.** Câu “không có biển” ở T01 khác §1 và §4.3. Theo cách hiểu 00 giao, phải phân biệt biển tam giác hướng dẫn tĩnh với cảnh báo động có đếm ngược. So `unlocked6`, `idle10`, `empty10`, `blocked10` và `first-valid6`. Lúc chờ hơn 10 s và sau nhấn sai vẫn có biển tĩnh, không có đếm ngược hay xe ngang, 18 xe, khay rỗng, 00:00. Sau chọn xe 0 có 17 xe, một ô đỏ, 00:01. Đường trống lấy 17 ảnh mỗi lượt ở ba đợt cảnh báo/đóng/mở quanh 5/7/8,4 rồi 14,4/16,4/17,8 và 23,8/25,8/27,2 s. Xem `schedule.ndjson`. Ảnh kiểm pha, không xác định chính xác biên tick.
- **T06 và T24.** Trước mỗi A/B kiểm ảnh đầu riêng. Giữ trái ở (8,8), đổi tab, nhả ở tab phụ đang focus, về game rồi rê sau khoảng 600 ms. Đối chiếu blur/hidden, pointerup và mouseup tin cậy, visible/focus. Có mouseup tổng hợp của guard, phân tích riêng. A rê thẳng không click, B đi qua nền rồi bấm mới một lần. 01 còn 6/0 và 00:00 trước click, sau B còn 5/1. Màn 06 khi xe ngang đang qua đường, HUD vẫn 00:07 ngay sau trở lại, A giữ 17/1, B còn 16/2 sau ổn định. Mở xác nhận Sảnh khi xe ngang đi giữa làn, A và B đều giữ 17/1. Vùng làn không đổi khi modal còn mở, chỉ đi tiếp sau Tiếp tục chơi. Xem `both.ndjson`, `review.ndjson`, ảnh ready/cross/modal. Số trước dấu / là xe trên sân, sau là ô đã đỗ.
- **T16 và T25.** Từng lượt có 87 lệnh theo sáu chuỗi thắng và 37 lệnh thua. Thua đầy bãi ở lệnh 7/10/13/7 của 03/04/05/06, Chơi lại rồi thắng. 06 bắt đầu 0–5, thêm 6 thua với đỏ đỏ xanh dương xanh dương xanh lá xanh lá vàng. Nhánh thêm 8 đi tiếp, thắng ở lệnh 18. 01 có thêm ảnh khay sau khi nhả hết hàng ở `*-campaign-clip/parked.png`. Không lấy khay dự kiến trong lúc xe còn chạy để chấm ảnh. Kết quả cuối ổn định ở ảnh sau lệnh cuối và `complete-once`. Web không đếm callback nội bộ.
- **T18–20.** Direct kiểm canvas 640×308, 640×360, 1280×720 và 360×640 ở 01. 06 khi chờ đổi 390×648 sang 640×308 rồi trở lại. Xe ngang tiếp tục, xe chờ tự đỗ, chơi tiếp được. Iframe 390×700 cùng nguồn giữ canvas 390×648 khi viewport ngoài đổi 390×700 sang 405×755. Bấm nút fullscreen vào và ra, kiểm DOM và ảnh, kích thước CSS giả lập vẫn 390×648. 01 có lượt fullscreen 1920×1028 và bốn cỡ ở 05/06. Ảnh fresh-lobby, five, complete, six ghi sảnh mới, 5/6 (15/18), 6/6 (18/18) và sau reload. Hàng đầu đọc đủ trước cuộn, xuống thấy thẻ khóa 09–10, cuộn về đầu và chọn 01. Không tái hiện khuất hàng đầu của U2. So lại cả sáu kỷ lục sau reload cùng origin.

**Kiểm thêm T24 trên trang trực tiếp.** Lệnh `node Variants.mjs --run <Chrome|Edge> direct variants <SHA256>`. Xem `Chrome-direct-variants-1797449733485` và `Edge-direct-variants-1797449777113`. Kéo từ nền, giữ qua đổi tab rồi nhả trên xe, hoặc mô phỏng thiếu sự kiện nhả đều không khởi động giờ. Bấm mới nhận một xe. Sau nhả ở tab phụ, bấm ngay khi về được nhận. Lần bấm đầu Chơi lại trả 6/0, lần đầu Sảnh mở xác nhận. Chạm mô phỏng nhận một xe. Đây là ca bổ sung trực tiếp, không nhân rộng kết quả sang iframe.

**Bằng chứng 01 được 06 đối chiếu.** Xem `U3-W.md`, `summary.csv`, `frames.csv` và `Chrome-campaign*`, `Edge-campaign*` của Release. 06 dùng `Review01.cjs` ghi `Release-review.txt`, so hash ảnh đã lưu theo checks, đọc log tiến độ và tính lại khoảng thời gian. Mỗi trình duyệt 7 lượt, 93/93 kiểm tra của 01 đạt, không cộng vào lượt QA.

- **T07.** 01 chơi U2 ở origin thử 8694 rồi chuyển sang U3 cùng origin và hồ sơ. Mốc đầu Chrome-v1 và Edge-v1b, không dùng Edge-v1 mất focus. 06 đối chiếu từng bản ghi v1 trong năm lần đọc của mỗi `*-campaign-migrate/progress.ndjson`. V1 nguyên, v2 importedV1, 5 bản ghi giữ 3 sao, chưa có giờ, ảnh 5/6 và 15/18. Chơi 01 một rồi hai sao, Chrome 16,58 → 10,39 s, Edge 16,61 → 10,38 s. Sau tải lại vẫn giữ 3 sao cũ và giờ tốt hơn. 06 không tự chuyển hồ sơ vật lý.
- **T26.** 01 đo requestAnimationFrame có focus, 06 tính lại từng khoảng từ perf.ndjson. 05 tĩnh 120 khoảng mỗi trình duyệt và cỡ, 06 hoạt động 360. Cả 16 nhóm có trung vị 6,90 và p95 7,00 ms, không khoảng nào >10, >16,67 hay >33,33 ms. Max 05 là 7,10 ms. Max 06 là 7,20 ms trên Chrome, 7,30 ms trên Edge. Ở 05 so U2, p95 Chrome không đổi, Edge 640×308 giảm từ 7,20 xuống 7,00 ms, ba cỡ khác không đổi. Một lượt ngắn mỗi cỡ. Không suy FPS Unity, cấp phát C# hay mức cải thiện lâu dài. U2 không có màn 06 để so cùng cảnh.
- **Bấm dồn 05.** Lượt Chrome-web ban đầu của 01 còn xe 18, 19. Log `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade03/Burst05/Run.log` của 00 tái hiện 30/60 Hz, hai lệnh đều bị từ chối khi đã có 7 lệnh chờ, chọn lại thắng và ghi một lần. Không tính lượt đó là đạt, không kết luận kẹt xe. 06 dùng nhịp 880 ms dự kiến giữa hai lần bấm trong chuỗi, ghi thời gian thực ở moves.

**Đối chiếu ảnh và log của 06.** Bốn lượt full trả mã 0. 928 PNG, 496 lệnh theo chuỗi, 24 lượt thắng và 16 thua dự kiến. Không cộng thao tác thử focus, resize và đo lịch vào chuỗi. Xem `Audit.cjs`, `Audit.txt`, `Terminals.csv` (40 kết quả), `Diff.txt`. Đối chiếu hash từng PNG với photos.ndjson, sao trên thẻ kết quả, ảnh khởi tạo, lượt vào lại 01 và HUD. Bốn cặp ảnh sảnh sau cuộn về đầu trước/sau reload chênh tối đa 1 mức màu trên mỗi kênh, đọc cùng kỷ lục. Ở B đầu màn, vùng so rộng ban đầu bắt cả hiệu ứng rời nút Chơi lại ở y=115–125. So riêng dòng đồng hồ và số xe ở y=128–150 không đổi trước click. Đủ 24/24 trace hai tab A/B ở ba trạng thái. Từ mousedown tới ẩn 363–379 ms, ẩn 2266–2292 ms. Thời gian lấy ảnh lịch kết thúc muộn tối đa 71 ms so với mốc hẹn từ input. Lần khởi chạy đầu bị Git từ chối do chủ sở hữu clone khác phiên chạy trình duyệt. Dùng ngoại lệ đúng đường dẫn clone trong tiến trình thử, không đổi Git toàn máy.

**Console và giới hạn.** Tổng cộng 44 phản hồi trong bốn lượt full, đều HTTP 200. Mỗi lượt tải hai lần, không ngoại lệ JS. Lỗi Cache.put từng thấy ở U2 không tái hiện. Vẫn có 6 thông báo ERROR: Shader (CoreCopy, StencilDitherMaskSeed, HDRDebugView), 12 INVALID_ENUM, 4 INVALID_OPERATION drawBuffers và 2 cảnh báo framebuffer như U2 của 06. Có 1 cảnh báo JS_FileSystem_Sync mỗi lượt, AudioContext 45 ở Chrome trực tiếp và 46 ở mỗi lượt còn lại. Theo dõi với 01 ở mức P2 bằng cách tải, vào/ra fullscreen rồi reload và so console.ndjson. Không thấy vùng hồng, mất tiến độ hay lỗi cản trở luồng chơi trong các mẫu. Chưa xác định nguyên nhân đồ họa, chưa kiểm âm thanh bằng tai.

**Kết luận 06.** Chưa thấy P0/P1 trong phạm vi Web cục bộ đã kiểm. Không dùng kết quả CDP thay cho chơi tay, thiết bị thật, GPU khác, host công khai hay iframe khác nguồn. Không phát lại toàn bộ clip của 01. Đề nghị 00 xem xét kết quả U3-W, tiếp tục giữ ngưỡng sao PROVISIONAL khi thiếu mẫu người chơi.
