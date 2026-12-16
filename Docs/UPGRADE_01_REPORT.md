# Car Match · UPGRADE 01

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
