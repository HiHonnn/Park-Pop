# Park & Pop · Nghiệm thu Upgrade 05

## Bản tích hợp

- Worktree `C:/Users/hoang/.codex/worktrees/upgrade-05-integration/CarMatch`, nhánh `upgrade/05-integration`. [Tiến độ](UPGRADE_05_STATUS.md) và [ma trận QA](QA_REPORT.md).
- Nền U4 `f882634acb4af7ebd5a4e0f6a22b28d82fbe20a8` gồm nguồn Web `20c0d65` và báo cáo `ba27f9e`. Kế hoạch `2406bf8`, đèn Emission sau U4 `e16536c`. Giữ bản thử 2.000 ms trong checkout chính. U5 dùng Traffic.json 1.400 ms đã duyệt.
- Nguồn đã chạy kiểm thử và build Web `4748512a2651edcd3416300ecc594413a840b06b`. Kết quả Editor ghi tại `c2405d9`. Các commit sau nguồn Web chỉ cập nhật tài liệu.
- So với mốc Emission, chỉ sửa mã sản phẩm tại GameController, GameController.Time, GameHud, LobbyView, HudIcon và SfxPlayer. Scene Gameplay thêm chín tham chiếu. Giữ nguyên sáu màn, sao, tiến độ, hàng chờ 7, giới hạn 120 ms, Solver, Replay, camera, đèn, shader và template. Không push, phát hành hay nhập vào main hoặc develop. Không thay RC, R02, R03, BUF.

## Cách chạy thử

Mở [Web cục bộ](http://127.0.0.1:8795/) hoặc [iframe cùng nguồn](http://127.0.0.1:8795/embed.html). Nếu máy chủ đã dừng, chạy `Start-CarMatch.cmd` bằng Node.js có sẵn trong thư mục sau rồi giữ cửa sổ đó mở.

`E:/VNGGAME/CarMatch-Release/Builds/Upgrade05/4748512a2651edcd3416300ecc594413a840b06b`

Thư mục Web chứa player, cần HTTP hỗ trợ Brotli. Chỉ máy chủ loopback được dùng. Nên thử bằng hồ sơ trình duyệt riêng, giữ cùng địa chỉ khi tải lại.

1. Bấm Chơi, kiểm âm ở Tiếp tục. Đến màn 5, so tiếng lắc của xe bị chặn và tiếng chọn khi xe đã thông đường.
2. Mở Sảnh lúc xe đang chạy hoặc chờ. Thử Tiếp tục, sau đó Về sảnh. So khung và hai nút với bảng thua.
3. Thắng chậm rồi thắng nhanh và ngược lại. So thời gian từng lượt trên bảng với số sao tốt nhất ở thẻ màn.
4. Ở màn 6, bắt đầu chọn xe, nghe cảnh báo rồi xe ngang. Khi xe cuối phải đợi, kiểm tiếng thắng cùng lúc bảng xuất hiện.
5. Về sảnh, tắt âm rồi tải lại và thắng một lượt. Bật lại, kiểm âm khi chọn nhanh, ghép và chuyển màn trên loa người chơi.

## Giao diện và âm thanh

GameHud dùng lại khung bo, bóng và màu kem của bảng thua. Hàng đôi chia đều phần rộng sau khi trừ lề và khoảng cách. Bảng thắng chỉ giữ tiêu đề, ba vị trí sao, thời gian lượt và các nút hợp lệ. Tách riêng cảnh báo lưu lỗi. Màn cuối không có Màn tiếp. Loa nằm ngoài danh sách cuộn ở góc trên trái sảnh. Nhãn mô tả thao tác kế tiếp. Mặc định bật. Tắt dừng cả hai nguồn, bật có một click. Khóa `CarMatch.Audio.SfxEnabled.v1` độc lập với `CarMatch.Progress.v2`.

Chín WAV gốc nằm ở `Assets/_Game/SFX` của checkout chính, chưa có metadata lúc lấy. Sao chép nguyên byte vào `Assets/SFX` trên nhánh U5. PCM16 mono 44.100 Hz. Xem `sources.txt` và `import.txt` tại `Builds/Upgrade05` trong worktree tích hợp để tra SHA-256, GUID và số mẫu. Decompress On Load, nạp trước, không streaming. Một AudioListener, hai AudioSource 2D, không loop hoặc phát lúc tải. Dùng PlayOneShot, không tạo GameObject cho từng lần nhấn.

| Sự kiện | Điểm gọi trong GameController.cs hoặc GameController.Time.cs | WAV | Gain |
|---|---|---|---:|
| Hành động UI hợp lệ | Play, ChooseLevel, RequestExit, Resume, Restart, Next qua Restart, ReturnToLobby, ToggleSound qua Toggle khi bật | ui_click | 0,45 |
| Accepted | AcceptSelection sau khi nhận lệnh | car_select | 0,30 |
| Frame lắc đầu tiên | Shake khi iterator thực sự bắt đầu | car_blocked | 0,40 |
| Parked | Arrive đúng phiên, lần đầu của lệnh, bỏ qua xe tạo bộ ba | car_park | 0,22 |
| Matching | AdvanceMatch khi bắt đầu ghép | match_three | 0,60 |
| Warning | UpdateSignals theo chuyển pha | traffic_warning | 0,50 |
| CrossEnter | UpdateSignals khi xe thật sự qua đường | traffic_pass | 0,45 |
| ShowWin hoặc Hoàn thành | PresentState sau khi hiện bảng | level_win | 0,60 |
| ShowLoss | PresentState sau khi hiện bảng | level_lose | 0,60 |

`Assets/_Game/Scripts/Presentation/SfxPlayer.cs` quản lý gain. Không dùng thời lượng âm để thay đổi chuyển động. Hủy phiên dừng nguồn gameplay và giữ click điều hướng. Hộp xác nhận cho phép tiếng nút. Mất focus dừng tiếng. Replay im lặng.

## Kiểm thử Unity 6000.3.10f1

Bằng chứng ở `Builds/Upgrade05` trong worktree tích hợp. Từng phiên Editor chạy tuần tự. Để chạy lại dùng tham số trong `QA/Q/*.cmd.txt` với thư mục kết quả mới và đặt `CARMATCH_QA_EVIDENCE` trước Play Mode.

- `QA/Q0` có 6/6 Play Mode, 45 ảnh và 6 trace trước nâng cấp. `QA/S1` đạt 3/3 EditMode riêng. `QA/Q` đạt 428/428 EditMode và 56/56 Play Mode, không bỏ qua, 272 ảnh. Tăng 3 và 7 bài so với U4.
- Cùng 240 lệnh theo phiên, ID và thứ tự trong sáu ca đối chiếu. Bốn CSV trùng byte. G06_Waiting chênh 1 µs. P04 dùng nhịp click theo frame nên khác thời điểm và thứ tự xen kẽ giữa các loại sự kiện. Tám chuỗi P04 có cùng 124 lệnh và thứ tự đến ô. Bộ ghi đếm 32 ghép, 92 đỗ không ghép, 6 thắng và 4 thua.
- Cố định lịch 18 lệnh màn 6, bốn lượt 30/60 Hz bật/tắt âm cùng chốt tại 18.917.684 µs và cùng số sao. Xe ngang đợt đầu vào sau khi làn thông ở 7.273.399 µs. Không tăng số nguồn sau 10 lần chơi lại. Cảnh báo thiếu car_select do S11 chủ động gỡ clip trong fixture rồi khôi phục.
- DashboardCatalog giải 6/6 trong 87 lệnh. ReplaySession đi từng bước, tạm dừng khi xe ngang qua rồi thắng sau 18 bước, không phát hay ghi hồ sơ trong demo. Đã kiểm bằng batch, chưa thao tác cửa sổ Dashboard bằng tay.
- Đếm sự kiện sau điều kiện phát. Ca U5_S02_S08_S09 chạy cả PlayOneShot thật. Đầu ra Editor batch chưa đo, CHƯA NGHE.
- `Review.html` đặt ảnh xác nhận và thua cạnh nhau tại 1280×720, 640×308 và 390×648. Cùng chiều cao, chiều rộng và đường tâm từng cặp. Raycast thử cách mỗi cạnh 1 px phía trong và ngoài. Chữ nút loa khá nhỏ ở 640×308.
- Năm tệp Unity sinh hoặc ghi lại đã được lưu riêng ở `UnityAuto`, không đưa vào Git.

## Web và giới hạn build

Một lần gọi BuildPlayer từ git archive gồm Assets, Packages và ProjectSettings. Các tệp `source.txt`, `one-call.txt`, `UpgradeWeb.cs`, `Web.log`, `report.txt` và `build.guard` ghi nguồn, lệnh và kết quả. Chỉ scene Gameplay. Chín GUID và số mẫu sau nhập lại khớp nguồn. Báo cáo đóng gói có dữ liệu chín WAV. Không có assembly test hoặc Solver Editor trong 61 DLL sau khi loại mã thừa. Máy chủ chỉ đọc năm tệp đầu ra và trang iframe.

**Unity thoát 0, báo Succeeded với 7 lỗi và 0 cảnh báo.** Cổng kiểm 0 lỗi đã dừng trước khi tạo ZIP chuẩn. Mỗi tài nguyên AutodeskInteractive.shadergraph và TraceVirtualOffset.urtshader báo ba lỗi kiểu tài nguyên, thêm một DirectoryNotFoundException khi Unity Pipeline kiểm DLL Roslyn. Trước BuildPlayer cũng có lỗi nhập ShaderGraph và phân giải assembly.

Đã tái hiện tại `PathAudit/` bằng Mono đi kèm Unity. Ba tệp trùng byte ở hai bản sao. Đường dẫn 261, 262 và 268 ký tự đều ném DirectoryNotFoundException. Đường dẫn 193, 194 và 200 ký tự đều đọc được. 5/5 DLL khớp manifest CHECKSUMS. Hai shader có artifact ở đường dẫn ngắn của Q0. Dùng thư mục nguồn ngắn như `E:/VNGGAME/CarMatch-Release/Builds/Upgrade05/Src` ở lần build được phép kế tiếp.

Giữ zip.ps1 gốc. Tệp `Diagnostic-CarMatch-Upgrade05-4748512.zip` tạo riêng bằng diagnostic.ps1 để kiểm đúng năm tệp gốc, đối chiếu SHA-256 qua ZIP và HTTP. Cùng cách đóng gói U4, kích thước 16.010.500 byte, tăng 223.162 byte (+1,41%) từ 15.787.338 byte. SHA-256 `E9DF798D7E8B9EA2C99932161C4F9BAAE72AAB9930F5053C5388FCAAADF95496`. Không build lần hai khi gói chạy được và mã cùng tài nguyên game không đổi.

## Nghiệm thu trên trình duyệt

Dùng Chrome 159.0.8154.60 và Edge 159.0.4402.55, mỗi trình duyệt thử trực tiếp và iframe cùng nguồn 390 × 700. Hồ sơ thử riêng. Bốn thư mục trong `E:/VNGGAME/CarMatch-Release/Builds/Upgrade05/Checks` theo thứ tự của các bảng dưới đây là `Chrome-direct-D03`, `Chrome-iframe-D04`, `Edge-direct-D05` và `Edge-iframe-D05`. Thử lại tắt âm trên đúng hồ sơ từng lượt.

| Môi trường | Thắng | Khung hình làn | Đỉnh PCM | Tắt sau reload | Dạng sóng riêng / đoạn sau lọc |
|---|---:|---:|---:|---:|---:|
| Chrome trực tiếp | 6/6 | 156 | 0,2300 | 13,141 giây | 288/304 |
| Chrome iframe | 6/6 | 211 | 0,2797 | 13,397 giây | 285/304 |
| Edge trực tiếp | 6/6 | 150 | 0,2251 | 13,312 giây | 282/305 |
| Edge iframe | 6/6 | 250 | 0,2251 | 13,397 giây | 284/306 |

- Ghi nhận cả ba mức sao trên màn 1, thử thua màn 3 và 6, kiểm ID 8 và 6 ở lượt bảy, thắng màn cuối, fullscreen và thoát, cuộn, thẻ khóa, xác nhận, Retry, Next và tiến độ sau reload. 12/12 lần nhả chuột ở tab khác không tự chọn xe hoặc phát âm. 16 ảnh trong `panels-U5.csv` có độ lệch hai vùng nền màu bằng 0 px. 767 khung làn, không thấy điểm ảnh xe tràn ra ngoài tại hai mép đo. Xem `edges-*.html` và CSV bên cạnh.
- D01 ở màn 4 gửi xe 17 khi còn bảy lệnh. Phân tích 17 lệnh trước có tám lần đỗ và hai nhóm đã ghép xong. Nhóm ba mới bắt đầu khoảng 117 ms, chưa đủ 380 ms. Lệnh bị từ chối đúng giới hạn. Các lượt sau cách lần bấm ở màn 4–5 khoảng 860 ms để hoàn tất chuỗi. Giữ nguyên dữ liệu D01, D02 bị ngắt. D03 gặp EEXIST do trùng tên ảnh khi reload. Đoạn sau dùng lại hồ sơ D03. `Chrome-direct-D03-joined/Source.txt` ghi nguồn ghép hai tập log, bản gốc còn nguyên. Các lượt khác dùng hậu tố `-mute`.
- `audit.mjs` ghi 17/21 đạt trong mỗi tổ hợp. Bốn cờ không đạt được giữ nguyên. Một cờ là mất click đầu. Ba cờ đếm chọn, kết quả và bật lại dùng số start thô của Web Audio. Kiểm bằng thời điểm stop, offset và PCM cho thấy nhiều node bị thay thế ngay. Không có bằng chứng phát hai âm cho một nút. Không đổi kỳ vọng để lấy PASS.
- Mỗi lượt chính ghi 609 start thô. Mỗi Chrome có 304 stop tức thì, Edge có 303 và 302. Mỗi lượt có một offset vượt clip. Ở Edge có đoạn rất ngắn bị thay giữa chừng, chi tiết kiểm chéo nằm trong [QA_REPORT](QA_REPORT.md). Có 125 lệnh chọn và một lần chặn, 9 bảng thắng và 2 bảng thua mỗi lượt. Không có đuôi âm cũ sau các lần ẩn hoặc hủy đã đo.
- Console của từng lượt chính có 3 dòng ERROR Shader, 6 INVALID_ENUM, 4 INVALID_OPERATION, 2 thông báo framebuffer, 8 chuỗi AudioContext trước tương tác và 2 JS_FileSystem_Sync. Các nhóm này từng có ở U4. Không thấy Cache.put trong bốn lượt chính, không suy ra đã sửa lỗi cache của U4. Không thấy ngoại lệ JS, lỗi giải mã clip hay lỗi HTTP trong các phép kiểm mạng.

### Gọi, đo và nghe

**Tiếng Chơi đầu tiên còn phụ thuộc thời điểm.** Với hồ sơ mới và click khoảng 52 ms, cả bốn lần vào sảnh nhưng không nghe click đầu. AudioContext ban đầu suspended. Lúc Unity mở lại, offset lần lượt 3,979 / 3,720 / 3,804 / 3,802 giây, vượt clip khoảng 0,1 giây. Nút Tiếp tục phát được trong cả bốn. Thử độc lập giữ 250 ms trên hồ sơ mới, bốn lần đều đo được click Chơi. Xem `*-Hold250/hold-mix.json`. Không thay chính sách autoplay hay phát bù.

Bảng sau ghi số dạng sóng nhận được bằng phép đo gốc sau khi loại start dừng ngay hoặc vượt offset. Xem `all-four.json`. Bộ đo lấy PCM 48 kHz qua nhánh AudioWorklet sau gain, không cưỡng bức resume. Đối chiếu nguồn >0,52, tín hiệu >0,42 và gain >0,006. Cột gọi thể hiện hành động dự kiến mỗi lượt chính sau khi đối chiếu lượt chơi. Âm chồng hoặc bị ngắt có thể không đủ ngưỡng. Không suy ra mọi lệnh đều nghe được.

| Âm | Gọi | Chrome | Chrome iframe | Edge | Edge iframe | Nghe bản ghi |
|---|---:|---:|---:|---:|---:|---|
| ui_click | 33 | 32 | 32 | 32 | 32 | Có tiếng ngắn ở nút sau Chơi |
| car_select | 125 | 114 | 112 | 110 | 111 | Âm ngắn, phân biệt được với chặn |
| car_blocked | 1 | 1 | 1 | 1 | 1 | Trầm, ngắt hai nhịp |
| car_park | 90 | 87 | 85 | 84 | 85 | Nhẹ hơn tiếng ghép |
| match_three | 35 | 35 | 35 | 35 | 35 | Cụm nốt đi lên rõ khi bấm dày |
| traffic_warning | 5 | 5 | 5 | 5 | 5 | Hai nốt báo trước |
| traffic_pass | 5 | 3 | 4 | 4 | 4 | Tiếng xe lướt rõ, có lần bị ngắt do rời trang hoặc mở bảng |
| level_win | 9 | 9 | 9 | 9 | 9 | Nhạc hiệu đi lên |
| level_lose | 2 | 2 | 2 | 2 | 2 | Nốt đi xuống, vẫn rõ khi sát tiếng đỗ |

Đã nghe bốn `highlights.wav` trong thư mục `*-audit` của từng lượt, gồm chín trích đoạn thực và đoạn chọn nhanh. Cũng đã nghe đoạn có cảnh báo, xe ngang và một đoạn âm tắt. Khi nghe lại không thấy vỡ rõ, số mẫu clipping và khối bị mất đều 0. Tắt và reload không có lệnh phát, peak 0. Bật lại đo được 15/15 tiếng và reload thêm một click. Giữ các gain đã ghi. Đây là nghe bản ghi trình duyệt, **CHƯA NGHE qua loa vật lý của chủ dự án**.

### Bằng chứng mở nhanh

Từ `C:/Users/hoang/.codex/worktrees/upgrade-05-integration/CarMatch/Builds/Upgrade05/`, mở `Review.html` xem 24 ảnh Editor và Web, gồm so sánh trước và sau, nút loa bật/tắt, thắng 1–3 sao và màn cuối. Nghe `WebReview/highlights.wav` của Chrome trực tiếp. Trong Checks, ảnh `star1.png`, `star2.png`, `win1.png`, `completed-390x648.png`, `completed-lobby.png` nằm dưới từng lượt. Lượt Chrome trực tiếp có 00:17,95 / 00:11,64 / 00:05,04 tương ứng một, hai và ba sao màn 1. Sao vàng trên nền thẻ gợi ý vàng ở màn 6 đã hoàn thành có độ tương phản thấp, vẫn thấy đường viền và tổng 18/18.


**P06 · Hồ sơ cũ.** Chrome trực tiếp trên loopback riêng 8796 dùng U2 đã build để tạo hồ sơ v1, sau đó phục vụ nguyên năm tệp U5 cùng origin. `Chrome-direct-Legacy05` và `Chrome-direct-Upgrade05` lưu bằng chứng. 5 màn đã thắng, 15 sao được giữ, mở màn 6. Không tạo thời gian giả cho thành tích cũ. Bảng màn 1 hiện 00:18,30 một sao rồi 00:12,19 hai sao. Sau reload còn bestTimeCs 1219, bestTimeStars 2 và preservedStars 3. Hồ sơ v2 mới kiểm riêng qua reload ở cả bốn tổ hợp.

## Kết luận

U5-W ở mức PARTIAL do bảy lỗi Editor lúc build và mất click đầu khi bấm nhanh trên hồ sơ mới. Bản chơi thử cục bộ dùng được ở cả bốn môi trường. Chưa kiểm loa vật lý, thiết bị khác, iframe khác nguồn hay host công khai. Không thay đổi chính sách âm của trình duyệt, không phát bù. U5-END hoàn thành bàn giao với các giới hạn này. Tra SHA chốt trong `Builds/Upgrade05/HANDOFF.txt` hoặc chạy `git log -1 --format=%H -- Docs/UPGRADE_05_STATUS.md` tại nhánh bàn giao.
