# Upgrade 03 · Bảng điều phối

Nhánh cục bộ `upgrade/03-integration` từ develop `9a0e10a9478340920294141e26c0b57ff988bf10`, trùng đầu nhánh Upgrade 02. Đã xác nhận nguồn Web `fabff2972ce8a3165bae25e278b90b01e81fde70` là tổ tiên và không có khác biệt Assets, Packages, ProjectSettings. Đã sao chép riêng [kế hoạch](CARMATCH_UPGRADE_03.md) tại 2fc695b. Giữ nguyên hai asset chưa commit tại develop, mọi checkout cũ, main b86ce59, RC và trạng thái R02, R03, BUF.

[Hợp đồng 1.3](API_CONTRACT.md) · Quyền ghi theo mục 10.2, điều kiện nhận theo mục 11 và ma trận T01–T26 theo mục 12 của kế hoạch. 00 kiểm tra diff và bằng chứng trước khi tích hợp từng SHA. Clone tách biệt trong `E:/VNGGAME/CarMatch-<nhóm>/Builds/Upgrade03/Source`, bằng chứng ở thư mục cha. Một lượt Unity tại một thời điểm. Chỉ 01 được build Web sau Q và phê duyệt SHA của 00. Không phát hành.

| Task | Nhóm | Cần | Phạm vi | Trạng thái | Gốc | Kết quả | Bằng chứng và giới hạn |
|---|---|---|---|---|---|---|---|
| U3-00 | 00 | — | Đúng nhánh, quyền, SHA, tra vị trí thật và chốt hợp đồng thời gian, giao thông, lưu, dữ liệu, Replay. | VERIFIED | 9a0e10a | 7b9f32d | Đối chiếu Git, 7 thread và API. diff --check sạch từ 2fc695b. Kế hoạch gốc giữ nguyên dấu xuống dòng Markdown ở dòng 3 và dòng trống cuối. |
| U3-Q0 | 06 | 00 | Ghi mốc 02, ca hồi quy, đồng hồ giả và hai nhánh màn 6 dự kiến. | VERIFIED | 7b9f32d, 1ad5ef9 | a11d497 → b775ca2, 9795bfd → 49555f1 | QA/Q0 và Q0-prep · 290 + 34 ca nền, ma trận 26 ca, bổ sung test. Mono Integration 22/22 qua mô phỏng Resources, phát hiện T08 và giữ ca kiểm. |
| U3-C | 02 | 00 | Bộ chấm sao và cấu hình qua test biên, dữ liệu cũ, mặc định màn mới và lỗi. | VERIFIED | 7b9f32d | ea4ae0d → 67c5f87 | CoreGameplay/U3-C · XML Mono 132/132 Domain và 165/165 Data, verify.log 500.000 mẫu làm tròn. 177 GUID duy nhất. Chờ kiểm lại từ Resources thật sau L. |
| U3-A | 07 | 00 | Có visual hai cụm đèn, khung nút, biển, xe ngang. Sinh lại an toàn. | VERIFIED | 7b9f32d | 55efed8 → 7895668 | ArtAsset/Verification.txt, After35.png, UI.png và Board05-640.png. Hai lượt sinh lại giữ 80/80 tệp, 54 fileID cũ và 83 minMaxState. Tích hợp hiển thị ở V và H. |
| U3-L | 04 | C | Thêm 06, sao sáu màn và lịch giao thông. Đối chiếu 01–05 không đổi. | VERIFIED | 67c5f87 | d93629c → d7cf0c3 | LevelDesign/U3-L/Replay.csv · 124 lệnh trên 10 nhánh logic. Màn 06 chọn 8 ghép [0,4,8], chọn 6 thua ở lượt 7. 188 GUID, năm JSON cũ nguyên vẹn. Ngưỡng PROVISIONAL. |
| U3-S | 05 | L | Solve All và kiểm lại sáu lời giải, CSV, chuỗi thua 06, màn thứ bảy thử ngoài bản phát hành. | VERIFIED | d7cf0c3 | d97793c → 2a57ce0 | Solver/SVerify · Unity Solver1.xml 94/94, Checks.txt 45/45. Release.csv 6 Win, 87 lệnh. Trace.csv 211 dòng. 07 có và không lịch qua Solver. Visual Replay chờ R. |
| U3-T | 03 | C | RunClock, Finishing, lưu v2 và chuyển hồ sơ. Kiểm được bằng dữ liệu thử. | VERIFIED | 67c5f87 | 7a8fad0 → 1ad5ef9, f549827 → 9fa3520 | Presentation/T · Mono 5.601 đối chiếu, 8 chuỗi DOM. T-fix/Before.log và After.log xác nhận lỗi cảnh báo T08 và 120 đối chiếu sau sửa từ ea4f22a. Cần chạy tiếp Play Mode. |
| U3-G | 03 | T, L | Biển, quyền qua vạch, chờ an toàn, xe ngang, nhả hàng và lịch lặp chạy được với hình tạm hoặc art thật. | VERIFIED | 1ad5ef9 | 4e71a30 → ea4f22a | Presentation/G · 60 lượt bấm dồn, 7 nhóm trace khớp, drain.csv thông làn 7,3 s và mở lại 8,7 s. Xe cuối chờ đến 36,721066 s, chốt 37,565351 s trong mô phỏng. Kiểm hình và nhịp cuối ở V, Q. |
| U3-V | 03 | G, A | Đèn trước/sau, góc cua, hãm và nhả, khói và visual giao thông hoàn chỉnh. | IN_PROGRESS | 9fa3520 | — | Codex 01a27fd0-2dea-75f2-a41d-59332709057c |
| U3-H | 03 | V | HUD, kết quả, thẻ 06, viền nút, dấu gạch, trạng thái đợi và kiểm tra cuộn sảnh. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |
| U3-R | 03 + 05 | H, S | Visual Replay đi qua đủ sáu màn, điều khiển tốt khi đóng đường và không ghi hồ sơ. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |
| U3-B | 04 + 06 | H, S | Đo và cân chỉnh nhịp đợt, ngưỡng sao. Ghi số mẫu và mức tin cậy. Chạy lại kiểm tra nếu thay dữ liệu. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |
| U3-Q | 06 | Q0, R, B | Tích hợp đúng SHA, EditMode và Play Mode, kiểm hình ảnh, hàng đợi, focus và hiệu năng. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |
| U3-W | 01 + 06 | Q, 00 duyệt | Một bản Web chung, Chrome và Edge kiểm trực tiếp cùng iframe, đủ bằng chứng. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |
| U3-END | 00 | W | Công bố tình trạng thực, SHA, cách thử, ảnh/clip, sai khác, giới hạn và việc còn lại. | WAITING_DEPENDENCY | — | — | Chưa kiểm chứng. |

TODO là sẵn sàng giao. IN_PROGRESS cần lượt xử lý thật. WAITING_DEPENDENCY chờ tích hợp. IMPLEMENTED chờ xác minh đầy đủ. VERIFIED có bằng chứng đạt. BLOCKED ghi trở ngại cụ thể. Mọi ngưỡng sao hiện là PROVISIONAL đến khi có đủ mẫu người chơi. Kết quả Upgrade 02 chỉ là mốc so sánh.
