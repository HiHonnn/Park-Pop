# Upgrade 02 · tiến độ

Nhánh cục bộ `upgrade/02-integration` từ develop `d9083456d47e6808f4ea47a5a90ceada1593880f`. Tiền nhiệm 2d679e4, chỉ khác hai tài liệu. Assets, ProjectSettings và Packages trùng mốc Web 225c19b. Main b86ce59. Chín checkout trước khi tạo worktree này. Bảo toàn tài liệu chưa được Git theo dõi của chủ dự án và các thay đổi tại Presentation, QA, Solver. Không thay đổi RC, R02, R03, BUF.

[Đề bài](CARMATCH_UPGRADE_02.md) · [Hợp đồng](API_CONTRACT.md) · [Hướng dẫn phân công](THREADS.md). 00 nhận kết quả qua thread Codex hiện có, kiểm tra diff và tích hợp. Các nhóm có thể dùng clone cục bộ trong Builds/Upgrade02/Source để không đổi checkout gốc. Chỉ một nhóm dùng Unity tại mỗi thời điểm.

| Task | Nhóm | Cần | Phạm vi | Trạng thái | Gốc | Kết quả | Bằng chứng, giới hạn |
|---|---|---|---|---|---|---|---|
| U2-00 | 00 | — | Chốt giao diện, quyền và mốc | VERIFIED | d908345 | 989c10d | Kiểm tra Git, asmdef, API và quyền ghi |
| U2-F | 03 | 00 | P1 đổi tab | VERIFIED | 989c10d | f6e1a16 | Merge 3d129a2. P1 đạt A/B trên Chrome và Edge qua hai lượt độc lập 01 và 06. Xem báo cáo. |
| U2-C | 02 | 00 | Lệnh và điểm sao | VERIFIED | 989c10d | be20e3b | Merge 8f79710. Mono 96/96 Domain, 98/98 Data. U2-C/*.xml |
| U2-S | 05 | 00 | Bằng chứng Solver | VERIFIED | 989c10d | 989c10d | Checks/U2-S.json. 69 lệnh xác nhận lại trên sân tại fabff29. |
| U2-A | 07 | 00 | Đèn, neo, khói | VERIFIED | 989c10d | da694d8 | Merge 810aaff, giữ 64 tệp và 34 GUID. Kiểm chứng G02 và G03. |
| U2-Q0 | 06 | 00 | Ma trận kiểm thử | VERIFIED | 989c10d | 3c37ec3 và 5cd5b55 | Merge 8a35998 và 981bb1f. Ma trận G, K, fixture RAM, đo G10 gốc. Q0-focus có 11 ca thử cho Web. |
| U2-M | 05 | S | Chứng minh số lượt | VERIFIED | 989c10d | 115c0b3 | Merge 27b4fac. 69 lần chuyển đúng N−k, 5/5 Win, SolverMenu.VerifySolution. |
| U2-D | 05 | S, M | Dashboard | VERIFIED | 27b4fac | 82981d7 | Merge f8abe06. Unity 19bb9a0 đạt Solver 85/85 và DVerify 40/40 qua menu và API. Copy kiểm trước clipboard. |
| U2-L | 04 | C, M | Cấu hình sao | VERIFIED | 27b4fac | 6b07292 | Merge 18863de. Đủ 5 ID và ngưỡng D2. Xem LEVEL_RESULTS.md. |
| U2-H | 03 | F | Sảnh và tiến độ | VERIFIED | 3d129a2 | 223ceb6 | Merge 046efb2. Mono 30/30. T đã sửa lỗi CanvasRenderer của khóa và xác nhận cuộn. |
| U2-V | 03 | H, C, A | Trạng thái xe | VERIFIED | 046efb2 | 61d2b05 | Merge 599fc02. T/Run2 có 17.342 mẫu, không phát khói khi chờ hoặc đỗ. |
| U2-T | 03 | H, C, L | Bước, sao, kết quả | VERIFIED | 599fc02 | 8ebe523 | Merge 19bb9a0. T/Run2 Unity 213 kiểm tra trong 3.080 khung, 69 lệnh, 15/15 sao. |
| U2-R | 03 + 05 | D, H, V, T | Visual Replay | VERIFIED | f8abe06 | 376e661 + 6f00841 | Unity fabff29 đạt 69 lệnh, 5 Win, G15–16, Run1 và Reload mã 0, không ghi tiến độ. |
| U2-Q | 06 | Q0, R, F | Kiểm thử tích hợp | VERIFIED | fabff29 | fabff29 | QA/Q-fabff29/U2-Q.md. Đủ K01–11 Editor, 290/290 EditMode và 34/34 Play Mode. G10 đo riêng. |
| U2-W | 01 + 06 | Q và 00 duyệt | Web chung | VERIFIED | fabff29 | fabff29 | 1 build, 2 trình duyệt, 26/26 ca input QA. Bốn lượt trực tiếp và iframe đạt. Còn P2 về vùng cuộn. |
| U2-END | 00 | W có kết quả | Bàn giao | VERIFIED | 7a2a351 | fabff29 (nguồn) | Báo cáo, hướng dẫn Solver và nhật ký AI. Dừng chờ chủ dự án đánh giá. |

## Quyền ghi

Đường dẫn Unity tính từ Assets/_Game. Bao gồm .meta tương ứng. 00 quản lý tài liệu điều phối, hợp đồng và nhật ký AI. Không thay đổi năm JSON. Nhánh task dùng upgrade/02-<task>. Chỉ tích hợp tại 00.

- 03 · Scripts/Application, Presentation, UI, Scenes, Prefabs trừ Art
- 02 · Scripts/Domain, Data và Tests/EditMode/Domain, Data
- 05 · Scripts/Solver, Editor/Solver, Tests/EditMode/Solver
- 07 · Editor/Art, Art/Generated, Prefabs/Art
- 06 · Tests/EditMode/Integration, Tests/PlayMode, Docs/QA_REPORT.md
- 04 · Resources/Scoring, Docs/LEVEL_RESULTS.md
- 01 · Builds/Upgrade02/<SHA> tại Release

Đã kiểm G01–G19 và K01–K11 trong phạm vi ghi ở [báo cáo tổng hợp](UPGRADE_02_REPORT.md) và [ma trận QA](QA_REPORT.md). P1 đã đóng sau hai lượt độc lập. Còn P2 phần cuộn sảnh và các giới hạn thiết bị. [Hướng dẫn Solver](SOLVER_GUIDE.md).
