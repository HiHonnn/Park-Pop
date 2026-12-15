# Kế hoạch thiết kế màn

Tạo 5 layout nguyên bản, không sao chép layout/art game gốc. Thông số sau là mục tiêu ban đầu, chưa được kiểm chứng. Mọi màn chính có capacity 7, tổng xe mỗi màu chia hết 3.

| Màn | Grid / xe / màu dự kiến | Ý đồ | Nghiệm thu |
|---|---|---|---|
| 1 First Match | 5x5 / 6 / 2 | Học lấy xe và ghép ba, đường thoáng | Nhóm màu dễ nhìn, hướng dẫn ngắn, thắng theo trực giác |
| 2 Find the Exit | 6x6 / 9 / 3 | Giới thiệu tường, xe bị chặn | Có xe ban đầu bị chặn và được mở đường; không thua do đầy khay theo luật chuẩn |
| 3 Traffic Jam | 7x7 / 12 / 4 | Giới thiệu áp lực khay | Có lời giải và ít nhất một chuỗi hợp lệ dẫn đến thua do đầy khay |
| 4 Chain Reaction | 8x8 / 18 / 4 | Quan hệ phụ thuộc sâu và cạnh tranh màu | Nhiều xe bị chặn, mở đường có chủ đích; ghi chuỗi thắng và thua |
| 5 Traffic Master | 9x9 / 24 / 5 | Kết hợp lập kế hoạch đường và khay | Khó hơn màn 1 qua tự playtest; lựa chọn sai có ý nghĩa, lời giải đã kiểm chứng |

L01/L02 ghi lời giải và số liệu vào `Docs/LEVEL_RESULTS.md` khi có dữ liệu. Khi C04 chưa tích hợp, đánh dấu chuỗi thủ công là chưa replay. Sau C04, replay cả màn 1–3 và 4–5. Mỗi lần bỏ xe chỉ mở thêm ô, nên kiểm tra vùng xe bị tường cách ly với mọi exit. Hai hoặc ba màu giữ tối đa bốn hoặc sáu xe sau match, vì vậy thử thua do đầy khay từ màn 3 với ít nhất bốn màu.

Tường là ô bị chặn; lối đi đủ rộng về hình ảnh. Thông số có thể đổi sau playtest. Không thêm Garage vào 4/5 cho đến khi có đủ 5 màn P0 và bản sẵn sàng nộp. Nếu thêm, giữ layout dự phòng và kiểm chứng lại tất cả.

## Quy trình mỗi màn
1. Chốt mục tiêu dạy/thử thách.
2. Tạo JSON, kiểm tra cấu trúc.
3. Solve, lưu chuỗi ID và replay bằng luật thật. Nếu chưa có Solver, ghi lời giải thủ công.
4. Tự chơi, ghi thời gian/số lần thử lại và vấn đề dễ hiểu. Thử ít nhất một chuỗi khác ở màn 3–5.
5. Chỉnh layout thay vì chỉ tăng số lượng. Validate/replay lại sau mỗi lần chỉnh.

## Chỉ số
Số nước hợp lệ ban đầu; số xe bị chặn; mức khay sau match cao nhất trong lời giải đã ghi; ví dụ chuỗi thua; thời gian/số lần thử. Visited states của Solver chỉ dùng chẩn đoán, không trực tiếp đo độ khó. Nếu mỗi lần lấy đúng một xe, mọi lời giải thành công có số lần chọn bằng số xe; không quảng cáo minimum moves là điểm khác biệt có ý nghĩa.

## Mẫu nhật ký màn
Level ID | mục tiêu | số xe/màu | chuỗi thắng | chuỗi thua (nếu có) | trạng thái/ngân sách Solver | thời gian/số lần thử | thay đổi và lý do.
