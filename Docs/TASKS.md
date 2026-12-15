# Danh sách task — 36 giờ làm việc của chủ dự án

DONE là đã đạt tiêu chí ghi trong bảng. REVIEWED là đã qua review trên nhánh task và đang chờ tích hợp vào `develop`. Chỉ giao task phụ thuộc từ SHA đã tích hợp. READY là đủ dependency để giao, TODO là chưa triển khai. RUNNING là đang thực hiện. Thời lượng là ước tính gồm review/tích hợp, không cộng thời gian AI chạy song song. Điều chỉnh theo thời gian còn lại. P0 trước, P1 Solver/polish sau, P2 tùy chọn. Không trì hoãn nộp vì P2.

| ID | Ưu tiên | Thread | Giờ | Phụ thuộc | Sản phẩm / nghiệm thu | Trạng thái |
|---|---|---|---:|---|---|---|
| F01 | P0 | Coordinator | 1 | - | Chốt luật, duyệt API và prefab contract | DONE |
| F02 | P0 | Release | 1 | - | Unity, Git ignore, initial commit, Web Support, build rỗng chạy browser | DONE |
| C01 | P0 | Core | 1.5 | F01,F02 | DTO/domain definition, validate/load level, test schema U15–U17 và U24 | DONE |
| C02 | P0 | Core | 2 | C01 | BFS, truy vết đường, test chặn/mở | DONE |
| C03 | P0 | Core | 2 | C01 | Holder nhóm màu/ghép ba/capacity, test | DONE |
| C04 | P0 | Core | 2 | C02,C03 | Resolver nguyên tử, win/lose/deadlock, regression test | DONE |
| V01 | P0 | Presentation | 1 | F01,F02 | Một scene, camera, cube placeholder, HUD | DONE |
| A01 | P0 | Art | 1 | F01,F02 | Tạo CarVisual, Road/Wall/Holder/Exit tối giản và palette bằng code Editor; dùng primitive nếu chưa đủ đẹp | DONE |
| V02 | P0 | Presentation | 2 | C02,V01 | Render board, ray chọn xe, waypoint, lắc khi chặn; không phụ thuộc A01 | DONE |
| V03 | P0 | Presentation | 2 | C04,V02 | HolderView, match, controller, khóa input, restart/next/result | DONE |
| L01 | P0 | Level Design | 2 | C01 | Màn 1–3 với ý đồ và lời giải thủ công | DONE |
| L02 | P0 | Level Design | 2 | L01,C04 | Màn 4–5, ghi độ khó, lời giải thủ công | DONE |
| R01 | P0 | Release | 1 | V03,L01 | Web MVP host/serve local, smoke test | DONE |
| S01 | P1 | Solver | 2.5 | C04 | DFS giới hạn tìm kiếm, memoization | DONE |
| S02 | P1 | Solver | 1.5 | S01,L02 | Menu Validate/Solve All, báo cáo và replay test | DONE |
| Q01 | P0 | QA | 2.5 | V03,L02 | Chơi đủ 5 màn, cố tình thua, restart, thử màn 6 | DONE |
| A02 | P1 | Art + Presentation | 1 | A01,V03 | Thay visual placeholder, cải thiện model/material/UI đơn giản; test Web | DONE |
| Q02 | P1 | Presentation | 1 | Q01 | Polish input, feedback, không regression | DONE |
| E01 | P2 | Solver | 1.5 | S02,Q01 | Grid Editor tối thiểu save/load/validate/solve; bỏ nếu trễ | DONE |
| R02 | P0 | Release | 2 | Q01,R01 | Deploy Web cuối, repo public, kiểm tra incognito/browser | BLOCKED · RC cục bộ đạt, chờ duyệt công khai |
| R03 | P0 | Owner/Release | 1.5 | Q01,R02 | Hoàn thiện README, AI log, credits và nộp sau khi có link R02 | BLOCKED · đã có bản cục bộ, chờ hai URL và chủ dự án duyệt |
| BUF | P0 | Owner | 2 | - | Dự phòng sửa lỗi, đóng gói, nộp | TODO |

Tổng 36 giờ. A01 có thể song song Core, V02 dùng placeholder nếu A01 chậm. A02 chỉ làm khi MVP hoạt động. Không tiêu thời gian dự phòng cho Garage, concurrent movement hoặc art nâng cao. Nếu hết giờ A01, dùng primitive V01; không chặn gameplay. Nếu E01 chưa làm được, chuyển ngân sách sang QA/dự phòng.

## Chuẩn bị bản ứng viên · 16/12/2026

Mốc giao Q02, phần cục bộ của R02 và E01 là `6fa855024c8a307b388c46f6e7279da97f8872ab`. Bản kết hợp đã thử trong Unity là `aadf1fce973e98bc248794b981743a1059bae855`. Chỉ Coordinator tích hợp vào `develop`. Chưa có phê duyệt chuyển sang `main`, công khai repo, deploy Web hoặc nộp bài.

| Task | Commit và bằng chứng |
|---|---|
| Q02 | `5babfe5` → `667c161`. Chỉ GameHud.cs. Ở canvas 640×308, thông báo tăng từ 8 lên khoảng 13,4 px và chữ nút từ 9 lên 14,9 px. Ảnh trước và sau, 10 vòng resize, focus mô phỏng 5/5. Sau khi bổ sung sự kiện focus UGUI cho phép thử, không cần đổi input hoặc animation. 161/161 EditMode và 6/6 Play Mode. |
| E01 | `6c6bfbb` → `aadf1fc`. Tám tệp mới gồm bốn tệp C# và bốn .meta. 124 GUID duy nhất. Trên bản sao commit nguồn, 173/173 EditMode và 6/6 Play Mode. Sau đó, probe mở cửa sổ qua menu Unity, sửa lưới qua mã, đánh dấu thay đổi, validate, lưu, nạp và giải lại tới Win. Hộp thoại chọn file và thao tác chuột thật chưa thử. |
| QA-RC | Từ git archive của `aadf1fc`, QA đối chiếu 256/256 tệp nguồn. Unity 6000.3.10f1 đạt 173/173 EditMode và 6/6 Play Mode. Coordinator so XML với 161 + 6 ca cũ, không thiếu hay bỏ qua ca nào. Năm lời giải replay 69 lượt tới Win. Tám chuỗi P04 khớp 99 lượt, gồm thua đầy khay màn 3–5. P01–P05 đạt bằng input ảo. Đúng năm JSON, màn 6 chỉ trong RAM. |
| R02-PREP | Clone cục bộ tại mốc giao việc, git fsck đạt, đủ 120 GUID trước E01. Kiểm tra mã băm, MIME, Brotli và WASM trên Web đợt 6. Đã nhận diện thông tin tác giả Git và đường dẫn máy cần duyệt. Xem [checklist phát hành](RELEASE_CHECKLIST.md). |

Bằng chứng cục bộ nằm trong Builds của từng checkout. Presentation dùng `Q02/`, Solver dùng `E01/Checks/`, Coordinator dùng `Coordination/E01-6c6bfbb/`, QA dùng `QA-RC/aadf1fc/` và Release dùng `R02/Prep-6fa8550/`. Không lấy các thay đổi cấu hình Unity tự ghi vào bản tích hợp.

### Nghiệm thu Web RC cục bộ

Gói nguồn của QA và Release khớp SHA-256. EditMode cho Web đạt 173/173. BuildReport ghi thành công, 0 lỗi và 0 cảnh báo. Chỉ đóng gói Gameplay, đủ năm JSON và font, không có fixture, Solver, assembly Editor hay test trong runtime.

| Kiểm tra | Kết quả trên từng trình duyệt Chrome và Edge |
|---|---|
| W01 cục bộ | Nạp được Web qua HTTP loopback, đúng MIME và Brotli, WASM hợp lệ. |
| W02 | 69 lượt thắng cả năm màn, 7 lượt thua màn 3 và 22 lượt iframe. Coordinator đối chiếu độc lập 98 ID và thứ tự màu trong khay. |
| W03, P05 | 166/166 mẫu bố cục. 165/165 mẫu khay khi đứng yên, loại ảnh xe đang chạy. 27/27 mẫu fullscreen bổ sung. Chơi lại giữa animation, click hai biên và sau fullscreen đạt. |
| Q02, A05 | HUD và kết quả dễ đọc hơn ở 640×360, đủ dấu, đủ bảy ô. Kiểm tra năm màu, lắc, vào khay và ghép. Chưa tái hiện lỗi focus sau fullscreen trong lượt này. |

ZIP `CarMatch-Web-RC-aadf1fc.zip` tại `Builds/R02/Prep-6fa8550/RC-aadf1fc/` của Release, SHA-256 `584CF5C17FD8F94C154AB44EBB966831CCBEAFD262AC72D703D166182A232299`. Cả năm tệp bên trong khớp bản đã chạy. Đối chiếu bằng chứng không tính thêm lượt chơi.

Chưa ghi nhận P0/P1 mới trong phạm vi trên. Console vẫn có lỗi shader Hidden, INVALID_ENUM, INVALID_OPERATION và cảnh báo framebuffer như đợt 6. AudioContext hoạt động sau tương tác. Chưa thử URL công khai, clone ẩn danh, iframe khác nguồn, thiết bị thật, GPU khác hay phục hồi khi nguồn lỗi được sửa trong phiên. Chưa có playtest trực tiếp của chủ dự án.

QA kiểm tra độc lập HTTP và ZIP, đọc pixel và tính lại 196 trạng thái khay từ dữ liệu của hai trình duyệt. Khớp 196/196 lượt. Hai ảnh đầu của Edge tối hơn, khay vẫn trống đúng trạng thái. Release thực hiện thao tác trên trình duyệt. Xem `Builds/QA-RC/aadf1fc/WebReview/QA-WEB-RC.md` của QA.

### R03 cục bộ

[README](../README.md) từ `a9df6e2` đã tích hợp ở `da84306`. Đã kiểm tra bốn câu trả lời, bảy liên kết nội bộ, số liệu màn và credits. [Nhật ký AI](../AI_LOG.md) có 15 dòng công việc. Hai URL công khai chưa có. Cần chủ dự án xác nhận nội dung cá nhân và quyền phân phối trước khi thực hiện [checklist phát hành](RELEASE_CHECKLIST.md). Các bước công khai và nộp chưa thực hiện.

## Tích hợp đợt 6 · 16/12/2026

Từ `5dee3cbc79ede732207fe827c18267d2710b0733` trên `develop`, đã tích hợp bốn nhánh không xung đột. Đã đối chiếu cả 25 đường dẫn với từng commit nguồn. Giữ nguyên `main`. Release dùng SHA `9c2d1c7` của commit tài liệu sau `6581a91` để kiểm tra Web.

| Task | Commit nguồn | Merge | Kết quả |
|---|---|---|---|
| R01 | `release/r01` · `6a910ee` | `9baf97c` | DONE · Web MVP và sửa resize đã đạt trên bản kết hợp. Gameplay là scene duy nhất bật, template PROJECT:CarMatch. |
| Q01 | `qa/q01` · `8aeb2a3` | `3b892b6` | DONE · đạt luồng năm màn, cố tình thua, chơi lại và fixture màn 6 trong RAM. [QA_REPORT](QA_REPORT.md#web-q01) đã ghi kết quả hồi quy Web. |
| S02 | `solver/s02` · `b3f1de4` | `f7482b2` | DONE · Validate All Levels và Solve All Levels chỉ chạy trong Editor, dùng chung Domain và xác nhận replay qua MoveResolver. |
| A02 | `presentation/a02` · `bc62592`, `b518532` | `6581a91` | DONE · CarVisual và font CarMatchRound đã đạt A05 trên Web cục bộ. |

### Kiểm chứng trên checkout chính

- Unity 6000.3.10f1 tại `6581a914545bb950b7c8504a913cb030e4aeb0ae`. EditMode 161/161, gồm 12 ca PuzzleSolver và 6 ca SolverMenu. Năm lời giải replay thành công trong 69 lượt. Play Mode 6/6, không bỏ qua ca nào. P01–P05 dùng input ảo, gồm tám chuỗi 99 lượt, thua đầy khay màn 3–5, Retry, Next, kết thúc một lần, deadlock và resize. Màn 6 chỉ có trong fixture. Ảnh P05 ghi 1/1 vì nạp riêng dữ liệu màn 5 để kiểm tra bố cục.
- Có 120 GUID riêng biệt. Chỉ đổi hai file ProjectSettings thuộc Release, không lấy thay đổi cấu hình cục bộ ở worktree Solver và QA. Không sửa API hoặc luật. Ba file sửa font khớp mã băm của bản đã thử. Không đưa A02TextProbe vào Git. Giữ bốn khoảng trắng cuối dòng của trường YAML trống do Unity ghi trong CarMatchRound.ttf.meta, đây là bốn cảnh báo duy nhất của git diff --check từ mốc trước đợt 6.
- Bằng chứng cục bộ trong `Builds/Integration/6581a91/` gồm EditMode.xml, PlayMode.xml, log, Solver.txt, QA.txt và ảnh. Kết quả trên bản sao trước tích hợp ở `Builds/Integration/Review6Fix/`.

### Nghiệm thu Web cục bộ · 16/12/2026

**A02 đạt A05 và hoàn tất.** Release đã build bằng Unity 6000.3.10f1 từ `9c2d1c70044cc5925ce1fac6994af005ebd4e557`. EditMode 161/161, BuildReport thành công với 0 lỗi và 0 cảnh báo. Đã đối chiếu 5/5 mã băm sản phẩm. [Báo cáo QA](QA_REPORT.md#web-q01) tại `daa3c74` được tích hợp ở `7c384a7`. Chỉ có tài liệu thay đổi sau bản đã thử.

| Phạm vi | Kết quả trên từng trình duyệt Chrome và Edge |
|---|---|
| W01 cục bộ | 11/11 phản hồi HTTP 200, đúng MIME và Brotli, nạp WASM và năm JSON. Còn chờ URL công khai. |
| W02 | 76/76 lượt trang chính gồm 69 lượt thắng và 7 lượt thua màn 3. Thêm 22/22 lượt iframe. Coordinator đối chiếu chuỗi ID và màu khay trong dữ liệu Release với LEVEL_RESULTS và JSON. |
| W03 và P05 | 154/154 mẫu bố cục, 153/153 mẫu khay sau khi loại ảnh xe đang chạy, 15/15 mẫu fullscreen bổ sung. Không tái hiện lỗi tràn canvas. |
| A05 | Ảnh Web xác nhận xe đủ năm màu, rẽ, lắc, vào khay và ghép. Font CarMatchRound hiển thị đúng dấu ở HUD, nút và bảng kết quả. Hai lỗi P1 về resize và chữ đã đạt kiểm tra hồi quy trong phạm vi này. |

Release chạy trình duyệt bằng input tự động. QA kiểm tra HTTP, mã băm và đối chiếu bằng chứng. Lượt chơi độc lập của QA vẫn **BLOCKED** vì Computer Use không xác minh được quyền truy cập URL. Chưa có kiểm thử thiết bị thật, iframe khác nguồn hoặc clone ẩn danh từ repo công khai. Chưa thử phục hồi trong cùng phiên sau khi nguồn dữ liệu lỗi được sửa.

Theo dõi chữ nhỏ ở 640×360, Chrome từng mất focus khi chuyển fullscreen và cảnh báo shader Hidden, INVALID_ENUM, INVALID_OPERATION, framebuffer ở cả hai trình duyệt. Chưa ghi nhận ảnh hưởng đến luồng chơi trong dữ liệu đã xem. Bằng chứng tại `CarMatch-Release/Builds/R01/Wave6-9c2d1c7/` và `Builds/Integration/6581a91/Handoff/WebReview.txt` trên máy kiểm thử.

### Bàn giao

[Prompt R02 và Q02](THREADS.md) dùng lại worktree Release và Presentation. Có thể chuẩn bị phát hành cục bộ song song với kiểm tra khả năng đọc và thao tác. Nếu Q02 thay đổi bản game, cần build và kiểm tra lại SHA mới trước khi phát hành. R02 chưa triển khai công khai. R03 chờ R02. E01 là P2, ưu tiên sau các việc bắt buộc. Chủ dự án còn cần chơi thử để ghi thời gian, số lần thử và đánh giá độ khó.

## Tích hợp đợt 5 · 15/12/2026

Từ `965215a` trên `develop`, V03 (`fac3f05`) đã tích hợp tại `8793714`, L02 (`e9e18d9`) tại `d864cb6` và S01 (`357ddcb`) tại `24593866a869fc248199fa47adcd0c2531ee26aa`. Không có xung đột. Đúng 14 file S01 khớp mã băm đã review. Không đưa ba file cấu hình từ worktree Solver vào đợt tích hợp. Giữ nguyên `main`.

### Kiểm chứng trên checkout chính

- Unity 6000.3.10f1 đạt 157/157 EditMode trước và sau khi gỡ mã kiểm tra tạm. Gồm 143 ca cũ và 14 ca Solver U18–U22. Không bỏ qua ca nào. Cả ba lần chạy Unity đều thoát mã 0. Đối chiếu 110 GUID riêng biệt, mở lại Gameplay.unity đúng GUID scene và CarRoot, không thiếu script hay prefab. Không thấy ngoại lệ UnityEditor.Search từng gặp trên bản sao.
- Play Mode đạt 177 điều kiện trong 6.342 khung hình bằng chuột và cảm ứng ảo. Tám chuỗi với 99 lượt qua năm màn, gồm năm lần thắng và ba nhánh đầy khay. Kiểm tra khóa input, xe bị chặn, restart, chuyển màn, thay đổi kích thước, lỗi nạp dữ liệu và deadlock giả lập. Màn 5 hiện hoàn thành, ẩn Next và chơi lại được.
- LoadAll nạp đúng thứ tự năm màn. 185/185 ô ngoài tường thông tới cửa khi bỏ xe. Màn 4 có 2/18 xe đi được ban đầu và màn 5 có 3/24. Đỉnh khay sau ghép của hai chuỗi thắng trong [LEVEL_RESULTS.md](LEVEL_RESULTS.md) đều là 6. Hai nhánh thua đầy khay ở lượt 10 và 13.
- Solver dùng chung Pathfinder và MoveResolver, chỉ tham chiếu Domain và thư viện C# chuẩn trong Editor. Giới hạn 100.000 trạng thái và 5.000 ms mỗi màn cho năm lời giải. Replay độc lập 69 lượt đều tới Win, khớp đỉnh khay. Giới hạn một trạng thái trả LimitReached ở cả năm màn. Sau 11 lượt đầu của chuỗi thắng màn 5, 22/25 cặp tiếp theo đầy khay. Ba cặp `11 → 14`, `12 → 15`, `23 → 20` đều replay tiếp được tới Win.
- Bằng chứng cục bộ trong `Builds/Integration/2459386/` gồm EditMode.xml, EditMode-final.xml, PlayMode.log, Checks.txt, Verification.txt, ảnh và bản sao mã kiểm tra. U21 trong bộ test chính thức chỉ liệt kê màn 1–3. S02 cần đưa replay năm màn vào kiểm thử thường xuyên.

### Bàn giao đợt 6

Dùng SHA của commit tài liệu chốt đợt 5 cho [các prompt](THREADS.md). R01 và Q01 là P0, có thể chạy song song với S02 và A02. R01 cần đổi danh sách build từ SampleScene sang Gameplay và chạy Web thật. QA giữ bản nháp QA_REPORT.md, thử fixture màn 6 và phối hợp chủ dự án kiểm tra input thật, ghi thời gian, số lần thử, so sánh độ khó màn 5 với màn 1. Presentation phụ trách A02, phối hợp kiểm thử Web sau khi gắn hình ảnh. Solver giữ riêng các thay đổi cấu hình chưa stage. Chưa xác nhận gameplay trên Web hoặc playtest của chủ dự án.

## Lịch sử review V03 trước tích hợp · 15/12/2026

V03 đạt tiêu chí ở cấp nhánh và chờ tích hợp. Chưa đổi trạng thái L02, R01, A02 hoặc Q01 dựa trên bản sao kiểm thử.

- `presentation/v03` tại `fac3f05` có commit cha `965215a`. Thay BoardPreview và BoardFixtures bằng GameController, GameHud, HolderView, cập nhật BoardView, CarView và Gameplay.unity. Giữ GUID scene và prefab. Không đổi luật, API v1, Domain, Data, JSON, Art, Packages hoặc ProjectSettings. Chỉ thấy khoảng trắng cuối dòng ở 23 trường YAML trống do Unity ghi.
- Đã đối chiếu diff và bằng chứng Presentation trong `Assets/_Game/Scenes/.V03.tmp/` tại worktree Presentation. EditMode.xml có 143/143 ca đạt, cùng danh sách ca với đợt 4. PlayMode.log ghi 90 điều kiện đạt trong 2.449 khung hình trên ba màn thật, gồm bốn chuỗi L01 với 34 lượt. Kiểm tra Play Mode dùng script tạm, tách khỏi 143 ca EditMode.
- P01–P04 đã thử click đúp, chặn click xuyên UI, xe bị chặn, restart lúc xe chạy, lúc ghép và trước khi hiện kết quả, chơi lại sau thua, Next và hoàn thành. Ngoài ra có kiểm tra dữ liệu rỗng, thử lại, deadlock ban đầu và ID thưa bằng dữ liệu trong bộ nhớ. P05 mới thử chuột và cảm ứng ảo với RenderTexture dọc/ngang, gồm resize khi vào khay. Chưa thử chuột thật, cảm ứng thiết bị thật, nhúng trang Web hay fullscreen trình duyệt.
- Coordinator thử tương thích trên bản sao riêng lấy V03 từ `fac3f05` và hai JSON cùng .meta của L02 từ `e9e18d9`. Không có file chồng chéo, 103 GUID duy nhất. Unity 6000.3.10f1 đạt 143/143 EditMode. Hai lần chạy Play Mode với bộ kiểm tra mở rộng đều đạt 177 điều kiện mỗi lần, 99 lượt qua tám chuỗi. Cả năm màn đều thắng được, ba nhánh thua ở màn 3–5 đều do đầy khay. Màn 3 và 4 cho đi tiếp, màn 5 hiện hoàn thành đúng một lần và ẩn Next.
- Cả hai lần Play Mode thoát mã 0 nhưng có một ArgumentOutOfRangeException mỗi lần khi UnityEditor.Search.SearchDatabase lập chỉ mục lúc khởi động. Stack trace không có mã CarMatch. Chưa thấy ảnh hưởng đến gameplay. Cần đối chiếu Console khi mở checkout chính sau tích hợp. Bằng chứng cục bộ trong `Builds/Integration/fac3f05/` gồm EditMode.xml, PlayMode.log, PlayMode-repeat.log, Checks.txt, mã kiểm tra và ảnh.
- Sau khi V03 được duyệt và tích hợp, [giao R01 và A02](THREADS.md) từ cùng SHA đã kiểm thử. R01 ưu tiên cập nhật scene build từ SampleScene sang Gameplay.unity, build và chạy Web cục bộ. A02 do Presentation gắn visual A01, Art chỉ chỉnh tài sản thuộc phạm vi riêng khi cần. Chỉ chạy Q01 sau khi cả V03 và L02 được tích hợp. S01 không phụ thuộc V03.

## Nghiệm thu và tích hợp C04 · 15/12/2026

- Đã tích hợp `core/c04` (`0e1a321`) vào `develop` từ `9cba9d9` tại `48f9e50`. Tám file mới gồm ba lớp Domain, một file test và bốn .meta. Cả 100 GUID đều duy nhất. Không đổi API v1, scene, cấu hình hay module khác. Domain chỉ tham chiếu netstandard.
- Coordinator chạy lại Unity 6000.3.10f1 EditMode tại worktree Core. Đạt 143/143 ca, gồm đủ 121 ca trước và 22 ca MoveResolverTests. Bao phủ U06, U09–U14, U25, U26, ID thưa, khởi tạo lại, cờ kết thúc cũ, giữ nguyên state cha và snapshot, thứ tự ưu tiên khi khay đầy đồng thời hết đường.
- Replay độc lập bằng LoadFromJson, CreateInitialState và TryApplyMove trên ba JSON thật. Các chuỗi [L01](LEVEL_RESULTS.md) lần lượt thắng sau 6, 9 và 12 lượt. Đỉnh khay sau ghép lần lượt là 2, 3 và 6 xe. Màn 3 lượt 7 chọn 8 ghép [0,5,8], còn [1,4,2,3] và tiếp tục Playing. Chọn 7 từ cùng sáu lượt đầu dẫn đến Lose/HolderFull với bảy xe trong khay và năm xe trên bàn.
- Đã kiểm tra thêm 379 lần gọi thử các ID trên những trạng thái trước từng lượt, gồm ID lạ, xe bị chặn và xe đã lấy. Bằng chứng cục bộ ở `Builds/Integration/0e1a321/` gồm EditMode.xml, EditMode.log và Replay.txt. Bốn chuỗi replay là kiểm tra riêng ngoài bộ EditMode.
- Sau merge, Unity 6000.3.10f1 chạy lại EditMode trên checkout chính tại `48f9e50` đạt 143/143, không bỏ qua ca nào, mã thoát 0. Đã replay lại 34 lượt và 379 lần gọi thử bằng assembly vừa biên dịch. Tên các ca đạt và kết quả replay khớp với worktree Core. Bằng chứng cục bộ trong `Builds/Integration/48f9e50/` gồm EditMode.xml, EditMode.log và Replay.txt.
- C01–C04 đã hoàn tất ở tầng Domain. [V03, L02, S01](THREADS.md) đủ điều kiện chạy song song từ cùng SHA bàn giao sau commit tài liệu. Ưu tiên V03 và L02. V03 dùng ba màn hiện có trước khi tích hợp L02, sau đó kiểm tra lại luồng qua đủ năm màn. S02 chờ S01 và L02.
- V02 còn dùng bàn thử. Chưa kiểm tra C04 với GameController, UI, animation, restart, next, Game View hoặc Web. P01–P05 trên gameplay thật chờ V03. Q01 thực thi chờ cả V03 và L02. R01 vẫn chờ V03.

## Tích hợp C03 và V02 · 15/12/2026

- Từ `8ec5051` trên `develop`, C03 (`2cd0b24`) đã tích hợp tại `68dc365` và V02 (`9d23b3b`) tại `a08205c`. Không có xung đột. Cả 96 GUID đều duy nhất. Dùng SHA của commit tài liệu sau hai lần merge để giao [C04](THREADS.md).
- Unity 6000.3.10f1 trên checkout chính mở lại Gameplay.unity, giữ GUID scene và CarRoot, không thiếu script hay prefab. LoadAll nạp đúng thứ tự level_01, level_02, level_03. Phần trình diễn V02 vẫn dùng hai bàn thử 6×6 và 9×7 riêng.
- Play Mode batch đạt 39/39 điều kiện trong 532 khung hình. Đã thử chuột và cảm ứng ảo, chặn click xuyên HUD/khay, lắc xe ID 10, xe ID 105 đi qua 8 điểm tới cửa, click đúp, đổi bàn và đổi kích thước khi đang di chuyển. Camera dùng RenderTexture. Xe trở lại ô cũ để thử tiếp. Cần kiểm tra Game View với chuột thật và Web riêng.
- Sau khi gỡ script kiểm tra tạm, EditMode đạt 121/121, không bỏ qua ca nào. Gồm 4 Foundation, 83 Validator, 5 Repository, 18 Pathfinder và 11 HolderRules. Cả hai lần chạy Unity thoát mã 0. Bằng chứng cục bộ trong `Builds/Integration/a08205c/` gồm EditMode.xml, EditMode.log, PlayMode.log, ảnh và bản sao script kiểm tra.
- Đối chiếu 34 lượt của bốn chuỗi [L01](LEVEL_RESULTS.md) bằng Pathfinder và HolderRules trên JSON thật. Đường đi và khay sau từng lượt đều đúng dự kiến. Ở lượt 7 màn 3, ID 8 ghép [0,5,8] còn bốn xe, ID 7 không ghép và khay đủ bảy xe. Xem HolderPaths.txt cùng thư mục. C04 phải xác nhận trạng thái kết thúc qua MoveResolver.
- Đủ điều kiện giao C04. Sau khi C04 được duyệt và tích hợp, V03, L02 và S01 có thể chạy song song. Ưu tiên V03 và L02. Release cập nhật danh sách scene build trước R01. Q01 thực thi chờ V03 và L02.

## Tích hợp C02, L01 và V01 · 15/12/2026

- Từ `1228e6a` trên `develop`, đã tích hợp C02 (`f79ed68`) tại `d47a392`, L01 (`3d684ab`) tại `854a614` và V01 (`2cfd594`) tại `af83f99`. Dùng SHA bàn giao sau commit tài liệu để bắt đầu đợt 3.
- Unity 6000.3.10f1 chạy EditMode trên checkout chính tại `af83f99` đạt 110/110 ca, gồm 4 Foundation, 83 Validator, 5 Repository và 18 Pathfinder. Không bỏ qua ca nào. Bằng chứng cục bộ trong `Builds/Integration/af83f99/EditMode.xml` và `EditMode.log`.
- Nạp ba JSON bằng LoadFromJson với assembly vừa biên dịch trên checkout chính. GetLegalMoves và FindExitPath nhất quán trên 4.672 cấu hình xe còn trên bàn, tổng cộng 27.072 truy vấn. Đây là các tập con của xe từng màn, có cả cấu hình chưa chắc đạt được khi chơi. Kết quả trong `Builds/Integration/af83f99/Paths.txt`.
- Kiểm tra thêm bằng Unity batch trên bản sao Assets, Packages và ProjectSettings từ `af83f99` với script kiểm tra riêng. LevelRepository.LoadAll nạp đủ ba màn theo thứ tự. Mở Gameplay.unity, duyệt 144 đối tượng, không thiếu script hoặc prefab. Đã kiểm tra camera và tham chiếu vùng bàn, HUD, 15 CarRoot và 7 ô khay. Xem `Builds/Integration/af83f99/Probe.log` và `Wave2Probe.cs.txt`. Chưa kiểm tra Game View trực tiếp.
- Cả 34 lượt trong bốn chuỗi [L01](LEVEL_RESULTS.md) đều có đường ra. Sau sáu lượt đầu màn 3, các ID hợp lệ là 6, 7, 8, 9. Chỉ xét đường đi với khay rỗng. Sau C04, replay từ state mới từng chuỗi để xác nhận ghép, thắng và thua, nhất là chọn 8 hoặc 7 ở lượt thứ bảy.
- V01 hoàn thành phạm vi scene tạm. Chủ dự án cần kiểm tra Game View dọc và ngang tại checkout chính. HUD và nút Chơi lại còn tạm. Release cần cập nhật danh sách build từ SampleScene sang `Assets/_Game/Scenes/Gameplay.unity` trước khi thử Web. Chưa chạy Web cho scene này.
- [C03 và V02](THREADS.md) có thể giao song song. C04 chờ C03. Sau C04, L02 đủ điều kiện và V03 còn cần V02. R01 chờ V03. Q01 thực thi cần V03 và L02.

## Tích hợp C01 và A01 · 15/12/2026

- Trên `develop`, C01 (`215c5f2`) được tích hợp tại `875cac2`, A01 (`7ed4e45`) tại `7a1c0bf`. Unity 6000.3.10f1 chạy EditMode trên checkout chính đạt 92/92 ca, gồm 4 Domain, 83 Validator và 5 Repository. U17 dùng nguồn JSON giả. Kiểm tra LoadAll với màn thật khi có L01.
- Unity tự thêm AssetVersion của URP cho chín material lúc import. Commit `9eacf10` giữ phần này. Chạy lại Generate Base Assets sau import không làm đổi nội dung của 109 file trong Assets/_Game. Đã kiểm tra năm prefab, GUID và tham chiếu. Gameplay, hiển thị trên board/khay thật và Web có art còn chờ V02, V03, A02 và Release.
- Bằng chứng cục bộ ở `Builds/Integration/7a1c0bf/` gồm EditMode.xml, EditMode.log, Art.log và hai danh sách mã băm. Chạy lại sau commit metadata đạt 92/92 ca, không phát sinh thay đổi Assets, Packages hoặc ProjectSettings. Kết quả trong `Builds/Integration/9eacf10/EditMode.xml`. Git bỏ qua thư mục build.
- [Prompt bàn giao](THREADS.md) cho C02, L01 và V01 có thể dùng song song. C03 cũng đủ dependency. Với một thread Core, giao C02 trước rồi giao C03 riêng. C04 cần cả C02 và C03. Q01 thực thi vẫn chờ V03 và L02.

## Kiểm chứng Foundation · 15/12/2026

- F01 dùng [API v1](API_CONTRACT.md) và [prefab v1](ASSET_PIPELINE.md). Ví dụ JSON đã parse cú pháp. Ở mốc Foundation, các API C# và test gameplay còn chờ triển khai.
- F02 khởi tạo main tại `dd906db`. Dùng commit hoàn tất Foundation sau đó làm mốc bàn giao. Unity CLI 1.0.0-beta.12 nhận Editor 6000.3.10f1 và WebGLSupport. Checkout chính giữ StandaloneWindows64.
- Build bản sao Assets, Packages, ProjectSettings với SampleScene qua `unity build`, target WebGL, `--execute-method FoundationBuild.BuildWeb` gọi BuildPipeline.BuildPlayer chỉ trong bản sao. Kết quả Success, mã 0. Không có Build Profile hoặc script build cố định trong repo. Log có thông báo LicensingClient failed validation, sau đó Unity xác nhận entitlement.
- Hai lần chạy HTTP cục bộ trên Chrome headless 159 đều tải được data và WebAssembly nén Brotli, ẩn thanh tải và tạo WebGL 2. Đã xem khung hình skybox 960 × 600. Bằng chứng cục bộ trong `Builds/Foundation/` gồm web.log, browser.log, smoke-report.json và frame.png. Git bỏ qua thư mục này.
- R01 cần kiểm tra lại trên trình duyệt có giao diện và gameplay thật. Console có INVALID_ENUM, AudioContext chờ thao tác và báo ba shader ẩn không hỗ trợ (CoreCopy, StencilDitherMaskSeed, HDRDebugView). Khi host cần phục vụ file .br với Content-Encoding br và .wasm.br với Content-Type application/wasm như lần thử. Chưa kiểm chứng Edge, hosting công khai, input hay gameplay.

## Mốc
- Kết thúc setup: duyệt luật/JSON/API, xác nhận Web build rỗng.
- Cuối 16/12: một màn hoàn chỉnh và lý tưởng có 3 màn trên Web MVP; nếu không, dừng tùy chọn.
- 17/12: 5 màn kiểm chứng, Solver nếu khả thi, deploy candidate trước khi thêm Editor.
- 12:00 18/12 (GMT+7): sẵn sàng nộp; deadline 17:00. Khóa tính năng, nộp sớm.

## Thread và quyền sở hữu
Nhánh làm việc chính là `develop`. Task mới lấy SHA gốc từ `develop` sau khi các dependency đã được tích hợp. Các task đã duyệt được tích hợp và kiểm thử trên `develop`. Chỉ đưa bản hoàn tất vào `main` sau khi chủ dự án duyệt bản cuối.

[THREADS.md](THREADS.md) phân quyền cho 8 thread và có prompt cho Core, Art và QA. Core và Solver sở hữu unit test theo module. QA sở hữu test tích hợp và báo cáo. QA có thể chuẩn bị biểu mẫu trước Q01 trong ngân sách Q01. Chưa chạy test khi chỉ có biểu mẫu.

L01 chỉ cần C01, replay chuỗi thủ công sau C04. Chỉ một thread sửa gameplay scene. Chủ dự án review từng diff và tích hợp. Nếu A02/Q02 làm thay đổi bản đã QA, kiểm thử lại phần ảnh hưởng và build Web cuối trước R02.

## Mẫu giao task
Đọc AGENTS.md và Docs liên quan. Chỉ thực hiện [task ID] trên [branch/worktree] từ [base commit]. File sở hữu: [...]. Phụ thuộc: [...]. Nghiệm thu: [...]. Không đổi contract chưa duyệt. Báo file thay đổi, kiểm chứng thật, blocker và bước Unity cần làm. Dừng sau task.
