# Phân công và prompt bàn giao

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
| 01 Release | F02, R01–R03 | — | .gitignore, Packages/, ProjectSettings/, README.md, Builds/ cục bộ. Phối hợp trước khi sửa cấu hình |
| 02 Core Gameplay | C01–C04 | Scripts/Domain/, Scripts/Data/, Tests/EditMode/Domain/, Tests/EditMode/Data/ | — |
| 03 Presentation & UI | V01–V03, Q02, tích hợp A02 | Scripts/Application/, Scripts/Presentation/, Scripts/UI/, Scenes/, Prefabs/ trừ Prefabs/Art/ | — |
| 04 Level Design | L01–L02 | Resources/Levels/*.json | Docs/LEVEL_RESULTS.md |
| 05 Solver & Tools | S01–S02, E01 | Scripts/Solver/, Editor/Solver/, Tests/EditMode/Solver/ | — |
| 06 QA | Q01, chuẩn bị test | Tests/EditMode/Integration/, Tests/PlayMode/ | Docs/QA_REPORT.md |
| 07 Art & Asset | A01, visual A02 | Editor/Art/, Art/Generated/, Prefabs/Art/ | — |

Chỉ Presentation tạo gameplay scene, collider và gameplay prefab. Release cập nhật danh sách scene build sau khi Presentation bàn giao đường dẫn. Không xóa SampleScene của template trong task khác. Mọi thread có thể đọc tài liệu và mã của nhau. Không đưa fixture vào bộ màn phát hành. Việc đổi API hoặc luật cần chủ dự án duyệt.

## Prompt 02 · Core Gameplay

```text
Bạn phụ trách Core Gameplay của CarMatch. Chỉ thực hiện C01 trên branch feature/core-gameplay từ mốc Foundation đã có trên develop. Dùng worktree riêng nếu chạy song song, kiểm tra và báo SHA gốc trước khi sửa. Đọc AGENTS.md, START_HERE.md, Docs/GAME_DESIGN.md, ARCHITECTURE.md, API_CONTRACT.md, TASKS.md, THREADS.md và TEST_CASES.md trong Docs.

Chỉ ghi trong Assets/_Game/Scripts/{Domain,Data} và Assets/_Game/Tests/EditMode/{Domain,Data}, kèm .meta. Tạo asmdef theo kiến trúc, kiểu bất biến và enum ở mục 2 API v1, DTO, LevelValidator.Parse, LevelRepository.LoadFromJson và LoadAll theo mục 1. Domain C# thuần. Data đọc Resources/Levels, từ chối bộ màn rỗng hoặc sai và báo vị trí lỗi. Giữ ID 0 và tọa độ 0 hợp lệ, phát hiện trường thiếu. Không thêm package hoặc tạo level phát hành.

Viết và chạy EditMode U15–U17, U24 với fixture ngoài Resources, gồm trùng ID/order, thêm nguồn thứ sáu và sắp order. Kiểm tra tính bất biến của definition/state. Ghi rõ phần cần xác nhận qua Resources thật sau L01. Không làm BFS, holder, resolver, CreateInitialState có đánh giá kết quả hoặc gameplay scene. Báo bằng tiếng Việt theo AGENTS.md, kèm file, lệnh test, kết quả thật, hạn chế và việc cần kiểm tra trên Unity. Gửi thông tin cho AI log rồi dừng sau C01.
```

## Prompt 07 · Art & Asset

```text
Bạn phụ trách Art & Asset của CarMatch. Chỉ thực hiện A01 trên branch art/a01 từ mốc Foundation đã có trên develop. Dùng worktree riêng nếu chạy song song. Đọc AGENTS.md, START_HERE.md và các file GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, ART_DIRECTION, ASSET_PIPELINE, TEST_CASES trong Docs. Báo SHA gốc, file dự kiến và cách kiểm tra trước khi viết.

Chỉ ghi dưới Assets/_Game/Editor/Art/, Art/Generated/ và Prefabs/Art/ thuộc Assets/_Game, kèm .meta. Tạo CarMatchArtGenerator.cs với menu Tools/Car Match/Art/Generate Base Assets. Tạo visual xe đồ chơi nguyên bản từ primitive hoặc mesh đơn giản, renderer Body, năm material URP, RoadTile, WallVisual, ExitVisual và HolderSlotVisual UGUI đúng contract. Không tải asset, sửa scene, logic, Packages hoặc ProjectSettings. Không collider, Rigidbody hay gameplay script trên visual. Giữ GUID và không ghi đè asset chỉnh tay.

Giới hạn A01 ở hình ảnh tối thiểu. Nếu có thể chạy Unity trong checkout riêng, chạy generator hai lần, so GUID, reference và số asset, kiểm tra pivot, hướng, kích thước, màu và shader. Phân biệt kết quả đã sinh, đã xem và chưa kiểm tra. Ghi phần kiểm tra A01–A03 còn cần Presentation. Báo theo AGENTS.md bằng tiếng Việt, gửi thông tin AI log và dừng. Không làm A02.
```

## Prompt 06 · QA chuẩn bị trước Q01

```text
Bạn phụ trách QA CarMatch. Chỉ chuẩn bị kế hoạch và biểu mẫu kiểm thử cho Q01 trên branch qa/prepare từ mốc Foundation đã có trên develop. Nếu làm song song dùng worktree riêng. Đọc AGENTS.md, START_HERE.md cùng GAME_DESIGN, ARCHITECTURE, API_CONTRACT, TASKS, THREADS, TEST_CASES, LEVEL_DESIGN và ASSET_PIPELINE trong Docs. Báo SHA gốc.

Lần giao này chỉ được tạo/cập nhật Docs/QA_REPORT.md. Lập ma trận truy vết R01–R09 của luật đến các test U, P, W, A và test clone repo. Phân biệt ID luật, test và task. Ghi người phụ trách, dependency, fixture cần có, bước làm, kỳ vọng, môi trường, commit/build, bằng chứng và trạng thái NOT RUN. Bao gồm hai trường hợp xe thứ 7, deadlock ban đầu, restart giữa animation, click đúp, thêm màn 6 riêng, chuỗi thắng và thua phù hợp từng màn, kiểm tra Chrome/Edge. Nêu khoảng trống test và ưu tiên lỗi.

Không viết gameplay hoặc test code ở lần giao này. Không sửa TEST_CASES, TASKS, scene hoặc JSON phát hành. Không đánh dấu Q01 đã chạy. Q01 thực thi chỉ mở sau V03 và L02, kiểm tra Web cần bản build tương ứng. Báo theo AGENTS.md bằng tiếng Việt, gửi thông tin AI log và dừng sau biểu mẫu.
```
