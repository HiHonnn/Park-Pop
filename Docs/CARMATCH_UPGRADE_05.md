# Park & Pop · Upgrade 05 · Hộp thoại và âm thanh

**Kế hoạch triển khai cho Coordinator và các thread · 17/12/2026**  
Unity 6.3 LTS `6000.3.10f1` · Web · Tiếng Việt · Kế thừa Upgrade 04 phương án A

**Mục tiêu chơi thử** — Khi đang xếp xe, người chơi có thể tạm dừng để về sảnh, đọc nhanh hai lựa chọn và tiếp tục đúng lượt. Khi thắng, họ thấy số sao và thời gian của lượt vừa chơi. Khi thua, họ chọn chơi lại hoặc về sảnh trên cùng một hàng. Âm thanh giúp nhận ra xe nào vừa được chọn, lúc nào ghép ba và lúc nào đường sắp đóng.

**Trạng thái lúc bàn giao** — Đã chuẩn bị tài liệu và 9 WAV nguồn. Cần nhập vào Unity, nối sự kiện, chỉnh giao diện, nghe thử và kiểm Web. Các task U5 khởi tạo ở `NOT RUN`. Kết quả U4 chỉ dùng làm mốc so sánh.

## 1. Bắt đầu trong Codex App

1. Giải nén **CarMatch_Upgrade05.zip** ngay tại `E:\VNGGAME\CarMatch\` hoặc thư mục dự án đang dùng có sẵn `Assets`, `Docs`, `Packages`, `ProjectSettings`. Nếu Windows tự đề nghị thêm một thư mục mang tên ZIP, bỏ cấp đó. Cho phép gộp thư mục. Nếu trùng tệp thì giữ bản đang có để Coordinator đối chiếu.
2. Kiểm tra `Docs/CARMATCH_UPGRADE_05.md` và `Assets/SFX/ui_click.wav` nằm cùng cấp gốc dự án theo hai đường dẫn trên. Tám WAV còn lại nằm cạnh `ui_click.wav`. Không cần tải ZIP 04 hoặc chuyển WAV qua Builds. Có thể để Unity đóng tới khi 00 kiểm xong nhánh.
3. Mở thread **00 Coordinator**, dán toàn bộ khối `/goal` ở mục 10. Không cần tự chia prompt nếu Coordinator có công cụ điều phối. Không khởi chạy thêm cùng một task ở thread khác.
4. Khi người điều phối báo có bản Web, dùng mục 9 để kiểm nhanh. Nếu môi trường tự động không có đầu ra âm thanh, kết quả nghe thật sẽ được ghi riêng để bạn kiểm.

### 1.1. Mốc đã biết và phần cần xác minh

- Đọc `AGENTS.md`, `START_HERE.md` và các tài liệu hiện có trong `Docs` về phân công, kiến trúc, API, luật, test, QA, kế hoạch, trạng thái và báo cáo 04. Dùng yêu cầu U5 cho ba hộp thoại và vị trí SFX. Giữ lịch sử U4 nguyên vẹn.
- [Báo cáo 04](UPGRADE_04_REPORT.md) và [tiến độ 04](UPGRADE_04_STATUS.md) ghi nhận nhánh `upgrade/04-integration`, đã kiểm cục bộ 9 task, âm thanh U4-S được bỏ qua. Nguồn Web đã kiểm là `20c0d656169ff6cf81ec832ef21587625d8df3ec`. Mốc báo cáo là `ba27f9ed6a8bf0661767beb505b8ab6b695b948c`. Đây là hai mốc tra cứu. Phải đọc HEAD thực tế.
- Theo báo cáo, tại thời điểm chốt U4 chưa nhập vào develop hoặc main. U4 đạt 425/425 EditMode, 49/49 Play Mode, 134/134 kiểm tra mỗi trình duyệt, 24/24 đổi tab và 4/4 giữ tiến độ. Không dùng số cũ làm kết quả U5.
- Video ngày 17/12 cho thấy lúc khoảng 10,7 s có xe ngang, ở 21,4 s có trạng thái “Đợi xe qua”, tới 25 s mới hiện “Hoàn thành!” cùng kỷ lục. Đây là thời điểm trong video minh họa, không lập lịch âm theo các mốc này.
- Trong khung đầu, tổng là 17/18 và màn 6 có nền vàng. Khi kiểm sảnh có nút loa, xem thêm độ tương phản giữa sao và thẻ vàng. Ghi nhận nếu khó phân biệt sao đã đạt. Không kết luận lỗi lưu hoặc sửa quy tắc sao chỉ từ ảnh.

### 1.2. Phạm vi chốt

| Phần | Làm trong U5 | Giữ nguyên |
|---|---|---|
| Về sảnh giữa lượt | Dùng nền bo tròn của bảng thua, đổi nhãn và chia đều nút | Câu hỏi, lớp tối, xử lý tạm dừng, hủy và xác nhận |
| Thắng | Bỏ hai dòng phụ, thu gọn khoảng trống ở mọi mức sao và cả màn cuối | Tiêu đề, sao đạt được, thời gian thực của lượt, nút theo ngữ cảnh |
| Thua | Đưa hai nút lên một hàng, cùng kích thước | Nền làm mẫu, lý do thua thực và chức năng nút |
| Âm thanh | Nhập 9 WAV, nối sự kiện, điều chỉnh mức, kiểm trên Web | Không cần nhạc nền, tiếng máy lặp, thư viện hay dịch vụ ngoài |
| Điều khiển âm | Đề xuất mặc định một nút loa gọn ở sảnh, nhớ lựa chọn | Cách chọn màn, cuộn, số sao tổng, bố cục HUD trong màn |

Giữ nguyên sáu JSON màn thật, `Stars.json`, `Traffic.json`, thuật toán tính sao theo thời gian, dữ liệu kỷ lục, chuyển hồ sơ v1 sang v2, 7 ô, nhóm màu, thứ tự lệnh, giới hạn chờ, khoảng cách lệnh 120 ms, điều kiện thắng thua, camera, đèn, cắt xe và bóng, Solver Dashboard, Visual Replay. Không tạo màn 7, Garage, nhạc nền, bảng cài đặt mới hay chỉnh template Web trong đợt này.

## 2. Chuẩn bị nhánh và nhập gói đúng chỗ

**U5-00 · 00 Coordinator**. Trước khi sửa, ghi `git status -sb`, `git rev-parse HEAD`, `git worktree list` và lịch sử đầu nhánh liên quan. Đối chiếu SHA báo cáo, nguồn Web và các thay đổi sau báo cáo bằng `git merge-base --is-ancestor`, `git log`, `git diff`. Kiểm tra cả tệp chưa theo dõi. Không tự lấy develop cũ làm nền.

1. Chọn đầu nhánh chứa trọn U4 đã kiểm và các thay đổi hợp lệ mới hơn. Nếu tồn tại nhánh U5, kiểm tra tiến độ và tiếp quản đúng chỗ. Nếu chưa có, tạo `upgrade/05-integration` trong worktree riêng tại SHA đã xác minh. Ghi đường dẫn, nhánh và SHA. Khi lịch sử khác dự kiến, đối chiếu nội dung trước khi quyết định.
2. Gói có thể vừa được giải nén ở checkout chính trong khi U4 nằm ở worktree khác. Tệp chưa commit sẽ không tự đi theo nhánh mới. **Sao chép có chọn lọc** tài liệu này và chín WAV từ nơi giải nén vào đúng đường dẫn tương đối của worktree U5. Giữ bản gốc và mọi thay đổi cục bộ khác. Nếu đã trùng byte thì dùng lại. Nếu đích có nội dung khác, giữ cả hai ở vị trí an toàn ngoài Assets để so sánh và báo xung đột, không âm thầm thay.
3. Nếu Unity đã sinh `Assets/SFX.meta` hoặc `*.wav.meta` ở nơi giải nén, 03 kiểm GUID và tái dùng khi phù hợp. Ưu tiên GUID đã được Git theo dõi của tài sản có sẵn. ZIP không cấp GUID. Chỉ một người nhập lần đầu trong một checkout. Không để nhiều worktree tự sinh GUID khác nhau cho cùng clip.
4. 00 đưa riêng tài liệu vào Git, tạo `Docs/UPGRADE_05_STATUS.md`. 03 nhận quyền nhập `Assets/SFX` ở U5-I. 00 có thể chuyển thẳng chín WAV chưa commit tới worktree của 03 để Unity sinh đủ metadata rồi tích hợp commit nguồn hoàn chỉnh. Kiểm tra `git check-ignore -v` nếu WAV bị bỏ qua. Không đổi quy tắc Git toàn dự án chỉ để nhập gói.
5. Chốt commit gồm đủ 9 WAV, 9 metadata clip và metadata thư mục trước khi các nhánh cần âm thanh mở Unity. Kiểm tra nguồn bằng mục 4. Ghi SHA trong trạng thái. Các tài liệu báo cáo, ảnh và bản build ở ngoài Assets.

Nếu chỉ có file MD, tìm chín WAV đúng tên và khớp dấu kiểm tại các checkout liên quan. Nếu vẫn thiếu, làm tiếp phần UI, dịch vụ và test giả lập, ghi rõ clip thiếu. Không tạo clip câm để báo hoàn tất. Không đọc từ `Builds/Upgrade04/Input`, không phụ thuộc thư mục Downloads, ổ E hoặc đường dẫn máy cá nhân trong mã game.

## 3. Giao diện · U5-P · 03 Presentation & UI

### 3.1. Bảng dùng chung

Lần theo nơi tạo bảng thua trong scene, prefab hoặc mã dựng UI hiện tại. Chụp ảnh chuẩn trước khi chỉnh. Tái sử dụng đúng nền màu kem ấm, viền, bo góc, bóng, padding và chất liệu đang có. Nếu bố cục được tạo bằng mã, tách phần vẽ nền dùng chung và phần dựng hàng hai nút trong phạm vi UI. Nếu dùng prefab, ưu tiên dùng lại thành phần sẵn có. Không dựng thêm một hệ UI riêng.

- Với hộp xác nhận, bỏ hẳn nền trắng vuông cũ hoặc ảnh con dễ lộ bốn góc vuông sau khi bo. Chỉ đổi khung nội dung. Lớp phủ tối phía sau vẫn phủ toàn màn và chặn thao tác xuống sân.
- Với hàng đôi, tính theo vùng nội dung thực sau padding. `rộng mỗi nút = (rộng vùng nội dung − khoảng cách giữa hai nút) / 2`. Dùng một chiều cao chung. Chia đều phần dư, cho phép sai số tối đa 1 px sau làm tròn. Vùng bấm khớp hình vẽ, tách biệt, chữ căn giữa. Không tính chiều rộng từ độ dài tiếng Việt.
- Tận dụng khoảng cách của hàng đôi ở bảng thắng hiện hành. Co khung theo nội dung với khoảng đệm trên và dưới cân đối. Ở màn hẹp giảm lề và khoảng cách có giới hạn trước khi giảm chữ. Giữ hai nút cùng hàng, đủ dấu, không đè lên nhau. Kiểm UI sau khi font đã tải và sau resize.

### 3.2. Nội dung và hành vi từng bảng

| Trạng thái | Nội dung theo thứ tự từ trên xuống | Hàng nút |
|---|---|---|
| Bấm Sảnh trong lúc chơi | “Về sảnh và bỏ lượt này?” | Trái **Tiếp tục** vàng, phải **Về sảnh** bạc hà, chia đều |
| Thua do đầy bãi | “Thua rồi!” và “Bãi đỗ đã đầy.” | Trái **Chơi lại** vàng, phải **Về sảnh** bạc hà, chia đều |
| Thua do lý do khác | “Thua rồi!” và lý do thực hiện có | Cùng hàng nút thua |
| Thắng 1, 2 hoặc 3 sao | “Qua màn N!”, ba vị trí sao, thời gian lượt vừa xong | Giữ Chơi lại, Màn tiếp, Về sảnh theo bố cục U4 |
| Thắng màn cuối | “Hoàn thành!”, ba vị trí sao, thời gian lượt vừa xong | Giữ hành động hợp lệ của màn cuối, không tự thêm Màn tiếp |

**Chỉ đổi nhãn ở hộp xác nhận trong màn.** Không thay hàng loạt mọi chuỗi “Tiếp tục chơi” hoặc “Tiếp tục” trong dự án. Giữ nguyên thứ tự ưu tiên nút và đường quay về sảnh.

**Bảng thắng.** Gỡ cả nhãn, giá trị, dòng xuống hàng và phần chiều cao dành cho “Kỷ lục …” và “Nhanh hơn … giây để đạt 3 sao”. Kiểm tra mọi nhánh, cả vừa phá kỷ lục, bằng kỷ lục, chậm hơn và chưa có kỷ lục. Nếu label cũ kiêm thông báo lỗi lưu, tách thông báo lỗi ra. Giữ việc ghi hồ sơ. Đừng gỡ bộ định dạng thời gian đang dùng nơi khác.

Ví dụ ở ảnh màn 3, kết quả mong muốn là **Qua màn 3! → hai sao vàng, một sao rỗng → 00:23,71 → các nút**. Ở video màn cuối là **Hoàn thành! → ba sao vàng → 00:20,41 → các nút**. Các số này là dữ liệu minh họa. Luôn đọc kết quả vừa chơi, kể cả khi nhanh nhất là 00:14,08.

**Xác nhận khi có xe chờ.** Dùng lại cơ chế tạm dừng hiện tại. Bấm Tiếp tục khôi phục đúng đồng hồ, tiến độ xe và đợt giao thông. Bấm Về sảnh hủy đúng phiên. Không có lệnh chọn xe xuyên qua nền, không ghi thắng giả. Kiểm tra mở bảng nhiều lần và chuyển liên tiếp giữa bảng thắng và thua để tránh còn nút, dòng trống hoặc callback của lượt trước.

## 4. Âm thanh nguồn · U5-I · 03

Đường dẫn bắt buộc của từng WAV là `Assets/SFX/<tên tệp>`, tính từ root Unity. Dùng nguyên bộ tổng hợp riêng đã chuẩn bị cho U4, nay đưa vào U5. Cả 9 là WAV PCM 16 bit mono, 44.100 Hz. Dấu kiểm ở bảng là **16 ký tự đầu SHA-256** của byte WAV nguồn. Hệ số âm lượng là điểm bắt đầu đề xuất để nghe thử, chưa phải mức trộn đã nghiệm thu.

| Tệp | Giây | Hệ số | SHA-256 đầu | Phát tại sự kiện |
|---|---:|---:|---|---|
| `ui_click.wav` | 0,102 | 0,45 | `762cc0c4446110cb` | Nút hợp lệ thực thi một hành động |
| `car_select.wav` | 0,145 | 0,30 | `1841384df9f997d1` | Lệnh chọn được nhận, kể cả khi xe cần chờ |
| `car_blocked.wav` | 0,222 | 0,40 | `8687407f39bf4770` | Xe bị chặn thật sự bắt đầu lắc |
| `car_park.wav` | 0,136 | 0,22 | `77519aadead81189` | Xe tới ô đỗ lần đầu, không phát khi đổi chỗ |
| `match_three.wav` | 0,490 | 0,60 | `fb2c42133635940d` | Một nhóm ba bắt đầu biến mất |
| `traffic_warning.wav` | 0,420 | 0,50 | `648676819eb92a36` | Bắt đầu cảnh báo động của một đợt |
| `traffic_pass.wav` | 1,400 | 0,45 | `a272a76aba464805` | Xe ngang thật sự bắt đầu chạy sau khi làn thông |
| `level_win.wav` | 1,340 | 0,60 | `e8d9b42b99751090` | Bảng thắng xuất hiện, gồm cả “Hoàn thành!” |
| `level_lose.wav` | 0,930 | 0,60 | `ac9d5e24286d3a43` | Bảng thua xuất hiện lần đầu |

**Đối chiếu từ root worktree trong PowerShell**

```powershell
Get-ChildItem -LiteralPath Assets/SFX -File -Filter *.wav |
  Sort-Object Name |
  ForEach-Object {
    [PSCustomObject]@{
      Clip = $_.Name
      SHA256_16 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.Substring(0,16).ToLowerInvariant()
    }
  }
```

**Nhập Unity.** Kiểm tra clip nghe được, đầu đuôi sạch, đặc biệt âm rất ngắn khi nén Web. Bắt đầu với thiết lập nhập phù hợp clip ngắn của dự án, ưu tiên độ trễ thấp. Tránh tự thêm streaming hoặc loop cho hiệu ứng. Kiểm thời lượng sau import, giữ nguồn gốc. Không đưa bản demo ghép, ZIP, ảnh, tài liệu, DLL hoặc mã vào thư mục SFX.

**Liên kết vào bản Web.** Dùng danh sách 9 tham chiếu `AudioClip` được Unity serialize trên thành phần đã gắn vào scene hoặc prefab đi vào game. Có thể dùng catalog nếu dự án đã có, nhưng catalog cũng phải được scene hoặc prefab thực tham chiếu. Dùng tham chiếu Inspector hoặc công cụ Editor để điền một lần, lưu lại để checkout mới tự chạy. Tránh nạp theo đường dẫn ổ đĩa, quét thư mục, `AssetDatabase` lúc chạy hoặc `Resources.Load("SFX/...")`. Kiểm cả chín ô gán đúng clip riêng trước build. Khi thiếu một clip, bỏ qua âm đó an toàn, cảnh báo một lần trong môi trường phát triển và chặn nghiệm thu âm thanh.


## 5. Cách nối âm thanh · U5-S và U5-X · 03

### 5.1. Thiết kế nhỏ, tách khỏi luật chơi

1. Rà soát nơi nhận lệnh hợp lệ, chỗ bắt đầu lắc xe, sự kiện xe đến ô, ghép nhóm, giao thông và nơi hiển thị kết quả. Ghi bảng `tên sự kiện thực → tệp/hàm đang có → âm` trong báo cáo để đợt sau biết chỗ sửa. Tên lớp bên dưới chỉ là ví dụ.
2. Dùng một đầu nhận hiệu ứng, ví dụ `Play(SfxId id)` ở Presentation. Nếu cần test độc lập, cho phép thay đầu phát bằng bộ ghi sự kiện. Không đưa UnityEngine, AudioSource, thời lượng WAV hoặc trạng thái tắt tiếng vào Domain, Solver và dữ liệu màn.
3. Giữ một bộ phát hoạt động cho giao diện và phiên chơi. Tận dụng AudioListener hiện có, kiểm tra không bị thiếu hoặc trùng. Chọn nguồn 2D, bỏ Play On Awake và Loop. Tách tối thiểu đường phát UI và gameplay để mở hộp thoại vẫn bấm nghe được. Có thể dùng nguồn riêng cho giao thông và kết quả nếu cần ngắt độc lập. Dùng lại AudioSource, tránh tạo GameObject cho mỗi cú nhấn.
4. Phát âm ngắn theo sự kiện bằng `PlayOneShot` hoặc cơ chế tương đương đang có. Ưu tiên nghe rõ kết quả, ghép ba và cảnh báo khi chọn nhanh. Hạn chế tiếng đỗ nhỏ lấn âm chính. Chỉnh bằng hệ số trên từng loại âm sau khi nghe chuỗi dày, không tăng thời gian chờ xử lý gameplay để nhường chỗ cho âm.
5. Gắn và gỡ đăng ký đối xứng. Một đầu nhận cho mỗi loại sự kiện. Chỉ chống lặp trong phạm vi từng sự kiện thực, ví dụ `phiên + lệnh + loại âm`, `phiên + nhóm ghép` hoặc `phiên + đợt + pha`. Tái sử dụng định danh có sẵn. Xóa trạng thái khi kết thúc phiên. Không cấp phát bộ nhớ theo từng frame để kiểm tra âm.
6. Dùng đường phát giả lập cho EditMode và các bài kiểm đếm. Kiểm đường phát thật trong Play Mode và Web. Nếu dùng nhật ký chẩn đoán, giới hạn ở test hoặc chế độ phát triển. Không ghi hàng loạt mỗi frame trong bản người chơi.

### 5.2. Quy tắc tránh phát sai

| Tình huống | Kết quả |
|---|---|
| Chơi, chọn màn mở, Sảnh, Tiếp tục, Chơi lại, Màn tiếp, Về sảnh | Một click cho một hành động đã nhận. Tránh phát cả ở pointer down và onClick. Không phát khi rê chuột, bắt đầu cuộn hay nhấn màn khóa. |
| Nhấn xe đi được | Một tiếng chọn sau khi lệnh được nhận. Không thêm click UI. Xe chờ tới lượt hoặc chờ chắn đường vẫn chỉ có một tiếng chọn. |
| Xe không có đường ra | Một tiếng bị chặn khớp động tác lắc thực sự. Không tính là chọn thành công. Không dùng âm này cho lệnh quá nhanh, trùng xe đang chạy hoặc hàng chờ đầy. |
| Đặt trước ô, dịch xe xanh sang phải để nhóm hai xe đỏ, dồn sau ghép | Không phát tiếng đỗ cho xe bị dịch. Chỉ xe mới đỗ lần đầu mới có tiếng đỗ. |
| Xe đến tạo nhóm ngay | Ưu tiên tiếng ghép cho cả bộ ba. Nếu cùng lần xử lý đã xác định bắt đầu ghép thì bỏ tiếng đỗ của xe cuối. Chỉ phát ở một nơi, tránh ba âm ứng với ba xe. |
| Chốt kết quả khi xe còn chạy | Chờ bảng hiện lần đầu để phát thắng hoặc thua. Không phát sớm do hàng chờ đã biết trước kết quả. Không phát lại khi vẽ lại hoặc resize. |
| Mở hộp thoại, ẩn trang, đổi tab | Ngừng âm gameplay đang chạy, tiếp tục cho phép nút trong hộp thoại khi trang có focus. Khi ẩn trang, ngừng cả UI. Không phát lại phần đã qua, không dồn âm chờ khi quay lại. |
| Chơi lại, về sảnh, đổi màn | Hủy nguồn và lịch thuộc phiên trước, gỡ callback cũ. Giữ tiếng click hợp lệ của thao tác chuyển. Không lọt tiếng thắng, thua, xe hay cảnh báo sang màn sau. |
| Solver, Visual Replay, xem trước bằng công cụ | Mặc định im lặng. Không ghi tiến độ hay kích hoạt hiệu ứng game khi tua hoặc chạy test solver. |

### 5.3. Giao thông

Đọc lịch thật của màn. Với cấu hình U4 đang được giữ, đồng hồ chơi bắt đầu theo luật hiện có. Biển tĩnh trước lượt đầu im lặng. Lần cảnh báo động đầu ở giây 5 phát một âm. Đèn hoặc biển nhấp nháy không phát lặp. Khoảng giây 7 thanh chắn đóng. Nếu xe của người chơi đang trong làn, chờ làn thông. **Chỉ khi xe ngang bắt đầu di chuyển** mới phát `traffic_pass.wav` một lần. Âm này dài 1,4 giây, khớp chuyến hiện tại. Sáu giây sau khi mở lại mới có đợt cảnh báo tiếp theo theo lịch.

Đăng ký vào chuyển pha thật của hệ giao thông, không dùng bộ đếm phụ, kiểm `levelId == 6` hoặc so số thực bằng 5 và 7. Không điều khiển xe bằng thời lượng âm. Khi xe bị cắt tại mép theo U4, không phát lại vì một phần mesh vừa xuất hiện. Thử cả đợt có xe chiếm làn và đợt trống.

### 5.4. Bật tắt và lưu

Đề xuất mặc định bật hiệu ứng ở hồ sơ mới. Đặt một nút loa ở góc sảnh, ngoài tổng sao, danh sách cuộn và nút chính. Nếu đã có điều khiển tương đương thì dùng lại. Có biểu tượng loa và loa gạch chéo dễ phân biệt khi thu nhỏ, vùng bấm độc lập, nhãn “Tắt âm” hoặc “Bật âm” phù hợp hành động. Ưu tiên cách vẽ biểu tượng sẵn có. Không cần thêm gói icon.

- Tắt âm dừng ngay tất cả tiếng còn phát, kể cả click tắt. Bật lại có thể phát một click xác nhận, không phát bù. Menu và game cùng tuân theo trạng thái này.
- Lưu khi người chơi thay đổi bằng cơ chế tùy chọn riêng của dự án. Nếu cần khóa mới, dùng ví dụ `CarMatch.Audio.SfxEnabled.v1`. Không gộp vào `CarMatch.Progress.v2`. Khi đọc hoặc ghi tùy chọn lỗi, game vẫn chơi được. Không xóa hồ sơ.
- Không phát âm lúc tải trang. Dùng tương tác hợp lệ đầu tiên, ví dụ nhấn Chơi, rồi kiểm âm thực trên trình duyệt và trong iframe. Nếu click đầu bị môi trường chặn, không phát dồn lại. Kiểm các tương tác kế tiếp, ghi rõ trường hợp mất âm đầu. Không thay chính sách trình duyệt hoặc yêu cầu người chơi cài tiện ích.

## 6. Phân công và thứ tự tích hợp

00 chỉ tích hợp cục bộ trong nhánh U5 sau khi rà soát diff. Mỗi thread ghi SHA gốc, nhánh, worktree, file dự kiến và cách kiểm tra trước khi sửa. Mọi thay đổi Unity bao gồm metadata tương ứng. Giữ GUID đã có. Không chuyển branch dưới Editor của người khác, không dùng `git add .`, không reset, clean, xóa file tay, tự push, nhập main/develop, đổi RC hoặc mở R02/R03/BUF.

| Task | Chủ trì | Cần xong trước | Giao phẩm cụ thể |
|---|---|---|---|
| U5-00 | 00 | — | Xác định nền U4, gói nguồn, SHA và bảng trạng thái |
| U5-Q0 | 06 | 00 | Ảnh trước, trace chuỗi xe, hồ sơ thử riêng, vị trí test chữ cũ |
| U5-I | 03 | 00 | Đủ 9 WAV và metadata theo Git, checksum, Unity nhập được |
| U5-P | 03 UI | I và ảnh trước liên quan | Ba hộp thoại, màn cuối, so bố cục và vùng bấm |
| U5-S | 03 Audio | I | Đầu phát, ánh xạ clip, chống lặp, lưu thiết lập và test nhỏ |
| U5-X | 03 tích hợp | P, S | Nối sự kiện, slot clip, nút loa, xử lý phiên và kiểm Editor |
| U5-Q | 06 | Q0, X | Ma trận Editor, kiểm hồi quy, minh chứng và SHA đủ điều kiện Web |
| U5-W | 01 + 06 | Q và 00 duyệt SHA | Một bản Web dùng chung, kiểm Chrome/Edge, nghe hoặc ghi rõ giới hạn |
| U5-END | 00 | W hoặc đã xác định phần bị chặn | Báo cáo thực tế, trạng thái từng task và hướng dẫn chơi thử |

**Ranh giới ghi**

- **00 Coordinator** ghi `Docs/CARMATCH_UPGRADE_05.md` khi đưa vào repo, `Docs/UPGRADE_05_STATUS.md`, `Docs/UPGRADE_05_REPORT.md` và `AI_LOG.md`. Không sửa AGENTS hoặc báo cáo U4. Dùng `NOT RUN`, `IN PROGRESS`, `READY FOR QA`, `VERIFIED`, `BLOCKED`, `PARTIAL`. Tách trạng thái âm được gọi, âm có tín hiệu ra và âm đã nghe.
- **03 Presentation** ghi trong `Assets/_Game/Scripts/Application/`, `Scripts/Presentation/`, `Scripts/UI/`, `Scenes/` và `Prefabs/` trừ `Prefabs/Art/` dưới `Assets/_Game/`. Đợt này bổ sung `Assets/SFX/` và `Assets/SFX.meta`. Chỉ 03 tích hợp X ghi scene hoặc prefab chung khi P và S chia việc. Ghi file âm thanh vào đúng thư mục, mã xử lý vào vùng Scripts hiện có.
- **07 Art** chỉ tham gia nếu cần hình loa mới. Dùng vùng Art theo THREADS, bàn giao hình cho 03, không tự sửa HUD hay scene. **02, 04, 05** không cần thay đổi mã hoặc dữ liệu. Có thể hỗ trợ đọc hoặc xác nhận luật.
- **06 QA** giữ `Assets/_Game/Tests/EditMode/Integration/`, `Assets/_Game/Tests/PlayMode/` và `Docs/QA_REPORT.md`. Ảnh, log thử và hồ sơ giả ngoài dữ liệu phát hành. Nếu có test cũ nằm ngoài vùng ghi, chuyển đề nghị tới đúng chủ sở hữu.
- **01 Release** build vào `Builds/Upgrade05/<SHA>/` ở checkout Release. Báo cáo hash, đường chạy, lệnh và log. Builds chỉ dành cho đầu ra, bằng chứng và tệp tạm. Không làm nguồn âm. Không sửa Packages, ProjectSettings, template hoặc thêm plugin để vượt lỗi thử nghiệm.

**Tiết kiệm tài nguyên.** Q0 và chuẩn bị nhập I có thể làm song song về tài liệu. Chỉ mở một phiên Unity nặng tại một thời điểm. P và S có thể tách nếu khác file và cùng nền sau I. Khi tranh chấp scene, prefab hoặc cùng lớp UI, cho 03 làm tuần tự rồi hợp nhất ở X. Nếu không gọi được thread từ phiên hiện tại, Coordinator thực hiện từng phần theo đúng quyền được giao, không giả lập báo cáo từ thread chưa chạy.


## 7. Ma trận nghiệm thu · 06 QA

Chạy kiểm tra tập trung trong lúc sửa. Đến U5-Q chạy đủ EditMode và Play Mode trên cùng mã tích hợp. Đối chiếu U4, giải thích chênh lệch số lượng, lỗi và skip. Chỉ cập nhật kỳ vọng cũ liên quan trực tiếp đến nhãn, bố cục hoặc âm mới. Thay kiểm tra chuỗi đã xóa bằng kiểm tra vắng mặt, thời gian hiện tại và dữ liệu lưu. Không gỡ test kỷ lục ở lớp dữ liệu.

| ID | Thao tác | Kết quả quan sát được |
|---|---|---|
| P01 | Chụp xác nhận và thua trên cùng canvas | Nền kem, độ bo, viền và bóng khớp. Không có góc trắng vuông hoặc lớp thứ hai. Nền ngoài vẫn tối. |
| P02 | Xác nhận ở 1280×720, 640×308, 390×648 và resize | Chỉ có Tiếp tục và Về sảnh, đúng màu, cùng hàng, chênh chiều rộng và cao tối đa 1 px. Bấm cạnh trong và ngoài không trúng nhầm nút. |
| P03 | Đang chạy hoặc đang đợi, mở xác nhận rồi Tiếp tục, thử lại với Về sảnh | Tạm dừng và khôi phục đúng. Hủy phiên trở về sảnh an toàn. Không lệnh xuyên nền, không đổi thành tích. |
| P04 | Thua đầy bãi và thua do hết nước nếu có fixture | Giữ đúng lý do. Chơi lại bên trái và Về sảnh bên phải, cùng chuẩn kích thước P02. Cả hai hoạt động. |
| P05 | Thắng 1, 2, 3 sao, có/không phá kỷ lục, gồm màn cuối | Vẫn đủ ba vị trí sao. Đúng thời gian lượt. Không thấy “Kỷ lục” hoặc “Nhanh hơn”, không hở hàng trống. Không có Màn tiếp sai ngữ cảnh. |
| P06 | Thắng nhanh, chơi lại chậm hơn, tải lại cùng hồ sơ | Bảng hiện thời gian mới. Dữ liệu tốt nhất, sao đã đạt và quyền mở màn vẫn đúng luật. Thử hồ sơ chuyển từ v1 và hồ sơ v2. |
| S01 | Kiểm fresh worktree sau import, đối chiếu hash và tham chiếu | 9 clip đúng tên, đúng file, GUID ổn định, không Missing, không sinh bản sao trong Resources. |
| S02 | Nhấn Chơi, cuộn, nhấn thẻ khóa, chọn màn, thực thi một nút hai lần tách biệt | Một âm mỗi hành động được nhận. Không âm cho hover, cuộn, thẻ khóa hoặc render lại. |
| S03 | Màn 5 thử xe thứ hai ở cột giữa khi còn bị chặn, sau đó giải phóng và chọn lại | Một tiếng chặn cùng lắc, khi thông chỉ có tiếng chọn cho lệnh được nhận. |
| S04 | Click đúp, lệnh dưới 120 ms, chọn trùng, thử khi hàng chờ đầy | Số tiếng chọn bằng số lệnh được nhận. Không tiếng chặn sai hoặc click UI đi kèm. |
| S05 | Chọn đỏ, xanh, đỏ. Cho xe đến, sau đó ghép và dồn | Xe xanh dịch phải, xe đỏ mới được xếp cạnh xe đỏ cũ. Không tiếng đỗ của xe bị dịch, một tiếng ghép mỗi nhóm. |
| S06 | Màn 6, đợi trước lệnh đầu. Quan sát hai chu kỳ gồm một lần phải chờ làn | Trước lượt im lặng. Mỗi đợt đúng một cảnh báo và một tiếng xe vào lúc xe đi thực. Không lặp theo nháy hoặc mép cắt. |
| S07 | Cho xe cuối đợi qua đường, rồi kiểm thắng. Làm lại với thua | Không phát kết quả lúc “Đợi xe qua”. Một âm đúng khi mỗi bảng xuất hiện, kể cả Hoàn thành. |
| S08 | Mở xác nhận giữa cảnh báo và giữa xe chạy, đổi tab, trở lại, Chơi lại, Về sảnh | Không phát lại đợt cũ, không tiếng sót phiên trước, thao tác dưới hộp thoại bị chặn. |
| S09 | Bật, tắt, vào màn, ghép ba, hoàn thành, tải lại rồi bật lại | Tắt dừng âm ngay, giữ sau reload cùng hồ sơ. Bật lại nghe hành động kế tiếp. Sao, tiến độ, thời gian không đổi do chỉnh loa. |
| S10 | Chuyển cảnh hoặc chơi lại 10 lần rồi chọn một xe | Không nhân số listener, nguồn và callback. Một âm cho một sự kiện. Không rò âm hoặc ngoại lệ. |
| S11 | Thử tham chiếu thiếu trên fixture biệt lập, khôi phục trước build | Có chẩn đoán, không kẹt game, phần còn lại chạy. Xác minh lại đủ 9 clip ngoài fixture. |
| R01 | Màn 6 nhận ID 0, 1, 2, 3, 4, 5, 8. Lượt khác thay 8 bằng 6 | Trường hợp 8 ghép [0,4,8], còn [1,5,2,3], không âm thua. Trường hợp 6 thua, còn 11 xe trên sân, một âm thua. |
| R02 | Dashboard Solve All và Visual Replay màn có giao thông, pause và next | Theo mốc U4 vẫn giải 6/6 với 87 lệnh ở chuỗi chuẩn. Replay im lặng và không lưu hồ sơ. |
| R03 | Xem lại sảnh, HUD, đèn trắng, vạch chắn và hai mép đường ở tốc độ thường | Không tái xuất hiện nền sao tối, gợi ý cũ hoặc xe lọt mép. Loa không che thông tin, mất cuộn hoặc che thẻ ở màn dọc. |
| R04 | So cùng chuỗi có âm và tắt âm ở 30/60 Hz | Kết quả, thứ tự xe, thời điểm đóng mở, thời gian và sao giữ nguyên theo sai số test U4. |

### 7.1. Kiểm tra Web trên một gói duy nhất

01 chỉ build sau khi 00 chốt SHA có đủ tham chiếu, test Unity đạt và không còn lỗi chặn. 06 dùng lại đúng gói của 01 cho **Chrome trực tiếp, Chrome iframe, Edge trực tiếp, Edge iframe**. Không build theo từng task hoặc trình duyệt. Chỉ build lại khi gói không chạy hoặc mã, asset liên quan thay đổi sau kiểm tra. Ghi lý do, SHA và hash mới.

1. Dùng hồ sơ thử riêng, kiểm tương tác đầu tiên, nguồn âm, sảnh, chọn màn, P01–P06 và một chuỗi âm đủ nhóm. Kiểm tra khung ngang, khung hẹp, màn dọc, fullscreen rồi thoát. Ưu tiên lặp lại kịch bản U4 đã tự động hóa.
2. Nhấn giữ trong canvas, đổi tab, nhả ở tab khác rồi quay lại trước lệnh đầu, lúc xe ngang và khi có hộp thoại. Không tự chọn, không tự phát tiếng. Kiểm reload giữ loa và hồ sơ trên cùng origin. Không xóa hồ sơ người dùng để lấy ảnh.
3. Phân biệt **đã nhận sự kiện**, **đã đo tín hiệu ra** và **đã nghe trực tiếp**. Log phát không chứng minh có tiếng. Nếu có thể, thu một lượt có âm và một lượt tắt ở cùng mức hệ thống, kiểm bản ghi có audio track thực và nghe đoạn bấm nhanh, ghép, cảnh báo, kết quả. Nếu môi trường không nghe được, ghi `CHƯA NGHE` cho mục tương ứng và hướng dẫn mục 9. Không báo đủ 9/9 nghe đạt chỉ dựa trên file nguồn.
4. Đánh giá âm lượng khi bấm nhanh. Tiếng đỗ nhẹ hơn tiếng ghép, cảnh báo nhận ra được, không vỡ tiếng khi nhiều xe. Ghi clip nào đã chỉnh gain và giá trị cuối. Nếu click đầu im lặng, ghi rõ trình duyệt, iframe và thao tác phát được tiếp theo.
5. So console và kích thước với U4. U4 từng có cảnh báo AudioContext trước tương tác, Cache.put và một số thông báo đồ họa. Phân biệt lỗi cũ với lỗi mới. Kiểm riêng việc khởi phát âm sau thao tác, không bỏ qua lỗi mất tiếng chỉ vì trước đây đã có cảnh báo. Gói Web U4 là 15.787.338 byte, dùng để so chênh lệch cùng cách đóng gói. Không áp hạn mức tùy ý.
6. Kiểm bản Web chạy khi chỉ phục vụ đầu ra build, không trỏ ngược repo, WAV ngoài player hoặc thư mục Input. Không kèm fixture, báo cáo, Solver Editor hoặc tài liệu vào runtime.

## 8. Báo cáo và điều kiện dừng

Mỗi thread gửi 00 báo cáo tiếng Việt gồm task, trạng thái, nhánh và SHA gốc/đầu ra, danh sách file và metadata, cách chạy, kết quả thật, lỗi còn lại, bằng chứng và thay đổi cần ghi AI_LOG. Không tự ghi trạng thái toàn dự án.

- 00 tổng hợp `Docs/UPGRADE_05_STATUS.md` với task, owner, dependency, SHA, kiểm chứng, vướng mắc. Tạo `Docs/UPGRADE_05_REPORT.md` và cập nhật `AI_LOG.md` từ báo cáo thực. 06 cập nhật `Docs/QA_REPORT.md`. Ghi rõ HEAD bàn giao và SHA nguồn Web nếu khác vì commit tài liệu.
- Đính kèm đường dẫn ảnh xác nhận và thua cạnh nhau, thắng 1–3 sao, màn cuối, sảnh có loa bật/tắt. Ghi kết quả đếm sự kiện, đo tín hiệu, nghe thử theo clip, môi trường, đường dẫn Web, hash gói và cách chạy. Giữ bằng chứng ngoài Git ở `Builds/Upgrade05/` hoặc vùng QA tương ứng.
- Chặn nghiệm thu nếu mất tiến độ, sai luật, UI kẹt, nút sai hành động, thiếu clip, tắt âm vẫn phát, Web im sau tương tác hoặc phát lặp ảnh hưởng rõ rệt. Sửa tại task phụ trách rồi chạy lại phần chịu tác động. Không có thiết bị nghe thì ghi `PARTIAL` cho nghe thử, hoàn thành các phép kiểm độc lập còn lại.
- Chỉ chốt toàn bộ khi đạt yêu cầu và có bằng chứng. Nếu còn hạn chế, ghi chính xác mục chưa đạt, cách tái hiện và việc tiếp theo. Dừng sau bàn giao cục bộ. Không phát hành.

## 9. Chủ dự án chơi thử nhanh

1. Bật loa ở sảnh. Chọn màn 5. Thử xe bị chặn, sau đó chọn xe có đường. Nghe hai tiếng có dễ phân biệt không.
2. Khi xe đang chạy, bấm Sảnh. Nhìn bốn góc nền, thử Tiếp tục rồi mở lại và thử Về sảnh. Chơi một lượt thua để so hai bảng.
3. Thắng một màn dưới ba sao rồi thắng lại nhanh hơn. Kiểm chỉ còn tiêu đề, sao, thời gian và các nút. Xem số sao tốt nhất ở sảnh.
4. Vào màn 6, chọn xe rồi chờ đợt giao thông. Nghe cảnh báo trước, nghe tiếng xe lúc thực sự đi ngang. Nếu các xe cuối đang đợi, tiếng thắng phải đến sau khi kết quả hiện.
5. Về sảnh tắt loa, tải lại, vào một màn. Chơi vài lượt trong im lặng rồi bật lại. Nếu cần chỉnh âm, chỉ cần ghi tên âm, bối cảnh và cảm giác quá lớn, quá nhỏ hoặc lệch nhịp.

## 10. Goal cho 00 Coordinator

```text
/goal Triển khai Park & Pop Upgrade 05 đến khi có bản Web kiểm chứng và báo cáo cục bộ theo Docs/CARMATCH_UPGRADE_05.md. Đọc toàn bộ file, AGENTS.md, START_HERE.md, THREADS, QA và báo cáo, trạng thái U4. Kế hoạch và 9 WAV được giải nén ở root dự án, trong Docs và Assets/SFX. Nếu đang ở worktree khác, kiểm checkout chính, sao chép đúng tệp và giữ GUID. Không phụ thuộc Builds/Upgrade04/Input hoặc ZIP cũ.

Kiểm git status -sb, git rev-parse HEAD và git worktree list, tìm đúng nền chứa U4 đã nghiệm thu. Tạo hoặc tiếp quản upgrade/05-integration. Giữ thay đổi cục bộ. Chỉ tích hợp nhánh U5 tại máy. Điều phối 03 Presentation, 06 QA, 01 Release và 07 khi cần theo mục 6. Tự giao việc, nhận kết quả, rà diff, sửa lỗi và tiếp tục theo dependency. Nếu không gọi được thread khác, xử lý tuần tự trong phạm vi quyền thực tế. Một Unity nặng tại một thời điểm.

Sửa ba hộp thoại và cả Hoàn thành theo mục 3. Giữ thời gian lượt, cách chấm sao, kỷ lục lưu, luật, JSON và Solver. Nhập đủ 9 WAV cùng .meta ở Assets/SFX, nối sự kiện thật, thêm bật tắt ở sảnh, kiểm không phát trùng hoặc sót khi đổi phiên. Chạy kiểm tra tập trung rồi EditMode và Play Mode. Chỉ sau khi đạt mới build Web một lần dùng chung Chrome và Edge, trực tiếp và iframe. Ghi riêng phần nghe thực tế và phần chỉ xác nhận bằng log. Không đánh dấu đạt nếu chưa kiểm.

Cập nhật Docs/UPGRADE_05_STATUS.md, Docs/UPGRADE_05_REPORT.md, Docs/QA_REPORT.md theo quyền và AI_LOG.md. Báo bằng tiếng Việt, kèm SHA, ảnh, đường dẫn chạy thử, bằng chứng âm thanh và hạn chế. Không push, không nhập main/develop, không thay RC hoặc mở R02/R03/BUF. Dừng sau bàn giao U5.
```
