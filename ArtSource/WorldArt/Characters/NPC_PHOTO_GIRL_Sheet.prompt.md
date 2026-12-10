# NPC_PHOTO_GIRL_Sheet: bảng thiết kế Quỳnh Anh (NPC_PHOTO_GIRL)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_03.png`, vòng 03, thay các bản đã duyệt trước: vòng 01 và vòng 02 ngày 2026-12-05). Dùng làm ảnh tham chiếu cho dáng đứng chụp ảnh của Quỳnh Anh. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu tóc nhuộm, kiểu túi do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_PHOTO_GIRL_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; bản vòng 01 là `GPT_01.png`, vòng 02 là `GPT_02.png`; nháp `NPC_QUYNH_ANH_INPUT.md`, `NPC_QUYNH_ANH_PROMPT_01..03.md` ở `fe-experiment\work\char_quynhanh\`).
- **Nguồn:** DL-507/514 (cô gái cho người chơi chụp ảnh). ID `NPC_PHOTO_GIRL` theo INPUT; chưa thấy trong `NpcIds.cs` (cần đối chiếu/đặt ID chính thức, tên `Quỳnh Anh` là tên thiết kế).
- **Thiết kế vòng 02 (user chọn, thay vòng 01):** tóc **dài buộc đuôi gà** một chùm giữa sau đầu bằng dây đen (vàng be; vòng 03 bỏ chân tóc đen nên **vàng từ chân đến ngọn**, không còn chân tóc đen); **sơ mi trắng ngắn tay cổ nhọn, có hàng cúc, sơ vin** thay áo thun xanh lá xám; **quần jeans xanh đậm ống thẳng** thay chân váy than; thêm **hình mèo vàng nhỏ** trên ngực TRÁI của cô (bên phải người xem ở chính diện), phía trong quai túi; giữ chữ V tay PHẢI, túi nâu đeo vai TRÁI, giày kem. Bảng màu ở INPUT (áo xanh lá xám, váy than) không còn đúng; cần cập nhật khi làm sprite.
- **Vòng 03 (2026-12-06, user chọn):** đổi toàn bộ chân tóc đen ở ngôi và đỉnh đầu sang vàng be, tóc vàng đồng nhất từ chân đến ngọn. Phần còn lại giữ nguyên. Bản này cũng mượt và ít viền hơn hai bản trước (nét vẽ mềm hơn), cần kiểm khi khớp phong cách với các sheet khác.
- **Thiết kế vòng 01 (đã thay):** nữ đầu 20, thấp hơn Khánh một chiều cao đầu của anh; tóc ngang vai rẽ lệch nhuộm vàng be phai, lộ chân tóc đen ở đường ngôi và đỉnh đầu; áo thun xanh lá xám, chân váy chữ A than, giày kem; tay PHẢI giơ chữ V thấp ngang vai, tay TRÁI giữ quai túi nâu nhỏ nắp gập đeo vai TRÁI sát sườn.
- **Lưu ý:** (1) ở góc nghiêng trái chữ V bị che (tay PHẢI quay ra xa), đúng thực tế. (2) Trong ảnh, dáng nhỏ trên khung 3:2 với nhiều khoảng trống, tỉ lệ cao so với Khánh **chưa đo bằng số**. (3) Chưa có tư thế nào khác ngoài chụp ảnh.

## Đầu vào user (INPUT)
# INPUT — Quỳnh Anh (NPC_PHOTO_GIRL)

## A. Nhân vật

Quỳnh Anh là cô gái cho người chơi chụp ảnh (DL-507/514). Thiết kế lấy dáng đứng chụp ảnh làm tư thế chính.

## B. Tỷ lệ và tư thế

Người trưởng thành đầu tuổi 20, thấp hơn anh Khánh đúng một chiều cao đầu của anh khi đứng cùng thang đo và mặt đất. Tay phải giơ chữ V thấp ngang vai, tay trái giữ nhẹ quai túi trên vai trái. Vai thả lỏng, mắt hướng về phía chụp ảnh.

## C. Tóc, mặt và trang phục

Tóc ngang vai, rẽ lệch nhẹ. Màu nhuộm vàng be dịu, hơi phai, lộ chân tóc đen dọc đường ngôi và ở đỉnh đầu. Áo thun xanh lá xám, chân váy chữ A màu than, giày kem. Mắt oval tối nhỏ theo phong cách REF.

## D. Túi xách

Một túi xách nữ nhỏ màu nâu, dáng chữ nhật ngang bo mềm, có nắp gập nhỏ và quai ngắn đeo vai trái. Thân túi nằm sát sườn trái, ngay dưới cánh tay. Tay trái giữ nhẹ quai trước vai.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Tóc vàng be, chân tóc đen | #C4AB78, #30292A |
| Da, mắt | #E9AF91, #28252D |
| Áo xanh lá xám | #83958A |
| Váy than, giày kem | #41424A, #F0E5D5 |
| Túi nâu | #956C53 |

## F. Phạm vi

Sheet ngang 3:2 chỉ có Quỳnh Anh, cùng một tư thế đứng ở ba góc toàn thân. Từ trái sang phải là ¾ hướng trái, nghiêng hướng trái và chính diện. Bảng Khánh dùng để đối chiếu chiều cao khi dựng sheet.


## Prompt vòng 01 (đã duyệt)

# NPC_QUYNH_ANH — PROMPT_01

Vòng 01 · Quỳnh Anh tóc vàng be lộ chân tóc đen, thấp hơn anh Khánh một đầu. Cô đeo túi xách nữ nhỏ và giơ tay chữ V khi chụp ảnh.

## Ảnh đính kèm theo thứ tự

1. `REF.png` — định hướng mỹ thuật của game.
2. `Character_REF.png` — tỷ lệ người trưởng thành và cách vẽ.
3. `NPC_KHANH_Sheet(1).png` — mốc so chiều cao với anh Khánh, lấy góc chính diện.
4. Sheet Bảo hoặc Quân đã duyệt — mẫu bố cục ba góc.

## Prompt

```text
Draw Quỳnh Anh (NPC_PHOTO_GIRL), a young adult Vietnamese woman posing for a photo taken by the player. She has shoulder-length faded beige-blonde hair with visible natural black roots, a sage-grey tee, a charcoal A-line skirt, cream shoes and a small brown shoulder handbag. Her right hand makes a relaxed V sign at shoulder height.

Use image 1 for overall art direction. Match image 2 in simplified adult proportions, small solid dark oval eyes, tiny hands and shoes, thin soft local-color contours and flat soft cel-shading. Use image 3 only as the height reference for Khánh, and image 4 for the three-view layout. At the same world scale and ground line, Quỳnh Anh is one Khánh-head-height shorter than Khánh, measured using his upright front view from crown to chin. Give her compact adult proportions consistent with image 2. Show only Quỳnh Anh on the output sheet.

MANDATORY RULES

R1. Draw one consistent character, one fixed pose, one outfit and one handbag in all three views. RIGHT and LEFT refer to Quỳnh Anh's own body.
R2. Keep the compact adult proportions and small shoes of the game references. Show two small solid oval eyes in front, a narrower far eye in three-quarter and one eye in profile. Simplify the face with no nose or mouth.
R3. Draw shoulder-length dyed hair, with a slight side part and softly rounded ends. Use muted, slightly faded beige blonde across the lengths. Show a narrow near-black regrowth zone following the part and contour of the crown. Integrate it into the same hair masses with a soft, slightly irregular boundary. Keep the regrowth visible in all three angles where the crown is exposed.
R4. Dress her in a plain sage-grey short-sleeve tee tucked into a charcoal A-line skirt that ends just below the knee. Use simple small cream shoes. Keep all garment silhouettes, hems and color blocks fixed.
R5. Render with flat matte fills, a few broad soft shade shapes and thin contours slightly darker than local colors. Keep the hair within a few broad masses and the clothes minimally folded.
R6. Give her a relaxed standing pose with both feet grounded. Bend her RIGHT elbow and hold the V sign close to her shoulder, with palm outward toward the camera. Her LEFT hand lightly holds the handbag strap in front of her left shoulder.
R7. Put one small brown everyday shoulder handbag on her anatomical LEFT shoulder. Give it a compact rounded rectangular body, a small flap and one short strap. The body rests close to her left side below the arm. In front view the bag is on the viewer's RIGHT. Keep the flap, strap and matte finish plain.
R8. For the V gesture, show two short separated raised fingers. Simplify the folded fingers and thumb into one compact hand mass. Use the same small palm size as the reference hands. Keep the raised hand beside her face with clear space from the cheek.
R9. AGE AND BUILD. Read as an adult in her early twenties, with short stature relative to Khánh and the same stylized adult head-to-body proportions as the reference. Express the friendly pose through the posture, gaze and hand gesture.
R10. SYNC. Rotate the same design and pose. Match the crown, eyes, shoulders, raised hand, handbag, skirt hem and soles in height. Keep all figures on one ground line at the same scale.
R11. Apply real foreshortening and occlusion. In the strict left profile the near side is her anatomical LEFT. Show the left shoulder strap and handbag on that side. Allow the far right hand and V sign to be partly obscured where they genuinely fall behind the silhouette.
R12. Check the same design across all three angles.

| Feature | Three-quarter facing viewer's left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair | Same side part and dark roots at the visible crown | Same length and exposed dark root edge | Faded beige-blonde lengths and dark roots at the part |
| Photo pose | Right V sign and left grip where exposed | Near left strap grip, far gesture only as visible | Right V on viewer's left, left strap grip on viewer's right |
| Handbag | Compact flap bag against the left side | Same short strap and bag body at the same height | One brown bag below her left arm |
| Outfit and scale | Same tee, skirt hem and cream shoes | Same skirt flare and sole height | Same adult proportions and shared baseline |

CHARACTER CARD

- Person. Quỳnh Anh, Vietnamese, early twenties. A young adult posing for the player to take her photo.
- Build and face. One Khánh-head-height shorter than Khánh at the same scale, with simplified adult proportions. Warm skin #E9AF91 and small dark oval eyes #28252D.
- Hair. Shoulder-length softened beige blonde #C4AB78, with clearly visible near-black regrowth #30292A at the crown and part. Matte and gently faded.
- Outfit. Plain sage-grey tee #83958A, charcoal A-line skirt #41424A and small cream shoes #F0E5D5.
- Handbag. Small mid-brown #956C53 shoulder handbag with a short strap and a single small flap, worn on the left shoulder. The body is roughly half her torso width in front and sits close to the side below the elbow.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 full-body character sheet on opaque flat light grey #E8E8E8. Keep three equally scaled figures with generous separation and one shared baseline.

1. Left panel. Three-quarter facing the viewer's LEFT. Show the bent right arm and V sign where visible, with the bag on the near left side.
2. Center panel. Strict LEFT profile, facing the viewer's LEFT. Show one eye, the left strap grip and the left-side bag, with natural occlusion of the far hand.
3. Right panel. Front. Show the V sign on viewer's left, the handbag on viewer's right and the same faded hair and dark part.

Use even soft light. Omit scenery, captions, text, logos, extra accessories and cast shadows. Before finishing, verify the adult scale relative to Khánh, the dark hair roots, the right-hand V sign and the left-shoulder handbag across the turnaround.
```

## Prompt vòng 02 (cuối, đã duyệt)

# NPC_QUYNH_ANH — PROMPT_02

Vòng tinh chỉnh · Tóc dài buộc đuôi gà, quần jeans xanh đậm, sơ mi trắng tay ngắn có hình mèo vàng nhỏ.

## Ảnh đính kèm

`image(20261205-074339).png` — sheet Quỳnh Anh ba góc, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Quỳnh Anh (NPC_PHOTO_GIRL) in place. Change only her hairstyle and outfit in all three views. Use the attached sheet as the source for everything else.

HAIR. Replace the loose shoulder-length bob with long hair gathered into a single ponytail tied at mid-height on the back of her head. The tail falls behind her neck and shoulders and ends around mid-back. Keep the original softly parted front bangs, muted faded beige-blonde color, visible dark natural roots at the part and crown, and simple soft cel shading. Use one plain dark hair tie. Show the ponytail most clearly in the middle profile and let the head and shoulders naturally hide parts of it in the other views. Keep the same tie height and hair length as the character turns.

OUTFIT. Replace the sage T-shirt with a plain white short-sleeved button-up shirt with a soft pointed collar and a simple front placket. Tuck it into dark indigo-blue straight-leg jeans that replace the skirt. Let the jeans end just above her existing cream shoes. Use just a few subtle denim cues such as a fly seam and pocket openings where visible, with minimal folds. Retain the original waist level, body and leg proportions, and the position of the shoes.

Add exactly one small warm-yellow cat graphic to the upper chest of the white shirt. Place it on her anatomical LEFT chest, just inside the bag strap toward the shirt placket, above the hand holding the strap. Use a simple flat silhouette with two pointed ears. Keep the same shape, size, yellow and physical placement in all views, with natural foreshortening and partial occlusion wherever appropriate. Do not move the strap or hand to display the graphic.

Preserve her face, eyes, height, proportions, pose, right-hand V sign, left-hand grip, brown shoulder bag and strap, cream shoes, style, colors outside the edited areas, plain background and three-view layout. Keep the leftmost three-quarter view, middle strict left profile and rightmost front view aligned on the same baseline. Return the complete sheet at the input dimensions.
```

## Prompt vòng 03 (cuối, đã duyệt)

# NPC_QUYNH_ANH — PROMPT_03

Vòng 03 · Đổi chân tóc đen sang vàng be để tóc vàng từ chân đến ngọn.

## Ảnh đính kèm

`NPC_PHOTO_GIRL_Sheet.png` — sheet Quỳnh Anh bạn vừa gửi, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Quỳnh Anh in place. Make exactly one color correction in all three views: recolor every dark brown or black patch of hair at the roots, part and crown to match the existing muted beige-blonde lengths. The hair should read as blonde from root to tip in the three-quarter, profile and front views.

Sample the blonde tones already present in the bangs and ponytail. Replace the dark root patches with that same blonde palette, using slightly deeper golden-beige for the existing shadows at the part. Blend the former root boundary into the surrounding hair. Keep the original fine strand lines, silhouette, hairline, part and shading style. Leave the already-blonde lengths, ponytail shape and dark hair tie exactly as shown.

Limit the edit to the dark hair regions and their immediate transitions. Preserve the face, poses, brown shoulder bag, white short-sleeved shirt with its small yellow cat graphic, dark blue jeans, cream shoes, character proportions, background and layout. Return the full three-view sheet at the original dimensions.
```

