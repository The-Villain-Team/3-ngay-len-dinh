# Investigate Background (nền sau nhân vật ở màn investigate, đồ họa B): quy tắc, quy trình, khung prompt, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md` (Phần 7), **phần 2 trong 3 phần** của thành phần Investigate (Character · **Background** · Spot): bản đồ ở `SKILL.md` §7.0.
> Trạng thái 2026-12-05 (**DL-544**):
> - **Art style nền CHỐT, bắt buộc giữ** (user). Ảnh mốc style: `ArtSource/_Reference/WorldArt/InvestigateBackground_REF.png` (Báo + nền) + `.prompt.md` (prompt v4 nguyên văn, lịch sử 4 vòng).
>   Ảnh mốc lớp nền (không nhân vật, khung Zoom 2): `InvestigateBackground_Empty_REF.png` + `.prompt.md`.
> - **Ảnh mốc chỉ dạy CÁCH VẼ** (nét, gạch, bộ màu dịu, độ chi tiết, cách làm nhân vật nổi), **không phải mẫu nội dung** (user 2026-12-05): nền của mỗi nhân vật
>   tùy **vị trí, bối cảnh, dáng** của nhân vật đó lúc người chơi investigate (ngồi ghế, đứng cạnh cửa, góc toa…), không ai mặc định có cửa sổ + ghế băng + tay nắm như ảnh mốc.
> - Mới làm thật **một** nền (Báo **đứng** ở lối đi). Khung prompt §2.3 rút từ prompt đó: **chưa thử** với nhân vật khác, dáng **ngồi**, chỗ khác (cửa toa…).
> - **Đầu vào từng nhân vật** (nhân vật + pose + nền + 3 prompt, điểm CHƯA CHỐT phải hỏi user): `ArtSource/WorldArt/Investigate/Inputs/<NPC_ID>.md` (`INDEX.md`, `_TEMPLATE.md`).
> - Đọc kèm: `INVESTIGATE_CHARACTER_STYLE.md` (nhân vật đồ họa B: luôn làm nhân vật trước), `fe-common/PROMPT_GUIDE.md` §0.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | Quyết định của user (CONFIRMED) | Đọc trước tiên |
| **Phần 1** | Quy tắc vẽ nền B: style, bộ màu, chi tiết, khung, nội dung | Mọi nền |
| **Phần 2** | Quy trình ChatGPT: ảnh ghép → cắt Zoom 2 → xóa nhân vật; **khung prompt §2.3, §2.4**; chấm §2.5 | Mọi nền |
| **Phần 3** | Chưa chốt | Trước khi làm phần mới |
| **Phụ lục** | Sổ bẫy (IB) | Dò trước khi báo xong |

---

## Nguyên tắc nền (CONFIRMED, user 2026-12-05, sau 4 vòng thử)

1. **Nền cũng là đồ họa B** (ink graphic novel), đồng bộ với nhân vật B.
2. **Nền = bối cảnh thật quanh nhân vật lúc bị điều tra** (đứng, ngồi, cạnh cửa…): **mỗi nhân vật một nền**, không ép một nền chung cho mọi người.
3. **Nền vẽ chi tiết như nhân vật** (vật liệu, cấu tạo, mối nối). Ảnh `REF.png` chỉ cho biết **có gì** trong bối cảnh, **bộ màu** và **không khí ánh sáng**; không chép hình khối đơn giản, độ chi tiết thấp của nó.
4. **Nét và gạch của nền giống nhân vật** (mức N5: cùng độ dày nét, cùng hatching/gạch chéo).
5. **Giữ bộ màu của đồ họa A** (tường chàm-tím sơn, ghế đỏ ấm, tựa kem, trời xanh mây trắng, nắng vàng ấm), **chỉ làm dịu** để không dìm nhân vật. Đổi sang bộ màu khác (vd thép xám) làm **game feel tệ**: cấm.
6. **Art style của ảnh mốc là bắt buộc giữ**: mọi nền investigate kế thừa **nguyên văn** khối RENDERING STYLE, R2, R3, R5, R8 và BACKGROUND DETAIL của prompt v4 (khung §2.3).
   Ảnh mốc **chỉ là mẫu cách vẽ**: **nội dung, chỗ đứng, bố cục** của nền đi theo bối cảnh thật của từng nhân vật (nguyên tắc 2), không chép từ ảnh mốc (user 2026-12-05).
7. **Khung:** nhân vật **ở giữa**, **toàn thân sát mép trên-dưới** (giữ giày, có thể là món điều tra); bề ngang **Zoom 2** (~4:7, mỗi bên còn khe nền ~1/5 bề ngang).
8. **Blur** nền được phép nhưng **vẽ chi tiết trước, blur sau** (hậu kỳ hoặc Unity), không nhờ ChatGPT blur.
9. **Lighting trong game sau này sẽ ảnh hưởng** cách phối màu nền: ánh sáng nướng sẵn trong ảnh giữ **nhẹ** (Phần 3, Q6).

---

# PHẦN 1. QUY TẮC VẼ NỀN ĐỒ HỌA B

## 1.1 Phong cách (thuộc tính nhìn thấy được; câu nguyên văn ở §2.3)
- Cùng style với nhân vật: viền mực **xanh chàm `#1E2250`** (không đen), **cùng độ dày nét**, **hatching + gạch chéo** như nhân vật, màu phẳng hơi nhạt dưới mực, vân giấy rất nhẹ.
- Không phải style mềm của đồ họa A, không ảnh chụp, không 3D; không halftone, không khung truyện, không chữ.

## 1.2 Bộ màu và cách làm nhân vật nổi (R3)
- **Cùng sắc độ (hue) với REF**, mỗi màu nền **giảm độ rực ~25% và sáng nhẹ hơn**, như nhìn qua một lớp không khí mỏng: nền nằm ở vùng **sáng-vừa**.
- **Tối nhất, sáng nhất, rực nhất chỉ trên nhân vật.** Không phủ lớp màu lên cả ảnh, không sương tím, không xám bạc màu.
- **Vùng sau mảng tối của nhân vật phải sáng hơn mảng đó** (vd tường chàm-tím sau quần chàm của Báo): không để hai mảng cùng giá trị nhập vào nhau (bẫy IB1).
- **Sau đầu nhân vật không có mảng chói**: đầu nằm trên nền tường, khung cửa sổ, hoặc trời xanh dịu (IB4).
- Ghế đỏ giữ đỏ ấm nhưng dịu, **không thành khối đỏ rực**. Nắng vàng từ cửa sổ dịu, rọi lên nhân vật.
- Không blur, không depth-of-field, không glow, không quầng, không rim light trong ảnh ChatGPT.

## 1.3 Chi tiết (khối `BACKGROUND DETAIL`)
- Mỗi phần toa là **vật thật có cấu tạo**: tường tấm sơn có đường nối + vít chìm; cửa sổ gioăng cao su dày, khung sâu, gờ dưới, 2–3 nét phản chiếu mờ; ghế bọc vải dệt
  (vân bằng nét gạch, không từng sợi), viền may, đệm có độ dày; tựa đầu da kem có đường chỉ viền; cột kim loại xước có vệt sáng dọc, đế tròn; tay nắm tam giác nhựa,
  dây ngắn, kẹp vào thanh vịn, thanh vịn có giá đỡ; trần tấm phẳng có đường nối (không đèn chói); sàn cao su chống trượt.
- **Ngân sách:** mọi phần đều rõ cấu tạo nhưng **không phần nào nét hơn, sáng hơn, tương phản hơn nhân vật**; phần ở xa ít nét gạch hơn một chút.
- **Không rác chi tiết:** không người khác, không túi/đồ trên ghế, không sticker, quảng cáo, rác, **không chữ/số/logo/biển/bản đồ/poster/UI**.

## 1.4 Khung và góc máy
- **Ảnh ghép tạo ở dọc 2:3 (1024 × 1536)**, nhân vật **giữa**, từ điểm cao nhất (tóc hoặc tay giơ) tới đế giày ≈ **97% chiều cao**, khe nền hai bên.
- **Khung chốt Zoom 2:** cắt ảnh ghép theo bề ngang cho nhân vật vào **đúng giữa**, mỗi bên còn khe nền ≈ 1/5 bề ngang → tỉ lệ ≈ **4:7** (ảnh mốc: 884 × 1536).
- Góc máy kiểu **cảnh phim**: máy ở lối đi cách nhân vật ~1 m, thấp hơn ngực một chút, xoay ~35° so với tường, toa chạy sâu về **phía nhân vật đang nhìn**.
  **Không cột nào đứng trước hoặc đè lên người nhân vật** (IB5); cột chỉ ở khe nền phía sau.
- Nhân vật đứng **3/4 quay về bên TRÁI người xem** như ảnh B của họ; dáng riêng theo bối cảnh (Báo: tay phải nắm tay nắm treo, tay trái thả lỏng).

## 1.5 Nội dung bối cảnh
- Chỉ vẽ **phần toa thật sự ở quanh chỗ nhân vật** lúc đó; liệt kê **từng phần** trong R4 (tên vật, vị trí, màu), không để ChatGPT tự thêm.
- **Không lấy nội dung từ ảnh mốc**: cửa sổ + ghế băng + tay nắm + cột của ảnh mốc là bối cảnh **của Báo** (đứng ở lối đi). Nhân vật khác: nội dung lấy từ vị trí, dáng, bối cảnh
  của họ (scene, vị trí NPC, thoại); ví dụ người ngồi thì ghế ở dưới/sau lưng họ, người đứng cạnh cửa thì có cánh cửa, góc máy và phần toa thấy được cũng đổi theo.
- Cảnh ngoài cửa sổ: ban ngày, trời xanh, vài mây trắng, dáng thành phố tương phản thấp, ít gạch (BASELINE theo ảnh mốc; đường hầm hay thành phố: Phần 3, BG3).

---

# PHẦN 2. QUY TRÌNH VỚI CHATGPT

## 2.1 Các bước (đã chứng minh với Báo)
1. **Điều kiện:** nhân vật đã có **ảnh B user duyệt** (`INVESTIGATE_CHARACTER_STYLE.md`). Chưa có → làm nhân vật trước.
2. **Đầu vào nền** (mục 3–4 của `ArtSource/WorldArt/Investigate/Inputs/<NPC_ID>.md`; Claude đề xuất, user duyệt): chỗ nhân vật lúc bị điều tra (nguồn: scene brief, vị trí NPC trong scene, thoại), **dáng** (đứng/ngồi, tay làm gì), danh sách **phần toa** quanh đó (R4).
   Nguồn không nói → hỏi user, không bịa.
3. **Ảnh ghép** nhân vật + nền theo khung §2.3 (ảnh 1 `REF.png`, ảnh 2 ảnh B của nhân vật). Lưu `GPT_<nn>.png`. Chấm §2.5; sửa theo `PROMPT_GUIDE.md` §0 (vòng sau kế thừa nguyên văn).
4. **Cắt Zoom 2** (Claude, hậu kỳ): cắt bề ngang cho nhân vật vào giữa, mỗi bên khe ≈ 1/5. Đo khung bao nhân vật trên ảnh (điểm xa nhất hai bên: khuỷu tay, bàn tay…).
5. **Xóa nhân vật** (sửa ảnh, §2.4) trên ảnh đã cắt → **lớp nền trống**. Chấm §2.5 (mục N).
6. **Đạt:** user duyệt mắt → lưu ảnh ghép đã cắt + nền trống + `.prompt.md` (tên, thư mục: Phần 3, Q5).

## 2.2 Ảnh đính kèm
- Ảnh ghép (§2.3): 1. `ArtSource/_Reference/REF.png` (nội dung + bộ màu + ánh sáng); 2. ảnh B đã duyệt của nhân vật (vd `InvestigateCharacter_REF.png` cho Báo).
  Với nhân vật khác Báo: cân nhắc đính thêm `InvestigateBackground_REF.png` làm **ảnh 3 chỉ để lấy cách vẽ nền** (**chưa thử**). Nếu đính, prompt phải ghi rõ:
  "Image 3 shows ONLY how to DRAW the background (lines, hatching, softened palette, detail). Do NOT copy its character, its place in the carriage, its layout, its objects or its composition." (bẫy IB6).
- Xóa nhân vật (§2.4): chỉ 1 ảnh: ảnh ghép đã cắt Zoom 2.

## 2.3 Khung prompt ảnh ghép (rút từ prompt v4 đã đạt; `<...>` = điền; phần không có `<...>` giữ **nguyên văn**)
Nguyên văn đã đạt: `ArtSource/_Reference/WorldArt/InvestigateBackground_REF.prompt.md`.
Khối BACKGROUND DETAIL dưới là **cách vẽ từng loại vật**: chỉ giữ dòng của các phần **thật sự có** trong R4 của nhân vật đó, thêm dòng cho phần mới (cửa, sàn nối toa…) cùng giọng văn.
R4, R7, COMPOSITION mô tả **bối cảnh riêng** của nhân vật, không chép bối cảnh của Báo.

```text
Attached image 1 shows the inside of the game's train carriage in the game's NORMAL art style, as the player sees it during normal play. Use image 1 for THREE things only: WHAT is in the carriage (large rounded windows, red bench seats with cream headrests, vertical poles, hanging triangle strap handles, indigo-violet walls and frames), its COLOR PALETTE (soft indigo-violet walls and frames, warm red benches, cream headrests, bright blue sky with white clouds) and its LIGHT MOOD (warm golden daylight coming through the windows). Do NOT copy its simple flat shapes, its low level of detail, its drawing style, its characters, its UI, its icons or its text: redraw every part as a real, well-built object with the detail described below.
Attached image 2 is the APPROVED "investigate" rendering of the character <NAME>, full body. It defines BOTH the drawing style of the whole new picture AND exactly how <NAME> looks.

Draw ONE illustration for an "investigate" screen in a 2D narrative game, framed like a tight vertical shot from a film: a PORTRAIT (vertical) picture that is only a little wider than <NAME> <himself/herself>, <NAME> <stands/sits> in the CENTER and is as tall as the picture allows, and narrow strips of the carriage are visible on both sides of <him/her>, seen at an angle, going away into depth, cut by the picture edges. <NAME> is <pose in one sentence>. The whole picture, background included, is drawn in EXACTLY the drawing style of image 2, and the background is drawn with the same care and level of detail as <NAME>.

RENDERING STYLE (whole picture): INK GRAPHIC NOVEL / COMIC ILLUSTRATION, copied from image 2: deep indigo #1E2250 ink outlines (NOT black), hatching and cross-hatching for shadows, mostly flat slightly desaturated color fills under the ink, a very subtle paper grain. Semi-realistic proportions and perspective. NO halftone dots, NO panel borders, NO speech bubbles, NO text.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt):
R1. <NAME> IS THE SAME PERSON<, ONLY ... MOVES>: copy <NAME> from image 2 exactly, <his/her> full body: <identity list from the character's approved B prompt: face, hair, marks with side, every clothing item with color, shoes, accessories with side>, same three-quarter view turned toward the viewer's LEFT. <The ONLY change from image 2: pose change, described limb by limb: which arm/leg, where, what the hand holds, which parts stay visible>. <He/She> must have TWO visible arms and hands. No extra accessories. <Build rule copied from the character's R8: what is NOT there>. <NAME>'s own colors are exactly those of image 2: no tint, no change.
R2. ONE STYLE: the background uses the same ink style, the same line weight and the same hatching and cross-hatching as <NAME>. It must NOT be in the soft simple style of image 1, NOT a photograph, NOT 3D.
R3. SAME PALETTE AS THE NORMAL GAME, TONED DOWN SO <NAME> STANDS OUT: the background uses the SAME hues as image 1: soft indigo-violet painted walls and window frames, warm red benches, cream headrests, bright blue sky with white clouds, warm golden window light. The walls are PAINTED panels in image 1's indigo-violet, NOT bare grey steel. Compared with image 1, every background color is about 25% less saturated and slightly lighter, as if seen through a thin veil of soft air: the background sits in a soft mid-to-light value range. The indigo-violet walls behind <NAME> are clearly LIGHTER and softer than <his/her darkest clothing item, e.g. "his Deep Indigo shorts">, so <it/they> never merge with the wall. The benches stay a warm red, softened (less saturated than image 1), never a glowing red block. The darkest ink-filled shadows, the brightest highlights and the most saturated colors of the whole picture are ONLY on <NAME>. Behind <NAME>'s head there is NO very bright area: <his/her> head is seen against the wall, a window frame, or a window whose sky is soft and slightly lighter blue. Keep image 1's warm golden daylight from the windows, gentle and soft, falling on <NAME>. NO color filter or tint over the whole picture, NO purple haze, NO grey desaturated look. Keep the baked lighting gentle (the game adds its own lighting later). NO blur, NO depth-of-field, NO glow, NO outline halo, NO rim light around <NAME>.
R4. CARRIAGE CONTENT: draw ONLY these carriage parts: <one item per part really around this spot: wall + windows, bench + headrests (empty or not), poles, rail + strap handles (which one is held), ceiling, floor, door if any; position of each>. Nothing else: no extra objects, no people, no stickers, no ads, no litter<, no doors>.
R5. WINDOW VIEW: the windows show a bright, soft daytime view in image 1's colors: blue sky with a few white clouds and low-contrast city shapes at the bottom, drawn with light ink and very little hatching, clearly lower in contrast than <NAME>'s face. No readable buildings, no signs.
R6. NO PEOPLE other than <NAME>. No text, letters, numbers, logos, signs, maps, posters or icons anywhere (no posters on the wall, no route map, no UI, nothing on the bench or the pole).
R7. CAMERA AND PERSPECTIVE: the camera stands in the aisle about one meter from <NAME>, slightly lower than <his/her> chest, turned about 35 degrees from the side wall, so the wall, the bench, the windows and the rail recede in two-point perspective toward the <LEFT> side of the picture at about <NAME>'s shoulder height (the direction <he/she> is looking). Because the picture is narrow, only parts of the carriage show around <him/her>: <list of the visible parts>; the carriage continues beyond the left and right edges. No pole stands in front of <NAME> or overlaps <his/her> body; a pole may stand only in a side strip, behind <him/her>. Everything has believable real-world size: <2–3 size anchors, e.g. the headrests reach about his hip, the strap handles hang just above his head>.
R8. LIGHT: a soft warm golden light comes from the windows (upper right of the picture) and falls on <NAME>; soft cool indigo shadows, never pure black. No lens flare, no light rays, no bloom, no glare on the glass.

BACKGROUND DETAIL (render each part as a real object at the same semi-realistic level as <NAME>; construction and material, not clutter):
- Wall: painted metal wall panels with thin seam lines between panels and a few small flush screw heads along the seams; a slightly rounded edge where the wall meets the window frames.
- Windows: thick rounded rubber gaskets around each glass pane, a deeper inner frame with a sill at the bottom edge; on the glass only two or three faint diagonal reflection strokes.
- Bench: upholstered seat and backrest in woven transit fabric, its weave suggested by fine hatching (not drawn thread by thread); piped seams along the cushion edges; the seat cushion with visible thickness and a soft front edge; a metal base panel under the seat with a shadowed gap at the floor.
- Headrests: padded cream vinyl pads with a stitched border, slightly rounded, attached to the backrest.
- Poles: brushed metal tubes with a soft vertical highlight streak and a round mounting flange where they meet the floor.
- Strap handles: firm plastic triangle grips with rounded corners hanging from short straps, each strap clipped to the rail with a small clamp; the rail held by small brackets.
- Ceiling: plain light panels with thin seams, no lamps drawn as bright spots.
- Floor: non-slip rubber flooring with a fine texture suggested by light hatching, a slightly darker edge strip along the base of the bench.
- <one line per extra part listed in R4 (e.g. a door), same wording style>
- Detail budget: every part is clearly built and believable, but no part of the background is sharper, brighter or more contrasted than <NAME>; parts farther away get slightly fewer hatching lines.

COMPOSITION: PORTRAIT 2:3 (1024 x 1536), vertical. <NAME> <stands/sits> full body in the CENTER of the picture (<his/her> body center at 50% of the picture width), from <highest point, e.g. his raised right hand> at the top to <his/her> shoe soles at the bottom, filling about 97% of the picture height, with only a very thin margin above and below. Nothing of <him/her> is cut by the picture edges. On each side of <him/her> (measured from <his/her> widest point: <left-most part> on the left, <right-most part> on the right) there is a visible strip of carriage background about one fifth to one quarter of the picture width: never so narrow that <he/she> touches the side edges, never so wide that <he/she> looks small.

Before you finish, check each point and fix the image if any fails: (a) <NAME> looks exactly like image 2 (<key identity items with sides>) with <his/her> own colors unchanged; (b) <pose check, limb by limb, both arms and hands, build rule>; (c) the background is drawn in the same ink style and with real construction detail (panel seams, gaskets, fabric weave, stitched headrests, poles), not in image 1's simple flat shapes; (d) the background clearly uses image 1's palette (indigo-violet painted walls, warm red benches, cream headrests, blue sky, golden light), only softer and less saturated, NOT grey steel and NOT a purple haze; (e) <NAME> clearly stands out: the darkest darks and strongest colors are on <NAME>, no very bright area behind <his/her> head, <darkest clothing item> darker than the wall behind <it/them>; (f) only the listed carriage parts are present, no other people<, no doors>, no pole in front of <NAME>; (g) no text, signs, posters or icons; (h) no blur, glow, halo or rim light; (i) the picture is PORTRAIT 2:3, <NAME> is centered and fills about 97% of the height, <highest point> and both shoes inside the frame, with a strip of carriage background on both sides.
Keep <NAME> identical to image 2 first (except <the pose change>); if <he/she> changes, I will ask you to redo it.
```

## 2.4 Prompt xóa nhân vật (lớp nền trống; đã đạt, nguyên văn ở `InvestigateBackground_Empty_REF.prompt.md`)
Giữ nguyên văn; chỉ đổi `(Bao)` thành tên nhân vật và **R3** theo những gì nằm sau người họ (khung cửa sổ, lưng ghế, tựa đầu bị che, tay nắm họ cầm nay treo thẳng…).
Khung các khối: R1 xóa sạch (không người, không tay trên tay nắm, không bóng, không viền) · R2 giữ y hệt mọi phần đang thấy, cùng khung · R3 vẽ bù đúng phối cảnh ·
R4 cùng style, không lộ đường nối · R5 không thêm gì · R6 không hiệu ứng · câu kiểm (a)–(e).

## 2.5 Chấm ảnh
| # | Kiểm | Cách |
|---|---|---|
| IBK1 | **Nhân vật y hệt ảnh B** | Đặt cạnh ảnh B: mặt, tóc, món, màu, bên trái/phải; đủ hai tay, hai bàn tay, giày; dáng đúng mô tả; không gân/cơ phồng nếu bảng đầu vào không có |
| IBK2 | **Đúng style nền** | Đặt cạnh `InvestigateBackground_REF.png`: cùng nét, gạch, bộ màu dịu, độ chi tiết; không khối phẳng kiểu REF. **Chỉ so cách vẽ**, không so nội dung/bố cục (nền khác ảnh mốc là đúng) |
| IBK2b | **Đúng bối cảnh riêng** | Nền khớp vị trí, dáng, bối cảnh của nhân vật này (R4); không phải bản sao chỗ đứng của Báo |
| IBK3 | **Cùng game với REF** | Đặt cạnh `REF.png`: cùng hue (chàm-tím, đỏ, kem, xanh, nắng vàng), chỉ dịu hơn; không xám, không tím phủ |
| IBK4 | **Nhân vật nổi** | Nhìn lướt 1 giây: mắt rơi vào nhân vật trước; mảng tối của nhân vật không nhập vào nền; không chói sau đầu |
| IBK5 | **Nội dung** | Chỉ các phần R4; không người khác, không chữ/biển/poster; không cột trước người; không blur/glow/quầng |
| IBK6 | **Khung** | 2:3, nhân vật giữa, ≈ 97% chiều cao, đủ điểm cao nhất và giày, có khe nền hai bên (đủ để cắt Zoom 2) |
| IBK7 | **Nền trống (§2.4)** | Không dấu vết người (thân, tay, bóng, viền); phần cũ y hệt; phần vẽ bù nối liền, đúng phối cảnh; tỉ lệ giữ Zoom 2 |

---

# PHẦN 3. CHƯA CHỐT

| # | Chủ đề | Hiện trạng | Cần chốt |
|---|---|---|---|
| BG3 | Ngoài cửa sổ: thành phố hay đường hầm? Giờ trong ngày? | Ảnh mốc: ban ngày, thành phố (BASELINE). Đoạn Bến Thành → Nhà hát chạy ngầm (`BACKGROUND_STYLE.md` Phần 3) | Theo từng ga / đoạn đường |
| BG4 | Nền và nhân vật là **hai lớp riêng**? | Quy trình §2.1 cho ra **lớp nền trống**; lớp nhân vật lấy từ đâu (ảnh B nền xám tách nền, hay cắt từ ảnh ghép) chưa thử. PROPOSED: hai lớp riêng (nhân vật còn pose/animation/juice) | Cách tách lớp nhân vật; nhân vật trong ảnh ghép và ảnh B có phải là một |
| BG7 | Ảnh Zoom 2 (~4:7, dọc) đặt thế nào trên màn hình 16:9: hai bên là gì, UI ở đâu | Chưa bàn | Khi bàn code/UI (Q3 ở `INVESTIGATE_CHARACTER_STYLE.md`) |
| BG10 | Khung §2.3 với **nhân vật khác, dáng ngồi, chỗ khác** (cửa toa…) | Chưa thử; ngồi thì "toàn thân sát mép" và khe nền có thể phải chỉnh | Thử với nhân vật thứ hai |
| BG11 | Có đính `InvestigateBackground_REF.png` làm ảnh 3 (style nền) cho nhân vật khác? | Chưa thử; rủi ro ChatGPT chép Báo/chỗ đứng của Báo | Thử với nhân vật thứ hai |
| Q5 | Tên file, thư mục, độ phân giải, mức blur | Đề xuất `<NPC_ID>_InvestigateBG.png` (+ `.prompt.md`) cạnh `<NPC_ID>_Investigate.png` (PROPOSED) | Cùng lúc với Q5 của Character |
| Q6 | Ánh sáng | Ảnh nướng sẵn nắng nhẹ; lighting trong game sẽ ảnh hưởng (user lưu ý) | `fe-lighting-fx` |

Lịch sử thử (ngoài repo): `D:\Project\3ngaylendinh\fe-experiment\work\investigate_style\` (`INDEX.md`, `bg_levels\`). Tóm tắt các vòng: `InvestigateBackground_REF.prompt.md`.

---

# PHỤ LỤC. SỔ BẪY (INVESTIGATE BACKGROUND)

Mỗi lần gặp lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn → ví dụ, ngày).

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| IB1 | Nhân vật bị dìm: cả ảnh phủ tím, quần chàm nhập vào tường | Nền vẽ đậm, tối, rực **ngang** nhân vật (mức N5 không có luật màu) | R3: nền dịu ~25%, sáng-vừa; tường sau mảng tối phải sáng hơn; tối/rực nhất chỉ trên nhân vật | Vòng 1 N5, 2026-12-05 |
| IB2 | Nền là khối phẳng đơn giản như REF | Prompt cho chép "design" của REF mà không đòi chi tiết | Ảnh 1 chỉ cho nội dung + màu + ánh sáng; khối BACKGROUND DETAIL | Vòng 1 N1/N3/N5, 2026-12-05 |
| IB3 | Bộ màu khác hẳn lúc chơi (thép xám), game feel tệ | Luật "dịu về xám-xanh trung tính" | R3 giữ **cùng hue** REF, cấm thép xám trần, cấm xám bạc màu | Vòng 2 v2a/v2b, 2026-12-05 |
| IB4 | Mảng trời xanh chói ngay sau đầu nhân vật | Cửa sổ sáng đúng chỗ đầu | R3: sau đầu không có mảng chói; trời dịu | Vòng 1 N5, 2026-12-05 |
| IB5 | Cột đứng chắn trước / ngay sát người | Không cấm vị trí cột | R7: cột chỉ ở khe nền phía sau; câu kiểm (f) | Dự phòng (v2/v3 có cột sát người) |
| IB6 | Nền nhân vật khác bị chép y bối cảnh của Báo (cửa sổ + ghế băng + tay nắm, cùng bố cục) | Ảnh mốc / khung prompt bị hiểu là mẫu nội dung | Ảnh mốc chỉ dạy cách vẽ (nguyên tắc 6, §1.5); R4/R7 viết theo bối cảnh riêng; câu tách ở §2.2 nếu đính ảnh mốc; IBK2b | Dự phòng (user lưu ý 2026-12-05) |
