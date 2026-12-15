# Danh sách task — 36 giờ làm việc của chủ dự án

Ban đầu mọi task là TODO. Thời lượng là ước tính gồm review/tích hợp, không cộng thời gian AI chạy song song. Điều chỉnh theo thời gian còn lại. P0 trước, P1 Solver/polish sau, P2 tùy chọn. Không trì hoãn nộp vì P2.

| ID | Ưu tiên | Thread | Giờ | Phụ thuộc | Sản phẩm / nghiệm thu | Trạng thái |
|---|---|---|---:|---|---|---|
| F01 | P0 | Coordinator | 1 | - | Chốt luật, duyệt API và prefab contract | TODO |
| F02 | P0 | Release | 1 | - | Unity, Git ignore, initial commit, Web Support, build rỗng chạy browser | TODO |
| C01 | P0 | Core | 1.5 | F01,F02 | DTO/domain definition, validate/load level, test schema | TODO |
| C02 | P0 | Core | 2 | C01 | BFS, truy vết đường, test chặn/mở | TODO |
| C03 | P0 | Core | 2 | C01 | Holder nhóm màu/ghép ba/capacity, test | TODO |
| C04 | P0 | Core | 2 | C02,C03 | Resolver nguyên tử, win/lose/deadlock, regression test | TODO |
| V01 | P0 | Presentation | 1 | F01,F02 | Một scene, camera, cube placeholder, HUD | TODO |
| A01 | P0 | Art | 1 | F01,F02 | Tạo CarVisual, Road/Wall/Holder/Exit tối giản và palette bằng code Editor; dùng primitive nếu chưa đủ đẹp | TODO |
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
| R03 | P0 | Owner/Release | 1.5 | Q01 | README, AI log, credits, nộp; video nếu an toàn | TODO |
| BUF | P0 | Owner | 2 | - | Dự phòng sửa lỗi, đóng gói, nộp | TODO |

Tổng 36 giờ. A01 có thể song song Core, V02 dùng placeholder nếu A01 chậm. A02 chỉ làm khi MVP hoạt động. Không tiêu thời gian dự phòng cho Garage, concurrent movement hoặc art nâng cao. Nếu hết giờ A01, dùng primitive V01; không chặn gameplay. Nếu E01 chưa làm được, chuyển ngân sách sang QA/dự phòng.

## Mốc
- Kết thúc setup: duyệt luật/JSON/API, xác nhận Web build rỗng.
- Cuối 16/12: một màn hoàn chỉnh và lý tưởng có 3 màn trên Web MVP; nếu không, dừng tùy chọn.
- 17/12: 5 màn kiểm chứng, Solver nếu khả thi, deploy candidate trước khi thêm Editor.
- 12:00 18/12 (GMT+7): sẵn sàng nộp; deadline 17:00. Khóa tính năng, nộp sớm.

## Thread và quyền sở hữu
Coordinator: Docs/contract; Core: Domain/Data; Presentation: Application/Presentation/UI/Scenes/gameplay Prefabs; Art: Art/Generated, Prefabs/Art, Editor/Art (không Scene); Level Design: Resources/Levels; Solver: Solver/Editor (trừ Editor/Art); QA: Tests/báo cáo lỗi; Release: setup/build/README. Chủ dự án duyệt/tích hợp. Chỉ một người chỉnh tài liệu chung một lúc; thread khác gửi báo cáo. Bắt đầu Coordinator, Core, Release; Art bắt đầu sau contract; các thread còn lại theo dependency.

## Mẫu giao task
Đọc AGENTS.md và Docs liên quan. Chỉ thực hiện [task ID] trên [branch/worktree] từ [base commit]. File sở hữu: [...]. Phụ thuộc: [...]. Nghiệm thu: [...]. Không đổi contract chưa duyệt. Báo file thay đổi, kiểm chứng thật, blocker và bước Unity cần làm. Dừng sau task.
