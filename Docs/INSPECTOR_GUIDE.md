# Park & Pop · Hướng dẫn chỉnh trong Inspector

## Bắt đầu từ đâu

1. Dùng **Unity Hub → Projects → Add → Add project from disk** nếu bản thử chưa có trong Hub. Chọn đúng thư mục chứa `Assets`, `Packages` và `ProjectSettings` của nhánh `codex/pp-polish`. Mở bằng Unity 6.3 LTS **6000.3.10f1**.
2. Trong **Project** mở `Assets/_Game/Scenes/Gameplay.unity`. Nếu mất cửa sổ thuộc tính, chọn **Window → General → Inspector**. Dừng Play trước khi sửa để lưu lâu dài.
3. Chọn đối tượng ở **Hierarchy** theo bảng dưới. Bấm tam giác cạnh tên nhóm để mở và rê chuột lên nhãn để xem hướng dẫn. Các số thập phân trong bảng dùng dấu phẩy. Nếu Unity dùng dấu chấm, nhập 0.12 thay cho 0,12.
4. Ghi lại giá trị cũ, sửa một thông số mỗi lần, bấm **Ctrl+S**. Vào Play, bấm **Chơi** rồi thử. Nếu chỉ thử trong Play, ghi lại số ưng ý, dừng Play rồi nhập lại và lưu. **Material và prefab là tài sản dùng chung**, có thể giữ thay đổi sau Play. Nên sửa chúng ngoài Play.
5. Muốn quay lại, dùng **Ctrl+Z** ngay sau thao tác hoặc nhập đúng cột mặc định, lưu, vào Play lại. Nếu đã tự chỉnh trước đó, khôi phục giá trị đã ghi. Tránh Reset cả component vì sẽ mất liên kết. **Không cần Generate** cho bất kỳ hàng nào dưới đây.

| Chọn trong Hierarchy | Component và nhóm | Phạm vi |
|---|---|---|
| Board | Game Controller → Sfx → Mix | 15 mức và thời gian cho cả phiên. Mở Sfx để thấy cả 10 tệp âm. Nếu nhãn hiển thị Audio, mở nhóm đó. |
| Board | Game Controller → Chuyển động và chọn xe | Tốc độ chạy, thời gian ghép, nghỉ giữa hai lệnh |
| Board | Board View → Slide Speed, Car Effects, Bay Style | 32 thông số dùng chung cho các xe và sân |
| Main Camera | Board Camera Fit và Transform | Căn sân, khoảng cách, góc |
| GameplayCanvas | Game Hud → Theme, Traffic Sign | 31 thông số giao diện và 3 thông số biển |
| Project | Prefabs/Art và Art/Generated/Materials trong Assets/_Game | Khói, màu nền gạch, tường, đèn và vỏ xe |

**Cách tổ chức.** Chỉ có một scene chơi. Các nhóm cấu hình được Unity lưu cùng component chủ quản. Mỗi xe nhận cùng cấu hình từ Board, các nút động nhận cùng Theme từ Game Hud. Không cần tạo thư mục Settings hay bản sao ScriptableObject chỉ cho một scene. Vật liệu, phông chữ, sprite, prefab và tệp âm đã là tài sản dùng chung. Chỉnh trên đối tượng gốc, tránh sửa BoardContent, thẻ Lobby hay Audio Source được sinh khi chạy.

## Âm thanh

Chọn **Board → Game Controller → Sfx → Mix**. Mỗi hàng âm lượng là hệ số tuyến tính 0–1. Tăng để nghe to hơn, giảm để nhỏ hơn, đặt 0 để im. **Master Sfx** nhân đúng một lần vào từng hiệu ứng. Bốn mức nhạc là đích độc lập, không nhân thêm Master Sfx. Dùng nút loa ở sảnh để bật/tắt cả hai. Chỉnh mức trong Play có hiệu lực ở lần phát hiệu ứng tiếp theo hoặc khi nhạc chuyển tới mức mới. Không cần vào lại Play để nghe thử. Trả về số mặc định trong bảng để phục hồi.

| Trường | Mặc định | Khoảng nên thử | Khi nào áp dụng |
|---|---:|---:|---|
| Master Sfx | 1,00 | 0,75–1 | Tất cả hiệu ứng |
| Ui Click | 0,65 | 0,45–0,70 | Nhấn nút |
| Car Select | 0,50 | 0,40–0,55 | Chọn xe hợp lệ |
| Car Blocked | 0,65 | 0,45–0,70 | Xe bị chặn và bắt đầu lắc |
| Car Park | 0,35 | 0,20–0,40 | Đỗ bình thường, giữ nhỏ hơn Car Select |
| Match Three | 0,90 | 0,75–0,95 | Bắt đầu ghép ba |
| Traffic Warning | 0,80 | 0,70–0,90 | Biển bắt đầu cảnh báo |
| Traffic Pass | 0,70 | 0,55–0,75 | Xe ngang vào làn |
| Level Win | 0,90 | 0,75–0,95 | Hiện kết quả thắng |
| Level Lose | 0,85 | 0,65–0,90 | Hiện kết quả thua |
| Lobby | 0,20 | 0,12–0,25 | Sảnh sau lần nhấn Chơi đầu |
| Gameplay | 0,12 | 0,08–0,16 | Trong màn, cả lúc xác nhận về sảnh nếu làn mở |
| Traffic | 0,07 | 0,04–0,10 | Cảnh báo, chờ thông làn và xe ngang đi qua |
| Result | 0,06 | 0,03–0,09 | Kết quả thắng hoặc thua, ưu tiên hơn làn |
| Fade Duration | 0,5 giây | 0,25–0,8 giây | Tăng để đổi chậm, giảm để đổi nhanh. 0 đổi tức thì. |

**Tệp âm bên ngoài Mix.** Trong **Sfx**, mỗi trường cùng tên trong bảng từ Ui Click đến Level Lose là chỗ thả **Audio Clip**. Mặc định lần lượt ở `Assets/SFX/` gồm `ui_click.wav`, `car_select.wav`, `car_blocked.wav`, `car_park.wav`, `match_three.wav`, `traffic_warning.wav`, `traffic_pass.wav`, `level_win.wav`, `level_lose.wav`. Trường **Bgm** là `Assets/BGM/bgm_main.ogg`, [Cozy Puzzle In-Game 1 của MintoDog](https://opengameart.org/content/cozy-puzzle-in-game-1), CC0 1.0 Universal. Dừng Play trước khi thay, chọn clip ngắn tương đương hoặc nhạc lặp liền mạch, kéo vào đúng ô rồi lưu và vào Play lại. Phục hồi bằng cách kéo lại đúng tệp. Không thay WAV tại chỗ, không thêm Audio Listener, không bật Play On Awake. Nhạc 2D lặp lại trên một nguồn riêng, tạm dừng khi tắt loa hoặc mất focus. Chơi lại, Màn tiếp và Về sảnh giữ vị trí bản nhạc. Solver và Visual Replay không khởi động nhạc.

**Thử 1 · Tăng nhạc.** Đặt Lobby từ 0,20 lên 0,23 và Gameplay từ 0,12 lên 0,15. Bấm Chơi, vào một màn rồi về sảnh. Kiểm tra âm đổi êm, tiếng ghép vẫn rõ. Nếu mất âm khi chọn Inspector, bấm trở lại Game View và kiểm tra nút loa.

**Thử 2 · Giảm tiếng đỗ.** Đổi Car Park thành 0,25. Chọn hai xe đầu màn 1 lần lượt, đợi từng xe đỗ. Lần ghép ba dùng Match Three riêng. Nghe lại khi bấm liên tục trước khi giữ mức mới.

## Xe di chuyển và ghép

Chọn **Board**. Có thể thử trong Play bằng cách sửa rồi bấm **Chơi lại** trong game. Các trường dưới đây được chốt khi bắt đầu lượt, không đổi giữa đường. Với Visual Replay, kết thúc rồi bắt đầu lượt diễn mới. Để lưu, sửa khi dừng Play. Phục hồi theo cột mặc định.

| Component → Trường | Mặc định | Khoảng nên thử | Tác động |
|---|---:|---:|---|
| Game Controller → Move Speed | 7 ô/giây | 6–8 | Tăng để xe đi, rẽ và vào bãi nhanh hơn. Giảm để dễ nhìn từng bước. |
| Game Controller → Match Delay Ms | 100 ms | 80–150 | Tăng để giữ bộ ba đứng yên lâu hơn trước khi nháy. |
| Game Controller → Match Duration Ms | 380 ms | 300–500 | Tăng để kéo dài cả nháy và thu. Giảm làm hàng sau bớt chờ. |
| Game Controller → Press Interval | 0,12 giây | 0,10–0,18 | Tăng để giãn lần chọn hợp lệ. Giảm cho phép bấm nhanh hơn. Vẫn tối đa một lệnh trong một khung hình. |
| Board View → Slide Speed | 6 ô/giây | 5–7 | Tăng để dồn xe trong bãi nhanh hơn. Giảm để dễ xem đổi vị trí. |

**Thử 3 · Tốc độ xe.** Đặt Move Speed thành 5. Thử cùng một xe đầu màn 1 rồi trả về 7 và chơi lại. Ở đường đi 5 cạnh của xe ID 0, thời gian đến bãi lần lượt là 1,000 và khoảng 0,714 giây khi không bị chặn.

**Lưu ý về sao.** Các giá trị trên có thể đổi thời gian đợi, thời điểm tới bãi và số sao thực nhận. Thời gian chốt tại lần đỗ cuối, hiệu ứng sau mốc đó không cộng điểm thời gian. Giữ mặc định nếu đối chiếu kỷ lục hoặc các ca kiểm thời gian. Solver giải thứ tự ID theo luật, không chạy đồng hồ hoạt ảnh. Visual Replay dùng cùng bộ chuyển động khi phát các ID đó.

## Rung xe, đèn, khói và ghép ba

Chọn **Board → Board View → Car Effects**. Cả nhóm dùng chung cho mọi xe. Đơn vị ô bằng khoảng cách hai tâm gạch kề nhau. Thử khi Play theo cột cuối, không cần khởi động lại Play. Để lưu lâu dài, nhập lại ngoài Play. Khôi phục theo cột mặc định. Các khoảng dưới đây là gợi ý tinh chỉnh, chưa phải mọi tổ hợp đã qua kiểm thử.

| Trường | Mặc định | Khoảng nên thử và tác động khi tăng | Khi áp dụng trong Play |
|---|---:|---|---|
| Idle Amplitude | 0,004 ô | 0–0,010, rung rộng hơn, 0 đứng yên | Xe sẵn sàng hoặc đang chờ |
| Idle Hz | 2,5 Hz | 1–4, rung nhanh hơn | Xe sẵn sàng |
| Phase Step | 2,399963 radian | 0–π, lệch pha giữa các ID theo chu kỳ, 0 cùng nhịp | Chơi lại để gán cho xe mới |
| Waiting Hz | 2,5 Hz | 1–4, rung nhanh hơn lúc nhường đường | Khi xe đợi ở vạch |
| Shake Amplitude | 0,09 ô | 0,04–0,10, lắc ngang mạnh hơn | Bấm xe bị chặn |
| Shake Duration Ms | 260 ms | 200–380, lắc lâu và chậm hơn nếu giữ số nhịp | Lần lắc sau |
| Shake Cycles | 2 chu kỳ | 1–3, lắc nhanh hơn trong cùng thời gian | Lần lắc sau |
| Initial Light | 0,12 | 0–0,3, đèn sáng hơn ngay khi xe được chọn hợp lệ | Khi một xe vừa được mở đường |
| Light Response | 10 mỗi giây | 5–15, tăng sáng và phanh nhanh hơn | Lần chuyển sáng sau |
| Running Tail | 0,20 | 0,1–0,4, đèn sau sáng hơn và ít tương phản với lúc phanh | Lần cập nhật đèn tiếp theo trong Editor |
| Smoke Spacing | 0,38 ô/hạt | 0,25–0,60, tăng để khói thưa hơn, giảm để dày hơn | Khi xe di chuyển |
| Flash Fraction | 0,50 | 0,35–0,65, dành nhiều thời gian hơn để nháy, ít hơn để thu | Lần ghép sau |
| Flash Cycles | 1 nhịp | 1–2, tăng để chớp nhanh hơn, tránh nhiều nhịp ngắn | Lần ghép sau |
| Flash Color | FFFFFF | Mã RGB, ưu tiên màu sáng để thân xe nổi bật | Lần ghép sau |
| Flash Strength | 0,90 | 0,55–0,95, pha thêm màu chớp | Lần ghép sau |
| Flash Expansion | 0,12 | 0–0,15, xe phồng lớn hơn ở đỉnh nháy | Lần ghép sau |
| End Scale | 0 | 0–0,15, tăng để còn thấy xe lớn hơn ngay trước khi ẩn | Lần ghép sau |

**Thử 4 · Rung xe.** Đổi Idle Amplitude thành 0,008, để Idle Hz ở 2,5. So một xe sáng đèn với xe bị chặn. Nếu thấy rung quá mạnh, trở về 0,004. Muốn giảm riêng phản hồi khi chọn nhầm, thử Shake Amplitude 0,06.

### Tài sản gốc trong Project

Mở **Assets → _Game → Prefabs → Art → CarVisual** bằng nhấp đúp. Chọn con **Exhaust** trong Hierarchy của prefab. Chỉnh thông số ở phần đầu của **Particle System**. Lưu prefab, quay lại scene, vào Play hoặc bấm Chơi lại để tạo xe mới. Không chỉnh bản sao xe đang chạy. Khi sửa vật liệu dưới **Assets → _Game → Art → Generated → Materials**, màu thường được thấy ngay trên đối tượng dùng chung. Chọn lại Game View để tiếp tục khi Editor mất focus. Luôn kiểm lại bằng một lượt Play mới.

| Nơi chỉnh → Trường | Mặc định | Khuyến nghị và tác động |
|---|---|---|
| Exhaust → Start Size | Random Between Two Constants, 0,12–0,19 ô | Thử 0,10–0,23. Tăng cả hai để hạt to hơn, giữ cận dưới nhỏ hơn cận trên. |
| Exhaust → Start Lifetime | 0,24 giây | 0,18–0,35, tăng để khói lâu tan hơn. |
| Exhaust → Start Speed | 0,52 ô/giây | 0,35–0,70, tăng để hạt đi xa hơn. Mật độ do Smoke Spacing quyết định. |
| Exhaust → Start Color | RGBA 228,239,246,185 | Màu sáng, alpha 120–200. Tăng alpha làm khói đậm hơn. |
| Exhaust → Transform → Position | X 0,115 / Y 0,115 / Z −0,41 ô | Chỉ lệch từng trục khoảng 0,02 ô. X sang phải, Y lên cao, Z tiến về đầu xe theo trục cục bộ. |
| HeadlightLens → Emission | RGB tuyến tính 1 / 1 / 1 | Trắng, thử Intensity tăng hoặc giảm 0,25 EV mỗi lần. Tăng để sáng hơn. |
| BrakeLens → Emission | RGB tuyến tính 1 / 0,11 / 0,055 | Giữ đỏ, thử ±0,25 EV. Tăng quá nhiều làm khó phân biệt phanh. |
| Road, Wall → Base Map → ô màu | RGB 75,82,106 và 240,225,201 | Thử tăng giảm 5–10 mỗi kênh. Giữ đường tối, tường sáng. |
| TrafficIvory → Base Map → ô màu | RGB 255,245,217 | Giữ tông sáng để xe ngang tách khỏi làn. Không đổi kích thước mesh. |
| Board View → Body Colors | CarBody_Red, Blue, Green, Yellow, Purple | Mỗi vị trí là một vật liệu CarBody tương ứng. Giữ đúng 5 phần tử và thứ tự màu để khớp luật. |

Màu Emission trong bảng là giá trị tuyến tính của vật liệu. Nếu hộp HDR hiển thị giá trị theo hệ khác, ghi hoặc chụp lại màu và Intensity cũ trước khi thử. Giữ Emission bật. Màu đèn từng xe được nhân theo trạng thái khi chạy. **ReadyLights** và **RearLights** là quầng cũ bị tắt lúc xe được tạo. Chỉnh công cụ quầng cũ không làm đèn trong game sáng hơn. **Rate over Time** và **Rate over Distance** được đặt về 0 có chủ đích vì khói được phát theo khoảng đường tâm xe đi được.

**Thử 5 · Khói.** Chọn Exhaust, đổi Start Size từ 0,12–0,19 thành 0,15–0,22. Lưu và xem xe chạy. Nếu khói che xe sau, tăng Smoke Spacing từ 0,38 lên 0,45 hoặc trả về kích thước cũ.

**Thử 6 · Đèn.** Trong Project chọn HeadlightLens, mở màu HDR cạnh Emission, thử tăng Intensity thêm 0,25 EV. Quan sát xe đang sẵn sàng. Chọn BrakeLens để chỉnh đèn sau. Muốn đèn sau sáng hơn khi chạy bình thường mà giữ mức phanh tối đa, chỉ đổi Running Tail từ 0,20 lên 0,30.

**Thử 7 · Tốc độ ghép.** Đặt Game Controller → Match Duration Ms thành 500, giữ Flash Fraction 0,5. Chơi lại và ghép ba xe cùng màu. Mỗi pha nháy và thu khoảng 250 ms thay cho 190 ms. Tăng Flash Fraction lên 0,6 sẽ cho 300 ms nháy và 200 ms thu. Trả về 380 và 0,5 trước khi so điểm.

## Sân, làn và camera

**Board → Board View → Bay Style**. Thử trong Play rồi bấm Chơi lại để dựng lại toàn bộ sân. Không cần thoát Play để xem thử. Màu là mã RGB hex. Tăng các kênh để sáng hơn, giảm để tối hơn. Phục hồi theo cột mặc định.

| Trường | Mặc định | Khoảng nên thử và tác động |
|---|---|---|
| Tile Gap | 0,024 ô | 0,018–0,032. Tăng để gạch nhỏ hơn, không dịch tâm ô. Làn ngang giữ bề mặt liền. |
| Rim Width | 0,14 ô | 0,08–0,14. Tăng để viền ngoài dày hơn. |
| Outline Color | FBEBC4 | Vạch ô đỗ, giữ màu kem sáng. |
| Reserved Color | FFC228 | Dấu giữ chỗ, chọn màu khác vạch trống. |
| Stroke Scale | 1 lần | 0,9–1,1. Tăng làm đậm vạch và dấu giữ chỗ. |
| Shadow Color | 20293D | Bóng dưới xe đã đỗ, nên tối hơn mặt sân. |
| Lane Color | 39435E | Màu nền làn, giữ tối hơn xe ngang. |
| Dash Color | A6B4C1 | Nét đứt, nên sáng vừa trên làn. |
| Dash Length | 0,42 ô | 0,3–0,6. Tăng để vạch dài hơn và khoảng trống ngắn lại. |
| Dash Thickness | 0,065 ô | 0,05–0,08. Tăng để vạch dày hơn. |
| Stripe Red | E94D48 | Sọc thứ nhất, ưu tiên đỏ rõ trên đường. |
| Stripe White | FFF9ED | Sọc thứ hai, giữ tương phản cao với đỏ. |
| Stripe Pair Length | 0,85 ô | 0,7–1,1. Tăng làm cặp sọc rộng hơn, số cặp được làm tròn để vừa thanh. |
| Barrier Thickness | 0,14 ô | 0,10–0,15. Tăng làm thanh dày hơn. |

**Main Camera**. Các trường sau xem được khi đang Play. Bộ căn tự tính lại khung theo vùng Board Area. Giữ camera trực giao. Sau khi chỉnh hãy xem màn 6 ở cả khung dọc và ngang.

| Component → Trường | Mặc định | Khuyến nghị và tác động |
|---|---|---|
| Board Camera Fit → Extra Padding | 0 ô mỗi bên | 0–0,5. Tăng để thu nhỏ sân và chừa lề. 0 là mức phóng lớn nhất được hỗ trợ. |
| Board Camera Fit → Distance | 20 ô | 18–22. Tăng để lùi camera. Trực giao giữ kích thước chiếu. |
| Transform → Rotation X | khoảng 65° | Thử 63–70°. Tăng để nhìn từ trên cao hơn. Giữ Y và Z bằng 0°. |

Để đổi màu khoảng trống ngoài sân, chọn **Main Camera → Camera → Environment → Background** khi đang dùng nền màu đơn, mặc định RGB 220,231,223. Giữ nền sáng. Không sửa Position hoặc Orthographic Size để zoom vì BoardCameraFit tính lại hai giá trị này. Giữ cấu trúc BoardArea, Header và Canvas Scaler trong scene.

## Giao diện và biển cảnh báo

Mở `Assets/_Game/Scenes/Gameplay.unity`. Trong **Hierarchy**, chọn **GameplayCanvas**. Trong **Inspector**, tìm **Game Hud (Script)**. Mở **Theme** để chỉnh sảnh và phần giao diện sinh khi chơi, hoặc **Traffic Sign** để chỉnh biển báo. Sảnh chỉ xuất hiện sau khi bấm **Chơi**. Các thành phần tạo sẵn như tiêu đề màn bắt đầu có chỗ chỉnh riêng bên dưới.

**Cách áp dụng và khôi phục cho mọi dòng trong mục này.** Dừng Play, ghi lại giá trị hiện tại, sửa trên scene, bấm **Ctrl+S**, vào Play lại. Không cần sinh lại asset. Nếu muốn hoàn tác, dùng **Ctrl+Z** ngay sau khi sửa hoặc nhập lại giá trị đã ghi rồi lưu scene. Cột mặc định giúp phục hồi bản gốc. Tránh Reset cả component vì có nhiều tham chiếu. Giá trị thay trong Play chỉ để xem thử và mất khi thoát Play. Riêng **Theme** cần vào Play lại để áp dụng đồng bộ vì nhiều nút chỉ được tạo một lần. Không chỉnh trực tiếp bản sao `Lobby` đang chạy.

### Theme

Màu theo RGB 0–255 trừ khi ghi khác. Tăng cả ba kênh để sáng hơn, giảm để tối hơn. Với màu nhân trên nút, trắng giữ màu gốc. Với kích thước, đơn vị là đơn vị bố cục Canvas trước khi co giãn theo màn hình. Tăng để phóng lớn, giảm để thu nhỏ. Kiểm tra chữ có dấu, khung hẹp và tương phản sau khi chỉnh.

| Trường | Mặc định | Tác dụng và khoảng nên thử |
|---|---|---|
| Ink | 43, 51, 78 | Chữ và biểu tượng động, nền tổng sao, vòng đếm, nền tạm dừng và thanh trình diễn. Giữ tông tối để đọc được cả chữ trắng trên nền này. |
| Gold | 255, 211, 78 | Sao đã đạt, nút Tiếp tục, Thử lại và Chơi lại khi là hành động chính, ô mục tiêu trình diễn. Giữ sáng và khác màu sao trống. |
| Mint | 201, 239, 221 | Nút phụ, Chơi lại khi có màn tiếp và nhãn màn trình diễn. Giữ sáng và khác Gold. |
| Earned Outline | 146, 86, 12 | Viền sao đạt. Giữ đậm hơn Gold. |
| Empty Star | 255, 252, 240 | Lòng sao trống. Nên gần màu giấy sáng. |
| Empty Outline | 70, 88, 108 | Viền sao trống. Giữ đậm hơn Empty Star. |
| Lobby Background | 201, 239, 221 | Nền sảnh. Giữ sáng với chữ Ink tối. |
| Open Card | 255, 252, 240 | Nền kem chung cho toàn bộ màn chơi được, kể cả màn vừa chơi. Giữ khác hai nền khóa. |
| Locked Card | 232, 241, 234 | Nền màn cần mở khóa. Dùng màu nhạt hơn thẻ có thể chơi về độ bão hòa. |
| Future Card | 208, 229, 220 | Nền màn sắp ra mắt. Nên trầm hơn Locked Card. |
| Locked Ink | 72, 99, 103 | Ổ khóa và chữ trên hai loại thẻ khóa. Chọn tối. |
| Sound Face | 255, 252, 240 | Nút loa và nền nét gạch khi tắt âm. Chọn sáng. |
| Mute Slash | 194, 43, 53 | Nét gạch khi tắt. Chọn đậm và khác Ink. |
| Heading Size | 48 | Tiêu đề Chọn màn. Thử 44–48. |
| Number Size | 32 | Số màn trên thẻ. Thử 30–33 để chừa chỗ cho khóa. |
| Hint Size | 26 | Điều kiện mở khóa. Thử 24–27. |
| Card Star Size | 40 | Cạnh sao trên thẻ. Thử 36–42. Sao càng to càng sát nhau. |
| Card Gap | 18 | Khe giữa thẻ theo cả hai chiều. Thử 14–20. Tăng có thể làm ít thẻ vừa khung và cần cuộn. |
| Continue Width | 356 | Chiều rộng nút cuối sảnh. Thử 320–400. |
| Continue Height | 76 | Chiều cao nút cuối sảnh. Thử 70–78 để chừa chỗ cảnh báo lưu. |
| Hover Tint | 245, 245, 245 | Màu nhân khi trỏ vào nút động. Thử xám 230–250. |
| Pressed Tint | 200, 200, 200 | Màu nhân khi nhấn nút động. Thử xám 180–220, đậm hơn Hover Tint. |
| Tint Seconds | 0,1 giây | Thời gian chuyển màu của nút động. Thử 0,05–0,15. Tăng làm chuyển chậm, 0 đổi ngay. |
| Action Size | 28 | Cỡ chữ động của nút cuối sảnh, nút về sảnh ở kết quả và cặp nút xác nhận. Thử 26–28. |
| Busy Seconds | 0,9 giây | Hiện dòng đợi hàng xe. Thử 0,7–1,1. Tăng giữ dòng này lâu hơn và có thể che lời nhắc giao thông. |
| Exit Overlay | RGBA 0–1, mặc định 0,1 / 0,14 / 0,24 / 0,96 | Lớp phủ sau hộp xác nhận. Dùng nền tối, A 0,9–1. Tăng A che sân nhiều hơn. |
| Result Star Size | 53 | Cạnh sao kết quả. Thử 48–54. |
| Time Size | 32 | Cỡ thời gian thắng. Thử 30–34. |
| Detail Size | 24 | Cỡ dòng thua hoặc lỗi. Thử 23–25. |
| Pair Padding | 42 | Lề bên của cặp nút xác nhận và thua. Thử 38–44. Tăng làm cả hai nút hẹp hơn. Khung nhỏ tự bớt 12. |
| Pair Gap | 26 | Khe giữa hai nút xác nhận và thua. Thử 22–28. Tăng làm nút hẹp hơn và cách xa nhau hơn. Khung nhỏ tự bớt 8. |

**Thử 8 · Đổi màu sảnh.** Dừng Play, chọn **GameplayCanvas → Game Hud → Theme → Lobby Background**, bấm ô màu và nhập `E3F0FF` vào ô Hexadecimal. Lưu scene, vào Play rồi bấm **Chơi**. Kiểm tra nền xanh nhạt, mọi thẻ mở đều có màu kem, nút Tiếp tục vẫn vàng. Dừng Play, nhập `C9EFDD` để phục hồi. Nếu muốn đổi riêng nền các thẻ mở, chỉnh **Open Card**, mặc định `FFFCF0`. Logic gợi ý vẫn dùng cho nút cuối sảnh và vị trí cuộn.

### Traffic Sign

Cả ba trường có thể xem thử khi đang Play, không cần khởi động lại để xem biển ở khung hình tiếp theo khi cảnh báo đang chạy. Muốn lưu, nhập lại ngoài Play. Vòng ngoài luôn bám vào thời gian còn lại do `Traffic.json` quy định.

| Trường | Mặc định | Tác dụng và khoảng nên thử |
|---|---|---|
| Diameter | 0,82 ô | Đường kính biển. Thử 0,72–0,82. Tăng để phóng to, giảm để thu nhỏ. Kiểm tra sát mép trái màn hình hẹp. |
| Pulses | 2 nhịp mỗi đợt cảnh báo | Thử 1–3. Tăng để nhịp nhanh hơn nếu Amplitude lớn hơn 0. |
| Amplitude | 0 | Tỉ lệ giảm độ đục tối đa. Thử 0–0,2. Tăng cho hiệu ứng rõ hơn. Biển co theo nửa tỉ lệ này, giữ vòng đếm rõ. 0 giữ nguyên hình cũ. |

**Thử 9 · Biển cảnh báo.** Chọn **GameplayCanvas → Game Hud → Traffic Sign**, đặt **Diameter** thành 0,76, **Pulses** thành 2 và **Amplitude** thành 0,2. Vào màn 6, chọn một xe hợp lệ rồi chờ khoảng 5 giây. Quan sát biển bên trái giảm độ đục tối đa 20% và thu nhỏ tối đa 10% hai lần trong cảnh báo 2 giây. Tăng **Pulses** lên 3 để thử nhịp nhanh hơn trong cùng khoảng thời gian. Trả về 0,82 / 2 / 0 để giữ diện mạo ban đầu.

### Thành phần có sẵn trong scene

Các đường dẫn sau bắt đầu từ **GameplayCanvas**. Màu trên Image hoặc Text đang hiển thị có thể xem thử ngay trong Play. Các giá trị sao chép khi tạo giao diện cần vào Play lại. Với chữ bật **Best Fit**, chỉnh **Max Size** cùng **Font Size**, tăng để cho phép chữ to hơn, giảm khi bị cắt. Màu có bốn số là RGBA 0–255, tăng A làm lớp phủ đậm hơn.

| Đường dẫn và trường Inspector | Mặc định | Cách chỉnh an toàn |
|---|---|---|
| StartPanel → Image → Color | 220, 231, 223 | Nền bắt đầu. Giữ tông sáng. |
| StartPanel → Title, Play → Label → Text | Color 43, 51, 78. Font Size lần lượt 107 và 57 | Chọn chữ tối, thử cỡ 100–107 và 52–57. |
| StartPanel → Hero và Play → Image → Source Image | StartHero và PlayButton | Giữ kích thước và tỉ lệ gốc nếu thay hình. |
| HUD → Level → Text → Font | CarMatchRound | Nguồn font cho cả chữ sinh khi chơi. File gốc tại `Assets/_Game/Scripts/UI/CarMatchRound.ttf`. Giữ đủ chữ có dấu, số và ký tự &. Chữ tạo sẵn có ô Font riêng. |
| HUD → Level và Progress → Text | Font Size 30 và 26, Max Size 30 và 27. Color 48, 57, 80 và 72, 88, 118 | Giữ chữ tối. Thử giảm tối đa 2 đơn vị khi cần. Progress còn cấp màu cho trạng thái đỗ. |
| HUD → Background và Shadow → Image → Color | 255, 252, 240 và 170, 194, 185 | Nền sáng và bóng tối hơn nền. |
| ResultPanel, ResultPanel → Card và Shadow → Image → Color | 32, 40, 59, 133 cho lớp phủ. 255, 252, 240 cho thẻ. 32, 40, 59, 160 cho bóng | Giữ lớp phủ và bóng tối, A khoảng 120–175. Xác nhận về sảnh sao chép thẻ và bóng khi tạo. |
| ResultPanel → Card → Title và Message → Text | Title 43, Color 48, 57, 80. Message Color 72, 88, 118 | Thử Title 40–43. Cỡ Message khi chơi lấy từ Time Size và Detail Size. |
| HUD → Restart và ResultPanel → Card → Next → Image → Color | 255, 211, 78 | Vàng của hai nút có sẵn. Retry tự chuyển giữa Gold và Mint theo kết quả. |
| Play trong StartPanel, Restart trong HUD, Retry và Next trong ResultPanel → Card → Button → Color Tint | Fade Duration 0,055 giây cho Play và 0,1 cho các nút còn lại | Giữ màu gốc hoặc thử chỉnh Highlighted Color và Pressed Color trên từng nút. Tăng Fade Duration chuyển chậm hơn, thử 0,05–0,15 giây. |
| Game Hud → Button Frame, Warning Sign, Stop Sign, Warning Ring | ButtonFrame, TrafficWarning, TrafficStop, TrafficRing | Sprite trong `Assets/_Game/Art/Generated/Sprites/`. Nên giữ các file gốc và GUID. Nếu thử hình khác, dùng sprite tương thích, gán ngoài Play. |

**Giới hạn.** Góc bo, viền và bóng mặt nút nằm trong `ButtonFrame.png` cao 96 px, gồm 5 px bóng. `ButtonDepth.cs` dùng đúng khung này để dịch hình 3 px khi nhấn mà giữ nguyên vùng bấm. Muốn thay kiểu, gán sprite tương thích ở **Button Frame**, giữ Border trái 34, dưới 36, phải 34, trên 32. Trong `LobbyView.cs`, trạng thái Selected của thẻ luôn cùng màu Normal để tránh lưu dấu sau khi nhả chuột. `GameHud.cs` và `ClockDigits.cs` giữ bố cục tự co, khoảng an toàn và độ rộng chữ số đồng hồ. Tránh sửa tọa độ đang chạy hoặc các ô tham chiếu đối tượng trong nhóm thành phần scene. Thử lại ở 1280×720, 640×308 và 390×648 sau khi đổi cỡ hoặc font.
## Tham chiếu và giới hạn an toàn

Nếu bị mất liên kết, dừng Play trước. Ưu tiên hoàn tác hoặc kéo lại chính tài sản cũ vào ô trống. Với các ô trỏ tới đối tượng, chọn đúng con trong Hierarchy của scene hoặc prefab. Các ô dưới đây là tham chiếu, không có đơn vị hay mức tăng giảm. Thay xong cần lưu và mở Play lại. Không chạy công cụ tạo mới để khôi phục.

| Nơi quản lý | Trường và đối tượng mặc định |
|---|---|
| Board → Game Controller | Board → Board, Hud → GameplayCanvas |
| Board → Board View | Camera Fit → Main Camera, Rim → Rim, Road Base → Base. Car Prefab → `Assets/_Game/Prefabs/CarRoot.prefab`. Cross Traffic Prefab, Road Prefab, Wall Prefab lần lượt là CrossTrafficVisual, RoadTile, WallVisual trong `Assets/_Game/Prefabs/Art/`. |
| CarRoot → Car View | Visual Root → VisualRoot. Body → Mesh Renderer của VisualRoot/CarVisual/Body. Giữ tên và trục, collider, các đèn và Exhaust. |
| Main Camera → Board Camera Fit | Canvas Scaler → GameplayCanvas, Board Area → BoardArea, Header → HUD |
| GameplayCanvas → Game Hud | Start Panel → StartPanel, Play → Play, Header → HUD, Level → Level, Remaining → Progress, Restart → Restart, Result Panel → ResultPanel, Title → Title, Message → Message, Retry → Retry, Retry Label → Label của Retry, Next → Next. |

**Phân loại khi cần thay sâu hơn**

- **A · Chỉnh trực tiếp** bằng các nhóm ở trên. Những trường âm lượng, màu và bộ đếm nhập ở Inspector có Tooltip tiếng Việt.
- **B · Dùng chung** qua một chủ sở hữu mỗi nhóm. Màu đèn, nền và thân nằm tại material dùng chung. Cấu hình động của xe, bãi, âm thanh và sảnh được truyền từ scene. Nếu sau này có nhiều scene dùng đúng một bộ thiết lập, có thể tách bộ đó thành ScriptableObject. Không lưu trạng thái phiên vào asset.
- **C · JSON** nằm trong `Assets/_Game/Resources`. Giữ nguyên `Levels/level_01.json` đến `level_06.json` cho ID, thứ tự, tọa độ, màu, tường và cửa. `Scoring/Stars.json` lưu ngưỡng sao theo phần trăm giây. `Scoring/Traffic.json` điều khiển riêng màn 6, bắt đầu báo sau 5 giây, báo 2 giây, chạy ngang 2 giây, mở 8 giây, xe Compact đi từ trái sang phải. Chỉnh biển không đổi các mốc đó.
- **D · Mã và ràng buộc**. MoveResolver, Pathfinder, Solver và dữ liệu lưu giữ nguyên. Bảy chỗ đỗ, ghép ba, hàng chờ, thứ tự cấp làn, đồng hồ, điểm sao và khóa âm thanh không phải nút tinh chỉnh. Trong CarMotion và CarView, đoạn hãm sát vạch 40 ms, điểm bắt đầu rẽ 0,58, nửa chiều dài xe 0,41 ô, tỉ lệ khi đỗ 0,82 và nội suy Hermite liên quan tới lúc xe nhả làn. Không đặt đường cong hay tốc độ xoay, tăng tốc, vào bãi riêng. Dùng Move Speed để chỉnh đồng bộ. CrossingClip cần đúng biên làn và hình học xe ngang. Không kéo giãn xe hoặc dịch mặt làn để chỉnh độ khó. Thay các quy tắc này cần kiểm lại mô phỏng và replay. Không sửa bộ sinh để đổi một màu đã có.
- **E · Theo dõi**. ID phiên, chỉ số xe, pha giao thông, mốc đồng hồ, trạng thái đứng chờ, lượng âm tức thời và bộ nhớ đệm được tính khi chạy. Theo dõi HUD, cửa sổ Solver và log kiểm thử. Chúng không được lưu thành thông số chỉnh sửa. Ngân sách tìm kiếm thuộc cửa sổ Solver Dashboard, không thuộc cấu hình màn.

## Kiểm tra sau chỉnh

1. Xem lần đầu, sau bỏ lượt, thua, thắng và về sảnh. Màn có thể chơi dùng nền kem và số sao tương ứng. Nút Tiếp tục hoặc Chơi lại vẫn vàng. Thử loa và chuyển focus.
2. Chơi màn 1 để xem chọn, chặn, đỗ, ghép và kết quả. Sang màn 6 quan sát đèn, biển, sọc và nghe âm báo. Thử lần lượt 1280×720, 640×308, 390×648.
3. Khi so với kết quả nghiệm thu, dùng đúng các mặc định. Bản thử có cùng khóa tiến độ và âm thanh. Chơi thủ công có thể cập nhật hồ sơ Editor hiện có. Không xóa PlayerPrefs. Các ca tự động dùng kho trong RAM.
4. Trước bản cuối, kiểm trên Chrome và Edge ở trang trực tiếp và iframe. Thử cú bấm Chơi nhanh, khóa âm thanh của trình duyệt, tắt loa rồi tải lại, chuyển tab và trở lại giữa cảnh báo, qua màn và Chơi lại. Nghe điểm nối của bản nhạc và thử nhiều hiệu ứng chồng nhau. Kết quả Editor chưa xác nhận hành vi Web.
