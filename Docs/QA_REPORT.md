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
