# Q01 · Báo cáo kiểm thử Car Match

**QA · Cần Coordinator review** · `qa/q01` từ `develop` tại `5dee3cbc79ede732207fe827c18267d2710b0733` (V03, L02, S01). EditMode 157/157 và Play Mode 6/6 đạt ở Editor với input ảo. Chờ playtest của chủ dự án và kiểm tra Web.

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

Màn 1 có 6 xe, 2 màu và màn 5 có 24 xe, 5 màu. So sánh định lượng qua replay ở bảng dưới. Kết luận màn 5 khó hơn đối với người chơi vẫn chờ chủ dự án. Kiểm tra lại input và hình ảnh sau khi tích hợp A02 và trên bản Web tương ứng.

## P · Gameplay.unity trong Play Mode

QA nạp scene bằng `EditorSceneManager.LoadSceneAsyncInPlayMode`, dùng chuột và cảm ứng **ảo** qua Input System, EventSystem, collider và UGUI. Mọi chọn xe, Restart, Retry và Next đều đi qua tọa độ màn hình. Test dùng reflection để đọc state và gọi LoadLevels cho fixture. Thời gian mô phỏng cố định 1/30 giây mỗi frame. Mỗi nước đối chiếu với `MoveResolver.TryApplyMove`, ID trên board, thứ tự, màu và vị trí icon, HUD, phase, trạng thái và lý do thua.

| Test | Cách tái hiện | Quan sát trong lượt đạt | Kết quả |
|---|---|---|---|
| P01 | Màn 1 click xe 2 hai lần rồi xe 3 khi đang chạy. Ở lượt 7 màn 3 lặp click trên xe đã chọn rồi click xe còn lại (7 hoặc 8) | Chỉ nhận xe đầu tiên. Không nhận thêm xe khi đang xử lý, cả hai khay cuối đúng ID | PASS |
| P02 | Màn 2 chọn 0, 3, chạm xe 7 bằng cảm ứng ảo, sau đó click 5, 7 | VisualRoot dịch rồi về đúng chỗ, board và khay không đổi khi bị chặn. Lấy 5 mở đường cho 7, ghép đỏ còn [5] | PASS |
| P03 | Màn 1 Restart khi 2 đang chạy, khi 0 trượt vào khay và lúc phóng to bộ ba cuối sau 0–5 | Mỗi lần khôi phục 6 xe, khay trống. Chờ qua hiệu ứng cũ, không hiện bảng Win cũ và nhận nước mới | PASS |
| P04 | Tám chuỗi ở dưới, Retry sau ba lần thua và sau hoàn thành, Next sau các màn 1–4 | Mỗi kết quả chỉ bật panel một lần. Next ẩn khi thua và sau khi hoàn thành. Retry ở màn 5 trở lại đúng màn 5 | PASS |
| P04 · Deadlock | Nạp fixture 3×3, tường kín hàng giữa, ba xe đỏ phía trên, exit dưới. Chưa chọn xe đã xét trạng thái, sau đó Retry | Lose/Deadlock ngay cả hai lần, mỗi lần bật bảng kết quả một lần | PASS |
| P05 | RenderTexture 360×640 và 800×450, đổi khi xe 0 màn 5 trượt vào khay. Thử nút Restart, phủ UI tạm lên xe 0 màn 1, gỡ rồi click lại | Bảy ô, tâm xe, nút Restart nằm trong khung. UI chặn click lên xe, gỡ UI chọn được xe. Đổi kích thước giữa lúc trượt vẫn tiếp nhận nước kế tiếp | PASS RenderTexture, chờ thiết bị và Web |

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

Ảnh P05 đã xem gồm `level_01-360x640.png`, `level_01-800x450.png`, `level_05-360x640.png`, `level_05-800x450.png`. Bàn, HUD và khay không bị cắt ở hai tỷ lệ. P05 nạp riêng JSON màn 5 thành bộ một màn nên HUD trong hai ảnh đó ghi “Màn 1/1”. Luồng năm màn thật kiểm tra riêng ở P04. Chưa kiểm tra toàn bộ mép collider, kéo cửa sổ Game View, chuột vật lý, cảm ứng thiết bị hay fullscreen trình duyệt.

### U17 và P04 · Màn 6 tách biệt

**PASS trong bộ nhớ.** `U17_P04_SixthLevelInMemoryOnly` lấy năm TextAsset thật, thêm nguồn `00_qa` có ID `qa_six`, order 6 và ba xe xanh lá ID thưa. `LoadFromJson` trả đủ sáu màn. Nạp qua LoadLevels, chơi liền năm chuỗi thắng, dùng Next từ màn 5 sang 6, chọn 42 và Restart. Chọn `42 7 81` thắng, đỉnh khay 2, bảng hoàn thành sáu màn xuất hiện ở lần bật thứ sáu. `LoadAll()` từ Resources vẫn trả đúng năm màn. Không ghi JSON mới. Chưa thử đóng gói sáu file Resources hoặc build Web sáu màn.

## Ma trận truy vết

Tiền tố ở đầu cột áp dụng cho mọi mã trong cột. Ví dụ **luật R01** quy định grid, **test R01** kiểm tra clone, **task R01** bàn giao Web MVP. Tương tự, test A01/A02 khác task A01/A02. Dấu — là không có ca trực tiếp. W02 kiểm tra luồng chơi, không chứng minh chi tiết thuật toán. Các biến thể bổ sung bên dưới giữ ID test gốc.

| Luật | Nội dung cần quan sát | Test U | Test P | Test W | Test A | Đã kiểm tra ở |
|---|---|---|---|---|---|---|
| R01 | Một xe mỗi ô, tường, exit trống trên biên | U03, U05, U15, U16, U24 | P05 | W03 | A01, A04 | E, P |
| R02 | BFS bốn hướng, đường hợp lệ, ID và thứ tự ổn định | U01–U06, U23 | P02, P05 | W02, W03 | A04 | E, P |
| R03 | Chỉ lắc khi bị chặn, không đổi state | U03, U04, U06, U26 | P02 | W02 | A04 | E, P |
| R04 | Lấy đúng một ID, chèn đúng nhóm, giữ thứ tự | U07, U14, U26 | P01, P04 | W02 | A01, A03, A04 | E, P |
| R05 | Ghép đúng ba, dồn trái trước khi xét kết quả | U08–U11, U26 | P01, P03, P04 | W02 | A04 | E, P |
| R06 | Win, HolderFull, ResidualHolder, Deadlock, Playing | U09–U13, U25, U18–U21 (hỗ trợ) | P04 | W02 | — | E, P |
| R07 | Nguyên tử, khóa chọn, restart, Next và kết thúc | U06, U13, U14, U26 | P01–P05 | W01–W03 | A04, A05 | E, P |
| R08 | Tạo lại state, nạp theo order, mở rộng bằng dữ liệu | U14–U17, U24 | P03, P04 | W02 (bản riêng) | — | E, P |
| R09 | Năm màn liền mạch, đúng phạm vi MVP | U17, U21 (hỗ trợ) | P04, P05 | W01–W03 | A03, A05 | E, P |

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
| U21 | S01 | Khởi tạo lại và replay lời giải Solver ở màn 1–3. Màn 4–5 chờ S02 | Tất cả hợp lệ và kết thúc Win | PASS (3) |
| U22 | S01 | Đi hai thứ tự hợp lệ cùng tập ID còn lại và số xe khay từng màu, so khóa trong cùng màn | Solver ghi nhận cache hit cho hai đường tương đương trong cùng màn | PASS (1) |
| U23 | C02 | Hai exit đồng khoảng cách, ID thưa. Lặp tìm đường và liệt kê nước | Duyệt trên, phải, dưới, trái. Path ổn định gồm hai đầu, ID hợp lệ tăng dần | PASS (5) |
| U24 | C01 | So từng bản thiếu x, y, id xe với bản giá trị 0 hợp lệ | Phân biệt thiếu với 0, chỉ bản thiếu bị loại | PASS (6) |
| U25 | C04 | Tạo màn cách ly, board rỗng còn khay, khay đầy kèm hết đường | Deadlock, ResidualHolder, ưu tiên HolderFull khi khay đầy | PASS (4) |
| U26 | C04 | Ghi kết quả nước ghép và nước sai, so ID, đường, khay trước/sau ghép | Snapshot chèn đủ ID, state cuối đã dồn. Nước sai giữ ID yêu cầu và state, mọi danh sách hiệu ứng rỗng | PASS (2) |

## W và clone · QA phối hợp Release

QA đã liên hệ Release để phối hợp W01–W03. Dự kiến dùng bản R01 từ `64deccaa74debd09eb30b25c7e95a3ccc5b3b853` chỉ khác SHA gốc QA ở `ProjectSettings/EditorBuildSettings.asset`. Chưa nhận URL host và kết quả trình duyệt cho bản này. Chưa có kết quả cho URL public ở R02. Ghi mỗi lượt riêng theo build, URL, phiên bản trình duyệt, viewport và thiết bị.

Dùng trình duyệt có giao diện, hồ sơ sạch hoặc cửa sổ riêng tư. Ghi phiên bản thực tế, URL và build cho từng lượt. Thử bản host cục bộ khi có và lặp lại ở URL công khai của task R02. Cột Chrome và Edge là hai kết quả độc lập.

| Test | Điều kiện và bước làm | Kỳ vọng / bằng chứng | Chrome | Edge |
|---|---|---|---|---|
| W01 | Web gameplay đã host. Mở URL khi chưa đăng nhập, xem Network, Console và tải lại | Vào được màn đầu, chọn xe được, không lỗi nghiêm trọng. Nếu nén Brotli, kiểm tra Content-Encoding br và Content-Type application/wasm cho .wasm.br | NOT RUN | NOT RUN |
| W02 | Build đủ 5 màn. Dùng phiếu từng màn, thử chặn, click đúp, hai nhánh khay khi có thể, thua, restart giữa animation, Retry và Next đến cuối | Đúng thứ tự, trạng thái và kết quả như Play Mode, không kẹt input. Lưu chuỗi và video. Ghi bản 6 màn ở lượt riêng | NOT RUN | NOT RUN |
| W03 | Resize khi nhúng dọc, chuyển ngang, vào/thoát fullscreen rồi click xe ở biên và UI | Board, bảy ô khay, panel không bị cắt, chọn đúng xe trước và sau đổi kích thước | NOT RUN | NOT RUN |
| A05 | Web có art đã tích hợp. Xem đủ màu, shader, sprite khay và chạy một lượt ghép. Đối chiếu log build | Không hồng, mất texture hoặc lỗi shader làm hỏng hiển thị. Runtime không phụ thuộc UnityEditor | NOT RUN | NOT RUN |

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

Chưa phát hiện lỗi gameplay P0–P2 trong các ca đã kiểm chứng. Chưa chạy giao diện khi bộ dữ liệu lỗi, art A02, thiết bị vật lý hoặc clone công khai. Không dùng các phần này để xác nhận đạt. Chủ dự án và Coordinator quyết định nghiệm thu Q01.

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
