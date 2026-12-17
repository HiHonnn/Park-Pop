# Checklist phát hành Park & Pop

Đây là các bước cần hoàn tất trước khi nộp. Chủ dự án duyệt riêng việc tích hợp vào `main`, công khai repository, triển khai Web và gửi bài. Chưa ghi nhận URL công khai.

## 1. Xác nhận nội dung

- [ ] Kiểm tra **Park & Pop** trên màn hình đầu, tiêu đề tab, nhãn canvas và chân trang Web. Dùng mẫu `PROJECT:ParkAndPop` và kiểm tra dấu & trên cả màn hình dọc và ngang.

- [ ] Kiểm tra diff trên `develop`. So sánh với SHA nguồn Web bằng `git diff --exit-code <SHA-nguon> HEAD -- Assets Packages ProjectSettings`. Nếu khác, chạy lại hồi quy, build và kiểm tra ZIP trên mã mới.
- [ ] Trong Unity 6000.3.10f1 mở `Assets/_Game/Scenes/Gameplay.unity`, thử xe bị chặn, click nhanh, Chơi lại giữa chuyển động, ghép ở ô thứ bảy, thua đầy khay, Màn tiếp và hoàn thành màn 6. Kiểm tra dấu tiếng Việt và khay ở cửa sổ nhỏ.
- [ ] Chạy Validate All Levels và Solve All Levels. Nếu thử Level Editor, dùng bản sao JSON ngoài Assets và Resources. Lưu dưới tên mới, nạp lại và giải. Không đưa bản nháp vào sáu màn phát hành.
- [ ] Tự chơi sáu màn. Ghi thời gian, số lần thử và nhận xét thực tế nếu có. Kiểm tra lý do chọn game, đánh giá độ khó, ưu tiên tuần tiếp theo và nhật ký AI trước khi nộp.

## 2. Duyệt quyền phân phối và riêng tư

| Thành phần | Nguồn đã xác minh | Cần duyệt trước khi công khai |
|---|---|---|
| Xe, vật liệu và prefab hình ảnh | Công cụ [tạo xe](../Assets/_Game/Editor/Art/CarMatchArtGenerator.cs) của dự án | Xác nhận cách cấp quyền cho tài nguyên và mã dự án. |
| Phông chữ của dự án | Font 235 glyph dựng bằng mã, tích hợp tại `b518532`. Có trường copyright, không có trường license hoặc URL license trong TTF. | Xác nhận quyền phân phối và nội dung ghi nguồn. |
| Universal 3D, URP, uGUI, Input System và các package | Template Unity, [manifest](../Packages/manifest.json) và [lock](../Packages/packages-lock.json) | Duyệt điều khoản và thông báo đi kèm từng thành phần, bao gồm tài nguyên hướng dẫn trong Assets/TutorialInfo. |

- [ ] Xác nhận nguồn và quyền phân phối mã, mesh, vật liệu, phông chữ của dự án, template URP, biểu tượng hướng dẫn và package Unity. Kiểm tra điều khoản của từng thành phần. Không gán giấy phép chung khi chưa được duyệt.
- [ ] Duyệt tên và email tác giả trong lịch sử Git. Kiểm tra đường dẫn máy trong `Assets/TutorialInfo/Layout.wlt`, tài liệu và các commit cũ. Nếu không muốn công khai lịch sử này, chọn phương án xuất bản riêng đã loại thông tin cá nhân. Không tự viết lại lịch sử.
- [ ] Quét lại **đúng cây và lịch sử sẽ công khai** sau khi sửa tài liệu. Kiểm tra không có thông tin xác thực, cấu hình riêng, Library, Temp, Logs, UserSettings, Builds, hồ sơ trình duyệt, báo cáo máy hoặc bản sao kiểm thử. Giữ Packages, ProjectSettings, .meta và sáu JSON màn chơi.

## 3. Gói Web và hosting

- [ ] So SHA-256 ZIP với báo cáo. Giải nén vào thư mục trống. Kiểm tra `index.html` ở gốc và bốn tệp trong `Build/` khớp mã băm. Không đưa mã nguồn, log hoặc trang thử iframe vào ZIP.
- [ ] Chọn host HTTPS cho phép giữ nguyên Brotli và đặt header theo phần mở rộng. Dùng HTTP để thử, không mở `file://`. Không nén hai lần, không trả trang HTML thay cho đường dẫn bị thiếu.

| Tệp | Content-Type | Content-Encoding của bản build |
|---|---|---|
| index.html | text/html | Không nén sẵn |
| *.loader.js | application/javascript | Không nén sẵn |
| *.framework.js.br | application/javascript | br |
| *.wasm.br | application/wasm | br |
| *.data.br | application/octet-stream | br |

- [ ] Sau khi được phép deploy, mở URL công khai trong cửa sổ riêng tư trên Chrome và Edge. Kiểm tra không yêu cầu đăng nhập, đủ năm tệp, đúng header, WASM hoạt động và không có lỗi chặn tải. Nếu nhúng, kiểm tra quyền fullscreen và chính sách iframe của host thật.
- [ ] Thử toàn bộ luồng thắng, thua, Chơi lại và Màn tiếp. Kiểm tra 360×640, 500×800, 640×360, 960×540, vào và thoát fullscreen, click ngay sau khi lấy lại focus. So cảnh báo console với bằng chứng cục bộ.

## 4. Repository và bài nộp

- [ ] Sau khi được duyệt, công khai đúng phiên bản đã chọn. Clone từ URL thật vào thư mục mới trong môi trường không đăng nhập. Xác nhận SHA hoặc đối chiếu nội dung nếu dùng bản xuất riêng, mở Unity và kiểm tra lại scene, test, sáu màn, font và prefab.
- [ ] Điền URL Web và repository thực vào README. Kiểm tra bốn câu trả lời, credits, 5–15 dòng nhật ký AI và giới hạn một trang. Thử lại cả hai liên kết khi không đăng nhập.
- [ ] Chủ dự án duyệt bản cuối và thực hiện nộp. Lưu xác nhận nộp. Mục tiêu sẵn sàng 12:00 ngày 18/12/2026, hạn 17:00 cùng ngày, GMT+7.
