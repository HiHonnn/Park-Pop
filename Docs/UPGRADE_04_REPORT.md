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
