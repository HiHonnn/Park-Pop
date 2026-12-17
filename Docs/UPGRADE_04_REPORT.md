# Car Match · Upgrade 04 · Phương án A

**Đang kiểm chứng.** [Bảng tiến độ](UPGRADE_04_STATUS.md) · [Yêu cầu](CARMATCH_UPGRADE_04.md) · [Ma trận QA](QA_REPORT.md).

## Phạm vi và cách đối chiếu

Đợt này chỉ thay hình ảnh. U4-S, S01, S02, S03 và S04 đều **SKIPPED_BY_SCOPE**. Không đưa WAV, nút loa, âm mẫu hay ảnh tham chiếu vào trò chơi. Không nghe thử âm thanh. Giữ nguyên thời gian, luật, sáu màn thật, điểm sao, hồ sơ và Solver của 03.

- Nhánh `upgrade/04-integration` có nền `855804787585ec2c29eeeaedbe55aecefaaeab40`. Đã kiểm tổ tiên Web 03 `030010f42d5a6d8036e0461f804fa3229bd6d51a` và đối chiếu Assets, Packages, ProjectSettings. Không dùng kết quả chạy 03 thay cho nghiệm thu 04.
- Khi bắt đầu, thư mục giải nén không tồn tại. Đã đọc toàn bộ kế hoạch ở Docs của checkout chính, đưa riêng kế hoạch vào nhánh 04 tại b1b74c0 và dùng tám tệp đính kèm của người giao việc. Đã tập hợp bản sao trong `E:/VNGGAME/CarMatch/Builds/Upgrade04/Input/`. Bảng References.csv ghi kích thước và SHA-256 từng ảnh. Ảnh 01–03 cho thấy nền tối và tiêu đề lệch trên thẻ khóa, 04 cho thấy quầng vàng, 05 cho thấy nền sao kết quả, 06 cho thấy chữ sát HUD, 07 là vạch đỏ cũ, 08 là mẫu sọc.
- Bằng chứng của 00 ở `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/`. Đường dẫn theo nhóm, ví dụ `Presentation/C`, tính từ `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade04/C`. Các tệp đo và bản thử thuộc Builds hoặc thư mục tạm, không đi theo Git.
- Bốn bản làm việc đầu tiên lấy cùng SHA 1c71353. HUD và phần vẽ thanh chắn có tệp riêng. Cả hai dùng cách dựng hình sẵn có. Đèn do bộ sinh Art quản lý. Phần cắt giới hạn trên xe giao thông.
