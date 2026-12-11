---
name: fe-world-art
description: World art for "3 Ngày lên đỉnh" — backgrounds/parallax, train carriage pieces, seats, characters (stand/sit/walk), foreground props, Investigate spots drawn with SpriteRenderer, and the Investigate screen art ("graphic B" ink graphic novel character portraits, backgrounds, close-ups). Writes ChatGPT image prompts for these, evaluates the results, requests fixes, post-processes and attaches them in Unity. Use when creating, prompting, evaluating or swapping greybox sprites in the game world.
---

# Frontend: World Art

> **Workflow từ 2026-12-03 (DL-539): ChatGPT vẽ, Claude soạn prompt, đánh giá, hậu kỳ và gắn.** Đọc `fe-common` + `fe-common/PROMPT_GUIDE.md` trước.
> Với mỗi thành phần, phần "Gói prompt và hậu kỳ" (§2.3, §3.3, §4.3, §5.3, §6.3, §7.3) là cách làm hiện tại.
> **Đầu vào (DL-542):** trước khi soạn prompt, **hỏi user template** của thành phần (cột "Template" ở Bản đồ file; quy tắc ở `fe-common/SKILL.md`
> mục "Đầu vào từ user"). Template = cảm nhận của user; phần kiểm kê/kỹ thuật trong file phụ vẫn do Claude điền từ template + dữ liệu game.
> **File phụ trợ (`*_STYLE.md`, `ENVIRONMENT_COMMON.md`, `*_LOG.md`) đã chỉnh cho ChatGPT (2026-12-03, DL-540):** mỗi file có ghi chú đầu file
> nói phần nào dùng được ngay. Phần ChatGPT: `CHARACTER_STYLE.md` Phần 2A, `INVESTIGATE_STYLE.md` §2.0 + §1.13, `BACKGROUND_STYLE.md` §2.0,
> `ENVIRONMENT_COMMON.md` §1.1–§1.2; Train/Seats/Foreground **chưa có mẫu đã thử** (dùng khối "Môi trường trong toa" ở `PROMPT_GUIDE.md` §2.1).
> Phần vẽ SVG (dự phòng cũ) **đã bỏ** khỏi skill ngày 2026-12-03 theo user (DL-541; còn trong lịch sử Git). Khi chữ ARTGUIDE lệch REF ở
> cái nhìn thấy được, **REF thắng** (DL-540). "Trước khi vẽ" trong các file đó nay hiểu là "trước khi soạn prompt".

> Trạng thái (cập nhật 2026-12-03; các lần thử ChatGPT chỉ là thử nghiệm, DL-541):
> - **Characters:** đã thử ChatGPT bảng thiết kế (M1); **làm thật nhân vật đầu tiên (Báo, 5 vòng, bảng thiết kế user duyệt tạm 2026-12-03, mẫu M4)**; 19 nhân vật còn lại theo thứ tự `CHARACTERDOCS.docx`; chưa thử sprite từng dáng. (Hai vòng thử SVG cũ chỉ còn trong `CHARACTER_LOG.md`.)
> - **Train (2026-12-06, DL-545):** template + **tách lớp** (`TRAIN_STYLE.md` §1.3.1) user duyệt; đang ở vòng prompt bảng kit (`fe-experiment\work\train_kit\`). Làm lần lượt Train → Seats → Backgrounds → Foreground.
> - **Train / Seats / Foreground:** có bản đầu (PROPOSED), **chưa thử với ChatGPT**; cách làm ở §3.3 / §4.3 / §5.3 + ghi chú đầu file phụ. Foreground còn nhiều đề xuất chờ Art Lead (`FOREGROUND_STYLE.md` Phần 3).
> - **Môi trường (Train, Seats, Foreground, Backgrounds)** dùng chung `ENVIRONMENT_COMMON.md` (đọc trước file riêng).
> - **Backgrounds:** đã thử ChatGPT panorama ban ngày (M3); giờ trong ngày và cuộn parallax còn mở (`BACKGROUND_STYLE.md` Phần 3).
> - **InvestigateSpots:** đã thử ChatGPT ảnh cận cảnh (M2); chưa thử tầng trên người NPC. **Không phải môi trường**: kế thừa `CHARACTER_STYLE.md`; nguồn nội dung là JSON (`INVESTIGATE_STYLE.md` Phần 3).
> - **INVESTIGATE (đồ họa B, DL-543, 2026-12-05):** màn investigate dùng **đồ họa B = ink graphic novel, semi-realistic** (khác đồ họa A của REF). Thành phần có **3 phần nhỏ**:
>   **1. Character** (`INVESTIGATE_CHARACTER_STYLE.md`: đã làm thật Báo), **2. Background** (`INVESTIGATE_BACKGROUND_STYLE.md`: style chốt DL-544, đã làm thật nền của Báo), **3. Spot** (`INVESTIGATE_SPOT_STYLE.md`: chưa làm;
>   phần InvestigateSpots cũ dự kiến gộp vào). Bảng tổng quan ở **§7.0**.
> - Việc còn lại: làm thật từng thành phần, tinh chỉnh quy tắc khi phát sinh (DL-541) và duyệt các câu mở.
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
| **Phần 7** | **Investigate** (§7.0: 3 phần Character · Background · Spot, đồ họa B) + InvestigateSpots trên sprite A: tài liệu cần đọc, hiện trạng game, khung vẽ chi tiết | Màn investigate; vẽ chi tiết điều tra trên NPC |
| **Phần 8** | Hậu kỳ PNG, import, gắn vào Unity (Characters, Train, Seats, Foreground, Backgrounds, InvestigateSpots), lưu, chụp | Sau khi vẽ xong |
| **Phần 9** | Checklist "asset xong" (cả 6 thành phần) | Trước khi báo xong |
| **Phần 10** | Còn mở | Xem việc chưa chốt |

**File phụ theo thành phần** (cùng thư mục; mỗi thành phần có cùng cấu trúc: Nguyên tắc nền → Phần 1 quy tắc thiết kế → Phần 2 làm việc với REF → Phần 3 chưa chốt → Phụ lục Sổ bẫy):

| Thành phần | Template đầu vào (user điền, `templates/`) | Quy tắc, quy trình, cổng, Sổ bẫy | Nhật ký và số đo REF1 (**không phải quy tắc**, khi vẽ không cần đọc) | Trạng thái |
|---|---|---|---|---|
| Characters | `CHARACTER_TEMPLATE.md` (thiết kế), `CHARACTER_POSE_TEMPLATE.md` (dáng) | `CHARACTER_STYLE.md` | `CHARACTER_LOG.md` | ChatGPT: bảng thiết kế đã làm thật 1 nhân vật (Báo, M4); dáng chưa thử |
| Train | `TRAIN_TEMPLATE.md` | `TRAIN_STYLE.md` | `TRAIN_LOG.md` | PROPOSED, chưa thử |
| Môi trường: phần dùng chung | — | `ENVIRONMENT_COMMON.md` (ngôn ngữ vẽ, ánh sáng, liền mạch, lỗi kỹ thuật ảnh E22–E30, test K1/K4/K5/K6, Sorting Layer) | không có | PROPOSED, chưa thử |
| Seats | `SEAT_TEMPLATE.md` | `SEAT_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md` và `TRAIN_STYLE.md`) | `SEAT_LOG.md` | PROPOSED, chưa thử |
| Foreground | `FOREGROUND_TEMPLATE.md` | `FOREGROUND_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md` và `TRAIN_STYLE.md`) | `FOREGROUND_LOG.md` | PROPOSED, chưa thử |
| Backgrounds | `BACKGROUND_TEMPLATE.md` | `BACKGROUND_STYLE.md` (kế thừa `ENVIRONMENT_COMMON.md`; đọc thêm `TRAIN_STYLE.md` §1.7) | `BACKGROUND_LOG.md` | ChatGPT: đã thử panorama (M3); phần khác PROPOSED |
| InvestigateSpots | `INVESTIGATE_TEMPLATE.md` | `INVESTIGATE_STYLE.md` (kế thừa **`CHARACTER_STYLE.md`**, không phải `ENVIRONMENT_COMMON.md`) | `INVESTIGATE_LOG.md` (kiểm kê 25 điểm điều tra từ JSON) | ChatGPT: đã thử cận cảnh (M2); tầng trên người chưa thử |
| **INVESTIGATE (đồ họa B, DL-543): 3 phần** | xem 3 dòng dưới; tổng quan ở **§7.0** | | | |
| ↳ **Màn tổng khung dọc (mới nhất, 2026-12-11)** | — | **`INVESTIGATE_PANEL_PIPELINE.md`**: quy trình + số đã chốt (khung 0,90, viền truyện tranh, video dọc, lớp L0–L3, nền mờ hai bên), đọc trước 3 dòng dưới | `fe-experiment/work/investigate_video/BACKGROUND_COMMON.md` | **Báo DUYỆT CHÍNH THỨC 2026-12-11 = mẫu chuẩn cho mọi NPC (DL-569)** |
| ↳ **1. Investigate Character** | `INVESTIGATE_CHARACTER_TEMPLATE.md` (bảng đầu vào riêng từng nhân vật; Claude điền đề xuất, user duyệt) | `INVESTIGATE_CHARACTER_STYLE.md` (đọc kèm `INVESTIGATE_STYLE.md` cho dữ liệu JSON / cùng độ nổi) | chưa có (lịch sử thử: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.prompt.md`) | **Đã làm thật Báo** (ảnh mốc); khung prompt chưa thử với nhân vật thứ hai |
| ↳ **2. Investigate Background** | chưa có (đầu vào nền: §2.1 bước 2 của file style) | `INVESTIGATE_BACKGROUND_STYLE.md` (quy tắc, khung prompt ảnh ghép + xóa nhân vật, sổ bẫy IB) | chưa có (lịch sử thử: `ArtSource/_Reference/WorldArt/InvestigateBackground_REF.prompt.md`) | **Style chốt (DL-544), đã làm thật nền của Báo** (ảnh mốc + nền trống); khung prompt chưa thử với nhân vật khác / dáng ngồi |
| ↳ **3. Investigate Spot** (đặc điểm điều tra + cận cảnh) | chưa có (tạm dùng `INVESTIGATE_TEMPLATE.md` của đồ họa A) | `INVESTIGATE_SPOT_STYLE.md` (khung quản lý) + `INVESTIGATE_STYLE.md` (dữ liệu, sẽ gộp) | `INVESTIGATE_LOG.md` | **Chưa làm:** chưa có prompt cận cảnh B |
| Concept cảnh / key art (chỉ tham chiếu) | `SCENE_CONCEPT_TEMPLATE.md` | `PROMPT_GUIDE.md` §2.2-E | — | Chưa thử |

Khi thêm thành phần mới: tạo `<TÊN>_STYLE.md` + `<TÊN>_LOG.md` + `templates/<TÊN>_TEMPLATE.md` theo cùng cấu trúc, rồi thêm vào bảng trên và mục lục template ở `fe-common/SKILL.md`.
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
1. **REF (`ArtSource/_Reference/REF.png`, tài liệu cũ gọi REF1) là khuôn phong cách và thang đo, không phải khuôn nội dung.** Đính kèm
   vào prompt để ChatGPT bắt phong cách (`PROMPT_GUIDE.md` §3); không xin ChatGPT chép lại nhân vật/bố cục của REF. Số liệu REF nằm ở `*_LOG.md`.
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
1. **Sprite không mang sẵn ánh sáng:** không viền sáng, vệt sáng/highlight theo hướng, bóng đổ một hướng, bóng dưới chân, ánh màu của nguồn cụ thể (nắng, đèn), chuyển sắc sáng–tối giả, biến thể theo giờ. Prompt luôn có khối ánh sáng tạm (`PROMPT_GUIDE.md` §2.3); ảnh có những thứ này → không đạt KT8, soạn prompt sửa.
2. Ảnh REF có những thứ này (nhất là nắng chéo): khi đính REF, nói rõ "use only for style, ignore its lighting"; ghi lại trong `EVAL_<nn>.md` để `fe-lighting-fx` dùng làm đích.
3. Chỉ được giữ sáng tối theo khối (base + shadow + highlight) của chính vật.
4. Xin vẽ đủ phần bị che (ví dụ phần thân sau lưng ghế) khi vật sẽ được đặt ở nhiều chỗ.
5. Không tự tách layer, không xuất nhiều PNG cho một đối tượng, không đổi cấu trúc scene/prefab khi chưa được duyệt.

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

**Đọc `CHARACTER_STYLE.md` (cùng thư mục) trước khi soạn prompt cho bất kỳ nhân vật nào**, theo thứ tự:
1. Nguyên tắc nền (REF là khuôn phong cách và khuôn người, DL-540; số đo REF1 không phải quy tắc).
2. Phần 1: quy tắc thiết kế (gồm §1.5 không nướng ánh sáng, §1.6 liền mạch và hợp lý — dùng để chấm).
3. **Phần 2A: làm việc với ChatGPT.**
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật (toạ độ, chiều cao, dáng, công cụ).

## 2.2 Chiều cao nhân vật (theo từng nhân vật, không phải hằng số)

- **DL-548 (2026-12-07): người lớn chuẩn (cô gái đứng REF) = 2.9 unit**; camera orthographic 3.45, tâm Y 2.14 → nhân vật ≈ 42% chiều cao khung, tỉ lệ toa/nhân vật như REF. Toa giữ số đo DL-204.
- Sprite đứng = hình 3/4 cắt từ bảng thiết kế đã duyệt (`fe-experiment\tools\cut_character_v2.py`), PPU = cao nhân vật px / chiều cao unit; collider, `HoverOutline`, `Label` theo chiều cao sprite.
- Mỗi nhân vật có chiều cao riêng ghi trong brief/kiểm kê (trẻ em, người cao tuổi, vóc dáng khác sẽ lệch mốc).
- Nếu chiều cao khác nhiều so với collider hiện có: **hỏi user trước**, không tự sửa collider.

## 2.3 Gói prompt và hậu kỳ (Characters — GPT)

**Mẫu chuẩn:** `fe-common/PROMPT_EXAMPLES.md` **M4** (bảng thiết kế Báo, bản chặt; M1 là bản gốc). Quy trình chi tiết, thuộc tính phong cách, câu rào: `CHARACTER_STYLE.md` Phần 2A.
Bảng Báo ở M1 chỉ là **thử nghiệm** (DL-541). Bảng Báo vòng 5 (M4) là bảng đầu tiên user **duyệt (tạm thời)**, dùng được làm ảnh tham chiếu cho dáng của Báo.

**Quy trình mỗi nhân vật (user 2026-12-03, theo thứ tự `CHARACTERDOCS.docx`):** đọc mô tả + JSON + thoại → Claude **đề xuất template đã điền** (vibe riêng, khác các nhân vật khác, nêu chỗ lệch dữ liệu, kèm câu hỏi chốt)
→ user góp ý/duyệt → Claude soạn `PROMPT_<nn>.md` **chặt** (khối `MANDATORY RULES`, `AGE LOOK`, `VIEW VISIBILITY`, câu tự kiểm tra; `PROMPT_GUIDE.md` §0, §2.5; mẫu M4) → user gửi ChatGPT, trả ảnh → Claude chấm → user chê chi tiết nào thì
vòng sau **kế thừa nguyên prompt và chỉ thêm** đúng chỗ đó → user duyệt. Prompt không để ChatGPT đoán bất cứ điều gì (hướng, vị trí, bên, cỡ, thứ không được có).

**Hai bước cho mỗi nhân vật:**
1. **Bảng thiết kế** (`PROMPT_GUIDE.md` §2.2-A, đã thử): 3 góc nhìn (3/4, nghiêng, chính diện), nền xám nhạt phẳng, 3:2. Ảnh đính: `REF.png` + ảnh cắt
   nhân vật từ REF (`Character_REF.png`) — sau này có thể thêm một nhân vật **đã duyệt** để giữ cùng khuôn. User duyệt bảng → thiết kế khoá.
2. **Sprite trong game từng dáng** (§2.2-A2, **chưa thử**): đính `REF.png` + bảng thiết kế đã duyệt; một dáng mỗi ảnh. Góc nhìn trong game: **3/4 như cô gái REF**
   (PROVISIONAL, DL-541). Có thể thử cắt thẳng góc 3/4 từ bảng thiết kế nếu đủ độ phân giải (so KT3).

**Thẻ nhân vật** (khối riêng trong prompt, theo M4; khối `MANDATORY RULES` đứng ngay trước thẻ, thẻ có thêm dòng Mặt, Tay, `AGE LOOK` theo bảng tuổi `CHARACTER_STYLE.md` §2A.6): tên + "keep this design exactly the same in every image" · nhóm tuổi, vóc dáng · da (tên + HEX) · tóc
(kiểu, độ dài, "hugs the head, not wider than the head" nếu tóc ngắn) · từng món quần áo: loại cụ thể + màu tên + HEX + viền/sọc · giày ·
**chi tiết điều tra** (Phần 7): loại, bên TRÁI/PHẢI của nhân vật, "subtle, no more noticeable than the clothing details" · "No other accessories."
Nội dung **lấy từ dữ liệu** (GDD, `Documentation/Design/CHARACTERDOCS.docx`, JSON thoại/điều tra, `NpcIds.cs`); thiếu thì hỏi user, không bịa.

**Hướng mặt:** chọn để chi tiết điều tra ở phía gần người xem (chi tiết bên TRÁI nhân vật → quay về TRÁI người xem, như M1). Nếu sau này
lật ngang (`flipX`) khi nhân vật đi ngược hướng (**chưa quyết**, hiện code chưa lật nhân vật) → chi tiết sẽ hiện như ở bên kia; báo user nếu lời thoại nói rõ bên (`INVESTIGATE_STYLE.md` IE3).

**Tiêu chí riêng (PC5, PC7–PC9):** khớp khuôn người REF (đặt cạnh `Character_REF.png` cùng chiều cao) · silhouette khác các NPC đã duyệt · đủ món trong thẻ, đúng bên ·
chi tiết điều tra thấy được nhưng không nổi hơn quần áo · đúng nhóm tuổi **và khác nhóm tuổi của các nhân vật đã duyệt** (PC7, bảng §2A.6) · mặt chỉ có mắt, không chân mày · ba góc đồng bộ chiều cao, chi tiết bị che không bị vẽ, chi tiết phải lộ thì lộ (PC8, `CHARACTER_STYLE.md` §2A.7) · màu phẳng đều (PC9) · hai bàn tay đều thấy rõ (B21).

**Hậu kỳ** (`PROMPT_GUIDE.md` §6 + thêm):
- Tách nền xám nhạt (ảnh ChatGPT không có alpha), cắt phần dùng.
- Chiều cao px cuối = chiều cao nhân vật (unit, §2.2) × 370.
- Căn **tâm thân giữa khung theo chiều ngang**; **đường chân cách đáy khung ~14 px** (chừa bóng dưới chân) `[CHỜ-ÁNH-SÁNG]`.
- Pivot Unity = Custom `(0.5, chừa_đáy / cao_ảnh)` `[CHỜ-ÁNH-SÁNG]`; ghi pivot và chiều cao vào `<Tên>.prompt.md`.
- Tên: `<NPC_ID>_<Dáng>` (`NPC_KHANH_Stand`); bảng thiết kế `<NPC_ID>_Sheet` (đề xuất, chỉ ở `ArtSource/`); gốc ở `ArtSource/WorldArt/Characters/`,
  PNG game ở `Frontend/WorldArt/Characters/`.

## 2.4 Dáng

- `Stand`: greybox đã có; art: GPT (§2.3).
- `Sit`: GPT (§2.2-A2, chưa thử), đính bảng thiết kế đã duyệt; REF có mẫu ngồi (cậu trai trong `Character_REF.png`) nên đính kèm làm mẫu dáng; nói rõ
  "draw only the character, no bench"; chiều cao mặt ghế lấy từ ghế đã duyệt / `SEAT_STYLE.md`. Trong game — TBD (NPC chưa có dáng ngồi trong code; cần sửa code nhỏ → hỏi user).
- Pivot dáng ngồi: TBD.
- `Walk` và hoạt ảnh nhiều khung: **làm theo `fe-animation/WALK_CYCLE.md`** (DL-550: frame-by-frame do ChatGPT vẽ, 4 hình to/ảnh, KHÔNG nhiều khung trong một ảnh). Sprite đi bộ: Mesh Tight.

## 2.5 Công cụ

- Công cụ cũ (SVG, `art-wip\`) **đã xoá** (user, 2026-12-03). Chưa có công cụ nào cho workflow mới.
- Cần làm ở lần làm thật đầu tiên (để **ngoài repo**, ví dụ `fe-experiment\tools\`): script kiểm KT1/KT3 và tách nền/cắt/scale (PowerShell + System.Drawing, `PROMPT_GUIDE.md` §6);
  script Unity import/gắn sprite/khôi phục/chụp Game view (C# chạy bằng `unity command "script eval" --file`, hoặc làm trực tiếp qua Unity MCP). Hỏi Art Lead nếu team cần đưa vào repo.

---

# PHẦN 3. TRAIN (TOA TÀU)

## 3.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md` (phần dùng chung của môi trường), rồi `TRAIN_STYLE.md` (cùng thư mục) trước khi vẽ bất kỳ mô-đun toa nào**, theo thứ tự:
1. Nguyên tắc nền (REF là khuôn phong cách, DL-540; số đo REF1 không phải quy tắc; hai nguồn sự thật: REF và game).
2. Phần 1: quy tắc thiết kế (gồm §1.3 mô-đun/tile, §1.6 không nướng ánh sáng, §1.8 liền mạch và hợp lý).
3. Phần 2: đọc lại prefab (§2.1); **soạn prompt theo §3.3 dưới đây + ghi chú đầu `TRAIN_STYLE.md`**.
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 3.2 Xương của game

- Toa là prefab `Prefabs/Train/Carriage.prefab` (script `Carriage.cs`, ghép bốn toa bằng `TrainLayout.cs`), dùng chung cho cả 4 toa.
- **Đọc lại prefab và code trước mỗi lần làm.** Hằng số (32 unit, 12 ghế, 3 cửa, 4 cửa sổ…) chỉ là BASELINE: bảng ở `TRAIN_STYLE.md` §2.1.
- Thay áo, giữ xương: chỉ đổi sprite (§1.3, `TRAIN_STYLE.md` §2.1 ràng buộc).

## 3.3 Gói prompt và hậu kỳ (Train)

**Ai làm (FRONTEND_GUIDE §1.1):** tường, cửa sổ, cửa, khớp nối = **GPT** (từng mô-đun); sàn, trần (dải lặp) = **GPT→C**.

**Tách lớp (DL-545):** mỗi lớp / thành phần nhỏ một sprite; bảng lớp, tên, cách gắn (`TrainArt`, Tiled/Sliced): `TRAIN_STYLE.md` §1.3.1. Bước đầu là **bảng kit** chất liệu (6 mảnh một ảnh).

**Nội dung prompt:**
- **Mỗi mô-đun một ảnh** (không xin cả toa một ảnh để cắt); ngoại lệ: bảng kit chất liệu. Kích thước mô-đun (unit) **đọc từ prefab** (§3.2), ghi tỷ lệ rộng:cao vào prompt
  ("the piece is about 3 times wider than tall").
- **Chưa có mẫu đã thử.** Dựng theo công thức `PROMPT_GUIDE.md` §0: ảnh 1 = `REF.png` với "Look ONLY at the <mô-đun>" (cách của M3) + thuộc tính nhóm
  "Môi trường trong toa" (§2.1) + định dạng **B** (§2.2). Vật liệu, màu, hình khối lấy từ kiến thức trong `ENVIRONMENT_COMMON.md` + `TRAIN_STYLE.md`,
  tả màu bằng lời đọc từ REF.
- Cửa sổ: lỗ/kính để **xám nhạt phẳng** (Claude khoét thành trong suốt ở hậu kỳ), **không vẽ cảnh ngoài** (thuộc Backgrounds). Cửa: xin trạng thái đóng/mở
  **trong cùng một ảnh** nếu cần cả hai (bẫy GB3, `PROMPT_GUIDE.md`).
- Sàn, trần: xin một mẫu vật liệu ngắn (màu, vân); Claude dựng dải lặp liền từ đó (cắt ghép PNG).

**Ảnh đính kèm:** mô-đun toa đã duyệt (nếu có) + `REF.png`.

**Tiêu chí riêng (PC5):** mép trái–phải ghép liền (KT7) · đường sàn/đường cửa sổ cùng độ cao giữa các mô-đun · lỗ cửa sổ trong suốt thật ·
không có người/đồ vật ngoài danh sách.

**Hậu kỳ:** scale theo kích thước mô-đun trong prefab × 370 (không scale không đều; lệch tỷ lệ > 5% → báo user hoặc soạn prompt sửa) ·
khoét/làm sạch lỗ cửa sổ · làm mép liền · mỗi PNG ≤ giới hạn *(đề xuất ≤ 4096 px cạnh dài, chờ Art Lead chốt)* (lòng toa 32 unit ≈ 11,840 px nên phải là mô-đun) ·
pivot mỗi loại mô-đun một quy ước nhất quán (TBD, chốt khi thử; mặc định Center) · tên `TRN_` (`FRONTEND_GUIDE` §3); gốc `ArtSource/WorldArt/Train/`, PNG `Frontend/WorldArt/Train/`.

## 3.4 Công cụ

- Như §2.5. Có: `fe-experiment\tools\build_train_tiles.ps1` (dựng tile màu phẳng từ kit, ngoài repo). Còn thiếu: ghép thử mô-đun cạnh nhau để kiểm KT7 (làm ở lần thử đầu).

---

# PHẦN 4. SEATS (GHẾ)

## 4.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md`** (nền cho môi trường), rồi **`SEAT_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ mô-đun ghế nào, theo thứ tự:
1. Nguyên tắc nền (REF là khuôn phong cách, DL-540; hai nguồn sự thật; ghế và người ngồi là một cặp; art ghế không đổi theo trạng thái).
2. Phần 1: quy tắc thiết kế (gồm §1.2 collider không đổi, §1.3 mô-đun hay băng liền, §1.7 không nướng ánh sáng, §1.8 liền mạch và hợp lý).
3. Phần 2: đọc lại prefab (§2.1); **soạn prompt theo §4.3 dưới đây + ghi chú đầu `SEAT_STYLE.md`**.
4. Phần 3 và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 4.2 Xương của game

- Ghế nằm trong `Prefabs/Train/Carriage.prefab`: `Seat_01..12` (script `Seat`; có `Body`, `HoverOutline`, `Passenger`, `SeatAnchor`, `Label`) và `Decorative_01..12` (không có script `Seat`).
- **Đọc lại prefab và code trước mỗi lần làm.** Hằng số (12 ghế, bước 1.0 unit, `Body`/collider 0.9 × 1.95…) chỉ là BASELINE: bảng ở `SEAT_STYLE.md` §2.1.
- Thay áo, giữ xương: chỉ đổi sprite (§1.3). Ghế chỉ click được khi trống; trạng thái thể hiện bằng lớp phủ/ẩn hiện, không bằng sprite khác (`SEAT_STYLE.md` Nguyên tắc nền 5).
- **Đã chốt:** art ghế là **băng liền theo nhóm** (băng 2 chỗ, băng 4 chỗ), đặt ở object riêng `SeatBand_<nhóm>`; `Body` giữ collider và tắt hiển thị (`SEAT_STYLE.md` §1.3, §1.4).

## 4.3 Gói prompt và hậu kỳ (Seats — GPT)

**Nội dung prompt:**
- Mỗi băng một ảnh (băng 2 chỗ, băng 4 chỗ); nói rõ **số chỗ**, khoảng cách đều giữa các chỗ (bước x 1.0 unit, đọc lại prefab), nhìn ngang.
- Xin cả hai băng **trong cùng một ảnh** (hai vật tách rời, cách xa nhau) để chúng giống nhau (bẫy GB3, `PROMPT_GUIDE.md`); Claude cắt ra.
- Ghế trống, không người, không đồ vật trên ghế; không vẽ trạng thái (giữ chỗ, có người) vào ảnh (`SEAT_STYLE.md` Nguyên tắc nền 5).
- **Chưa có mẫu đã thử.** Như Train: `REF.png` + "Look ONLY at the red bench seats" + thuộc tính "Môi trường trong toa" (`PROMPT_GUIDE.md` §2.1) + định dạng **B**.
  Màu, hình khối theo kiến thức trong `SEAT_STYLE.md`; REF có sẵn ghế (đệm đỏ san hô, gối tựa be ấm) nên chép cách vẽ từ REF.

**Ảnh đính kèm:** mô-đun toa đã duyệt (cùng ngôn ngữ vật liệu) + `REF.png`. Nếu đã có nhân vật `Sit` duyệt: đính để khớp chiều cao mặt ghế.

**Tiêu chí riêng (PC5):** đúng số chỗ, các chỗ đều nhau · khớp vị trí x của `Seat_nn` khi đặt vào (SK1) · nhân vật `Sit` đã duyệt ngồi khớp (SK2).

**Hậu kỳ:** scale sao cho bước giữa các chỗ = 1.0 unit × 370 px; pivot **Bottom Center tại tâm nhóm ghế**, đáy băng trên `y = 0`
*(đã duyệt; `SEAT_STYLE.md` §1.3)*; collider không đổi, art có thể thấp hơn collider (`SEAT_STYLE.md` §1.2) ·
tên `SEAT_` (đề xuất `SEAT_Bench_Two`, `SEAT_Bench_Four`); gốc `ArtSource/WorldArt/Seats/`, PNG `Frontend/WorldArt/Seats/`.

## 4.4 Công cụ

- Như §2.5. Còn thiếu: ghép băng ghế + nhân vật ngồi để kiểm SK1–SK2 (làm ở lần thử đầu).

---

# PHẦN 5. FOREGROUND (TIỀN CẢNH)

## 5.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md`** (nền cho môi trường), rồi **`FOREGROUND_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ mô-đun tiền cảnh nào, theo thứ tự:
1. Nguyên tắc nền (REF là khuôn phong cách, DL-540; tiền cảnh là mặt phẳng sâu riêng; gameplay trước).
2. Phần 1: quy tắc thiết kế (gồm §1.2 đường chân tiền cảnh, §1.7 che gameplay, §1.10 không nướng ánh sáng, §1.11 liền mạch).
3. Phần 2: đọc lại prefab/scene (§2.1); **soạn prompt theo §5.3 dưới đây + ghi chú đầu `FOREGROUND_STYLE.md`**.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 5.2 Hiện trạng game

- Sorting Layer `Foreground` đã có, nằm **trên** `Characters`; **chưa có art, chưa có đối tượng trong `Carriage.prefab`, chưa có code** đụng tới layer này (bảng: `FOREGROUND_STYLE.md` §2.1).
- Hình thoi `Diamond` debug trong scene test dùng layer `Foreground`: không phải art, dễ lẫn khi chụp kiểm.
- Thêm đối tượng tiền cảnh vào `Carriage.prefab` là sửa prefab: **xin duyệt trước** (đề xuất nhóm `FG_Group`, `FOREGROUND_STYLE.md` Q10).
- **Không collider, không hover** cho vật tiền cảnh.

## 5.3 Gói prompt và hậu kỳ (Foreground — GPT)

**Nội dung prompt** (**chưa có mẫu đã thử**): mỗi vật một ảnh (ví dụ một cột vịn từ sàn đến trần); tỷ lệ cao:rộng theo kích thước cần (cột ≈ 5.1 unit cao);
`REF.png` + "Look ONLY at the vertical poles" + thuộc tính "Môi trường trong toa" + định dạng **B** (`PROMPT_GUIDE.md` §2.1–§2.2); cùng màu/vật liệu với vật
cùng loại ở toa (đính mô-đun toa đã duyệt nếu có); không blur, không bóng đổ. Cây lá tiền cảnh trong REF (góc phải dưới) là trang trí mờ: không vẽ khi chưa có yêu cầu.

**Tiêu chí riêng (PC5):** cùng màu với vật cùng loại ở toa · mảnh, không che nhân vật/nhãn/vùng click khi đặt vào (FK1–FK2).

**Hậu kỳ:** chiều cao đúng (cột ≈ 5.1 unit ≈ 1900 px), không scale không đều; pivot Bottom Center tại chân đế, đặt lên
**đường chân tiền cảnh `y = −d`** *(đề xuất, chờ duyệt; `FOREGROUND_STYLE.md` §1.2)*, đường chân toa và nhân vật vẫn là `y = 0` (§1.2) ·
tên `FG_` (đề xuất `FG_Pole_Front`); gốc `ArtSource/WorldArt/Foreground/`, PNG `Frontend/WorldArt/Foreground/`.

## 5.4 Công cụ

- Như §2.5. Còn thiếu: ghép tiền cảnh vào ảnh chụp game để kiểm FK1–FK3.

---

# PHẦN 6. BACKGROUNDS (CẢNH NGOÀI CỬA SỔ)

## 6.1 Tài liệu cần đọc

**Đọc `ENVIRONMENT_COMMON.md`, rồi `TRAIN_STYLE.md` §1.7** (cửa sổ và cảnh ngoài), rồi **`BACKGROUND_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ lớp cảnh ngoài nào, theo thứ tự:
1. Nguyên tắc nền (REF1 chỉ lộ vài lát qua cửa sổ; bầu trời là ngoại lệ có kiểm soát; không giả định cuộn; không bịa ga).
2. Phần 1: quy tắc thiết kế (gồm §1.2 lớp và độ sâu, §1.3 vùng thấy và độ phủ, §1.4 cấu trúc cửa sổ, §1.5 bầu trời và giờ).
3. Phần 2: đọc lại prefab/scene/camera (§2.1), rồi **§2.0 (quy trình ChatGPT, M3)**.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 6.2 Hiện trạng game

- **Chưa có art Backgrounds**; "cảnh ngoài" hiện chỉ là màu xanh nhạt phẳng của sprite `Window_n`.
- Layer `Background` hiện chỉ chứa `Wall` và `FarWall` của **toa** (không phải cảnh ngoài; đừng sửa khi vẽ cảnh ngoài).
- **Chưa có code parallax/cuộn nền.** Cuộn thuộc `fe-animation`; cần code thì hỏi user.
- Đặt cảnh ngoài vào prefab/scene là sửa prefab/scene: **xin duyệt trước**, một người sửa một lúc.
- Bảng đầy đủ: `BACKGROUND_STYLE.md` §2.1.

## 6.3 Gói prompt và hậu kỳ (Backgrounds — GPT)

**Mẫu chuẩn:** `fe-common/PROMPT_EXAMPLES.md` **M3** (panorama ngoài cửa sổ). Chi tiết: `BACKGROUND_STYLE.md` Phần 2.

**Nội dung prompt:**
- **Mặc định: một panorama liền** (đủ mọi tầng sâu trong một ảnh, nền đặc, 3:2) như M3 — hợp với đề xuất "gắn theo màn hình, không cuộn" của `BACKGROUND_STYLE.md` Q2.
  Tách lớp parallax (trời/mây/xa/giữa/gần) **chưa thử**; chỉ làm khi user chốt có cuộn.
- Ảnh đính `REF.png` + "Look ONLY at the outdoor scenery visible through the train windows" + kê nội dung thấy được + màu tả bằng lời + rào
  "Not more detailed, not more realistic" + liệt kê thứ không được vẽ (toa, khung, ghế, cột, nhân vật, UI, phản chiếu).
- Ràng buộc game: vật dài (cầu, chân trời) **nằm ngang một độ cao suốt chiều rộng**; hai mép giống nhau.
- Cảnh khác REF (ga, giờ khác): nội dung **lấy từ GDD**; sân ga, tên ga: không bịa (`BACKGROUND_STYLE.md` Q5); giờ trong ngày (Q4) chưa chốt → hỏi user.

**Tiêu chí riêng (PC5):** đặt cạnh phần cửa sổ của REF: cùng màu, độ mềm, mức chi tiết · cầu/chân trời ngang · nền nhạt hơn toa, nhân vật vẫn đọc rõ ·
không lộ mép trống trong vùng thấy (BK1–BK2).

**Hậu kỳ:** ảnh ChatGPT 1536 px rộng: một màn hình (~10.4 unit) ở PPU 370 cần ~3850 px → **thiếu ~2.5 lần ở @2x**, đủ cho 1080p (~1.25 lần);
phóng to > 115% thì báo user (FRONTEND_GUIDE §7) · **chỉ cần vùng thấy qua cửa sổ + lề** (`BACKGROUND_STYLE.md` §1.3) · kích thước cửa sổ lấy từ
**prefab/bảng lưới Train**, không từ REF · tên `BG_` (đề xuất `BG_River_Day` cho panorama; `BG_Sky_Day`, `BG_City_Far`… nếu tách lớp);
gốc `ArtSource/WorldArt/Backgrounds/`, PNG `Frontend/WorldArt/Backgrounds/`.

## 6.4 Công cụ

- Như §2.5. Còn thiếu: ghép lớp sau lỗ cửa sổ, dời lớp thử cuộn, nhân màu thử theo giờ (BK1–BK3).

---

# PHẦN 7. INVESTIGATE (ĐỒ HỌA B: CHARACTER · BACKGROUND · SPOT) VÀ INVESTIGATESPOTS TRÊN NPC

## 7.0 Thành phần Investigate: 3 phần nhỏ (DL-543, 2026-12-05)

Màn investigate (tổng và cận cảnh) dùng **đồ họa B** (ink graphic novel, semi-realistic), không dùng sprite A. Luồng: nhân vật trong toa (A) → điều tra → **màn tổng (B)** →
giữ vào 1 đặc điểm → **màn cận cảnh (B)** → về màn tổng → xong → về A. Thành phần gồm **3 phần**; mỗi phần có **một file riêng** (đọc file đó khi làm phần đó):

| # | Phần | Là gì | File | Template đầu vào | Trạng thái |
|---|---|---|---|---|---|
| 1 | **Investigate Character** | Ảnh nhân vật đồ họa B ở màn tổng (toàn thân, giữ đủ món, tình trạng riêng từng nhân vật). Sau này còn pose, animation, juice | `INVESTIGATE_CHARACTER_STYLE.md` | `INVESTIGATE_CHARACTER_TEMPLATE.md` | **Làm thật Báo, ảnh mốc đã duyệt**; khung prompt chưa thử với nhân vật thứ hai |
| 2 | **Investigate Background** | Nền sau nhân vật ở màn investigate, đồ họa B: **bối cảnh thật quanh từng nhân vật**, chi tiết như nhân vật, **giữ bộ màu A làm dịu**, nhân vật giữa toàn thân, khung **Zoom 2** (~4:7) | `INVESTIGATE_BACKGROUND_STYLE.md` | chưa có | **Style chốt (DL-544)**; ảnh mốc `InvestigateBackground_REF.png` + `InvestigateBackground_Empty_REF.png`; chưa thử nhân vật khác / dáng ngồi |
| 3 | **Investigate Spot** | Các đặc điểm điều tra trên nhân vật B (màn tổng, chi tiết vừa phải) **và** màn cận cảnh của một đặc điểm (chi tiết hơn rõ rệt). **Gộp** InvestigateSpots cũ vào (PROPOSED) | `INVESTIGATE_SPOT_STYLE.md` (+ `INVESTIGATE_STYLE.md`, `INVESTIGATE_LOG.md` cho dữ liệu JSON, cùng độ nổi, kiểm kê) | chưa có (tạm `INVESTIGATE_TEMPLATE.md`) | **Chưa làm** cận cảnh B |

**Nguyên tắc chung của cả 3 phần:** cùng một người ở A và B (không mất món, không đổi màu); ba tầng chi tiết A < B tổng < B cận cảnh; cùng độ nổi mọi đặc điểm (không lộ manh mối);
nền nhạt hơn nhân vật để nhân vật đọc trước; Frontend không sửa JSON và không sửa code Focus View khi chưa được duyệt (Focus View hiện chép sprite A; hiển thị ảnh B và ô `region` trên ảnh B cần sửa code, **TBD**).
Câu hỏi còn mở của từng phần: bảng ở file của phần đó; tổng hợp: `INVESTIGATE_CHARACTER_STYLE.md` Phần 3.

Phần 7 từ §7.1 trở xuống là **InvestigateSpots cũ trên sprite A trong toa** (đồ họa A) và **dữ liệu** (JSON, `region`); ảnh cận cảnh M2 (đồ họa A) sẽ được thay bằng cận cảnh đồ họa B khi phần Spot chốt.

## 7.1 Tài liệu cần đọc

InvestigateSpots **không phải môi trường**: đọc **`CHARACTER_STYLE.md`** trước (không cần `ENVIRONMENT_COMMON.md`), rồi **`INVESTIGATE_STYLE.md`** (cùng thư mục) trước khi vẽ bất kỳ chi tiết điều tra nào, theo thứ tự:
1. Nguyên tắc nền (nguồn là JSON; cùng độ nổi; không bịa; không sửa dữ liệu cốt truyện).
2. Phần 1: quy tắc thiết kế (gồm §1.3 cùng độ nổi, §1.4 chi tiết dùng chung, §1.5 cách tổ chức, §1.6 phóng to, §1.7 vùng điều tra).
3. Phần 2: đọc lại JSON và code (§2.1), rồi **§2.0 (quy trình ChatGPT, M2)**.
4. Phần 3 (nhiều đề xuất chờ Art Lead duyệt) và Phụ lục (Sổ bẫy).

Phần dưới chỉ là khung kỹ thuật.

## 7.2 Hiện trạng game

- **Chưa có art InvestigateSpots**; greybox là sprite con của NPC (`Watch (greybox)`, `FaceTape (greybox)`).
- Focus View hiển thị **bản sao** NPC (sao chép mọi `SpriteRenderer` đang bật, kể cả sprite con) với camera riêng; `region` trong JSON do UI vẽ thành ô sáng, code không đọc hình.
- **Frontend không sửa JSON** (`region`, `clue`, thoại) và không sửa `InvestigateStage`/`FocusView`; cần sửa thì hỏi user.
- Bảng đầy đủ: `INVESTIGATE_STYLE.md` §2.1; danh sách 25 điểm: `INVESTIGATE_LOG.md` §1.

## 7.3 Gói prompt và hậu kỳ (InvestigateSpots — GPT)

**Cách tổ chức** (đề xuất mặc định, `INVESTIGATE_STYLE.md` Q1 chưa chốt): chi tiết **nằm trong ảnh nhân vật** — liệt kê trong prompt nhân vật (§2.3),
không xin ảnh riêng. Món dùng chung (đồng hồ hồng, kẹp tóc hồng, hình mặt trời, hình xăm — `INVESTIGATE_STYLE.md` §1.4): xin một ảnh
đồ vật riêng trước (`INV_<Món>`), duyệt, rồi **đính ảnh đó** vào prompt mọi nhân vật mang món này để giữ giống nhau.

**Nội dung prompt** (trong thẻ nhân vật, như M1): mỗi chi tiết: loại vật cụ thể, màu (tên + HEX), vị trí trên người (bên **TRÁI/PHẢI của nhân vật**,
viết hoa như M1), kích thước tương đối — **chỉ lấy từ câu `info`/`thought` trong JSON và GDD** (`INVESTIGATE_LOG.md` §1), không bịa. Không chữ đọc được
(ký hiệu thay chữ; mặt đồng hồ "tick marks only"). Câu cùng độ nổi của M1: `<chi tiết> are subtle, no more noticeable than the clothing details.`
Không nói với ChatGPT món nào là manh mối (`INVESTIGATE_STYLE.md` §1.3).

**Ảnh cận cảnh từng món** (tầng cận cảnh, `INVESTIGATE_STYLE.md` §1.13; thuộc `UI/FocusView`): mẫu chuẩn **M2** — đính `REF.png` + bảng thiết kế đã duyệt
của nhân vật; vuông 1:1, tràn khung, vật ở giữa và to, nền là phần kéo dài mờ của cơ thể/quần áo; "slightly more detail … but not realistic".

**Tiêu chí riêng (PC5):** đủ mọi chi tiết, đúng vị trí so với ô `region` trong JSON (IK2, lập bảng đối chiếu; **không sửa JSON**, lệch thì báo user) ·
cùng độ nổi (IK1) · đọc được ở **độ phóng to thật** của Focus View (IK3, công thức `INVESTIGATE_STYLE.md` §1.6) · lật ngang (`flipX`) có làm sai bên so với lời thoại không.

**Hậu kỳ:** như nhân vật (§2.3). Tên: `INV_<Món>` vật chung; `INV_<NPC_ID>_<Món>` vật riêng (ID đầy đủ trong `NpcIds.cs`; Báo và Thiên Bảo có tiền tố gần giống).
Vẽ liền thì `Frontend/WorldArt/InvestigateSpots/` có thể chỉ chứa `.gitkeep`.
Ảnh cận cảnh từng món cho Focus View thuộc **UI/FocusView** (`fe-ui`), phải khớp món trên nhân vật.

## 7.4 Công cụ

- Như §2.5. Còn thiếu: chồng ô `region` lên ảnh nhân vật, so độ nổi, xem ở phóng to thật (IK1–IK3).

---

# PHẦN 8. XUẤT VÀ GẮN VÀO UNITY

## 8.1 Hậu kỳ → PNG game

- Ảnh ChatGPT (GPT): theo `PROMPT_GUIDE.md` §6 + phần "Hậu kỳ" của thành phần (§2.3 – §7.3). Chỉ làm sau khi user đã duyệt mắt.
- Phần Claude dựng (GPT→C, ví dụ dải sàn/trần lặp): cắt ghép từ ảnh ChatGPT đã duyệt; công cụ làm khi cần (§2.5).
- Xuất thẳng vào `Game/Assets/_Project/Frontend/WorldArt/<Loại>/` (file mới, Unity tự tạo `.meta`; được làm khi Unity đang mở).
- Lưu ảnh gốc ChatGPT đã duyệt + `<Tên>.prompt.md` vào `ArtSource/WorldArt/<Loại>/` (`PROMPT_GUIDE.md` §7).

## 8.2 Import

- Sprite Single, PPU 370, Mesh FullRect, mipmap tắt, Bilinear, Compression HQ, Alpha Is Transparency.
- Pivot: nhân vật = Custom (§2.3); mô-đun Train = theo quy ước từng loại (§3.3); băng ghế (Seats) = Bottom Center tại tâm nhóm ghế (§4.3); tiền cảnh = Bottom Center tại chân đế (§5.3); cảnh ngoài = một quy ước chung cho mọi lớp (**TBD**, chốt khi đặt panorama đầu tiên); chi tiết điều tra = như nhân vật (§2.3).
- Đọc lại: rect, ppu, pivot.

## 8.3 Gắn: Characters

NPC đặt trực tiếp trong scene, không phải prefab.
1. Con `Body` của NPC → `sprite` mới, `color` trắng, `localPosition (0,0,0)`, `localScale (1,1,1)`.
2. **Không đụng** root (collider, `NpcActor` ID), `HoverOutline`, `Label`.
3. **Ghi lại giá trị greybox gốc** (sprite, color, transform của `Body`) trước khi gắn, để khôi phục được (script hoặc Unity MCP, §2.5).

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

- Camera tạm (script hoặc Unity MCP, §2.5), render 1920×1080, không đổi scene.
- Characters: chụp tại vị trí NPC. Train: chụp ở **ít nhất 3 vị trí camera** dọc toa (đầu, giữa, cuối) để kiểm ghép liền và che gameplay. Seats: chụp cùng các vị trí đó, có cả ghế trống (hover) và ghế có người ngồi. InvestigateSpots: chụp Focus View của từng NPC (mọi điểm, ô sáng bật) và NPC trong toa. Backgrounds: chụp qua cả 4 cửa sổ và ô kính cửa ở ≥ 3 vị trí camera (đầu, giữa, cuối đoàn tàu). Foreground: chụp ở ≥ 5 vị trí camera, có nhân vật đi qua/đứng cạnh/đứng sau cột và có NPC, nhãn, hover, bong bóng thoại gần cột.

---

# PHẦN 9. CHECKLIST "ASSET XONG"

## 9.0 Chung cho mọi thành phần

**Ảnh và đánh giá**
- [ ] Có template đầu vào user đã điền (`templates/`), đã chép vào `.prompt.md`.
- [ ] Gói prompt theo `PROMPT_GUIDE.md` §1 (có mục "Từ template → prompt"); ảnh đính kèm lấy từ `ArtSource/_Reference/` hoặc asset đã duyệt (không dùng kết quả thử làm "đã duyệt", DL-541).
- [ ] `EVAL_<nn>.md` cuối cùng ghi **ĐẠT** theo KT1–KT8, PC1–PC6 (`PROMPT_GUIDE.md` §4) + tiêu chí riêng bên dưới; **user đã duyệt mắt**.
- [ ] Đã soát danh mục lỗi của thành phần bằng mắt trên ảnh và ảnh chụp game; đã dò Sổ bẫy GB (`PROMPT_GUIDE.md` §8) + Sổ bẫy của file phụ.
- [ ] Không mang sẵn ánh sáng (KT8); không chữ/số/logo (KT4); không bịa chi tiết ngoài dữ liệu (PC3).

**PNG và Unity**
- [ ] Hậu kỳ theo `PROMPT_GUIDE.md` §6: nền tách sạch (KT6), kích thước = unit × 370, tên theo FRONTEND_GUIDE §3.
- [ ] Import đúng §8.2, đọc lại rect/ppu/pivot; Sorting Layer đúng.
- [ ] Không đổi xương (collider, ID, marker, anchor); thay đổi prefab/scene đã báo user trước khi lưu.
- [ ] Ảnh chụp Game view (§8.10) đặt cạnh REF; PlayMode `BaoEventScenePlayTests` pass (lần đầu có thể flaky → chạy lại).

**Lưu và bàn giao**
- [ ] Ảnh gốc đã duyệt + `<Tên>.prompt.md` ở `ArtSource/WorldArt/<Loại>/`; ảnh cắt mới dùng làm tham chiếu → `ArtSource/_Reference/` + một dòng trong `README.md`.
- [ ] Prompt đạt cho loại chưa có mẫu → thêm vào `PROMPT_EXAMPLES.md`; điều mới phát sinh → ghi vào file phụ của thành phần (DL-541).
- [ ] Nhắc user commit `.png` game + `.meta` + ảnh gốc + `.prompt.md` (+ prefab/scene nếu giữ).

## 9.1 Characters (thêm)
- [ ] Bảng thiết kế đã duyệt trước khi làm sprite; sprite góc 3/4 (PROVISIONAL, DL-541), đúng thẻ nhân vật và bên trái/phải.
- [ ] Khớp khuôn người REF (PC5, đặt cạnh `Character_REF.png`); silhouette khác NPC đã duyệt; đúng nhóm tuổi.
- [ ] Soát "Liền mạch và hợp lý" F1–F29 bằng mắt (`CHARACTER_STYLE.md` §1.6).
- [ ] Trong game: chân chạm sàn, không lệch collider, nhãn không bị che; chiều cao đúng thang đã chốt (Phần 10).

## 9.2 Train (thêm)
- [ ] Mô-đun ghép liền (KT7) và khớp bảng chia lưới 32 unit; không vẽ cảnh ngoài vào kính; lỗ cửa sổ trong suốt thật.
- [ ] Soát danh mục lỗi Train bằng mắt (`TRAIN_STYLE.md`); `Carriage.Validate()` không lỗi.
- [ ] Ảnh chụp ≥ 3 vị trí camera: không che nhân vật/nhãn/hover outline.

## 9.3 Seats (thêm)
- [ ] Băng 2 chỗ và 4 chỗ giống nhau (xin trong cùng một ảnh); không vẽ trạng thái (có người, giữ chỗ) vào sprite.
- [ ] Art ở object `SeatBand_<nhóm>`, `Body` tắt hiển thị nhưng vẫn bấm được; `HoverOutline` hiển thị đúng; đáy băng ở `y = 0`.
- [ ] Ghép nhân vật ngồi đã duyệt: đùi trên mặt ghế, chân chạm sàn (SK2); soát SE-codes bằng mắt.

## 9.4 Foreground (thêm)
- [ ] Đế đúng đường chân tiền cảnh `y = −d`; trong `FG_Group`; không collider.
- [ ] Không che NPC, nhãn, hover, bong bóng thoại ở ≥ 5 vị trí camera (FK1); click/hover xuyên qua (FK2); soát FE-codes bằng mắt.

## 9.5 Backgrounds (thêm)
- [ ] Theo `BACKGROUND_STYLE.md` §2.0 (M3); cầu/chân trời cùng độ cao qua mọi cửa sổ; không lộ ngoài lỗ, không thấy `FarWall` (BK1).
- [ ] Độ phủ đủ cho cách đặt đã chọn (BK2); độ phân giải đã báo user nếu phải phóng to (§1.3 của file phụ).
- [ ] Ảnh chụp: nền nhạt hơn toa, nhân vật đọc rõ; không bịa chi tiết ga.

## 9.6 InvestigateSpots (thêm)
- [ ] Mỗi chi tiết đối chiếu câu `info`/`thought` trong JSON; **cùng độ nổi** manh mối và không-manh-mối (IK1); món dùng chung trùng khớp ở mọi chỗ.
- [ ] Ảnh cận cảnh (M2) cùng thiết kế với món trên nhân vật đã duyệt.
- [ ] Không sửa JSON `region`, `InvestigateStage`, `FocusView`; ô sáng trùm đúng vật (IK2) hoặc lệch đã báo user; greybox con đã tắt (đã duyệt), Focus View không nhân đôi (IK3).

---
# PHẦN 10. CÒN MỞ

- **Workflow ChatGPT (DL-539, DL-540):** đã có 3 mẫu thử đạt (bảng thiết kế nhân vật, cận cảnh đồ vật, panorama; `fe-common/PROMPT_EXAMPLES.md`).
  Chưa thử: sprite từng dáng (A2), mô-đun toa/ghế/tiền cảnh, tách lớp parallax, tách nền và hậu kỳ bằng script. Đã trả lời (DL-541): góc nhìn 3/4
  (PROVISIONAL); bảng Báo chỉ là thử nghiệm; ảnh tham chiếu ở `ArtSource/_Reference/WorldArt/`; độ phân giải cảnh nền quyết khi làm thật.
  Mỗi thành phần sẽ còn phải tinh chỉnh khi làm thật: ghi điều mới vào file phụ của thành phần đó.

- **Tỉ lệ thế giới:** đã chốt DL-548 (người lớn 2.9, camera 3.45). Còn: vùng điều tra JSON (dựng cho greybox), NPC ở `BaoEvent_Test`/`BaoInvestigate_Test`, art Player (code `PlayerController` điều khiển `Body`).
- Ánh sáng và animation: chưa chốt; các chỗ gắn thẻ sẽ sửa sau (§1.5, Phần 3 của từng file phụ).
- Hover outline hiện là hình chữ nhật vàng (`HoverOutline`, WhiteSquare) → thuộc `fe-lighting-fx`.
- NPC đám đông do code tạo (`StorySystemsHost`) → cần sửa code nhỏ (FRONTEND_GUIDE §4.1).
- Train: các quyết định Q1–Q9 của Art Lead (`TRAIN_STYLE.md` Phần 3); công cụ ghép mô-đun Train và script K1–K6 còn thiếu.
- Seats: đã chốt Q1, Q2, Q10, Q11; còn mở Q3–Q9 và Q12 (`SEAT_STYLE.md` Phần 3), nhất là ghế trống/giữ chỗ nhìn thế nào, bóng hành khách nền, ghế trang trí, layout REF1 so với prefab; dáng `Sit` của nhân vật phải chốt cùng ghế; công cụ ghép ghế và script SK1–SK3 còn thiếu.
- Foreground: toàn bộ 10 đề xuất Q1–Q10 chờ Art Lead duyệt (`FOREGROUND_STYLE.md` Phần 3), nhất là đường chân tiền cảnh `y = −d` (Q1), số cột và vị trí (Q2), cách thêm vào prefab (Q10); công cụ ghép tiền cảnh và script FK1–FK3 còn thiếu.
- Backgrounds: toàn bộ 11 đề xuất Q1–Q11 chờ Art Lead duyệt (`BACKGROUND_STYLE.md` Phần 3), nhất là cấu trúc cửa sổ (Q1, chung Train), cảnh ngoài cố định hay cuộn (Q2), giờ trong ngày (Q4), sân ga (Q5, cần GDD); công cụ ghép lớp và script BK1–BK3 còn thiếu.
- InvestigateSpots: các quyết định Q1–Q11 của Art Lead (`INVESTIGATE_STYLE.md` Phần 3), nhất là sprite con hay vẽ liền (Q1), ai sửa `region` JSON (Q3), chiều cao NPC (Q9), phạm vi Ngày 1/Ngày 3 (Q4); cần đo cửa sổ Focus View; công cụ và script IK1–IK3 còn thiếu; dáng `Sit`/`Walk` của nhân vật còn TBD.
