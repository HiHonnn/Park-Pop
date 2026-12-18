## Câu 1. Bạn chọn game nào, và vì sao?

Em chọn *Car Match – Traffic Puzzle* vì trò chơi có lối chơi đơn giản, dễ tiếp cận nhưng lại có nhiều tiềm năng phát triển và mở rộng.

Trong quá trình trải nghiệm, điều khiến em hứng thú là cách trò chơi kết hợp cơ chế tìm đường và ghép ba xe cùng màu với các cơ chế như Garage, Mystery Box (hộp bí ẩn) và những loại chướng ngại vật khác. Chỉ với một vài cơ chế bổ sung, trò chơi đã có thể tạo ra nhiều tình huống khác nhau, buộc người chơi phải thay đổi cách tư duy và lựa chọn chiến thuật phù hợp.

Từ đó, em bắt đầu nghĩ ra nhiều ý tưởng về những cơ chế mới có thể bổ sung vào trò chơi, cũng như cách kết hợp chúng với nhau để tạo ra những thử thách thú vị hơn. Một trong những ý tưởng đó là cơ chế xe chạy ngang mà em đã thử nghiệm ở màn 6 của *Park & Pop*.

Đây cũng là lý do em lựa chọn trò chơi này. Em muốn khám phá cách tạo ra sự đa dạng và chiều sâu cho các màn chơi từ những cơ chế đơn giản, đồng thời duy trì sự hứng thú của người chơi mà vẫn giữ được nét đặc trưng của lối chơi ban đầu.

## Câu 2. Bạn làm được gì, chưa làm được gì?

Em đã phát triển **Park & Pop**, một bản prototype hoàn chỉnh với 6 màn chơi, có thể trải nghiệm trực tiếp trên trình duyệt.

**Những gì em đã làm được**

- Hoàn thiện các cơ chế chính của trò chơi, bao gồm tìm đường, cho phép nhiều xe di chuyển đồng thời, sắp xếp xe vào bãi đỗ, ghép ba xe cùng màu và xử lý các điều kiện thắng, thua, chơi lại.
- Hoàn thiện giao diện, đồ họa 2.5D, hiệu ứng chuyển động, âm thanh và nhạc nền.
- Thiết kế 5 màn chơi với độ khó tăng dần và bổ sung màn 6 để giới thiệu cơ chế xe chạy ngang do em đề xuất.
- Xây dựng hệ thống chấm sao theo thời gian, lưu tiến độ và kỷ lục từng màn.
- Tách dữ liệu màn chơi khỏi mã nguồn, xây dựng các công cụ Level Editor, Solver và Visual Replay trong Unity Editor để hỗ trợ thiết kế, kiểm tra và cân bằng màn chơi.

**Những gì em chưa làm được**

- Số lượng màn chơi hiện tại còn hạn chế, chưa đủ để khai thác hết tiềm năng của cơ chế xe chạy ngang cũng như khả năng kết hợp giữa các cơ chế để tạo ra những thử thách đa dạng hơn.
- Em chưa xây dựng hệ thống hướng dẫn tương tác (Tutorial) để giúp người chơi mới làm quen với luật chơi và các cơ chế mới một cách trực quan trong quá trình trải nghiệm.
- Việc cân bằng độ khó và thiết lập các ngưỡng thời gian tính sao chủ yếu dựa trên quá trình tự chơi thử và phân tích dữ liệu. Em chưa có đủ dữ liệu từ người chơi thực tế để đánh giá mức độ phù hợp của từng màn chơi và điều chỉnh trải nghiệm một cách chính xác hơn.

## Câu 3. Màn 5 khó hơn màn 1 ở chỗ nào? Bạn tăng độ khó bằng cách nào?

Em thiết kế màn 1 để người chơi làm quen với luật chơi, còn màn 5 yêu cầu người chơi phải quan sát tổng thể và tính toán trước nhiều nước đi.

| Tiêu chí                           | Màn 1 | Màn 5 |
| ---------------------------------- | ----- | ----- |
| Kích thước sân                     | 5×5   | 9×9   |
| Số lượng xe                        | 6     | 24    |
| Số màu xe                          | 2     | 5     |
| Số xe có thể di chuyển ngay từ đầu | 6     | 3     |
| Sức chứa bãi đỗ                    | 7     | 7     |

Ở màn 1, tất cả các xe đều có đường ra và người chơi có thể chiến thắng với bất kỳ thứ tự lựa chọn hợp lệ nào. Ở màn 5, em bố trí các bức tường và xe chắn đường để tạo ra sự phụ thuộc giữa các nước đi, đồng thời tăng số lượng xe và màu sắc nhưng vẫn giữ nguyên sức chứa bãi đỗ.

Điểm em muốn nhấn mạnh là **hai xe cùng màu chưa chắc có giá trị chiến thuật như nhau**. Trong một tình huống ở màn 5, người chơi có thể lựa chọn giữa hai xe xanh lá. Một xe sẽ mở đường cho các xe tiếp theo để hoàn thành bộ ba, trong khi lựa chọn xe còn lại khiến màn chơi không còn lời giải dù người chơi vẫn có thể tiếp tục di chuyển.

Để cân bằng màn chơi, em đã sử dụng công cụ phân tích để khảo sát 225 phương án hoán đổi màu xe ở màn 5 và đánh giá theo ba chiến thuật.

| Chiến thuật                              | Tỷ lệ thắng màn 1 | Tỷ lệ thắng màn 5 |
| ---------------------------------------- | ----------------- | ----------------- |
| Chọn ngẫu nhiên xe hợp lệ                | 100%              | 2,99%             |
| Ưu tiên hoàn thành bộ ba                 | 100%              | 45,22%            |
| Ưu tiên hoàn thành bộ ba, sau đó tạo cặp | 100%              | 63,22%            |

*Các tỷ lệ trên được tính từ những chiến thuật giả lập, chưa phản ánh tỷ lệ thắng của người chơi thực tế.*

Em lựa chọn phương án hiện tại vì thử thách được phân bổ qua nhiều giai đoạn của màn chơi và cả ba lựa chọn mở đầu đều tồn tại đường thắng. Mục tiêu của em là để người chơi có thể cải thiện kết quả thông qua việc quan sát, tính toán và rút kinh nghiệm sau mỗi lần chơi.

## Câu 4. Nếu có thêm một tuần, bạn làm gì trước tiên?

Nếu có thêm một tuần, việc đầu tiên em muốn làm là tổ chức chơi thử với những người chưa từng trải nghiệm game. Em muốn quan sát cách họ đưa ra quyết định, những tình huống khiến họ gặp khó khăn và liệu họ có hiểu được nguyên nhân thất bại hay không. Từ đó, em sẽ điều chỉnh độ khó và trải nghiệm chơi trước khi mở rộng nội dung.

Tiếp theo, em sẽ phát triển thêm các cơ chế mới, bắt đầu từ cơ chế xe chạy ngang đã được giới thiệu ở màn 6. Em có thể thử nghiệm việc thay đổi tần suất, hướng di chuyển hoặc kết hợp với các chướng ngại vật khác để tạo ra những tình huống mà người chơi phải cân nhắc cả thứ tự lựa chọn lẫn thời điểm di chuyển.

Với mỗi cơ chế mới, em sẽ thiết kế màn chơi theo ba giai đoạn:

- **Giới thiệu:** Một màn đơn giản để người chơi tự khám phá và hiểu cơ chế.
- **Làm chủ:** Tăng dần độ phức tạp để người chơi học cách vận dụng cơ chế.
- **Kết hợp:** Phối hợp với các cơ chế đã có để tạo ra những thử thách mới.

Song song với đó, em muốn tích hợp khả năng phân tích tỷ lệ thắng của các chiến thuật khác nhau vào Solver Dashboard trong Unity Editor. Công cụ này hiện đã có thể kiểm tra lời giải và phát lại từng bước, còn phần phân tích độ khó đang được thực hiện riêng bên ngoài Editor.

Việc tích hợp sẽ giúp em đánh giá và điều chỉnh dữ liệu màn chơi có cơ sở hơn, đồng thời rút ngắn thời gian thiết kế và cân bằng các màn chơi trong tương lai.

## Nguồn âm thanh

- **Nhạc nền** · [Cozy Puzzle In-Game 1](https://opengameart.org/content/cozy-puzzle-in-game-1) của MintoDog, phát hành trên OpenGameArt theo [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/).
