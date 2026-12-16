# Tiến độ UPGRADE 01

Tích hợp cục bộ trên `upgrade/01-integration` từ `8d79e9c6edc7626a8f742020cc21d8df050e7406`. [Đề bài](CARMATCH_UPGRADE_01.md) và [hợp đồng](API_CONTRACT.md) là cơ sở nghiệm thu. Không thay đổi R02, R03 hoặc BUF trong TASKS. Nhánh task dùng tiền tố `upgrade/01-`. Chỉ Coordinator tích hợp. Không chạy hai lượt Unity nặng cùng lúc.

| Task | Nhóm | Cần | Trạng thái | SHA gốc | Kết quả | Kiểm tra, bằng chứng và giới hạn |
|---|---|---|---|---|---|---|
| UPG-00 | 00 | — | VERIFIED | 8d79e9c | 805ea93 | HEAD, 8 worktree gốc, SHA-256 RC khớp, hợp đồng v1.1 |
| UPG-L | 04 | 00 | INTEGRATED | 805ea93 | 2931a7f | 35/35 ô đáy trống, 693 đối chiếu đường. UPG-L/Routes.csv · merge 8cb01ef |
| UPG-C | 02 | 00 | INTEGRATED | 805ea93 | 03335a7 | 168/168 NUnit, 107 trạng thái và 99 lượt. UPG-C/comparison.log · merge a2f0d02 |
| UPG-A | 07 | 00 | RUNNING | 805ea93 | — | Đã đo PNG, đang xác minh bằng Unity |
| UPG-M | 03 | 00 | INTEGRATED | 805ea93 | 65974ab | M/StartFinal.log 38/38, hình tạm chờ V · merge 0081784 |
| UPG-Q0 | 06 | 00 | INTEGRATED | 805ea93 | 24b6426 | Ma trận 173+6, A–G và K01–11. Kiểm tra tĩnh, chưa chạy test · merge 9719b07 |
| UPG-P | 03 | M, L, C | RUNNING | a2f0d02 | — | Bãi 3D và trình diễn chậm |
| UPG-S | 05 | C, L | RUNNING | a2f0d02 | — | Preview E01 và replay |
| UPG-F | 03 | P | TODO | — | — | Chưa chạy |
| UPG-Q1 | 06 | P, Q0 | TODO | — | — | Chưa chạy |
| UPG-V | 03 | F, A | TODO | — | — | Chưa chạy |
| UPG-Q2 | 06 | V, Q1, S | TODO | — | — | Chưa chạy |
| UPG-W | 01 và 06 | Q2 | TODO | — | — | Chưa chạy |
| UPG-END | 00 | W | TODO | — | — | Chưa chạy |

Chỉ mở UPG-W khi K01–K11 đều đạt trên một SHA và không có lỗi nghiêm trọng. Một gói Web cho cả Chrome và Edge. Chỉ build lại khi đã ghi rõ lỗi nội dung và kiểm tra bản sửa. Giữ nguyên Web RC aadf1fc.
