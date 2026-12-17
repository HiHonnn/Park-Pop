# Park & Pop · Độ khó của sáu màn

**Câu hỏi thiết kế.** Nếu chỉ nhìn màu để ghép ba, người chơi có cần nhìn đường xe tiếp theo không? Hai màn đầu cho phép thử tự do. Màn 3 giới thiệu rủi ro đầy bãi. Màn 4 và 5 yêu cầu cân nhắc xe nào sẽ mở đường. Sang màn 6, người chơi học nhường đường và có thêm mục tiêu về thời gian.

## Cách đọc bảng

Mỗi ô là xác suất thắng của một cách chọn xe, từ bản gốc `888dd6a` sang bản thử. Đơn vị là %. Các tỷ lệ được tính trên toàn bộ cây lựa chọn hợp lệ, làm tròn đến hai chữ số thập phân khi hiển thị. Người thật có thể quan sát trước, học lại và thay đổi cách chơi.

| Màn | S1 · Ngẫu nhiên | S2 · Ghép ngay | S3 · Ưu tiên màu | Số trạng thái bản thử |
| --- | ---: | ---: | ---: | ---: |
| 1 | 100 → 100 | 100 → 100 | 100 → 100 | 64 |
| 2 | 100 → 100 | 100 → 100 | 100 → 100 | 192 |
| 3 | 45,59 → 45,59 | 96,23 → 96,23 | 100 → 100 | 250 |
| **4A** | 42,56 → **29,57** | 86,81 → **71,15** | 100 → **80,21** | 354 |
| **5A** | 3,63 → **2,99** | 49,40 → **45,22** | 79,52 → **63,22** | 7.873 |
| 6 | 37,65 → 37,65 | 99,85 → 99,85 | 100 → 100 | 49.733 |

- **S1** bốc đều trong các xe đi được.
- **S2** chỉ chọn trong nhóm hoàn tất ngay một bộ ba, nếu không có thì dùng S1.
- **S3** ưu tiên hoàn tất bộ ba, sau đó tạo cặp, cuối cùng mới lấy màu chưa có trong bãi.

Khi ngang ưu tiên, mỗi **xe** có cơ hội như nhau. Ví dụ, khi có hai xe đỏ và một xe xanh ngang ưu tiên, xác suất chọn đỏ là 2/3.

## Vì sao chọn hai cặp màu này?

**Màn 4A.** Đổi ID 16 từ xanh dương sang đỏ và ID 11 theo chiều ngược lại. S3 từng thắng chắc. Nay có lúc hai xe cùng ghép được nhưng chỉ một xe mở đúng đường. Sau chuỗi ID `0 2 4 6 7 10`, chọn 1 hoặc 11 đều ghép xanh dương và để lại bãi `[0 4 7 6]`. Chọn 1 còn 4.920 chuỗi thắng. Chọn 11 thì cả 13 chuỗi tiếp theo đều thua. Cả hai nước mở màn 0 và 1 đều có lời giải.

**Màn 5A.** Đổi ID 20 từ xanh lá sang xanh dương và ID 22 theo chiều ngược lại. Trong 225 cặp khác màu đã khảo sát, cặp này nằm trong cả ba khoảng mục tiêu và giữ được đường thắng cho từng nước mở màn 0, 1, 2. So với bản gốc, xác suất S3 thua ngay lượt 7 vẫn là 16,05%. Phần thử thách tăng ở các lượt 10, 13, 16 và 19, với tỷ lệ thua ở từng lượt trên mọi lần bắt đầu lần lượt là 6,49%, 5,36%, 4,74% và 4,15%.

Ví dụ sau 13 nước `1 2 4 5 7 22 23 20 19 17 14 21 18`, bãi có bốn xe `[1 5 18 21]`. Các ID hợp lệ là 0, 8, 10, 11 và 15. Hai xe xanh lá đều chiếm chỗ thứ năm.

| Chọn ở lượt 14 | Hệ quả |
| --- | --- |
| 15 | Mở đường cho 12 rồi 9. Xe 9 ghép vàng với 5 và 18. Có 2.100 chuỗi thắng sau khi chọn 15. |
| 8 | Vẫn được bấm tiếp nhưng cả 15 chuỗi còn lại đều thua. Ví dụ chọn 0 rồi 3 sẽ đầy bãi ở lượt 16. |

Có 17/335 trạng thái đang chơi ở 4A và 414/6.326 ở 5A đã hết đường thắng. Trong cả hai màn, từ lúc mất đường thắng đến khi báo thua có thể phải chọn thêm tối đa ba xe. Khi chơi thử nên để ý xem người chơi có nhận ra nước nào đã khóa đường hay không.

## Cách tính và kiểm chứng

1. Đọc [JSON sáu màn](../Assets/_Game/Resources/Levels) bằng bộ kiểm dữ liệu của game. Dùng ID xe, không suy từ hình. Chờ ổn định sau từng lựa chọn. [Pathfinder](../Assets/_Game/Scripts/Domain/Pathfinder.cs) tìm xe ra được và [MoveResolver](../Assets/_Game/Scripts/Domain/MoveResolver.cs) xử lý chèn, ghép, thắng và thua. Mỗi lệnh hợp lệ lấy đúng một xe khỏi sân. Nếu bãi vẫn đủ bảy xe sau xử lý ghép thì thua. Khi dọn hết sân và bãi thì thắng.
2. Với cùng một màn cố định, lưu kết quả theo tập ID còn trên sân. Tập này quyết định đường đi hợp lệ. Số xe trong bãi của từng màu là số xe màu đó đã lấy chia lấy dư cho ba. Công cụ kiểm tra trạng thái kết thúc và các số dư khi gộp. Điều này đủ cho S1–S3 vì cả ba chỉ xét đường ra và số lượng theo màu. Khi đo quãng đường, thứ tự đỗ, ghép hay thời gian phải phát lại riêng từng chuỗi.
3. Bắt đầu với xác suất 1, chia đều cho từng ID được ưu tiên rồi cộng xác suất đến cùng trạng thái. Mỗi lượt giảm số xe còn lại nên không có chu trình. Cộng xác suất đến các trạng thái thắng bằng phân số chính xác. Hai nhánh có số lựa chọn khác nhau có trọng số khác nhau.
4. Dùng Solver kiểm tra độc lập rồi phát lại lời giải qua luật thật. Nếu chạm giới hạn tìm kiếm, kết quả là chưa biết. Các ca trên đã được đối chiếu với dữ liệu thật. Có thể xem kiểm thử hai nhánh cùng màu trong [ParkingReplayTests](../Assets/_Game/Tests/EditMode/Integration/ParkingReplayTests.cs) và xem lời giải bằng **Tools → Park & Pop → Solver → Dashboard**.

## Giới hạn và mục tiêu chơi thử

S1–S3 đo quyết định logic. Mô hình bỏ qua tốc độ bấm, xe đang chạy, lỗi bấm, nhận biết màu, thời gian chờ và sao. Không dùng các số này để dự báo tỷ lệ thắng của người chơi hoặc thời gian hoàn thành. Màn 6 giữ nguyên câu đố. Khi làn trống, tính từ lần chọn hợp lệ đầu tiên, xe ngang đi ở giây 7–9, 19–21 và 31–33. Khi phải chờ, chu kỳ sau tính từ lúc xe ngang ra hết. Mục tiêu ba sao là tối đa 18,00 giây, hai sao đến 30,00 giây và một sao nếu lâu hơn, theo đồng hồ đã làm tròn đến 0,01 giây. Không có điểm phạt riêng cho số đợt xe. Ngưỡng của màn 1–5 giữ nguyên.
