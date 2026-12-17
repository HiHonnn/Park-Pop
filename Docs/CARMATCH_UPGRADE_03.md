# Park & Pop · Upgrade 03 · Sao theo thời gian và màn 6 có xe cắt ngang

**Kế hoạch triển khai cho chủ dự án, 00 Coordinator và các nhóm 01–07**  
Unity 6.3 LTS `6000.3.10f1` · Web · 2.5D · Tài liệu tiếng Việt · 16/12/2026

Đặt tệp tại `Docs/CARMATCH_UPGRADE_03.md`. Prompt giao việc nằm ở mục 14. Đây là bản kế hoạch. Các con số gameplay, ngưỡng sao và tên kiểu mới là đề xuất để thử, chưa được kiểm chứng bằng bản chạy Upgrade 03.

## 1. Trải nghiệm muốn đạt được

Người chơi mở màn 6, thấy một biển báo nhỏ ở đầu đường và dòng hướng dẫn “Khi xe ngang đi qua, xe của bạn sẽ tự đợi. Bạn vẫn có thể chọn xe.” Họ quan sát sân mà chưa mất thời gian. Từ lần chọn hợp lệ đầu tiên đồng hồ chạy. Một lúc sau biển báo vàng xuất hiện, người chơi vẫn còn hai giây để cho xe vào đường. Khi đường đóng, xe đã vào được đi nốt. Một ô tô nhỏ lướt ngang qua, hàng xe đang đợi tự chạy tiếp. Người chơi vẫn có thể thắng dù bỏ lỡ nhiều đợt. Chơi khéo hơn giúp đạt nhiều sao hơn.

**Điểm quyết định của người chơi** là chọn thứ tự mở đường và cho xe cần đi xa khởi hành trước khi đường đóng. Khi đường đóng, họ có thể tranh thủ chọn nhóm màu tiếp theo. Không thêm thao tác điều khiển xe ngang, không phạt vì nhấn trong lúc biển báo hiện.

### Yêu cầu và lựa chọn thiết kế

| Hạng mục | Chủ dự án yêu cầu | Cách triển khai đề xuất cho bản thử |
|---|---|---|
| Sao | Thay cách chấm theo số lượt, cân nhắc thời gian | Chấm theo thời gian chơi thực ở cả 6 màn. Không có hạn giờ gây thua. |
| HUD | Bỏ “Bước …” và “Ghép 3 xe” | Dùng một đồng hồ đếm lên, vẫn có Sảnh, số màn, xe còn lại, Chơi lại. |
| Đường | Hai mép hàng đường cùng dấu gạch như giữa | Dùng chung một mẫu vạch cho cả hàng. Giữ nguyên viền ô đỗ và dấu giữ chỗ phía dưới. |
| Xe | Xe đi được bật cả đèn trước và sau, chuyển động mượt | Dùng đúng cặp đèn trước đang bật lúc chạy. Nối mượt khi đổi trạng thái và khi xe dừng, khởi hành lại. |
| Màn 6 | Cảnh báo lặp lại, một xe đi ngang nhanh, xe người chơi đợi | Chu kỳ xác định, có vạch dừng, tự nhả hàng đợi. Chỉ thêm một loại ô tô nhỏ. |
| Nút | Bo tròn các nút trong ảnh | Một kiểu khung chung co giãn, cùng bán kính theo chiều cao và bóng nhấn. |
| Tương thích | Kế thừa cách làm trước | Giữ luật, Dashboard, Replay, xử lý đổi tab và một gói Web chung sau tích hợp. |

**Ngoài đợt này** có Garage, xe tải, xe dài, nhiều làn, đợt ngẫu nhiên, mạng, bảng xếp hạng, đổi engine, vẽ lại toàn bộ xe, bổ sung màn 7 thật, phát hành và các việc RC/R02/R03/BUF. Thiết kế dữ liệu cho phép mở rộng sau.

## 2. Mốc xuất phát và bằng chứng

- Báo cáo `UPGRADE_02_STATUS.md` và `UPGRADE_02_REPORT.md` ghi 16/16 task đã xác minh, 290/290 EditMode, 34/34 Play Mode, một gói Web chung. Đây là số của Upgrade 02. Không sử dụng làm kết quả Upgrade 03.
- SHA nguồn đã đóng gói là `fabff2972ce8a3165bae25e278b90b01e81fde70`. Báo cáo ghi có thêm commit tài liệu trên `upgrade/02-integration`, chưa nhập vào develop hoặc main khi bàn giao. Phải kiểm tra Git hiện tại. Không suy ra HEAD từ SHA bản Web.
- Có 5 màn thật với 6, 9, 12, 18, 24 xe. Bấm Chơi từ màn đầu vào sảnh. Sảnh có 10 thẻ. Màn 6–10 đang là thẻ chờ. Đã có xác nhận rời sân, hồ sơ cục bộ, Dashboard và Visual Replay trong Editor.
- Xem video `Screen Recording 2026-12-16 212017.mp4`. Khoảng 00:56 đang ở màn 5 với 24 xe. Khoảng 01:18 HUD đã hết xe nhưng còn xe trên sân. Khoảng 01:20 xe xanh đã vào bãi. Khoảng 01:21 kết quả hiện 24 bước, tối thiểu 24. Khoảng 01:23 sảnh hiện 5/5, 15/15. Các mốc theo khung hình lấy mẫu, chưa đủ để chốt thang sao.
- Rủi ro cần xử lý ngay là Upgrade 02 lưu khi logic thắng rồi mới đợi hoạt ảnh. Nếu giữ nguyên mốc lưu, đợt xe ngang chặn xe cuối có thể không được tính. Mục 3 và 5 thay đổi luồng này có chủ đích.
- P1 đổi tab đã qua kiểm tra Chrome và Edge ở Upgrade 02. P2 còn lại là cuộn sảnh có thể cắt tiêu đề màn 1–2 ở iframe 390×700, vùng game 390×648. Kèm sửa khi đổi danh mục lên sáu màn. Chưa xác minh thiết bị thật, host công khai hoặc phiên bản mã hiện đang mở trên máy chủ dự án.

### Những quy tắc phải giữ

1. Logic tìm đường bốn hướng, giữ chỗ khi nhận lệnh và chỉ cho mỗi xe nhận lệnh một lần. Mặc định cách nhau 120 ms. Giữ giới hạn bảy lệnh chờ trình diễn riêng với sức chứa bảy ô đỗ.
2. Đường riêng có thể đi song song. Đoạn chung và thứ tự vào làn tuân theo lịch cũ. Đỏ → Xanh → Đỏ tạo Đỏ → Đỏ → Xanh. Xe Xanh có thể đổi đích khi đang đi. Ghép ba trước khi xét đầy. Bãi dồn theo thứ tự sau ghép.
3. Giữ hai hàng sinh tự động. Sân 7×7 hiện thành 7×9, sân 9×9 thành 9×11. Bảy ô đỗ căn giữa và tường bù hai mép ở sân rộng. Không thêm hai hàng này vào JSON puzzle.
4. Không đổi điều kiện thắng, thua, deadlock tĩnh, dữ liệu 01–05 hoặc quy tắc mở khóa dựa trên việc qua màn. Không ép đủ ba sao để mở màn kế tiếp.
5. Giữ mã bảo vệ thao tác chuột khi đổi tab, phiên hủy khi restart, tài nguyên và GUID đã tích hợp. Dashboard vẫn được phép hiển thị số bước để chứng minh lời giải.

## 3. Chấm sao theo thời gian chơi

### 3.1 Vì sao chọn cách này

Mỗi lệnh hợp lệ lấy đúng một xe ra khỏi sân. Với N xe, mọi chuỗi thắng có đúng N lệnh. Vì vậy một ngưỡng dựa trên số bước không phân loại được người chơi. Thời gian lại phản ánh tốc độ đọc bàn, quyết định nhóm màu và thời điểm qua đường. Đây cũng là đại lượng người chơi có thể cải thiện dù đã biết lời giải.

Đỉnh số ô từng dùng vẫn hữu ích để 04 so độ khó khi thiết kế màn. Giữ nó trong báo cáo nội bộ. Không dùng số ô, số lần bấm xe bị chặn, số đợt giao thông hoặc số lần thử để trừ thêm sao. Người chơi chậm vẫn qua màn và mở màn mới.

### 3.2 Quy tắc đồng hồ

| Sự kiện | Cách xử lý |
|---|---|
| Tải màn, xem hướng dẫn, quan sát, bấm nền hoặc bấm xe bị chặn trước lệnh đầu | Đồng hồ ở 00:00, giao thông chưa chạy. Cho phép quan sát trước như một phần giải đố. |
| Lệnh hợp lệ đầu tiên được nhận | Bắt đầu cả thời gian chơi và lịch giao thông từ cùng mốc 0. |
| Suy nghĩ, bấm sai sau khi đã bắt đầu, xe chạy, đứng đợi, chờ xe ngang | Đồng hồ tiếp tục chạy bình thường. Không cộng phạt cố định. |
| Bấm Sảnh mở xác nhận hoặc mất focus, ẩn tab | Dừng đồng thời thời gian, xe, giữ đường, cảnh báo, xe ngang và tác vụ đang chờ. Che đủ sân để hạn chế lợi dụng dừng giờ. |
| Chọn Tiếp tục chơi hoặc lấy lại focus | Chỉ chạy khi tất cả lý do dừng đã hết. Đặt lại mốc lấy delta. Không bù thời gian ẩn, không tự nhận click. |
| Đã nhận hết lệnh thắng, còn xe chưa đỗ | Khóa chọn xe mới. Vẫn chạy giao thông nếu còn xe cần vào làn. Chưa ghi sao. |
| Xe cuối cùng cần cho chiến thắng vừa tới ô đỗ | Chốt thời gian một lần, tính sao, ghi tiến độ. Không đợi hiệu ứng ghép, pháo hoa, dồn trang trí hoặc kết quả hiện ra. |
| Thua, bỏ lượt trước khi hoàn tất, restart | Không cấp sao hay thay kỷ lục. Hủy phiên cũ. Restart về mốc 0. |
| Replay từ Editor | Dùng thời gian mô phỏng riêng. Không ghi điểm, không sửa hồ sơ. |

**Cách chốt kỹ thuật.** Ghi nhận sự kiện xe tới đích từ bộ điều phối chuyển động, trước khi cho hiệu ứng ghép xóa visual. Đếm lệnh còn thiếu sự kiện tới đích theo ID của lệnh trong phiên. Chốt khi kết quả logic là Win và mọi lệnh đã tới đích. Nếu thứ tự callback đảo trong cùng khung, đánh giá lại sau cả hai sự kiện. Chỉ ghi một lần bằng khóa phiên. Nếu một xe đã đỗ rồi dịch ô, không tính đó là một lần tới mới.

Dùng cùng nguồn thời gian đơn điệu cho chuyển động, cảnh báo và chấm điểm. Lấy chênh lệch lúc đang chơi bằng độ chính xác đủ cao, xử lý mốc thời gian theo thứ tự nếu một khung vượt nhiều mốc. Không cộng từng khung đã làm tròn, không suy ra thời gian từ số frame. Khi khung dài, chia đoạn tại thời điểm qua vạch, đóng làn, đuôi xe ra và xe tới ô. Đừng cộng phần dư sau khi xe cuối tới. Tách đồng hồ gameplay khỏi nhịp nháy UI.

### 3.3 Công thức và hiển thị

Đề xuất đơn vị chấm là 0,01 giây. Chuyển thời gian tích lũy sang số nguyên phần trăm giây **một lần khi chốt**, làm tròn gần nhất, đúng nửa làm tròn lên. Ví dụ với nguồn micro giây nguyên, `scoreCs = (activeUs + 5000) / 10000` chia nguyên. Dùng cùng số này cho kết quả, kỷ lục và so ngưỡng. Ngưỡng lưu theo đơn vị tương ứng, `0 < threeStarCs < twoStarCs`.

| Điều kiện | Kết quả |
|---|---|
| Không thắng | Không cấp sao |
| Thắng và thời gian ≤ T3 | ★★★ |
| Thắng và T3 < thời gian ≤ T2 | ★★ |
| Thắng và thời gian > T2 | ★ |

Trong lúc chơi chỉ hiện phút và giây, cập nhật khi thay đổi. Kết quả hiện chính xác đến phần trăm giây, ví dụ **00:29,40 · ★★**. Nếu T3 là 28 giây thì ghi **Nhanh hơn 1,40 giây để đạt 3 sao**. Một sao thì hướng đến hai sao. Đủ ba sao thì hiện kỷ lục cá nhân. Trước lượt chơi cho xem mốc 3 sao trên thẻ đang chọn hoặc vùng hướng dẫn ngắn, tránh thêm một dòng cố định trên HUD.

### 3.4 Ngưỡng khởi tạo để chạy thử

| Màn | Số xe | 3 sao đến | 2 sao đến | Mục tiêu |
|---|---:|---:|---:|---|
| 01 | 6 | 8 giây | 14 giây | Làm quen, dễ đạt 3 sao |
| 02 | 9 | 12 giây | 20 giây | Nhận biết nhóm |
| 03 | 12 | 16 giây | 26 giây | Cân nhắc ô thứ bảy |
| 04 | 18 | 23 giây | 36 giây | Điều phối nhiều xe |
| 05 | 24 | 32 giây | 48 giây | Giải sân đông |
| 06 | 18 dự kiến | 28 giây | 42 giây | Dành thời gian học nhường đường |

Ví dụ ở màn 6, **28,00** nhận 3 sao, **28,01** và **42,00** nhận 2 sao, **42,01** nhận 1 sao. Hai người thắng cùng 18 lượt nhưng mất 25,80 và 34,20 giây sẽ được 3 và 2 sao. Nếu một đợt xe đi ngang khi chưa có xe cần qua, tuyệt đối không tự cộng 1,4 giây vào kết quả.

### 3.5 Hiệu chỉnh bằng lượt chơi thật

- 04 và 06 ghi riêng dữ liệu thử người chơi với mô phỏng tự động. Thu ít nhất năm lượt thắng thủ công mỗi màn nếu khả thi, có chạy nhanh, bình thường và lần đầu. Tách lượt cố tình chờ để kiểm ngưỡng. Nếu thiếu người thử thì để nhãn `PROVISIONAL` cùng số mẫu thật. Không lấy tốc độ Solver làm tốc độ người chơi.
- Ghi ID màn, SHA, cỡ cửa sổ, thời gian, số đợt thấy, số đợt có xe phải chờ, khoảng chờ trên đường đi cuối cùng, số lần bấm sai và kết quả. Một giây hai xe cùng chờ vẫn chỉ là một giây thực.
- Màn 1 cần đủ dễ cho người mới. Màn 6 nên gặp ít nhất một cảnh báo trong lượt chơi bình thường và vẫn có thể đạt 3 sao sau một lần phải chờ. Nếu hiếm gặp, đưa đợt đầu đến sớm hơn. Nếu đều đứng chờ, tăng khoảng mở đường trước khi nới ngưỡng sao.
- Xem lại ngưỡng sau khi chốt tốc độ xe. Với mẫu nhỏ, đọc từng lượt và lý do chậm. Một lượt tốt, trôi chảy cần đạt 3 sao. Lượt thắng còn do dự có thể đạt 2 sao. Xác minh cả 3 mức bằng cách đợi có kiểm soát trên cùng chuỗi nước đi. Chỉ sửa dữ liệu rồi chạy lại test trước khi đóng gói.


## 4. Màn 6 · Nhường đường

### 4.1 Thiết kế sân làm quen

Đề xuất dùng sân 9×9, hiển thị 9×11, 18 xe, 4 màu với số lượng 6, 6, 3, 3. Dùng bốn màu vì với ba màu, bãi sau ghép chỉ chứa tối đa sáu xe, khiến nhánh thua do đầy bãi biến mất. Màn 5 có 24 xe nên màn 6 chủ động giảm tải khi dạy cơ chế mới. 04 kiểm tra kích thước, màu và bố cục theo schema thật. Dùng hai hoặc ba lối xuống và một số đường đi có độ dài khác nhau. Tránh ép tất cả qua một cổ chai ngay khi người chơi lần đầu thấy biển.

**Bản phác để 04 thử trong Editor.** Tọa độ gợi ý theo cột và hàng từ 1 đến 9, gốc trái trên theo hình nhìn thấy. Chuyển về hệ trục và ID của repo trước khi ghi JSON. A, B, C, D là bốn màu thật trong palette. Đây là bố trí đề xuất, chưa qua Solver của dự án.

| Hàng | Xe theo cột | Tường theo cột |
|---|---|---|
| 1 | 2A, 5A, 8B | — |
| 2 | 2A, 5B, 8B | 3, 4, 6, 7 |
| 3 | 2B, 5C, 8D | 3, 4, 6, 7 |
| 4 | Trống | — |
| 5 | 2C, 5D, 8A | 1, 3, 4, 6, 7, 9 |
| 6 | 2D, 5A, 8B | 1, 3, 4, 6, 7, 9 |
| 7 | 2A, 5B, 8C | 1, 3, 4, 6, 7, 9 |
| 8–9 | Trống | — |

**Hai nhánh kiểm tay.** Chọn hàng 7 rồi hàng 6, mỗi hàng theo cột 2, 5, 8. Bãi có hai A, hai B, một C và một D. Lượt thứ bảy cho phép thử hai kết quả khác nhau.

- Thắng dự kiến nếu chọn A ở hàng 5 cột 8 trước để ghép. Sau đó lấy C và D ở hàng 5 cột 2 và 5. Chọn hàng 3, 2, 1 lần lượt, mỗi hàng theo cột 2, 5, 8. Ba xe hàng 3 giải phóng ba cặp còn lại. Sáu xe cuối tạo hai bộ.
- Thua dự kiến nếu chọn C ở hàng 5 cột 2 thay vì A. Bãi đủ bảy, không có bộ ba.

**Kiểm tra sơ bộ khi lập kế hoạch.** Mô phỏng độc lập từ bảng trên đếm đúng 18 xe, 26 ô tường, không trùng nhau. Với hai chuỗi cụ thể, từng xe đều có đường thẳng xuống mép dưới khi đến lượt. Nhánh thắng dọn đủ 18 xe, nhánh thua đầy bãi ở lượt 7. Mô phỏng chỉ xét đường thẳng và số xe mỗi màu sau ghép. Chưa chạy loader, Solver, bộ điều phối hoạt ảnh hoặc Unity của dự án.

04 phải đối chiếu đường thoát, chuỗi thắng, lựa chọn gây thua và mức độ dễ đoán. Nếu ba cột quá đều, thay thứ tự màu hoặc vị trí tường trên cùng ngân sách, giải lại và ghi chuỗi thực. Không đổi luật để cứu thiết kế.

**Điều kiện thông qua.** Có đường thắng hợp lệ, người mới có thời gian đọc biển, có thể thấy xe dừng rồi đi tiếp, được chọn thêm khi chờ, có thể chủ động đưa xe vào sớm để tránh một lần chờ. Chưa có chuỗi thua thì ghi rõ, tìm bằng công cụ hoặc điều chỉnh bố cục. Không tạo thua bằng cách khiến xe mắc kẹt khi đường tạm đóng.

### 4.2 Một đợt giao thông

| Pha | Thời gian đề xuất | Xe người chơi | Tín hiệu |
|---|---|---|---|
| Mở lần đầu | 0 đến trước 5 giây | Qua như cũ | Hàng vạch gạch ngang đồng nhất |
| Cảnh báo | Từ 5 đến trước 7 giây | Vẫn được qua, kể cả xe vừa tới vạch | Biển tam giác vàng có dấu ! và vòng thu dần ở đầu trái đường. Lần đầu hiện “Sắp có xe chạy ngang”. |
| Chờ đường trống | Bắt đầu đúng 7 giây, chỉ kéo dài khi cần | Xe đã vào đi nốt, xe chưa vào dừng trước vạch | Biển chuyển đỏ kèm biểu tượng dừng. Nếu đường đã trống, bỏ qua pha này ngay. |
| Xe cắt ngang | Khoảng 1,4 giây từ lúc đầu xe vào đến lúc đuôi xe ra | Chưa được vào làn, vẫn được chọn xe hợp lệ | Biển biến mất, một ô tô nhỏ chạy trái sang phải. Vạch dừng tạm thời còn hiện. |
| Mở lại | Ngay khi đuôi xe ra hết | Nhả xe đúng thứ tự, không cần nhấn lại | Bỏ dấu dừng. Đếm 6 giây mở hoàn toàn trước cảnh báo tiếp theo. |

**Ví dụ đường trống.** Báo ở 5,0 giây, đóng ở 7,0, mở ở 8,4. Báo tiếp 14,4, đóng ở 16,4, mở tại 17,8. Nếu xe cuối trong làn ra lúc 7,3 thì xe ngang đi từ 7,3 đến 8,7, lần báo sau ở 14,7. Lịch bám thời điểm mở lại thực tế để không dồn đợt.

**Trường hợp đúng ranh giới.** Đầu xe đã vượt vạch trước 7,000 giây được đi nốt. Xe chạm vạch đúng 7,000 phải đợi. Lệnh gửi ở 6,8 nhưng xe tới ở 7,1 vẫn phải chờ. Đổi màu vạch ngay lúc ngừng cho qua để người chơi hiểu kết quả. Không quyết định quyền đi theo thời điểm click.

### 4.3 Vị trí và tín hiệu

- Làn giao thông là hàng đường tự sinh ngay trên bảy ô đỗ. Vạch dừng ở mép tiếp giáp sân, không kẻ thêm hàng hay đặt tường logic. Tính theo tọa độ bố cục thật. Biển gắn vào đầu làn, nằm trong safe area, không che ô xe gần nhất hoặc đè lên nút. Dùng cả hình, độ tương phản và chuyển động nhẹ. Không dựa riêng vào đỏ và xanh.
- Ô tô đi ngang dùng thân sáng trung tính, dải màu hoặc họa tiết riêng, hướng ngang và tỷ lệ đọc được so với xe puzzle. Xe này không có ID puzzle, không nhận click, không giữ ô và không tham gia Match 3. Tránh hiệu ứng khói dày. Không dùng một xe cùng màu dễ khiến người chơi tưởng có thể chọn.
- Định nghĩa biên đường và kích thước đầu, đuôi xe bằng dữ liệu bố cục. Căn tốc độ để đầu xe vào từ ngay ngoài biên trái và đuôi ra hẳn biên phải trong khoảng cấu hình. Không mở chỉ vì tâm xe đã ra màn. Khi đổi kích thước cửa sổ phải giữ vị trí theo tiến độ, không sinh xe ngang thứ hai.
- Lần đầu vào màn có hướng dẫn ngắn trước giờ chơi. Khi chơi lại, rút gọn thành biển. Không bắt người chơi đóng một hộp thoại giữa lượt. Cả hàng đường luôn có vạch giống nhau khi mở. Biển là hiệu ứng tạm, không khôi phục mũi tên ở hai đầu.

### 4.4 Ràng buộc kỹ thuật để xe không chồng và không kẹt

1. Bộ phân xử nước đi vẫn quyết định nhận lệnh, đường đi và thay đổi bãi. Giao thông chỉ kiểm soát quyền đi từ sân vào làn. Không ghi xe ngang vào dữ liệu sân, không đổi tập nước đi vì có biển đỏ, không coi việc chờ là deadlock.
2. Khi nhận lệnh, giữ đích ngay theo logic cũ. Cho xe đi hết đoạn an toàn đến ô trống cuối trước làn. Nếu xe phía trước chiếm chỗ, đợi tại điểm giữ gần nhất phía sau. Nếu chưa có đoạn an toàn, chưa rời vị trí hiện tại. Bộ đặt chỗ cho hình ảnh phải xét cả xe còn nhìn thấy dù logic đã xóa khỏi sân.
3. Một xe chỉ được chiếm quyền đi qua khi đảm bảo có thể ra khỏi làn tới đích, không chờ một xe chưa được vào để giải phóng đường. Khi đóng, ngừng cấp quyền mới. Các quyền tương lai chưa vượt vạch phải xét lại. Xe thực sự trên làn giữ quyền đến khi đuôi rời vùng giao nhau. Không để hai xe giữ tài nguyên và đợi lẫn nhau.
4. Giữ thứ tự đã nhận trong lịch cũ. Nếu nhiều lối cùng sẵn sàng thì ưu tiên theo thứ tự lệnh. Không mở khóa tất cả vào cùng một vị trí. Sau khi mở, cấp quyền từng đoạn theo khoảng cách an toàn. Dùng tọa độ thực ở lúc nhả, không nhảy bù quãng đường đã chờ.
5. Nhóm màu và đích có thể thay đổi khi xe còn chờ. Theo dõi bằng ID lệnh/xe, tính lại đoạn còn lại về đích cần thể hiện cho lần đến đó. Giữ mốc thể hiện ghép đúng thứ tự, không tra riêng bãi cuối cùng sau khi logic đã ghép mất ba xe. Nếu xe đang qua phải hoàn tất trước một thay đổi phụ thuộc về sau, xếp thay đổi đó sau khi xe rời làn.
6. Khi chạm trần lệnh chờ cũ, từ chối lệnh mới theo quy tắc cũ, phản hồi ngắn “Đợi hàng xe di chuyển”. Không mất xe, không giữ thêm ô, không tự chọn sau. Nhấn một lần trong lúc đường đóng vẫn cho kết quả bình thường nếu còn đủ điều kiện.
7. Còn xe trên sân hoặc có lệnh chưa qua vạch thì lịch tiếp tục. Khi mọi xe đã vào qua vạch và không còn xe nào cần đi vào, không bắt đầu đợt mới. Thua đã xác định thì dừng tạo đợt, hoàn tất các chuyển động cần cho kết quả một cách an toàn. Không để xe chạy xuyên đợt đã xuất hiện.
8. Theo dõi thời gian chờ đường trống bất thường trong build thử. Ghi ID lệnh, ô đang giữ, bước đường, quyền và phiên khi có kẹt. Không cho xe ngang xuyên qua chỉ vì hết thời gian chờ. Chặn nghiệm thu nếu hàng đợi không tự giải phóng.

## 5. Hợp đồng triển khai đề xuất

Tên sau đây giúp các nhóm thống nhất trách nhiệm. 00 đối chiếu API, quyền ghi và assembly hiện hành trước khi quyết định tên mã. Mở rộng tối thiểu, không dựng thêm một bộ điều khiển gameplay song song.

| Thành phần | Nhóm | Trách nhiệm và bất biến |
|---|---|---|
| `TimeStarPolicy` | 02 | Hàm thuần nhận kết quả, thời gian phần trăm giây, ngưỡng. Trả 0–3 sao. Không tham chiếu Unity hoặc đồng hồ thật. |
| `LevelRulesCatalog` | 02, dữ liệu 04 | Đọc bảng theo ID ổn định, kiểm tra cấu hình, phân biệt thiếu và sai. Không dùng vị trí thẻ để nhận diện màn. |
| `RunClock` | 03 | Thời gian hoạt động, tập lý do tạm dừng, reset và chốt đúng một lần. Cho phép test đẩy thời gian thủ công. |
| `TrafficCycle` | 03 | Máy trạng thái thuần trong Application, nhận thời gian, thông tin đường trống và nhu cầu qua đường. Xuất pha, quyền vào và tiến độ xe ngang. Có chế độ tắt cho 01–05. |
| Bộ điều phối đường hiện hành | 03 | Giữ chỗ vật lý, phát sự kiện đầu vào, đuôi ra và tới ô. Tách vùng đường khỏi thao tác dồn trong bãi. |
| `RunOutcome` và kho hồ sơ | 03 | Phối hợp Win logic với đủ lượt tới ô. Lưu thành tích theo ID. Giữ phiên chơi thử tách biệt. |
| View và tài nguyên | 03 + 07 | Đọc trạng thái để hiển thị đèn, khói, rung, vạch dừng, biển, nút, đồng hồ và kết quả. Không quyết định quyền đi bằng animation event rời rạc. |
| Solver và Replay | 05 + 03 | Solver dùng luật puzzle trước đây. Replay dùng cùng luồng chuyển động, thay nguồn thời gian khi cần, cô lập lưu. |

### Luồng một phiên

- Khởi tạo ở `Ready` sau khi đã dựng xong sân. Lấy luật thời gian và cấu hình giao thông của ID hiện tại. Lệnh hợp lệ đầu chuyển sang `Running`.
- Mỗi tick lấy phần thời gian hoạt động. Xử lý theo mốc gần nhất giữa sự kiện đóng đường, tiến độ xe và điểm đích. Nếu mốc đóng và đầu xe đi vào bằng nhau thì đóng trước. Nếu đuôi xe ngang ra đúng lúc có yêu cầu vào thì mở trước khi cấp quyền. Không chạy hai lần cùng tick khi resume.
- Logic Win chuyển sang `Finishing`, đợi xe cuối và giữ nguyên trạng thái tạm dừng nếu có. `Finishing` không đồng nghĩa đã lưu. Nếu dùng nút Sảnh hoặc Chơi lại ở pha này, hủy theo đúng quy tắc bỏ lượt trước khi ghi. Sau khi đã chốt, callback cũ không thể thay kết quả.
- Đủ sự kiện thì đóng băng điểm, lưu và chuyển `Result`. Phần hiệu ứng còn lại được phép chạy bằng nhịp hiển thị riêng sau chốt. Khi khởi tạo phiên mới tăng mã phiên trước khi hủy coroutine, tween, timer và hàng chờ. Mọi callback so mã phiên.
- Bao phủ modal và mất focus lồng nhau bằng tập lý do. Ví dụ đang mở xác nhận rồi người chơi đổi tab. Quay lại vẫn phải chờ quyết định trên modal. Không làm mất sự kiện nhấn mới do cơ chế chống nhả chuột cũ.

### Chỉ số cần ghi trong bản thử

Một bản ghi theo sự kiện gồm session, levelId, commandId, vehicleId, activeTime, phase, event, queueDepth, assignedSlot và occupiedLaneCount. Các sự kiện tối thiểu gồm nhận lệnh, cảnh báo, đóng, xe dừng đợi, xe vào làn, xe rời làn, xe ngang vào/ra, xe đỗ, Win logic và chốt giờ. Chỉ bật khi kiểm thử. Không sinh log liên tục từng khung trong Web phát hành.


## 6. Dữ liệu, lưu tiến độ và tương thích

### 6.1 Tổ chức dữ liệu

Giữ `Resources/Levels/` chỉ chứa dữ liệu các màn thật. 04 thêm `level_06.json` theo cấu trúc đã được kiểm tra từ 01–05, dùng đúng loại ID, thứ tự và quy tắc seed nếu có. Không đẩy dữ liệu điểm hoặc giao thông vào thư mục Levels vì loader có thể xem chúng như màn chơi.

Đề xuất để bảng thời gian trong `Resources/Scoring/Stars.json` theo phiên bản mới, tách giao thông sang `Resources/Scoring/Traffic.json` để dùng cùng vùng quyền ghi của 04. 00 và 02 kiểm tra cách loader hiện tại đọc thư mục trước. Nếu đang đọc toàn bộ JSON cùng kiểu thì chuyển sang tải từng tệp theo tên hoặc đặt giao thông trong thư mục cấu hình riêng đã phân quyền. Chỉ một nguồn chính thức cho mỗi loại dữ liệu.

Ví dụ minh họa cho một màn, cần đồng bộ kiểu `levelId` thật. Tệp sao chính thức cần đủ sáu ID. Các giá trị mặc định dưới đây chỉ là mốc dự phòng cho màn thêm sau.

```json
{
  "version": 2,
  "defaultThreeStarCs": 3000,
  "defaultTwoStarCs": 5000,
  "levels": [
    { "levelId": "level_06", "threeStarCs": 2800, "twoStarCs": 4200 }
  ]
}
```

```json
{
  "version": 1,
  "levels": [
    {
      "levelId": "level_06",
      "firstWarningMs": 5000,
      "warningMs": 2000,
      "crossingMs": 1400,
      "openAfterCrossingMs": 6000,
      "vehicle": "Compact",
      "direction": "LeftToRight"
    }
  ]
}
```

- Không gắn điều kiện `index == 5`, `if (level == 6)` hoặc số lượng màn cố định trong mã. ID không có cấu hình giao thông thì đường luôn mở. ID mới thiếu ngưỡng riêng được dùng mặc định hợp lệ, ghi cảnh báo để người thiết kế hiệu chỉnh.
- Kiểm trùng ID, ID không thuộc danh mục, đơn vị thời gian, ngưỡng đảo, số âm, thiếu trường, sai phiên bản, thời lượng bằng 0, kiểu xe/hướng chưa hỗ trợ. Phân biệt tùy chọn vắng với dữ liệu sai. Không âm thầm biến lỗi cấu hình thành 3 sao.
- Trước khi phát hành phải đủ sáu cấu hình sao và một bản ghi giao thông đúng màn 6. Nếu cấu hình hỏng ở runtime, ngăn vòng lặp vô hạn, báo rõ tệp và trường, cho phép về sảnh. Không ghi điểm sai. Các test fixture nằm ngoài Resources phát hành.
- Khi đổi schema, 02 và 04 giao cùng một mốc tương thích. Giữ thông tin N và số bước tối thiểu phục vụ Solver ở nguồn đã kiểm, tách phụ thuộc `M, a, b` khỏi chấm sao runtime. Tìm mọi nơi đọc schema cũ, kể cả test, CSV, cửa sổ Editor và script build.

### 6.2 Hồ sơ người chơi

**Đề xuất bảo toàn thành tích đã nhận.** Giữ sao cũ và quyền mở khóa. Kỷ lục thời gian được ghi riêng từ lần chơi mới đầu tiên. Cách này tránh việc người đã có 15 sao mở bản mới lại tưởng mất tiến độ. Hệ quả là người đã đủ 15 sao cũ sẽ chơi lại 01–05 để lập kỷ lục thời gian, không cần kiếm lại sao đã nhận.

1. Dùng khóa mới `CarMatch.Progress.v2`. Đọc v2 trước, nếu chưa có thì nhập v1 từ `CarMatch.Progress.v1` theo ID ổn định. Không ghi đè hoặc xóa v1. Không suy ra thời gian từ số bước, không dùng 0 làm kỷ lục giả. Lưu dấu đã nhập để không nhập lại ở mỗi lần mở.
2. Theo từng màn lưu trạng thái đã vượt, số sao cũ được giữ, kỷ lục thời gian có thể trống và số sao theo thời gian tốt nhất. Sao hiển thị ở sảnh bằng giá trị lớn hơn của sao cũ và sao theo thời gian. Thời gian tốt nhất là nhỏ nhất trong các lượt thắng mới. Thua, bỏ lượt và Replay không làm giảm bất kỳ giá trị nào.
3. Ở kết quả ưu tiên hiện sao vừa đạt và thời gian vừa chơi. Nếu kỷ lục cũ được giữ cao hơn, hiện “Đã giữ thành tích trước đây”. Nếu chưa có thời gian thì hiện “Chưa có kỷ lục thời gian”. Không hiện “Kỷ lục 3 sao · 40 giây” khi ba sao đó đến từ phiên bản cũ.
4. Hồ sơ đã qua 05 sẽ thấy **5/6 màn · 15/18 sao** nếu từng đủ sao, và chơi ngay được 06. Hồ sơ mới chỉ mở 01. Thắng 05 mở 06. Kết thúc 05 đổi thành “Màn tiếp”. Thắng 06 hiện “Hoàn thành!” và các lựa chọn chơi lại, về sảnh. Các thẻ chờ 07–10 không tham gia tổng.
5. Sau khi nhập, kiểm tra đọc lại dữ liệu. Nếu lưu Web thất bại, giữ tiến độ trong phiên và có thông báo phù hợp. Nếu v2 hỏng, bảo vệ bản hỏng trước khi phục hồi từ nguồn hợp lệ. Không gọi xóa toàn bộ PlayerPrefs. Không dùng hồ sơ người chơi thật làm fixture phá hỏng dữ liệu. Kiểm tra cùng origin khi tải lại.

## 7. Giao diện bám theo sáu ảnh

| Ảnh gốc | Yêu cầu cụ thể | Kiểm tra khi bàn giao |
|---|---|---|
| `image(2).webp` | Thanh trên cùng bỏ hẳn “Bước 7” và “Ghép 3 xe”, chia lại chỗ cho đồng hồ và thông tin còn lại | Không còn khoảng trống của hai label cũ. Không bị co lệch khi số thay đổi. |
| `image(3).webp` | Bỏ dấu mũi tên ở ô đầu và cuối của hàng đường | Đủ 7 hoặc 9 gạch cùng màu, độ dài, độ dày, căn tâm. Không tác động ô đỗ dưới. |
| `image(4).webp` | Xe sẵn sàng sáng trước và sau | So sánh chính xe đó lúc đứng sẵn sàng và khung đầu chạy, kiểm cả hướng xoay. |
| `image(5).webp` | Nút Sảnh có mũi tên trái bo tròn hơn | Mũi tên và chữ căn giữa như một nhóm. Màu bạc hà và vùng chạm giữ nguyên. |
| `image(6).webp` | Hộp “Về sảnh và bỏ lượt này?” | Bo cả “Tiếp tục chơi” và “Về sảnh”, giữ phân cấp vàng và bạc hà. Không cho click xuyên. |
| `image(7).webp` | Nút Chơi lại lớn ở sảnh | Bo cả mặt vàng và bóng dưới, đồng nhất với nút Chơi lại trên HUD và kết quả. |

Các ảnh là tham chiếu từ cuộc trò chuyện, có thể chưa nằm trong repo. Bảng mô tả đủ để thực hiện nếu không có ảnh gốc trong worktree.

**HUD mẫu khi chơi** có năm thành phần, từ trái qua phải.

| Sảnh | Màn 6/6 | Còn 12 xe | ◷ 00:08 | Chơi lại |
|---|---|---|---|---|

- Dùng icon đồng hồ phù hợp font hoặc sprite riêng. Dùng chữ số có chiều ngang ổn định, để đủ chỗ từ 00:00 đến 99:59 và hiển thị rõ khi vượt 99 phút. Ở khung thấp ưu tiên kích thước bấm và sân. Không thêm thanh phụ thường trực. Không dùng emoji phụ thuộc thiết bị.
- Khi đã chọn hết xe mà chưa đỗ xong, đổi ô “Còn 0 xe” thành **Đang đỗ…**, hoặc **Đợi xe qua** nếu thật sự đang bị chặn bởi giao thông. Đồng hồ tiếp tục chạy. Đổi lại đúng trạng thái khi restart. Không dùng cùng chữ cho xe bị chặn vĩnh viễn trong puzzle.
- Bỏ số bước, “Tối thiểu” và kỷ lục bước ở bảng thắng, bảng hoàn thành, sảnh và các hướng dẫn liên quan. Giữ thông tin này trong công cụ dành cho người làm màn. Nếu người mới cần biết luật, dùng gợi ý ngắn trước lần chơi màn 1, không đưa lại vào HUD.
- 07 tạo hoặc tái sử dụng một sprite khung bo kiểu 9-slice có viền và bóng khớp. 03 áp dụng qua style chung. Thử bán kính bằng 28–32% chiều cao, ví dụ nút cao 48 thì bán kính khoảng 14. Bóng thấp 2–3 đơn vị tham chiếu, giảm khi nhấn. Dùng cùng quy tắc cho nút to và nhỏ. Ưu tiên giữ nguyên màu, kiểu chữ, khoảng đệm, trạng thái disabled, hover và vùng nhận bấm. Không kéo méo góc hoặc cắt dấu tiếng Việt.
- Dùng lại phong cách nút Chơi màn đầu nếu có sprite phù hợp. Không dùng lại hình có chữ gắn cứng. Nút vàng và bạc hà dùng cùng hình học. Đổi asset không được làm mất listener của nút.
- Sảnh tiếp tục có 10 thẻ mặc định. Chỉ cuộn nếu thẻ mục tiêu chưa hiện trọn. Cuộn ít nhất đủ thấy thẻ, ưu tiên căn hàng để tự cuộn không cắt tiêu đề phía trên khi còn đủ chỗ. Tái kiểm 5/6, 6/6 và khi tất cả đã đủ sao. Không giành lại thao tác khi người chơi đang cuộn tay.

## 8. Chuyển động và ánh sáng

### 8.1 Bảng trạng thái

| Trạng thái | Đèn trước | Đèn sau | Thân xe và khói |
|---|---|---|---|
| Bị chặn trong sân | Tắt hiệu ứng sáng | Trạng thái nghỉ hiện hành | Đứng yên, bấm thì lắc một nhịp |
| Có đường, chưa chọn | Bật đúng cụm sáng như lúc chạy | Giữ sáng như yêu cầu | Rung máy rất nhẹ, không khói chạy |
| Đang chạy | Sáng liên tục | Duy trì theo visual xe | Khói nhỏ ở đuôi theo quãng đường thật |
| Đã chọn, đang chờ trước làn hoặc sau xe khác | Giữ sáng | Đèn phanh rõ hơn khi dừng | Rung nhẹ, không sinh khói mới |
| Đã đỗ hoặc đang dồn trong bãi | Tắt hiệu ứng sẵn sàng | Trở về nghỉ | Không rung máy, không khói |

Chờ đường và đỗ là các pha trình diễn của lệnh đã nhận. Không coi chúng là xe có thể nhấn lại. Đèn trước phải được xác định theo hướng cục bộ của prefab, không dựa vào mép trên hoặc dưới màn hình. 07 kiểm tra cụm đèn nào thực sự sáng lúc xe tiến và khi xoay. 03 dùng cùng tham số hiển thị đó ở trạng thái sẵn sàng. Đối chiếu cả khi các mesh khác che đèn.

### 8.2 Thông số để thử

- Bật/tắt đèn trong khoảng 80–120 ms. Khi chuyển sẵn sàng → chạy thì giữ nguyên cường độ đèn trước, không tắt một khung. Rung máy khoảng 0,3–0,6% cạnh ô trên phần thân, lệch pha nhẹ theo ID. So với bản hiện tại và giảm nếu khó đọc. Tuyệt đối không rung collider, ô logic hay vùng đích.
- Tăng tốc khi khởi hành và giảm tốc trước khi dừng trong khoảng 80–140 ms, điều chỉnh theo quãng đường. Không chạy easing về 0 tại mỗi ô trên một đoạn thẳng. Bám tiến độ theo chiều dài đường, xoay theo tiếp tuyến, giới hạn bo góc trong phần đường an toàn. Nếu góc hẹp có tường thì giữ đường cũ và chỉ làm mượt góc xoay.
- Khi đổi đích vì nhóm màu, nối lại từ vị trí và hướng hiện tại. Giữ tốc độ liên tục nếu đoạn kế tiếp cho phép. Không giật về tâm ô cũ. Khoảng dừng trước đường phải bao gồm cả đầu xe, tính trước quãng hãm. Không kéo xe ngược nếu vừa kịp vượt vạch.
- Không dùng nhiều đèn realtime hay thêm package để làm hiệu ứng này. Ưu tiên mesh/emission sẵn có, tài nguyên dùng chung, tái dùng xe ngang, biển và khói. Tính lại xe có thể đi khi trạng thái thay đổi. Không gọi tìm đường cho mọi xe trong mỗi frame, không tạo material mỗi khung.
- 06 quay hoặc lấy mẫu cùng đường đi ở 30 và 60 fps trong điều kiện thử được kiểm soát. So sánh bắt đầu, góc cua, dừng, nhả, dồn và restart. Giữ tốc độ hành trình tổng thể gần bản cũ khi không có giao thông. Nếu thay đổi đáng kể thì đo lại ngưỡng sao.

## 9. Công cụ Solver và Visual Replay

Giữ giá trị điểm cộng của công cụ hiện có. Giao thông chỉ làm thay đổi thời gian, không thay đổi tính hợp lệ của một nước đi. Khi thời gian chơi tiếp tục, mỗi lần đóng đường kết thúc hữu hạn và không có luật thua theo giờ. Với điều kiện hàng đợi luôn thông, mọi lời giải tĩnh vẫn thực hiện được bằng cách đợi. Vì thế không cần thêm thời gian vào không gian trạng thái Solver ở bản này. Nếu đợt sau có hạn giờ gây thua, va chạm hoặc thay đổi đường đi thật thì cần đánh giá lại.

### Cách chủ dự án tự kiểm màn 6

1. Mở đúng checkout tích hợp trong Unity. Vào **Tools → Park & Pop → Solver → Dashboard**, chạy **Solve All**. Kiểm danh mục có đúng sáu màn thật, không tính bốn thẻ chờ.
2. Chọn `level_06`, xem kết quả, số lệnh và chuỗi ID. Nếu giữ bản phác 18 xe thì mọi lời giải thắng có 18 lệnh. Kiểm lại bằng bộ luật đang dùng trong game và xuất CSV. Hết ngân sách hoặc hủy tìm kiếm là chưa kết luận, không ghi là vô nghiệm.
3. Chọn **Replay Solution → Play**. Quan sát lúc biển xuất hiện, xe trước vạch và lúc đi tiếp. Replay tự chọn theo nhịp riêng nên chưa chắc luôn có xe đúng vạch lúc đóng. Dùng fixture QA được đặt thời điểm chính xác cho trường hợp này.
4. **Pause** ở lúc đang chờ. Mọi tiến độ giao thông dừng. **Next Step** phải có thể tiến thời gian mô phỏng đến hết đợt cần thiết để hoàn tất một lệnh, rồi dừng tại ranh giới bước, không kẹt vì đồng hồ bị khóa. Thử **0,5×, 1×, 2×** với cùng hệ số cho chuyển động và giao thông. **Restart Replay** đưa lịch về đầu. **Stop** trả quyền về Editor.
5. So sánh hồ sơ trước và sau. Không có thao tác ghi tiến độ, kể cả khi tạm dừng, dừng giữa chừng hoặc reload. Nếu nội dung màn hoặc cấu hình trình diễn đã đổi, vô hiệu hóa bản replay cũ hoặc nạp đúng cấu hình mới có ghi rõ phiên bản. Không đóng gói công cụ Editor vào Web.

**Giới hạn.** Dashboard xác nhận giải được và số lệnh, không chứng minh thời gian tối ưu hay ngưỡng 3 sao. Không quy đổi số bước thành giây. Kiểm tra riêng tình huống cho phép nhiều xe chạy cùng lúc vì replay tuần tự có thể che lỗi tranh chỗ.


## 10. Bắt đầu trong Codex và Git

### 10.1 Chọn đúng nền

Từ checkout hiện có, 00 đọc `AGENTS.md`, `START_HERE.md`, tài liệu trong `Docs/` về kiến trúc, API, phân công, thiết kế, kiểm thử, hướng dẫn Solver, báo cáo và trạng thái Upgrade 02. Kiểm tra các lệnh chỉ đọc sau, đối chiếu tên nhánh thực trước khi chạy lệnh cần nhánh.

```shell
git status -sb
git worktree list
git branch -avv
git rev-parse HEAD
git rev-parse upgrade/02-integration
git merge-base --is-ancestor fabff2972ce8a3165bae25e278b90b01e81fde70 upgrade/02-integration
git diff --stat fabff2972ce8a3165bae25e278b90b01e81fde70 upgrade/02-integration -- Assets Packages ProjectSettings
```

- Xác minh HEAD dự kiến chứa toàn bộ Upgrade 02 và các sửa đổi đã được chấp nhận sau đó. Nếu develop đã chứa đủ thì dùng mốc phù hợp. Nếu chưa, lấy đầu nhánh tích hợp 02 đã kiểm chứng. Trường hợp squash hoặc đổi tên nhánh thì so cây nguồn và tài liệu. Không dùng commit Foundation cũ chỉ vì main đang trỏ vào đó.
- Tạo worktree tích hợp cục bộ riêng cho `upgrade/03-integration` hoặc dùng lại đúng worktree đó nếu đã có và sạch. Đưa tài liệu này vào đúng nhánh tích hợp và giao SHA đã chứa tài liệu cho các nhóm. Nếu tài liệu nằm ở checkout khác, sao chép riêng tệp mà không di chuyển hay làm mất thay đổi chưa commit.
- Mỗi task ghi song song có worktree/clone hoặc nhánh cục bộ riêng `upgrade/03-<task>` từ SHA đã tích hợp phụ thuộc. Kiểm tra tình trạng trước khi ghi. Không đổi nhánh dưới Unity của người khác, không reset, không dọn file của người dùng. Mỗi đường dẫn bao gồm .meta. Giữ GUID. Không tự push, phát hành hoặc nhập vào main/develop.
- Chỉ 00 tích hợp các task vào nhánh nâng cấp cục bộ khi có quyền theo quy trình repo. Nếu có quyền giao agent thì nhận kết quả, kiểm diff, xác nhận test, ghi SHA gốc và SHA tích hợp rồi mở task phụ thuộc. Nếu Codex không điều khiển được thread khác, không tự nhận đã gửi tin. Có thể thực hiện lần lượt trong cùng phiên theo đúng vùng phụ trách và quyền đã có, hoặc xuất prompt bàn giao khi bị giới hạn.
- Không mở nhiều Unity nặng cùng lúc. Test nhỏ theo task, giữ một lịch dùng Editor chung. Khi chưa cần Unity, có thể song song đọc hợp đồng, viết test thuần, chuẩn bị asset, thiết kế màn và rà soát tài liệu.

### 10.2 Quyền ghi dự kiến

Đường dẫn Unity dưới đây tính từ `Assets/_Game/`. Dùng tên và cấu trúc thực tại HEAD. Nếu cần vùng ghi ngoài quy định, 00 phối hợp đúng chủ sở hữu, không cấp hai nhóm cùng một file.

| Nhóm | Vùng ghi | Đầu ra |
|---|---|---|
| 00 Coordinator | Tài liệu điều phối trong Docs, AI_LOG.md và tài liệu chung đúng quyền | Hợp đồng, trạng thái, tích hợp, báo cáo. Không tự sửa AGENTS.md. |
| 01 Release | Builds/Upgrade03/<SHA> cục bộ | Bản Web chung, log, manifest, máy chủ thử. Không đổi thiết lập dự án khi chưa cần. |
| 02 Core Gameplay | Scripts/Domain, Scripts/Data, Tests/EditMode/Domain và Data | Chính sách sao, schema, validator, test. |
| 03 Presentation & UI | Scripts/Application, Presentation, UI, Scenes, Prefabs trừ Art | Phiên, lịch giao thông, chuyển động, lưu, HUD, sảnh, kết nối Replay. |
| 04 Level Design | Resources/Levels/level_06.json, Resources/Scoring, Docs/LEVEL_RESULTS.md | Màn 6, bảng giờ, cấu hình giao thông, dữ liệu hiệu chỉnh. |
| 05 Solver & Tools | Scripts/Solver, Editor/Solver, Tests/EditMode/Solver | Kiểm sáu màn và Replay. Phần runtime giao 03. |
| 06 QA | Tests/EditMode/Integration, Tests/PlayMode, Docs/QA_REPORT.md | Ma trận, fixture, bằng chứng độc lập, kiểm tra Web. |
| 07 Art & Asset | Editor/Art, Art/Generated, Prefabs/Art | Cặp đèn, nút co giãn, biển và xe đi ngang. Không thêm collider hay luật. |

## 11. Danh sách task và thứ tự tích hợp

P0 là tính đúng đắn của lượt, tiến độ, giao thông và khả năng chơi. P1 là yêu cầu trải nghiệm cần hoàn thành trước bàn giao. P2 là cải thiện bổ sung được ghi riêng nếu chưa thể xử lý. Trạng thái toàn bộ task khi tạo kế hoạch là **chưa thực hiện**.

| ID | Nhóm | Cần trước | Ưu tiên | Điều kiện nhận bàn giao |
|---|---|---|---|---|
| U3-00 | 00 | — | P0 | Đúng nhánh, quyền, SHA, tra vị trí thật và chốt hợp đồng thời gian, giao thông, lưu, dữ liệu, Replay. |
| U3-Q0 | 06 | 00 | P0 | Ghi mốc 02, ca hồi quy, đồng hồ giả và hai nhánh màn 6 dự kiến. |
| U3-C | 02 | 00 | P0 | Bộ chấm sao và cấu hình qua test biên, dữ liệu cũ, mặc định màn mới và lỗi. |
| U3-A | 07 | 00 | P1 | Có visual hai cụm đèn, khung nút, biển, xe ngang. Sinh lại an toàn. |
| U3-L | 04 | C | P0 | Thêm 06, sao sáu màn và lịch giao thông. Đối chiếu 01–05 không đổi. |
| U3-S | 05 | L | P0 | Solve All và kiểm lại sáu lời giải, CSV, chuỗi thua 06, màn thứ bảy thử ngoài bản phát hành. |
| U3-T | 03 | C | P0 | RunClock, Finishing, lưu v2 và chuyển hồ sơ. Kiểm được bằng dữ liệu thử. |
| U3-G | 03 | T, L | P0 | Biển, quyền qua vạch, chờ an toàn, xe ngang, nhả hàng và lịch lặp chạy được với hình tạm hoặc art thật. |
| U3-V | 03 | G, A | P1 | Đèn trước/sau, góc cua, hãm và nhả, khói và visual giao thông hoàn chỉnh. |
| U3-H | 03 | V | P1 | HUD, kết quả, thẻ 06, viền nút, dấu gạch, trạng thái đợi và kiểm tra cuộn sảnh. |
| U3-R | 03 + 05 | H, S | P0 | Visual Replay đi qua đủ sáu màn, điều khiển tốt khi đóng đường và không ghi hồ sơ. |
| U3-B | 04 + 06 | H, S | P1 | Đo và cân chỉnh nhịp đợt, ngưỡng sao. Ghi số mẫu và mức tin cậy. Chạy lại kiểm tra nếu thay dữ liệu. |
| U3-Q | 06 | Q0, R, B | P0 | Tích hợp đúng SHA, EditMode và Play Mode, kiểm hình ảnh, hàng đợi, focus và hiệu năng. |
| U3-W | 01 + 06 | Q, 00 duyệt | P0 | Một bản Web chung, Chrome và Edge kiểm trực tiếp cùng iframe, đủ bằng chứng. |
| U3-END | 00 | W | P0 | Công bố tình trạng thực, SHA, cách thử, ảnh/clip, sai khác, giới hạn và việc còn lại. |

**Phân bổ nếu còn một ngày 12 giờ.** Đây là ngân sách dự kiến theo thời gian trôi qua khi các nhóm có thể làm song song. 03 là nhóm có nhiều phần phụ thuộc nhất. Nếu tích hợp giao thông kẹt, ưu tiên sửa và dời giờ đóng gói. Không bỏ qua kiểm tra để giữ lịch.

| Thời gian dự kiến | Nhóm chính | Mốc kiểm |
|---|---|---|
| 0–0,5 giờ | 00 | Chọn nền, chốt hợp đồng, mở C/A/Q0. |
| 0,5–2 giờ | 02, 04, 05, 06, 07, 03 | Cấu hình và test, phác sân, chuẩn bị Solver, tài nguyên và rà soát handler thắng. |
| 2–4 giờ | 03, 04, 05 | Thử đồng hồ và hồ sơ trên 01, 05. Chốt bố cục 06 bằng Solver. |
| 4–6,5 giờ | 03, 06 | Chơi được một lát cắt hoàn chỉnh gồm cảnh báo, đóng, đợi, mở và tính giờ xe cuối. |
| 6,5–8,5 giờ | 03, 07 | Hoàn thiện animation, HUD, sảnh, kết quả và nút. |
| 8,5–10 giờ | 03, 05, 04, 06 | Replay, cân chỉnh và kiểm tích hợp. Xếp nối tiếp phần cần cùng Editor. |
| 10–12 giờ | 00, 01, 06 | Sau khi test đạt mới build, thử Web, tổng hợp. Chừa thời gian sửa lỗi hoặc ghi blocker có bằng chứng. |

Nếu gấp, cắt biến thể trang trí, hiệu ứng phụ, mở rộng thống kê và các kiểu xe tương lai trước. Không thu hẹp nhánh kiểm bảo toàn hồ sơ, lỗi kẹt, phần chấm điểm hay yêu cầu giao diện. Khi thiếu mẫu chơi thật, ghi ngưỡng tạm chứ không tuyên bố đã cân bằng.

## 12. Ma trận kiểm thử và nghiệm thu

Mỗi dòng cần ghi trạng thái `NOT RUN / PASS / FAIL / BLOCKED`, SHA, môi trường, thao tác, mong đợi, thực tế, đường dẫn bằng chứng và nhóm phụ trách. Chỉ đánh dấu đã chạy khi có kết quả. Dùng thời gian giả trong test biên để không phải đợi thật nhiều giây.

| ID | Cách thử | Kết quả cần thấy |
|---|---|---|
| T01 | Vào màn 6, xem 10 giây, bấm nền và xe bị chặn, rồi chọn hợp lệ | Trước lệnh đầu giờ là 0, không có biển. Một lệnh chỉ bắt đầu một đồng hồ. |
| T02 | Chạy cùng chuỗi thắng với bốn mốc 28,00 / 28,01 / 42,00 / 42,01 theo cấu hình mẫu | 3 / 2 / 2 / 1 sao. Thay cấu hình thì cập nhật test theo ngưỡng tương ứng. |
| T03 | Lấy mẫu 28,004 và 28,005 giây với T3 = 28 | Hiển thị lần lượt 28,00 và 28,01. Sao khớp số đã hiển thị. |
| T04 | Nhận lệnh thắng cuối ngay trước khi đóng đường, xe vẫn ở trên sân | Chưa lưu lúc hết xe logic. Chờ xong tới ô mới chốt. Kéo dài hiệu ứng ăn mừng không đổi điểm. |
| T05 | Thua, về sảnh khi đang đợi, restart trong lúc có biển hoặc khi đang chốt, nhận callback trễ | Không ghi điểm giả, không có biển, xe, cảnh báo hoặc sao từ phiên cũ. |
| T06 | Mở modal lúc xe ngang đi được nửa đường, đổi tab, quay lại, tiếp tục | Tất cả dừng đúng pha, không bù giờ, không chạy trong khi modal còn mở. |
| T07 | Nạp v1 đủ sao, tải lại v2, chơi 1 sao rồi 2 sao nhanh hơn | Vẫn 5/6 và 15/18 nếu chưa chơi 06. Sao lượt mới, sao cũ và kỷ lục thời gian hiển thị đúng. |
| T08 | Nạp v1 thiếu, v2 hỏng, ID 0, lỗi lưu, hồ sơ mới, vượt 05 và 06 | Không xóa v1 hay dữ liệu khác. Phiên còn dùng được. Mở khóa đúng theo hoàn thành. |
| T09 | Thử ở 4,999 / 5,000 / 6,999 / 7,000 giây với lịch mẫu | Mở / cảnh báo / vẫn cho vào / chặn xe chưa qua. Kiểm theo đầu xe, không theo click. |
| T10 | Có xe ở làn tới 7,3 giây và xe thứ hai sát vạch | Xe đầu thoát hết, xe sau chờ, xe ngang chỉ đi từ 7,3 đến 8,7. Không chồng hình. |
| T11 | Đường trống, không xe phải đợi, theo dõi tối thiểu ba đợt liên tiếp khi vẫn còn xe trên sân | Đúng lịch lặp. Không cộng phạt ảo. Không sinh chồng đợt. |
| T12 | Chọn nhiều xe từ hai lối, gồm một lối hẹp, trong thời gian đóng | Xe xếp an toàn, đứng sau vạch, không có khói mới khi dừng, tự đi đúng thứ tự khi mở. |
| T13 | Đỏ, Xanh, Đỏ khi xe Xanh đang chờ. Tiếp tục đến đủ bộ ba | Đổi đích đúng, dồn đúng sau ghép, không nhảy vị trí hay giữ ô ma. |
| T14 | Nhấn trùng, sát ngưỡng 120 ms, đầy bảy lệnh, thử chọn khi đường đóng | Giữ quy tắc nhận lệnh đã có. Không tăng lệnh khi bị từ chối. Đường đóng không tự gây thua. |
| T15 | Màn 3 chạy ID 0–5 rồi 8. Chạy lại 0–5 rồi 7 | Nhánh 8 ghép [0,5,8], còn [1,4,2,3]. Nhánh 7 thua do đầy bãi. Giữ cả test deadlock ban đầu. |
| T16 | Màn 6 chạy hai nhánh mục 4 với thời điểm vào làn khác nhau | Kết quả logic khớp đối chiếu dù thời gian khác. Không phát sinh nước đi từ xe ngang. |
| T17 | Dùng cùng chuỗi ở 30/60 fps và một frame dài vượt ranh giới đóng | Cùng thứ tự, không vượt vạch sai. Với cùng mốc input mô phỏng, thời gian không lệch quá một tick mô phỏng. |
| T18 | Các màu xe ở hai cỡ sân, đứng yên, đi được, chạy, chờ, đỗ | Chụp cặp ảnh trước/sau. Cả hai cụm đèn đọc rõ, khói đúng đuôi, không giật khi chuyển đi. |
| T19 | Kiểm sáu tham chiếu ở mục 7 trên màn rộng và hẹp | Không còn nhãn cũ, không còn hai mũi tên trên làn, giữ dấu đích. Mặt và bóng nút bo đều, không cắt chữ. |
| T20 | Sảnh mới, qua năm màn, qua sáu màn và đủ 18 sao. Thử chọn lại màn 1 trong iframe | Số thẻ, khóa, tổng và cuộn đúng. Chụp đầu danh sách, thẻ gợi ý và sau khi cuộn. |
| T21 | Solve All 01–06, chạy lại chuỗi cũ, thử fixture 07 rồi gỡ | Năm màn cũ vẫn 69 lệnh thắng, sáu màn là 87 nếu giữ 18 xe. Fixture thứ bảy tải được không sửa mã, không nằm trong gói. |
| T22 | Replay Pause, Next Step, Restart, Stop khi gặp xe ngang, ba tốc độ, tải lại mã | Không kẹt, không ghi hồ sơ. Thời gian mô phỏng đúng tốc độ, trạng thái cuối khớp Solver. |
| T23 | Màn thật, config trùng/sai/thiếu, màn mới không có luật giao thông | Báo lỗi có vị trí với cấu hình sai. Màn không bật giao thông chạy bình thường. Không rơi về sao theo bước. |
| T24 | Chrome và Edge, giữ chuột trên nền, đổi tab, nhả ở tab khác, về rồi rê lên xe | Không tự chọn, không tự khởi động đồng hồ. Đi qua nền rồi nhấn thật lần đầu thì nhận đúng một xe. |
| T25 | Web chơi từ đầu đến hết, tải lại cùng nguồn, thử thua và chơi lại, fullscreen, đổi kích thước | Tiến độ còn, không nhân đôi đồng hồ, đường và collider đúng, không có quản lý Replay trong player. |
| T26 | Đo cảnh 05 tĩnh như cũ và 06 khi nhiều xe chờ/đi. So với mốc 02 cùng điều kiện | Ghi trung vị, p95, khung dài, cấp phát và ảnh hưởng thực. Phân biệt số đo Editor và Web. Điều tra nếu giật thấy rõ. |

### Kiểm tra riêng đối với bản Web

- Trong giai đoạn viết task dùng test C# thuần, EditMode, Play Mode hoặc Editor phù hợp. Khi tập hợp xong mới chạy bộ tích hợp. Giữ mục đích test cũ, cập nhật các kỳ vọng đã thay có chủ ý như 5/5 thành 6/6 hoặc sao theo bước thành theo thời gian. Báo số ca thêm, đổi và lý do. Không bỏ ca lỗi để đạt số xanh.
- 00 duyệt một SHA đã qua kiểm tra. 01 tạo **một gói Web dùng chung** tại `Builds/Upgrade03/<SHA>/`, không thay RC. 01 và 06 dùng đúng cùng nội dung, ghi hash, Unity version, BuildReport, log Console, máy chủ HTTP và cách mở. Chỉ build lại khi có sửa đổi ảnh hưởng bản chơi cần xác minh, ghi nguyên nhân và SHA thay thế. Lỗi test, máy chủ, tài liệu hoặc chụp ảnh thường có thể thử lại trên gói cũ.
- Chrome và Edge ở trang trực tiếp và iframe cùng nguồn. Kiểm 640×308, 640×360, 1280×720, 360×640 và iframe 390×700. Chạy lại hai nhánh đổi tab, khi đồng hồ chưa bắt đầu và trong khi giao thông hoạt động. So cả v1 → v2 và tải lại v2 trên cùng origin thử.
- Kiểm chỉ có Gameplay và sáu màn thật, cấu hình đúng, không đưa Solver, Dashboard, test, fixture hoặc nút điều khiển Replay vào Web. So cảnh báo bộ nhớ đệm, shader, WebGL và lưu hồ sơ với báo cáo cũ. Không bỏ qua lỗi mới. Ghi rõ nếu chưa thử thiết bị thật, iframe khác nguồn hoặc host công khai.


## 13. Hồ sơ bàn giao

00 tạo `Docs/UPGRADE_03_STATUS.md` với 15 task tại mục 11. Ghi từng task theo trạng thái dự kiến, đang làm, chờ phụ thuộc, đã giao, đã xác minh hoặc bị chặn. Không đồng nhất trạng thái đã tạo code với đã kiểm thử. Mỗi nhóm gửi theo mẫu dưới, chỉ 00 cập nhật bảng tổng và AI_LOG.md.

```text
Task và nhóm
Nhánh, đường dẫn worktree, SHA gốc và SHA bàn giao
Phụ thuộc đã nhận
Tệp mới hoặc thay đổi và .meta
Điều đã triển khai
Lệnh kiểm tra, môi trường, số ca đạt, lỗi và ca chưa chạy
Log, XML, CSV, ảnh hoặc clip
Rủi ro, phạm vi chưa kiểm, đề xuất cho nhóm phụ thuộc
Thông tin thực tế để 00 ghi AI_LOG.md
```

Báo cáo cuối `Docs/UPGRADE_03_REPORT.md` cần có SHA nguồn, SHA sau tài liệu, trạng thái Git, bảng giờ đã dùng, ví dụ chuyển dữ liệu, chuỗi thắng/thua thực của 06, các lần đợi đo được, kết quả Solver, Replay, EditMode, Play Mode và Web. Kèm hướng dẫn mở localhost, bằng chứng đúng nơi và giới hạn kiểm thử.

**Bộ ảnh và clip nên giao cho chủ dự án**

1. HUD 7×7 và 9×9, cận hai đầu đường và bảy ô đỗ.
2. Một xe trước khi mở đường, vừa sẵn sàng, chạy, dừng trước vạch và đỗ. So cả đèn lẫn khói.
3. Clip một đợt hoàn chỉnh, có xe vừa kịp qua, xe phải chờ và xe được nhấn trong lúc chờ. HUD còn đọc được.
4. Kết quả 1, 2, 3 sao, một lượt phá kỷ lục và hồ sơ cũ đã mở 06.
5. Nút trên HUD, hai nút trong xác nhận, nút Chơi lại lớn, thẻ 06 và sảnh trong iframe hẹp.
6. Dashboard sáu lời giải, Replay ở pha chờ và ảnh hồ sơ không thay đổi sau Replay.

**Điều kiện dừng.** Không ghi đã hoàn thành nếu còn xe kẹt, giao thông chồng xe, điểm chốt sớm, mất hồ sơ, thao tác đổi tab chọn nhầm, thiếu màn 6 hoặc thiếu bằng chứng bắt buộc của bản Web. Lỗi tồn đọng khác nêu rõ tác động và cách tái hiện. Khi đã giao báo cáo, dừng để chủ dự án chơi thử. Không tự triển khai xe tải hoặc nâng cấp kế tiếp.

## 14. Prompt giao việc

### 14.1 Prompt đầy đủ cho 00 Coordinator

Sao chép nguyên khối dưới đây vào cuộc hội thoại Coordinator khi muốn bắt đầu triển khai. Việc gửi prompt cho phép dùng các lựa chọn đề xuất của kế hoạch làm mặc định thử nghiệm trong phạm vi nhánh nâng cấp.

```text
Bạn là 00 Coordinator của Park & Pop. Hãy triển khai Upgrade 03 theo toàn bộ Docs/CARMATCH_UPGRADE_03.md, từ U3-00 đến U3-END. Dùng tiếng Việt. Đọc AGENTS.md, START_HERE.md, hợp đồng, phân công, tài liệu thiết kế, kiểm thử, Solver, UPGRADE_02_STATUS và UPGRADE_02_REPORT trước khi sửa. Đối chiếu tên API và quyền thực với repo.

Kiểm tra git status -sb, git worktree list, git rev-parse HEAD và lịch sử tích hợp. Mốc nguồn Web 02 là fabff2972ce8a3165bae25e278b90b01e81fde70, sau đó còn commit tài liệu. Chọn nền thật chứa đủ Upgrade 02. Báo SHA, nhánh, trạng thái và kế hoạch quyền ghi. Dùng worktree riêng upgrade/03-integration. Bảo toàn mọi thay đổi đang có và đưa file kế hoạch vào SHA giao việc. Không reset, push, phát hành, đổi RC, R02, R03, BUF hay nhập vào main/develop.

Cho phép điều phối 01–07 và tích hợp kết quả task cục bộ vào upgrade/03-integration theo phân công. Nếu có khả năng điều phối trực tiếp thì tự giao, lấy kết quả, kiểm tra diff và bằng chứng, sửa lỗi trong đúng phạm vi rồi mở task tiếp theo theo dependency. Nếu không có khả năng gửi đến thread khác, làm tuần tự trong phạm vi quyền có sẵn, không báo đã giao khi chưa giao. Không giẫm vùng ghi, không chạy hai Unity nặng cùng lúc.

Chốt hợp đồng ở mục 3–6 trước khi tách việc. Từ bỏ chấm sao theo số bước. Chấm thời gian từ lần chọn được nhận đầu tiên đến khi xe cuối thực sự tới ô, gồm chờ giao thông, không gồm hiệu ứng kết quả. Giữ thành tích cũ và tách thời gian mới. Giữ luật 7 ô, nhóm màu, di chuyển đồng thời, bảo vệ đổi tab, Dashboard và Replay. Chỉ thêm một màn 6 có giao thông theo dữ liệu. Áp dụng đủ sáu tham chiếu UI, đèn trước và sau, chuyển động, biển và hàng đợi như tài liệu.

Lập Docs/UPGRADE_03_STATUS.md với đủ 15 task. Mở U3-C, U3-A và U3-Q0 sau U3-00. Điều phối tiếp theo bảng ở mục 11. Ưu tiên xác minh sớm xe cuối bị chặn bởi đợt ngang, chuyển hồ sơ v1 và hai nhánh ở lượt thứ bảy. Dùng ngưỡng và lịch mẫu làm điểm xuất phát, ghi rõ dữ liệu chơi thật hoặc còn tạm. Không tự tạo số liệu hay thay đổi luật ngoài phạm vi.

Chạy kiểm tra nhỏ theo task. Chỉ sau khi tích hợp và QA đạt mới giao 01 tạo một bản Web dùng chung cho Chrome và Edge, trực tiếp và iframe. Chỉ build lại khi đã sửa nội dung cần xác minh và ghi lý do. Không coi kết quả Upgrade 02 là PASS của đợt này.

Chỉ 00 cập nhật trạng thái chung, AI_LOG.md và Docs/UPGRADE_03_REPORT.md. Báo tiến độ theo mốc, tiếp tục các phần độc lập khi bị chặn. Chỉ hỏi tôi khi thực sự cần quyết định ngoài phạm vi hoặc có xung đột không thể tự xử lý an toàn. Kết thúc bằng SHA, nhánh, kết quả thật, cách mở bản Web, ảnh hoặc clip, ngưỡng sao, giới hạn và việc còn tồn. Sau đó dừng để tôi chơi thử.
```

### 14.2 Prompt ngắn theo nhóm khi cần bàn giao thủ công

Ghép khối chung với đoạn tương ứng. 00 điền mã task hiện được mở và SHA phụ thuộc mới nhất. Không mở toàn bộ task của một nhóm trước khi có đủ phụ thuộc.

```text
Park & Pop Upgrade 03. Nhận task <TASK> từ SHA <BASE_SHA> do 00 giao. Đọc AGENTS.md, START_HERE.md, Docs/CARMATCH_UPGRADE_03.md, Docs/API_CONTRACT.md, Docs/THREADS.md và tài liệu liên quan trong Docs. Kiểm tra branch, git status -sb và git rev-parse HEAD. Chỉ ghi đúng vùng mục 10, giữ .meta và GUID, không sửa tài liệu tổng, không tự merge, push hay build Web trừ khi nhận U3-W đúng vai trò. Kiểm tra theo mục 12. Trả báo cáo tiếng Việt theo mục 13, phân biệt đã làm, đã chạy và chưa xác nhận. Dừng ở phạm vi task được giao.
```

**01 Release · U3-W**

```text
Chỉ nhận SHA đã được 00 duyệt sau U3-Q. Đóng gói một gói Web, lưu log và hash, kiểm nội dung, cung cấp URL trang trực tiếp và iframe cho 06. Chạy đối chiếu Chrome và Edge, bảo vệ RC và không chép fixture, Solver hoặc Replay vào player. Ghi cảnh báo riêng với lỗi.
```

**02 Core Gameplay · U3-C**

```text
Làm chính sách thời gian và đọc cấu hình ở mục 3, 5, 6. Viết test biên, ID 0, trùng ID, sai đơn vị, cấu hình thiếu và mặc định cho màn mới. Bảo toàn MoveResolver, HolderRules và đường đi. Chuyển hợp đồng cùng fixture cho 03, 04, 05, 06. Không đặt đồng hồ hoặc giao thông trong luật puzzle.
```

**03 Presentation & UI · U3-T, U3-G, U3-V, U3-H, phần runtime U3-R**

```text
Thực hiện từng task do 00 mở theo thứ tự. T xử lý phiên, chốt khi tới bãi, focus, lưu v2. G làm máy trạng thái và quyền qua làn an toàn. V tích hợp đèn, chuyển động, xe ngang và biển. H làm HUD, nút, sảnh, kết quả, sáu ảnh tham chiếu và P2 cuộn. R nối Replay theo thời gian mô phỏng với 05. Giữ input đồng thời và kiểm rõ trường hợp mọi xe logic đã hết nhưng bãi chưa nhận xe cuối.
```

**04 Level Design · U3-L và U3-B**

```text
Dùng bản phác mục 4 làm điểm khởi đầu. Thêm đúng một JSON màn mới theo schema thật. Giữ 01–05 nguyên vẹn. Lập bảng giờ, lịch giao thông và chuyển cho 05 kiểm. Ghi ID thực cho chuỗi thắng, thua và kết quả chơi thử trong Docs/LEVEL_RESULTS.md. Khi nhận B, tách số đo thật với mô phỏng và thử từng phương án điều chỉnh một lần.
```

**05 Solver & Tools · U3-S và phần Editor U3-R**

```text
Xác nhận 01–06 bằng luật thật. Ghi 69 lệnh cũ và số lệnh 06 thực tế. Kiểm tra hai lựa chọn lượt bảy, dữ liệu màn thứ bảy cách ly, CSV và invalidation. Khi nhận R, phối hợp 03 kiểm Pause, Next Step khi đường đóng, Restart, Stop, tốc độ, không ghi hồ sơ. Không tuyên bố tối ưu thời gian từ số bước.
```

**06 QA · U3-Q0, U3-B, U3-Q, U3-W**

```text
Lập ma trận T01–T26 và đối chiếu hồi quy Upgrade 02. Ưu tiên điểm chốt khi xe cuối đang chờ, hồ sơ cũ, phân xử vào làn sát mốc đóng, hàng đợi trùng đường, thứ tự nhóm màu, nhả chuột ngoài tab và sảnh iframe. Đo độc lập theo từng SHA. Dùng gói Web của 01. Ghi NOT RUN cho ca chưa thử, phân biệt lỗi game và lỗi môi trường.
```

**07 Art & Asset · U3-A**

```text
Kiểm prefab theo hướng cục bộ. Cho phép 03 bật cùng cụm đèn trước như khi chạy và giữ đèn sau. Tạo khung nút co giãn có bóng, biển cảnh báo rõ ở cỡ nhỏ và một ô tô đi ngang phong cách đồ chơi khác màu xe puzzle. Tái sử dụng tài nguyên khi phù hợp. Không thêm collider, gameplay, package hoặc sửa scene. Giao tên neo, cách bật/tắt và bằng chứng giữ GUID sau hai lần sinh.
```

