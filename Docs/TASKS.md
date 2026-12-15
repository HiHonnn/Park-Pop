# Danh sách task — 36 giờ làm việc của chủ dự án

DONE là đã đạt tiêu chí ghi trong bảng. REVIEWED là đã qua review trên nhánh task và đang chờ tích hợp vào `develop`. Chỉ giao task phụ thuộc từ SHA đã tích hợp. READY là đủ dependency để giao, TODO là chưa triển khai. RUNNING là đang thực hiện. Thời lượng là ước tính gồm review/tích hợp, không cộng thời gian AI chạy song song. Điều chỉnh theo thời gian còn lại. P0 trước, P1 Solver/polish sau, P2 tùy chọn. Không trì hoãn nộp vì P2.

| ID | Ưu tiên | Thread | Giờ | Phụ thuộc | Sản phẩm / nghiệm thu | Trạng thái |
|---|---|---|---:|---|---|---|
| F01 | P0 | Coordinator | 1 | - | Chốt luật, duyệt API và prefab contract | DONE |
| F02 | P0 | Release | 1 | - | Unity, Git ignore, initial commit, Web Support, build rỗng chạy browser | DONE |
| C01 | P0 | Core | 1.5 | F01,F02 | DTO/domain definition, validate/load level, test schema U15–U17 và U24 | DONE |
| C02 | P0 | Core | 2 | C01 | BFS, truy vết đường, test chặn/mở | DONE |
| C03 | P0 | Core | 2 | C01 | Holder nhóm màu/ghép ba/capacity, test | DONE |
| C04 | P0 | Core | 2 | C02,C03 | Resolver nguyên tử, win/lose/deadlock, regression test | DONE |
| V01 | P0 | Presentation | 1 | F01,F02 | Một scene, camera, cube placeholder, HUD | DONE |
| A01 | P0 | Art | 1 | F01,F02 | Tạo CarVisual, Road/Wall/Holder/Exit tối giản và palette bằng code Editor; dùng primitive nếu chưa đủ đẹp | DONE |
| V02 | P0 | Presentation | 2 | C02,V01 | Render board, ray chọn xe, waypoint, lắc khi chặn; không phụ thuộc A01 | DONE |
| V03 | P0 | Presentation | 2 | C04,V02 | HolderView, match, controller, khóa input, restart/next/result | READY |
| L01 | P0 | Level Design | 2 | C01 | Màn 1–3 với ý đồ và lời giải thủ công | DONE |
| L02 | P0 | Level Design | 2 | L01,C04 | Màn 4–5, ghi độ khó, lời giải thủ công | READY |
| R01 | P0 | Release | 1 | V03,L01 | Web MVP host/serve local, smoke test | TODO |
| S01 | P1 | Solver | 2.5 | C04 | DFS giới hạn tìm kiếm, memoization | READY |
| S02 | P1 | Solver | 1.5 | S01,L02 | Menu Validate/Solve All, báo cáo và replay test | TODO |
| Q01 | P0 | QA | 2.5 | V03,L02 | Chơi đủ 5 màn, cố tình thua, restart, thử màn 6 | TODO |
| A02 | P1 | Art + Presentation | 1 | A01,V03 | Thay visual placeholder, cải thiện model/material/UI đơn giản; test Web | TODO |
| Q02 | P1 | Presentation | 1 | Q01 | Polish input, feedback, không regression | TODO |
| E01 | P2 | Solver | 1.5 | S02,Q01 | Grid Editor tối thiểu save/load/validate/solve; bỏ nếu trễ | TODO |
| R02 | P0 | Release | 2 | Q01,R01 | Deploy Web cuối, repo public, kiểm tra incognito/browser | TODO |
| R03 | P0 | Owner/Release | 1.5 | Q01,R02 | Có thể soạn sau Q01. Chốt README, AI log, credits và nộp sau khi có link R02 | TODO |
| BUF | P0 | Owner | 2 | - | Dự phòng sửa lỗi, đóng gói, nộp | TODO |

Tổng 36 giờ. A01 có thể song song Core, V02 dùng placeholder nếu A01 chậm. A02 chỉ làm khi MVP hoạt động. Không tiêu thời gian dự phòng cho Garage, concurrent movement hoặc art nâng cao. Nếu hết giờ A01, dùng primitive V01; không chặn gameplay. Nếu E01 chưa làm được, chuyển ngân sách sang QA/dự phòng.

## Nghiệm thu và tích hợp C04 · 15/12/2026

- Đã tích hợp `core/c04` (`0e1a321`) vào `develop` từ `9cba9d9` tại `48f9e50`. Tám file mới gồm ba lớp Domain, một file test và bốn .meta. Cả 100 GUID đều duy nhất. Không đổi API v1, scene, cấu hình hay module khác. Domain chỉ tham chiếu netstandard.
- Coordinator chạy lại Unity 6000.3.10f1 EditMode tại worktree Core. Đạt 143/143 ca, gồm đủ 121 ca trước và 22 ca MoveResolverTests. Bao phủ U06, U09–U14, U25, U26, ID thưa, khởi tạo lại, cờ kết thúc cũ, giữ nguyên state cha và snapshot, thứ tự ưu tiên khi khay đầy đồng thời hết đường.
- Replay độc lập bằng LoadFromJson, CreateInitialState và TryApplyMove trên ba JSON thật. Các chuỗi [L01](LEVEL_RESULTS.md) lần lượt thắng sau 6, 9 và 12 lượt. Đỉnh khay sau ghép lần lượt là 2, 3 và 6 xe. Màn 3 lượt 7 chọn 8 ghép [0,5,8], còn [1,4,2,3] và tiếp tục Playing. Chọn 7 từ cùng sáu lượt đầu dẫn đến Lose/HolderFull với bảy xe trong khay và năm xe trên bàn.
- Đã kiểm tra thêm 379 lần gọi thử các ID trên những trạng thái trước từng lượt, gồm ID lạ, xe bị chặn và xe đã lấy. Bằng chứng cục bộ ở `Builds/Integration/0e1a321/` gồm EditMode.xml, EditMode.log và Replay.txt. Bốn chuỗi replay là kiểm tra riêng ngoài bộ EditMode.
- Sau merge, Unity 6000.3.10f1 chạy lại EditMode trên checkout chính tại `48f9e50` đạt 143/143, không bỏ qua ca nào, mã thoát 0. Đã replay lại 34 lượt và 379 lần gọi thử bằng assembly vừa biên dịch. Tên các ca đạt và kết quả replay khớp với worktree Core. Bằng chứng cục bộ trong `Builds/Integration/48f9e50/` gồm EditMode.xml, EditMode.log và Replay.txt.
- C01–C04 đã hoàn tất ở tầng Domain. [V03, L02, S01](THREADS.md) đủ điều kiện chạy song song từ cùng SHA bàn giao sau commit tài liệu. Ưu tiên V03 và L02. V03 dùng ba màn hiện có trước khi tích hợp L02, sau đó kiểm tra lại luồng qua đủ năm màn. S02 chờ S01 và L02.
- V02 còn dùng bàn thử. Chưa kiểm tra C04 với GameController, UI, animation, restart, next, Game View hoặc Web. P01–P05 trên gameplay thật chờ V03. Q01 thực thi chờ cả V03 và L02. R01 vẫn chờ V03.

## Tích hợp C03 và V02 · 15/12/2026

- Từ `8ec5051` trên `develop`, C03 (`2cd0b24`) đã tích hợp tại `68dc365` và V02 (`9d23b3b`) tại `a08205c`. Không có xung đột. Cả 96 GUID đều duy nhất. Dùng SHA của commit tài liệu sau hai lần merge để giao [C04](THREADS.md).
- Unity 6000.3.10f1 trên checkout chính mở lại Gameplay.unity, giữ GUID scene và CarRoot, không thiếu script hay prefab. LoadAll nạp đúng thứ tự level_01, level_02, level_03. Phần trình diễn V02 vẫn dùng hai bàn thử 6×6 và 9×7 riêng.
- Play Mode batch đạt 39/39 điều kiện trong 532 khung hình. Đã thử chuột và cảm ứng ảo, chặn click xuyên HUD/khay, lắc xe ID 10, xe ID 105 đi qua 8 điểm tới cửa, click đúp, đổi bàn và đổi kích thước khi đang di chuyển. Camera dùng RenderTexture. Xe trở lại ô cũ để thử tiếp. Cần kiểm tra Game View với chuột thật và Web riêng.
- Sau khi gỡ script kiểm tra tạm, EditMode đạt 121/121, không bỏ qua ca nào. Gồm 4 Foundation, 83 Validator, 5 Repository, 18 Pathfinder và 11 HolderRules. Cả hai lần chạy Unity thoát mã 0. Bằng chứng cục bộ trong `Builds/Integration/a08205c/` gồm EditMode.xml, EditMode.log, PlayMode.log, ảnh và bản sao script kiểm tra.
- Đối chiếu 34 lượt của bốn chuỗi [L01](LEVEL_RESULTS.md) bằng Pathfinder và HolderRules trên JSON thật. Đường đi và khay sau từng lượt đều đúng dự kiến. Ở lượt 7 màn 3, ID 8 ghép [0,5,8] còn bốn xe, ID 7 không ghép và khay đủ bảy xe. Xem HolderPaths.txt cùng thư mục. C04 phải xác nhận trạng thái kết thúc qua MoveResolver.
- Đủ điều kiện giao C04. Sau khi C04 được duyệt và tích hợp, V03, L02 và S01 có thể chạy song song. Ưu tiên V03 và L02. Release cập nhật danh sách scene build trước R01. Q01 thực thi chờ V03 và L02.

## Tích hợp C02, L01 và V01 · 15/12/2026

- Từ `1228e6a` trên `develop`, đã tích hợp C02 (`f79ed68`) tại `d47a392`, L01 (`3d684ab`) tại `854a614` và V01 (`2cfd594`) tại `af83f99`. Dùng SHA bàn giao sau commit tài liệu để bắt đầu đợt 3.
- Unity 6000.3.10f1 chạy EditMode trên checkout chính tại `af83f99` đạt 110/110 ca, gồm 4 Foundation, 83 Validator, 5 Repository và 18 Pathfinder. Không bỏ qua ca nào. Bằng chứng cục bộ trong `Builds/Integration/af83f99/EditMode.xml` và `EditMode.log`.
- Nạp ba JSON bằng LoadFromJson với assembly vừa biên dịch trên checkout chính. GetLegalMoves và FindExitPath nhất quán trên 4.672 cấu hình xe còn trên bàn, tổng cộng 27.072 truy vấn. Đây là các tập con của xe từng màn, có cả cấu hình chưa chắc đạt được khi chơi. Kết quả trong `Builds/Integration/af83f99/Paths.txt`.
- Kiểm tra thêm bằng Unity batch trên bản sao Assets, Packages và ProjectSettings từ `af83f99` với script kiểm tra riêng. LevelRepository.LoadAll nạp đủ ba màn theo thứ tự. Mở Gameplay.unity, duyệt 144 đối tượng, không thiếu script hoặc prefab. Đã kiểm tra camera và tham chiếu vùng bàn, HUD, 15 CarRoot và 7 ô khay. Xem `Builds/Integration/af83f99/Probe.log` và `Wave2Probe.cs.txt`. Chưa kiểm tra Game View trực tiếp.
- Cả 34 lượt trong bốn chuỗi [L01](LEVEL_RESULTS.md) đều có đường ra. Sau sáu lượt đầu màn 3, các ID hợp lệ là 6, 7, 8, 9. Chỉ xét đường đi với khay rỗng. Sau C04, replay từ state mới từng chuỗi để xác nhận ghép, thắng và thua, nhất là chọn 8 hoặc 7 ở lượt thứ bảy.
- V01 hoàn thành phạm vi scene tạm. Chủ dự án cần kiểm tra Game View dọc và ngang tại checkout chính. HUD và nút Chơi lại còn tạm. Release cần cập nhật danh sách build từ SampleScene sang `Assets/_Game/Scenes/Gameplay.unity` trước khi thử Web. Chưa chạy Web cho scene này.
- [C03 và V02](THREADS.md) có thể giao song song. C04 chờ C03. Sau C04, L02 đủ điều kiện và V03 còn cần V02. R01 chờ V03. Q01 thực thi cần V03 và L02.

## Tích hợp C01 và A01 · 15/12/2026

- Trên `develop`, C01 (`215c5f2`) được tích hợp tại `875cac2`, A01 (`7ed4e45`) tại `7a1c0bf`. Unity 6000.3.10f1 chạy EditMode trên checkout chính đạt 92/92 ca, gồm 4 Domain, 83 Validator và 5 Repository. U17 dùng nguồn JSON giả. Kiểm tra LoadAll với màn thật khi có L01.
- Unity tự thêm AssetVersion của URP cho chín material lúc import. Commit `9eacf10` giữ phần này. Chạy lại Generate Base Assets sau import không làm đổi nội dung của 109 file trong Assets/_Game. Đã kiểm tra năm prefab, GUID và tham chiếu. Gameplay, hiển thị trên board/khay thật và Web có art còn chờ V02, V03, A02 và Release.
- Bằng chứng cục bộ ở `Builds/Integration/7a1c0bf/` gồm EditMode.xml, EditMode.log, Art.log và hai danh sách mã băm. Chạy lại sau commit metadata đạt 92/92 ca, không phát sinh thay đổi Assets, Packages hoặc ProjectSettings. Kết quả trong `Builds/Integration/9eacf10/EditMode.xml`. Git bỏ qua thư mục build.
- [Prompt bàn giao](THREADS.md) cho C02, L01 và V01 có thể dùng song song. C03 cũng đủ dependency. Với một thread Core, giao C02 trước rồi giao C03 riêng. C04 cần cả C02 và C03. Q01 thực thi vẫn chờ V03 và L02.

## Kiểm chứng Foundation · 15/12/2026

- F01 dùng [API v1](API_CONTRACT.md) và [prefab v1](ASSET_PIPELINE.md). Ví dụ JSON đã parse cú pháp. Ở mốc Foundation, các API C# và test gameplay còn chờ triển khai.
- F02 khởi tạo main tại `dd906db`. Dùng commit hoàn tất Foundation sau đó làm mốc bàn giao. Unity CLI 1.0.0-beta.12 nhận Editor 6000.3.10f1 và WebGLSupport. Checkout chính giữ StandaloneWindows64.
- Build bản sao Assets, Packages, ProjectSettings với SampleScene qua `unity build`, target WebGL, `--execute-method FoundationBuild.BuildWeb` gọi BuildPipeline.BuildPlayer chỉ trong bản sao. Kết quả Success, mã 0. Không có Build Profile hoặc script build cố định trong repo. Log có thông báo LicensingClient failed validation, sau đó Unity xác nhận entitlement.
- Hai lần chạy HTTP cục bộ trên Chrome headless 159 đều tải được data và WebAssembly nén Brotli, ẩn thanh tải và tạo WebGL 2. Đã xem khung hình skybox 960 × 600. Bằng chứng cục bộ trong `Builds/Foundation/` gồm web.log, browser.log, smoke-report.json và frame.png. Git bỏ qua thư mục này.
- R01 cần kiểm tra lại trên trình duyệt có giao diện và gameplay thật. Console có INVALID_ENUM, AudioContext chờ thao tác và báo ba shader ẩn không hỗ trợ (CoreCopy, StencilDitherMaskSeed, HDRDebugView). Khi host cần phục vụ file .br với Content-Encoding br và .wasm.br với Content-Type application/wasm như lần thử. Chưa kiểm chứng Edge, hosting công khai, input hay gameplay.

## Mốc
- Kết thúc setup: duyệt luật/JSON/API, xác nhận Web build rỗng.
- Cuối 16/12: một màn hoàn chỉnh và lý tưởng có 3 màn trên Web MVP; nếu không, dừng tùy chọn.
- 17/12: 5 màn kiểm chứng, Solver nếu khả thi, deploy candidate trước khi thêm Editor.
- 12:00 18/12 (GMT+7): sẵn sàng nộp; deadline 17:00. Khóa tính năng, nộp sớm.

## Thread và quyền sở hữu
Nhánh làm việc chính là `develop`. Task mới lấy SHA gốc từ `develop` sau khi các dependency đã được tích hợp. Các task đã duyệt được tích hợp và kiểm thử trên `develop`. Chỉ đưa bản hoàn tất vào `main` sau khi chủ dự án duyệt bản cuối.

[THREADS.md](THREADS.md) phân quyền cho 8 thread và có prompt cho Core, Art và QA. Core và Solver sở hữu unit test theo module. QA sở hữu test tích hợp và báo cáo. QA có thể chuẩn bị biểu mẫu trước Q01 trong ngân sách Q01. Chưa chạy test khi chỉ có biểu mẫu.

L01 chỉ cần C01, replay chuỗi thủ công sau C04. Chỉ một thread sửa gameplay scene. Chủ dự án review từng diff và tích hợp. Nếu A02/Q02 làm thay đổi bản đã QA, kiểm thử lại phần ảnh hưởng và build Web cuối trước R02.

## Mẫu giao task
Đọc AGENTS.md và Docs liên quan. Chỉ thực hiện [task ID] trên [branch/worktree] từ [base commit]. File sở hữu: [...]. Phụ thuộc: [...]. Nghiệm thu: [...]. Không đổi contract chưa duyệt. Báo file thay đổi, kiểm chứng thật, blocker và bước Unity cần làm. Dừng sau task.
