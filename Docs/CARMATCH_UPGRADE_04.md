# Park & Pop · Upgrade 04
## Sảnh, ánh sáng và giao thông ở hai mép sân

**Kế hoạch triển khai ngày 17/12/2026** · Unity 6.3 LTS 6000.3.10f1 · Web · 2.5D · Dùng cho 00 Coordinator và các nhóm 01–07.

**Đầu ra chính** là bản chơi giữ nguyên sáu màn, thẻ sảnh đọc được ngay, đèn trắng nằm đúng trên xe và xe ngang đi qua hai mép đường liên tục. Bộ 9 âm thanh đi kèm để nghe thử. Chỉ tích hợp khi chủ dự án chọn phương án có âm thanh ở mục 10. Tài liệu này chưa phải báo cáo hoàn thành.

### Cách dùng gói

1. Giải nén trọn gói vào `E:\VNGGAME\CarMatch\Builds\Upgrade04\Input` ở checkout chính. Kiểm tra ngay trong Input có tài liệu này, `GOAL.txt`, `References` và `SFX`. Nếu trình giải nén tạo thêm một thư mục con, 00 tìm trong Input. Không thả cả gói vào Assets.
2. Dán **một** lệnh trong `GOAL.txt` vào 00 Coordinator. Dùng A nếu chỉ muốn sửa hình ảnh. Dùng B nếu đồng ý thử cả 9 hiệu ứng trong game. Nếu Goal của Upgrade 04 đã chạy thì bổ sung chỉ dẫn vào cùng phiên, không mở hai tiến trình sửa chung tệp.
3. 00 chép riêng tài liệu vào `Docs/CARMATCH_UPGRADE_04.md` trên nhánh tích hợp và truyền đường dẫn tuyệt đối đến thư mục Input cho các nhóm. Builds cục bộ có thể không đi theo worktree. Nếu nhóm không đọc được thư mục này, 00 chuyển đúng các tệp cần thiết vào vùng Builds cục bộ của nhóm. Không đưa ảnh tham chiếu, demo âm thanh hoặc cả thư mục Input vào Git, Resources hay gói Web.
4. Nếu chỉ có tệp Markdown, mô tả dưới đây đủ chạy phần hình. Nếu đã chọn âm thanh mà thiếu WAV, báo cụ thể tệp còn thiếu và tiếp tục phần hình.

## 1. Căn cứ và phạm vi

Theo `UPGRADE_03_STATUS.md` và `UPGRADE_03_REPORT.md`, đợt trước đã xác minh cục bộ 15/15 task, 425/425 EditMode, 49/49 Play Mode. Sáu màn có 87 lượt trong sáu chuỗi thắng. Cả hai biến thể màn 7 thử có và không có giao thông đã chạy qua dữ liệu riêng. QA ghi nhận 24/24 ca đổi tab trên bản Web. Các số này thuộc Upgrade 03.

| Bằng chứng | Điều quan sát được | Hệ quả cho bản này |
|---|---|---|
| Ảnh 01–03 trong References | Thẻ đã thắng đang có ba tầng chữ và hình. Tiêu đề thẻ khóa lệch do khoảng dành cho icon. | Dùng hai hàng cùng tọa độ cho mọi thẻ. Tính tâm theo thân nút. |
| Ảnh 04 | Vệt sáng vàng cao hơn mặt đèn trắng của xe đỏ. | Kiểm tra vị trí đèn và quầng sáng theo hướng xe. |
| Ảnh 05–06 | Khối xanh đậm dưới sao ở kết quả. Câu hướng dẫn sát bóng HUD. | Chỉ bỏ nền hàng sao và chỉnh khoảng cách chữ. |
| Ảnh 07–08 | Thanh đỏ mảnh và mẫu barie có sọc trắng chéo. | Tạo hình thanh phản quang mới từ hình học hoặc sprite. Ảnh 08 chỉ để tham khảo kiểu sọc. |
| Clip 104454 tại 01:40 và 01:47 | Màn 6 dùng cùng khoảng dưới HUD cho hướng dẫn và cảnh báo. | Thay nội dung không làm nhảy sân. |
| Clip khoảng 01:48,10 và 01:49,43 | Xe trắng lộ ngoài mép trái khi vào và ngoài mép phải khi ra. | Cắt hình theo hai mép trong của mặt đường, gồm cả bóng. |

**Giữ nguyên** bố cục màn, 7 chỗ đỗ, ghép theo màu, quyền đi và chờ, ràng buộc 120 ms, bảy lệnh chờ, đồng hồ, tiến độ v2, chuyển v1, Solver Dashboard và Visual Replay. Không chỉnh `Stars.json`, `Traffic.json` hoặc sáu JSON màn thật. Ngưỡng sao vẫn tạm thời theo báo cáo, mục tiêu lần này là bỏ nhãn gợi ý. Không thêm màn, Garage, xe tải, nhạc nền hay hệ thống cài đặt lớn.

**Bốn lựa chọn mặc định để tránh sửa quá tay**

- Giữ huy hiệu tổng sao ở đầu sảnh, ví dụ 3/18, vì đây là bộ đếm chung. Chỉ bỏ nền sau ba ngôi sao trên thẻ và cửa sổ kết quả.
- Chỉ ẩn kỷ lục trên thẻ sảnh. Giữ thời gian lượt này, kỷ lục ở kết quả và dữ liệu đã lưu.
- Đổi hai đèn chiếu phía trước từ vàng sang trắng. Giữ đèn hậu và đèn phanh màu đỏ.
- Giữ biển tĩnh trước lệnh đầu. Không phát âm báo cho biển tĩnh. Cảnh báo động vẫn theo lịch hiện hành.

## 2. Sảnh và bảng kết quả

### 2.1 Bốn trạng thái thẻ

| Trạng thái | Dòng trên | Dòng dưới | Màu và tương tác |
|---|---|---|---|
| Đã qua | Màn N | Một hàng đúng ba sao. Ví dụ 1 sao là ★☆☆, 2 sao là ★★☆, 3 sao là ★★★ | Giữ phong cách sáng và bấm chơi lại. Nếu là thẻ đang chọn vẫn hiện sao thật. |
| Đã mở, chưa thắng | Màn N | ☆☆☆ | Giữ màu vàng gợi ý nếu đang được đề xuất. Bấm để chơi. |
| Màn thật còn khóa | Màn N căn giữa | Vượt màn trước, ví dụ “Vượt màn 2” | Giữ biểu tượng khóa bên phải, vô hiệu thao tác vào màn. |
| Chưa phát hành | Màn N căn giữa | Sắp ra mắt | Giữ khóa, không cộng vào tổng, không bấm được. |

Các ký hiệu sao trong bảng là minh họa. Khi lên hình, ưu tiên sprite sao hiện có hoặc hai biến thể cùng đường viền. Sao đạt màu vàng ấm có viền nâu vàng mảnh. Sao trống có lòng trong hoặc kem nhạt và viền xanh xám đậm đủ đọc trên cả nền vàng lẫn nền kem. Tránh ba chấm vàng khó phân biệt trên thẻ vàng. Không để nền tối, bóng hình chữ nhật hoặc ảnh nền có sẵn trong texture sao.

- Dùng chung một bố cục. Tâm tiêu đề và tâm hàng dưới nằm trên đường giữa theo chiều ngang của phần mặt nút, bỏ qua bóng dưới. Điểm khởi đầu theo chiều cao mặt thẻ là 30% cho tiêu đề và 68% cho hàng sao hoặc chú thích. Tinh chỉnh sau khi so ảnh.
- Dành lề trái và phải bằng nhau ở vùng tiêu đề. Neo ổ khóa vào góc phải trên như một lớp riêng, loại icon khỏi phép tính chiều rộng của hàng tiêu đề. Nếu còn chật, giảm cỡ icon hoặc tăng lề hai phía đồng đều. Không bù tay theo từng số màn. Kiểm “Màn 1” và “Màn 10”.
- Gỡ nhãn kỷ lục và mục tiêu khỏi layout, kể cả phần chiếm chỗ. Khi thẻ đổi từ khóa sang mở rồi sang thắng, cập nhật đủ icon, sao, chú thích, màu, trạng thái bấm và listener. Không để sót nội dung của lần hiển thị trước.
- Tách quyền chơi, trạng thái được đề xuất và thành tích. Lấy sao theo quy tắc sảnh v2 đang dùng, gồm sao bảo lưu. Không xem người đã thắng nhưng thiếu kỷ lục thời gian là chưa chơi.
- Giữ 10 thẻ mặc định với 6 màn thật, giữ thứ tự, nút Tiếp tục/Chơi lại, vùng cuộn và khả năng chọn màn cũ. Không viết cứng số 6 hoặc 10 vào logic danh mục.

### 2.2 Trong màn và sau khi thắng

- Tìm mọi chỗ tạo chuỗi “3 sao trong …” gồm thẻ, dòng hướng dẫn lúc mới vào, lúc chơi lại, chuyển màn và các biến thể cho màn hình hẹp. Bỏ riêng mục tiêu này. Không làm mất đồng hồ, đếm xe, nhắc giao thông, “Đợi xe qua”, “Đang đỗ…” hoặc thông báo lỗi lưu.
- Ở “Qua màn N!” và “Hoàn thành!”, đặt ba sao trực tiếp trên nền kem, bỏ tấm xanh đen phía sau. Giữ bố cục tiêu đề, thời gian, kỷ lục, nút và animation trao sao. Hiện số sao **lượt vừa thắng**. Sảnh có thể hiện số sao bảo lưu cao hơn. Không sửa kho dữ liệu để hai con số giống nhau.
- Kiểm đối tượng chứa nền trước khi gỡ. Nếu cùng đối tượng giữ anchor hoặc animation cho ba sao, chỉ bỏ thành phần vẽ nền. Không xóa nền toàn popup. Không ảnh hưởng nền tổng sao ở đầu sảnh.

## 3. Đèn xe trắng, đúng vị trí

07 kiểm prefab hoặc bộ sinh. 03 kiểm cách bật, đặt vị trí và xoay hiệu ứng trong runtime. Xác nhận nguồn gây lệch trước khi sửa. Ảnh chỉ cho biết hiện tượng, chưa kết luận nguyên nhân.

1. Chụp cận một xe đỏ đang tắt và bật tại cùng vị trí và góc. Tách lớp mặt đèn, lõi sáng và quầng để tìm phần nào bị lệch.
2. Mỗi đèn bám một điểm neo tại tâm mặt kính thật bên trái/phải trong hệ tọa độ cục bộ của cụm thân. Nếu thân có rung máy thì đèn đi theo cùng chuyển động. Dùng điểm gắn thật trên xe, tránh dịch xuống vài pixel màn hình vì khi xoay lệch sẽ tái diễn.
3. Thử lõi trắng trung tính #FFFFFF và quầng trắng dịu #F2F7FF, hạ độ sáng hoặc độ rộng quầng nếu xóa mất nét kính. Kiểm texture có sẵn màu vàng, màu material và màu do script gán lại khi xe chạy hoặc phanh. Không thêm đèn realtime cho từng xe.
4. Giữ các trạng thái cũ. Xe bị chặn không bật quầng sẵn sàng. Xe đi được, đang chạy và đang chờ dùng cùng điểm neo trắng. Khi đỗ thì tắt đúng pha. Không đổi vị trí cả xe, collider, camera, ô chọn hoặc điểm khói để chữa lệch đèn.
5. Kiểm bốn hướng, lúc rẽ, rung, chờ, dồn và các màu thân đang dùng. Mục tiêu ở ảnh phóng to là tâm lõi nằm trong phần giữa mặt kính. Ở 640×308 vẫn phân biệt được xe có thể đi và xe bị chặn. Nếu dùng generator, chạy hai lần, so GUID, fileID và reference. Đảm bảo lần sinh sau không phục hồi đèn vàng.

## 4. Màn 6 và mọi màn có giao thông

### 4.1 Hướng dẫn dưới HUD

Giữ câu “Xe tự đợi khi xe ngang đi qua. Bạn vẫn có thể chọn xe.” Dời nhẹ xuống. Với ảnh 06 rộng 1911 px, thử tăng khoảng trống dưới mép bóng HUD thêm 8–12 px theo tỷ lệ canvas. Đây là điểm bắt đầu để so ảnh, không phải số pixel cố định cho mọi thiết bị.

Dùng vùng giữa đáy HUD và đỉnh sân, giữ khoảng thở ở cả trên và dưới. Dùng chung căn lề cho “Sắp có xe chạy ngang”. Ở khung hẹp cho xuống tối đa hai dòng nếu cần. Chỉ khi thiếu chỗ mới dùng câu rút gọn “Xe tự đợi. Bạn vẫn chọn được xe.” Không để chữ đè lên xe hoặc làm sân nhảy khi thông báo biến mất. Không thay thời điểm hiện biển.

### 4.2 Thanh chắn đỏ trắng

- Thay nét đỏ mảnh bằng thanh ngang phẳng có sọc chéo đỏ và trắng ngà xen kẽ như ảnh 08. Thử đỏ #E94D48, trắng #FFF9ED, góc sọc khoảng 45°, hai màu rộng gần bằng nhau. Tránh họa tiết nhỏ dày gây rung trên Web.
- Đặt chính giữa vị trí vạch dừng cũ, phủ trong chiều rộng lòng đường. Khởi điểm dày 0,10–0,14 cạnh ô khi chiếu lên màn hình. Thử tối thiểu khoảng 3 px ở ảnh nhỏ nếu còn khe hở an toàn. Một cặp đỏ trắng dài khoảng 0,7–1 ô. Điều chỉnh số lần lặp theo chiều rộng, không kéo dãn một sọc dài.
- Ưu tiên dải hình học đơn giản hoặc sprite có họa tiết lặp, cắt gọn hai đầu. Không thêm collider, thanh vật lý hoặc animation làm người chơi hiểu sai thời điểm mở. Vạch bật khi ngừng cấp quyền qua đường, giữ trong lúc nhường cho xe ngang và tắt đúng khi đường mở lại. Giữ gạch ngang giữa đường và bảy ô đỗ.
- Nếu đầu xe đứng sát vạch, kiểm lớp vẽ để sọc không cắt lên đèn và thân xe. Nếu xe đang thoát lúc đóng, giữ nguyên quyền đi nốt.

### 4.3 Che hai đầu làn theo biên bản đồ

**Ý đồ cần đạt** giống nhìn xe đi qua một cửa sổ. Khi vào từ trái, người chơi lần lượt thấy mũi, thân rồi đuôi. Khi ra bên phải, mũi bị che trước, sau đó thân và cuối cùng là đuôi. Mọi điểm còn ở trong lòng đường giữ nguyên màu sắc, kích thước và độ rõ. Không làm mờ toàn xe, không thu nhỏ, không tắt cả xe khi tâm xe chạm biên.

| Khung mẫu | Phần xe phải nhìn thấy |
|---|---|
| Chưa tới mép trái | Không thấy gì trên nền ngoài sân |
| Vào khoảng 25%, 50%, 75% chiều dài xe | Lần lượt thấy khoảng một phần tư, một nửa, ba phần tư tính từ đầu xe |
| Giữa đường | Xe nguyên vẹn, chất liệu và độ sáng như bản 03 |
| Ra khoảng 25%, 50%, 75% | Còn tương ứng ba phần tư, một nửa, một phần tư phía đuôi |
| Đuôi vừa khuất | Không còn thân xe, bánh, bóng hay quầng sáng thừa bên phải |

**Cách triển khai theo renderer thực tế**

1. 03 tìm hai cạnh bên của phần mặt đường màu xanh, ngay phía trong khung viền. Dùng bố cục đã sinh và camera thực. Tránh lấy kích thước toàn canvas hoặc tọa độ cố định của màn 6. Vùng cắt chỉ tác động xe ngang, không cắt biển báo đang nằm ngoài sân.
2. Nếu xe là mesh 3D, 07 và 03 ưu tiên cắt từng điểm ảnh của vật liệu xe ngang theo hai mặt phẳng cố định của đường. Với trục ngang làn đã chuẩn hóa và gốc ở mép trái, tính `x = dot(positionWS - leftEdgeWS, laneRightWS)`. Chỉ giữ điểm trong khoảng `0 ≤ x ≤ laneWidth`. Trong shader có thể dùng `clip(min(x, laneWidth - x))`. Với góc camera khiến biên hình chiếu không trùng mặt phẳng đứng, dựng hai mặt phẳng theo tia camera qua hai mép hoặc tính trong tọa độ chiếu tương ứng.
3. Nếu thực tế là UI cùng mặt phẳng trong Canvas, có thể dùng vùng cắt hình chữ nhật chỉ chứa visual xe ngang. Nếu vật liệu 3D hiện tại khó mở rộng, thử hai vùng che theo biên có lớp vẽ giới hạn đúng xe ngang. Không đặt hai mảng màu nền lên cả sân, tránh mất biển, đè viền hoặc sai khi nền đổi.
4. Dùng chung giới hạn cho thân, kính, bánh, đèn, quầng, bóng giả và các phần phát sáng. Kiểm phần bóng thật và chiều sâu nếu renderer có dùng. Đừng sửa material dùng chung của xe người chơi. Chỉ cập nhật thuộc tính theo thay đổi layout/camera, không tạo material mới liên tục.
5. Xác minh vị trí xuất phát đủ khuất và đích đủ khuất. Nếu đường đi của visual hiện bắt đầu ở giữa mép, nội suy riêng vị trí hình từ lúc đầu xe vừa chạm mép trái cho đến khi đuôi vừa hết mép phải. Dùng đúng tiến độ đợt đang có. Không sửa lịch giao thông hoặc tạo một đồng hồ riêng để khớp hình.
6. Mở đường vẫn do bộ điều phối hiện hành quyết định. Không lấy việc renderer bị khuất làm tín hiệu cho xe người chơi qua. Kiểm xe cuối bị chặn trước khi thắng, pause/resume ngay biên, đổi kích thước và Restart giữa đợt. Không để khung đầu sau resume lộ xe ngoài bản đồ.

**Giữ chuẩn thời gian.** Màn 6 báo sau 5 giây chơi, báo 2 giây, đợi xe đã vào ra hết rồi xe ngang chạy 1,4 giây. Sau khi mở lại đủ 6 giây mới cảnh báo tiếp. Đo theo thời gian gameplay. Mốc 01:48 trong clip là thời gian bản quay, không phải thời điểm đặt trong JSON.


## 5. Bộ âm thanh đơn giản

Bộ đi kèm gồm 9 WAV mono, PCM 16 bit, 44,1 kHz. Các âm được tổng hợp riêng bằng sóng âm, âm bồi và nhiễu lọc. Không trích từ bản ghi hay game khác. Có thể thử cả bộ ngay, không cần tìm thêm nhạc. Bản nghe thử ghép từng âm với khoảng nghỉ, không mô phỏng âm lượng chồng trên Web.

| Mốc nghe | Tệp trong SFX | Dài | Phát đúng một lần khi |
|---|---|---:|---|
| 0,16 s | `ui_click.wav` | 0,102 s | Thực thi nút có hiệu lực, gồm Chơi, chọn màn, quay lại và xác nhận |
| 1,00 s | `car_select.wav` | 0,145 s | Game đã nhận một lệnh chọn xe hợp lệ |
| 1,90 s | `car_blocked.wav` | 0,222 s | Xe bị chặn thực sự và thực hiện động tác lắc |
| 2,85 s | `car_park.wav` | 0,136 s | Xe tới ô đích lần đầu, không phát khi dồn |
| 3,70 s | `match_three.wav` | 0,490 s | Hiệu ứng ghép ba bắt đầu, một âm cho cả nhóm |
| 4,85 s | `traffic_warning.wav` | 0,420 s | Bắt đầu cảnh báo động của một đợt, không phát theo từng nhịp nháy |
| 6,05 s | `traffic_pass.wav` | 1,400 s | Xe ngang thực sự bắt đầu đi khi làn đã thông |
| 8,05 s | `level_win.wav` | 1,340 s | Kết quả thắng được trình bày, kể cả khi hoàn thành màn cuối |
| 10,00 s | `level_lose.wav` | 0,930 s | Kết quả thua hiện ra |

**Nếu chỉ dùng sáu âm lúc đầu**, chọn nút, xe bị chặn, ghép ba, cảnh báo động, thắng và thua. Thêm tiếng lướt ngang để nhấn mạnh cơ chế màn 6. Tiếng chọn và đỗ bật sau cùng nếu cần thêm phản hồi. Tránh tiếng máy nổ lặp cho từng xe vì màn 5 có tới 24 xe. Không cần nhạc nền cho bản thử này.

### 5.1 Chỉ thực hiện khi chọn phương án B

- 00 xác nhận vùng ghi âm thanh của 03. Tận dụng cấu trúc sẵn có, nếu chưa có thì đề xuất `Assets/_Game/Audio/SFX/`, giữ cả .meta và danh mục tham chiếu. Chỉ import 9 tệp riêng, không import demo, không sửa Packages hay ProjectSettings. Nếu có âm cũ thì đối chiếu trước khi nối, tránh phát trùng.
- Dùng một lớp phát âm nhận sự kiện từ Presentation/UI. Giữ Domain, dữ liệu màn và Solver độc lập với AudioSource. Dùng tham chiếu clip, có thể thay clip mà không đụng luật. Thiếu clip thì bỏ âm đó và ghi cảnh báo một lần ở bản thử.
- Bắt đầu phát sau thao tác người chơi, thử nút Chơi đầu tiên trên trang mới mở. Không yêu cầu âm tự phát khi vừa tải. Đặt nguồn âm 2D, tắt tự chạy khi khởi tạo, không lặp. Có thể dùng PlayOneShot cho âm ngắn và một nguồn riêng cho tiếng xe ngang để hủy được giữa chừng.
- Chống phát đôi bằng khóa phiên và ID lệnh, ID bộ ghép hoặc ID đợt. Chỉ phát khi chuyển pha. Không phát do vẽ lại UI, focus, hover, input bị từ chối vì 120 ms hay đầy hàng chờ. Đừng phát thêm ui_click khi bấm lên xe.
- Khi ghép diễn ra cùng lần đỗ, ưu tiên âm ghép, giảm hoặc bỏ tiếng đỗ. Khi có kết quả ngay sau bộ cuối, giảm âm ghép hoặc phát nhạc thắng sau khoảng ngắn. Không trì hoãn chốt giờ hay chặn nút điều khiển vì âm thanh.
- Thử các hệ số gain tương đối ban đầu với clip mẫu. Chọn xe 0,30, đỗ 0,22, nút 0,45, bị chặn 0,40, ghép 0,60, cảnh báo 0,50, xe ngang 0,45, thắng/thua 0,60. Giới hạn các tiếng đỗ dồn, ví dụ gộp trong cửa sổ 80 ms. Nghe thực tế rồi cân lại. Không làm rơi âm cảnh báo vì có nhiều xe đỗ.
- Khi mở modal, ẩn trang hoặc mất focus, ngừng âm gameplay theo phiên. Nếu còn giữa đợt khi quay lại thì tiếp tục phù hợp hoặc bỏ phần âm đã qua, không phát lại nguyên đợt. Restart, về sảnh và đổi màn phải dừng nguồn âm cũ, xóa lịch chờ. Visual Replay mặc định im lặng.
- Đề xuất thêm đúng một nút loa bật/tắt gọn ở góc sảnh nếu bật B. Đặt ngoài hàng sao và vùng cuộn. Nếu đã có điều khiển âm thanh thì dùng lại. Lưu riêng lựa chọn âm thanh, không sửa schema tiến độ v2. Tắt phải ngừng cả âm đang phát. Không để nút che nội dung ở màn dọc.
- Web cần thử trên Chrome và Edge sau thao tác thật, cả trực tiếp và iframe. Phân biệt xác nhận đã gửi sự kiện, xác nhận có tín hiệu âm thanh và đánh giá nghe bằng tai. Thiếu lượt nghe tay thì ghi “Chờ nghe thử”. Tham khảo [Unity 6.3 · Audio in Web](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-audio.html).

## 6. Mốc Git và phân quyền

Báo cáo 03 ghi nguồn Web `030010f42d5a6d8036e0461f804fa3229bd6d51a` và commit báo cáo `90c4ba81823caa39d5e2813f55027a43f97e757c`. Sau báo cáo còn commit chốt bảng. Tại thời điểm bàn giao, nhánh tích hợp ở `C:/Users/hoang/.codex/worktrees/upgrade-03-integration/CarMatch`, ổ E còn là develop với hai asset chỉnh tay và tài liệu chưa theo dõi. Không suy ra HEAD hôm nay từ các mốc này.

```shell
git status -sb
git worktree list
git branch -avv
git rev-parse HEAD
git log -1 --format=%H --grep="^U3-END · chốt 15/15" upgrade/03-integration
git merge-base --is-ancestor 030010f42d5a6d8036e0461f804fa3229bd6d51a upgrade/03-integration
git diff --stat 030010f42d5a6d8036e0461f804fa3229bd6d51a upgrade/03-integration -- Assets Packages ProjectSettings
```

00 đọc AGENTS.md, START_HERE.md, API_CONTRACT, THREADS, TEST_CASES, QA_REPORT, UPGRADE_03_STATUS và UPGRADE_03_REPORT trong Docs. Kiểm tên nhánh thực trước khi chạy lệnh phụ thuộc. Nếu develop đã nhận đủ nội dung thì dùng mốc phù hợp, nếu chưa thì dùng đầu tích hợp 03 đã xác minh. Nếu có thay đổi mới, đối chiếu và giữ việc người dùng đã làm. Nếu đã có 04, tiếp quản đúng mốc thay vì tạo chồng.

Chỉ tích hợp cục bộ vào `upgrade/04-integration`. Tách worktree hoặc clone cho nhóm sửa song song. Không đổi nhánh dưới Editor đang mở, không push, reset, xóa file hoặc ghi đè asset chỉnh tay. Không nhập vào main/develop, thay RC, mở R02/R03/BUF hoặc phát hành. Chỉ một Unity nặng tại một thời điểm. Chỉ 00 ghi tài liệu điều phối và AI_LOG.md. Bảo toàn GUID, .meta và quyền theo repo. Đường dẫn dưới đây tính từ Assets/_Game.

| Nhóm | Công việc và vùng ghi |
|---|---|
| 00 Coordinator | Tài liệu chung, giao SHA và mẫu tham chiếu, so diff, tích hợp và tổng hợp chứng cứ. |
| 03 Presentation & UI | Scripts/Application, Presentation, UI, Scenes, Prefabs trừ Art. Nối hình ảnh, giới hạn làn và tùy chọn B. Một người tích hợp các sửa chung controller. |
| 07 Art & Asset | Editor/Art, Art/Generated, Prefabs/Art. Tài nguyên sao, quầng trắng, barie và phần vật liệu riêng của xe ngang. Chốt tên thuộc tính với 03 trước khi sửa. |
| 06 QA | Tests/EditMode/Integration, Tests/PlayMode, Docs/QA_REPORT.md. Ảnh cùng trạng thái, kiểm logic và kết quả Web độc lập. |
| 01 Release | Builds/Upgrade04/<SHA> cục bộ. Một gói dùng chung, log, hash, cách chạy qua HTTP. |
| 02 Core, 04 Level Design, 05 Solver | Không cần sửa mã hoặc dữ liệu. 05 hỗ trợ kiểm Replay nếu có lỗi. Báo cho 00 khi phát hiện phụ thuộc ngoài quyền ghi. |

## 7. Công việc và thứ tự

Khi bắt đầu, mọi task chưa chạy. Đánh dấu `SKIPPED_BY_SCOPE` cho S nếu chọn A. Không ghi PASS cho việc chưa làm. Giai đoạn 03 có chung tệp phải nối tiếp hoặc do một đầu mối thực hiện.

| ID | Nhóm | Phụ thuộc | Điều kiện giao |
|---|---|---|---|
| U4-00 | 00 | — | Chốt nền, tùy chọn A/B, renderer xe ngang, vùng ghi, nguồn ảnh và SHA. |
| U4-Q0 | 06 | 00 | Tạo hồ sơ thử, ảnh trước và mốc cùng pha để đối chiếu. |
| U4-A | 07 | 00 | Hai trạng thái sao, đèn trắng, thanh sọc. Kiểm lại generator. |
| U4-H | 03 | 00 | Thẻ sảnh, popup, bỏ nhãn trong game, khoảng trống dưới HUD. Tích hợp sprite sau A. |
| U4-C | 03 + 07 | 00 | Thử sớm hai mép làn ở 25/50/75%, chọn cách cắt phù hợp và kiểm phần bóng. Tách tệp hoặc cùng một người sửa. |
| U4-V | 03 | A, H, C | Tích hợp đủ visual vào scene và prefab hiện hành. Kiểm cả restart, resize và Replay. |
| U4-S | 03 | V | Chỉ B. Nhập 9 âm, liên kết sự kiện, giới hạn chồng âm, thử mute và focus. |
| U4-Q | 06 | Q0, V, S nếu chọn B | Ma trận mục 8, chạy lại các bộ tích hợp. Chuyển lỗi đúng nhóm rồi kiểm lại. |
| U4-W | 01 + 06 | Q, 00 duyệt | Một gói Web mới, hai trình duyệt, trực tiếp và iframe, ghi cả lỗi lẫn giới hạn. |
| U4-END | 00 | W | Cập nhật trạng thái, báo cáo, AI log và giao bản chơi thử cùng bằng chứng. |

**Thứ tự ưu tiên.** Chứng minh cắt biên trước khi làm chi tiết mỹ thuật. Song song với đó sửa thẻ và đèn. Sau khi gộp hình mới cân âm nếu chọn B. Ước lượng dành khoảng 3–5 giờ cho phần hình và kiểm Web, thêm khoảng 1–2 giờ nếu chọn B. Đây là ngân sách dự phòng, phụ thuộc loại renderer, thời gian Unity nhập tài nguyên và số vòng sửa. Nếu mốc thời gian bị vượt, báo nguyên nhân và tiếp tục đúng phạm vi.

## 8. Ma trận nghiệm thu

Mỗi ca ghi SHA, môi trường, trạng thái thực, bằng chứng và giới hạn. Dùng hồ sơ thử tách biệt. Ưu tiên ảnh trước/sau cùng viewport, cùng trạng thái và cùng mốc mô phỏng. Ảnh tham chiếu là yêu cầu của chủ dự án, không thay ảnh test sau sửa.

| ID | Cách kiểm | Phải đạt |
|---|---|---|
| V01 | Hồ sơ mới, chưa qua màn nào | 01 có ba sao rỗng. 02–06 khóa có điều kiện. 07–10 chưa ra mắt. Không lệch tiêu đề. |
| V02 | Tạo hồ sơ có 1, 2, 3 sao ở các màn khác nhau, thẻ tiếp theo mở | Đủ ba vị trí sao. Đồng nhất hai hàng, không kỷ lục, nền tối hay mục tiêu trên thẻ. |
| V03 | So “Màn 1”, “Màn 6”, “Màn 10” | Tâm vùng tiêu đề trùng tâm mặt thẻ trong sai số làm tròn 1–2 px. Icon không lấn chữ. |
| V04 | Thắng 03, thắng 06, chơi lại chậm hơn, hồ sơ đã nhập từ v1 | Popup không nền sao. Giờ và kỷ lục còn. Sao lượt mới và sao tốt nhất đúng mục đích. |
| V05 | Vào bằng sảnh, Tiếp tục, Màn tiếp, Chơi lại và sau reload | Không còn nhãn “3 sao trong” trong game. Đồng hồ trước lệnh đầu vẫn 00:00. |
| V06 | Vào 06, đợi trước lệnh đầu rồi tới cảnh báo động | Chữ có khe hở, không chạm HUD hay đè sân. Biển tĩnh và biển động đúng pha. |
| V07 | Cận xe tắt/bật, bốn hướng, rung, rẽ, chờ, đỗ và nhiều màu | Đèn trước trắng trùng mặt kính. Đèn hậu đỏ. Không còn lệch khi thân rung. |
| V08 | Quan sát lúc 6,99 s, 7,00 s, lúc chờ thông đường và mở lại | Thanh sọc rõ trong pha đóng. Không làm thay đổi thời điểm xe được qua. |
| V09 | Dùng đồng hồ giả đưa đầu xe vào 25/50/75% và ra 25/50/75% | Ở cả sáu ảnh, chỉ phần trong lòng đường hiện rõ. Không có bánh, quầng hay bóng ngoài biên. |
| V10 | Xem clip theo từng khung ở cả hai đầu, khung trước xuất hiện và khung sau biến mất | Không nhảy nguyên xe, không giảm alpha toàn xe, không mất biển, bóng ma hay thủng nền. |
| V11 | Đổi kích thước, fullscreen, mất focus, modal, restart giữa lúc xe đang ở mép | Biên cắt bám đúng bản đồ. Không chớp một khung sai. Không tự bấm sau đổi tab. |
| V12 | 06 nhận ID 0 1 2 3 4 5 rồi 8, lượt khác thay 8 bằng 6 | Chọn 8 ghép [0,4,8], còn [1,5,2,3]. Chọn 6 thua với 11 xe trên sân. |
| V13 | Thắng 06 với xe cuối đang đợi, chạy 30/60 Hz cùng mốc lệnh | Khớp giờ chốt và số sao của cùng kịch bản 03. Không chốt khi xe chỉ vừa khuất ở mép. |
| V14 | Solve All, Replay 06, Pause/Next lúc chờ, fixture 07 có và không lịch ngoài gói | Sáu màn thật vẫn thắng 87 lệnh. Replay không ghi hồ sơ, không cố định camera hoặc chiều rộng theo ID màn. |
| V15 | Sảnh 5/6, 6/6, 18/18, cuộn tay iframe và thử chọn màn 1 | Không cắt tên, không cướp cuộn tay, tổng sao và mở khóa đúng. |
| S01 | Chỉ B. Thử nút Chơi đầu và chọn xe hợp lệ, bị chặn, bấm quá nhanh | Đúng âm theo sự kiện, không lặp do hover hoặc click trùng. |
| S02 | Chỉ B. Đỗ liên tiếp, ghép, dồn, thắng, thua và chơi lại | Không có âm đỗ khi dồn. Mỗi nhóm và mỗi kết quả phát một lần. Không dội âm từ phiên trước. |
| S03 | Chỉ B. Biển tĩnh, cảnh báo, chờ thông đường, qua ngang, tắt tiếng, đổi tab | Không kêu ở biển tĩnh, cảnh báo một lần mỗi đợt. Tắt loa và tải lại đúng lựa chọn. |
| S04 | Chỉ B. Nghe thử trên Chrome, Edge và iframe sau tương tác, mở Console | Ghi rõ trình duyệt, tín hiệu thực, cảm nhận nếu đã nghe, lỗi mới hoặc phần chưa thử. |

**Gợi ý đo mép.** Với cùng góc máy, cô lập xe ngang bằng bản thử hoặc chụp cặp khung cùng thời điểm có và không vẽ riêng xe ngang. So vùng bên ngoài hai biên, bỏ tối đa một pixel khử răng cưa sát viền. Kiểm bằng mắt phần còn lại trong sân. Không so ảnh hai thời điểm khác nhau vì biển và xe người chơi có thể thay đổi.

**Điều kiện Web.** Dùng Editor và phép đo nhỏ trong quá trình làm. Sau tích hợp chạy EditMode và Play Mode, ghi các kỳ vọng chữ cũ thay đổi có chủ ý. 01 chỉ đóng gói sau khi 00 duyệt SHA. Chia sẻ một bản Web giữa 01 và 06, ghi hash, không thay RC. Chỉ đóng gói lại khi có thay đổi cần xác minh hoặc lần trước bị ngắt chưa có bản chạy. Kiểm Chrome và Edge trực tiếp và iframe cùng nguồn. Kiểm 640×308, 640×360, 1280×720, 360×640, iframe 390×700 có canvas 390×648 và fullscreen. Ghi rõ thiết bị thực và mô phỏng. So cảnh báo đồ họa, AudioContext và lưu với bản 03. Chặn bàn giao nếu có shader hồng, lỗi mới che sân, sai kết quả, kẹt xe, mất dữ liệu hoặc tự bấm sau đổi tab.

## 9. Báo cáo cho chủ dự án

00 cập nhật `Docs/UPGRADE_04_STATUS.md`, `Docs/UPGRADE_04_REPORT.md` và `AI_LOG.md` theo bằng chứng. 06 cập nhật `Docs/QA_REPORT.md`. Ghi SHA nguồn, SHA tài liệu, nhánh, mốc test, sự khác biệt, đường dẫn Web và lệnh mở host. Không lấy số pass 03 làm số pass 04.

Bộ hình bàn giao cần có một sảnh đủ bốn trạng thái, kết quả 1–3 sao và màn cuối, ảnh cận đèn trước/sau, thanh chắn lúc đóng, sáu ảnh ở hai mép cùng clip trọn đợt. Ghi rõ cách cắt đã chọn, có tích hợp SFX không, âm nào chưa nghe thử, các giới hạn còn lại. Sau báo cáo dừng để chủ dự án chơi thử.

## 10. Giao việc cho Coordinator

Bản đầy đủ trong `GOAL.txt` có hai lựa chọn độc lập. Chỉ chọn một. Nội dung dưới đây cũng dùng được khi chủ dự án đã chép riêng tài liệu vào Docs.

```text
/goal Triển khai Park & Pop Upgrade 04 theo Docs/CARMATCH_UPGRADE_04.md. Mặc định chọn A, chỉ sửa hình ảnh và giữ bộ âm mẫu ngoài game trừ khi tôi chỉ định B. Đọc kỹ mục 1–9. Xác minh nền Upgrade 03 đầy đủ, làm trên upgrade/04-integration cục bộ, bảo toàn thay đổi của tôi. Chủ động điều phối 03, 07, 06 và 01 theo dependency, chỉ dùng một Unity nặng tại một thời điểm. Tự kiểm, sửa và tích hợp trong phạm vi cho phép. Không dừng sau từng task. Không sửa luật, thời gian, dữ liệu màn, hồ sơ, main, develop hoặc RC. Không push hay phát hành. Chỉ tạo một bản Web dùng chung sau QA. Giao ảnh so sánh hai mép, đèn, sảnh và kết quả, báo cáo thật, cách mở game và giới hạn. Nếu gặp trở ngại, tiếp tục phần độc lập, ghi rõ các ca chưa chạy. Dừng sau U4-END.
```

