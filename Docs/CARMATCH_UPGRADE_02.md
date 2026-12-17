# Park & Pop · Tiếp quản dự án và kế hoạch Upgrade 02

Dành cho chủ dự án, 00 Coordinator và các thread 01–07. Đặt tệp ở `Docs/CARMATCH_UPGRADE_02.md` trong repo. Phần I là hồ sơ tiếp quản. Phần II là kế hoạch triển khai. Phần III có prompt để giao việc. Đây là tài liệu kế hoạch, chưa có thay đổi mã hay kết quả kiểm thử của Upgrade 02.

**Bản cập nhật sau báo cáo 05 và xác nhận của chủ dự án.** Chỉ chấm số lần chọn xe hợp lệ trong lần chơi thắng. Giữ 3 sao cho cả hai người thắng màn 12 xe bằng 12 lượt, dù đỉnh bãi khác nhau. Bổ sung cả Solver Dashboard và Visual Replay trong Unity Editor. Ưu tiên sửa lỗi đổi tab trên Web. Bản này thay thế nội dung kế hoạch và prompt trước đó.

## I. Hồ sơ tiếp quản

### 1. Mục tiêu và phạm vi đã xác nhận

- Game giải đố Park & Pop, góc nhìn 2.5D, chạy Web bằng Unity 6.3 LTS `6000.3.10f1`. Mục tiêu do chủ dự án đặt là Advanced. Khung ban đầu 72 giờ, dự kiến 12 giờ làm mỗi ngày. Chưa biết số giờ còn lại.
- Bản hiện tại có 5 màn chơi thật. Người chơi chọn xe có đường thoát, gom ba xe cùng màu trong bãi 7 chỗ và dọn hết xe. Giữ công cụ kiểm tra màn cho người thiết kế. Theo trích đoạn đề bài do chủ dự án cung cấp, tự kiểm có lời giải **hoặc** tìm số bước tối thiểu đều là hướng làm điểm cộng.
- Garage là mục tùy chọn đã hoãn. Đợt này giữ 5 màn thật, giữ luật và chất lượng Web, tập trung vào phản hồi xe, sảnh, tiến độ, quay lại, chấm sao và hai công cụ trình diễn Solver.

### 2. Kiến trúc và quyền ghi

Thông tin về thư mục lấy từ `THREADS.md` đã chia sẻ. Báo cáo Upgrade 01 xác nhận các thành phần chính. Coordinator cần kiểm tra đường dẫn thực, asmdef và quyền ghi ở SHA hiện tại trước khi phân công. Mọi đường dẫn `Scripts/`, `Tests/`, `Art/`, `Prefabs/`, `Resources/`, `Scenes/` và `Editor/` bên dưới đều tính từ `Assets/_Game/`.

| Nhóm | Vùng phụ trách theo lịch sử | Vai trò cần bảo toàn |
|---|---|---|
| 00 Coordinator | Tài liệu chung ở gốc, `Docs/`, `AI_LOG.md` | Chốt giao diện giữa nhóm, phân việc, duyệt bằng chứng, tích hợp và tổng hợp báo cáo. |
| 01 Release | `Builds/` cục bộ, cấu hình phát hành theo quyền cũ | Đóng gói Web, ghi SHA, kiểm tra nội dung và phục vụ qua HTTP. Giữ nguyên cấu hình nếu chưa có lý do và duyệt. |
| 02 Core Gameplay | `Scripts/Domain/`, `Scripts/Data/`, test EditMode tương ứng | Luật C# thuần, dữ liệu và kiểm tra màn. `MoveResolver` và `HolderRules` là căn cứ xử lý lượt. |
| 03 Presentation & UI | `Scripts/Application/`, `Scripts/Presentation/`, `Scripts/UI/`, `Scenes/`, `Prefabs/` trừ Art | Một scene Gameplay, điều phối lệnh, diễn hoạt, hiển thị, tương tác, collider và prefab gameplay. Kiểm tra vị trí thật của `MouseFocusGuard.jslib`. |
| 04 Level Design | `Resources/Levels/*.json`, `Docs/LEVEL_RESULTS.md` | Danh mục màn, dữ liệu chơi thử. Giữ nguyên năm JSON trong đợt này. |
| 05 Solver & Tools | `Scripts/Solver/`, `Editor/Solver/`, test Solver | Preview, lưu và tải, tìm lời giải và xác minh bằng replay logic, bổ sung Dashboard và Visual Replay. |
| 06 QA | `Tests/EditMode/Integration/`, `Tests/PlayMode/`, báo cáo QA | Kiểm thử xuyên hệ thống, kiểm chứng độc lập trên cùng bản Web. |
| 07 Art & Asset | `Editor/Art/`, `Art/Generated/`, `Prefabs/Art/` | Mesh, vật liệu, đèn, hiệu ứng và hình ảnh gốc. 03 nối vào game. |

### 3. Tính năng đã có và quan sát từ video

- Mở scene thấy tiêu đề Park & Pop, hình hai xe và nút **Chơi**. Bản hiện tại đi thẳng vào màn 1. HUD có chỉ số màn, xe còn lại và **Chơi lại**. Đã có kết quả thắng, thua, màn tiếp và hoàn thành bộ màn.
- Xe có thân vát, kính, bánh và đèn riêng. Hình StartHero được sinh bằng AI. Bãi 3D hiện xe thật, vạch chữ U và dấu giữ chỗ. Đường chạy độc lập có thể diễn ra đồng thời.
- Video `Screen Recording 2026-12-16 155942.mp4` cho thấy tiêu đề ở giây 0, kết quả màn 1 ở giây 8, HUD “Còn 0 xe” khi ba xe vẫn còn trên bãi ở giây 16, màn 5 ở giây 64 và bảng hoàn thành chỉ có **Chơi lại** ở giây 88. Dùng các mốc này để kiểm tra giao diện trước và sau.

### 4. Quyết định kỹ thuật cần giữ

1. Hợp đồng v1.1 tách puzzle khỏi bố trí. JSON chỉ lưu puzzle. Sinh thêm một làn trống và một hàng đỗ. Sân 7×7 thành 7×9, 9×9 thành 9×11. Giữ chiều ngang lẻ, bảy chỗ chính giữa, bù tường hai mép khi cần.
2. Tìm đường trống theo bốn hướng. Xe bị chặn giữ phản hồi lắc khi bấm. Lệnh hợp lệ giữ chỗ ngay. Khoảng cách mặc định 120 ms, tối đa 7 lệnh chờ trình diễn. Hai giới hạn “7 lệnh” và “7 ô” có mục đích riêng.
3. Đường riêng cho phép chạy song song, đoạn chung chờ nhau, xe vào làn theo thứ tự. **Đỏ → Xanh → Đỏ** cho kết quả **Đỏ → Đỏ → Xanh**. Xe Xanh có thể đổi đích ngay giữa đường.
4. Xử lý bộ ba trước khi xét đầy bãi. Nếu lệnh thứ bảy ghép được, giải phóng ba xe và dồn trái. Nếu bãi còn đầy sau xử lý thì thua, kể cả khi một màu có hai xe. Giữ phát hiện hết nước đi và điều kiện thắng hiện hành. Mọi kiểm tra dựa vào kết quả logic.
5. Dùng lại tài nguyên dự án và khả năng sinh hình bằng Codex. Giữ GUID và .meta. Không có yêu cầu thêm Blender, gói bên ngoài hoặc thay toàn bộ art.

### 5. Mốc tiến độ đã có bằng chứng

| Nội dung | Theo `UPGRADE_01_REPORT.md` và `UPGRADE_01_STATUS.md` |
|---|---|
| Tích hợp | `upgrade/01-integration` đã được tích hợp cục bộ vào `develop` ở `2d679e4a9316dce1cc7a1881c81e385bda2d9002`. Đây là mốc báo cáo, cần kiểm tra lại HEAD hiện tại. |
| Bản Web lần 2 | `225c19b1d5443c938ec8c3510235d61e5c53ce7f`. Báo cáo xác nhận mã game, asset và cấu hình trùng mốc tích hợp. |
| Unity | 223/223 EditMode, 21/21 Play Mode đạt trên SHA bản Web lần 2. Đây là số liệu cũ, không dùng làm kết quả mới. |
| Puzzle | Solver thắng 5 màn với tổng 69 lượt. Tám chuỗi đối chiếu khớp 99/99 lượt. Màn 6 từng được thử trong bộ nhớ. |
| Web cục bộ | Chrome và Edge đều qua chuỗi 69 lượt thắng và 7 lượt nhánh thua, resize, iframe, fullscreen. Vẫn có lỗi focus. |
| Phát hành | Giữ `main`, bản RC cũ, R02, R03 và BUF. Chưa có bằng chứng phát hành công khai từ các báo cáo này. |

### 6. Tồn đọng và giới hạn thông tin

- **P1 vẫn mở trên Chrome và Edge.** Ở màn 1 giữ chuột trên nền trống, đổi tab, nhả ở tab kia, quay lại đợi khoảng 0,6 giây. Rê thẳng lên xe đỏ dưới trái có thể tự chọn xe 0. Nếu rê qua nền trước, lần bấm đầu có thể bị bỏ. Chơi lại cũng có thể cần hai lần bấm. Bản sửa trước đã xử lý một tình huống kéo khác. Chủ dự án chấp nhận ngoại lệ khi tích hợp Upgrade 01.
- Có log Shader và WebGL tương tự RC. Ảnh cũ chưa thấy xe hồng hay mất hình. Chuột vật lý, cảm ứng thật và host công khai được ghi NOT RUN. Các ca tự động không thay thế kết quả thiết bị thật.

- Báo cáo 05 đã xác nhận menu và thuật toán tại mốc nêu ở A. Người soạn kế hoạch chưa trực tiếp mở repo Unity, chưa kiểm tra dữ liệu lưu hiện tại hoặc toàn văn đề gốc. Cần đối chiếu repo trước khi triển khai. Chưa có bằng chứng triển khai Dashboard hay phát lại bằng hình ảnh ở Upgrade 01.

### 7. Phạm vi nâng cấp được yêu cầu

Xe thể hiện ba trạng thái, Chơi mở sảnh, sảnh báo tiến độ và có thể hiển thị màn khóa ngoài năm màn thật, chấm sao theo số lần chọn xe hợp lệ và thêm đường về sảnh khi đang chơi. Bổ sung Solver Dashboard và Visual Replay. Ưu tiên sửa P1 đổi tab trong bản này. Chi tiết thiết kế ở phần II chỉ là đề xuất trừ những phần ghi rõ đã chốt.

### 8. Cách làm việc của chủ dự án

Tài liệu, báo cáo và prompt bằng tiếng Việt. Dùng Codex App với nhiều thread, chia theo quyền ghi và worktree. Muốn giao một mục tiêu cho Coordinator rồi nhận báo cáo, giảm thao tác tay và có thể để máy chạy dài. Đợt mới nhất làm trên `develop` nên lấy đây làm căn cứ thay cho hướng dẫn Foundation cũ trên `main`. Chỉ Coordinator tích hợp vào nhánh công việc. Ưu tiên kiểm tra nhỏ đúng phạm vi, tránh chạy Unity nặng đồng thời và tránh build Web lặp lại. Không tự chuyển sang đợt sau khi chưa được giao.

## II. Kế hoạch kỹ thuật Upgrade 02

### A. Solver hiện có và hai công cụ cần thêm

**Theo báo cáo thread 05** tại `develop` phiên bản `d9083456d47e6808f4ea47a5a90ceada1593880f`, dữ liệu, mã và cấu hình Unity khớp bản QA `225c19b`. Đây là đối chiếu với kết quả cũ. Cần xác minh HEAD thật trước khi làm. Trong phiên rà soát đó, 05 chưa chạy lại Unity.

#### A1. Cách kiểm tra bản hiện tại

1. Mở Unity, chờ biên dịch. Mở **Window → General → Console**. Không cần vào Play Mode.
2. Trong **Tools → Park & Pop → Solver**, chạy **Validate All Levels** để kiểm tra dữ liệu, sau đó **Solve All Levels** để tìm lời giải. Lọc Console theo `[Solve]`. Một màn đúng cấu trúc vẫn có thể vô nghiệm.
3. Cặp `Solvable` và `Replay=Win` cho biết chuỗi ID đã được kiểm tra lại bằng luật game. `Unsolvable` cần bằng chứng duyệt hết khả năng. `LimitReached` nghĩa là chưa kết luận. Mặc định hiện tại 100.000 trạng thái và 5.000 ms mỗi màn. Dữ liệu sai, người dùng hủy và lỗi replay phải báo riêng.
4. Để xem riêng màn 3, dùng **Level Editor → Mở JSON** với bản sao `level_03.json` đặt ngoài project, chọn **Kiểm tra → Giải và replay**. Giữ nguyên cơ chế bảo vệ dữ liệu gốc. Bản hiện có chỉ phát lại bằng logic trong bộ nhớ.
5. Chuỗi thắng mẫu từ QA cho màn 3 là `0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11`. Nếu chọn xe 7 thay 8 ở lượt thứ bảy thì thua. Xe 8 tạo bộ [0, 5, 8] và bãi còn [1, 4, 2, 3]. Dùng hai nhánh này để chứng minh quy tắc ghép trước xét thua.

| Màn | Xe ban đầu | Lệnh trong lời giải cũ | Đỉnh bãi sau ghép của chuỗi đã thử | Replay logic |
|---|---:|---:|---:|---|
| 01 | 6 | 6 | 2/7 | Win |
| 02 | 9 | 9 | 6/7 | Win |
| 03 | 12 | 12 | 6/7 | Win |
| 04 | 18 | 18 | 6/7 | Win |
| 05 | 24 | 24 | 6/7 | Win |

`PuzzleSolver` hiện dùng DFS, quay lui và ghi nhớ trạng thái vô nghiệm. Dùng lại `Pathfinder.GetLegalMoves()`, `MoveResolver.TryApplyMove()` và `PuzzleRules`. DFS dừng ở lời giải đầu. Cột đỉnh bãi chỉ mô tả chuỗi tìm thấy. Không tự coi 6/7 là mức tối ưu cho màn 2–5.

#### A2. Solver Dashboard · 05 sở hữu

- Tạo cửa sổ Editor mới, đề xuất đường dẫn **Tools → Park & Pop → Solver → Dashboard**. Giữ hoạt động của ba menu cũ. Tải danh mục động theo `LevelRepository`, hỗ trợ thêm JSON thứ sáu, thứ tự có khoảng trống, ID xe thưa và ID 0.
- Trên cùng hiển thị số màn đã xử lý, có lời giải, vô nghiệm, hết ngân sách và lỗi. Bảng có ID, thứ tự, số xe, trạng thái, số bước, đỉnh bãi quan sát, kết quả replay, số trạng thái đã xét và thời gian. Cột tối thiểu phải ghi tên đại lượng và trạng thái chứng minh theo mục D. Dùng cả chữ lẫn màu.
- Nút **Validate All**, **Solve All**, **Solve Selected**, **Replay Solution**, **Copy Solution** và **Export CSV**. Có thể chọn dòng để xem chuỗi ID và lỗi chi tiết. CSV dùng UTF-8, tiêu đề rõ đơn vị, escape đúng dấu phẩy, xuất vào đường dẫn do người dùng chọn ngoài Assets. Giữ các thao tác cũ hoạt động cả khi chưa mở Dashboard.
- Hàng loạt xử lý lần lượt, có tiến độ và hủy giữa các màn. Giữ giới hạn tìm kiếm, không gọi lại Solver trong OnGUI hoặc mỗi lần vẽ. Gặp một màn lỗi hoặc hết ngân sách thì báo đúng nguyên nhân và tiếp tục các màn độc lập nếu bộ dữ liệu cho phép. Không hiển thị bộ kết quả cũ dưới dữ liệu mới.
- Mỗi lời giải gắn ID, dấu kiểm tra nội dung màn và phiên bản luật. Chỉ bật Replay Solution khi phát lại logic đã thắng và dữ liệu còn khớp. Nếu JSON hoặc luật đổi, yêu cầu giải lại. Mọi thao tác giải chỉ đọc dữ liệu màn. Công cụ và phụ thuộc Editor không đi vào bản Web.

#### A3. Visual Replay · 05 điều khiển, 03 nối với gameplay

1. Chọn một kết quả hợp lệ và **Replay Solution** để mở phiên trình diễn riêng trong Unity Editor. Dùng lại cách dựng sân và trình diễn xe của game. Không thay scene đang sửa, không ghi đè thay đổi chưa lưu. Nếu dùng Play Mode, chỉ dừng phiên mà công cụ tự mở.
2. 05 gửi bản ghi lời giải đã xác minh gồm định danh, dấu kiểm tra, chuỗi ID và kết quả kỳ vọng. 03 cung cấp điểm nối giới hạn cho Editor để khởi tạo, gửi lệnh theo ID và nhận trạng thái hoàn tất. Assembly runtime không tham chiếu UnityEditor hay Solver. Không mô phỏng bấm theo tọa độ màn hình.
3. Tô sáng xe tiếp theo, hiển thị **Bước 0/12**, tăng chỉ số khi nhận lệnh. Gửi qua cùng quy tắc nhận lệnh của game. Chờ hoạt ảnh, ghép, dồn và khoảng cách input sẵn sàng trước bước kế tiếp. Không bỏ qua lượt khi tốc độ phát cao.
4. Có **Play**, **Pause**, **Next Step**, **Restart Replay**, **Stop** và tốc độ **0.5× / 1× / 2×**. Khi Pause, giữ đúng khung hiện tại. Next Step khi đang dở chỉ hoàn thành bước đó rồi dừng. Nếu đang ở ranh giới bước, thực hiện đúng một bước kế và dừng sau khi sân ổn định. Chỉ thay tốc độ phiên demo.
5. Vô hiệu input chọn xe thủ công trong phiên demo. Không lưu sao, mở màn, ghi đè kỷ lục hoặc thay đổi lượt chơi thật. Nếu ID sai, phiên cũ, dữ liệu đổi hoặc trạng thái lệch thì dừng và báo ID màn, chỉ số bước, ID xe và lý do. Chỉ hiện **Win** khi thực hiện đủ chuỗi và logic thắng.
6. Restart dựng lại cùng màn từ đầu. Stop, đóng cửa sổ, thoát Play Mode hoặc tải lại mã đều phải dọn callback, hiệu ứng và trạng thái. Trả quyền điều khiển về Editor. Không tự thêm nút chơi hộ trong game Web.

**Kịch bản quay demo khoảng một phút.** Mở Dashboard → Solve All → chọn màn 3 → chỉ vào 12 bước và kết quả Replay Win → Play → Pause sau bước 6 → Next Step để thấy xe 8 ghép bộ ba → Play đến Win → cho thấy tiến độ người chơi không đổi. Nếu Solver mới trả chuỗi khác, dùng riêng chuỗi QA nói trên đã xác minh cho đoạn minh họa, không sửa thứ tự tìm kiếm để ép kết quả.

### B. Sảnh, tiến độ và nút quay lại

**Thiết kế đề xuất** giữ một scene Gameplay. 03 quản lý các màn hình theo trạng thái, mỗi lần chỉ một lớp nhận thao tác chính.

| Màn hình | Hành vi |
|---|---|
| Tiêu đề | Giữ hình và nút Chơi. Nhả nút hợp lệ mở sảnh đúng một lần, không chọn xuyên vào thẻ bên dưới. |
| Sảnh | Hiện “Đã vượt 2/5 màn”, tổng sao ví dụ “6/15 ★”, nút Tiếp tục và danh sách thẻ. Các con số này chỉ minh họa. |
| Thẻ thật | Dữ liệu mới mở màn 1. Thắng mở màn kế theo thứ tự danh mục. Màn đã thắng chơi lại được, hiện sao tốt nhất. Màn khóa cho biết cần vượt màn nào. |
| Thẻ tương lai | Đề xuất hiển thị đến màn 10. Màn 6–10 mờ, có khóa và dòng “Sắp ra mắt”. Không tạo JSON giả, không tải khi bấm, không tính vào tổng. Khi có màn thật mới, danh mục thật được ưu tiên. |
| Đang chơi | Thêm nút mũi tên kèm “Sảnh” ở trái HUD. Giữ chỉ số màn, xe còn lại, Chơi lại. Hiện “Bước 4” và mục tiêu khi đủ chỗ. Bố trí 2 hàng khi hẹp. |
| Xác nhận rời | Hiện “Về sảnh và bỏ lượt này?” với **Tiếp tục chơi** và **Về sảnh**. Tạm dừng hoạt ảnh, che sân và chặn input xuống sân. Hủy thì tiếp tục nguyên phiên. |
| Kết quả | Thắng hiển thị sao lượt này, thành tích tốt nhất, Chơi lại, Màn tiếp, Về sảnh. Thua có Chơi lại và Về sảnh. Màn cuối bỏ Màn tiếp, có Về sảnh và Chơi lại. |

- Nút **Tiếp tục** ở sảnh chọn màn thật đầu tiên chưa thắng được mở. Khi đã thắng tất cả, đổi thành **Chơi lại** dẫn tới màn vừa hoàn thành gần nhất nếu có, mặc định màn cuối. Người chơi vẫn có thể chọn thẻ khác.
- Dùng ID ổn định làm khóa lưu và dùng thứ tự cho hiển thị. Không coi ID 0 là thiếu. Ưu tiên cơ chế lưu có sẵn nếu có. Nếu chưa có, đề xuất một bản ghi cục bộ có phiên bản qua PlayerPrefs, chứa trạng thái đã thắng, sao tốt nhất và số bước ít nhất khi thắng theo màn. Tách bản ghi này khỏi cấu hình màn. Chưa yêu cầu tài khoản hay đồng bộ giữa thiết bị.
- Lưu một lần khi logic xác nhận thắng. Sai phiên hoặc sự kiện lặp phải bị bỏ. Lượt kém hơn, chơi thua, thoát và chơi lại không hạ kỷ lục. Nếu lưu bị chặn thì vẫn chơi được trong phiên và báo ngắn gọn. Dữ liệu hỏng phải được kiểm tra trước khi dùng, không xóa toàn bộ khóa của ứng dụng. Kiểm tra tải lại trên cùng trình duyệt và nguồn Web.
- Khi xác nhận thoát hoặc Chơi lại, vô hiệu mã phiên cũ trước khi hủy các lệnh, chuyển động, hiệu ứng và callback. Dọn chỗ giữ, trả đối tượng tái sử dụng, gỡ đăng ký sự kiện. Một lượt thắng đã ghi nhận phải được bảo toàn dù chuyển màn trước khi hoạt ảnh kết thúc. Nếu logic đã kết thúc, ưu tiên luồng kết quả thay cho hộp “bỏ lượt”.
- Giữ tông xanh bạc hà, kem, xanh đậm và vàng của video. Dùng chữ và biểu tượng khóa để phân biệt trạng thái ngoài màu sắc. Với khung ngang thấp, cho phép cuộn danh sách. Không để UI che ô xe hoặc vạch bãi.

### C. Ba trạng thái xe

| Trạng thái | Điều kiện | Biểu hiện | Khi thoát trạng thái |
|---|---|---|---|
| Bị chặn | Xe trên sân, chưa được nhận lệnh và không có đường hợp lệ | Giữ nguyên như hiện tại. Không sáng đèn chờ. Bấm vào mới lắc phản hồi. | Có đường thì chuyển sang sẵn sàng ngay sau cập nhật logic. |
| Sẵn sàng | Xe còn trên sân, chưa được chọn, có đường đi | Sáng nhẹ hai đèn trước, thân rung rất nhỏ như đang nổ máy. Lệch pha giữa các xe. | Khi lệnh được nhận, dừng rung và trả thân về tư thế gốc trước khi chạy. |
| Đang chạy | Xe đang di chuyển thực trên đường tới bãi | Khói nhỏ thoát từ điểm neo ở đuôi, đúng hướng sau mỗi góc cua. | Dừng phát ngay khi đứng chờ hoặc đỗ. Không phát khi ghép, đổi thứ tự trong bãi hay dồn trái. |

**Ranh giới kỹ thuật cho 02, 03 và 07**

- Dùng chung truy vấn đường đi với game. Cập nhật khi khởi tạo, đổi màn, khởi động lại và khi trạng thái logic liên quan đổi. Không chạy Solver toàn màn hay tìm đường cho từng xe mỗi khung. Khoảng nghỉ input 120 ms không làm cả sân nhấp nháy.
- Xe đã nhận lệnh nhưng chờ đường thuộc lượt di chuyển, đèn chờ và rung đều tắt. Dựa vào chuyển động thực của gốc trên đường chạy để bật khói. Xe đỗ trong bãi đứng yên trung tính. Đây là điều kiện tắt hiệu ứng, không cần thêm tư thế chờ mới.
- 07 dùng cụm đèn hiện có, thử vật liệu sáng hoặc lớp sáng nhỏ, tránh đèn động từng xe. 03 chỉ rung phần hình ảnh con, giữ nguyên gốc logic, đường chạy, hitbox và vị trí chạm. Điểm thử ban đầu là biên độ tối đa 0,5% cạnh ô, 2–3 chu kỳ/giây, khói tồn tại 0,2–0,35 giây. Chỉnh bằng mắt ở màn 5.
- Dùng lại bộ phát khói hoặc hạt đơn giản, giới hạn số hạt. Khi thoát phiên phải xóa hạt cũ. Ưu tiên hình dễ đọc, không che màu xe khác, vạch đặt chỗ và đường đi. Kiểm tra không nhân bản vật liệu hay tạo hủy đối tượng liên tục trong vòng lặp.

### D. Sao theo số lượt chọn xe hợp lệ của riêng lần thắng

**Chủ dự án đã xác nhận bằng ví dụ 12 xe.** A dùng nhiều nhất 3 ô, B dùng 5 ô. Cả hai thắng sau 12 lệnh hợp lệ nên đều nhận 3 sao. Không chấm theo đỉnh bãi, thời gian, quãng đường, số lần nhấn trượt hay số lần chơi lại. Không cộng dồn lượt của phiên thua vào lượt thắng.

#### D1. Đơn vị đếm và mức tối thiểu

- Gọi `S` là số lệnh chọn xe hợp lệ được logic chấp nhận trong phiên hiện hành. Bắt đầu từ 0. Một xe vừa được giữ chỗ tính một lần, kể cả xe trước còn đang chạy. Lệnh thứ bảy và lệnh cuối cũng chỉ cộng một lần, trước khi chụp kết quả. Nhận dạng lệnh theo phiên và thứ tự, chỉ có một nơi cập nhật số bước.
- Xe bị chặn, input bị từ chối, bấm trùng, hover, bấm UI, chạy qua nhiều ô, chờ, đổi đích, ghép bộ ba và dồn trái đều cộng 0. Chơi lại hoặc vào lại sau khi thoát đặt về 0. Hủy hộp xác nhận về sảnh giữ nguyên bộ đếm. Visual Replay có chỉ số riêng, không gửi vào tiến độ người chơi.
- Gọi `N` là số xe trên sân lúc đầu, `M` là số lượt hợp lệ tối thiểu để thắng. Sau k lệnh hợp lệ còn N − k xe trên sân. Mỗi lệnh đưa đúng một xe khỏi sân, không có sinh thêm hoặc đưa xe trở lại. Thắng đòi hỏi dọn hết sân và bãi. Nếu Solver chứng minh màn có lời giải bằng replay thắng thì **M = N và mọi lượt thắng đều có S = M**. DFS tìm lời giải đầu tiên, chính tính chất của luật cho phép suy ra tối thiểu.
- 05 cần ghi kết quả, chuỗi ID, số lệnh replay, N, M và căn cứ cho từng màn. Không gắn nhãn “tối thiểu đã xác minh” cho màn vô nghiệm, hết ngân sách hay chưa xác minh. Dùng số xe lúc khởi tạo để suy ra mốc trong game theo luật này, không chạy Solver trên Web. Với màn thật mới chưa có kết quả Editor, chỉ một lần thắng hợp lệ cũng chứng minh màn giải được. Nếu luật thay đổi, phải xác minh lại cách xác định M trước khi dùng.

#### D2. Công thức có thể chỉnh theo màn

Màn đầu cần đạt đúng M để có 3 sao. Màn khó được phép dư một ít theo độ khó. Chủ dự án chưa ấn định giá trị cụ thể. **Bảng dưới là cấu hình khởi điểm đề xuất**. 04 có thể hiệu chỉnh theo ID màn, không hardcode theo số thứ tự trong code. Giữ cấu hình tách khỏi năm JSON puzzle, ưu tiên nơi cấu hình dùng sẵn của dự án. Cung cấp mặc định dễ cho ID mới để thêm màn bằng dữ liệu.

Đặt `d = S − M`. Gọi `a` là số lượt dư tối đa vẫn đạt 3 sao, `b` là số lượt dư tối đa vẫn đạt ít nhất 2 sao. Kiểm tra số nguyên `0 ≤ a < b`. Hai mốc đều tính từ M.

| Kết quả | Điều kiện | Xử lý |
|---|---|---|
| 3 sao | Thắng và 0 ≤ d ≤ a | Ghi kết quả tốt nhất |
| 2 sao | Thắng và a < d ≤ b | Ghi nếu tốt hơn |
| 1 sao | Thắng và d > b | Vẫn mở màn kế |
| 0 sao lượt này | Thua hoặc bỏ lượt | Giữ kỷ lục cũ |
| Dữ liệu mâu thuẫn | Thắng nhưng S < M | Báo lỗi đo hoặc cấu hình, không tự cấp sao từ số liệu sai |

| Màn | M theo bằng chứng cũ | a | b | 3 sao theo cấu hình | 2 sao theo cấu hình | 1 sao theo cấu hình |
|---|---:|---:|---:|---|---|---|
| 01 | 6 | 0 | 1 | 6 | 7 | ≥ 8 |
| 02 | 9 | 0 | 1 | 9 | 10 | ≥ 11 |
| 03 | 12 | 0 | 2 | 12 | 13–14 | ≥ 15 |
| 04 | 18 | 1 | 3 | 18–19 | 20–21 | ≥ 22 |
| 05 | 24 | 2 | 4 | 24–26 | 27–28 | ≥ 29 |

**Giới hạn phải nói rõ khi nghiệm thu.** Hiện chỉ các kết quả 6, 9, 12, 18 và 24 tương ứng từng màn có thể xuất hiện khi thắng. Do đó mọi lượt thắng thực tế đều 3 sao. Các giá trị lớn hơn M trong bảng chỉ dùng để kiểm tra hàm quy đổi với dữ liệu giả lập và chuẩn bị cho luật tương lai. Chưa thể dùng chúng để phân hạng năm màn hiện hành. Không tạo hành động thừa, không thay đổi gameplay để sinh mức 1–2 sao.

#### D3. Kết nối gameplay và kiểm thử

1. 02 triển khai hàm thuần nhận kết quả, S, M, a và b. Dùng test tham số hóa cho d = 0, a, a + 1, b, b + 1 và dữ liệu sai. Tách kiểm thử hàm ra khỏi kiểm thử lượt chơi thật.
2. 03 chốt bộ đếm sau lệnh cuối, ghi một lần khi logic xác nhận thắng. Đợi hết hoạt ảnh rồi hiện **12 bước · Tối thiểu 12 · ★★★**. Nếu `S != N` khi thắng trong phiên bản này, lưu trace để QA kiểm tra lỗi đếm. Không ghi đè thành tích bằng số liệu mâu thuẫn. Không hạ kỷ lục khi chơi lại.
3. 04 ghi cấu hình đề xuất và mức đạt được thực tế vào báo cáo từng màn. 05 giữ Peak Holder Usage trên Dashboard để quan sát. Không giao bài toán tìm đỉnh bãi nhỏ nhất trong đợt này.

### E. P1 đổi tab phải được ưu tiên

Ngoại lệ cho lần tích hợp Upgrade 01 không chuyển sang bản này. Lỗi tự chọn xe có thể dẫn đến một lệnh hợp lệ ngoài ý muốn, làm sai cả bãi và bộ đếm. Phải ngăn từ luồng nhập lệnh. Việc trừ bước sau khi xe đã chạy sẽ để game ở trạng thái sai.

- 03 khôi phục trace cũ nếu có. Kiểm tra sự kiện trình duyệt, `MouseFocusGuard.jslib`, trạng thái input Unity và bộ chọn xe. Sau blur hoặc ẩn trang, vô hiệu thao tác dở dang. Thử chỉ cho phép chọn bằng chuột sau một lần nhấn mới hợp lệ trên canvas. Không nuốt lần nhấn thật đầu tiên. Không ép đổi quy tắc chạm hoặc kéo bình thường.
- Trước khi build, chạy lại trace JavaScript hoặc mô phỏng DOM cùng test Unity. Thử hover khi `buttons=0`, kéo khi `buttons=1`, nhả trong game, nhả ngoài tab, quay lại rồi bấm ngay, Chơi lại, Sảnh, cảm ứng và trường hợp mất sự kiện nhả cũ.
- Trên cùng gói Web cuối, 01 và 06 thử độc lập hai đường tái hiện nêu ở I.6 trên cả Chrome và Edge. Lần thử A chỉ rê lên xe đỏ. Phải còn 6 xe, bãi trống và 0 bước. Lần thử B rê trên nền rồi bấm xe 0 một lần. Phải còn 5 xe, đúng một chỗ được giữ và 1 bước. Chơi lại và Sảnh hoạt động ngay lần đầu.
- Kiểm tra trace cục bộ đạt chỉ đủ để đề nghị đóng gói. Chỉ đóng P1 sau khi có bằng chứng Web. Nếu còn lỗi, báo FAIL, tách ca chưa thử và giữ lại bằng chứng, không tự cấp ngoại lệ.

### F. Thứ tự triển khai và phân công

Dùng bảng này thay danh sách task ở các bản nháp trước. Tên nhánh đề xuất `upgrade/02-<task>`. Chỉ Coordinator tích hợp cục bộ vào `upgrade/02-integration`. Trước khi sửa, các thread báo SHA gốc, phạm vi ghi và kiểm tra dự kiến. Khi xong, gửi SHA, diff, kết quả thực, giới hạn và tóm tắt cho AI log.

| ID | Nhóm | Phụ thuộc | Bàn giao |
|---|---|---|---|
| U2-00 | 00 | — | Đối chiếu develop thực, lập bảng trạng thái, quyền ghi, quy ước đếm, lớp giao tiếp replay và dữ liệu lưu. |
| U2-F | 03 | U2-00 | Ưu tiên sửa focus. Tách commit, trace trước và sau, đánh dấu chờ Web. |
| U2-C | 02 | U2-00 | Xác minh luật lệnh, điểm lấy số liệu, truy vấn đường, hàm chấm sao thuần theo D và test biên. Không đổi luật bãi. |
| U2-S | 05 | U2-00 | Xác minh menu và phiên bản Solver. Chạy lại 5 màn, lưu chuỗi, dấu kiểm tra và kết quả replay cho mỗi màn. |
| U2-A | 07 | U2-00 | Bàn giao đèn, điểm neo thân, bô và khói tái sử dụng, ảnh xem trước và cách nối. |
| U2-Q0 | 06 | U2-00 | Ma trận hồi quy, dữ liệu thử ngoài Resources, ưu tiên focus và kiểm tra replay không ghi tiến độ. |
| U2-M | 05 | U2-S | Xác minh S = M = N trên các chuỗi thắng theo D1. Dùng lại kết quả U2-S, không chạy tìm kiếm tối ưu khác. |
| U2-D | 05 | U2-S, U2-M | Solver Dashboard theo A2, kèm bảng, hành động, CSV và chặn kết quả cũ. |
| U2-L | 04 | U2-C, U2-M | Bảng ngưỡng theo ID và độ khó. Ghi rõ chỉ 3 sao đạt được khi thắng với luật hiện tại. Không thay bố cục năm màn để ép đủ sao. |
| U2-H | 03 | U2-F đã tách commit hoặc ghi vướng mắc | Sảnh, điều hướng, khóa, quay lại, lưu tiến độ và hủy phiên. |
| U2-V | 03 | U2-H, U2-C, U2-A | Kết nối ba trạng thái xe. Xác minh xe chờ, đổi đích và dồn bãi. |
| U2-T | 03 | U2-H, U2-C, U2-L | Kết nối HUD, kết quả, sao, kỷ lục và mở khóa. Kiểm tra với năm màn đã xác minh. |
| U2-R | 05 + 03 | U2-D, U2-H, U2-V, U2-T | Visual Replay theo A3. 05 ghi Editor, 03 ghi điểm nối với gameplay. Ghi lại demo và xác minh dữ liệu người chơi không đổi. |
| U2-Q | 06 | U2-Q0, U2-R, bản sửa U2-F | Chạy đủ EditMode và Play Mode trên một SHA, hồi quy K01–K11 và ma trận G. Lưu XML, ảnh, trace. |
| U2-W | 01 + 06 | U2-Q đạt, 00 duyệt SHA | Đúng một gói Web chung Chrome và Edge. 01 build, 06 kiểm chứng độc lập. Chạy P1 trước. |
| U2-END | 00 | U2-W có kết quả | Báo cáo, SHA, AI log, ngưỡng đã dùng, tình trạng P1, hướng dẫn và bằng chứng demo. Dừng trên nhánh tích hợp. |

**Điều phối để tránh chờ nhau**

- Đợt đầu sau U2-00 giao đồng thời F, C, S, A và Q0 nếu có đủ worktree. Trong từng nhóm chỉ một việc ghi cùng vùng tại một thời điểm. 05 đi theo S → M → D, có thể dựng giao diện D bằng dữ liệu S trong khi chờ xác nhận mốc. 03 đi theo F → H → V → T, có thể đổi thứ tự V và T theo dependency.
- 03 và 05 thống nhất giao diện ở U2-00. Hai bên được chuẩn bị từng phần của R sau khi có giao diện, chỉ nghiệm thu tích hợp sau các phụ thuộc ghi trên bảng. Khi cần file ngoài quyền, gửi đề xuất cho 00. Giữ `.meta` và GUID. Không lẫn mã Editor hoặc dữ liệu thử vào bản Web.
- Dùng tối đa một lượt Unity nặng cùng lúc. Mốc 12 giờ/ngày là ngân sách làm việc ban đầu. Chưa có số giờ còn lại, 00 cần ước lượng lại sau khi biết chi phí phân tích năm màn và tích hợp replay. Ưu tiên hoàn thiện luồng chính, giảm trang trí phụ nếu cần. Bất kỳ phần nào còn thiếu đều phải ghi rõ khi bàn giao.

### G. Danh sách nghiệm thu

Tất cả các ca Upgrade 02 bắt đầu ở **NOT RUN**. Ghi SHA, môi trường, đầu vào, kết quả, bằng chứng và người chạy. Không cộng dồn test module vào số test trên bản tích hợp.

| Ca | Thực hiện | Kết quả cần đạt |
|---|---|---|
| G01 | Khởi động với dữ liệu trống, nhấn Chơi, bấm khóa, mở màn 1 | Vào sảnh, 0/5 và 0/15. Không bấm xuyên. Chỉ màn 1 mở. |
| G02 | Bấm xe bị chặn nhiều lần, chọn xe đi được và theo dõi xe vừa được mở đường | Xe bị chặn chỉ lắc khi chạm, bước giữ nguyên. Xe mới có đường bật đèn và rung nhẹ. |
| G03 | Đỏ, Xanh, Đỏ ở khoảng cách hợp lệ trong khi xe còn chạy. Thử thêm input trùng và bị từ chối | Bãi Đỏ, Đỏ, Xanh, tổng 3 bước. Xe đổi ô không tăng bước. Khói đúng đuôi và dừng khi đứng chờ. |
| G04 | Thực hiện hai nhánh màn 3 ở mục A | Cả hai nhánh có 7 bước. Chọn 8 ghép và tiếp tục. Chọn 7 thua và không cấp sao. |
| G05 | Giải màn 1, thử lại có thêm bấm xe bị chặn, phát lặp callback kết quả | Mỗi lần thắng đều 6 bước, 3 sao. Chỉ ghi một kết quả mỗi phiên. Không cộng sao hai lần vào sảnh. |
| G06 | Nhấn Sảnh khi xe chạy, đợi, đổi đích, ghép, dồn. Thử hủy thoát và xác nhận. Vào lại màn ngay | Hủy thoát giữ nguyên phiên. Thoát thật hủy sạch callback và hạt khói. Phiên mới về 0 bước. Không làm mất kết quả đã chốt. |
| G07 | Hoàn thành 5 màn, tải lại trang, chơi lại rồi thua, thử dữ liệu hỏng hoặc không lưu được | Mở khóa và kỷ lục giữ đúng khi lưu được. Thắng đủ 5 màn đạt 15/15 theo D. Màn cuối về sảnh được. Không mở nhầm thẻ tương lai. |
| G08 | Nạp bộ có màn thật thứ sáu bằng fixture ngoài Resources | Thẻ 6 thật thay vị trí chờ, tổng theo danh mục thật. Bản đóng gói vẫn chỉ có 5 màn. |
| G09 | Chạy lại Solver, 8 replay, test lệnh chờ, đường chung, deadlock, restart và bộ cũ | Giải thích mọi sai khác so với mốc 69 và 99 lượt. Sửa bước vào sảnh trong test cũ, giữ nguyên ý nghĩa kiểm tra. Không làm yếu ngưỡng 120 ms. |
| G10 | Màn 5 ở 640×308, 640×360, 1280×720, 360×640, thay kích thước và fullscreen | Sảnh cuộn được khi cần, HUD không che sân. Màu xe, đèn, khói, vạch bãi và khóa đọc rõ. So hiệu năng trước và sau cùng điều kiện. |
| G11 | Hai ca P1 ở mục E, thao tác bình thường, chuyển tab, chuột và cảm ứng | Chrome và Edge có kết quả riêng cho từng ca. Ghi thiết bị vật lý riêng với mô phỏng. |
| G12 | Trên một gói Web, thử trang trực tiếp và iframe, chuỗi thắng 5 màn, thua màn 3, chơi lại, lưu và tải lại | Đủ nội dung, không lẫn fixture hoặc Editor. Đối chiếu log Shader/WebGL với mốc cũ, ghi lỗi mới và ảnh nếu có. |
| G13 | Dashboard nạp 5 màn, kiểm thử thêm màn 6 ở bộ thử, mở một dòng, xuất CSV và copy chuỗi | Số liệu đúng theo danh mục, không hardcode 5. CSV khớp kết quả, thứ tự ID chính xác, JSON gốc không đổi. |
| G14 | Thử màn vô nghiệm, dữ liệu hỏng, giới hạn cực thấp, hủy rồi chạy lại và sửa bản nháp sau khi giải | Phân biệt lỗi, vô nghiệm, chưa kết luận và hủy. Không replay chuỗi cũ. Không biến hết ngân sách thành chứng minh tối ưu. |
| G15 | Phát lại 5 màn. Trên màn 3 dùng chuỗi QA, Pause sau bước 6, Next Step, Restart, đổi tốc độ, Stop | Lượt 7 nhận đúng xe 8, ghép xong còn 4 xe trong bãi. Mỗi bước chỉ thực hiện một lệnh. Phiên chạy trọn vẹn khớp bước, trạng thái và kết quả logic. |
| G16 | Chụp dữ liệu tiến độ trước và sau demo, đóng giữa bước, dừng Play Mode, thử ID sai, mở lại | Không đổi sao, kỷ lục, mở khóa, trạng thái scene lưu. Không có callback cũ. Lỗi có vị trí rõ ràng. Kiểm tra không đóng gói Dashboard, Solver và bộ điều khiển demo vào Web. |
| G17 | Test hàm quy đổi bằng số liệu giả lập của màn 1, 3, 4, 5 theo bảng D2. Kiểm tra cấu hình âm, mốc đảo và trường hợp S nhỏ hơn M | Đúng các biên 3, 2, 1 sao. Dữ liệu sai được báo. Tách khỏi kết quả gameplay thực tế. |
| G18 | So sánh hai kết quả thắng 12 lượt, đỉnh bãi giả lập 3 và 5. Chơi thua, Chơi lại, thử thoát và chơi lại từ sảnh | Cả hai mẫu thắng đều 3 sao. Không yêu cầu tìm hai chuỗi có đúng các đỉnh giả lập. Không cộng các lượt phiên cũ vào phiên mới. |
| G19 | Phát lại lời giải thật của năm màn và kiểm tra từng lần nhận lệnh | Tổng 69 lệnh. S lần lượt là 6, 9, 12, 18, 24. Mỗi lượt thắng thực của người chơi đạt 3 sao. Phiên demo chỉ hiển thị kết quả kiểm tra và không lưu. |

**Quy tắc build.** Từng nhóm chạy kiểm tra nhỏ ở Editor, EditMode, Play Mode hoặc trace phù hợp. Tránh lỗi cũ do dùng khung hoạt ảnh cố định thay cho thời điểm input. Chỉ đóng gói khi mã tích hợp đã qua kiểm tra và có bản sửa P1 được kiểm tra sơ bộ. Dùng `Builds/Upgrade02/<SHA>/` riêng. Dùng lại cùng gói cho mọi lần kiểm tra trình duyệt. Chỉ đề nghị build lại nếu đã ghi lỗi buộc sửa nội dung, có bản sửa và kiểm tra lại. Không build lại vì thay tài liệu hoặc chạy lại cùng ca kiểm tra.

## III. Prompt giao 00 Coordinator

Chép file vào `Docs/` ở repo chính rồi gửi nguyên khối bên dưới. Nếu file này chưa được theo dõi trong Git, 00 cần đưa đúng file vào commit tài liệu của nhánh tích hợp trước khi giao cho worktree khác. Không gom những thay đổi khác của chủ dự án.

```text
Bạn là 00 Coordinator của Park & Pop. Hãy thực hiện Upgrade 02 theo Docs/CARMATCH_UPGRADE_02.md phần II và III, đọc phần I để tiếp quản. Đọc AGENTS.md, START_HERE.md, các tài liệu hiện hành trong Docs, nhất là THREADS, TASKS, API_CONTRACT, UPGRADE_01_STATUS và UPGRADE_01_REPORT. Đối chiếu repo thật trước khi viết. Không dùng lại SHA Foundation.

Chủ dự án chọn cả Solver Dashboard và Visual Replay trong Unity Editor. Thực hiện A2 và A3, có demo màn 3, giữ nguyên Solver DFS và replay logic cũ. Cô lập phiên demo khỏi tiến độ của người chơi và bản Web. Chỉ chấm sao theo số lệnh được nhận trong lần chơi thắng. Không tính xe bị chặn, lần thua trước, đỉnh bãi hay thời gian. Hai người thắng bằng 12 bước đều nhận 3 sao. Dùng bảng ngưỡng đề xuất D2 cho bản thử, cấu hình được từng màn. Kiểm tra riêng các ngưỡng 1–2 sao bằng dữ liệu giả lập. Ghi rõ mọi lượt thắng thật hiện tại đều 3 sao vì S = M = N. Không sửa luật để tạo lượt thừa. Ưu tiên sửa P1 đổi tab và kiểm tra trên Chrome, Edge bằng cùng gói Web cuối.

Chạy git status -sb, git rev-parse HEAD và git worktree list. Đối chiếu develop với mốc tích hợp 2d679e4 và mốc báo cáo Solver d9083456. Kiểm tra quan hệ commit, diff và thay đổi cục bộ. Không tự lùi về một mốc cũ. Tạo hoặc tiếp tục đúng nhánh upgrade/02-integration trên worktree an toàn từ develop đã xác minh. Bảo toàn checkout, GUID, .meta và mọi thay đổi sẵn có. Không reset, ghi đè, chuyển branch dưới Unity đang mở, sửa AGENTS.md hoặc thay luật. Ghi SHA và bảng phân công vào Docs/UPGRADE_02_STATUS.md.

Thực hiện U2-00 đến U2-END. Giao task theo mục F với SHA đủ dependency, quyền ghi, kiểm tra và đầu ra rõ ràng. Dùng agent và worktree nếu phiên có hỗ trợ. Nếu không thể nhắn thread có sẵn, tự thực hiện tuần tự theo vai trò và phạm vi đã giao trong checkout riêng phù hợp, ghi đúng cách đã thực hiện. Không chỉ soạn prompt rồi chờ. Thu kết quả thực, kiểm tra diff và tích hợp cục bộ vào nhánh Upgrade 02. Không chạy hai lượt Unity nặng đồng thời. Chỉ 00 cập nhật trạng thái tổng và AI_LOG.md. Không cho các nhóm ghi chồng file.

Giữ 5 JSON, 7 chỗ, ghép trước xét thua, nhóm màu và lệnh song song của bản trước. Hoàn thành sảnh, lưu tiến độ, quay lại an toàn, sao theo bước, ba trạng thái xe và hướng dẫn Solver có đường dẫn menu thực tế. Nghiệm thu Dashboard, CSV và Visual Replay gồm Pause, Next Step, Restart, Stop và đổi tốc độ. Chạy ma trận G, một bản Web chung sau khi đủ điều kiện. Không đánh dấu PASS cho ca chưa chạy. Nếu bị chặn, tiếp tục việc độc lập và ghi rõ nguyên nhân. Không tự push, phát hành, nhập vào develop hoặc main, thay RC, làm R02, R03 hay BUF.

Kết thúc bằng Docs/UPGRADE_02_REPORT.md, trạng thái từng task, SHA, bằng chứng kiểm thử, lỗi còn lại, bảng ngưỡng, kịch bản demo Solver, cách chạy và danh sách thao tác chủ dự án cần tự trải nghiệm. Báo bằng tiếng Việt rồi dừng để chủ dự án duyệt.
```
