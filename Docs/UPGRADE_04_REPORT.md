# Park & Pop · Upgrade 04 · Phương án A

**Đã nghiệm thu cục bộ ngày 17/12/2026.** [Bảng tiến độ](UPGRADE_04_STATUS.md) · [Yêu cầu](CARMATCH_UPGRADE_04.md) · [Ma trận QA](QA_REPORT.md).

[Chơi ngay](http://127.0.0.1:8695/) · [Iframe](http://127.0.0.1:8695/embed.html) · [79 tệp minh họa](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/index.html) · [Tua từng khung](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/Frames.html) · [Clip trái](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/U4-Left.apng) · [Clip phải](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/U4-Right.apng) · [WebM Chrome](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/Chrome-campaign-clip/traffic.webm) · [WebM Edge](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/Edge-campaign-clip/traffic.webm)

**Kết quả** · Đã hoàn tất 9 task hình ảnh và kiểm chứng, U4-S bỏ theo phạm vi. Đạt 425 EditMode, 49 Play Mode và 4 lượt QA Web chính, dùng một bản build. Không phát hiện lỗi P0/P1 ở phạm vi đã đo. Còn P2 về cache tài nguyên và giới hạn nhìn sọc ở khung nhỏ. Không nhập vào develop hoặc main, không push hay phát hành.

| Mốc | Commit |
|---|---|
| Nền Upgrade 03 | `855804787585ec2c29eeeaedbe55aecefaaeab40` |
| Kế hoạch riêng và U4-00 | b1b74c0 và 1c71353 |
| Mã hình ảnh tích hợp | `65b0452d3e50298c4caadaee68b84591caba7a43` |
| Hai bộ test Unity | `87493bbc2416a70ca30d7eba42007f3515c227a5` |
| Nguồn Web | `20c0d656169ff6cf81ec832ef21587625d8df3ec` |
| Báo cáo QA Web | 82a89f49e2a294e22b73027ced0b211d7348664b → bad73dab72ae98045f21fd179df2598784f3bea4 |

Các commit sau nguồn Web chỉ cập nhật tài liệu. Bảng tiến độ ghi commit báo cáo. SHA cuối và kết quả rà soát nằm trong [Final-audit.log](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/Final-audit.log).

## Phạm vi và cách đối chiếu

Đợt này chỉ thay hình ảnh. U4-S, S01, S02, S03 và S04 đều **SKIPPED_BY_SCOPE**. Không đưa WAV, nút loa, âm mẫu hay ảnh tham chiếu vào trò chơi. Không nghe thử âm thanh. Giữ nguyên thời gian, luật, sáu màn thật, điểm sao, hồ sơ và Solver của 03.

- Nhánh `upgrade/04-integration` có nền `855804787585ec2c29eeeaedbe55aecefaaeab40`. Đã kiểm tổ tiên Web 03 `030010f42d5a6d8036e0461f804fa3229bd6d51a` và đối chiếu Assets, Packages, ProjectSettings. Không dùng kết quả chạy 03 thay cho nghiệm thu 04.
- Khi bắt đầu, thư mục giải nén không tồn tại. Đã đọc toàn bộ kế hoạch ở Docs của checkout chính, đưa riêng kế hoạch vào nhánh 04 tại b1b74c0 và dùng tám tệp đính kèm của người giao việc. Đã tập hợp bản sao trong `E:/VNGGAME/CarMatch/Builds/Upgrade04/Input/`. Bảng References.csv ghi kích thước và SHA-256 từng ảnh. Ảnh 01–03 cho thấy nền tối và tiêu đề lệch trên thẻ khóa, 04 cho thấy quầng vàng, 05 cho thấy nền sao kết quả, 06 cho thấy chữ sát HUD, 07 là vạch đỏ cũ, 08 là mẫu sọc.
- Bằng chứng của 00 ở `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/`. Đường dẫn theo nhóm, ví dụ `Presentation/C`, tính từ `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade04/C`. Các tệp đo và bản thử thuộc Builds hoặc thư mục tạm, không đi theo Git.
- Bốn bản làm việc đầu tiên lấy cùng SHA 1c71353. HUD và phần vẽ thanh chắn có tệp riêng. Cả hai dùng cách dựng hình sẵn có. Đèn do bộ sinh Art quản lý. Phần cắt giới hạn trên xe giao thông.

## Cửa sổ hai đầu làn · U4-C

Đối chiếu 1c71353 → bec2a45, tích hợp d904307. Ở 1280×720, bản 03 bắt đầu với 1.673 điểm ảnh khác nền bên ngoài và còn 924 khi vào nửa xe. Lượt thử Slice đã che thân xe nhưng còn 381 điểm ảnh ở mốc nửa xe do bóng. Đã loại phương án này.

- Camera trực giao của sân chỉ nghiêng quanh X. BoardView lấy hai mép trong từ bounds của chính mặt đường. CrossingClip chiếu trước đỉnh của các phần cứng của xe ngang lên trục làn. Khi mép đi qua một bộ phận, cắt tam giác và nội suy pháp tuyến cùng UV, dùng lại bộ đệm mesh. Khi nằm trọn trong sân, trả về mesh nguồn. Có đường dự phòng cho hình trụ và hộp Unity nếu player không cho đọc mesh.
- Bóng tiếp xúc cắt cùng xe. Khi cần, bóng do đèn chiếu dùng mesh đổ bóng riêng cắt theo tia sáng. Sát mép, material riêng tắt pass DepthNormals để tránh SSAO tràn qua viền. Không dùng hai mảng màu phủ nền, không thay alpha hay tỉ lệ toàn xe. Giữ nguyên tọa độ theo tiến độ của 03, thời điểm đóng và mở do điều phối giao thông sẵn có quyết định.
- Unity Editor PC, Presentation/C/Before và C/Mobile. Dù tên thư mục là Mobile, log EDGES ghi **PC**. Có 56 cặp ảnh bật và tắt renderer ở cùng thời điểm, 28 mẫu theo chuỗi và 6 mẫu ép đường dự phòng. Tại 7,000000 s đóng, 8,400000 s mở trong lượt không phải chờ thông đường. Lượt xe cuối chờ đạt cùng 18,917684 s ở 30 và 60 Hz.
- Đo độc lập C04.csv, bỏ đúng 1 px sát biên. Tổng số điểm ngoài biên khác nền trong 56 cặp từ 21.357 còn 52 (15 trái, 37 phải), chênh kênh lớn nhất 1/255. Tại 390×648, cùng điểm (370,342) lệch từ F4E9D8 sang F5EAD8 ở cả hai bản ngay khi xe ở giữa đường. Xem control390.csv. Không gọi đây là chênh lệch bằng 0. Trong 10.067 điểm phía trong có độ tương phản gốc trên 60, không điểm nào biến mất. Có 1.889 điểm thay đổi trên 3 mức khi cắt và xử lý bóng. Ở giữa đường cả năm kích thước không có điểm tương phản cao đổi trên 3 mức.
- Các số trên là thử riêng C. Nghiệm thu trên hình tích hợp và gói Web được ghi riêng.

## Đèn, sảnh và thanh chắn

- Đèn · 38862af rồi 1b88fdc, tích hợp 8f9abc2. Tọa độ Z cũ của tâm quầng là 0,3305, mặt kính ở 0,373. Texture cũ đã có màu vàng. Dùng cùng neo cục bộ với kính, nâng mặt sáng 0,002 theo Y và giữ phần đuôi trên mesh riêng. Vật liệu kính xanh xám giúp đọc trạng thái tắt trên nền nhỏ. Không đổi đèn xe ngang. Xem ArtAsset/BeforeOn.png, AfterOn.png, AfterOff.png, AfterGrid112.png, VerifyFinal.log và AfterPixels.txt.
- Art kiểm năm màu × bốn hướng, rung, rẽ, chờ, phanh, đỗ và dồn. So ảnh màn 5 ở 640×308 khi chỉ tắt đèn trước, mỗi đèn của ba xe sẵn sàng có 5–6 pixel chênh ít nhất 20 mức ở một kênh RGB. Hai bảng băm Pass1.txt và Pass2.txt trùng nhau trên 84 tệp. Giữ nguyên 43 tệp meta cũ, 58 fileID và 83 giá trị minMaxState. Prefab đổi đúng ba tham chiếu. Prefab có sửa tay ở checkout develop được giữ riêng.
- Sảnh · 966b65f → 537b7cb. Hai hàng căn theo mặt nút, khóa đứng riêng. Sao vàng và sao rỗng dùng chung đường viền hình học, đổi màu viền và lòng. Bỏ kỷ lục, mục tiêu và nền sau sao trên thẻ. Popup giữ thời gian, kỷ lục, animation và sao của lượt vừa chơi. Huy hiệu tổng sao vẫn có nền. Thông báo dựa vào khoảng trống dưới bóng HUD. Xem UI/geometry.log và UI/compile.log.
- Thanh · a073cd7 → f02ef7a. ParkingBayView vẽ hai nhóm tam giác có cạnh chung, màu #E94D48 và #FFF9ED tại tâm vạch dừng, không thêm collider. Đo ngoại tuyến 125 chiều rộng lẻ từ 7 đến 255. Sân 9 cột dùng 42 đỉnh và 40 tam giác, chu kỳ 0,892 ô, góc khoảng 42°. Xem Stripe/Geometry.csv. Các phép đo ngoại tuyến chỉ kiểm hình học.

## Kiểm chứng bản tích hợp

**Hình trước** · QA/Q0/Before/Run01, ada3ca2 có cùng mã game với 8558047. Unity 6000.3.10f1 chạy 850 khung, 3.501 kiểm tra của công cụ chụp, 191 PNG khớp metadata, exit 0. Bảy hồ sơ gồm mới, qua một màn, hỗn hợp, qua năm, hồ sơ cũ, bảo lưu và hoàn tất. Trong lúc lập chỉ mục, UnityEditor.Search.SearchDatabase báo ArgumentOutOfRangeException ở Q0 và bản thử V. Stack nằm trong Editor, chụp ảnh và kiểm chứng vẫn hoàn tất. Đây là lần chạy công cụ ghi hình riêng, không cộng vào số test của Unity Test Framework.

**Hình sau** · 8f9abc2 đã có đủ thay đổi nhưng bản thử V/InitialMobile còn bóng phía trái ở 1280×720, chênh tối đa 8/255 tại mốc vào 25%. Đã dừng trước Web, lùi biên đổ bóng từ 0,08 lên 0,15 ô tại 3fb54e7 và tích hợp 65b0452. Chỉ đổi hằng số cho hình chiếu bóng và chú thích. So tệp Assets của 3fb54e7 và 65b0452 không có khác biệt.

- Presentation/V/Edges và V/WebQuality dùng cùng probe, 172 cặp mỗi cấu hình. Editor liệt kê chất lượng PC. Lượt thứ hai gắn Mobile_RPAsset tạm thời trong Play Mode, đã xác nhận pipeline thực trong Probe.log. Không đổi ProjectSettings. Mỗi lượt gồm 56 cặp tĩnh và chuyển trạng thái, 28 mẫu khung phim hai mép, 82 mẫu dày cách 4 ms và 6 ca ép primitive không đọc được. Biên lấy theo mặt đường từng khung. Không phát hiện phần thân, bánh, quầng hay bóng nhìn thấy ngoài sân. Độ lệch kênh ngoài biên cao nhất còn 1/255 ở cả hai lượt. Không xem là mọi pixel giống nhau.
- VFinal.csv so 56 cặp PC với 03. Còn 54 điểm khác ngoài biên (15 trái, 39 phải). Riêng sáu mốc 640×308 đều bằng 0. Không mất điểm nào trong 10.067 điểm tương phản cao phía trong. VMobileFinal.csv so Mobile RP trước và sau khi lùi bóng, giữ nguyên màu 10.354 điểm tương phản cao. Mẫu xe giữa làn cũng có sai khác một mức trên viền. Kết quả đã giữ riêng trong InitialPC, InitialMobile và hai thư mục đo lại.
- V/ui.log ghi ở 1911×870, bóng HUD kết thúc hàng 114, chữ bắt đầu hàng 125, sân từ 190. Ở 640×308, ba mốc tương ứng là 44, 49, 67. Thanh sọc chiếu khoảng 2,85 px, có hai hàng pixel rõ tại 640×308. Không tăng thêm vì xe đang đi sát vạch. Ảnh Draining và DrainingLarge cho thấy xe đi trước thanh, đèn và thân không bị sọc cắt.
- V/Edges/events.csv ghi xe cuối nhận lệnh tại 16,53 s, chờ ở 17,685715 s, đi tiếp ở 18,073399 s, đỗ ở 18,917684 s. Chốt 18,92 s sau khi làm tròn tại 30 và 60 Hz. Không suy ra trạng thái thắng từ vị trí khuất của xe ngang.
- Dùng [bộ ảnh](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/index.html) và [thanh tua từng khung](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/Frames.html) trên máy kiểm thử. Before.apng và U4-Full.apng có 87 khung ở 60 Hz. U4-Left.apng và U4-Right.apng dùng 14 và 15 khung ở 6 Hz. Đã so CRC và dữ liệu ảnh nén từng khung với PNG gốc. Clip lấy từ Unity Editor, không nội suy khung và không đổi tiến độ trong trò chơi.

## Hồi quy Editor · U4-Q

- Solver/V14-65b0452d · Unity 6000.3.10f1, D3D11. So 401/401 tệp nguồn với Git và 18/18 tệp thử bên ngoài. Dashboard Solve All giải sáu màn với 6 + 9 + 12 + 18 + 24 + 18 = 87 lệnh logic. Replay trong Play Mode thắng màn 06 sau 18 lệnh, thắng mỗi biến thể 07 có và không có lịch sau 3 lệnh. Ở lượt thử riêng, Pause khi xe thứ hai đợi giữ nguyên bốn khung, Next Step đợi đường mở ở 8,4 s và hoàn thành bước hiện tại, không nhận lệnh thứ ba. Restart đưa lịch về đầu. Bốn cặp hash lưu trùng, kho thử có 0 lượt đọc và 0 lượt ghi. Clip.csv xác nhận chiều rộng mặt đường thay đổi từ 8,976 sang 6,976 ô, camera thích ứng. Xem Solve-6.csv, Replay.csv, trace.txt, Waiting06.png, Dashboard.png.
- QA/Q-65b0452/Suite · trên 87493bb chỉ thay hai tệp Play Mode. GameplayTests kiểm ngưỡng 3.000 đơn vị 1/100 giây trong cấu hình mặc định của màn 07 thay cho nhãn đã bỏ. LobbyProgressTests kiểm ba sao, viền và màu lòng, khóa và nhãn, giữ kiểm tổng sao và thành tích. Không thêm probe vào hai lượt suite. XML ghi 425/425 EditMode và 49/49 Play Mode đạt, không skip, tên từng ca khớp 03. T04_T16_T17 xác nhận xe 17 đỗ đúng 18.917.684 µs ở cả 30 Hz, 60 Hz và khung dài.
- QA/Q-65b0452/After · dùng đúng mã công cụ chụp của Q0, SHA-256 1FA24C2648A31B2BEA19D0523AF9D60E1A06838B0E4273310F347C060DE3B855. Editor Search có cùng ngoại lệ khởi tạo ở lần chụp. Probe hoàn tất 850 khung, exit 0. Số phép kiểm nội bộ giảm từ 3.501 xuống 3.237 do ít hơn 219 nhãn BestTime, 6 Legacy và 39 Hint. Danh sách test Unity giữ nguyên. Đối chiếu độc lập uiAudit.log trên 191 cặp khớp hồ sơ, thứ tự, pha, thời gian và điểm. Trong 480 phép đo tiêu đề sảnh, độ lệch tâm tối đa theo rect từ 18,42 px xuống 0,005 px sau làm tròn tọa độ. Ở 1911×870, dòng nhắc lẫn dòng cảnh báo dịch tâm xuống 11,26 px. Màn 6 giữ mốc 6,99 s báo, 7 s đóng, 8,4 s mở. Nếu có xe đã vào, xe ngang chờ tới 7,314357 s, đường mở lại 8,714357 s.

## Bản chơi cục bộ · U4-W

[Chơi trực tiếp](http://127.0.0.1:8695/) · [Thử iframe cùng nguồn](http://127.0.0.1:8695/embed.html) · [Gói ZIP](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/CarMatch-Upgrade04-20c0d65.zip) · [Biên bản Release](file:///E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/U4-W.md)

00 duyệt mã **20c0d656169ff6cf81ec832ef21587625d8df3ec** sau khi kiểm 425/425 và 49/49 cùng chữ ký cây Assets, Packages và ProjectSettings. 01 trích 401 tệp qua git archive, dùng công cụ đóng gói riêng trong bản thử. BuildPlayer gọi **một lần** bằng Unity 6000.3.10f1. BuildReport thành công trong 14 phút 31,89 giây, 0 lỗi, 0 cảnh báo. Chỉ đưa Gameplay vào player. ZIP 15.787.338 byte, SHA-256 `A21EB2124A68E4D05F3E36AF9505C72C612C9935D0AD76D168C690EA4283CCBA`.

- 00 kiểm Web-checked.log, 06 kiểm W-20c0d65/PackageReview.md. Năm tệp trong ZIP, thư mục Web và phản hồi HTTP khớp. Brotli, MIME, WebAssembly.validate, sáu JSON màn và hai bảng cấu hình đạt. Không phát hiện dữ liệu thử 07, bộ test hay Solver trong runtime. Không đóng gói tài liệu, ảnh mẫu hoặc thêm âm thanh.
- Nếu máy chủ đã dừng, chạy [Play-U4.cmd](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/Play-U4.cmd) trong Builds/Coordination/Upgrade04 trên máy này. Cần Node.js và thư mục Release còn nguyên. Trình mở kiểm năm tệp trước khi mở URL, chỉ khởi động host nếu cổng từ chối kết nối. Giữ cửa sổ đang chạy host trong lúc chơi. Để mở thủ công từ PowerShell khi cổng trống, chạy lệnh dưới đây, rồi mở một trong hai liên kết trên.

```powershell
node "E:/VNGGAME/CarMatch-Release/Builds/Upgrade04/20c0d656169ff6cf81ec832ef21587625d8df3ec/host.mjs"
```

## Kiểm trên trình duyệt · 01

Dùng Chrome 159.0.8154.60 và Edge 159.0.4402.55 trên Windows, điều khiển tự động bằng chuột và tab trình duyệt. Kích thước cửa sổ được mô phỏng trên máy tính. Mỗi trình duyệt có 134/134 điểm đối chiếu trạng thái trong 11 nhóm cuối. Đây là các điểm kiểm trong hành trình chơi. 00 đối chiếu thêm BrowserAudit.log, summary.csv, verify.txt, visual.txt, close.txt, các tệp checks.ndjson và progress.ndjson.

| Mục | Kết quả đã đo |
|---|---|
| Sảnh và kết quả | Bốn trạng thái thẻ, popup 1–3 sao, màn 3 và hoàn thành 6. Độ lệch vùng chữ Màn 1, 6, 10 ở 360×640 lần lượt −0,4, +0,4 và −0,1 px. Thẻ vàng đã thắng dùng viền nâu phân biệt lòng vàng. |
| Đèn | Lượt Chrome đầu dùng sai ví dụ xe bị chặn ở màn 1. Xe 1 và xe 0 đều đi nên khay nhận hai xe. Giữ log lỗi và kiểm lại trên cùng gói. Màn 5, xe 4 bị xe 1 chắn. Thử chọn 4 không đổi sân, chọn 1 mở lối, 4 sáng rồi đi và đỗ sau 1. Chrome-retest-lights và Edge-campaign-lights đạt 10/10 mỗi bên. |
| Đường | Sọc rõ 2, 4, 8, 5 hàng pixel lần lượt ở 640×308, 640×360, 1280×720, 360×640. Hai mép có sáu mẫu xấp xỉ 25/50/75% mỗi trình duyệt. Chênh tối đa 0 ở bốn cột ngoài mép được đo khi thanh hiện. Không ngoại suy ra toàn bộ khung. Xem chrome-edges.html, edge-edges.html và hai tệp traffic.webm. |
| Cửa sổ và nhập | Qua resize, modal, đổi tab, fullscreen, restart ở mỗi mép. Fullscreen tại mép dùng viewport 640×360 mô phỏng. Đã thử fullscreen 1920×1080 riêng, canvas 1920×1028, trực tiếp và iframe. Iframe 390×700 có canvas 390×648. Cuộn 5/6 và 6/6, dừng, cuộn lên và chọn lại 1. Mỗi trình duyệt có 5 trace nhả chuột ở tab khác trực tiếp và 5 trong iframe. Hover không tự chọn. Chrome mất focus ngoài kịch bản hai lần, công cụ đưa tab lên trước khi bấm. |
| Luật và lưu | Cả hai đạt 18/18 sao sau sáu màn, giữ hồ sơ sau reload. Lượt thứ bảy màn 6 chọn 8 ghép [0,4,8], còn [1,5,2,3]. Chọn 6 thua, còn 11 xe. Web kiểm màu khay và thứ tự lệnh, ID nội bộ kiểm trong Editor. Hồ sơ v1 thử trên origin riêng giữ 5 màn, 15 sao khi nhập. Chơi lại một và hai sao không làm mất ba sao bảo lưu. |

### Console và giới hạn

- So với 03, vẫn có ba dòng ERROR: Shader của CoreCopy, StencilDitherMaskSeed, HDRDebugView và sáu INVALID_ENUM mỗi lần tải. Nhóm chính và iframe có tám INVALID_OPERATION và bốn cảnh báo framebuffer khi có hai chu kỳ fullscreen mỗi nhóm. Chưa thấy shader hồng, lỗi che sân, mất dữ liệu, kẹt xe hay ngoại lệ JavaScript. Còn thông báo AudioContext trước tương tác và JS_FileSystem_Sync. Phương án A không đánh giá nghe.
- Cache.put() báo NetworkError với Web.data.br ở cả hai trình duyệt. Trong lượt kiểm riêng bằng hồ sơ mới, 03 và 04 cùng tái hiện trên cả Chrome và Edge. Cả tám lượt vào được sảnh. Mỗi lần tải lại 04 có thể phải nhận lại 5.694.422 byte dữ liệu nén. Chưa xác định nguyên nhân. Đã kiểm độc lập dữ liệu tiến độ sau tải lại, không thấy mất hồ sơ. Xem compare.txt và hai tệp cache.ndjson.
- Đây là kiểm thử trên máy tính, mạng loopback và iframe cùng nguồn. Chưa kiểm trên điện thoại thật, GPU khác, iframe khác nguồn hay máy chủ công khai.

## Kiểm độc lập · 06 và 00

06 dùng chính ZIP của 01. Bằng chứng nhỏ tại [QA Web](file:///E:/VNGGAME/CarMatch-QA/Builds/Upgrade04/W-20c0d65/) và bốn lượt đầy đủ tại [thư mục Runs tạm](file:///C:/Users/hoang/AppData/Local/Temp/CarMatch-U4W-QA-20c0d65/Runs/). Nếu cần lưu dài hạn, giữ các thư mục bằng chứng cùng cấu trúc đường dẫn vì các chỉ mục ảnh dùng tệp cục bộ. Bằng chứng trên ổ tạm có thể bị Windows dọn.

- Browser06.csv và Independent.log ghi mỗi tổ hợp Chrome/Edge × trực tiếp/iframe có 124 lệnh, trong đó 87 lệnh cho các chuỗi thắng, 37 lệnh cho các chuỗi thua. Đã đối chiếu 116 trạng thái chuẩn bị bàn từ bốn lượt. Có 24 trace giữ chuột, nhả ở tab khác và trở lại, gồm trước lượt đầu, khi xe ngang đi qua và khi mở hộp thoại. Không phát sinh lệnh tự động. Hồ sơ 18/18 sao được giữ sau tải lại ở 4/4 lượt.
- Giữ riêng Edge-direct-full-1797491873194, công cụ bấm Màn tiếp sớm khi xe chưa đỗ xong. Không tính lượt này vào kết quả. Ở Chrome trực tiếp, ảnh thứ 285 chụp lúc xe đỏ vẫn đang trên đường. Không dùng ảnh chuyển động đó để kết luận khay đã ghép. Ba lượt còn lại và cả hai ảnh parked.png của 01 xác nhận BBGY khi đã đỗ.
- 06 kiểm 206 khung quanh mép. Trong 148 khung có thanh chắn, không thấy thay đổi màu ngoài mép ở vùng đo so với khung đối chứng. Ba trong bốn lần tải lại của QA báo lưu được cache. Edge trong iframe báo lỗi lưu lại. Hai hồ sơ đo sao riêng cũng gặp cảnh báo. Lưu tiến độ và lưu tệp Web.data.br là hai phép kiểm khác nhau.

## Gợi ý chơi thử

1. Chọn **Chơi**, mở sảnh. Xem nền vàng khi màn chưa thắng, ba vị trí sao, tâm tiêu đề và khoảng trống với ổ khóa. Sau một lượt chậm, chơi lại nhanh hơn rồi kiểm số sao và kỷ lục.
2. Vào màn 5 và so đèn giữa xe có đường đi với xe bị chặn. Ở cột giữa, thử xe thứ hai rồi chọn xe trước nó. Quan sát cặp đèn trước khi nhả đường và lúc xe rẽ.
3. Vào màn 6. Chờ trước lượt đầu để kiểm đồng hồ vẫn 00:00. Chọn một xe, quan sát biển báo từ giây 5, thanh sọc từ giây 7 và mũi, đuôi xe ngang ở hai mép. Thử chơi lại giữa đợt và so cảnh hẹp với toàn màn hình.
4. Trong iframe, cuộn tới màn 10, ngừng cuộn rồi trở lại màn 1. Thử đổi tab khi đang giữ chuột và nhả ở tab khác. Quay lại, rê qua xe rồi mới bấm. Tải lại trang và so tiến độ trong cùng hồ sơ.
