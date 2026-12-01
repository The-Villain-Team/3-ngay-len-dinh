---
name: fe-world-art
description: World art for "3 Ngày lên đỉnh" — backgrounds/parallax, train carriage pieces, seats, characters (stand/sit/walk), foreground props, Investigate spots drawn with SpriteRenderer. Use when creating, exporting or swapping greybox sprites in the game world.
---

# Frontend: World Art

> Trạng thái (cập nhật 2026-11-30):
> - **Characters:** đã thử nghiệm 2 vòng trên 2 nhân vật REF1 (kết quả: `CHARACTER_LOG.md`).
> - **Train:** có bản đầu (PROPOSED), **chưa thử vẽ**; nên bắt đầu bằng một cụm mẫu (`TRAIN_STYLE.md` §2.2).
> - **Seats:** có bản đầu (PROPOSED), **chưa thử vẽ**; nên bắt đầu bằng cụm mẫu chung với toa (`SEAT_STYLE.md` §2.2).
> - **Foreground:** có bản đầu (PROPOSED), **chưa thử vẽ**; game chưa có gì ở layer này nên có nhiều đề xuất chờ Art Lead duyệt (`FOREGROUND_STYLE.md` Phần 3).
> - **Môi trường (Train, Seats, Foreground, Backgrounds)** dùng chung `ENVIRONMENT_COMMON.md` (đọc trước file riêng).
> - **Backgrounds:** có bản đầu (PROPOSED), **chưa thử vẽ**; giờ trong ngày và cuộn parallax còn mở nên có nhiều đề xuất chờ Art Lead duyệt (`BACKGROUND_STYLE.md` Phần 3).
> - **InvestigateSpots:** có bản đầu (PROPOSED), **chưa thử vẽ**. **Không phải môi trường**: là chi tiết trên người NPC nên kế thừa `CHARACTER_STYLE.md`, không kế thừa `ENVIRONMENT_COMMON.md`; nguồn hình là JSON (`INVESTIGATE_STYLE.md` Phần 3 có đề xuất chờ Art Lead duyệt).
> - **Cả 6 thành phần của WorldArt đã có skill bản đầu.** Việc còn lại là chạy thử và duyệt các câu mở.
> - **Ánh sáng và animation chưa chốt** (§1.5): sprite không được mang sẵn ánh sáng.
> Trước khi làm: đọc `.claude/skills/fe-common/SKILL.md` và `Documentation/Design/FRONTEND_GUIDE.md` §2–§4.
> Số liệu dưới đây là **BASELINE FOR TESTING**, Art Lead chốt sau khi làm thêm vài asset.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Phần 1** | Dùng chung cho mọi WorldArt: phạm vi, thang đo, quy tắc chung, Sorting Layer, ánh sáng/animation chưa chốt | Mọi loại WorldArt |
| **Phần 2** | Characters: tài liệu cần đọc, chiều cao, khung vẽ, dáng, công cụ | Vẽ nhân vật |
| **Phần 3** | Train: tài liệu cần đọc, xương game, khung vẽ mô-đun, kích thước | Vẽ toa tàu |
| **Phần 4** | Seats: tài liệu cần đọc, xương game, khung vẽ mô-đun | Vẽ ghế |
| **Phần 5** | Foreground: tài liệu cần đọc, hiện trạng game, khung vẽ mô-đun | Vẽ tiền cảnh |
| **Phần 6** | Backgrounds: tài liệu cần đọc, hiện trạng game, khung vẽ lớp | Vẽ cảnh ngoài cửa sổ |
| **Phần 7** | InvestigateSpots: tài liệu cần đọc, hiện trạng game, khung vẽ chi tiết | Vẽ chi tiết điều tra trên NPC |
| **Phần 8** | Xuất SVG → PNG, import, gắn vào Unity (Characters, Train, Seats, Foreground, Backgrounds, InvestigateSpots), lưu, chụp | Sau khi vẽ xong |
| **Phần 9** | Checklist "asset xong" (cả 6 thành phần) | Trước khi báo xong |
| **Phần 10** | Còn mở | Xem việc chưa chốt |

**File phụ theo thành phần** (cùng thư mục; mỗi thành phần có cùng cấu trúc: Nguyên tắc nền → Phần 1 quy tắc thiết kế → Phần 2 làm việc với REF → Phần 3 chưa chốt → Phụ lục Sổ bẫy):

| Thành phần | Quy tắc, quy trình, cổng, Sổ bẫy | Nhật ký và số đo REF1 (**không phải quy tắc**, khi vẽ không cần đọc) | Trạng thái |
|---|---|---|---|
| Characters | `CHARACTER_STYLE.md` | `CHARACTER_LOG.md` | Đã thử 2 vòng |
| Train | `TRAIN_STYLE.md` | `TRAIN_LOG.md` | PROPOSED, chưa thử |
| Môi trường: phần dùng chung | `ENVIRONMENT_COMMON.md` (ngôn ngữ vẽ, ánh sáng, liền mạch, lỗi vector E22–E30, test K1/K4/K5/K6, Sorting Layer, công cụ) | không có | PROPOSED, chưa thử |
| Seats | `SEAT_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md` và `TRAIN_STYLE.md`) | `SEAT_LOG.md` | PROPOSED, chưa thử |
| Foreground | `FOREGROUND_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md` và `TRAIN_STYLE.md`) | `FOREGROUND_LOG.md` | PROPOSED, chưa thử |
| Backgrounds | `BACKGROUND_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md`; đọc thêm `TRAIN_STYLE.md` §1.7) | `BACKGROUND_LOG.md` | PROPOSED, chưa thử |
| InvestigateSpots | `INVESTIGATE_STYLE.md` (kế thừa **`CHARACTER_STYLE.md`**, không phải `ENVIRONMENT_COMMON.md`) | `INVESTIGATE_LOG.md` (kiểm kê 25 điểm điều tra từ JSON) | PROPOSED, chưa thử |

Khi thêm thành phần mới: tạo `<TÊN>_STYLE.md` + `<TÊN>_LOG.md` theo cùng cấu trúc, rồi thêm vào bảng trên.
Quy tắc dùng chung của các thành phần môi trường nằm ở `ENVIRONMENT_COMMON.md` (đã tách khỏi `TRAIN_STYLE.md` khi có thành phần thứ ba, 2026-11-30). **Thứ tự đọc cho môi trường:** `ENVIRONMENT_COMMON.md` → `TRAIN_STYLE.md` (toa; ghế và tiền cảnh dựa vào) → file riêng của thành phần. Backgrounds kế thừa file chung và có thêm quy tắc riêng (độ sâu, độ phủ, bầu trời/giờ, parallax) trong `BACKGROUND_STYLE.md`.

---

# PHẦN 1. DÙNG CHUNG CHO MỌI WORLDART

## 1.1 Phạm vi

`Frontend/WorldArt/` — `Backgrounds`, `Train`, `Seats`, `Characters`, `Foreground`, `InvestigateSpots`.

## 1.2 Thang đo

**Hằng số của game (áp dụng cho mọi WorldArt):**
- REF1 (1672×941) = đúng một màn hình game. Camera `orthographicSize 2.925` → màn hình cao **5.85 unit** → **1 unit = 160.85 px REF1**.
- PNG xuất ở **×2.30 so với pixel REF1** → **PPU 370** (= màn 1080p @2x). Vẽ theo toạ độ REF1 thì kích thước trong game tự đúng.
- Sàn (chân chạm đất) = `y = 0` của NPC root.
- **Đường `y = 0` (đã chốt 2026-11-30):** một đường duy nhất = đường chân người; chân tường, mép sàn của toa và đáy ghế nằm trên đường này (`SEAT_STYLE.md` Phần 3, Q11). REF1 có chỗ tường gặp sàn và đế giày người đứng lệch nhau ~0.1 unit do phối cảnh tranh; không mang vào game.

Chiều cao nhân vật: xem §2.2. Kích thước mô-đun toa: xem `TRAIN_STYLE.md` §1.3.

## 1.3 Quy tắc chung cho mọi WorldArt

Chi tiết nền tảng ở `fe-common` và `FRONTEND_GUIDE`; ở đây chỉ nhắc những điều áp dụng xuyên suốt:
1. **REF1 chỉ để đo và xây/hiệu chỉnh skill, không phải khuôn.** Số liệu REF1 nằm ở file `*_LOG.md`, không dùng làm quy tắc.
2. **Thay áo, giữ xương:** chỉ đổi sprite. Không đổi collider, ID, marker, anchor, cấu trúc prefab/scene. Cần sửa code hoặc cấu trúc → hỏi user.
3. **Không chữ trong ảnh.** Chữ do TextMeshPro/code vẽ.
4. **Không mang sẵn ánh sáng trong sprite** (§1.5).
5. **Không tự bịa** chi tiết nhận diện; thiếu thông tin thì hỏi user.
6. **Một prefab/scene chỉ một người sửa tại một thời điểm** (`FRONTEND_GUIDE` §6).
7. **Tên file** theo `FRONTEND_GUIDE` §3 (tiền tố theo loại, file gốc và PNG cùng tên).

## 1.4 Sorting Layer (dùng chung)

`Background → Environment → DecorativeSeats → Characters → Foreground` (`FRONTEND_GUIDE` §4, DL-411).
Mô-đun nào thuộc lớp nào: bảng chung ở `ENVIRONMENT_COMMON.md` §1.4; chi tiết ở `TRAIN_STYLE.md` §1.9 (toa), `SEAT_STYLE.md` §1.9 (ghế), `FOREGROUND_STYLE.md` §1.9 (tiền cảnh) và theo prefab/scene (nhân vật = `Characters`).

## 1.5 Ánh sáng và animation (CHƯA CHỐT, dùng chung)

Chưa bàn xong, chưa biết engine sẽ đảm nhận phần nào và cần được cung cấp gì. Ánh sáng dự kiến dùng hệ thống ánh sáng của Unity (chưa xác nhận chi tiết). Khi chốt xong sẽ quay lại sửa các chỗ gắn thẻ.

**Thẻ trạng thái dùng trong các file phụ:**
- `[CHỜ-ÁNH-SÁNG]`: quy tắc phụ thuộc quyết định về ánh sáng.
- `[CHỜ-ANIMATION]`: quy tắc phụ thuộc quyết định về animation.
- `[CHỜ-QUYẾT]`: phụ thuộc quyết định khác của Art Lead (liệt kê ở Phần 3 của file phụ tương ứng).
- Khi chốt: tìm các thẻ này trong toàn thư mục để sửa.

**Ràng buộc tạm thời (áp dụng ngay cho mọi WorldArt):**
1. **Sprite không mang sẵn ánh sáng:** không viền sáng, vệt sáng/highlight theo hướng, bóng đổ một hướng, bóng dưới chân, ánh màu của nguồn cụ thể (nắng, đèn), chuyển sắc sáng–tối giả, biến thể theo giờ.
2. Ảnh REF có những thứ này (nhất là nắng chéo của REF1): bỏ khỏi sprite, ghi vào comment SVG để xử lý sau.
3. Phần tử ánh sáng/bóng hắt buộc phải vẽ: gắn `data-light="baked"` để gỡ được; làm tối thiểu và ghi lý do.
4. Giữ SVG chia theo `data-part` để sau này có thể xuất tách lớp.
5. Vẽ đủ phần bị che.
6. Không tự tách layer, không xuất nhiều PNG cho một đối tượng, không đổi cấu trúc scene/prefab khi chưa được duyệt.

**Chỗ gắn thẻ và câu hỏi cần chốt theo thành phần:**
- Characters: `CHARACTER_STYLE.md` Phần 3.
- Train: `TRAIN_STYLE.md` Phần 3.
- Seats: `SEAT_STYLE.md` Phần 3.
- Foreground: `FOREGROUND_STYLE.md` Phần 3.
- Backgrounds: `BACKGROUND_STYLE.md` Phần 3.
- InvestigateSpots: `INVESTIGATE_STYLE.md` Phần 3.

---

# PHẦN 2. CHARACTERS

## 2.1 Tài liệu cần đọc

**Đọc `CHARACTER_STYLE.md` (cùng thư mục) trước khi vẽ bất kỳ nhân vật nào**, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ để đo, không phải khuôn hình dáng).
2. Phần 1: quy tắc thiết kế (gồm §1.5 không nướng ánh sáng, §1.6 liền mạch và hợp lý).
3. Phần 2: có ảnh REF thì theo 2.1–2.3, không có thì theo 2.4.
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật (toạ độ, chiều cao, dáng, công cụ).

## 2.2 Chiều cao nhân vật (theo từng nhân vật, không phải hằng số)

- Mốc người lớn đứng: ~**2.47 unit** (khoảng 397 px REF1), khớp khối greybox `Body` 0.8 × 2.45 và collider hiện có.
- Mỗi nhân vật có chiều cao riêng ghi trong brief/kiểm kê (trẻ em, người cao tuổi, vóc dáng khác sẽ lệch mốc).
- Nếu chiều cao khác nhiều so với collider hiện có: **hỏi user trước**, không tự sửa collider.

## 2.3 Khung vẽ

SVG dùng **toạ độ pixel REF1**, `viewBox` cắt quanh nhân vật, `width/height` = viewBox × 2.30 (làm tròn).

- Đặt **tâm thân ở giữa khung theo chiều ngang** và **đường chân cách đáy khung ~6 px REF1** (chừa bóng dưới chân) `[CHỜ-ÁNH-SÁNG]`.
- Chừa lề đủ quanh silhouette (blur, tóc/phụ kiện nhô ra) để không bị cắt mép khung (`CHARACTER_STYLE.md` F29).
- Pivot Unity = Custom `(0.5, chừa_đáy / cao_viewBox)` `[CHỜ-ÁNH-SÁNG]`. Toạ độ, pivot cụ thể của từng nhân vật: comment đầu file SVG của nhân vật đó.
- Id trong `<defs>` có tiền tố riêng của nhân vật (2 chữ cái) để ghép nhiều nhân vật vào một SVG thử không bị trùng.
- Comment đầu SVG (tầng C) gồm: pivot/kích thước · brief/hồ sơ chung · bảng kiểm kê bước 0 có `[x]` · bảng màu đo được (hoặc chọn theo brief nếu không có REF).
- Mọi phần tử có `data-part` (quy ước: `CHARACTER_STYLE.md` §1.8) để `partcheck.ps1` đo được.
- Không vẽ ánh sáng vào sprite (§1.5).

## 2.4 Dáng

- `Stand`: đã có.
- `Sit`: đã thử vẽ 1 nhân vật (ngoài repo, chưa gắn). `Sit`/`Walk` trong game — TBD (NPC chưa có dáng ngồi trong code; cần sửa code nhỏ → hỏi user).
- Pivot dáng ngồi: TBD.
- Animation: chưa chốt (§1.5).

## 2.5 Công cụ

- Nằm **ngoài repo** (máy Art Lead): `D:\Project\3ngaylendinh\art-wip\tools\` (PowerShell) và `art-wip\unity\` (C# chạy bằng
  `unity command "script eval" --file`).
- Chưa đưa vào repo (TBD, hỏi Art Lead nếu team cần).
- Danh sách và cách dùng: `CHARACTER_STYLE.md` §2.2. Công cụ dùng được cho môi trường (Train, Seats, Foreground): `ENVIRONMENT_COMMON.md` §2.1.

---

# PHẦN 3. TRAIN (TOA TÀU)

## 3.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md` (phần dùng chung của môi trường), rồi `TRAIN_STYLE.md` (cùng thư mục) trước khi vẽ bất kỳ mô-đun toa nào**, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ để đo; hai nguồn sự thật: REF và game).
2. Phần 1: quy tắc thiết kế (gồm §1.3 mô-đun/tile, §1.6 không nướng ánh sáng, §1.8 liền mạch và hợp lý).
3. Phần 2: đọc lại prefab (§2.1), rồi quy trình (§2.2); phần REF1 không có thì theo §2.5.
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 3.2 Xương của game

- Toa là prefab `Prefabs/Train/Carriage.prefab` (script `Carriage.cs`, ghép bốn toa bằng `TrainLayout.cs`), dùng chung cho cả 4 toa.
- **Đọc lại prefab và code trước mỗi lần làm.** Hằng số (32 unit, 12 ghế, 3 cửa, 4 cửa sổ…) chỉ là BASELINE: bảng ở `TRAIN_STYLE.md` §2.1.
- Thay áo, giữ xương: chỉ đổi sprite (§1.3, `TRAIN_STYLE.md` §2.1 ràng buộc).

## 3.3 Khung vẽ mô-đun

- Mỗi mô-đun một SVG riêng (không vẽ cả toa một ảnh). Toạ độ pixel REF1, `width/height` = viewBox × 2.30; PNG PPU 370, nền trong suốt.
- Tên file: tiền tố `TRN_` (`FRONTEND_GUIDE` §3); file gốc ở `ArtSource/WorldArt/Train/`, PNG ở `Frontend/WorldArt/Train/`.
- Pivot: mỗi loại mô-đun một quy ước nhất quán, ghi trong comment SVG; quy ước từng loại TBD, chốt khi thử (mặc định Center theo `FRONTEND_GUIDE` §4).
- Kích thước: lòng toa 32 unit × PPU 370 ≈ 11,840 px nên làm tile/mô-đun; mỗi PNG ≤ giới hạn *(đề xuất ≤ 4096 px cạnh dài, chờ Art Lead chốt)* (`TRAIN_STYLE.md` §1.3).
- Comment đầu SVG (tầng C) gồm: hồ sơ mô-đun · bảng kiểm kê bước 0 có `[x]` · bảng màu đo được · bảng chia lưới/bảng lưới độ cao.
- Mọi phần tử có `data-part` (quy ước: `TRAIN_STYLE.md` §1.10).
- Không vẽ ánh sáng, không vẽ cảnh ngoài cửa sổ vào sprite (`TRAIN_STYLE.md` §1.6–§1.7).

## 3.4 Công cụ

- Dùng chung công cụ ngoài repo với Characters (§2.5). Cái nào dùng được cho môi trường, cái nào còn thiếu: `ENVIRONMENT_COMMON.md` §2.1.

---

# PHẦN 4. SEATS (GHẾ)

## 4.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md`** (nền cho môi trường), rồi **`SEAT_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ mô-đun ghế nào, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ để đo; hai nguồn sự thật; ghế và người ngồi là một cặp; art ghế không đổi theo trạng thái).
2. Phần 1: quy tắc thiết kế (gồm §1.2 collider không đổi, §1.3 mô-đun hay băng liền, §1.7 không nướng ánh sáng, §1.8 liền mạch và hợp lý).
3. Phần 2: đọc lại prefab (§2.1), rồi quy trình (§2.2); phần REF1 không có theo §2.5.
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 4.2 Xương của game

- Ghế nằm trong `Prefabs/Train/Carriage.prefab`: `Seat_01..12` (script `Seat`; có `Body`, `HoverOutline`, `Passenger`, `SeatAnchor`, `Label`) và `Decorative_01..12` (không có script `Seat`).
- **Đọc lại prefab và code trước mỗi lần làm.** Hằng số (12 ghế, bước 1.0 unit, `Body`/collider 0.9 × 1.95…) chỉ là BASELINE: bảng ở `SEAT_STYLE.md` §2.1.
- Thay áo, giữ xương: chỉ đổi sprite (§1.3). Ghế chỉ click được khi trống; trạng thái thể hiện bằng lớp phủ/ẩn hiện, không bằng sprite khác (`SEAT_STYLE.md` Nguyên tắc nền 5).
- **Đã chốt:** art ghế là **băng liền theo nhóm** (băng 2 chỗ, băng 4 chỗ), đặt ở object riêng `SeatBand_<nhóm>`; `Body` giữ collider và tắt hiển thị (`SEAT_STYLE.md` §1.3, §1.4).

## 4.3 Khung vẽ mô-đun

- Mỗi băng một SVG riêng (băng 2 chỗ, băng 4 chỗ). Toạ độ pixel REF1, `width/height` = viewBox × 2.30; PNG PPU 370, nền trong suốt.
- Tên file: tiền tố `SEAT_` (`FRONTEND_GUIDE` §3); đề xuất `SEAT_Bench_Two`, `SEAT_Bench_Four`; file gốc ở `ArtSource/WorldArt/Seats/`, PNG ở `Frontend/WorldArt/Seats/`.
- Pivot: **Bottom Center tại tâm nhóm ghế**, đáy băng nằm trên `y = 0` *(đề xuất, đã duyệt; `SEAT_STYLE.md` §1.3)*.
- Collider không đổi; art có thể thấp hơn collider (`SEAT_STYLE.md` §1.2).
- Comment đầu SVG (tầng C) gồm: hồ sơ mô-đun · bảng kiểm kê bước 0 có `[x]` · bảng màu đo được · bảng lưới độ cao ghế và bảng bước x.
- Mọi phần tử có `data-part` (quy ước: `SEAT_STYLE.md` §1.10).
- Không vẽ ánh sáng vào sprite (§1.5).

## 4.4 Công cụ

- Dùng chung với Train và Characters (§2.5, `ENVIRONMENT_COMMON.md` §2.1). Chưa có công cụ ghép ghế vào cảnh dựng lại và script cho SK1–SK3: `SEAT_STYLE.md` §2.3.

---

# PHẦN 5. FOREGROUND (TIỀN CẢNH)

## 5.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md`** (nền cho môi trường), rồi **`FOREGROUND_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ mô-đun tiền cảnh nào, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ để đo; tiền cảnh là mặt phẳng sâu riêng; gameplay trước).
2. Phần 1: quy tắc thiết kế (gồm §1.2 đường chân tiền cảnh, §1.7 che gameplay, §1.10 không nướng ánh sáng, §1.11 liền mạch).
3. Phần 2: đọc lại prefab/scene (§2.1), rồi quy trình (§2.2); phần REF1 không có theo §2.5.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 5.2 Hiện trạng game

- Sorting Layer `Foreground` đã có, nằm **trên** `Characters`; **chưa có art, chưa có đối tượng trong `Carriage.prefab`, chưa có code** đụng tới layer này (bảng: `FOREGROUND_STYLE.md` §2.1).
- Hình thoi `Diamond` debug trong scene test dùng layer `Foreground`: không phải art, dễ lẫn khi chụp kiểm.
- Thêm đối tượng tiền cảnh vào `Carriage.prefab` là sửa prefab: **xin duyệt trước** (đề xuất nhóm `FG_Group`, `FOREGROUND_STYLE.md` Q10).
- **Không collider, không hover** cho vật tiền cảnh.

## 5.3 Khung vẽ mô-đun

- Mỗi mô-đun một SVG riêng (ví dụ một cột vịn). Toạ độ pixel REF1, `width/height` = viewBox × 2.30; PNG PPU 370, nền trong suốt.
- Tên file: tiền tố `FG_` (`FRONTEND_GUIDE` §3); đề xuất `FG_Pole_Front`; file gốc ở `ArtSource/WorldArt/Foreground/`, PNG ở `Frontend/WorldArt/Foreground/`.
- Pivot: Bottom Center tại chân đế, đặt lên **đường chân tiền cảnh `y = −d`** *(đề xuất, chờ duyệt; `FOREGROUND_STYLE.md` §1.2)*. Đường chân toa và nhân vật vẫn là `y = 0` (§1.2).
- Vẽ đúng chiều cao (cột ≈ 5.1 unit ≈ 1900 px), không scale không đều.
- Comment đầu SVG (tầng C) gồm: hồ sơ mô-đun · bảng kiểm kê bước 0 có `[x]` · bảng màu đo được · `d` và vị trí.
- Mọi phần tử có `data-part` (`ENVIRONMENT_COMMON.md` §1.5). Không vẽ ánh sáng, bóng đổ, blur vào sprite (§1.5).

## 5.4 Công cụ

- Dùng chung (`ENVIRONMENT_COMMON.md` §2.1). Chưa có công cụ ghép tiền cảnh vào cảnh dựng lại và script cho FK1–FK3: `FOREGROUND_STYLE.md` §2.3.

---

# PHẦN 6. BACKGROUNDS (CẢNH NGOÀI CỬA SỔ)

## 6.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md` §1.7** (cửa sổ và cảnh ngoài), rồi **`BACKGROUND_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ lớp cảnh ngoài nào, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ lộ vài lát qua cửa sổ; bầu trời là ngoại lệ có kiểm soát; không giả định cuộn; không bịa ga).
2. Phần 1: quy tắc thiết kế (gồm §1.2 lớp và độ sâu, §1.3 vùng thấy và độ phủ, §1.4 cấu trúc cửa sổ, §1.5 bầu trời và giờ).
3. Phần 2: đọc lại prefab/scene/camera (§2.1), rồi quy trình (§2.2); phần REF1 không có theo §2.5.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 6.2 Hiện trạng game

- **Chưa có art Backgrounds**; "cảnh ngoài" hiện chỉ là màu xanh nhạt phẳng của sprite `Window_n`.
- Layer `Background` hiện chỉ chứa `Wall` và `FarWall` của **toa** (không phải cảnh ngoài; đừng sửa khi vẽ cảnh ngoài).
- **Chưa có code parallax/cuộn nền.** Cuộn thuộc `fe-animation`; cần code thì hỏi user.
- Đặt cảnh ngoài vào prefab/scene là sửa prefab/scene: **xin duyệt trước**, một người sửa một lúc.
- Bảng đầy đủ: `BACKGROUND_STYLE.md` §2.1.

## 6.3 Khung vẽ lớp

- Mỗi lớp một SVG riêng (trời, mây, xa, giữa, gần). Toạ độ pixel REF1, `width/height` = viewBox × 2.30; PNG PPU 370; **nền trong suốt** (chỉ lớp trời được liền).
- Tên file: tiền tố `BG_` (`FRONTEND_GUIDE` §3); đề xuất `BG_Sky_Day`, `BG_Cloud_01`, `BG_City_Far`, `BG_City_Near`, `BG_River_01`; file gốc ở `ArtSource/WorldArt/Backgrounds/`, PNG ở `Frontend/WorldArt/Backgrounds/`.
- **Chỉ vẽ vùng thấy qua cửa sổ + lề**, không vẽ cả màn hình hay cả đoàn tàu; độ phủ tính theo cách đặt lớp (`BACKGROUND_STYLE.md` §1.3). Lớp rộng hơn ~11 unit (4096 px) phải là tile.
- Pivot và hệ toạ độ: **mọi lớp cùng một quy ước**, ghi trong comment SVG (TBD, chốt khi thử).
- Kích thước cửa sổ lấy từ **prefab/bảng lưới Train**, không từ REF1.
- Comment đầu SVG (tầng C) gồm: hồ sơ lớp · bảng kiểm kê bước 0 có `[x]` · bảng màu đo được · độ phủ và vùng y.
- Mọi phần tử có `data-part` (`ENVIRONMENT_COMMON.md` §1.5). Không vẽ nắng/bóng/phản chiếu của toa vào cảnh ngoài (§1.5).

## 6.4 Công cụ

- Dùng chung (`ENVIRONMENT_COMMON.md` §2.1). Chưa có công cụ ghép lớp vào cảnh dựng lại, nhân màu thử theo giờ, hay dời lớp thử cuộn (BK2, BK3): `BACKGROUND_STYLE.md` §2.3.

---

# PHẦN 7. INVESTIGATESPOTS (CHI TIẾT ĐIỀU TRA TRÊN NPC)

## 7.1 Tài liệu cần đọc

InvestigateSpots **không phải môi trường**: đọc **`CHARACTER_STYLE.md`** trước (không cần `ENVIRONMENT_COMMON.md`), rồi **`INVESTIGATE_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ chi tiết điều tra nào, theo thứ tự:
1. Nguyên tắc nền (nguồn là JSON; cùng độ nổi; không bịa; không sửa dữ liệu cốt truyện).
2. Phần 1: quy tắc thiết kế (gồm §1.3 cùng độ nổi, §1.4 chi tiết dùng chung, §1.5 cách tổ chức, §1.6 phóng to, §1.7 vùng điều tra).
3. Phần 2: đọc lại JSON và code (§2.1), rồi quy trình (§2.2); không có ảnh REF nên theo `CHARACTER_STYLE.md` §2.4.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 7.2 Hiện trạng game

- **Chưa có art InvestigateSpots**; greybox là sprite con của NPC (`Watch (greybox)`, `FaceTape (greybox)`).
- Focus View hiển thị **bản sao** NPC (sao chép mọi `SpriteRenderer` đang bật, kể cả sprite con) với camera riêng; `region` trong JSON do UI vẽ thành ô sáng, code không đọc hình.
- **Frontend không sửa JSON** (`region`, `clue`, thoại) và không sửa `InvestigateStage`/`FocusView`; cần sửa thì hỏi user.
- Bảng đầy đủ: `INVESTIGATE_STYLE.md` §2.1; danh sách 25 điểm: `INVESTIGATE_LOG.md` §1.

## 7.3 Khung vẽ chi tiết

- Chi tiết là **một phần của SVG nhân vật** (đề xuất mặc định: vẽ liền trong PNG theo từng dáng): mỗi chi tiết một `data-part="inv_<tên>"` (`INVESTIGATE_STYLE.md` §1.12). Khung vẽ, `viewBox`, pivot, xuất: như nhân vật (§2.3).
- **Món dùng chung** (đồng hồ hồng, kẹp tóc hồng, hình mặt trời, hình xăm): một file nguồn `ArtSource/WorldArt/InvestigateSpots/INV_<Món>.svg` cho mọi chỗ dùng (`INVESTIGATE_STYLE.md` §1.4).
- Tên: `INV_<Món>` cho vật chung; `INV_<NPC_ID>_<Món>` cho vật riêng, ID đầy đủ trong `NpcIds.cs` (có hai NPC tiền tố gần giống: Báo và Thiên Bảo). Nếu vẽ liền thì thư mục `Frontend/WorldArt/InvestigateSpots/` có thể chỉ chứa `.gitkeep`.
- **Cùng độ nổi:** chi tiết manh mối và không-manh-mối cùng kích thước, tương phản, mức chi tiết (`INVESTIGATE_STYLE.md` §1.3).
- **Không chữ đọc được** trong ảnh (ký hiệu thay chữ); không bịa chi tiết ngoài JSON/GDD.
- Chi tiết đọc được ở **độ phóng to thật** (công thức `INVESTIGATE_STYLE.md` §1.6). Không vẽ ánh sáng vào vật (§1.5).

## 7.4 Công cụ

- Dùng chung với Characters (§2.5). Chưa có công cụ cho IK1–IK3 (chồng `region`, so độ nổi, phóng to thật): `INVESTIGATE_STYLE.md` §2.3.

---

# PHẦN 8. XUẤT VÀ GẮN VÀO UNITY

## 8.1 Xuất SVG → PNG

`art-wip\tools\export.ps1 -Svg <file.svg> -Png <file.png>`

- Edge headless, đúng `width×height` của thẻ `<svg>`, nền trong suốt (script in ra kích thước + alpha góc = 0 để kiểm).
- Không cần cài gì thêm.
- Xuất thẳng vào `Game/Assets/_Project/Frontend/WorldArt/<Loại>/` (file mới, Unity tự tạo `.meta`; được làm khi Unity đang mở).

## 8.2 Import

(`art-wip\unity\import.cs`)
- Sprite Single, PPU 370, Mesh FullRect, mipmap tắt, Bilinear, Compression HQ, Alpha Is Transparency.
- Pivot: nhân vật = Custom (§2.3); mô-đun Train = theo quy ước từng loại (§3.3); băng ghế (Seats) = Bottom Center tại tâm nhóm ghế (§4.3); tiền cảnh = Bottom Center tại chân đế (§5.3); cảnh ngoài = một quy ước chung cho mọi lớp (§6.3); chi tiết điều tra = như nhân vật (§2.3).
- Đọc lại: rect, ppu, pivot.

## 8.3 Gắn: Characters

NPC đặt trực tiếp trong scene, không phải prefab.
1. Con `Body` của NPC → `sprite` mới, `color` trắng, `localPosition (0,0,0)`, `localScale (1,1,1)`.
2. **Không đụng** root (collider, `NpcActor` ID), `HoverOutline`, `Label`.
3. Script mẫu `apply.cs`; khôi phục `restore.cs` (ghi sẵn giá trị greybox gốc của NPC đang thử; đọc lại giá trị gốc trước khi gắn NPC khác).

## 8.4 Gắn: Train (chưa thử; quy trình đề xuất)

Toa là prefab, khác với NPC.
1. Mở `Carriage.prefab` trong Unity Editor (một người sửa tại một thời điểm; Unity phải đóng nếu sửa file từ ngoài).
2. Với từng đối tượng (`Floor`, `Wall`, `FarWall`, `Ceiling`, `Window_n`, `Door_n`…): đổi `sprite`, `color` trắng; **giữ nguyên Transform của xương**.
3. Cách lặp tile (Tiled draw mode hay nhiều SpriteRenderer) và việc đổi kích thước SpriteRenderer: **hỏi user trước** vì đụng prefab (`TRAIN_STYLE.md` Phần 3, Q7).
4. **Không đụng:** `Seat_nn` (ID, `SeatAnchor`, `Body`, `HoverOutline`, `Passenger`, `Label`; art ghế do §8.5 lo), `Anchors`, `WindowMarker`, `DoorAnchor`, collider, giá trị trong script `Carriage`.
5. Chạy `Carriage.Validate()` (12 ghế, 3 cửa) và kiểm tra Sorting Layer (`TRAIN_STYLE.md` §1.9).
6. Prefab dùng chung cho 4 toa: đổi một lần.

## 8.5 Gắn: Seats (chưa thử; quy trình đề xuất, hướng đã chốt: cách B)

Ghế nằm trong `Carriage.prefab` (dùng chung 4 toa). Art đặt ở object riêng, `Body` giữ collider và tắt hiển thị.
1. Mở `Carriage.prefab` trong Unity Editor (một người sửa tại một thời điểm; Unity phải đóng nếu sửa file từ ngoài).
2. **Kiểm trước:** đọc `Seat.cs`, xác nhận code chỉ đổi `Body.color` và không bật lại hiển thị `Body`. Nếu có thì **dừng và hỏi user**.
3. Với mỗi nhóm ghế (01–02, 03–06, 07–10, 11–12): tạo object con `SeatBand_<nhóm>` của toa, có `SpriteRenderer` với sprite băng, `color` trắng, `localPosition` x = tâm nhóm (bảng ở `SEAT_STYLE.md` §2.1), y = 0; Sorting Layer Environment; `Order in Layer` đọc từ prefab (`SEAT_STYLE.md` §1.9).
4. Với `Seat_nn/Body`: **tắt hiển thị SpriteRenderer**; **giữ nguyên** collider, kích thước, layer `Interactable`.
5. **Báo user thay đổi cụ thể** (object thêm, renderer tắt) trước khi lưu prefab.
6. **Không đụng:** collider (0.9 × 1.95), ID ghế, `SeatAnchor`, vị trí x của 12 ghế, `Label`, `HoverOutline` (thuộc `fe-lighting-fx`), `Passenger` (chỉ đổi sprite khi Art Lead duyệt).
7. **Ghế trang trí** (`Decorative_nn`): chờ Art Lead quyết cách vẽ (`SEAT_STYLE.md` Q6).
8. Chạy `Carriage.Validate()`. Kiểm trạng thái: ghế trống (hover, click), người chơi, NPC, giữ chỗ. **Kiểm `HoverOutline` hiển thị ra sao khi `Body` đã tắt** (nếu lộ thành khối đặc sau art thì hỏi user, không tự sửa; `SEAT_STYLE.md` SE14).
9. Chạy SK1–SK3 (`SEAT_STYLE.md` §1.8.1).
10. Prefab dùng chung cho 4 toa: đổi một lần.

## 8.6 Gắn: Foreground (chưa thử; quy trình đề xuất, chờ duyệt)

Game chưa có đối tượng tiền cảnh; thêm vào `Carriage.prefab` là sửa prefab (dùng chung 4 toa).
1. **Chốt Q1** (đường chân tiền cảnh) và **Q10** (cách đặt vào prefab) với user trước (`FOREGROUND_STYLE.md` Phần 3).
2. Mở `Carriage.prefab` trong Unity Editor (một người sửa tại một thời điểm; Unity phải đóng nếu sửa file từ ngoài).
3. Tạo nhóm `FG_Group` (con của toa); trong đó thêm object cho từng vật tiền cảnh (ví dụ cột vịn): `SpriteRenderer` với sprite, `color` trắng, Sorting Layer **Foreground**, `Order in Layer` đọc từ prefab, vị trí x theo bảng lưới/vùng an toàn (`FOREGROUND_STYLE.md` §1.7), y = `−d`.
4. **Không thêm collider**, không thêm script, không đổi xương (collider, ID, `SeatAnchor`, marker, số ghế/cửa).
5. **Báo user thay đổi cụ thể** (object thêm) trước khi lưu prefab.
6. Chạy `Carriage.Validate()`. Kiểm FK1 (quét camera), FK2 (xuyên click và hover), FK3 (chiều sâu); chú ý hình thoi `Diamond` debug cùng layer.
7. Prefab dùng chung cho 4 toa: đổi một lần.

## 8.7 Gắn: Backgrounds (chưa thử; quy trình đề xuất, chờ duyệt)

Cảnh ngoài chưa có trong game; đặt vào là sửa prefab/scene.
1. **Chốt Q1** (cấu trúc cửa sổ) và **Q2** (cách đặt/cuộn) với user trước (`BACKGROUND_STYLE.md` Phần 3); Q1 chung với Train.
2. Cấu trúc đề xuất (Q1 phương án B): sprite tường/khung ở Environment có **lỗ trong suốt** tại cửa sổ; cảnh ngoài ở **Background**, `Order in Layer` cao hơn `FarWall` (`BACKGROUND_STYLE.md` §1.4, §1.13). Phần lỗ ở tường/khung thuộc `TRAIN_STYLE.md`.
3. Tạo nhóm `BG_Group` chứa các lớp (trời, mây, xa, giữa, gần): `SpriteRenderer` với sprite, `color` trắng, Sorting Layer **Background**, `Order in Layer` theo thứ tự lớp. Đề xuất mặc định (Q2): gắn nhóm này **dưới camera** (không cuộn); cần duyệt sửa scene. Nhóm nằm ở scene, không nằm trong `Carriage.prefab`.
4. **Không sửa** `FarWall`, `Wall`, `Window_n`, collider, ID, marker, anchor; không viết code cuộn.
5. **Báo user thay đổi cụ thể** (object thêm, camera/scene sửa gì) trước khi lưu.
6. Chạy `Carriage.Validate()`. Kiểm BK1 (thấy qua lỗ), BK2 (cuộn và hai đầu, dời lớp bằng tay), BK3 (đổi tông thử).
7. Cảnh ngoài ở scene nên chỉ cần gắn một lần cho cả đoàn tàu (nếu không đụng prefab toa).

## 8.8 Gắn: InvestigateSpots (chưa thử; quy trình đề xuất, chờ duyệt)

Chi tiết điều tra nằm trong PNG nhân vật (đề xuất), nên gắn **như nhân vật** (§8.3). Thêm:
1. **Chốt Q1** (sprite con hay liền), **Q3** (ai sửa `region`), **Q9** (chiều cao NPC) với user trước (`INVESTIGATE_STYLE.md` Phần 3).
2. Gắn PNG nhân vật mới vào `Body` như §8.3. **Không đụng** root (collider, `NpcActor` ID), `HoverOutline`, `Label`.
3. **Tắt các sprite greybox con của chi tiết** (`Watch (greybox)`, `FaceTape (greybox)`…) để tránh nhân đôi ở Focus View (`InvestigateStage` sao chép mọi `SpriteRenderer` đang bật). **Cần duyệt sửa scene**; báo user thay đổi cụ thể trước khi lưu.
4. **Không sửa** JSON `region`, `InvestigateStage`, `FocusView`. Lệch vùng thì lập bảng đối chiếu và báo user (`INVESTIGATE_STYLE.md` §1.7).
5. Chạy Focus View (ví dụ `BaoInvestigate_Test`): kiểm IK1 (cùng độ nổi), IK2 (ô sáng trùm đúng vật), IK3 (phóng to thật, không nhân đôi).

## 8.9 Lưu và kiểm tra diff

- Unity sắp xếp lại thứ tự object khi lưu → `git diff` scene rất lớn (17k dòng) dù chỉ đổi 4 giá trị. Prefab cũng có thể bị sắp xếp lại.
- Kiểm tra thay đổi thật bằng so sánh không theo thứ tự (`Compare-Object` file cũ/mới).
- Khôi phục sạch nhất: **đóng Unity → GitHub Desktop → Discard changes trên file scene/prefab → mở lại Unity**.

## 8.10 Chụp

(`shot.cs`)
- Camera tạm, render 1920×1080, không đổi scene.
- Characters: chụp tại vị trí NPC. Train: chụp ở **ít nhất 3 vị trí camera** dọc toa (đầu, giữa, cuối) để kiểm ghép liền và che gameplay. Seats: chụp cùng các vị trí đó, có cả ghế trống (hover) và ghế có người ngồi. InvestigateSpots: chụp Focus View của từng NPC (mọi điểm, ô sáng bật) và NPC trong toa. Backgrounds: chụp qua cả 4 cửa sổ và ô kính cửa ở ≥ 3 vị trí camera (đầu, giữa, cuối đoàn tàu). Foreground: chụp ở ≥ 5 vị trí camera, có nhân vật đi qua/đứng cạnh/đứng sau cột và có NPC, nhãn, hover, bong bóng thoại gần cột.

---

# PHẦN 9. CHECKLIST "ASSET XONG"

## 9.1 Characters

**File nguồn**
- [ ] SVG trong `ArtSource/WorldArt/Characters/`, tên `<NPC_ID>_<Dáng>`; comment có pivot/kích thước, brief/hồ sơ chung, bảng kiểm kê đủ `[x]`, bảng màu.
- [ ] Không có số liệu riêng của nhân vật nào lọt vào skill (bẫy B9), và quy tắc không bị áp cứng từ nhân vật khác (bẫy B12).

**Chất lượng hình**
- [ ] Có ảnh REF: qua hết cổng `CHARACTER_STYLE.md` §2.3 (IoU, ΔE, dark%, onion, ảnh cạnh nhau); bộ phận nhỏ/mảnh không qua → đã soát bằng mắt, ghi lý do.
- [ ] Không có ảnh REF: đã có brief từ user, đã qua cổng thay thế ở `CHARACTER_STYLE.md` §2.4 (so cạnh nhân vật đã duyệt, silhouette riêng).
- [ ] Qua cổng "Liền mạch và hợp lý": T1–T6 và danh mục F1–F30 (`CHARACTER_STYLE.md` §1.6), ghi kết quả vào báo cáo.
- [ ] Sprite không mang sẵn ánh sáng (`CHARACTER_STYLE.md` §1.5): không viền sáng, vệt sáng, bóng đổ, bóng chân; phần tử `data-light` nếu có đã ghi lý do.
- [ ] Đã dò Sổ bẫy (B1–B15 và dòng mới nếu có), ghi kết quả vào báo cáo; lỗi mới user chỉ ra đã thêm vào Sổ bẫy.

**PNG và Unity**
- [ ] PNG nền trong suốt, kích thước đúng, import đúng thiết lập; chiều cao đúng với brief của nhân vật.
- [ ] Ảnh chụp trong game: chân chạm sàn, không lệch so với collider, nhãn không bị che.
- [ ] PlayMode `BaoEventScenePlayTests` pass (lần đầu có thể bị "player was stopped"/flaky → chạy lại).

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ scene nếu giữ).

## 9.2 Train

**File nguồn**
- [ ] SVG trong `ArtSource/WorldArt/Train/`, tên `TRN_<Tên>_<Biến thể>`; comment có hồ sơ mô-đun, bảng kiểm kê đủ `[x]`, bảng màu, bảng lưới/chia lưới.
- [ ] Không có số liệu riêng của REF1 hay của một mô-đun lọt vào skill, và quy tắc không bị áp cứng từ REF1 (bẫy BT9).

**Chất lượng hình**
- [ ] Có ảnh REF: qua hết cổng `TRAIN_STYLE.md` §2.4 (IoU, ΔE, onion, ảnh cạnh nhau); mô-đun mảnh không qua → đã soát bằng mắt, ghi lý do.
- [ ] Không có ảnh REF (đầu toa, khớp nối…): đã có brief từ user, đã qua cổng thay thế `TRAIN_STYLE.md` §2.5.
- [ ] Qua cổng "Liền mạch và hợp lý": K1–K6 và danh mục E1–E30 (`TRAIN_STYLE.md` §1.8), ghi kết quả vào báo cáo.
- [ ] Sprite không mang sẵn ánh sáng, không vẽ cảnh ngoài vào kính; kính/lỗ trong suốt thật (kiểm trên nền caro).
- [ ] Đã dò Sổ bẫy (BT1–BT11 và dòng mới nếu có), ghi kết quả vào báo cáo.

**Khớp xương**
- [ ] Đã đọc lại prefab/code; không đổi xương (marker, anchor, ID, collider, số ghế/cửa); `Carriage.Validate()` không lỗi.
- [ ] Overlay marker khớp art (K2); mô-đun khớp bảng chia lưới 32 unit.

**PNG và Unity**
- [ ] PNG nền trong suốt, kích thước đúng, mỗi file ≤ giới hạn; import đúng thiết lập; pivot đúng quy ước loại.
- [ ] Sorting Layer đúng (`TRAIN_STYLE.md` §1.9).
- [ ] Ảnh chụp Game view ở ≥ 3 vị trí camera: ghép liền, không che nhân vật/nhãn/hover outline, nhân vật đọc rõ.
- [ ] PlayMode `BaoEventScenePlayTests` pass.

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ prefab nếu giữ).

---

## 9.3 Seats

**File nguồn**
- [ ] SVG trong `ArtSource/WorldArt/Seats/`, tên `SEAT_<Tên>_<Biến thể>`; comment có hồ sơ mô-đun, bảng kiểm kê đủ `[x]`, bảng màu, bảng lưới độ cao và bảng bước x.
- [ ] Không có số liệu riêng của REF1 hay của một mô-đun lọt vào skill, và quy tắc không bị áp cứng từ REF1 (bẫy BS8).

**Chất lượng hình**
- [ ] Có ảnh REF: qua hết cổng `SEAT_STYLE.md` §2.4 (IoU, ΔE, onion, ảnh cạnh nhau); mô-đun mảnh không qua → đã soát bằng mắt, ghi lý do.
- [ ] Không có ảnh REF (ghế đầu toa, hàng đối diện, bóng hành khách…): đã có brief từ user, đã qua cổng thay thế `SEAT_STYLE.md` §2.5.
- [ ] Qua cổng "Liền mạch và hợp lý": SK1–SK3, K1, K4–K6 và danh mục SE1–SE20, E22–E30 (`SEAT_STYLE.md` §1.8), ghi kết quả vào báo cáo.
- [ ] Sprite không mang sẵn ánh sáng; không vẽ trạng thái (có người, giữ chỗ) vào sprite; kiểm với màu debug đang bật.
- [ ] Đã dò Sổ bẫy (BS1–BS10 và dòng mới nếu có), ghi kết quả vào báo cáo.

**Khớp xương**
- [ ] Đã đọc lại prefab/code (`Seat.cs`); không đổi xương (collider 0.9 × 1.95, ID, `SeatAnchor`, vị trí x, số ghế); `Carriage.Validate()` không lỗi.
- [ ] Art ở object `SeatBand_<nhóm>`, không ở `Body`; `Body` tắt hiển thị nhưng vẫn bấm được; `HoverOutline` hiển thị đúng khi `Body` tắt.
- [ ] Overlay xương khớp art (SK1); đáy băng nằm đúng `y = 0` (đo từ đáy ghế).
- [ ] Ghép nhân vật ngồi đã duyệt: đùi trên mặt ghế, chân chạm sàn, thứ tự lớp đúng (SK2).

**PNG và Unity**
- [ ] PNG nền trong suốt, kích thước đúng, mỗi file ≤ giới hạn; import đúng thiết lập; pivot đúng quy ước.
- [ ] Sorting Layer đúng (`SEAT_STYLE.md` §1.9).
- [ ] Ảnh chụp Game view: ghế trống đọc được (hover), ghế có người không bị che mất, không che nhãn/hover outline.
- [ ] PlayMode `BaoEventScenePlayTests` pass.

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ prefab nếu giữ).

---

## 9.4 Foreground

**File nguồn**
- [ ] SVG trong `ArtSource/WorldArt/Foreground/`, tên `FG_<Tên>_<Biến thể>`; comment có hồ sơ mô-đun, bảng kiểm kê đủ `[x]`, bảng màu, `d` và vị trí.
- [ ] Không có số liệu riêng của REF1 hay của một mô-đun lọt vào skill, và quy tắc không bị áp cứng từ REF1 (bẫy BF8); không dùng số px ước lượng bằng mắt như số đo (BF9).

**Chất lượng hình**
- [ ] Có ảnh REF: qua hết cổng `FOREGROUND_STYLE.md` §2.4 (IoU, ΔE, onion, ảnh cạnh nhau); cùng màu với vật cùng loại ở toa.
- [ ] Không có ảnh REF (tay vịn ngang, đầu toa, vật khung…): đã có brief từ user, đã qua cổng thay thế `FOREGROUND_STYLE.md` §2.5.
- [ ] Qua cổng "Liền mạch và hợp lý": FK1–FK3, K1, K4–K6 và danh mục FE1–FE20, E22–E30 (`FOREGROUND_STYLE.md` §1.11), ghi kết quả vào báo cáo.
- [ ] Sprite không mang sẵn ánh sáng: không bóng đổ, vệt nắng, highlight, blur vẽ cứng.
- [ ] Đã dò Sổ bẫy (BF1–BF10 và dòng mới nếu có), ghi kết quả vào báo cáo.

**Khớp xương và gameplay**
- [ ] Đã đọc lại prefab/scene; không đổi xương; đối tượng nằm trong `FG_Group`; không collider; `Carriage.Validate()` không lỗi.
- [ ] Đế đúng đường chân tiền cảnh `y = −d` (một `d` chung); thân dày hơn cột sau đúng hệ số đo.
- [ ] Không che NPC, nhãn, hover, bong bóng thoại ở ≥ 5 vị trí camera (FK1); click/hover xuyên qua (FK2).
- [ ] Đã phân biệt với hình thoi `Diamond` debug cùng layer `Foreground`.

**PNG và Unity**
- [ ] PNG nền trong suốt, kích thước đúng (cột ≈ 1900 px cao), không scale không đều; import đúng; pivot Bottom Center.
- [ ] Sorting Layer đúng (`FOREGROUND_STYLE.md` §1.9).
- [ ] PlayMode `BaoEventScenePlayTests` pass.

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ prefab nếu giữ).

---

## 9.5 Backgrounds

**File nguồn**
- [ ] SVG trong `ArtSource/WorldArt/Backgrounds/`, tên `BG_<Tên>_<Biến thể>`; comment có hồ sơ lớp, bảng kiểm kê đủ `[x]`, bảng màu, độ phủ và vùng y.
- [ ] Không có số liệu riêng của REF1 hay của một lớp lọt vào skill, và quy tắc không bị áp cứng từ REF1 (bẫy BB9); kích thước cửa sổ lấy từ prefab, không từ REF1.

**Chất lượng hình**
- [ ] Có ảnh REF: qua hết cổng `BACKGROUND_STYLE.md` §2.4 (IoU các lát thấy qua lỗ, ΔE, onion, ảnh cạnh nhau).
- [ ] Không có ảnh REF (ga, đêm, hoàng hôn…): đã có brief từ user/GDD, đã qua cổng thay thế `BACKGROUND_STYLE.md` §2.5; **không bịa** chi tiết ga.
- [ ] Qua cổng "Liền mạch và hợp lý": BK1–BK3, K1, K4–K6 và danh mục BE1–BE20, E22–E30 (`BACKGROUND_STYLE.md` §1.12), ghi kết quả vào báo cáo.
- [ ] Lớp trời tách riêng; các lớp khác không mang nắng/bóng/phản chiếu của toa; nền trong suốt (trừ trời).
- [ ] Đã dò Sổ bẫy (BB1–BB10 và dòng mới nếu có), ghi kết quả vào báo cáo.

**Khớp xương và độ phủ**
- [ ] Đã đọc lại prefab/scene/camera; không đổi `FarWall`, `Wall`, `Window_n`, xương; không thêm code.
- [ ] Chân trời/cầu cùng độ cao qua mọi cửa sổ; không lộ ngoài lỗ; không thấy `FarWall` (BK1).
- [ ] Độ phủ đủ cho cách đặt đã chọn, không lộ mép trống ở đầu/cuối (BK2).

**PNG và Unity**
- [ ] PNG kích thước đúng, mỗi file ≤ giới hạn (lớp rộng là tile); import đúng; quy ước pivot nhất quán giữa các lớp.
- [ ] Sorting Layer `Background`, `Order in Layer` đúng thứ tự lớp (`BACKGROUND_STYLE.md` §1.13).
- [ ] Ảnh chụp Game view ≥ 3 vị trí camera: nền nhạt hơn toa, nhân vật đọc rõ.
- [ ] PlayMode `BaoEventScenePlayTests` pass.

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ scene/prefab nếu giữ).

---

## 9.6 InvestigateSpots

**File nguồn**
- [ ] Chi tiết là `data-part="inv_<tên>"` trong SVG nhân vật; món dùng chung có **một** file nguồn `INV_<Món>.svg`; kiểm kê đủ `[x]` (id, loại cụ thể, nguồn `info`/`thought`, điểm bám, bên trái/phải, dáng, vùng).
- [ ] Không có tên NPC, vùng, câu thoại riêng nào lọt vào quy tắc (bẫy BI11).

**Nội dung**
- [ ] Mỗi chi tiết đối chiếu với câu `info`/`thought` của JSON; **không bịa**, không chữ đọc được; chi tiết PLACEHOLDER (Ngày 3) chưa làm khi chưa chốt.
- [ ] Chi tiết dùng chung trùng khớp ở mọi chỗ (đồng hồ hồng, kẹp tóc hồng…).

**Chất lượng hình**
- [ ] **Cùng độ nổi** manh mối và không-manh-mối (IK1).
- [ ] Qua cổng "Liền mạch và hợp lý": T1–T6 (Characters), IK1–IK3, IE1–IE20, F1–F30; ghi kết quả vào báo cáo.
- [ ] Sprite không mang sẵn ánh sáng; kim loại không vệt phản chiếu cứng.
- [ ] Đã dò Sổ bẫy (BI1–BI11), ghi kết quả vào báo cáo.

**Khớp dữ liệu và xương**
- [ ] Không sửa JSON `region`, `InvestigateStage`, `FocusView`; **bảng đối chiếu vùng** đã lập; ô sáng trùm đúng vật (IK2) hoặc lệch đã báo user.
- [ ] Sprite greybox con đã tắt (đã duyệt), Focus View không nhân đôi hình.
- [ ] Chi tiết đúng chỗ và không bị che ở từng dáng đã có.

**PNG và Unity**
- [ ] PNG nhân vật đạt checklist Characters (§9.1); chi tiết đọc được ở phóng to thật (IK3); đã đo cửa sổ Focus View nếu xét độ phân giải.
- [ ] PlayMode `BaoEventScenePlayTests` (và test Investigate liên quan) pass.

**Bàn giao**
- [ ] Nhắc user commit `.svg + .png + .meta` (+ scene nếu giữ).

---

# PHẦN 10. CÒN MỞ

- Ánh sáng và animation: chưa chốt; các chỗ gắn thẻ sẽ sửa sau (§1.5, Phần 3 của từng file phụ).
- Hover outline hiện là hình chữ nhật vàng (`HoverOutline`, WhiteSquare) → thuộc `fe-lighting-fx`.
- NPC đám đông do code tạo (`StorySystemsHost`) → cần sửa code nhỏ (FRONTEND_GUIDE §4.1).
- Train: các quyết định Q1–Q9 của Art Lead (`TRAIN_STYLE.md` Phần 3); công cụ ghép mô-đun Train và script K1–K6 còn thiếu.
- Seats: đã chốt Q1, Q2, Q10, Q11; còn mở Q3–Q9 và Q12 (`SEAT_STYLE.md` Phần 3), nhất là ghế trống/giữ chỗ nhìn thế nào, bóng hành khách nền, ghế trang trí, layout REF1 so với prefab; dáng `Sit` của nhân vật phải chốt cùng ghế; công cụ ghép ghế và script SK1–SK3 còn thiếu.
- Foreground: toàn bộ 10 đề xuất Q1–Q10 chờ Art Lead duyệt (`FOREGROUND_STYLE.md` Phần 3), nhất là đường chân tiền cảnh `y = −d` (Q1), số cột và vị trí (Q2), cách thêm vào prefab (Q10); công cụ ghép tiền cảnh và script FK1–FK3 còn thiếu.
- Backgrounds: toàn bộ 11 đề xuất Q1–Q11 chờ Art Lead duyệt (`BACKGROUND_STYLE.md` Phần 3), nhất là cấu trúc cửa sổ (Q1, chung Train), cảnh ngoài cố định hay cuộn (Q2), giờ trong ngày (Q4), sân ga (Q5, cần GDD); công cụ ghép lớp và script BK1–BK3 còn thiếu.
- InvestigateSpots: các quyết định Q1–Q11 của Art Lead (`INVESTIGATE_STYLE.md` Phần 3), nhất là sprite con hay vẽ liền (Q1), ai sửa `region` JSON (Q3), chiều cao NPC (Q9), phạm vi Ngày 1/Ngày 3 (Q4); cần đo cửa sổ Focus View; công cụ và script IK1–IK3 còn thiếu; dáng `Sit`/`Walk` của nhân vật còn TBD.
