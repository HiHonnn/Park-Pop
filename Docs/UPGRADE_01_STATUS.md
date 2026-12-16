# Tiến độ UPGRADE 01

**Đã tích hợp vào `develop` tại `2d679e4`.** Chủ dự án chấp nhận bỏ qua lỗi nhả chuột ở tab khác cho lần tích hợp này. Ca kiểm thử vẫn FAIL trên Chrome và Edge. Xem [báo cáo và cách tái hiện](UPGRADE_01_REPORT.md).

Tích hợp cục bộ trên `upgrade/01-integration` từ `8d79e9c6edc7626a8f742020cc21d8df050e7406`. [Đề bài](CARMATCH_UPGRADE_01.md) và [hợp đồng](API_CONTRACT.md) là cơ sở nghiệm thu. Không thay đổi R02, R03 hoặc BUF trong TASKS. Nhánh task dùng tiền tố `upgrade/01-`. Chỉ Coordinator tích hợp. Không chạy hai lượt Unity nặng cùng lúc.

| Task | Nhóm | Cần | Trạng thái | SHA gốc | Kết quả | Kiểm tra, bằng chứng và giới hạn |
|---|---|---|---|---|---|---|
| UPG-00 | 00 | — | VERIFIED | 8d79e9c | 805ea93 | HEAD, 8 worktree gốc, SHA-256 RC khớp, hợp đồng v1.1 |
| UPG-L | 04 | 00 | VERIFIED | 805ea93 | 2931a7f | 35/35 ô đáy trống, 693 đối chiếu đường. UPG-L/Routes.csv · merge 8cb01ef |
| UPG-C | 02 | 00 | VERIFIED | 805ea93 | 03335a7 | 168/168 NUnit, 107 trạng thái và 99 lượt. UPG-C/comparison.log · merge a2f0d02 |
| UPG-A | 07 | 00 | VERIFIED | 805ea93 | 6331662 | UPG-A/UnitySummary.txt, 2 lần sinh giữ 53 file và 28 GUID · merge 3aab9bc |
| UPG-M | 03 | 00 | VERIFIED | 805ea93 | 65974ab | M/StartFinal.log 38/38, V đã thay hình tạm · merge 0081784 |
| UPG-Q0 | 06 | 00 | VERIFIED | 805ea93 | 24b6426 | Ma trận 173+6, A–G và K01–11, kiểm chứng tại Q2 · merge 9719b07 |
| UPG-P | 03 | M, L, C | VERIFIED | a2f0d02 | 84e6392 | P/Probe2 238 kiểm tra trong 3.413 khung, nhánh 7 và 8 · merge 952f09a |
| UPG-S | 05 | C, L | VERIFIED | a2f0d02 | ee364fd | Preview và Solver, Mono 206/206. Xem Solver/Builds/Upgrade01/Checks · merge fa8a7ff |
| UPG-F | 03 | P | VERIFIED | 952f09a | 6399196 | F/Probe3 và Probe4, 114 + 13 kiểm tra, 213 EditMode · merge caf1f82 |
| UPG-Q1 | 06 | P, Q0 | VERIFIED | 952f09a | fdd99dc | 10 ca Integration và 15 ca Play Mode mới, đạt sau sửa test tại Q2 · merge bcba608 |
| UPG-V | 03 | F, A | VERIFIED | caf1f82 | ddaa1ff | V/After/Checks.txt 36 kiểm tra, 4 tỉ lệ · merge b49df14 |
| UPG-Q2 | 06 | V, Q1, S | VERIFIED | b49df14 | 6ae18a3 → 225c19b | Hai SHA đều đạt K01–K11, 223/223 + 21/21. Sau sửa kiểm thêm 6/6 trace. QA/Q2-225c19b/QA-Q2-focus.md |
| UPG-W | 01 và 06 | Q2 | REVIEWED | 6ae18a3 → 225c19b | 4dfe974 → 225c19b | Hai build. Mỗi trình duyệt đạt 69 + 7 lượt, fullscreen và iframe. Chủ dự án chấp nhận ngoại lệ P1 nhả chuột ở tab khác khi tích hợp vào develop. |
| UPG-END | 00 | W | INTEGRATED | 225c19b | 2d679e4 | Đã bàn giao và tích hợp cục bộ vào develop theo quyết định của chủ dự án. Giữ nguyên main và RC cũ. |

Chỉ mở UPG-W khi K01–K11 đều đạt trên một SHA và không có lỗi nghiêm trọng. Một gói Web cho cả Chrome và Edge. Chỉ build lại khi đã ghi rõ lỗi nội dung và kiểm tra bản sửa. Giữ nguyên Web RC aadf1fc.
