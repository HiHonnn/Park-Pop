# Car Match · UPGRADE 01

**Đã tích hợp cục bộ vào `develop` bằng fast-forward từ `8d79e9c` tới `2d679e4a9316dce1cc7a1881c81e385bda2d9002`.** Chủ dự án chấp nhận bỏ qua lỗi nhả chuột ở tab khác cho lần tích hợp này. Mã game, asset và cấu hình trùng bản Web lần 2 tại `225c19b`. Không build lại.

Nhánh `upgrade/01-integration` từ `8d79e9c6edc7626a8f742020cc21d8df050e7406`. [Bảng tiến độ](UPGRADE_01_STATUS.md) ghi nhánh gốc, nhiệm vụ và commit của từng nhóm. Các nhóm làm trên checkout riêng, Coordinator kiểm tra và tích hợp cục bộ. QA và Presentation dùng bản sao riêng trong Builds để giữ các thay đổi chưa commit ở checkout gốc. Không thay đổi R02, R03 và BUF.

## Thay đổi người chơi nhìn thấy

- Scene Gameplay mở ở màn hình Car Match. Nhả nút **Chơi** để vào màn 1. Chơi lại hủy chuyển động và các lệnh chờ của phiên cũ.
- Có thêm làn ngang và bảy vị trí 3D giữa sân. Vạch chữ U, nét sáng và dấu hướng phân biệt ô trống với ô đã giữ. Xe vẫn hiện ở bãi sau khi đỗ. Đủ bộ ba, ba xe nháy rồi biến mất, các xe còn lại dồn trái.
- Mỗi lệnh hợp lệ giữ chỗ ngay. Khoảng cách mặc định 120 ms, tối đa bảy lệnh chờ trình diễn. Xe đi song song trên đường độc lập, chờ nhau ở đoạn chung và vào làn theo thứ tự. Bấm đỏ, xanh, đỏ thì xe xanh nhường ô thứ hai, kể cả khi đang chạy.
- Xe có thân vát, kính đậm, bánh và đèn riêng. Art dùng công cụ sinh ảnh AI tạo ảnh gốc StartHero 1774×887, đưa về 1024×512 RGBA. Nút Chơi dựng bằng mã, 512×160 RGBA, viền 40/32. Dùng vạch hình học và bỏ họa tiết mặt đường tùy chọn để giữ độ rõ ở màn 5.

## Luật và dữ liệu

[Hợp đồng 1.1](API_CONTRACT.md) thống nhất bố trí giữa game, Editor và test. MoveResolver và HolderRules tiếp tục quyết định luật. Solver dùng lại logic cũ. Chỉ lưu phần puzzle. Giữ nguyên năm JSON. Hai hàng tự sinh, tường bù ở mép và đường đến ô đỗ thuộc lớp bố trí.

[Phân tích đường đi](LEVEL_RESULTS.md) ghi 35/35 ô đáy ban đầu trống. Trong tám chuỗi đối chiếu, màn 1 và 3 không chạm tâm biên. Màn 2 và 4 đôi lúc đi qua đó do có nhiều đường ngắn bằng nhau. Ở màn 5, 10/24 lượt thắng và 5/13 lượt thua buộc đi qua cửa giữa. Xe chạy tiếp qua cửa. Các số này khác với số xe đi ngang qua giữa làn mới.

## Bằng chứng từng nhóm

Các thư mục dưới đây tính từ `Builds/Upgrade01/` trong checkout tương ứng. Dữ liệu cục bộ không đưa vào gói chơi. Các lượt kiểm tra theo module dùng nguồn và phạm vi riêng, không cộng vào số test trên ứng viên cuối.

| Nguồn | Bằng chứng |
|---|---|
| LevelDesign, CoreGameplay | UPG-L/Routes.csv và UPG-C/comparison.log. Đối chiếu 693 đường, 107 trạng thái và 99 lượt. |
| ArtAsset | UPG-A/StartHero-prompt.txt, Original.png, UnitySummary.txt. Hai lần sinh lại giữ 53 tệp và 28 GUID. |
| Presentation | M/StartFinal.log, P/Probe2, F/Probe3, F/Probe4, V/After/Checks.txt và V/P05. Probe3 ghi 1.869 khung có nhiều xe cùng đi. Probe4 có chuỗi 12 ảnh theo mốc thời gian. V kiểm tra 36 điều kiện và bốn tỉ lệ. |
| Solver | Checks, kiểm tra preview, lưu và tải, giải và replay. 206 ca Mono ở bước S. |
| Tích hợp | Review.html mở ngoại tuyến. So Web RC với ảnh Unity ở V, sau đó xem chậm hai chuỗi sự kiện ở F. Các ảnh có kích thước và thời điểm khác nhau. |

## Kiểm tra tích hợp

Lượt đầu ở `b49df146433bbb91b1f35078265b0d57e505ed30` trong QA/Q2-b49df14/Run đạt 223/223 EditMode và 8/21 Play Mode. Sau khi xử lý lỗi kết nối dịch vụ cấp phép ở bản sao đầu, Unity đã chạy cả hai bộ trên bản sao mới. Các bài thử dùng bước hoạt ảnh cố định 1/30 giây nhưng so thời điểm nhấn theo đồng hồ không chia tỉ lệ. Sáu ca ghi hai lần nhấn chỉ cách nhau khoảng 134–140 ms. Những ca khác bị bỏ lệnh hoặc không tạo được bảy lệnh cùng chờ. Giữ lại XML đầu và kiểm tra lại điều kiện 150–200 ms.

### Kết quả sau sửa test

Commit QA `2d03afb` sửa hai tệp Play Mode, đồng bộ thời điểm gửi thao tác ảo với đồng hồ input. Vẫn kiểm tra ngưỡng và không can thiệp controller. Lượt chẩn đoán đạt 18/18. Sau tích hợp, chạy lại đầy đủ hai bộ trên **`6ae18a310d1c154627cb9cb441e685b71dcc637a`** bằng Unity 6000.3.10f1. Đây là SHA nguồn giao Release ở lần đầu.

| Nhóm | Kết quả | Bằng chứng |
|---|---|---|
| K01–K03 | PASS | Bố trí lẻ, bảy ô, hai hàng, BFS, lưu/nạp, Solver năm màn 69 lượt. Tám replay 99 lượt khớp cả ID, đỉnh bãi và lý do kết thúc. Màn 6 chỉ trong bộ nhớ. |
| K04–K05 | PASS | Màn 3 chọn 8 sau 0–5 ghép [0,5,8], còn [1,4,2,3]. Chọn 7 thay 8 thì đầy bãi và còn 5 xe. Start, Thử lại, Qua màn, deadlock và hoàn thành một lần. |
| K06–K08 | PASS | A–B cách 171,37 ms, cùng tiến trong 140 khung. Xe B đang chạy đổi ô 2 → 3 → 4 rồi dồn về 1. Nhánh nhanh và chậm cùng kết thúc theo thứ tự B, G, D, F. Kiểm tra input trùng, chờ đường hẹp, xe vừa mở đường và trần bảy lệnh. |
| K09 | PASS | Đổi phiên khi chạy, chờ, đổi đích, dịch, ghép, dồn, ngay trước kết quả và khi tải lại scene. |
| K10 | PASS tự động | 640×308, 640×360, 1280×720, 360×640 và đổi cỡ giữa lượt. P05 nạp riêng JSON màn 5 nên HUD ghi 1/1. Khi chơi qua 5 màn, HUD ghi 5/5. |
| K11 | PASS | EditMode 223/223 và Play Mode 21/21. Tên của 173 + 6 ca RC đều còn, thêm 50 + 15. Không bỏ qua ca nào. |

Xem `CarMatch-QA/Builds/Upgrade01/Q2-6ae18a3/` gồm QA-Q2-verify.md, EditMode.xml, PlayMode.xml, K11.txt, Routes.csv, Trace.csv, K10-L5.csv và Images. Mô phỏng dùng chuột và cảm ứng ảo, camera RenderTexture và bước hoạt ảnh cố định. Số khung trên không đo tốc độ thực của thiết bị. Một số log thử Presentation có ngoại lệ UnityEditor.Search.SearchDatabase. Không gặp ngoại lệ đó trong hai lượt nghiệm thu Q2.

## Web · lần 1, chưa đạt

Release dùng git archive tại SHA `6ae18a3`. Cơ chế duyệt tự động từ chối chuyển nhánh checkout Release do nguy cơ ảnh hưởng R03. Giữ nguyên nhánh codex/release-r03 và tách riêng nguồn chạy trong `CarMatch-Release/Builds/Upgrade01/6ae18a310d1c154627cb9cb441e685b71dcc637a/`. Mã SHA-256 của source.tar ở QA và Release cùng là `18D86B2D5347F6F62F553B8842F6D45AA3C0D84CE90BEB98DB6E3BBC1086173A`.

- Một lần BuildPlayer, 0 lỗi và 0 cảnh báo theo BuildReport. Chỉ có Gameplay, 5 JSON khớp, đủ xe, font, StartHero, PlayButton. Không có assembly Editor hay test. ZIP 15.515.475 byte, tăng 3,82% so với RC. SHA-256 `02EFA497B3E01C9CE0A1E760D4E6C474FBD2917C5693E0CBAC54C5BC0B499D9B`. Coordinator đối chiếu 5/5 tệp ZIP, Web và HTTP tại cổng 8393.
- **FAIL khi đổi tab với chuột đang giữ.** Trên Chrome, nhấn vùng trống (8,8), đổi tab, quay lại, giữ và kéo qua xe 0. Chrome-trace/events.ndjson ghi pointerdown ở 10.317 ms rồi pointermove ở 12.224 ms với buttons=1, không có lần nhấn mới. Chrome-trace/before-release.png cho thấy chỉ còn 5 xe trước pointerup. Lặp lại ở Chrome-full. Người chơi có thể mất một lượt do thao tác ngoài ý muốn.
- Đây là lỗi cần thay đổi nội dung bản build theo mục 4.1 và 7 của đề bài. Thử lại trên gói cũ không thể đưa thay đổi input vào Web. Bản sửa phải qua kiểm tra riêng và chạy lại Q2 trước khi cấp lượt build mới.

### Bản sửa khi đổi tab

Presentation bàn giao `4dfe974`, tích hợp ở `225c19b1d5443c938ec8c3510235d61e5c53ce7f`. MouseFocusGuard.jslib chỉ áp dụng cho WebGL. Sau blur hoặc ẩn tab, bộ lọc chặn thao tác kéo trái cũ trên canvas cho tới lần nhấn mới. Không thay luật hay cấu hình dự án. Tại `CarMatch-Presentation/Builds/Upgrade01/W-focus/`, replay.txt tái hiện được lỗi đối chứng rồi lọc hai sự kiện kéo. dom-check.txt ghi 8/8 ca Chrome DOM, Play/Play.xml ghi 7/7 ca Unity. Đây là kiểm tra riêng trước khi thử lại sản phẩm.

QA đã xác nhận lỗi của lần 1 cả trên Edge (Edge-trace). Kéo khi không đổi tab và nhả trước khi đổi tab đều đạt trên hai trình duyệt. Xem `CarMatch-QA/Builds/Upgrade01/W-6ae18a3/UPG-W-QA.md`.

Chạy lại K01–K11 trên `225c19b` trong QA/Q2-225c19b. Đạt 223/223 EditMode và 21/21 Play Mode, giữ 173 + 6 ca cũ, không skip hoặc inconclusive. A–B cách 164,79 ms, cùng đi trong 140 khung, 8 chuỗi khớp 99/99 lượt, Solver thắng đủ 5 màn. Kiểm thêm 6/6 trace sự kiện trên Node. Xem QA-Q2-focus.md và Focus-result.txt. Coordinator cấp lượt build thứ hai chỉ để đóng gói bản sửa WebGL sau các kiểm tra này.

## Web · lần 2, kiểm tra bản sửa

- Nguồn `225c19b1d5443c938ec8c3510235d61e5c53ce7f`. Hai tệp source.tar bên Release và QA cùng SHA-256 `B020F8A6B8690B88CEBED51E1B9A0BF0276A295284E004F210E864513FE28C6C`.
- Chơi cục bộ tại [cổng 8493](http://127.0.0.1:8493/) hoặc [iframe](http://127.0.0.1:8493/embed.html). Cổng 8393 là lần 1. Thư mục gốc của bằng chứng Web bên dưới là `CarMatch-Release/Builds/Upgrade01/225c19b1d5443c938ec8c3510235d61e5c53ce7f/`. Nếu máy chủ đã tắt, mở PowerShell trong thư mục này, chạy `node .\host.mjs` và giữ cửa sổ mở.
- Thêm đúng một lần BuildPlayer. Tổng hai lần. BuildReport 0 lỗi, 0 cảnh báo. Chỉ có Gameplay, năm JSON khớp, font, hai sprite, xe và mã lọc chuột. Kiểm tra runtime.txt, report.txt và Web.log. Không có dấu hiệu lẫn assembly test, Editor hay fixture.
- ZIP `CarMatch-Upgrade01-225c19b.zip` 15.412.255 byte, tăng 467.822 byte (3,13%) so với RC 14.944.433 byte. SHA-256 `3DEA120F843AF99835958CA24B0218ED14B33E59F463D27E01DECC381A1C45CB`. Đọc trực tiếp từng tệp nén trong ZIP và qua HTTP, khớp 5/5 với thư mục Web. Các tệp .br có Content-Encoding br và MIME tương ứng.

### Kiểm tra trực tiếp trên cùng gói

| Ca | Chrome 159.0.8154.59 | Edge 159.0.4402.55 |
|---|---|---|
| Tải, Start, chọn nhanh, đổi đích, đỗ và dồn | PASS | PASS |
| Chuỗi thắng năm màn và nhánh thua màn 3 | PASS 69 + 7 | PASS 69 + 7 |
| Chơi lại khi đang chạy, resize, vào/thoát fullscreen và iframe | PASS | PASS |
| Đổi tab khi đã nhả hoặc giữ rồi nhả trong game | PASS | PASS |
| Nhả ở tab khác, trở lại và di chuyển chuột | FAIL | FAIL |
| Chuột vật lý, màn cảm ứng thật, host công khai | NOT RUN | NOT RUN |

Trong Chrome-web và Edge-web, mỗi bên có 105 trạng thái khớp (69 thắng, 7 thua, 29 kiểm tra khác). Ca focus chạy riêng, không cộng vào 105. Lượt Chrome trước từng bị từ chối fullscreen và Edge từng bị khóa tạm tệp log. Lượt đầy đủ sau đó đạt trên cùng gói. Chuỗi bấm nhanh không chụp xen giữa ở Chrome-cases và Edge-cases cách nhau 180–188 ms, bãi đỏ, đỏ, xanh. Mỗi trình duyệt qua hai lần tải vẫn ghi 6 dòng ERROR Shader, 12 INVALID_ENUM, 8 INVALID_OPERATION và 4 dòng framebuffer như RC. Không quan sát thấy xe hồng hoặc mất hình trong các ảnh đã kiểm.

Release điều khiển trình duyệt. QA kiểm tra độc lập tệp ZIP, HTTP, dữ liệu, ảnh và log của các lượt đó. Không tính thêm lượt chơi. Xem review.txt, gallery.html, REPRO.md và `CarMatch-QA/Builds/Upgrade01/W-225c19b/UPG-W-QA-resume.md`. Trang ngoại tuyến `Builds/Upgrade01/WebReview.html` tại worktree tích hợp có ảnh Web RC và Web lần 2, cặp ảnh lỗi cùng 12 khung chuyển động trong Unity.

### P1 còn mở · mất đồng bộ chuột khi nhả ở tab khác

Bản sửa đã xử lý đúng trường hợp giữ chuột suốt thời gian đổi tab rồi nhả trên xe. Hai trình duyệt đều giữ bãi trống và nhận lần bấm tiếp theo. Vẫn còn hai đường tái hiện khi nhả ngoài tab. Ở màn 1, giữ chuột trái trên nền trống gần góc trên trái, chuyển sang tab khác, nhả tại đó, quay lại và đợi khoảng 0,6 giây.

| Sau khi trở lại | Mong đợi | Kết quả trên Chrome và Edge |
|---|---|---|
| Rê thẳng lên xe đỏ dưới cùng bên trái, chưa bấm | Còn 6 xe, bãi trống | **FAIL**. Còn 5 xe, xe 0 đỗ vào ô 1. Chơi lại lần đầu không dọn bãi, lần hai mới dọn được. |
| Rê qua nền trống trước, rồi tới xe 0 và bấm một lần | Nhận đúng lệnh mới | **FAIL**. Lần bấm đầu bị bỏ qua. |
| Nhả trong game trước khi đổi tab hoặc kéo mà không đổi tab | Không tự phát sinh lệnh | PASS |

Xem FOCUS.md, Chrome-cases và Edge-cases, gồm events.ndjson, outside.ndjson, results.ndjson, away-before.png, away-move.png và stepped-first.png. Tab kia nhận mouseup. Trước khi xe tự chạy, game chỉ nhận di chuyển với buttons=0, không có nhấn mới. Presentation đã phát lại JavaScript trích từ gói trong RAM, xem `CarMatch-Presentation/Builds/Upgrade01/W-focus-analysis/replay.txt`. Guard hiện chỉ lọc di chuyển khi còn giữ nút trái. Chưa xác nhận trạng thái bên trong WASM. Lượt thử do Chrome DevTools Protocol điều khiển hai tab, có thể khác chuột vật lý.

**P1 còn mở, đã được chấp nhận khi tích hợp vào develop.** Theo mục 7.5, nhóm đã báo lỗi và dừng ở hai build. Nếu xử lý sau này, ưu tiên xác nhận một lần nhấn DOM mới trên canvas trước khi cho phép chọn xe bằng chuột. Kiểm tra cả khi không có mouseup cũ, tọa độ hover, UI, thao tác chạm và lần bấm đầu. Đây là đề xuất chưa triển khai.

### Chủ dự án chơi thử

1. Dùng cổng 8493, bấm Chơi một lần. Chọn nhanh xe đỏ dưới cùng, xanh dưới cùng rồi đỏ tiếp theo. Bãi phải thành đỏ, đỏ, xanh. Chọn đỏ còn lại, kiểm tra ghép và dồn xe xanh.
2. Bấm Chơi lại khi xe còn chạy. Kiểm tra bãi sạch, HUD và popup không bị phiên cũ tác động.
3. Thử hai tình huống nhả chuột ngoài tab ở bảng trên bằng chuột vật lý. Ghi trình duyệt, vị trí con trỏ đầu tiên sau khi về game và số xe còn lại. Trong lúc chờ sửa, nhả chuột trong game trước khi đổi tab.
4. Kiểm tra độ rõ màu, chữ và ô đỗ ở màn 5 tại cửa sổ nhỏ, sau đó đổi kích thước và thử toàn màn hình. Ghi cảm nhận về tốc độ và độ khó từng màn.

Giữ nguyên main, RC cũ, R02, R03 và BUF. Bản này chỉ dành cho đánh giá cục bộ.
