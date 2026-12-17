# Park & Pop · Đợt nâng cấp 01

**Bàn giao cho 00 Coordinator và các thread 01–07** · 16/12/2026 · Unity 6000.3.10f1 · 2.5D URP · Web

> Đợt này kết thúc khi có một ứng viên cục bộ để chủ dự án chơi thử, kèm bằng chứng và các việc còn tồn đọng. Giữ nguyên trạng thái R02, R03 và BUF. Không công khai, nộp bài, tự mở đợt tiếp theo hoặc tiêu phần thời gian dự phòng.

## 1. Kết quả người chơi phải nhìn thấy

- Mở game thấy tên **Park & Pop**, hình minh họa và nút **Chơi**. Bấm một lần vào màn 1. Chơi lại và Qua màn giữ đúng luồng hiện tại.
- Bảy ô đích nằm ngay trên sân, có đường đi ngang và vạch đỗ riêng. Xe chạy liên tục đến ô của mình, đỗ dưới dạng xe 3D đủ màu, rồi chỉ biến mất khi ghép. Bỏ khay ô màu trên Canvas.
- Chọn nhanh từng xe được phép trong khi xe trước đang chạy. Các xe chia sẻ đường một cách có thứ tự. Ô giữ chỗ phải phản hồi ngay.
- **Chủ dự án đã chọn giữ cách nhóm màu.** Đỏ A, Xanh B, Đỏ C cho thứ tự Đỏ A, Đỏ C, Xanh B. B phải dịch từ ô 2 sang ô 3 kể cả khi đang chạy. Màu mới vào ô trống kế tiếp. Ghép xong dồn trái, giữ thứ tự tương đối.
- Hình ảnh xe và sân rõ hơn khi thu nhỏ. Giữ năm màu dễ phân biệt và chữ tiếng Việt. Art được tạo hình ảnh gốc trước khi import Unity.
- Chỉ Release build Web ở mốc cuối khi đủ điều kiện mục 7. Các đợt trước dùng test phù hợp trong Editor.

### Điểm xuất phát

Bản TASKS ngày 16/12 có 19/22 task DONE, gồm Q02 và E01. Mốc kiểm chứng mã `aadf1fc` từng đạt 173 EditMode, 6 Play Mode, thắng 5 màn trong 69 lượt, 8 chuỗi P04 trong 99 lượt. Tài liệu README đã có mốc `da84306`. Đây là số liệu đối chiếu lịch sử. Xác định HEAD thực tế trước khi giao việc. Không checkout lùi về các SHA này.

Video của chủ dự án cho thấy ở 00:00 đã vào màn 1, ở 00:49.5–00:50.2 xe xanh qua mũi tên giữa rồi thành ô màu, ở 01:27.5 màn 5 có nhiều xe nhỏ sát nhau. Dùng ba cảnh này làm góc so sánh trước/sau. Đọc kích thước và cửa ra từ JSON thật.

Giữ nguyên gói `CarMatch-Web-RC-aadf1fc.zip` trong `Builds/R02/Prep-6fa8550/RC-aadf1fc/` của Release. SHA-256 đã ghi là `584CF5C17FD8F94C154AB44EBB966831CCBEAFD262AC72D703D166182A232299`. Không dọn artifact cũ.

## 2. Điều phối và quyền ghi

1. Đọc `AGENTS.md`, `START_HERE.md` và trong `Docs/` đọc `TASKS.md`, `THREADS.md`, `GAME_DESIGN.md`, `API_CONTRACT.md`, `ARCHITECTURE.md`, `TEST_CASES.md` cùng tài liệu module. Đối chiếu code trước khi dùng tên lớp đề xuất dưới đây. Bỏ qua prompt lịch sử chỉ giao C01/A01 và các SHA cũ.
2. Kiểm tra `git status -sb`, `git rev-parse HEAD`, `git worktree list` và SHA của `develop`. Bảo toàn thay đổi có sẵn. Tạo worktree tích hợp riêng, nhánh cục bộ `upgrade/01-integration` từ `develop` hiện tại đã đủ dependency. Nếu nhánh đã có, xác minh nguồn và tiếp tục đúng checkpoint. Đưa bản kế hoạch vào nhánh để worker đọc được. Chỉ stage file liên quan.
3. Khi chủ dự án gửi lệnh triển khai đi kèm, 00 được điều phối, review và tích hợp cục bộ vào nhánh trên. Mỗi worker dùng nhánh riêng `upgrade/01-<task>` từ SHA tích hợp đủ dependency. Cùng checkout phải làm tuần tự. Kiểm tra HEAD, quyền ghi và đường dẫn thực tế trước khi sửa. Không đổi nhánh dưới Unity Editor đang mở.
4. Worker báo commit, diff, lệnh, bằng chứng thật và giới hạn. 00 kiểm tra rồi mới tích hợp, cập nhật trạng thái và giao task kế. Không cho worker tự merge. Giữ GUID, .meta, tránh thay đổi cấu hình tự sinh. Không reset, force, push, sửa AGENTS, merge vào develop/main hay cài package.
5. Dùng khả năng ủy quyền thực tế của phiên. Theo dõi từng task qua xác nhận nhận việc và kết quả. Worktree chỉ là thư mục Git. Nếu không gửi được tới chat cũ, dùng worker được phép trong phiên. Nếu không có worker, Coordinator có thể lần lượt đảm nhiệm từng vai trò trên nhánh riêng theo lệnh chủ dự án. Ghi rõ hình thức đã dùng. Đừng báo thread đã nhận việc khi chưa có xác nhận.
6. Chỉ 00 quản lý bảng tiến độ đợt này, cập nhật tài liệu contract thay đổi và tổng hợp AI log từ công việc thật. Giữ giới hạn nhật ký hiện hành, lưu chi tiết ở báo cáo đợt nếu cần. Không đánh dấu lại các task cũ. Không mở lại quyền tự động của đợt trước.

| Thread | Vùng ghi, đường dẫn Unity tính từ `Assets/_Game/` |
|---|---|
| 00 Coordinator | `Docs/` phần điều phối, luật và contract, `AI_LOG.md`. Không ghi thay báo cáo level/QA |
| 02 Core | `Scripts/Domain/`, `Scripts/Data/` và EditMode tương ứng. Domain thuần C# |
| 03 Presentation & UI | `Scripts/Application/`, `Scripts/Presentation/`, `Scripts/UI/`, `Scenes/`, `Prefabs/` trừ Art. Duy nhất thread này sửa scene và collider gameplay |
| 04 Level Design | `Resources/Levels/*.json` khi thực sự cần và `Docs/LEVEL_RESULTS.md` |
| 05 Solver & Tools | `Scripts/Solver/`, `Editor/Solver/`, `Tests/EditMode/Solver/` |
| 06 QA | `Tests/EditMode/Integration/`, `Tests/PlayMode/` và `Docs/QA_REPORT.md` |
| 07 Art & Asset | `Editor/Art/`, `Art/Generated/`, `Prefabs/Art/`. Chỉ tạo visual, không thêm gameplay script/collider |
| 01 Release | Đầu ra cục bộ `Builds/Upgrade01/<SHA>/` tại root. Không đổi cấu hình dự án trong đợt này |

Đường dẫn ngoài Unity tính từ root. Mọi thay đổi Unity đi cùng .meta. Nếu cần quyền khác, báo đúng phần bị vướng, tiếp tục việc độc lập.

## 3. Sân và bãi đỗ trong thế giới 3D

### 3.1. Quy ước hình học

`W × H` là phần sân phía trên, chưa tính hai hàng mới. Đọc từ trên xuống. Quy ước cho màn thiết kế mới là W lẻ, W ≥ 7 và H lẻ để cả sân giữ kích thước lẻ. W quyết định việc căn giữa. Với màn cũ, ưu tiên giữ nguyên JSON, bổ sung ô tường ở lớp bố trí để đạt kích thước lẻ. Dùng chung một hàm tính bố cục cho runtime, preview và test.

| Sân thiết kế | Sân hiển thị | Làn lưu thông | Hàng đỗ | Cột đỗ tính từ 1 | Tường ở hàng đỗ |
|---|---|---|---|---|---|
| 7 × 7 | 7 × 9 | 8 | 9 | 1–7 | Không có |
| 9 × 9 | 9 × 11 | 10 | 11 | 2–8 | 1 và 9 |
| 11 × 9 | 11 × 11 | 10 | 11 | 3–9 | 1–2 và 10–11 |

- Trục lưới logic cũ giữ nguyên. Với gốc dưới trái, dùng tọa độ hiển thị tính từ 0, hàng đỗ `y=0`, làn `y=1`, hàng thấp nhất của puzzle `y=2`. Chuyển sang world theo bộ chuyển đổi đang có. Tâm ô đỗ `i` nằm ở `x=(W-7)/2+i` với `i=0..6`. Dùng số ô 1–7 cho người đọc.
- Màn cũ rộng dưới 7 hoặc chẵn lấy W là số lẻ nhỏ nhất ≥ max(7, chiều rộng gốc). Chia cột bù đều hai bên, nếu dư một cột đặt bên phải. H chẵn thì bù tường phía trên. Chẳng hạn 5×5 thành 7×7 sau khi thêm hai hàng và hai cột bên, 8×8 thành 9×11. Không bù ở giữa đường. Giữ ID, tọa độ logic, thứ tự level và khả năng giải. Kiểm tra cửa sát cạnh khi bù tường.
- Không cho đặt xe khởi tạo, tường hoặc vật cản trong làn. Hàng đỗ chỉ chứa bảy vị trí và tường hai đầu. Editor phân biệt ô puzzle được sửa và hai hàng tự sinh, tránh lưu lặp. Với màn mới kích thước không hợp lệ, gợi ý kích thước lẻ gần nhất trước khi lưu. Không phá API nạp dữ liệu cũ và fixture nhỏ hợp lệ.
- `ParkingBayView` hoặc component tương đương chứa bảy anchor thật trong cùng hệ tọa độ với sân. Xe đỗ dùng cùng CarVisual, chỉnh hướng, tỷ lệ vừa vạch, tắt chọn và raycast của xe đã nhận lệnh. Bỏ khay cũ khỏi bố cục và luồng input. Camera lấy đủ bounds mới, chừa HUD và khoảng an toàn.

### 3.2. Chọn đường tới đúng ô

- 04 lập bảng 5 màn gồm W/H gốc, số cột bù, cửa, hàng thấp nhất, xe/tường có thể cản, W/H cuối, số nước đi đầu và lời giải. Đối chiếu màn 4 có 2/18 và màn 5 có 3/24 xe đi được ban đầu theo bản cũ.
- 02 giữ BFS bốn hướng và điều kiện được đi của puzzle. 03 nối đường hợp lệ với làn, chạy ngang đến cột đã giữ rồi rẽ vào ô. Không chuyển xe sang UI, không dịch chuyển tức thì, bỏ điểm dừng và mũi tên đích giữa sân.
- Để xe không phải vòng qua tâm, ưu tiên các điểm xuống làn trên cùng đoạn biên dưới luôn trống và thông với cửa cũ. Chỉ mở rộng điểm nối khi chứng minh tương đương, chẳng hạn đoạn liên tục không có tường/xe ban đầu và trong puzzle xe chỉ bị lấy đi. Chọn đường hợp lệ ngắn nhất tính cả quãng đến ô đỗ, phá hòa ổn định. Lưu bằng chứng. Không mở toàn bộ đáy cho BFS đi vòng qua vật cản.
- Nếu màn bắt buộc qua một cửa, tiếp tục qua cửa như một waypoint, chạy thẳng tới đích mới và ghi rõ màn còn đi qua tâm. Cửa cạnh khác cần đường nối hợp lệ nhìn thấy được. Nếu không thể nối mà không đổi luật, báo riêng màn đó. Không âm thầm cho xe xuyên tường.
- Phần đỗ và làn không làm phát sinh nước đi mới, deadlock mới hay thay đổi kết quả Solver. Không nhân đôi thuật toán đường đi ở UI.

## 4. Chọn liên tiếp, giữ chỗ và ghép ba

### 4.1. Một nguồn tính luật, nhiều xe có thể đang chạy

Giữ `MoveResolver` và `HolderRules` làm nguồn quyết định duy nhất. Tận dụng dữ liệu kết quả hiện có. Nếu thiếu, bổ sung thông tin chỉ đọc về đường, thứ tự ID sau chèn trước ghép, ID bị ghép, thứ tự sau dồn và kết quả. Không đưa coroutine hay thời gian thực vào Domain. Bảo toàn API v1 khi có thể. Những tên mới bên dưới là gợi ý.

| Dữ liệu ở Application | Trách nhiệm |
|---|---|
| `sessionId`, `seq`, `carId` | Tách phiên chơi, thứ tự lệnh và định danh xe. Không dùng index ô làm ID xe |
| `predictedState` | Trạng thái logic sau các lệnh đã chấp nhận theo thứ tự bấm, kể cả xe đang chạy. Dùng xét lệnh kế tiếp |
| `movePlan` | Snapshot bất biến cho từng lệnh, có trạng thái trước ghép và sau ghép, không gọi resolver lần hai khi xe đến |
| `reservations` | Ánh xạ ID sang đích hiện hành cho cả xe đang chạy và đã đỗ trong cùng đợt. Tính lại từ thứ tự sau chèn mỗi khi nhận xe |
| `motion` | Ô vật lý đang chiếm, đoạn đang đi, ô sắp đi vào, chờ, đỗ hoặc giải phóng. Tách khỏi đích logic |
| `presentedState` | Lần hiển thị đã hoàn tất theo đúng seq. HUD, hiệu ứng và kết quả chỉ tiến về phía trước |

**Quy trình nhận một lệnh**

1. Khi Playing, nhận một lần nhấn mới từ một con trỏ. Tối đa một ID mỗi frame, khoảng cách đề xuất 120 ms giữa hai lệnh hợp lệ, cấu hình được. Loại click xuyên UI, giữ chuột, chuột giả do touch và ID đã được chọn. Hai ngón cùng frame chỉ nhận một. Lệnh bị bỏ không tự chạy muộn.
2. Xét xe theo `predictedState`. Nếu bị chặn, lắc nhẹ và không chiếm chỗ, không tăng seq hay làm mất lượt tiếp theo. Xe vừa được mở đường có thể nhận lệnh, nhưng chỉ đi vào ô sau khi xe trước thực sự rời ô.
3. Với lệnh hợp lệ, áp dụng resolver đúng một lần, cấp seq và giữ chỗ ngay. Tắt chọn trên xe đó. Màu mới nối cuối, màu đã có chèn sau xe cuối cùng cùng màu. Cập nhật đồng thời bản đồ đích cho mọi ID bị ảnh hưởng, bao gồm xe đã đỗ.
4. Khởi động xe khi đoạn đường trước mặt an toàn. Hai xe không vướng nhau phải có thời điểm **cùng chuyển động**. Không đợi xe A đỗ xong mới khởi động B. Giữ thứ tự xác nhận đến bãi theo seq. Xe đi đường ngắn hơn có thể giảm tốc hoặc chờ trước điểm nhập làn.
5. Đến khi một lệnh tạo bộ ba hoặc kết thúc màn, chốt nhóm lệnh hiện tại ở thứ tự trước ghép. Giữ nguyên bảy vị trí vật lý cho đến khi trình diễn xong. Nếu chưa kết thúc, vẫn nhận các lựa chọn hợp lệ sau đó theo trạng thái dự kiến sau ghép, giữ đích trong nhóm kế, chờ dồn xong mới vào bãi. Có dấu phản hồi cho xe đang chờ. Không cho hai nhóm chiếm cùng một ô vật lý. Giới hạn tổng lệnh chưa trình diễn ở 7, báo bận ngắn khi hết chỗ, không tích click vô hạn.
6. Chỉ ghép khi các xe liên quan đã đỗ và các lệnh trước đã được trình diễn theo thứ tự. Nháy đúng ba xe, thu nhỏ/biến mất đồng thời, rồi dồn trái theo thứ tự còn lại. Trong lúc này dùng phiên bản đích đã chốt, chưa vẽ chồng các đích của nhóm kế. Khi dồn xong, mở nhóm kế. Mỗi ID chỉ được giải phóng một lần.
7. Nếu resolver đã báo Win/Lose, dừng nhận xe ngay. Chờ hoạt ảnh của lệnh cuối và ghép/dồn hoàn tất mới hiện kết quả đúng một lần. Xe thứ 7 ghép được thì xét kết quả sau ghép. Xe thứ 7 không ghép thì thua do đầy bãi kể cả khi có màu lặp. Tôn trọng ưu tiên deadlock hiện hành.
8. Restart, Retry, Next hoặc unload tăng `sessionId` trước khi hủy chuyển động, xóa lệnh, đặt lại đồng hồ và trả visual về trạng thái sạch. Callback phiên cũ không được đổi HUD, sinh xe hay hiện kết quả. Resize chỉ đổi phép chiếu. Khi mất focus, xóa trạng thái con trỏ đang giữ để tránh click ma.

**Xung đột khi xe chạy.** Ưu tiên giải pháp đơn giản có kiểm chứng. Cho xe đi song song ở các đoạn độc lập, giữ quyền đi qua đoạn chung hẹp theo seq. Chỉ cho một xe chạy ngang trên làn nếu chưa có bộ điều phối nhiều xe an toàn. Đặt điểm chờ trước khi vào làn. Giữ ô cũ cho tới khi thoát, không cho hai xe đi ngược trên cùng cạnh. Khi đổi đích, cập nhật từ waypoint an toàn kế tiếp, không giật ngược hoặc xuyên xe. Dịch phải từ phải sang trái, dồn trái từ trái sang phải hoặc cùng dịch theo một khối bảo toàn khoảng cách. Nếu đích mới của xe trước bị xe đang đỗ chiếm, giải phóng đường bằng cách dịch xe đang đỗ trước. Không giữ khóa làn trong lúc chờ chính thao tác cần làn đó. Nếu phát hiện kẹt, ghi ID, seq, ô và lý do chờ để sửa, không dùng teleport để vượt test.

### 4.2. Kịch bản bắt buộc để duyệt cơ chế

Dùng fixture đường đủ dài. A, B, C, D, E, F là ID khác nhau. Mỗi lần bấm cách nhau trên ngưỡng. Ví dụ này mô tả thứ tự mục tiêu kể cả khi xe chưa đến.

| Lệnh | Các ô từ trái sang phải | Điều cần nhìn thấy |
|---|---|---|
| Đỏ A | A | Ô 1 báo giữ chỗ ngay |
| Xanh B | A · B | B chạy tới ô 2 khi A còn chạy |
| Đỏ C | A · C · B | C vào ô 2, B đổi đích sang ô 3. Thử cả B đang chạy và B đã đỗ |
| Vàng D | A · C · B · D | D giữ ô 4 |
| Đỏ E | A · C · E · B · D | E vào ô 3. B và D sang 4, 5. Chưa xóa A, C khi E chưa đến |
| Ghép A, C, E | B · D | B và D dồn về 1, 2. Không biến thành ô màu |
| Tím F | B · D · F | F vào ô 3. Thử bấm F cả lúc E đang chạy lẫn khi vừa dồn xong |

Chạy cùng chuỗi ở tốc độ chậm và nhanh, so thứ tự ID, trạng thái cuối và số lần phát hiệu ứng. Test thêm trường hợp xe sau cùng màu với B sau khi dồn.

## 5. Màn bắt đầu và mỹ thuật

### 5.1. Presentation

- Dùng scene Gameplay hiện có, thêm trạng thái Start và lớp UI phủ kín. Chặn raycast xuống sân, ẩn HUD chơi và bảng kết quả. Khi bấm **Chơi**, tiêu thụ sự kiện, đợi nhả con trỏ rồi bật nhận xe, chỉ khai màn 1 một lần. Không cần thêm scene vào build.
- Nền xanh bạc hà như bản hiện tại, nhựa đường xanh xám đậm, vạch kem, nút vàng đậm, tên game nổi rõ. Trên màn bắt đầu chỉ cần một hành động chính. Dùng font tiếng Việt hiện có, kiểm tra các glyph mới. Giữ luồng xử lý lỗi tải dữ liệu.
- Khi chơi, giữ thanh Màn, Còn xe và Chơi lại. HUD trừ xe đúng một lần cho mỗi lệnh được nhận. Không tính cả xe đã đỗ và xe đang tới vào số còn có thể chọn. Không để HUD che hàng trên. Kiểm tra màn nhỏ 640×308 với độ rõ chữ ít nhất tương đương Q02.
- Vạch đỗ luôn nhìn được ngoài thân xe. Ô trống có viền chữ U và vạch góc. Ô đã giữ có vạch sáng/ngắt quãng và dấu hướng. Ô có xe hiển thị xe thật cùng bóng tiếp xúc. Ghép dùng xung sáng ngắn. Không chỉ dựa vào màu để báo giữ chỗ.

### 5.2. Art tạo ảnh trước khi import

07 được dùng công cụ tạo ảnh sẵn có trong phiên cho đợt này. Chỉ dùng hình gốc của dự án hoặc tự tạo. Không tải bộ asset, logo hay nhân vật bên ngoài. Tạo bản nháp ngoài Assets, chọn bản đạt rồi mới import. Kích thước dưới đây là **kích thước PNG bàn giao**, cần đo lại sau xử lý. Chốt tỷ lệ với 03 trước khi sinh ảnh.

| Tên gợi ý | Đầu ra | Cách dùng |
|---|---|---|
| `StartHero.png` | 1024 × 512, RGBA, nền trong | Hai hoặc ba xe đồ chơi bo tròn trên đoạn đường cong. Giữ trọn hình trong vùng giữa 85%. Chèn tiêu đề và nút riêng trong Unity |
| `PlayButton.png` | 512 × 160, RGBA | Nút vàng nổi không chữ, lề 9-slice gợi ý 40 px ngang, 32 px dọc, có trạng thái nhấn bằng UI |
| `ParkingMark.png` | 256 × 256, RGBA | Một mẫu vạch chữ U nhìn từ trên, nền trong, mở về phía làn. Có thể thay bằng mesh vạch chính xác và dùng chung material |
| `RoadDetail.png` | 512 × 512, lặp liền mạch, tùy chọn | Bề mặt đường ít nhiễu. Bỏ ngay nếu làm xe khó đọc hoặc có đường nối rõ |

**Prompt mẫu cho ảnh chính của 07**

> Minh họa game giải đố đỗ xe đồ chơi 2.5D nguyên bản, khung ngang 2:1, góc nhìn từ trên hơi nghiêng, xe đỏ san hô và xanh lam có kính xanh đen, bánh nhỏ, đường cong nhựa xanh xám, viền kem, bóng mềm, tạo khối rõ khi thu nhỏ. Cụm hình gọn ở trung tâm, khoảng trống trong suốt quanh mép. Không chữ, số, logo, watermark hay giao diện. Xuất nền trong suốt, đích cuối 1024 × 512 px.

Chỉ sinh từng asset cần dùng. Không tin kích thước ghi trong prompt. Kiểm tra chiều rộng/cao, alpha thật, mép trắng, vùng an toàn, độ sắc khi thu nhỏ và kích thước sau import. Nếu công cụ trả kích thước khác, căn giữa và scale đồng tỷ lệ, thêm khoảng trong suốt hoặc crop có kiểm soát. Không kéo méo xe. Ảnh UI dùng Sprite, kiểm tra Max Size, nén và 9-slice. Ghi prompt, nguồn, kích thước thật và file đã chọn. Nếu phiên thiếu công cụ sinh ảnh, dùng render xe thật qua camera trong Editor cho ảnh chính và tạo vạch/nút bằng code, ghi rõ cách thực hiện.

### 5.3. Model xe và sân

Bắt đầu với generator/prefab hiện có. Codex viết C# Editor dựng thân mesh vát góc, mui nhỏ hơn thân, kính đậm, đèn trước/sau khác nhau, bánh tách nhẹ và bóng tiếp xúc rẻ. Không cần Blender cho mức nâng cấp này. Giữ renderer Body, pivot, hướng, tỷ lệ, GUID, năm material dùng chung và phần chọn xe của Presentation. Hạn chế material mới trên mỗi xe, tránh shader phức tạp và hiệu ứng hậu kỳ nặng.

Đánh giá trước bằng một xe ở kích thước thật của màn 5 và một ô đỗ, rồi mới nhân ra năm màu. Nếu bánh/đèn làm rối, ưu tiên silhouette và mảng màu. Tường có cạnh vát nhẹ, làn có dấu hướng nhỏ, giữ tương phản tốt. Chạy generator hai lần không làm đổi GUID, sinh trùng hoặc ghi đè ảnh chỉnh tay. Bàn giao ảnh chụp góc camera chơi thật, không chỉ ảnh prefab phóng to.

## 6. Danh sách task và thứ tự giao

Mọi task mới bắt đầu ở TODO. Các khoảng dưới là ước lượng khi có worker song song, cần điều chỉnh theo máy và tốc độ import. Mốc T tính từ lúc nhận lệnh. Không lấy thời gian dự phòng nộp bài. Dành trước thời gian cho R02/R03 sau này. Nếu chậm, bỏ texture phụ, biến thể xe và hiệu ứng trang trí trước. Không cắt kiểm tra luật.

| ID | Thread | Cần xong | Việc giao và điều kiện trả task |
|---|---|---|---|
| UPG-00 | 00 | — | Xác nhận SHA, worktree, quyền điều phối, RC cũ, rà API và chốt contract tối thiểu. Tạo bảng theo dõi đợt |
| UPG-L | 04 | UPG-00 | Kiểm kê năm JSON theo mục 3, báo cổng, chỗ có thể nối thẳng và bảng chuyển kích thước. Giữ nguyên JSON nếu bố trí tự sinh đủ |
| UPG-C | 02 | UPG-00 | Rà resolver, thêm snapshot còn thiếu và hàm hình học thuần dùng chung. Test giữ nhóm, ID, lượt 7, BFS và kích thước. Không viết lại luật đã đúng |
| UPG-A | 07 | UPG-00 | Làm asset mục 5, giao sớm kích thước, pivot, tên prefab và ảnh xem trước cho 03. Kiểm tra import, shader và generator |
| UPG-M | 03 | UPG-00 | Dựng Start, nút Chơi, chặn input xuyên UI và giữ Retry/Next bằng placeholder. Không chờ Art |
| UPG-Q0 | 06 | UPG-00 | Lập đối chiếu test cũ → mới, fixture và ma trận mục 7. Chỉ chuẩn bị, chưa tuyên bố PASS |
| UPG-P | 03 | UPG-M, UPG-L, UPG-C | Dựng sân, camera, 7 ô thật, xe chạy đến ô, nhóm và dồn với thao tác chậm. Kiểm tra trước trên màn nhỏ và màn 5 |
| UPG-S | 05 | UPG-C, UPG-L | Kiểm tra Validate/Solve All, DFS, replay, preview và ràng buộc màn mới trong E01. Không tạo solver hoặc luật thứ hai |
| UPG-F | 03 | UPG-P | Nhận lệnh liên tiếp, giữ chỗ, đổi đích đang chạy, chờ đường, ghép, dồn, hủy phiên. Quay lại chuỗi A–F, test hai nhánh lượt 7 |
| UPG-Q1 | 06 | UPG-P, UPG-Q0 | Viết/cập nhật test tích hợp và Play Mode theo contract. Dùng fixture riêng. Có thể chạy song song UPG-F, ghi rõ ca chờ tính năng |
| UPG-V | 03 | UPG-F, UPG-A | Tích hợp visual và UI cuối, xử lý resize và trạng thái đích. Chỉ 03 sửa scene. Đối chiếu ảnh trước/sau |
| UPG-Q2 | 06 | UPG-V, UPG-Q1, UPG-S | Kiểm thử tích hợp trên cùng SHA ứng viên, xác nhận toàn bộ nhóm bắt buộc trong Editor. Báo lỗi đúng thread và kiểm tra lại |
| UPG-W | 01 + 06 | UPG-Q2 đạt | 01 build Web cục bộ một lần theo mục 7. 06 dùng cùng gói để kiểm tra và đối chiếu độc lập |
| UPG-END | 00 | UPG-W đạt | Chốt báo cáo, SHA, đường dẫn chạy thử cục bộ, bằng chứng, hạn chế và đề xuất chủ dự án duyệt. Dừng |

**Lịch gợi ý, khoảng 8–11 giờ nếu các bước thuận lợi**

- T+0–0,5 giờ làm UPG-00. T+0,5–2 giờ mở L, C, A, M và Q0 theo tài nguyên sẵn có. Art có thể tiếp tục lâu hơn. Ưu tiên C và L để mở việc cho 03.
- T+2–4 giờ triển khai P và S. T+4–7 giờ ưu tiên F song song Q1. Cho 03 thử trước một lượt thay đổi đích khi B còn đang chạy.
- T+7–9 giờ hoàn thiện V và Q2. T+9–11 giờ dành cho W và END. Tích hợp sớm khi đạt, không đợi hết khung thời gian.
- Một lượt Unity nặng tại một thời điểm trên máy hạn chế. Worker khác có thể đọc, viết, review hoặc chạy kiểm tra thuần C#. Không mở hai Editor cùng checkout. Không chạy lại toàn bộ test ở mọi worker.

### Mẫu prompt 00 gửi cho từng thread

Thay các trường trong ngoặc vuông bằng giá trị thật và trích dòng việc tương ứng. Không giao phụ thuộc chưa tích hợp.

```text
Bạn là [thread] của Park & Pop, chỉ làm [UPG-ID] trên [worktree/branch] từ [SHA].
Đọc AGENTS.md, Docs/CARMATCH_UPGRADE_01.md mục [số mục], Docs/THREADS.md,
tài liệu module và code hiện tại. Kiểm tra git status -sb, git rev-parse HEAD.
Báo SHA, đường dẫn sẽ sửa, contract cần dùng và cách kiểm tra, sau đó tiếp tục nếu đúng.
Việc cần giao [nội dung dòng task]. Chỉ ghi [vùng sở hữu] và .meta tương ứng.
Nghiệm thu [các ca cần chạy]. Chạy kiểm tra nhỏ nhất đủ chứng minh thay đổi.
Không build Web trừ khi bạn là 01 đang làm UPG-W đã được 00 mở.
Không tự merge, push, deploy hay sửa task khác. Bảo toàn thay đổi đang có.
Gửi lại 00 bằng tiếng Việt gồm task, SHA gốc/commit, file, lệnh và kết quả thật,
đường dẫn bằng chứng, phần chưa chạy, blocker, ảnh hưởng API và dữ liệu AI log.
Dừng sau task. Nếu không có kênh gửi trực tiếp, trả báo cáo trong phiên được giao.
```

## 7. Nghiệm thu và ngân sách build

### Kiểm tra trước Web

| Mã | Môi trường và ca kiểm tra | Tiêu chí đạt |
|---|---|---|
| K01 | EditMode, 5 màn thật và mẫu 5×5, 6×6, 7×7, 8×8, 9×9, 11×9 | W/H hiển thị lẻ, đúng 7 ô, đúng hai hàng, không spawn ở làn. Save/load E01 không cộng thêm hai hàng lần nữa |
| K02 | EditMode, kiểm chứng cửa và BFS | Có đường bốn hướng hợp lệ, không xuyên xe/tường, xe bị chặn vẫn bị chặn. Không mở đường tắt làm sai độ khó. So nước đi hợp lệ trước/sau ở các state replay |
| K03 | EditMode, Solver và chuỗi cũ | Validate/Solve đủ 5 màn, replay 5 lời giải và 3 nhánh thua. So ID, trạng thái, đỉnh bãi, lý do thua. Thử màn 6 trong bộ nhớ |
| K04 | EditMode và Play Mode, màn 3 từ cùng 6 nước cũ | ID 8 ghép [0,5,8], còn [1,4,2,3] và Playing. ID 7 thua HolderFull với 5 xe còn trên sân. Không nhận xe thứ 8 ở nhánh thua |
| K05 | Play Mode, Start và vòng chơi | Khởi động chưa nhận chọn xe. Bấm Chơi một lần chỉ vào màn 1. Retry/Next chính xác. Thắng màn 5 chỉ hiện hoàn thành một lần. Có xử lý dữ liệu lỗi, deadlock ban đầu |
| K06 | Play Mode, fixture đường dài | Click cùng frame, click đúp, hai ngón, giữ, bấm xe đang chạy, click xuyên UI không tạo lệnh thừa. Hai lần bấm hợp lệ cách 150–200 ms với ngưỡng 120 ms cho thấy hai xe cùng chạy, ô 1 và 2 đã được giữ |
| K07 | Play Mode, ví dụ A–F | Chứng minh B đổi đích đúng khi đang chạy và khi đã đỗ. F nhận đúng chỗ sau ghép. Không trùng ID, đích trong cùng nhóm, không xử lý ghép hai lần |
| K08 | Play Mode, xung đột | Thử hai đường chung nút, đoạn hẹp, xe sau ngắn đường hơn, vừa mở đường, bãi gần đầy và lệnh ngay lúc dồn. Không xuyên nhau, không kẹt, kết quả giống chơi chậm |
| K09 | Play Mode, hủy phiên | Restart khi xe đang chạy, chờ, đổi đích, ghép, dồn và sắp hiện kết quả. Sau đó chờ đủ lâu để phát hiện callback cũ. Bãi sạch, không mất xe hay hiện popup cũ |
| K10 | Game View, 640×308, 640×360, 1280×720 và dọc 360×640 | Thấy đủ sân và bảy vạch, không che HUD. Chữ có dấu, năm màu dễ nhận, không hồng shader. Resize giữa lượt vẫn chọn đúng xe |
| K11 | Editor tích hợp | Chạy trọn EditMode và Play Mode một lần trên ứng viên. Đối chiếu danh sách test với mốc 173 + 6. Ghi lý do đổi test cũ, không bỏ qua ca lỗi hoặc cố giữ đúng số lượng bằng cách giảm bao phủ |

**Cập nhật cách đo.** Test cũ kiểm tra khóa suốt animation cần chuyển thành K06–K09. Test tự vào màn phải đi qua Start. Thay phép đọc pixel giữa bảy ô UI cũ bằng kiểm tra ID và đích trong test, kết hợp ảnh tại anchor thật. Chụp cả lúc di chuyển và đứng yên. Giữ kiểm tra thứ tự nhóm màu. Kèm clip hoặc chuỗi ảnh có timestamp khi A và B cùng chạy, B đổi đích, ghép và dồn. Tách ảnh giả lập khỏi kiểm tra bằng tay. Không đưa công cụ test vào runtime phát hành.

### Quy tắc Web

1. UPG-00 tới UPG-Q2 dùng **0 build Web**. Worker chạy test mục tiêu trong Editor. Sửa tài liệu thuần túy không cần build. Nếu thiếu bằng chứng, ghi NOT RUN, không suy diễn từ RC cũ.
2. Chỉ mở UPG-W khi K01–K11 đạt, không còn lỗi nghiêm trọng, code/asset đã chốt ở một SHA. Cần một lượt Web vì đã đổi input, camera, UI và material. Nếu đã có artifact được xác minh từ đúng nguồn, cấu hình và nội dung runtime đó thì tái sử dụng.
3. Release build một lần từ ứng viên sạch vào thư mục mới. Một scene Gameplay, năm JSON, đủ font, không có fixture, Editor hoặc test trong gói. Ghi SHA, BuildReport, kích thước và mã băm. Serve qua HTTP loopback. Không deploy.
4. Dùng cùng gói trên Chrome và Edge. Kiểm tra tải, Start, click nhanh và đổi đích, thắng cả 5 màn, hai nhánh lượt 7 màn 3, restart đang chạy, resize, fullscreen, mất/nhận focus và iframe cục bộ. Đối chiếu màu, viền, HUD, Console và kích thước gói với RC. Tách cảnh báo shader/WebGL đã có khỏi lỗi mới. Không lặp hàng trăm ảnh khi đã đủ bằng chứng cho thay đổi.
5. Lỗi server, cache, thao tác hoặc script kiểm thử thì sửa cách thử và dùng lại gói. Chỉ build lại khi có lỗi chặn cần sửa nội dung gói, đã có SHA sửa và test liên quan đạt. Ghi lý do mỗi lần. Nếu cùng lỗi còn sau lần sửa, báo blocker cùng bằng chứng, không lặp build vô hạn.

## 8. Điều kiện dừng và báo cáo cho chủ dự án

- 00 duy trì ID, chủ sở hữu, SHA gốc, SHA kết quả, trạng thái, test, bằng chứng và blocker. Dùng TODO, RUNNING, REVIEWED, INTEGRATED, VERIFIED, BLOCKED và NOT RUN đúng nghĩa. Sau mỗi lượt tích hợp, chọn việc đã đủ phụ thuộc tiếp theo.
- Nếu bị chặn vì thiếu công cụ, quyền hoặc khác biệt luật, tiếp tục các việc độc lập. Nếu chưa thể xác minh Web, bàn giao trạng thái **đạt Editor, Web chưa xác minh** khi đúng thực tế. Không đóng VERIFIED cho phần chưa chạy.
- Khi hoàn tất, gửi chủ dự án nhánh và SHA, link hoặc cách chạy bản cục bộ, ảnh màn bắt đầu và màn 1/5, clip chọn nhanh, bảng PASS/FAIL/NOT RUN, số lần build và lý do, các màn còn qua cửa giữa, thay đổi so với RC, hạn chế và danh sách bước chủ dự án nên chơi thử.
- Bài thử nhanh cho chủ dự án gồm mở game → Chơi → bấm hai xe có đường → chèn xe trùng màu → quan sát ghép và dồn → Chơi lại giữa đường → kiểm tra màn 5 ở cửa sổ nhỏ. Dùng fixture riêng cho tổ hợp không có sẵn ở màn đầu.
- Dừng sau báo cáo. Giữ nguyên develop/main và RC cũ để chủ dự án quyết định tích hợp. Không làm Garage, màn 6 phát hành, nâng cấp khác, R02, R03 hay BUF.
