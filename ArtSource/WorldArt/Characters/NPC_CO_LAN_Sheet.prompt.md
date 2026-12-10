# NPC_CO_LAN_Sheet: bảng thiết kế Cô Lan / "bà Lan" (NPC_CO_LAN)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 01, duyệt ngay lần đầu). Dùng làm ảnh tham chiếu cho dáng đứng xách túi trái cây của Cô Lan. Chưa làm sprite từng dáng. PROPOSED (mã màu, hình ba loại quả, kiểu búi tóc do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CO_LAN_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md` ở `fe-experiment\work\char_balan\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Cô Lan), thoại D2. ID `NPC_CO_LAN` theo `NpcIds.cs`/INPUT; user gọi là "bà Lan", thư mục nháp `char_balan`.
- **Thiết kế duyệt:** nữ ~65–72, gầy nhỏ, hơi chúi đầu, tóc bạc búi thấp sau gáy mái lệch, áo bà ba xanh bạc hà dài tay hàng cúc trước, quần nâu sẫm, dép quai hậu nâu nhạt; tay PHẢI xách túi ni lông trong có xoài vàng, cam, ổi xanh; tay TRÁI buông.
- **Lưu ý:** tên hiển thị (Cô hay Bà Lan) cần user chốt; hồ sơ cũ gọi Cô Lan.

## Đầu vào user (INPUT)
# INPUT — Cô Lan (NPC_CO_LAN)

## A. Nhân vật

Cô Lan là hành khách lớn tuổi xin ghế ở Ngày 2. Cô đi thăm cháu ngoại và mang theo một túi trái cây, trong đó có xoài vì cháu thích ăn. Cô hiền hậu, gần gũi và chân hơi run khi đứng trên tàu.

## B. Vóc dáng và tư thế

Khoảng 65–72 tuổi. Dáng gầy nhỏ, thấp hơn cô gái REF khoảng ba phần tư đầu ở cùng tỷ lệ. Vai xuôi, lưng hơi cong, đầu hơi chúi và gối chùng nhẹ. Hai chân đứng vững. Vai phải chùng nhẹ do sức nặng của túi. Tay trái buông tự nhiên.

## C. Khuôn mặt, tóc và trang phục

Mắt oval nhỏ, hiền, khuôn mặt tối giản theo REF. Tóc bạc trắng búi tròn thấp sau gáy, mái mỏng chải lệch, tai lộ. Áo bà ba xanh bạc hà dài tay, cổ tròn, hàng cúc trước đơn giản. Quần dài nâu sẫm và dép quai hậu nâu nhạt.

## D. Đạo cụ

Tay phải xách một túi ni lông trong có quai, buông ngang đùi. Bên trong là trái cây nhiều loại. Chọn ba quả dễ phân biệt ở kích thước sheet: một quả xoài vàng thuôn nhẹ, một quả cam tròn và một quả ổi xanh nhạt. Giữ các quả nằm trong túi, không nhãn và không chữ.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt | #C79376, #29252D |
| Tóc bạc, mảng tóc xám | #E6E3DD, #B9B7B5 |
| Áo bà ba xanh bạc hà | #A1C6B4 |
| Quần nâu sẫm, dép nâu nhạt | #58443D, #AF8E70 |
| Xoài vàng, cam, ổi xanh | #E8BC5D, #D98C54, #A9BA77 |
| Mép túi và nếp ni lông | #BCC5C2, #E6ECE8 |

## F. Phạm vi

Sheet ba góc toàn thân của một tư thế đứng. Dùng nét viền mảnh, bóng phẳng, tay mitten và giày dép nhỏ theo REF. Không thêm gậy, kính, nếp nhăn mặt, chữ, logo hoặc đạo cụ khác.


## Prompt vòng 01 (đã duyệt)

# NPC_CO_LAN — PROMPT_01

Vòng 01 · Cô Lan, 65–72 tuổi, tóc bạc búi thấp, mặc áo bà ba xanh bạc hà và xách túi trái cây có xoài bằng tay phải.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Cô Lan (NPC_CO_LAN), a woman aged 65–72 going to visit her grandchild with a small bag of mixed fruit. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small dark oval eyes, tiny mitten hands, small footwear, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Cô Lan her own petite elderly build, silver low bun, mint áo bà ba and one-handed fruit carry.

Cô Lan is a kind, ordinary passenger asking for a seat. She looks gentle and a little tired from standing, with relaxed shoulders and slightly soft knees. She is bringing different kinds of fruit, including a mango because her grandchild likes mangoes.

MANDATORY RULES

R1. Draw one character and only the listed clothes and one mixed-fruit bag. Keep the same anatomical sides and colors in all views.
R2. Use small solid dark oval eyes with soft contours. Place both on one line in front, slightly narrow the far eye when turning, and show one in profile. Convey warmth through the eyes and posture. No eyebrows, lashes, eye whites, nose, mouth, wrinkles or expression marks.
R3. Draw silver-white hair gathered into one small round bun low at the nape. Use a short, thin side-swept fringe and keep both ears exposed wherever visible. The bun stays anchored behind the neck. Use a few broad flat shapes and no individual strands.
R4. HER RIGHT hand alone holds the bag by its gathered handles. In front view the bag is on the viewer's LEFT. Her LEFT hand hangs freely. Keep the handles connected to the bag and the bag suspended clear of the floor alongside the right thigh.
R5. Use smooth flat fills with a few soft shadow shapes. Suggest clear plastic with a thin muted outline, two broad pale folds and restrained translucency. Keep the fruit silhouettes readable without glossy reflections, gradients or photographic texture.
R6. Use one fixed standing pose. Let the back curve slightly, knees soften a little and both feet stay grounded. Drop her right shoulder slightly under the bag's weight. Keep her right arm low and slightly clear of the thigh so part of the bag can read naturally in the three-quarter view.
R7. Show exactly one yellow mango, one round orange and one light-green guava inside the bag. Draw simple overlapping shapes. Keep all three in the same arrangement as the bag turns. No extra fruit, labels, lettering, logos or additional props.
R8. Keep both hands small and mitten-shaped. Show the right grip wrapped around the handles wherever exposed. Let the empty left hand hang loosely. Respect overlap and omit any part of a hand hidden from the chosen angle.
R9. AGE AND BUILD. Draw a slim, small-framed woman aged 65–72, with gently rounded shoulders and a slight forward head inclination. At the same world scale, her crown is roughly three quarters of the REF girl's head height lower than the standing girl's crown. Retain adult head scale and mature proportions. Use the silver bun and posture as the main age cues.
R10. SYNC. Rotate one figure in place. Match the crown, bun height, eye line, shoulder drop, collar, hands, bag high and low points, trouser hems and footwear positions wherever visible. All views share one scale and ground line.
R11. The right bag is on the far side in the left-facing views. Show it and its contents only where physically visible. In strict left profile, leave the right grip and bag hidden wherever the figure blocks them. Keep the bun and clothing tied to the same pose and turn.
R12. Check this feature mapping before finishing.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Eyes and bun | Same fringe, near ear, two eye ovals and low bun where exposed | One eye, near ear and round bun behind the nape | Both eyes and ears, same fringe, bun visible only if it truly projects |
| Build and stance | Petite frame, sloped shoulders, soft knees and slight forward inclination | Read the gentle upper-back curve and low bun in silhouette | Same planted feet and slightly lower right shoulder |
| Áo bà ba | Round neckline, simple front closure and turned side slit | Sleeve, side slit and eased straight hem | Long sleeves, centered short button row and same plain mint fill |
| Fruit bag | On far right side, handle and fruit only where exposed | Bag or edge only if physically visible | Bag at viewer's left. The mango, orange and guava read through the clear plastic |
| Trousers and sandals | Same brown trousers and low rounded sandals following the turn | Near sandal shows the ankle strap where visible | Both small sandals point forward under the same trouser hems |

CHARACTER CARD

- Face. Warm skin #C79376, a softly narrow face, simple jaw and small solid Ink #29252D eye ovals. Keep the expression gentle and the facial rendering as simple as image 2.
- Hair. Silver White #E6E3DD with one broad muted Ash Grey #B9B7B5 shade. A small low round bun at the nape and a thin softly swept fringe. Leave the ears uncovered.
- Áo bà ba. A plain long-sleeved Vietnamese áo bà ba in Mint #A1C6B4, with a small round neckline, short row of low-contrast front buttons and discreet side slits near its hip-length hem. Keep the fit easy and the construction simple.
- Trousers and sandals. Straight dark brown #58443D trousers. Small light-brown #AF8E70 heel-strap sandals with a simple toe strap and low soles. Any visible foot shape stays simplified and rounded.
- Mixed-fruit bag. One clear, unprinted plastic bag with two loops gathered in the right mitten grip. Use thin muted edges #BCC5C2 and up to two pale fold shapes #E6ECE8. Inside, nestle one golden mango #E8BC5D with a slightly tapered oval silhouette, one smaller round orange #D98C54, and one light-green guava #A9BA77 with a softly rounded silhouette. Keep the mango visible from the front and all fruit entirely within the bag. No stickers, leaves or realistic fruit textures.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 sheet on an opaque flat light-grey #E8E8E8 background, with three full-body views at the same scale and ample spacing. Align the soles on one baseline.

1. Three-quarter facing viewer's LEFT. Show the near left side and the front. Reveal the far-side fruit bag only where it clears the body.
2. Strict LEFT profile facing viewer's LEFT. Show the low bun and slight curve of the back. Let the near leg and torso occlude the far-side bag and grip where appropriate.
3. Front facing the viewer. Show the bag on the viewer's LEFT. Keep the three kinds of fruit clearly readable and the left hand free on the viewer's RIGHT.

Use even soft light. No scenery, labels, UI, floor markings or cast shadows. Before finishing, check that all views depict the same petite older woman, the right hand holds the same single bag, and the visible contents include three distinct kinds of fruit with a clearly recognizable mango.
```
