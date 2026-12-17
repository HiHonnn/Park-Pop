# Upgrade 02 · Báo cáo kiểm chứng

**Đã hoàn thành U2-00 đến U2-END, chờ chủ dự án đánh giá.** Một gói Web, 290/290 EditMode, 34/34 Play Mode. P1 đổi tab đã đóng. Còn P2 ở vùng cuộn sảnh trong iframe. Nhánh cục bộ `upgrade/02-integration`. Nguồn đầu đợt là develop `d9083456d47e6808f4ea47a5a90ceada1593880f`. SHA đã nghiệm thu và đóng gói là `fabff2972ce8a3165bae25e278b90b01e81fde70`. [Bảng tiến độ](UPGRADE_02_STATUS.md) · [Đề bài](CARMATCH_UPGRADE_02.md) · [Cách dùng Solver](SOLVER_GUIDE.md).

## Phạm vi đã tích hợp

- Chơi mở sảnh. Thẻ đã thắng hiển thị sao, thẻ khóa nêu điều kiện. Màn 6–10 ở danh mục mặc định chỉ là chỗ chờ. Năm màn thật tham gia bộ đếm. Hộp xác nhận rời sân dừng hoạt ảnh, hủy thoát giữ đúng phiên và thoát thật hủy chuyển động cũ.
- Tiến độ lưu cục bộ theo ID màn trong PlayerPrefs, khóa `CarMatch.Progress.v1`. Game chốt một lần lúc logic thắng và đợi hết hoạt ảnh mới hiện kết quả. Lỗi lưu vẫn giữ tiến độ trong phiên. Không có đồng bộ tài khoản.
- Xe bị chặn lắc khi bấm. Xe có đường đi bật đèn và rung phần thân. Xe chạy phát khói ở đuôi, ngừng phát khi đứng chờ hoặc đỗ. Hiệu ứng không di chuyển vị trí chạm.
- Khi chuyển tab giữa thao tác, `MouseFocusGuard.jslib` hủy thao tác dở bằng sự kiện nhả ngoài vùng UI. Sau khi quay lại, bộ chọn xe yêu cầu lần nhấn mới trên canvas. Hai nhóm đã xác nhận P1 trên Web.
- Dashboard đọc danh mục, kiểm dữ liệu, tìm và kiểm lại lời giải bằng luật dùng chung, xuất CSV và loại lời giải cũ khi nguồn đổi. Visual Replay chỉ dùng trong Editor, điều khiển sân Gameplay qua API v1.2 và kiểm trạng thái từng bước.

## Cách tính sao

Dữ liệu nằm trong [Stars.json](../Assets/_Game/Resources/Scoring/Stars.json). S đếm lệnh được nhận trong lần chơi thắng. M là số lệnh tối thiểu đã xác minh. Với d = S − M, các ngưỡng 3, 2 và 1 sao lần lượt là 0 ≤ d ≤ a, a < d ≤ b và d > b.

| Màn | M | a | b | 3 sao | 2 sao | 1 sao |
|---|---:|---:|---:|---:|---:|---:|
| 01 | 6 | 0 | 1 | 6 | 7 | ≥ 8 |
| 02 | 9 | 0 | 1 | 9 | 10 | ≥ 11 |
| 03 | 12 | 0 | 2 | 12 | 13–14 | ≥ 15 |
| 04 | 18 | 1 | 3 | 18–19 | 20–21 | ≥ 22 |
| 05 | 24 | 2 | 4 | 24–26 | 27–28 | ≥ 29 |

**Mọi lượt thắng thật hiện tại đều 3 sao.** Mỗi lệnh hợp lệ lấy một xe ra khỏi sân vĩnh viễn. Sau k lệnh, sân còn N − k xe. Muốn thắng phải hết xe nên S = M = N. Bộ đếm không tính thao tác bị chặn, lệnh từ chối, dịch bãi, thời gian, đỉnh bãi hoặc phiên trước. Thua hoặc bỏ lượt không cấp sao. Số bước thắng khác N bị cảnh báo và không ghi kỷ lục. Chỉ kiểm tra 1–2 sao bằng dữ liệu giả lập. [Chuỗi và phân tích theo màn](LEVEL_RESULTS.md).

## Kiểm tra từng phần

Đường dẫn bằng chứng tính từ `E:/VNGGAME/CarMatch-<nhóm>/Builds/Upgrade02/` trên máy kiểm thử Windows. Dữ liệu nằm ngoài Git. Không cộng các số đếm từng nhóm vào tổng của lần chạy tích hợp.

| Nhóm | Mốc | Bằng chứng | Kết quả |
|---|---|---|---|
| 02 CoreGameplay | be20e3b | U2-C | Mono 96 ca Domain và 98 ca Data |
| 03 Presentation | f6e1a16 | F/trace.log, F/chrome3.log, F/edge3.log | Node 24/24 và DOM 9/9 trên mỗi trình duyệt. Chỉ kiểm sơ bộ P1. |
| 07 ArtAsset | da694d8 | Art | Sinh lại hai lượt giữ 64 tệp và 34 GUID |
| 05 Solver | 989c10d, 115c0b3 | Checks/U2-S.json, Minimum | Năm lần Win, 69 lệnh, số xe còn lại đúng N − k |
| 03 Presentation | 8ebe523 | T/Run2/Unity.log, summary.txt, trace.csv, buttons.csv, sample-save.txt và PNG | 213 kiểm tra tự động trong Play Mode, 3.080 khung, 17.342 mẫu xe. Sửa thiếu CanvasRenderer của khóa sau Run1. Năm thắng đúng 15/15, có thử lưu hỏng và ID mới. |
| 05 Solver | 19bb9a0 | DVerify/EditMode.xml, Dashboard.log và 5 CSV | Unity 6000.3.10f1 đạt 85/85 EditMode thuộc Solver và 40/40 kiểm tra Editor. Thử bốn menu, bộ sáu màn, lỗi, hết ngân sách, hủy, nguồn đổi và chuỗi Copy trước khi ghi clipboard. |
| 03 Presentation | 6f00841 | Probe Mono | 69/69 lệnh mô phỏng, API bản biên dịch Editor có 10 thành viên demo, cấu hình player có 0 |
| 05 Solver | fabff29 | RVerify/Run1/trace.txt, Run1.log, Reload.log | Unity Editor và Play Mode thật qua Dashboard, 5 Win, 69/69 lệnh. 12 cặp trạng thái trước/sau, 0 lần ghi kho tiến độ thử. |

## Trình diễn màn 3 trong Unity

Trong **Tools**, mở menu của game rồi chọn **Solver → Dashboard → Solve All**, chọn `level_03`, bấm **Replay Solution** và **Play**. Dùng **Pause** ở bước 6. Nếu xe còn chạy, nhấn **Next Step** để hoàn tất bước đang dở. Tại ranh giới bước 6, bấm **Next Step** một lần để xe 8 ghép với 0 và 5. Bãi còn `[1,4,2,3]`. Thử **2×**, phát đến Win, **Restart Replay** rồi **Stop**. Kiểm tra tiến độ vẫn như trước. Xem ảnh `Solver → RVerify/Run1/L03-before7.png` và `L03-after7.png`.

Đã thử ba tốc độ, tạm dừng giữa bước, khởi động lại, đóng cửa sổ, thoát Play Mode, tải lại mã và từ chối chiếm Play Mode khác. ID 999 và phiên cũ gây lỗi có chủ đích. Log của hai lượt có 12 ngoại lệ ở UnityEditor.Search.SearchDatabase và hai cảnh báo TLS của Unity. Hai tiến trình đều trả mã 0. Chưa thao tác chuột vật lý trong cửa sổ Editor hoặc thử riêng tùy chọn Disable Domain Reload.

## Nghiệm thu trên fabff29

06 QA chạy Unity 6000.3.10f1 bằng bản sao thử độc lập. Trong thư mục QA, xem `Q-fabff29/Run/EditMode.xml` (290/290), `Q-fabff29/PlayRetry/PlayMode.xml` (34/34) và log cùng tên. Lượt Play Mode đầu dừng giữa G06 và chưa có XML, đã loại khỏi kết quả. Bộ đầy đủ giữ 223 + 21 ca cũ. Xem các bảng `EditMode-cases.csv`, `PlayMode-cases.csv`, `Routes.csv`, `Replay.csv`, `Clicks.csv`, `Motion.csv` cùng thư mục Q-fabff29. Tám chuỗi P04 có 99 lượt. Năm chuỗi Solver có 69 lượt. Không cộng hai nhóm thành số lệnh độc lập.

### G10 · Thời gian khung hình màn 5

So sánh `QA → G10-d908345/Run1/Summary.csv` với `QA → Q-fabff29/G10/Summary.csv`. Mỗi ô là trung vị / phân vị 95 tính bằng ms. Mỗi cỡ có 360 khoảng khung trên mỗi bản. Đo riêng với camera kết xuất vào RenderTexture trong Unity batch, 24 xe khi chưa chọn. Probe mới khởi tạo sảnh và cô lập tiến độ. Phần đo giữ nguyên.

| Kích thước | develop | Upgrade 02 |
|---|---:|---:|
| 640×308 | 4,086 / 7,898 | 3,563 / 7,388 |
| 640×360 | 3,630 / 6,173 | 3,374 / 7,158 |
| 1280×720 | 4,120 / 8,068 | 3,222 / 6,697 |
| 360×640 | 4,679 / 7,571 | 2,665 / 5,616 |

Ở 640×360, phân vị 95 tăng khoảng 0,99 ms. Không mẫu nào vượt 16,67 ms trên hai lượt đo. Các số này chỉ mô tả máy kiểm thử và điều kiện nêu trên, chưa thể dùng để suy ra tốc độ trên điện thoại hoặc Web.

## Gói Web dùng chung

01 Release đóng gói đúng một lần từ `fabff2972ce8a3165bae25e278b90b01e81fde70`. Unity 6000.3.10f1 trả mã 0, BuildReport có 0 lỗi và 0 cảnh báo. Các thông báo Console trên trình duyệt được đánh giá riêng. Chỉ bật Gameplay, đủ năm JSON và Stars.json. Kiểm tra runtime không thấy dấu hiệu bộ thử, Solver, Dashboard hoặc bộ điều khiển demo. Không thay bản RC.

- [Chơi trực tiếp](http://127.0.0.1:8593/) · [Thử trong iframe](http://127.0.0.1:8593/embed.html). Hai URL chỉ hoạt động trên máy chạy máy chủ thử.
- Thư mục của Release là `E:/VNGGAME/CarMatch-Release/Builds/Upgrade02/fabff2972ce8a3165bae25e278b90b01e81fde70/`. Xem `one-call.txt`, `Web.log`, `report.txt`, `runtime-final.txt`, `zip.csv`, `hashes.txt`, `server.txt`. Có thể khởi động lại bằng `node .\host.mjs` từ thư mục đó nếu cổng 8593 đã dừng. Cần máy chủ xử lý Brotli và MIME của WebAssembly.
- Gói `CarMatch-Upgrade02-fabff29.zip` có 15.773.495 byte. Năm tệp trong ZIP khớp bản Web. SHA-256 của ZIP là `327AAF2E48D2F808FB5CD7742F3965A346AFE2A2E4F6E6A381CD7ED5D1A3734F`.

### Những thao tác chủ dự án nên chơi thử

1. Dùng hồ sơ thử mới để giữ dữ liệu cũ. Nhấn **Chơi**, kiểm tra 0/5 và 0/15. Bấm thẻ khóa, sau đó chọn màn 1. Thử cuộn đến màn 10 ở cửa sổ thấp.
2. Chọn đỏ, xanh, đỏ cách nhau khoảng 0,17 giây. Kiểm tra ba bước, bãi xếp đỏ, đỏ, xanh và khói ở đuôi. Khi xe chạy, nhấn **Sảnh** và **Tiếp tục chơi**. Thử lại, xác nhận rời rồi vào lại và kiểm tra bộ đếm về 0.
3. Trên màn 1 mới, giữ chuột trên nền, đổi tab, nhả ở tab kia và quay lại. Lần A chỉ rê thẳng lên xe đỏ dưới cùng bên trái. Phải còn 6 xe, bãi trống, 0 bước. Lần B đi qua nền rồi bấm xe đó một lần. Phải còn 5 xe, giữ một chỗ, 1 bước. Thử **Chơi lại** và **Sảnh** ngay lần bấm đầu.
4. Thử hai nhánh lượt bảy màn 3 theo [hướng dẫn Solver](SOLVER_GUIDE.md). Khi đủ năm màn, kiểm tra 5/5 và 15/15 rồi tải lại **cùng địa chỉ, cổng và hồ sơ trình duyệt**. Chơi lại rồi thua và kiểm tra kỷ lục còn nguyên.
5. Xem chữ, đèn xe, khói và vạch bãi trên màn 5 ở cửa sổ thấp và dọc. Đánh giá cảm giác khi bấm nhanh và mức rõ của xe được tô sáng trong Visual Replay.

## G11 · Đóng P1 đổi tab trên gói fabff29

01 Release và 06 QA chạy độc lập bằng hồ sơ thử cục bộ trên Chrome 159.0.8154.59 và Edge 159.0.4402.55. Cả hai dùng cùng gói. Đã đối chiếu sự kiện ở hai tab với ảnh sân và HUD. Thời gian dưới đây tính từ khi trở lại tới lần rê đầu. Các bộ ba lần lượt là xe còn trên sân, ô bãi đã dùng và số bước.

| Lượt kiểm | A · chỉ rê, 0 lần nhấn mới | B · đi qua nền và nhấn đúng 1 lần |
|---|---|---|
| 01 Chrome | 620 ms · 6/0/0 | 627 ms · 5/1/1 |
| 01 Edge | 622 ms · 6/0/0 | 614 ms · 5/1/1 |
| 06 Chrome | 618 ms · 6/0/0 | 615 ms · 5/1/1 |
| 06 Edge | 611 ms · 6/0/0 | 607 ms · 5/1/1 |

Đã kiểm lần bấm đầu Chơi lại và Sảnh. QA đạt 13 ca mỗi trình duyệt, gồm 11 ca dự kiến và 2 đối chứng bổ sung. Các lượt thiếu dấu tab ẩn hoặc còn ở sảnh khi cần đứng trên sân bị loại và chạy lại. Sự kiện nhả do guard tạo ở tọa độ âm được tách riêng khỏi thao tác nhả ở tab phụ. Chuột điều khiển qua trình duyệt, chạm mô phỏng. Chưa thử phần cứng cảm ứng.

- 01 lưu `U2-W.md`, `p1.txt`, `Chrome-P1`, `Edge-P1`, `audit.txt`, `gallery.html` trong thư mục gói. Mỗi trình duyệt có 69 lệnh thắng, 7 lệnh thua và 29 đối chiếu khác trong lượt chơi chính.
- 06 lưu `QA → W-fabff29/Focus-verified.csv`, ảnh và trace tương ứng. A/B ở `Chrome-1797424651174` và `Edge-1797424977631`. Tệp `A-idle.png` và `B-settled.png` cho thấy kết quả sau khi sân đứng yên.

## Nghiệm thu Web độc lập

[Ma trận QA](QA_REPORT.md) ghi riêng thời điểm kiểm Editor và kết quả U2-W. Xem mục U2-W để đối chiếu các phần từng chờ Web ở U2-Q. 06 tự kiểm 349/349 tệp nguồn, năm tệp ZIP và HTTP, giải dữ liệu UnityFS và đối chiếu nội dung năm màn cùng cấu hình sao. Danh sách 111 assembly không có Editor, Solver, test hoặc NUnit. Không thấy dấu hiệu fixture và API demo trong phạm vi kiểm.

| Trình duyệt | Trang trực tiếp | Iframe cùng nguồn 390×700 |
|---|---|---|
| Chrome | 69 lệnh thắng, 7 lệnh thua, giữ 15/15 | 69 lệnh thắng, 7 lệnh thua, giữ 15/15 |
| Edge | 69 lệnh thắng, 7 lệnh thua, giữ 15/15 | 69 lệnh thắng, 7 lệnh thua, giữ 15/15 |

Mỗi lượt QA có thêm một lần thua màn 3 sau khi tải lại. Cả bốn lượt giữ kỷ lục và chọn lại được màn 1. Đã kiểm bốn cỡ G10, đổi kích thước, vào và thoát toàn màn hình. Xem `QA → W-fabff29/Web-runs.csv`, `Web-checks.json`, `Runtime-extended.json` và thư mục từng lượt ghi trong [QA_REPORT.md](QA_REPORT.md). Đã kiểm mã băm 500 ảnh. Hai trình duyệt khớp 76/76 vùng HUD hoặc kết quả cho từng loại trang. Một số phép so ảnh khác thời điểm lệch tối đa một mức màu trên mỗi kênh. Đã kiểm nội dung trên ảnh. Không dùng vị trí xe giữa lúc ghép để chấm trạng thái đã dồn xong.

### G10 · Nhịp vẽ của trình duyệt

01 đo màn 5 trên cùng máy, cùng trình duyệt, mỗi cỡ lấy 120 khoảng requestAnimationFrame khi trang có focus. Lần dùng CDP thay phản hồi Brotli của bản cũ không tải được. 01 đã chạy lại từ đúng năm tệp của 225c19b trên máy chủ loopback 8594 tạm thời. 00 trực tiếp kiểm tra các tệp `perf.ndjson` và `comparison.ndjson` sau khi phiên 01 bị ngắt. Cả hai trình duyệt đạt 54/54 đối chiếu trạng thái khi đo bản cũ. Cổng 8594 đã đóng. Xem `Chrome-G10-01`, `Edge-G10-01`, `Chrome-web` và `Edge-web` của Release.

| Vùng game | Chrome, nhịp/giây trước → sau | Edge, nhịp/giây trước → sau |
|---|---:|---:|
| 640×308 | 143,95 → 143,97 | 143,97 → 139,36 |
| 640×360 | 143,99 → 143,95 | 143,99 → 144,02 |
| 1280×720 | 143,97 → 143,97 | 143,97 → 143,97 |
| 360×640 | 143,97 → 143,97 | 143,97 → 143,99 |

Ở Edge 640×308, có 4/120 khoảng trên 10 ms so với 0 ở bản cũ. Dài nhất 14,1 ms và phân vị 95 tăng 7,1 → 7,2 ms. Bảy cặp còn lại chênh dưới 0,04 nhịp/giây theo dữ liệu chưa làm tròn. Mẫu ngắn ở sân tĩnh chỉ phản ánh nhịp gọi vẽ của trình duyệt. Chưa thể kết luận nguyên nhân hoặc suy ra FPS nội bộ Unity, nhất là khi nhiều xe di chuyển.

### Tồn đọng và phạm vi thử

- **P2 · Sảnh trong iframe.** Sau khi đã có 15/15 sao, danh sách tự cuộn tới màn 5. Ở khung 390×700, vùng game 390×648, tên màn 1 và 2 có thể bị cắt một phần ở mép trên vùng cuộn. Cuộn lên sẽ đọc đủ tên và bấm được màn 1. Xem ảnh 123–125 trong hai lượt iframe. Đề xuất 03 chỉ cuộn vừa đủ để thẻ gợi ý hiện trọn vẹn. Giữ nguyên ứng viên đã kiểm chứng trong đợt này.
- **Console Web.** Còn thông báo shader ẩn, INVALID_ENUM, INVALID_OPERATION và framebuffer. Chưa thấy sai hình hoặc ảnh hưởng luồng chơi trong các lượt đã kiểm. Có cảnh báo JS_FileSystem_Sync và UnityCache báo Cache.put() thất bại cho Web.data.br. Trình duyệt có thể tải lại dữ liệu. Tiến độ vẫn tồn tại sau tải lại trên cùng nguồn. AudioContext chạy sau tương tác. Chưa đánh giá âm thanh bằng tai.
- Chưa thử chuột và cảm ứng vật lý, thiết bị di động thật, iframe khác nguồn hoặc host công khai. Chủ dự án cần đánh giá cảm giác thao tác, khả năng đọc HUD ở khung thấp và mức rõ của đèn, khói. Không phát hành, không đổi RC, R02, R03 hoặc BUF.
- Trang ảnh cục bộ `Builds/Coordination/Upgrade02/index.html` gồm 12 ảnh nhúng, có thể mở khi không chạy Unity. Tệp này chỉ có trong worktree tích hợp trên máy kiểm thử. Thư mục của 01 còn có `gallery.html` với 138 ảnh.

## Bàn giao U2-END

Bản thử và mã nguồn Unity ở nhánh tích hợp cùng nội dung Assets, Packages và ProjectSettings tại fabff29. Sau đó chỉ có tài liệu, gồm báo cáo QA 0cdbc6f tích hợp tại 7a2a351, bảng tiến độ, báo cáo này và nhật ký AI. Để lấy SHA đầy đủ sau bàn giao, chạy `git rev-parse upgrade/02-integration`. Không nhập vào develop hoặc main. Dừng ở đây để chủ dự án đánh giá.
