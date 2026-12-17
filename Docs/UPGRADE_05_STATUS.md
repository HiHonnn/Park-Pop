# Upgrade 05 · Tiến độ
Tích hợp tại C:/Users/hoang/.codex/worktrees/upgrade-05-integration/CarMatch trên upgrade/05-integration. Nền U4 f882634 gồm 20c0d65 và ba27f9e, trùng develop. Kế hoạch 2406bf8. Nền Emission e16536c023fb20262899da3024f51836bc6b1390. Giữ riêng chỉnh sửa Mobile_RPAsset và thử nghiệm 2000 ms ở checkout chính. Giữ nguyên Traffic.json 1400 ms của U4 theo mục 1.2. Nguồn 9/9 WAV nằm ở Assets/_Game/SFX chưa có metadata, khớp dấu kiểm, chỉ sao chép sang Assets/SFX tại nhánh này.

| Task | Nhóm | Cần | Trạng thái | Mốc và bằng chứng |
|---|---|---|---|---|
| U5-00 | 00 | U4 | VERIFIED | 926d704, đối chiếu Git và 25 tệp cục bộ |
| U5-Q0 | 06 | 00 | VERIFIED | 926d704, 6/6 Play Mode, 45 ảnh và trace trong QA/Q0 |
| U5-I | 03 | 00 | VERIFIED | 10441db, d056bff, 9 WAV và 10 metadata, sources.txt, import.txt |
| U5-P | 03 UI | I, Q0 | VERIFIED | 98f26ca, hàng đôi và nhãn đạt ở ba khổ U5-Q |
| U5-S | 03 Audio | I | VERIFIED | 0bdc0a7, 40e1ec8, EditMode 3/3 bộ ghi trong QA/S1 |
| U5-X | 03 | P, S | VERIFIED | adb6ac4, một listener, đủ 9 slot, Roslyn hai cấu hình |
| U5-Q | 06 | X, Q0 | VERIFIED | 4748512, 428/428 EditMode, 56/56 Play Mode, 272 ảnh, xem QA_REPORT |
| U5-W | 01, 06 | Q, duyệt SHA | PARTIAL | 4748512, 1 build, bốn lượt đủ 6 màn. 7 lỗi Editor, mất click Chơi đầu khi bấm nhanh. Báo cáo f6b8f3f |
| U5-END | 00 | W | VERIFIED | Bàn giao cục bộ kèm giới hạn U5-W. Chưa phát hành |

Bằng chứng Editor tính từ `Builds/Upgrade05/` của worktree tích hợp. Các mốc từng phần chỉ mô tả phạm vi đã thử. Đếm yêu cầu phát, đo tín hiệu và nghe thử được đánh giá riêng.

## Bàn giao cục bộ

- [Báo cáo và hướng dẫn](UPGRADE_05_REPORT.md) cùng [ma trận thử](QA_REPORT.md) và [nhật ký AI](../AI_LOG.md) tại `f6b8f3f54dc7debd62de925a9e0560bbc71f5a15`. Commit U5-END chỉ cập nhật bảng này. SHA cuối ghi riêng tại `Builds/Upgrade05/HANDOFF.txt`.
- SHA chạy Unity và Web `4748512a2651edcd3416300ecc594413a840b06b`. Xem `Review.html` trong thư mục bằng chứng. [Chơi thử](http://127.0.0.1:8795/) hoặc [iframe](http://127.0.0.1:8795/embed.html). Nếu máy chủ đã dừng, chạy `Start-CarMatch.cmd` trong `E:/VNGGAME/CarMatch-Release/Builds/Upgrade05/4748512a2651edcd3416300ecc594413a840b06b`.
- **Sự kiện**. Ghi nhận 9/9 nhóm. **Tín hiệu**. Có PCM của cả 9 nhóm trên bốn môi trường. Mất click Chơi đầu trong 4/4 lượt bấm nhanh ở hồ sơ mới, giữ 250 ms có tiếng ở cả 4. Tắt và tải lại giữ im lặng. **Nghe**. 00 đã nghe bốn bản ghi, CHƯA NGHE qua loa người chơi.
- U5-END xác nhận đã bàn giao đúng phạm vi. U5-W còn PARTIAL, giữ cờ lỗi gốc. Dừng tại nhánh tích hợp.
