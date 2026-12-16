# Tiến độ UPGRADE 01

Tích hợp cục bộ trên `upgrade/01-integration` từ `8d79e9c6edc7626a8f742020cc21d8df050e7406`. [Đề bài](CARMATCH_UPGRADE_01.md) và [hợp đồng](API_CONTRACT.md) là cơ sở nghiệm thu. Không thay đổi R02, R03 hoặc BUF trong TASKS. Nhánh task dùng tiền tố `upgrade/01-`. Chỉ Coordinator tích hợp. Không chạy hai lượt Unity nặng cùng lúc.

| Task | Nhóm | Cần | Trạng thái | SHA gốc | Kết quả | Kiểm tra, bằng chứng và giới hạn |
|---|---|---|---|---|---|---|
| UPG-00 | 00 | — | VERIFIED | 8d79e9c | 805ea93 | HEAD, 8 worktree gốc, SHA-256 RC khớp, hợp đồng v1.1 |
| UPG-L | 04 | 00 | RUNNING | 805ea93 | — | Đối chiếu hình học và replay |
| UPG-C | 02 | 00 | RUNNING | 805ea93 | — | Geometry và đường đỗ, kiểm tra ngoài Unity |
| UPG-A | 07 | 00 | RUNNING | 805ea93 | — | Minh họa và mã tạo visual, chờ lượt Unity |
| UPG-M | 03 | 00 | RUNNING | 805ea93 | — | Start và kiểm tra Unity |
| UPG-Q0 | 06 | 00 | RUNNING | 805ea93 | — | Lập ma trận K01–K11 |
| UPG-P | 03 | M, L, C | TODO | — | — | Chưa chạy |
| UPG-S | 05 | C, L | TODO | — | — | Chưa chạy |
| UPG-F | 03 | P | TODO | — | — | Chưa chạy |
| UPG-Q1 | 06 | P, Q0 | TODO | — | — | Chưa chạy |
| UPG-V | 03 | F, A | TODO | — | — | Chưa chạy |
| UPG-Q2 | 06 | V, Q1, S | TODO | — | — | Chưa chạy |
| UPG-W | 01 và 06 | Q2 | TODO | — | — | Chưa chạy |
| UPG-END | 00 | W | TODO | — | — | Chưa chạy |

Chỉ mở UPG-W khi K01–K11 đều đạt trên một SHA và không có lỗi nghiêm trọng. Một gói Web cho cả Chrome và Edge. Chỉ build lại khi đã ghi rõ lỗi nội dung và kiểm tra bản sửa. Giữ nguyên Web RC aadf1fc.
