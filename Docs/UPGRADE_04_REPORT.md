# Car Match · Upgrade 04 · Phương án A

**Đang kiểm chứng.** [Bảng tiến độ](UPGRADE_04_STATUS.md) · [Yêu cầu](CARMATCH_UPGRADE_04.md) · [Ma trận QA](QA_REPORT.md).

## Phạm vi và cách đối chiếu

Đợt này chỉ thay hình ảnh. U4-S, S01, S02, S03 và S04 đều **SKIPPED_BY_SCOPE**. Không đưa WAV, nút loa, âm mẫu hay ảnh tham chiếu vào trò chơi. Không nghe thử âm thanh. Giữ nguyên thời gian, luật, sáu màn thật, điểm sao, hồ sơ và Solver của 03.

- Nhánh `upgrade/04-integration` có nền `855804787585ec2c29eeeaedbe55aecefaaeab40`. Đã kiểm tổ tiên Web 03 `030010f42d5a6d8036e0461f804fa3229bd6d51a` và đối chiếu Assets, Packages, ProjectSettings. Không dùng kết quả chạy 03 thay cho nghiệm thu 04.
- Khi bắt đầu, thư mục giải nén không tồn tại. Đã đọc toàn bộ kế hoạch ở Docs của checkout chính, đưa riêng kế hoạch vào nhánh 04 tại b1b74c0 và dùng tám tệp đính kèm của người giao việc. Đã tập hợp bản sao trong `E:/VNGGAME/CarMatch/Builds/Upgrade04/Input/`. Bảng References.csv ghi kích thước và SHA-256 từng ảnh. Ảnh 01–03 cho thấy nền tối và tiêu đề lệch trên thẻ khóa, 04 cho thấy quầng vàng, 05 cho thấy nền sao kết quả, 06 cho thấy chữ sát HUD, 07 là vạch đỏ cũ, 08 là mẫu sọc.
- Bằng chứng của 00 ở `E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/`. Đường dẫn theo nhóm, ví dụ `Presentation/C`, tính từ `E:/VNGGAME/CarMatch-Presentation/Builds/Upgrade04/C`. Các tệp đo và bản thử thuộc Builds hoặc thư mục tạm, không đi theo Git.
- Bốn bản làm việc đầu tiên lấy cùng SHA 1c71353. HUD và phần vẽ thanh chắn có tệp riêng. Cả hai dùng cách dựng hình sẵn có. Đèn do bộ sinh Art quản lý. Phần cắt giới hạn trên xe giao thông.

## Cửa sổ hai đầu làn · U4-C

Đối chiếu 1c71353 → bec2a45, tích hợp d904307. Ở 1280×720, bản 03 bắt đầu với 1.673 điểm ảnh khác nền bên ngoài và còn 924 khi vào nửa xe. Lượt thử Slice đã che thân xe nhưng còn 381 điểm ảnh ở mốc nửa xe do bóng. Đã loại phương án này.

- Camera trực giao của sân chỉ nghiêng quanh X. BoardView lấy hai mép trong từ bounds của chính mặt đường. CrossingClip chiếu trước đỉnh của các phần cứng của xe ngang lên trục làn. Khi mép đi qua một bộ phận, cắt tam giác và nội suy pháp tuyến cùng UV, dùng lại bộ đệm mesh. Khi nằm trọn trong sân, trả về mesh nguồn. Có đường dự phòng cho hình trụ và hộp Unity nếu player không cho đọc mesh.
- Bóng tiếp xúc cắt cùng xe. Khi cần, bóng do đèn chiếu dùng mesh đổ bóng riêng cắt theo tia sáng. Sát mép, material riêng tắt pass DepthNormals để tránh SSAO tràn qua viền. Không dùng hai mảng màu phủ nền, không thay alpha hay tỉ lệ toàn xe. Giữ nguyên tọa độ theo tiến độ của 03, thời điểm đóng và mở do điều phối giao thông sẵn có quyết định.
- Unity Editor PC, Presentation/C/Before và C/Mobile. Dù tên thư mục là Mobile, log EDGES ghi **PC**. Có 56 cặp ảnh bật và tắt renderer ở cùng thời điểm, 28 mẫu theo chuỗi và 6 mẫu ép đường dự phòng. Tại 7,000000 s đóng, 8,400000 s mở trong lượt không phải chờ thông đường. Lượt xe cuối chờ đạt cùng 18,917684 s ở 30 và 60 Hz.
- Đo độc lập C04.csv, bỏ đúng 1 px sát biên. Tổng số điểm ngoài biên khác nền trong 56 cặp từ 21.357 còn 52 (15 trái, 37 phải), chênh kênh lớn nhất 1/255. Tại 390×648, cùng điểm (370,342) lệch từ F4E9D8 sang F5EAD8 ở cả hai bản ngay khi xe ở giữa đường. Xem control390.csv. Không gọi đây là chênh lệch bằng 0. Trong 10.067 điểm phía trong có độ tương phản gốc trên 60, không điểm nào biến mất. Có 1.889 điểm thay đổi trên 3 mức khi cắt và xử lý bóng. Ở giữa đường cả năm kích thước không có điểm tương phản cao đổi trên 3 mức.
- Các số trên là thử riêng C. Nghiệm thu trên hình tích hợp và gói Web được ghi riêng.

## Đèn, sảnh và thanh chắn

- Đèn · 38862af rồi 1b88fdc, tích hợp 8f9abc2. Tọa độ Z cũ của tâm quầng là 0,3305, mặt kính ở 0,373. Texture cũ đã có màu vàng. Dùng cùng neo cục bộ với kính, nâng mặt sáng 0,002 theo Y và giữ phần đuôi trên mesh riêng. Vật liệu kính xanh xám giúp đọc trạng thái tắt trên nền nhỏ. Không đổi đèn xe ngang. Xem ArtAsset/BeforeOn.png, AfterOn.png, AfterOff.png, AfterGrid112.png, VerifyFinal.log và AfterPixels.txt.
- Art kiểm năm màu × bốn hướng, rung, rẽ, chờ, phanh, đỗ và dồn. So ảnh màn 5 ở 640×308 khi chỉ tắt đèn trước, mỗi đèn của ba xe sẵn sàng có 5–6 pixel chênh ít nhất 20 mức ở một kênh RGB. Hai bảng băm Pass1.txt và Pass2.txt trùng nhau trên 84 tệp. Giữ nguyên 43 tệp meta cũ, 58 fileID và 83 giá trị minMaxState. Prefab đổi đúng ba tham chiếu. Prefab có sửa tay ở checkout develop được giữ riêng.
- Sảnh · 966b65f → 537b7cb. Hai hàng căn theo mặt nút, khóa đứng riêng. Sao vàng và sao rỗng dùng chung đường viền hình học, đổi màu viền và lòng. Bỏ kỷ lục, mục tiêu và nền sau sao trên thẻ. Popup giữ thời gian, kỷ lục, animation và sao của lượt vừa chơi. Huy hiệu tổng sao vẫn có nền. Thông báo dựa vào khoảng trống dưới bóng HUD. Xem UI/geometry.log và UI/compile.log.
- Thanh · a073cd7 → f02ef7a. ParkingBayView vẽ hai nhóm tam giác có cạnh chung, màu #E94D48 và #FFF9ED tại tâm vạch dừng, không thêm collider. Đo ngoại tuyến 125 chiều rộng lẻ từ 7 đến 255. Sân 9 cột dùng 42 đỉnh và 40 tam giác, chu kỳ 0,892 ô, góc khoảng 42°. Xem Stripe/Geometry.csv. Các phép đo ngoại tuyến chỉ kiểm hình học.

## Kiểm chứng bản tích hợp

**Hình trước** · QA/Q0/Before/Run01, ada3ca2 có cùng mã game với 8558047. Unity 6000.3.10f1 chạy 850 khung, 3.501 kiểm tra của công cụ chụp, 191 PNG khớp metadata, exit 0. Bảy hồ sơ gồm mới, qua một màn, hỗn hợp, qua năm, hồ sơ cũ, bảo lưu và hoàn tất. Trong lúc lập chỉ mục, UnityEditor.Search.SearchDatabase báo ArgumentOutOfRangeException ở Q0 và bản thử V. Stack nằm trong Editor, chụp ảnh và kiểm chứng vẫn hoàn tất. Đây là lần chạy công cụ ghi hình riêng, không cộng vào số test của Unity Test Framework.

**Hình sau** · 8f9abc2 đã có đủ thay đổi nhưng bản thử V/InitialMobile còn bóng phía trái ở 1280×720, chênh tối đa 8/255 tại mốc vào 25%. Đã dừng trước Web, lùi biên đổ bóng từ 0,08 lên 0,15 ô tại 3fb54e7 và tích hợp 65b0452. Chỉ đổi hằng số cho hình chiếu bóng và chú thích. So tệp Assets của 3fb54e7 và 65b0452 không có khác biệt.

- Presentation/V/Edges và V/WebQuality dùng cùng probe, 172 cặp mỗi cấu hình. Editor liệt kê chất lượng PC. Lượt thứ hai gắn Mobile_RPAsset tạm thời trong Play Mode, đã xác nhận pipeline thực trong Probe.log. Không đổi ProjectSettings. Mỗi lượt gồm 56 cặp tĩnh và chuyển trạng thái, 28 mẫu khung phim hai mép, 82 mẫu dày cách 4 ms và 6 ca ép primitive không đọc được. Biên lấy theo mặt đường từng khung. Không phát hiện phần thân, bánh, quầng hay bóng nhìn thấy ngoài sân. Độ lệch kênh ngoài biên cao nhất còn 1/255 ở cả hai lượt. Không xem là mọi pixel giống nhau.
- VFinal.csv so 56 cặp PC với 03. Còn 54 điểm khác ngoài biên (15 trái, 39 phải). Riêng sáu mốc 640×308 đều bằng 0. Không mất điểm nào trong 10.067 điểm tương phản cao phía trong. VMobileFinal.csv so Mobile RP trước và sau khi lùi bóng, giữ nguyên màu 10.354 điểm tương phản cao. Mẫu xe giữa làn cũng có sai khác một mức trên viền. Kết quả đã giữ riêng trong InitialPC, InitialMobile và hai thư mục đo lại.
- V/ui.log ghi ở 1911×870, bóng HUD kết thúc hàng 114, chữ bắt đầu hàng 125, sân từ 190. Ở 640×308, ba mốc tương ứng là 44, 49, 67. Thanh sọc chiếu khoảng 2,85 px, có hai hàng pixel rõ tại 640×308. Không tăng thêm vì xe đang đi sát vạch. Ảnh Draining và DrainingLarge cho thấy xe đi trước thanh, đèn và thân không bị sọc cắt.
- V/Edges/events.csv ghi xe cuối nhận lệnh tại 16,53 s, chờ ở 17,685715 s, đi tiếp ở 18,073399 s, đỗ ở 18,917684 s. Chốt 1.892 phần trăm giây tại 30 và 60 Hz. Không suy ra trạng thái thắng từ vị trí khuất của xe ngang.
- Dùng [bộ ảnh](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/index.html) và [thanh tua từng khung](file:///E:/VNGGAME/CarMatch/Builds/Coordination/Upgrade04/Frames.html) trên máy kiểm thử. Before.apng và U4-Full.apng có 87 khung ở 60 Hz. U4-Left.apng và U4-Right.apng dùng 14 và 15 khung ở 6 Hz. Đã so CRC và dữ liệu ảnh nén từng khung với PNG gốc. Clip lấy từ Unity Editor, không nội suy khung và không đổi tiến độ trong trò chơi.
