# Phân công và prompt bàn giao

> **Upgrade 03** · Áp dụng [kế hoạch mục 3–12](CARMATCH_UPGRADE_03.md), [API 1.3](API_CONTRACT.md) và [phân công](UPGRADE_03_STATUS.md). Tính giờ từ lệnh hợp lệ đầu tới xe cuối vào ô, giữ sao cũ, thêm màn Nhường đường bằng JSON. Giao thông chỉ điều phối hiển thị. Kiểm T01–T26 trước bàn giao. Chỉ 00 tích hợp vào upgrade/03-integration. Các đợt dưới đây là lịch sử.

> **Upgrade 02** · Áp dụng [kế hoạch II và III](CARMATCH_UPGRADE_02.md), [quyền ghi và tiến độ](UPGRADE_02_STATUS.md) cùng [hợp đồng 1.2](API_CONTRACT.md). Chơi vào sảnh. Sao theo lệnh thắng. Demo chỉ trong Editor. Các đợt trước là lịch sử. Chỉ 00 tích hợp vào upgrade/02-integration.

> [UPGRADE 01](CARMATCH_UPGRADE_01.md) · Chỉ dùng phân công tại mục 2 và 6 của đề bài. Tích hợp duy nhất vào upgrade/01-integration. Các prompt cũ và quyền Overnight đã hết hiệu lực. Xem [hợp đồng v1.1](API_CONTRACT.md) và [tiến độ](UPGRADE_01_STATUS.md).

## Cách bắt đầu

Checkout chính dùng `develop` để phát triển, tích hợp các task đã duyệt và kiểm thử Unity. Chỉ tích hợp `develop` vào `main` khi hoàn tất toàn bộ bản nộp và được chủ dự án duyệt.

Mỗi thread nhận một task từ [TASKS.md](TASKS.md). Tạo branch và worktree riêng từ commit trên `develop` đã tích hợp đủ dependency. Kiểm tra `git status -sb` và `git rev-parse HEAD` trước khi sửa. Ghi lại SHA gốc trong báo cáo. Nếu cùng checkout, xếp lần lượt, không chuyển branch dưới Editor của người khác.

Các worktree C01, A01 và QA Prepare đã tạo từ Foundation `b86ce59` giữ nguyên branch và SHA gốc. Khi bàn giao, đích tích hợp là `develop`.

Không tự merge, reset hoặc ghi đè file. Mỗi đường dẫn bao gồm file mới và .meta tương ứng. Giữ GUID đã tích hợp. Khi gặp phụ thuộc ngoài quyền ghi, báo Coordinator cùng đề xuất, không sửa hộ. Chỉ Coordinator cập nhật trạng thái tổng và tổng hợp AI_LOG.md từ báo cáo thực tế. Release phối hợp chốt nhật ký tại R03.

## Quyền ghi

Đường dẫn trong cột thứ ba tính từ `Assets/_Game/`. Cột cuối tính từ root repo. Dấu — nghĩa là không có quyền ghi ở phạm vi đó. Các thư mục dùng chung và .meta gốc đã được giữ trong Foundation.

| Thread | Task | Trong Assets/_Game | Ngoài Assets/_Game |
|---|---|---|---|
| 00 Coordinator | F01, tích hợp tài liệu | — | START_HERE.md, AI_LOG.md, Docs/*.md trừ nhật ký màn và báo cáo QA. AGENTS.md chỉ đổi khi chủ dự án yêu cầu |
| 01 Release | F02, R01–R03 | — | .gitignore, Packages/, ProjectSettings/, README.md, Builds/ cục bộ. Riêng W03 đã bao gồm Assets/WebGLTemplates/ParkAndPop/ và .meta liên quan. Phối hợp trước khi sửa cấu hình |
| 02 Core Gameplay | C01–C04 | Scripts/Domain/, Scripts/Data/, Tests/EditMode/Domain/, Tests/EditMode/Data/ | — |
| 03 Presentation & UI | V01–V03, Q02, tích hợp A02 | Scripts/Application/, Scripts/Presentation/, Scripts/UI/, Scenes/, Prefabs/ trừ Prefabs/Art/ | — |
| 04 Level Design | L01–L02 | Resources/Levels/*.json | Docs/LEVEL_RESULTS.md |
| 05 Solver & Tools | S01–S02, E01 | Scripts/Solver/, Editor/Solver/, Tests/EditMode/Solver/ | — |
| 06 QA | Q01, chuẩn bị test | Tests/EditMode/Integration/, Tests/PlayMode/ | Docs/QA_REPORT.md |
| 07 Art & Asset | A01, visual A02 | Editor/Art/, Art/Generated/, Prefabs/Art/ | — |

Chỉ Presentation tạo gameplay scene, collider và gameplay prefab. Release cập nhật danh sách scene build sau khi Presentation bàn giao đường dẫn. Không xóa SampleScene của template trong task khác. Mọi thread có thể đọc tài liệu và mã của nhau. Không đưa fixture vào bộ màn phát hành. Việc đổi API hoặc luật cần chủ dự án duyệt.

## Bản ứng viên · 16/12/2026

Trong phiên Overnight, chủ dự án ủy quyền Coordinator giao việc, review, tích hợp tuần tự vào `develop` và kiểm thử cục bộ. Quyền này kết thúc khi dừng phiên, muộn nhất 09:00 ngày 16/12/2026 GMT+7. Công khai mã nguồn, deploy Web, tích hợp vào `main` và nộp bài cần phê duyệt riêng.

Q02 và E01 đã tích hợp tại `aadf1fce973e98bc248794b981743a1059bae855`. QA dùng `git archive` của SHA này trong thư mục riêng dưới Builds. Release chỉ đóng gói sau khi hồi quy đạt. Dùng SHA thực tế để đối chiếu mã nguồn, XML, log và ZIP. Nếu Assets, Packages hoặc ProjectSettings thay đổi sau lượt kiểm thử, phải kiểm tra lại trước khi đóng gói.

| Người phụ trách | Phạm vi đã giao |
|---|---|
| Presentation | Q02 trên `codex/presentation-q02`, chỉ thay đổi GameHud.cs. Giữ các tệp Unity tự ghi ngoài commit. |
| Solver | E01 trên `codex/solver-e01` trong clone riêng dưới Builds/E01/Source của Solver. Chỉ Editor/Solver và Tests/EditMode/Solver. Không thay đổi checkout `solver/s02`. |
| QA | Hồi quy năm màn và so danh sách test với đợt 6. Chỉ ghi bằng chứng dưới Builds của QA. Giữ nguyên checkout `qa/q01`. |
| Release | Kiểm tra clone và lịch sử, build Web từ SHA đã kiểm thử, thử Chrome và Edge, đóng ZIP dưới Builds của Release. Phụ trách README.md và credits khi được giao R03. |
| Coordinator | Kiểm tra commit, quyền ghi và kết quả từng lượt. Đối chiếu bằng chứng Web với dữ liệu năm màn, tổng hợp nhật ký và checklist bàn giao. |

Khi điều phối qua Codex App, kiểm tra lại Thread ID, thư mục, nhánh và trạng thái trước khi giao. Mỗi lần gửi ghi lại mã lượt, chờ có giới hạn rồi đọc câu trả lời cuối của chính lượt đó. Nếu hết hạn, kiểm tra trạng thái trước khi xử lý tiếp. File báo cáo cục bộ không xác nhận thread đã nhận việc. Không giao lại các prompt lịch sử dưới đây.

## Lịch sử sau nghiệm thu Web cục bộ · 16/12/2026

Bản Web đã thử là `9c2d1c70044cc5925ce1fac6994af005ebd4e557`. Báo cáo QA và tài liệu chốt nghiệm thu đến sau lần build. Thay `<SHA>` bằng SHA đầy đủ của commit chốt tài liệu trên `develop` sau `7c384a7`. Dùng lại worktree hiện có, kiểm tra đúng thư mục, trạng thái Git và đóng Unity ở worktree đó trước khi chuyển nhánh. Chỉ chạy prompt được giao. Không tự merge, push hay công khai sản phẩm.

### 01 · R02 · Chuẩn bị phát hành cục bộ

```text
Chuẩn bị R02 trong E:\VNGGAME\CarMatch-Release. Đọc AGENTS.md và Docs/THREADS.md, TASKS.md, TEST_CASES.md, QA_REPORT.md từ <SHA>. Kiểm tra git status -sb, git worktree list và git rev-parse HEAD. Nếu sạch và chưa có branch đích, chạy git switch -c codex/release-r02 <SHA>. Nếu branch đã tồn tại hoặc có thay đổi khác, dừng báo Coordinator. Xác nhận SHA trước khi làm.

Chỉ chuẩn bị tại máy. Kiểm tra danh sách file và lịch sử dự kiến công khai, loại trừ build, cache, file cá nhân và thông tin nhạy cảm. Chỉ báo vị trí phát hiện, không in giá trị bí mật. Thử clone cục bộ từ E:\VNGGAME\CarMatch vào thư mục mới dưới Builds/ bằng git clone --no-local --no-checkout. Trong bản clone, chạy git switch --detach <SHA>, xác nhận git rev-parse HEAD khớp SHA bàn giao rồi kiểm tra năm JSON, .meta, prefab, font, scene, template, Packages và ProjectSettings. Tách kết quả clone cục bộ khỏi ca clone ẩn danh từ repo công khai. Đối chiếu Assets, Packages và ProjectSettings với 9c2d1c7. Giữ nguyên bằng chứng Wave6-9c2d1c7. Kiểm tra yêu cầu MIME, Brotli, iframe, fullscreen cho phương án host dự kiến.

Lưu kết quả trong Builds/ cục bộ. Báo SHA, đường dẫn bản clone, phát hiện và những thông tin còn cần chủ dự án quyết định về repo và host. Không tạo repo bên ngoài, không đặt remote, không push, deploy, chuyển main, đổi cấu hình hoặc công khai dữ liệu. Chờ chốt SHA phát hành nếu Q02 có thay đổi.
```

### 03 · Q02 · Kiểm tra khả năng đọc và phản hồi thao tác

```text
Chỉ làm Q02 khi được giao trong E:\VNGGAME\CarMatch-Presentation. Kiểm tra git status -sb, branch và HEAD. Nếu sạch và chưa có branch đích, chạy git switch -c codex/presentation-q02 <SHA>. Xác nhận đúng SHA. Đọc AGENTS.md và Docs/GAME_DESIGN.md, ARCHITECTURE.md, API_CONTRACT.md, ART_DIRECTION.md, ASSET_PIPELINE.md, TASKS.md, QA_REPORT.md, TEST_CASES.md.

Ưu tiên kiểm tra chữ HUD, nút và bảng kết quả tại viewport Web 640×360, canvas 640×308. Đối chiếu với 360×640, 500×800 và 960×540. Kiểm tra phản hồi xe bị chặn và click sau resize. Chỉ chỉnh khi tái hiện được vấn đề hoặc có phản hồi playtest cụ thể. Giữ nguyên câu chữ tiếng Việt, luật, khay và chuỗi kết quả. Chỉ ghi Scripts/UI/, Scripts/Presentation/, Scenes/ và .meta liên quan trong Assets/_Game/. Không sửa Domain, JSON, prefab Art, template hoặc ProjectSettings.

Nếu có sửa, gửi ảnh trước/sau, chạy EditMode và Play Mode, commit riêng Q02, báo SHA và phối hợp Release thử lại Web trên đúng SHA tích hợp sau đó. Nếu chưa có vấn đề cần sửa, báo kết quả, không tạo commit rỗng. Không tự merge, push hoặc phát hành.
```

QA và Solver dừng chờ. E01 là P2. R03 chờ kết quả R02. Bước công khai repo, chuyển sang main và triển khai host cần chủ dự án giao riêng.

## Lịch sử kiểm tra Web sau tích hợp đợt 6 · 16/12/2026

Dùng SHA đầy đủ của commit tài liệu bàn giao trên `develop` ngay sau `6581a91` thay cho `<SHA>`. Mã game, asset và cấu hình tại hai commit phải giống nhau. Không lấy HEAD riêng của Release hoặc QA làm nguồn build. Giữ các worktree hiện có và bằng chứng cũ.

### 01 · R01 · Release kiểm tra Web có CarVisual và font mới

```text
Chỉ kiểm tra lại Web sau tích hợp đợt 6. Dùng E:\VNGGAME\CarMatch-Release, giữ nguyên release/r01 và các worktree khác. SHA nguồn bắt buộc là <SHA>. Đọc AGENTS.md, Docs/THREADS.md, TASKS.md, TEST_CASES.md, ART_DIRECTION.md và ASSET_PIPELINE.md từ SHA này qua git show. Kiểm tra git status -sb, xác nhận 6a910ee, 8aeb2a3, b3f1de4 và b518532 đều là tổ tiên của SHA nguồn. Dừng nếu không đúng. Không tự merge, switch, sửa cấu hình, push hoặc deploy.

Dùng git archive từ đúng SHA nguồn, không build từ thư mục làm việc cũ. Dùng hướng dẫn Builds/R01/W03/REPRO.md với SHA mới và thư mục kết quả mới trong Builds/R01/. Kiểm tra bản xuất có Gameplay là scene duy nhất bật, template PROJECT:ParkAndPop, prefab CarVisual và CarMatchRound.ttf gắn vào bảy nhãn. Chạy EditMode, build Unity Web 6000.3.10f1, phục vụ HTTP cục bộ, kiểm tra Brotli, MIME, WASM và năm JSON.

Kiểm tra W01–W03 và A05 trên Chrome, Edge. Chụp rõ HUD, “Màn tiếp”, “Chơi lại”, thông báo thắng, thua, kết thúc màn 5. Kiểm tra “Thử lại” nếu có thể tái hiện an toàn, ghi rõ phần chưa thử. Phân biệt nút của Unity với chữ trên thanh HTML. Thử đủ năm màu xe, rẽ, lắc, vào khay, ghép, restart giữa animation, 69 lượt thắng và bảy lượt thua màn 3. Đo khay phù hợp với hình ảnh mới. Thử 360×640, 500×800, ngang, iframe, vào và thoát fullscreen, click biên và UI. Không ép CSS. Đối chiếu log shader và WebGL với lần W03, báo tác động nếu có.

Gửi SHA, đường dẫn build, URL cục bộ, lệnh tái hiện, XML, ảnh, log và kết quả từng ca cho Coordinator, để QA đối chiếu. Không phát hành, không mở R02. Dừng sau báo cáo.
```

### 06 · Q01 · QA đối chiếu sau khi Release có bản Web

```text
Đối chiếu hồi quy Web cho SHA <SHA> khi Release có bản chạy đúng SHA. Dùng E:\VNGGAME\CarMatch-QA trên qa/q01, giữ nguyên thay đổi cấu hình riêng. Không tự merge, switch, reset hoặc clean. Đọc AGENTS.md, Docs/THREADS.md, TASKS.md, TEST_CASES.md và LEVEL_RESULTS.md từ SHA bàn giao. Chỉ sửa Docs/QA_REPORT.md. Kiểm tra file này chưa đổi giữa HEAD và SHA được giao trước khi cập nhật. Nếu có diff hoặc thay đổi chưa rõ nguồn, dừng báo Coordinator.

Ghi tách ba bản gồm 64decca có hai lỗi, 6a910ee đã sửa resize và SHA kết hợp có CarVisual, CarMatchRound. Xác nhận ảnh và kết quả thực tế của W01–W03, P05, A05. Chơi thử bản local khi có URL, đối chiếu chữ có dấu, màu xe, khay, resize, iframe, fullscreen, luồng thắng/thua và restart. Ghi rõ phần tự kiểm tra, phần do Release cung cấp, bằng chứng từ thiết bị thật và phần còn thiếu. Bản cục bộ chưa chứng minh host công khai. Báo lỗi kèm bước tái hiện, ưu tiên và SHA. Không tự sửa game.

Chỉ stage tường minh Docs/QA_REPORT.md, kiểm tra git diff --cached --name-only, commit riêng báo cáo, gửi SHA và đường dẫn bằng chứng. Không đưa cấu hình Unity vào commit, không push hoặc mở task khác.
```

## Lịch sử đợt 6 · Bàn giao sau tích hợp V03, L02 và S01

Dùng cùng SHA đầy đủ của commit chốt tài liệu trên `develop` sau lần tích hợp `2459386`. Thay `<SHA>` trong từng prompt bằng SHA do Coordinator gửi. Kiểm tra `git merge-base --is-ancestor 2459386 <SHA>` trả mã 0. Dùng lại các worktree trên ổ E, chỉ Release cần tạo worktree mới. Đóng Unity tại worktree cần chuyển nhánh và xác nhận branch đích chưa tồn tại. Giữ nguyên thay đổi riêng của từng thread.

Ưu tiên R01 để có bản Web và Q01 để kiểm tra gameplay. Có thể chạy S02 và A02 song song trong phạm vi riêng. Kết quả Q01 và R01 cần ghi rõ SHA kiểm tra, chạy lại phần hình ảnh và tương tác sau khi tích hợp A02. S01 đã commit tại `357ddcb`, không thực hiện lại bước chốt S01.

### 06 · Q01 · QA · P0 sau V03 và L02

```text
Chỉ thực hiện Q01 trong E:\VNGGAME\CarMatch-QA sau khi Coordinator giao <SHA> đã tích hợp V03 và L02. Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_DESIGN, LEVEL_RESULTS trong Docs. Báo trạng thái Git và HEAD. Giữ Docs/QA_REPORT.md đang soạn ở qa/prepare. Sao lưu file cục bộ ngoài Assets và đối chiếu hash trước và sau khi chuyển nhánh. Nếu bản đích có file cùng tên hoặc có thay đổi khác, dừng báo Coordinator. Khi an toàn, chạy git switch -c qa/q01 <SHA> và xác nhận git rev-parse HEAD. Không reset hoặc clean.

Chỉ ghi Docs/QA_REPORT.md và nếu cần Tests/EditMode/Integration/, Tests/PlayMode/ dưới Assets/_Game/ cùng .meta. Chạy EditMode và kiểm tra Gameplay.unity trong Play Mode. Đối chiếu tám chuỗi trong LEVEL_RESULTS, cố tình thua ở màn 3–5, chơi lại, đi tiếp tới màn 5 và xác nhận hoàn thành đúng một lần. Thử nạp màn 6 qua fixture riêng, không đưa vào dữ liệu phát hành. Kiểm tra P01–P05 gồm click đúp, xe bị chặn, restart khi xe chạy và ghép, đổi kích thước, UI và input.

Ghi SHA, môi trường, bằng chứng, cách tái hiện, mức độ lỗi và kết quả thực tế từng ca. Tách input ảo khỏi thao tác thật. Phối hợp chủ dự án ghi thời gian, số lần thử và so sánh màn 5 với màn 1. Phối hợp Release kiểm tra W01–W03 khi có bản Web phù hợp, ghi rõ phần còn chờ host hoặc thiết bị. Không đánh dấu đạt thay cho test chưa chạy. Báo lỗi cho thread sở hữu, không tự sửa gameplay, scene, JSON hoặc cấu hình. Commit riêng Q01, gửi SHA, báo cáo và dòng AI log. Không merge, không push, dừng chờ Coordinator.
```

### 05 · S02 · Solver · P1 sau S01 và L02

```text
Chỉ thực hiện S02 trong E:\VNGGAME\CarMatch-Solver khi Coordinator giao <SHA> đã tích hợp S01 và L02. Kiểm tra git status -sb, HEAD tại 357ddcb và index trống. Coordinator đã ghi nhận ba đường dẫn chưa stage gồm Assets/Settings/Mobile_RPAsset.asset, ProjectSettings/EditorBuildSettings.asset và ProjectSettings/ShaderGraphSettings.asset. Chỉ cho phép giữ nguyên các thay đổi đã báo này. Nếu còn thay đổi khác hoặc git diff HEAD <SHA> -- Assets/Settings ProjectSettings có nội dung, dừng và báo Coordinator. Sao lưu ba file ngoài Assets vào Builds/ cục bộ, ghi SHA256 từng file. Chạy git switch -c solver/s02 <SHA> không dùng force. Kiểm tra lại branch, HEAD và SHA256 trước khi mở Unity. Nếu Git từ chối hoặc hash khác, dừng báo Coordinator. Không restore, reset, stage hoặc commit các file cấu hình. Chỉ stage tường minh các file S02 và kiểm tra git diff --cached --name-only. Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_DESIGN, LEVEL_RESULTS trong Docs.

Chỉ ghi Assets/_Game/Editor/Solver/ và Assets/_Game/Tests/EditMode/Solver/ cùng .meta. Tạo menu Validate/Solve All chỉ chạy trong Editor. Dùng LevelRepository.LoadAll, PuzzleRules.CreateInitialState và PuzzleSolver.Solve theo API v1. Báo lỗi dữ liệu, ngân sách, trạng thái, chuỗi ID, VisitedStates, CacheHits, PeakHolderUsage và ElapsedMs từng màn. Phân biệt LimitReached với Unsolvable. Replay độc lập từ đầu qua MoveResolver.TryApplyMove, kiểm tra từng nước, đỉnh khay sau ghép và Win. Không suy ra độ khó người chơi từ số trạng thái.

Mở rộng U21 để kiểm tra mọi màn do LoadAll trả về, xác nhận đủ năm màn phát hành. Chạy lại EditMode gồm U18–U22, thử menu, fixture lỗi và ngân sách nhỏ. Không sửa Domain, Solver runtime, JSON, scene, cấu hình hay tài liệu chung. Chưa làm E01. Commit riêng S02, báo SHA, XML, log menu, số liệu replay và dòng AI log. Không merge, không push, dừng chờ Coordinator.
```

## Lịch sử đợt 6 · R01 và A02

Dùng SHA bàn giao đợt 6. Release kiểm tra gameplay năm màn với hình ảnh tại SHA này, phối hợp với Presentation thử lại sau khi có bản tích hợp A02.

### 01 · R01 · Release · P0

Lệnh PowerShell dành cho chủ dự án tạo worktree Release thủ công trên ổ E **sau tích hợp**. Thay `<SHA>` bằng SHA bàn giao. Nếu đã có branch hoặc thư mục đích, kiểm tra `git worktree list` trước khi tiếp tục. Khi mở thread Release trong Codex, chọn đúng thư mục Git vừa đăng ký.

```powershell
$base = '<SHA>'
$repo = 'E:\VNGGAME\CarMatch'
$release = 'E:\VNGGAME\CarMatch-Release'
if ($base -ne (git -C $repo rev-parse develop)) { throw 'Kiểm tra SHA bàn giao' }
git -C $repo merge-base --is-ancestor 2459386 $base
if ($LASTEXITCODE -ne 0) { throw 'SHA chưa đủ V03, L02 và S01' }
git -C $repo worktree add -b release/r01 $release $base
if ($LASTEXITCODE -ne 0) { throw 'Kiểm tra branch và đường dẫn Release' }
git -C $release status -sb
git -C $release rev-parse HEAD
```

```text
Bạn phụ trách Release, chỉ làm R01 trong E:\VNGGAME\CarMatch-Release trên release/r01 từ <SHA>. Kiểm tra git worktree list, git status -sb và git rev-parse HEAD. Nếu sai đường dẫn, branch, SHA hoặc có thay đổi khác, dừng và báo Coordinator.

Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, LEVEL_RESULTS, TEST_CASES trong Docs. Dùng Unity 6000.3.10f1. Phạm vi R01 là cấu hình scene build trong ProjectSettings/EditorBuildSettings.asset và bằng chứng cục bộ trong Builds/. Nếu cần đổi thêm cấu hình hoặc package, báo lý do và phối hợp trước. Không sửa scene, gameplay, art, JSON, tài liệu chung hoặc xóa SampleScene.

Đặt Assets/_Game/Scenes/Gameplay.unity làm scene khởi động duy nhất được bật. Xác nhận GUID và danh sách scene mà build thực sự sử dụng. Chạy EditMode, build Web MVP và phục vụ qua HTTP cục bộ. Kiểm tra tải data, WebAssembly, MIME, nén và lỗi console. Thử Chrome và Edge nếu có, xác nhận vào đúng gameplay, nhận input, resize, fullscreen, restart giữa animation, Win, Next và Lose/HolderFull màn 3. Ghi rõ số màn và SHA thực sự đã build. Xác nhận đủ năm màn và điểm kết thúc màn 5. Chạy lại sau khi tích hợp art.

Lưu log, lệnh tái hiện, trình duyệt, ảnh và kết quả thật. Tách phần chưa thử khỏi phần đạt. Chỉ commit thay đổi cấu hình R01, gửi SHA, diff và dòng AI log. Không commit sản phẩm build, không deploy, không push, không merge. Dừng chờ Coordinator.
```

### 03 · A02 · Tích hợp hình ảnh · P1

```text
Bạn phụ trách Presentation, chỉ làm phần tích hợp A02 sau khi V03 đã được duyệt và tích hợp. Trong E:\VNGGAME\CarMatch-Presentation, kiểm tra Git sạch, đóng Unity ở worktree này rồi tạo nhánh bằng git switch -c presentation/a02 <SHA>. Báo thư mục, branch, HEAD và git status -sb. Nếu mốc sai hoặc branch đã có, không ghi đè.

Đọc AGENTS.md, START_HERE.md, GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, ART_DIRECTION, ASSET_PIPELINE và TEST_CASES. Chỉ sửa scene, gameplay prefab ngoài Prefabs/Art/, Scripts/Presentation/ và Scripts/UI/ trong Assets/_Game/ cùng .meta liên quan. Gắn visual A01 dưới CarRoot/VisualRoot, giữ đúng CarVisual/Body, collider, hướng, màu, GUID và logic V03. Không sửa Domain, dữ liệu, script Art, asset sinh sẵn hoặc ProjectSettings. Nếu cần sửa mesh/material, gửi phạm vi cụ thể cho Coordinator tách phần Art.

Kiểm tra năm màu, pivot, footprint, chọn xe, rẽ, lắc, ghép, restart và bố cục dọc/ngang. Chạy lại EditMode và kiểm tra Play Mode, đối chiếu A01–A05 và P01–P05. Phối hợp Release thử lại Web trên bản đã có art, ghi rõ phần còn chờ. Gửi ảnh, log, SHA, diff và dòng AI log. Không push hay merge. Dừng sau A02.
```

## Lịch sử đợt 5 · V03, L02 và S01 đã tích hợp

C04 đã tích hợp trên `develop` tại `48f9e50`. Checkout chính đạt 143/143 EditMode và bốn chuỗi replay. Cả ba task dùng cùng SHA bàn giao của commit chốt tài liệu sau lần merge này. Thay `<SHA>` bằng SHA đầy đủ do Coordinator gửi. Ưu tiên V03 và L02. S01 chạy độc lập, không chặn hai task P0.

### Chuẩn bị worktree

Mỗi thread chỉ thực hiện lệnh của mình một lần. Đóng Unity tại worktree cần chuyển nhánh và kiểm tra `git status -sb` trước. Nếu Git chưa sạch, nhánh đích đã có hoặc HEAD không đúng, dừng và báo Coordinator. Nếu đã ở đúng nhánh và SHA, bỏ qua bước tạo nhánh. Giữ nguyên checkout chính trên `develop`.

| Task | Worktree | Lệnh PowerShell sau khi thay SHA |
|---|---|---|
| V03 | Dùng lại Presentation | `git -C 'E:\VNGGAME\CarMatch-Presentation' switch -c presentation/v03 '<SHA>'` |
| L02 | Dùng lại Level Design | `git -C 'E:\VNGGAME\CarMatch-LevelDesign' switch -c levels/l02 '<SHA>'` |
| S01 | Dùng worktree Solver đã có trên `solver/s01` | `git -C 'E:\VNGGAME\CarMatch-Solver' status -sb` |

Chạy `git status -sb` và `git rev-parse HEAD` trong từng worktree sau khi tạo nhánh. V03 và L02 có thể bắt đầu ngay với hai checkout hiện có. Khi L02 tích hợp, cần thử lại luồng Next và kết thúc ở màn 5.

### 03 · V03 · Gameplay hoàn chỉnh · P0

```text
Bạn phụ trách Presentation & UI, chỉ làm V03. Dùng E:\VNGGAME\CarMatch-Presentation. Kiểm tra git status -sb và đóng Unity tại worktree này trước khi chuyển branch. Nếu sạch và chưa có branch đích, chạy git switch -c presentation/v03 <SHA>. Nếu có thay đổi, branch đã tồn tại hoặc HEAD sai, giữ nguyên và báo Coordinator. Báo thư mục, branch, git rev-parse HEAD và trạng thái Git trước khi sửa.

Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, LEVEL_RESULTS, TEST_CASES, ART_DIRECTION, ASSET_PIPELINE trong Docs. Chỉ ghi trong Assets/_Game/ ở Scripts/Application/, Scripts/Presentation/, Scripts/UI/, Scenes/ và Prefabs/ trừ Prefabs/Art/, kèm .meta. Giữ GUID Gameplay.unity và CarRoot. Không sửa Domain, Data, JSON, Art, Packages hay ProjectSettings.

Thay luồng BoardPreview/Đổi bàn bằng GameController. Dùng LevelRepository.LoadAll, PuzzleRules.CreateInitialState và MoveResolver.TryApplyMove. Nạp theo order, báo lỗi và khóa chọn xe nếu load thất bại. Xử lý cả trạng thái kết thúc ngay khi khởi tạo. Bỏ click UI, chỉ nhận chọn xe khi Playing. Chỉ Blocked gây lắc. Nước hợp lệ áp dụng ResultingState ngay, khóa input khi Resolving, chạy Path tới exit, chèn theo vị trí SelectedCarId trong HolderAfterInsert, hiển thị MatchedCarIds rồi đồng bộ HolderCarIds cuối. Dùng bảy ô UGUI. Không tự tính lại luật hoặc đưa xe về ô xuất phát như V02.

Restart ở mọi thời điểm phải hủy hoạt ảnh và bỏ callback cũ, dựng state mới cùng màn. Chỉ Next sau Win. Hiện kết quả một lần và thông báo hoàn thành ở màn cuối. Dùng số màn thực tế, không cố định 3 hoặc 5 màn. Giữ placeholder nếu cần. Không làm A02.

Chạy EditMode và kiểm tra Play Mode theo P01–P05 trong phạm vi hiện có. Thử click đúp, click lên UI, xe bị chặn, restart giữa di chuyển và giữa ghép, resize, thắng, thua, Next và hoàn thành. Tái hiện bốn chuỗi L01, nhất là chọn 8 hoặc 7 ở lượt 7 màn 3. Báo rõ phần dùng input ảo, phần thử thật, phần chưa thử và bằng chứng. Commit riêng V03, gửi SHA, diff, hướng dẫn Unity và dòng AI log. Không merge, không push, dừng chờ Coordinator.
```

### 04 · L02 · Màn 4 và 5 · P0

```text
Bạn phụ trách Level Design, chỉ làm L02. Dùng E:\VNGGAME\CarMatch-LevelDesign. Đóng Unity tại worktree này và kiểm tra git status -sb. Nếu sạch và chưa có branch đích, chạy git switch -c levels/l02 <SHA>. Nếu có thay đổi, branch đã tồn tại hoặc HEAD sai, giữ nguyên và báo Coordinator. Báo thư mục, branch, git rev-parse HEAD và trạng thái Git trước khi sửa.

Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, LEVEL_DESIGN, LEVEL_RESULTS, TEST_CASES trong Docs. Chỉ thêm level_04.json, level_05.json và .meta trong Assets/_Game/Resources/Levels/, cập nhật Docs/LEVEL_RESULTS.md. Giữ nguyên ba JSON đầu. Không sửa code, scene, contract hay cấu hình dự án.

Thiết kế hai layout nguyên bản theo LEVEL_DESIGN, tăng độ khó bằng thứ tự mở đường và áp lực khay. Kiểm tra schema v1, thứ tự, ID, số xe mỗi màu, capacity 7 và vùng bị tường cách ly. Nạp đủ năm màn qua LevelRepository và replay từ state mới qua PuzzleRules.CreateInitialState và MoveResolver.TryApplyMove. Không cần chờ Solver hoặc V03. Kiểm tra lại bốn chuỗi L01, ghi chuỗi thắng và nhánh thua có ý nghĩa cho hai màn mới. Ghi số xe đi được và bị chặn lúc đầu, đỉnh khay sau ghép, kết quả và lý do thua. Phân biệt độ khó dự kiến với dữ liệu playtest thật.

Commit riêng L02. Báo SHA, diff, log nạp và replay, số liệu từng màn, việc chờ playtest và dòng AI log. Không merge, không push, dừng chờ Coordinator.
```

### 05 · S01 · Solver · P1

```text
Bạn phụ trách Solver & Tools, chỉ làm S01 trong worktree riêng trên solver/s01 từ <SHA>. Báo thư mục, branch, git rev-parse HEAD và git status -sb. Nếu HEAD sai hoặc có thay đổi ngoài task, dừng và báo Coordinator. Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_RESULTS trong Docs.

Chỉ ghi Assets/_Game/Scripts/Solver/ và Assets/_Game/Tests/EditMode/Solver/ cùng .meta, gồm asmdef cần thiết. CarMatch.Solver chỉ chạy Editor, phụ thuộc Domain, không dùng UnityEngine. Triển khai PuzzleSolver.Solve, SearchOptions, SolverResult và SolverStatus theo mục 5 API v1. DFS dùng Pathfinder.GetLegalMoves và MoveResolver.TryApplyMove. Không viết lại luật. Dùng khóa bất biến riêng từng màn theo ID xe còn lại và số xe mỗi màu trên khay. Hỗ trợ ID thưa và hơn 64 xe. Chỉ lưu trạng thái đã chứng minh vô nghiệm. Giữ riêng LimitReached với Unsolvable. Tuân thủ ngân sách và cách tính các chỉ số trong contract.

Kiểm tra U18–U22, đo đỉnh khay sau ghép và replay lời giải qua resolver tới Win. Dùng fixture riêng và các màn đã có nếu khả thi. Báo giới hạn và số liệu thực tế. Không sửa Domain, JSON, scene hoặc tài liệu chung. Chưa làm menu S02 hay E01. Commit riêng S01, báo SHA, diff, XML kiểm thử và dòng AI log. Không merge, không push, dừng chờ Coordinator.
```

## Đợt 4 đã tích hợp · C04 · Core Gameplay

Chỉ giao C04. C02 và C03 đã có trên `develop`. Mốc kiểm thử `a08205c` đi trước commit tài liệu. Dùng SHA đầy đủ do Coordinator gửi để đọc được prompt này trong worktree Core.

Đóng Unity tại worktree Core trước khi chuyển branch. Thay `<SHA>` bằng SHA bàn giao đợt 4. Nếu worktree có thay đổi, nhánh đích đã tồn tại hoặc SHA sai, giữ nguyên và báo Coordinator.

```powershell
Set-Location -LiteralPath 'E:\VNGGAME\CarMatch-CoreGameplay'
git status -sb
$base = '<SHA>'
if ((git status --porcelain) -or (Test-Path 'Temp/UnityLockfile')) { throw 'Kiểm tra worktree và Unity trước khi chuyển nhánh' }
git switch -c core/c04 $base
if ($LASTEXITCODE -ne 0 -or (git rev-parse HEAD) -ne $base) { throw 'Kiểm tra branch và SHA' }
git status -sb
git rev-parse HEAD
```

### Prompt giao C04

```text
Bạn phụ trách Core Gameplay. Chỉ làm C04 trên core/c04 từ SHA bàn giao đợt 4. Trước khi sửa, báo worktree, branch, SHA và git status. Đọc AGENTS.md, START_HERE.md, cùng GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES và LEVEL_RESULTS trong Docs.

Chỉ ghi file C04 và .meta trong Assets/_Game/Scripts/Domain/ và Assets/_Game/Tests/EditMode/Domain/. Giữ Domain C# thuần. Không thay đổi luật, API đã chốt, Data, JSON, Application, Presentation, scene, asset, Packages, ProjectSettings hay tài liệu chung.

Triển khai PuzzleRules.CreateInitialState, PuzzleRules.EvaluateStatus, MoveResolver.TryApplyMove và MoveResult đúng mục 3 API_CONTRACT. Dùng chung một phép đánh giá cho lúc khởi tạo và sau nước đi. Đánh giá từ nội dung bàn và khay, kể cả khi cờ Status cũ khác kết quả. Lưu ý Pathfinder.GetLegalMoves trả rỗng cho state đã kết thúc. Khi kiểm tra đường đi để đánh giá lại, phải xét cấu hình thực của bàn.

Khởi tạo đủ ID và khay rỗng, xét deadlock ngay. Khi nhận nước đi, tôn trọng trạng thái kết thúc. Dùng Pathfinder của C02 cho đường đi và thứ tự lỗi GameOver, UnknownCar, AlreadyRemoved, Blocked. Nước sai giữ nguyên state và ID yêu cầu, không có hiệu ứng. Nước đúng loại đúng một xe, gọi HolderRules.Insert của C03, giữ đường đi, khay trước ghép và các ID ghép. Dùng khay sau ghép để tính trạng thái mới. Không sửa state cha hoặc nhánh khác.

Thứ tự đánh giá là Win khi bàn và khay rỗng, sau đó Lose/HolderFull, Lose/ResidualHolder, Lose/Deadlock, cuối cùng Playing. Với Win hoặc Playing, LoseReason phải là None. Giữ các danh sách chỉ đọc và Status, LoseReason nhất quán với ResultingState.

Viết EditMode cho U06, U09–U14, U25, U26 và trường hợp đánh giá lại với cờ cũ. Dùng fixture Domain cho trạng thái bất thường. Kiểm tra khay đầy đồng thời hết đường, ID thưa, ảnh chụp trước ghép và hai nhánh độc lập. Chạy toàn bộ EditMode trong worktree Core, đối chiếu 121 ca hiện có và báo riêng số ca mới.

Replay bốn chuỗi trong Docs/LEVEL_RESULTS.md trên JSON thật bằng CreateInitialState và TryApplyMove. Có thể nạp qua LevelRepository.LoadFromJson bằng công cụ kiểm tra cục bộ dùng assembly đã biên dịch, không thêm phụ thuộc Data vào Domain. Mỗi chuỗi bắt đầu lại từ state mới. Ba chuỗi thắng phải kết thúc Win. Ở lượt 7 màn 3, chọn 8 phải ghép [0,5,8], còn [1,4,2,3] và tiếp tục Playing. Chọn 7 từ cùng sáu lượt đầu phải dẫn tới Lose/HolderFull với bảy xe trong khay và năm xe trên bàn.

Báo kết quả từng chuỗi, bằng chứng XML và log, giới hạn, file thay đổi và dòng nhật ký AI theo AGENTS.md. Commit riêng C04, báo SHA và dừng chờ Coordinator. Không merge, không push, không làm V03, L02 hoặc S01.
```

## Đợt 3 đã tích hợp · C03 và V02

Hai task dùng chung SHA bàn giao do Coordinator gửi sau khi tích hợp C02, L01, V01 và cập nhật tài liệu trên `develop`. Commit `af83f99` là mốc kiểm thử trước khi cập nhật tài liệu. Không lấy nhánh C02 hay V01 cũ làm gốc. Chỉ chạy lệnh trong worktree của mình, sau khi đóng Unity ở đó và kiểm tra `git status -sb` sạch. Nếu có thay đổi hoặc nhánh đích đã tồn tại, giữ nguyên và báo Coordinator.

Trong PowerShell, thay `<SHA>` bằng SHA đầy đủ trong bàn giao. Mỗi thread chỉ dùng khối lệnh tương ứng. Sau khi chuyển nhánh, HEAD phải khớp SHA và working tree phải sạch.

### 02 · C03 · Quy tắc khay

```powershell
Set-Location -LiteralPath 'E:\VNGGAME\CarMatch-CoreGameplay'
git status -sb
git switch -c core/c03 '<SHA>'
git rev-parse HEAD
git status -sb
```

```text
Bạn phụ trách Core Gameplay. Chỉ làm C03 trên core/c03 từ SHA bàn giao đợt 3. Kiểm tra và báo worktree, branch, HEAD, git status trước khi sửa. Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_RESULTS trong Docs.

Chỉ ghi Assets/_Game/Scripts/Domain/ và Assets/_Game/Tests/EditMode/Domain/ cùng .meta của C03. Triển khai HolderRules.Insert và HolderResult đúng mục 3 API v1. Đầu vào là khay còn chỗ và ID mới. Chèn ngay sau xe cuối cùng màu hoặc cuối khay với màu mới. Trả ba snapshot chỉ đọc HolderAfterInsert, MatchedCarIds, HolderAfterMatch. Giữ thứ tự ID trong khay, không sửa dữ liệu đầu vào. Domain thuần C#, không phụ thuộc Unity hoặc hệ thống file.

Viết EditMode cho U07, U08, phần khay của U09, U10 và tính bất biến. Thử ID thưa, khay rỗng, nhóm ở giữa và snapshot trước khi dồn. Tạo fixture riêng theo màn 3. Từ [0,5,1,4,2,3], chọn 8 phải ghép [0,5,8] còn [1,4,2,3]. Từ cùng khay ban đầu, chọn 7 phải còn [0,5,1,4,2,7,3] và không ghép. Chưa xét thắng/thua, chưa làm C04.

Chạy toàn bộ EditMode ở worktree Core, báo XML, số ca và giới hạn. Commit riêng C03, báo diff, SHA và dòng nhật ký AI theo AGENTS.md. Không sửa tài liệu chung, không merge, không push. Dừng chờ Coordinator.
```

### 03 · V02 · Dựng bàn và chọn xe

```powershell
Set-Location -LiteralPath 'E:\VNGGAME\CarMatch-Presentation'
git status -sb
git switch -c presentation/v02 '<SHA>'
git rev-parse HEAD
git status -sb
```

```text
Bạn phụ trách Presentation & UI. Chỉ làm V02 trên presentation/v02 từ SHA bàn giao đợt 3. Kiểm tra và báo worktree, branch, HEAD, git status trước khi sửa. Đọc AGENTS.md, START_HERE.md và GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, ART_DIRECTION, ASSET_PIPELINE trong Docs.

Chỉ ghi trong Assets/_Game/ ở Scripts/Application/, Scripts/Presentation/, Scripts/UI/, Scenes/ và Prefabs/ trừ Prefabs/Art/, kèm .meta. Giữ scene Gameplay và GUID hiện có. Dựng bàn, tường, lối ra, xe theo LevelDefinition và PuzzleState với fixture tách khỏi Resources phát hành. Căn camera theo kích thước bàn và vùng HUD/khay. Dùng quy ước (x,0,y), ánh xạ theo ID xe. Giữ placeholder và hợp đồng CarRoot/VisualRoot/CarVisual/Body.

Dùng Input System, raycast vào collider chọn xe, bỏ click trên UI. Gọi Pathfinder.FindExitPath của C02. Xe bị chặn lắc nhẹ rồi về đúng vị trí. Xe hợp lệ đi theo các waypoint đến exit. Ngăn thao tác chồng trong lúc diễn hoạt. Cho phép lặp lại kiểm tra với fixture mới. Không viết lại BFS, tự quyết định kết quả nước đi, tích hợp khay, triển khai V03/A02 hoặc thay đổi Domain, Data, JSON phát hành, Art, Packages, ProjectSettings.

Kiểm tra compile, mở lại scene, click đúng xe, bỏ click UI, chặn/lắc, rẽ và đến exit, click đúp, resize dọc và ngang. Báo riêng phần đã thử thật và phần chờ Game View, kèm bằng chứng và cách tái hiện. Commit riêng V02, báo diff, SHA và dòng nhật ký AI theo AGENTS.md. Không merge, không push. Dừng chờ Coordinator.
```

Sau C03, Core chờ tích hợp để nhận C04. C04 replay bốn chuỗi trong [LEVEL_RESULTS.md](LEVEL_RESULTS.md). V03 cần V02 và C04. Release phụ trách đưa `Assets/_Game/Scenes/Gameplay.unity` vào danh sách scene build trước khi thử Web. R01 chờ V03 và L01.

## Đợt 2 đã tích hợp · C02, L01 và V01

Ba prompt dưới đây có thể giao song song. Dùng **cùng SHA bàn giao trên develop** cho cả ba. Mốc `7a1c0bf` là commit merge A01, còn SHA bàn giao lấy bằng `git rev-parse develop` sau khi đã cập nhật tài liệu. Không bắt đầu từ nhánh cũ chỉ có C01 hoặc A01. Nếu dùng lại thư mục Core khi nó sạch, tạo branch mới từ develop ngay trong worktree Core. Không checkout chính nhánh develop ở worktree thứ hai.

### 02 · C02 · Tìm đường

```text
Bạn phụ trách Core Gameplay. Chỉ thực hiện C02 trên branch core/c02 từ SHA develop đã tích hợp C01 và A01. Nếu đang ở worktree Core sạch trên feature/core-gameplay, tạo core/c02 từ develop trong chính worktree này. Trước khi sửa, báo đường dẫn, branch, SHA gốc và git status. Đọc AGENTS.md, START_HERE.md, các tài liệu GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS và TEST_CASES trong Docs.

Chỉ ghi Assets/_Game/Scripts/Domain/ và Assets/_Game/Tests/EditMode/Domain/ cùng .meta. Triển khai PathResult, Pathfinder.FindExitPath và GetLegalMoves theo mục 3 của API. BFS trên, phải, dưới, trái, đường ngắn nhất gồm start và exit, không đi chéo, tôn trọng ô bị chiếm và thứ tự lỗi. Trả các ID hợp lệ tăng dần. Giữ Domain C# thuần và input bất biến. Dùng constructor PuzzleState để tạo fixture, kể cả trạng thái sau khi xe chắn được lấy ra.

Viết và chạy EditMode U01–U05, U23 và phần kiểm tra lỗi ID của U06, chạy lại bộ C01. Tách rõ phần kiểm thử qua resolver chờ C04. Không làm C03/C04, không sửa Data, Scene, asset hoặc tài liệu chung. Dùng đúng project path của worktree khi chạy Unity. Commit trên nhánh task, báo SHA, kết quả, giới hạn và dòng AI log bằng tiếng Việt. Không merge hoặc push. Dừng sau C02.
```

### 04 · L01 · Ba màn đầu

```text
Bạn phụ trách Level Design. Chỉ thực hiện L01 trên branch levels/l01 trong worktree riêng từ SHA develop đã tích hợp C01 và A01. Báo đường dẫn, branch, SHA gốc và git status. Đọc AGENTS.md, START_HERE.md, các tài liệu GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, LEVEL_DESIGN và TEST_CASES trong Docs.

Chỉ ghi ba file JSON cấp màn và .meta trong Assets/_Game/Resources/Levels/ cùng Docs/LEVEL_RESULTS.md. Thiết kế ba layout nguyên bản có ID và order riêng, dùng schema v1, capacity 7. Màn 1 dạy ghép ba. Màn 2 có xe bị chặn và mở được đường. Màn 3 có ít nhất bốn màu cùng một nhánh thắng và một nhánh thua do đầy khay. Ghi mục tiêu, chuỗi ID thủ công, số xe bị chặn và diễn biến khay. Tách rõ tính toán thủ công, chưa replay qua C04 và chưa playtest.

Kiểm tra đủ ba màn bằng LevelRepository của C01, ưu tiên kiểm tra cả LoadAll trong Unity tại worktree riêng. Báo rõ bước nào chưa chạy. Không viết lại luật, sửa loader, tạo thêm màn 4–6 hoặc nhét fixture vào Resources phát hành. Commit trên nhánh task, báo SHA, kết quả và dòng AI log bằng tiếng Việt. Không merge hoặc push. Dừng sau L01.
```

### 03 · V01 · Scene và giao diện tạm

```text
Bạn phụ trách Presentation & UI. Chỉ thực hiện V01 trên branch presentation/v01 trong worktree riêng từ SHA develop đã tích hợp C01 và A01. Báo đường dẫn, branch, SHA gốc và git status. Đọc AGENTS.md, START_HERE.md, các tài liệu GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, ART_DIRECTION, ASSET_PIPELINE và TEST_CASES trong Docs.

Chỉ ghi trong Assets/_Game/Scenes/, Scripts/Application/, Scripts/Presentation/, Scripts/UI/ và Prefabs/ của Assets/_Game trừ Prefabs/Art/, kèm .meta. Tạo một gameplay scene với camera Orthographic nghiêng, ánh sáng, xe cube màu dưới VisualRoot, HUD và khay UGUI 7 ô. Thử bố cục dọc 9:16, desktop và resize với grid mẫu nhỏ/lớn. Giữ khả năng thay visual theo hợp đồng Art. Không tạo JSON màn thật. Không sửa SampleScene, Build Settings, Packages, ProjectSettings, Domain hoặc asset Art. Để Release cập nhật danh sách scene build sau khi nhận đường dẫn.

Không làm V02/V03 hay A02. Kiểm tra compile, mở lại scene và ghi bằng chứng Game View nếu có thể. Chỉ dùng Unity tại worktree riêng. Commit trên nhánh task, báo SHA, đường dẫn scene, kết quả, giới hạn và dòng AI log bằng tiếng Việt. Không merge hoặc push. Dừng sau V01.
```

## Prompt đợt Foundation

### Prompt 02 · Core Gameplay

```text
Bạn phụ trách Core Gameplay của CarMatch. Chỉ thực hiện C01 trên branch feature/core-gameplay từ mốc Foundation đã có trên develop. Dùng worktree riêng nếu chạy song song, kiểm tra và báo SHA gốc trước khi sửa. Đọc AGENTS.md, START_HERE.md, Docs/GAME_DESIGN.md, ARCHITECTURE.md, API_CONTRACT.md, TASKS.md, THREADS.md và TEST_CASES.md trong Docs.

Chỉ ghi trong Assets/_Game/Scripts/{Domain,Data} và Assets/_Game/Tests/EditMode/{Domain,Data}, kèm .meta. Tạo asmdef theo kiến trúc, kiểu bất biến và enum ở mục 2 API v1, DTO, LevelValidator.Parse, LevelRepository.LoadFromJson và LoadAll theo mục 1. Domain C# thuần. Data đọc Resources/Levels, từ chối bộ màn rỗng hoặc sai và báo vị trí lỗi. Giữ ID 0 và tọa độ 0 hợp lệ, phát hiện trường thiếu. Không thêm package hoặc tạo level phát hành.

Viết và chạy EditMode U15–U17, U24 với fixture ngoài Resources, gồm trùng ID/order, thêm nguồn thứ sáu và sắp order. Kiểm tra tính bất biến của definition/state. Ghi rõ phần cần xác nhận qua Resources thật sau L01. Không làm BFS, holder, resolver, CreateInitialState có đánh giá kết quả hoặc gameplay scene. Báo bằng tiếng Việt theo AGENTS.md, kèm file, lệnh test, kết quả thật, hạn chế và việc cần kiểm tra trên Unity. Gửi thông tin cho AI log rồi dừng sau C01.
```

### Prompt 07 · Art & Asset

```text
Bạn phụ trách Art & Asset của CarMatch. Chỉ thực hiện A01 trên branch art/a01 từ mốc Foundation đã có trên develop. Dùng worktree riêng nếu chạy song song. Đọc AGENTS.md, START_HERE.md và các file GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, ART_DIRECTION, ASSET_PIPELINE, TEST_CASES trong Docs. Báo SHA gốc, file dự kiến và cách kiểm tra trước khi viết.

Chỉ ghi dưới Assets/_Game/Editor/Art/, Art/Generated/ và Prefabs/Art/ thuộc Assets/_Game, kèm .meta. Tạo CarMatchArtGenerator.cs với menu Tools/Park & Pop/Art/Generate Base Assets. Tạo visual xe đồ chơi nguyên bản từ primitive hoặc mesh đơn giản, renderer Body, năm material URP, RoadTile, WallVisual, ExitVisual và HolderSlotVisual UGUI đúng contract. Không tải asset, sửa scene, logic, Packages hoặc ProjectSettings. Không collider, Rigidbody hay gameplay script trên visual. Giữ GUID và không ghi đè asset chỉnh tay.

Giới hạn A01 ở hình ảnh tối thiểu. Nếu có thể chạy Unity trong checkout riêng, chạy generator hai lần, so GUID, reference và số asset, kiểm tra pivot, hướng, kích thước, màu và shader. Phân biệt kết quả đã sinh, đã xem và chưa kiểm tra. Ghi phần kiểm tra A01–A03 còn cần Presentation. Báo theo AGENTS.md bằng tiếng Việt, gửi thông tin AI log và dừng. Không làm A02.
```

### Prompt 06 · QA chuẩn bị trước Q01

```text
Bạn phụ trách QA CarMatch. Chỉ chuẩn bị kế hoạch và biểu mẫu kiểm thử cho Q01 trên branch qa/prepare từ mốc Foundation đã có trên develop. Nếu làm song song dùng worktree riêng. Đọc AGENTS.md, START_HERE.md cùng GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_DESIGN và ASSET_PIPELINE trong Docs. Báo SHA gốc.

Lần giao này chỉ được tạo/cập nhật Docs/QA_REPORT.md. Lập ma trận truy vết R01–R09 của luật đến các test U, P, W, A và test clone repo. Phân biệt ID luật, test và task. Ghi người phụ trách, dependency, fixture cần có, bước làm, kỳ vọng, môi trường, commit/build, bằng chứng và trạng thái NOT RUN. Bao gồm hai trường hợp xe thứ 7, deadlock ban đầu, restart giữa animation, click đúp, thêm màn 6 riêng, chuỗi thắng và thua phù hợp từng màn, kiểm tra Chrome/Edge. Nêu khoảng trống test và ưu tiên lỗi.

Không viết gameplay hoặc test code ở lần giao này. Không sửa TEST_CASES, TASKS, scene hoặc JSON phát hành. Không đánh dấu Q01 đã chạy. Q01 thực thi chỉ mở sau V03 và L02, kiểm tra Web cần bản build tương ứng. Báo theo AGENTS.md bằng tiếng Việt, gửi thông tin AI log và dừng sau biểu mẫu.
```
