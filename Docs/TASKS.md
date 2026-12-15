# Danh sách task — 36 giờ làm việc của chủ dự án

DONE là đã đạt tiêu chí ghi trong bảng. READY là đủ dependency để giao, TODO là chưa triển khai. RUNNING là đang thực hiện. Thời lượng là ước tính gồm review/tích hợp, không cộng thời gian AI chạy song song. Điều chỉnh theo thời gian còn lại. P0 trước, P1 Solver/polish sau, P2 tùy chọn. Không trì hoãn nộp vì P2.

| ID | Ưu tiên | Thread | Giờ | Phụ thuộc | Sản phẩm / nghiệm thu | Trạng thái |
|---|---|---|---:|---|---|---|
| F01 | P0 | Coordinator | 1 | - | Chốt luật, duyệt API và prefab contract | DONE |
| F02 | P0 | Release | 1 | - | Unity, Git ignore, initial commit, Web Support, build rỗng chạy browser | DONE |
| C01 | P0 | Core | 1.5 | F01,F02 | DTO/domain definition, validate/load level, test schema U15–U17 và U24 | READY |
| C02 | P0 | Core | 2 | C01 | BFS, truy vết đường, test chặn/mở | TODO |
| C03 | P0 | Core | 2 | C01 | Holder nhóm màu/ghép ba/capacity, test | TODO |
| C04 | P0 | Core | 2 | C02,C03 | Resolver nguyên tử, win/lose/deadlock, regression test | TODO |
| V01 | P0 | Presentation | 1 | F01,F02 | Một scene, camera, cube placeholder, HUD | READY |
| A01 | P0 | Art | 1 | F01,F02 | Tạo CarVisual, Road/Wall/Holder/Exit tối giản và palette bằng code Editor; dùng primitive nếu chưa đủ đẹp | READY |
| V02 | P0 | Presentation | 2 | C02,V01 | Render board, ray chọn xe, waypoint, lắc khi chặn; không phụ thuộc A01 | TODO |
| V03 | P0 | Presentation | 2 | C04,V02 | HolderView, match, controller, khóa input, restart/next/result | TODO |
| L01 | P0 | Level Design | 2 | C01 | Màn 1–3 với ý đồ và lời giải thủ công | TODO |
| L02 | P0 | Level Design | 2 | L01,C04 | Màn 4–5, ghi độ khó, lời giải thủ công | TODO |
| R01 | P0 | Release | 1 | V03,L01 | Web MVP host/serve local, smoke test | TODO |
| S01 | P1 | Solver | 2.5 | C04 | DFS giới hạn tìm kiếm, memoization | TODO |
| S02 | P1 | Solver | 1.5 | S01,L02 | Menu Validate/Solve All, báo cáo và replay test | TODO |
| Q01 | P0 | QA | 2.5 | V03,L02 | Chơi đủ 5 màn, cố tình thua, restart, thử màn 6 | TODO |
| A02 | P1 | Art + Presentation | 1 | A01,V03 | Thay visual placeholder, cải thiện model/material/UI đơn giản; test Web | TODO |
| Q02 | P1 | Presentation | 1 | Q01 | Polish input, feedback, không regression | TODO |
| E01 | P2 | Solver | 1.5 | S02,Q01 | Grid Editor tối thiểu save/load/validate/solve; bỏ nếu trễ | TODO |
| R02 | P0 | Release | 2 | Q01,R01 | Deploy Web cuối, repo public, kiểm tra incognito/browser | TODO |
| R03 | P0 | Owner/Release | 1.5 | Q01,R02 | Có thể soạn sau Q01. Chốt README, AI log, credits và nộp sau khi có link R02 | TODO |
| BUF | P0 | Owner | 2 | - | Dự phòng sửa lỗi, đóng gói, nộp | TODO |

Tổng 36 giờ. A01 có thể song song Core, V02 dùng placeholder nếu A01 chậm. A02 chỉ làm khi MVP hoạt động. Không tiêu thời gian dự phòng cho Garage, concurrent movement hoặc art nâng cao. Nếu hết giờ A01, dùng primitive V01; không chặn gameplay. Nếu E01 chưa làm được, chuyển ngân sách sang QA/dự phòng.

## Kiểm chứng Foundation · 15/12/2026

- F01 dùng [API v1](API_CONTRACT.md) và [prefab v1](ASSET_PIPELINE.md). Ví dụ JSON đã parse cú pháp. Các API C# và test gameplay còn chờ task triển khai.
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

Chạy song song C01, V01, A01 khi F01 và F02 DONE. L01 chỉ cần C01, replay chuỗi thủ công sau C04. Chỉ một thread sửa gameplay scene. Chủ dự án review từng diff và tích hợp. Nếu A02/Q02 làm thay đổi bản đã QA, kiểm thử lại phần ảnh hưởng và build Web cuối trước R02.

## Mẫu giao task
Đọc AGENTS.md và Docs liên quan. Chỉ thực hiện [task ID] trên [branch/worktree] từ [base commit]. File sở hữu: [...]. Phụ thuộc: [...]. Nghiệm thu: [...]. Không đổi contract chưa duyệt. Báo file thay đổi, kiểm chứng thật, blocker và bước Unity cần làm. Dừng sau task.
