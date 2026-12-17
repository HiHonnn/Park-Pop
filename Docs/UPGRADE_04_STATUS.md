# Upgrade 04 · Phương án A

[Đề bài](CARMATCH_UPGRADE_04.md) · [QA](QA_REPORT.md) · [Báo cáo 03](UPGRADE_03_REPORT.md)

Tích hợp cục bộ trên `upgrade/04-integration`. Nền develop và đầu 03 cùng là `855804787585ec2c29eeeaedbe55aecefaaeab40`, có tổ tiên 030010f, chỉ khác tài liệu sau Web. Giữ nguyên main b86ce59, develop, hai asset cục bộ, kế hoạch chưa theo dõi ở develop, RC và R02/R03/BUF. Không đổi lịch, đồng hồ, tiến độ, JSON, đường đi, Solver, cấu hình Unity hay luật chơi.

Thư mục Input được dựng lại ở `E:/VNGGAME/CarMatch/Builds/Upgrade04/Input` từ Docs và tám ảnh WebP đính kèm do khi kiểm tra chưa có thư mục giải nén. Tài liệu b1b74c0 đứng riêng. Ảnh 01–03 dùng cho sảnh, 04 cho đèn, 05 cho kết quả, 06 cho chữ, 07 cho đường, 08 chỉ tham khảo sọc. Hình tham chiếu không đóng gói.

| Task | Nhóm | Cần | Nội dung | Trạng thái | Gốc | Kết quả | Kiểm chứng |
|---|---|---|---|---|---|---|---|
| U4-00 | 00 | — | Mốc và trách nhiệm | VERIFIED | 8558047 | b1b74c0 → 1c71353 | Đã đối chiếu Git, 8 ảnh, renderer và vùng ghi. |
| U4-Q0 | 06 | 00 | Mốc ảnh trước, hồ sơ thử | VERIFIED | 1c71353 | ada3ca2 → 5ca13c5 | QA/Q0/Before/Run01 · Unity exit 0, 191 ảnh, 7 hồ sơ, 850 khung, 3.501 kiểm tra probe. UnityEditor.Search báo ngoại lệ khởi động, probe hoàn tất. |
| U4-A | 07 + 03 | 00 | Đèn và bộ sinh, phối hợp sao và thanh | VERIFIED | 1c71353 | 1b88fdc → 8f9abc2, a073cd7 → f02ef7a | ArtAsset/VerifyFinal.log · 20 tổ hợp màu và hướng. Hai lượt sinh giữ 84/84 tệp, 58 fileID. Stripe/Geometry.csv · 125 chiều rộng. V/ui.log ghi hai hàng pixel rõ ở 640×308. |
| U4-H | 03 UI | 00 | Thẻ, HUD, popup và sao | VERIFIED | 1c71353 | 966b65f → 537b7cb | Đã xem sảnh bốn trạng thái và HUD. V/ui.log có khoảng trống 10 px giữa bóng và chữ ở 1911×870, 4 px ở 640×308. Q đối chiếu 191 ảnh. |
| U4-C | 03 | 00 | Thử cắt xe và bóng hai mép | VERIFIED | 1c71353 | bec2a45 → d904307 | C04.csv · 56 cặp, 28 khung và 6 ca dự phòng. Không mất điểm tương phản cao, ngoài biên còn 52 điểm lệch tối đa 1/255. Giữa làn cũng thấy sai khác viền ở 03. Chốt 18,917684 s ở 30/60 Hz. Xem báo cáo và kiểm lại tại V, W. |
| U4-V | 03 | A, H, C | Gắn hình, thanh sọc, xem lại trong game | VERIFIED | 8f9abc2 | 3fb54e7 → 65b0452 | Lùi biên bóng chiếu từ 0,08 sang 0,15 ô sau lỗi 8/255. V/Edges và V/WebQuality mỗi cấu hình 172 cặp, chênh cực đại ngoài mép 1/255. UI, Replay chờ và thời gian 30/60 Hz đạt. |
| U4-S | 03 | — | Âm thanh và nút loa | SKIPPED_BY_SCOPE | — | — | S01, S02, S03, S04 đều SKIPPED_BY_SCOPE. Không nhập hoặc thử âm. |
| U4-Q | 06 | Q0, V | V01–V15, Editor, Replay và hồi quy | VERIFIED | 65b0452 | 87493bb, 015f857 → 20c0d65 | U4-Q Editor đạt 425/425 và 49/49, không skip. Đối chiếu 191 cặp ảnh cùng pha. V14 Dashboard 6/6, 87 lệnh logic. gate.log xác nhận cây nguồn trùng 87493bb. |
| U4-W | 01 + 06 | Q, 00 duyệt | Một gói chung, hai trình duyệt | VERIFIED | 20c0d65 | 82a89f4 → bad73da | Một gói. Chrome và Edge 134/134 điểm kiểm mỗi bên. QA 4 lượt đầy đủ, 24/24 đổi tab, 4/4 giữ tiến độ. P2 Cache.put() trên một số hồ sơ. |
| U4-END | 00 | W | Chứng cứ và bàn giao | VERIFIED | bad73da | ba27f9ed6a8bf0661767beb505b8ab6b695b948c | [Báo cáo và hướng dẫn](UPGRADE_04_REPORT.md), [QA](QA_REPORT.md), [nhật ký](../AI_LOG.md), [ảnh và clip](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/index.html). SHA chốt bảng nằm trong Final-audit.log. |

Theo mục 6, chỉ 00 ghi tiến độ và nhật ký chung. 03 phụ trách BoardView và phần nhìn. CrossTrafficVisual là mesh 3D có ContactShadow và bánh, dùng camera trực giao. Cắt riêng hình xe ở mép trong mặt đường, dùng tiến độ đợt sẵn có. 07 giữ các tên neo đèn cho CarView. Sao và thanh đang được dựng bằng hình học trong HudIcon và ParkingBayView nên 03 triển khai tại đó theo màu và tỷ lệ mục 2, 4, không cần import ảnh. 06 giữ toàn bộ vùng test và QA_REPORT. 01 chỉ ghi Builds sau khi được giao. Không chạy song song hai Unity nặng.
