# NPC_GIA_HUY_Sheet: bảng thiết kế Gia Huy (NPC_GIA_HUY)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_08.png`, vòng 08, thay các bản đã duyệt trước: vòng 03 ngày 2026-12-04 và vòng 07 cùng ngày). Dùng làm ảnh tham chiếu cho dáng đứng của Gia Huy. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu tóc xoăn, mẫu rồng do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_GIA_HUY_Sheet.png` (bản `GPT_08.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..03.md`, `NPC_GIA_HUY_PROMPT_04..07.md` ở `fe-experiment\work\char_giahuy\`). Bản vòng 03 (rồng kín cẳng tay) vẫn còn là `GPT_03.png` và bản vòng 07 là `GPT_07.png` trong thư mục nháp.
- **Nguồn:** `CHARACTERDOCS.docx` (Gia Huy), thoại D3. ID `NPC_GIA_HUY`. Tuyến móc túi; Huy nói đau tay phải nhưng tay quấn gạc là tay TRÁI. Hình xăm rồng nối Huy với Thiên Bảo.
- **Thiết kế duyệt:** nam ~25–30, thon, tóc đen xoăn bồng, áo thun đen than ngắn tay, jean xanh đen, sneaker đen đế ngà; băng gạc ngà ở cẳng tay TRÁI (bên phải người xem ở chính diện); cẳng tay PHẢI để trơn; **hình xăm chỉ lộ hai mẩu rất nhỏ**: một mẩu rồng ngay dưới gấu tay áo PHẢI (bên trái người xem ở chính diện, ẩn ở góc nghiêng) và một vệt cong xanh xám nhỏ ở **giữa cổ trước**, chân vệt khuất sau cổ áo.
- **Lệch so với INPUT/bản duyệt trước (quyết định của user vòng 04–07):** hình xăm rồng kín cẳng tay (vòng 02–03) đã bị **bỏ khỏi cẳng tay**; Huy trông như cố giấu hình xăm. Hai mẩu nhỏ chỉ còn là manh mối khi nhìn kỹ.
- **Vòng 08 (2026-12-05):** user duyệt `GPT_08.png`. Không có file prompt vòng 08 trong thư mục nháp (chưa rõ cách tạo). So với vòng 07, vệt hình xăm ở **giữa cổ trước** trông rõ và nhiều nét hơn (cuộn cong dạng chữ S/xoắn), mẩu dưới tay áo PHẢI giữ nguyên. Phần còn lại giữ nguyên.
- **Cần đồng bộ (quan trọng):** mẫu rồng kín tay vẫn được ghi là **dùng chung cho Thiên Bảo** và `NPC_THIEN_BAO_Sheet` hiện vẫn vẽ rồng kín cẳng tay TRÁI. Hai nhân vật giờ không còn khớp về cách để lộ hình xăm: cần user quyết Thiên Bảo giữ rồng lộ rõ (Huy chỉ lộ mẩu) hay đổi theo. Cũng cần đồng bộ Investigate/dữ liệu (còn mô tả hình xăm ở cẳng tay phải).
- **Nhỏ:** hai mẩu hình xăm rất nhỏ ở cỡ sheet (mẩu dưới tay áo gần như chỉ là một vệt tối). Cần ảnh cận cảnh riêng cho màn điều tra.

## Đầu vào user (INPUT vòng 01)
# INPUT — Gia Huy (NPC_GIA_HUY)

## A. Nhân vật

Gia Huy, khoảng 25–30 tuổi, là hành khách xin ghế ở Ngày 3 và thuộc tuyến móc túi. Huy nói đau tay phải nhưng tay quấn gạc là tay trái. Hình xăm trên cẳng tay phải là manh mối nối Huy với Thiên Bảo.

## B. Vóc dáng và tư thế

Dáng thon, vai vừa, cao hơn cô gái REF khoảng một phần tư đầu ở cùng tỷ lệ. Hai chân đứng vững, gối hơi chùng, hai tay thả và hơi tách thân để đọc rõ hai cẳng tay. Mắt oval nhỏ liếc nhẹ sang cùng một phía, tạo vẻ cảnh giác vừa phải. Tổng thể vẫn giống một hành khách bình thường.

## C. Tóc và trang phục

Tóc đen xoăn ngắn, hơi bồng, gom thành vài mảng cong lớn, tai lộ. Áo thun ngắn tay đen than để lộ cẳng tay. Quần jean xanh đen và sneaker đen đế trắng ngà hơi cũ.

## D. Hai manh mối

- **Tay trái của Huy:** băng gạc ngà quấn từ cổ tay đến gần khuỷu. Bàn tay giữ nguyên, gạc không có máu. Ở góc chính diện, băng nằm bên phải người xem.
- **Cẳng tay phải của Huy:** một hình xăm xanh đen gồm một vòng tròn nhỏ và đúng ba vạch xiên song song cắt qua vòng. Ở góc chính diện, hình xăm nằm bên trái người xem. Giữ nguyên thiết kế này khi làm Thiên Bảo.

## E. Bảng màu

| Chi tiết | Màu |
| --- | --- |
| Da, mắt, tóc | #C48B70, #29252D, #302B31 |
| Áo đen than, jean xanh đen | #38363D, #353E50 |
| Sneaker đen, đế trắng ngà | #2E2D33, #E2DCCE |
| Gạc ngà, hình xăm xanh đen | #E6DCC8, #303E4D |

## F. Phạm vi

Sheet ba góc toàn thân của cùng một tư thế. Nét viền mềm, mảng màu phẳng, mắt oval nhỏ và tay mitten theo REF. Không thêm áo khoác, túi, ví, trang sức, chữ, logo hoặc phụ kiện ngoài mô tả.


## Prompt vòng 01

# NPC_GIA_HUY — PROMPT_01

Vòng 01 · Gia Huy, 25–30 tuổi. Tóc xoăn ngắn, áo thun đen than, gạc tay trái và hình xăm cẳng tay phải.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Gia Huy (NPC_GIA_HUY), a man aged 25–30. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small solid dark oval eyes, tiny mitten hands, small shoes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Gia Huy his own lean build, short rounded curls, plain dark clothes and two subtle forearm clues.

He appears to be an ordinary passenger asking for a seat. Let his small sidelong gaze suggest quiet alertness. The story clue is the mismatch between his claim of right-arm pain and the dressing actually on his left forearm. The second clue is the tattoo on his right forearm, which will match Thiên Bảo's exactly.

MANDATORY RULES

R1. Draw only Gia Huy and the items in the character card. Keep the same anatomical sides, pose, proportions and palette throughout.
R2. Draw small solid dark ovals for eyes. Use a slight shared glance toward HIS LEFT in the front view and project the same gaze naturally as he turns. Narrow the far eye slightly in three-quarter view. Show one eye in profile. No eyebrows, lashes, sclera, pupils, nose, mouth or expression marks.
R3. Draw short dark curls as a compact rounded mass with a few soft scallops and one broad muted shade shape. Keep ears visible and hair clear of the eyes. Avoid a spiky silhouette or individually drawn strands.
R4. The ivory gauze wraps only HIS LEFT forearm, from the wrist to just below the elbow. The tattoo sits only on the front-facing surface of HIS RIGHT mid-forearm. Front-view mapping is mandatory: tattoo on viewer's LEFT, gauze on viewer's RIGHT.
R5. Use even flat fills, a few broad cel-shading shapes and thin softly colored contours. No photographic texture, heavy wrinkles, gradients or strong highlights.
R6. Use one standing pose, feet rooted, knees slightly relaxed, shoulders easy and both arms hanging with a small gap from the torso. Angle the right forearm slightly forward within this pose so the tattoo is readable in the front and wherever genuinely visible in three-quarter view.
R7. Draw one uncluttered tattoo: one thin circle crossed by exactly three evenly spaced parallel diagonal strokes. Run each stroke lower-left to upper-right when the forearm is viewed squarely. Keep the circle about half the forearm's width. Give the tattoo one flat dark blue-black ink color. No lettering, symbols beyond the specified motif or tattoos elsewhere.
R8. Keep the hands small and mitten-shaped, with thumbs readable where exposed. Both hands stay empty. Keep gauze off the hand and tattoo off the wrist.
R9. AGE AND BUILD. Draw a lean young adult aged 25–30, about one quarter of a reference head taller than the standing girl at the same scale, with medium shoulders and lightly relaxed posture. Keep his expression understated and his silhouette approachable.
R10. SYNC. Rotate one person as a whole. Match crown, eyes, shoulders, sleeve hems, dressing edges, tattoo location, wrists, trouser hems and shoe soles across views. Use one scale and baseline.
R11. Respect physical occlusion. Show the far-side right tattoo only when the right forearm surface is visible. Do not shift it onto the near arm or rotate it independently to show it in left profile. Keep the slope and spacing of the three strokes as the skin turns.
R12. Check the mapping below.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Face and hair | Same short rounded curls, two eyes where visible | Same curl silhouette, one near eye | Both small eyes share the same slight sidelong gaze |
| Left dressing | Near forearm wrapped from wrist to below elbow | Same near forearm wrap and clean edges | Ivory wrap on viewer's right |
| Right tattoo | Same circle and three diagonal strokes wherever the far forearm exposes them | Hidden when the body hides the right forearm | Motif clearly readable on viewer's left |
| Outfit and pose | Dark tee and blue-black jeans, hands at rest | Same sleeve and hem lengths, near shoe points left | Both empty hands, same dark clothes and simple off-white soles |

CHARACTER CARD

- Face and hair. Warm skin #C48B70, small solid Ink #29252D eye ovals and short soft black-brown #302B31 curls. Modest volume at the crown, compact sides and a few clear curved locks.
- Shirt. Plain charcoal #38363D short-sleeved crew-neck T-shirt. Keep sleeves above the elbows and the hem relaxed and straight. No print, patch or pocket.
- Trousers and shoes. Straight dark blue-black jeans #353E50 and simple black sneakers #2E2D33 with muted, slightly worn off-white soles #E2DCCE. Keep footwear small in the reference style.
- Left gauze. Clean ivory #E6DCC8 wrap from wrist to just below the elbow, with two or three shallow overlapping bands. Fit it closely around the left forearm, leaving the hand bare. No blood, open injury or dangling strip.
- Right tattoo. Place one #303E4D flat ink motif on the front-facing right mid-forearm. Use one clean circle and three parallel slash strokes at the same angle and thickness, crossing through the circle and ending just beyond its outline. Give all three strokes enough spacing to count at normal display size. This is the exact motif to reuse for Thiên Bảo.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 sheet on an opaque plain light-grey #E8E8E8 background. Use three full-body views at equal scale with clear margins and one shared baseline.

1. Three-quarter facing viewer's LEFT. Show the near left dressing and any visible part of the right forearm and tattoo.
2. Strict LEFT profile facing viewer's LEFT. Show the near left dressing and the hair silhouette. Let the far arm and tattoo stay hidden if occluded.
3. Front facing viewer. Show the tattoo on viewer's LEFT and the gauze on viewer's RIGHT. Make both clues readable while keeping the natural arm position.

Use even soft light. No scenery, captions, arrows, UI or cast shadows. Before finishing, verify the anatomical sides, exactly three parallel strokes through one circle, bare mitten hands and consistent proportions across the sheet.
```


## Prompt vòng 02

# NPC_GIA_HUY — PROMPT_02

Vòng 02 · Thay hình xăm nhỏ bằng hình xăm rồng kín tay phải. Mẫu rồng và cách bố trí dưới đây dùng chung cho Gia Huy và Thiên Bảo.

## Ảnh đính kèm theo thứ tự

1. `image(20261204-150128).png` — sheet Gia Huy vòng 01 và ảnh duy nhất cần chỉnh.
2. `image(20261204-150216).png` — ảnh tham chiếu cho hình xăm rồng kín tay, dùng để lấy cảm giác phủ kín và bố cục cuộn quanh tay.

```text
Edit image 1 in place. Make exactly one design change: replace the small circle-and-three-slashes tattoo with a full-sleeve dragon tattoo on Gia Huy's anatomical RIGHT arm. Use image 1 as the source of truth for everything else. Use image 2 only for the dense dragon sleeve look, the way the design wraps around the arm, and the muted warm accents. Draw the original simplified motif below. The reference photo's arm, clothing and tattoo placement are not the source of truth for the character.

SHARED TATTOO DESIGN FOR GIA HUY AND THIÊN BẢO

- Coverage. The tattoo sleeve runs from the upper arm to just above the wrist, wrapping around the right arm. In this sheet it enters the exposed skin just below the short-sleeve hem and ends cleanly above the wrist. Keep the existing shirt and sleeve exactly in place, with a narrow bare-skin gap before the hand. Remove the old circle-and-slashes symbol completely.
- Main motif. One winding dragon. Put its horned head on the front-facing middle of the right forearm, halfway between elbow and wrist. The head points down toward the wrist. In front view its snout angles slightly toward the outer edge of the arm, away from the torso. Give it two swept-back horns, an angular snout and a single readable small eye on its visible side. Keep the head unmistakable even if an upper sleeve hides the rest of the tattoo on another character.
- Body. One broad S-shaped body curls upward from behind the head, wraps once around the elbow area and continues toward the upper arm beneath the T-shirt. Use three broad scalloped scale groups along the visible curve. Fill the remaining visible sleeve area with two broad curved cloud shapes, one near the elbow and one near the wrist. Leave narrow negative-space gaps so the dragon remains readable.
- Palette. Use flat deep blue-black #303E4D as the main ink and muted slate #596575 for interior shapes. Use muted brick red #B06354 on the small open mouth shape and on one accent in the wrist-side cloud only. Render with the same simplified cel shading and soft edges as image 1. Avoid tiny scales, dense hatching, photo detail, shine, lettering and additional symbols. The original photo is a style cue only.

Repeat the same layout across the sheet. In the rightmost front view, the tattooed RIGHT arm is on the viewer's LEFT and the bandaged LEFT arm is on the viewer's RIGHT. In the leftmost three-quarter view, show the same tattoo only on the naturally visible portion of the far right arm, foreshortened with the skin. In the middle left-profile view, keep the visible near left arm bandaged. Leave the tattoo hidden wherever the body hides his right arm. Never mirror, duplicate or move the tattoo to another arm to improve visibility.

Keep the existing curls, face, skin outside the ink, body proportions, T-shirt and sleeve hems, jeans, shoes, left-arm dressing, hand shapes, poses, shading, background, spacing and framing. Limit the edit to the visible skin of the right arm where the new ink goes. Return the full three-view sheet at the original size.

Before finishing, verify that the right arm reads as a coherent dragon sleeve, that the same mid-forearm dragon head is identifiable wherever visible, and that everything outside the right-arm tattoo matches image 1.
```

Khi làm Thiên Bảo, dùng ảnh Gia Huy đã duyệt làm tham chiếu cho riêng hình xăm. Giữ lại đầu rồng, chiều rồng quay, đường thân chữ S, hai mảng mây và các điểm đỏ ở cùng vị trí tương đối trên cánh tay. Chỉ thể hiện phần xăm lộ ra theo tay áo và góc nhìn của Thiên Bảo.


## Prompt vòng 03

# NPC_GIA_HUY — PROMPT_03

Vòng 03 · Chỉnh cách thể hiện mực xăm trên tay phải để hình rồng đọc rõ là hình xăm trực tiếp trên da.

**Ảnh đính kèm.** `image(20261204-150932).png` — sheet vòng 02 và ảnh duy nhất cần chỉnh.

```text
Edit the attached three-view character sheet in place. Make exactly one local change: make the existing dragon tattoo on Gia Huy's anatomical RIGHT arm read as ink embedded in bare skin. The input is the source of truth for the approved dragon motif and all other character details.

Keep the same dragon head, horns, body, scale groups, clouds and muted red accents in their current positions and orientation. Preserve the approved overall coverage from below the T-shirt sleeve toward the wrist. Change only how the edges, surrounding ink and skin read together.

- Remove the continuous dark background that forms a sleeve-shaped tube around the motifs. Open a few narrow gaps of original bare skin between the existing dragon, clouds and scale groups, especially near the sides of the forearm and at the wrist. Match the warm skin hue and shading of the adjacent bare hand and arm.
- Remove the straight dark cuff line at the lower end of the tattoo. Let the existing ink shapes end individually at slightly different heights above the wrist, with small irregular skin gaps between the tapered ends. Preserve the existing wrist outline and the small area of bare skin before the hand.
- Keep the ink visually flat against the arm. Let the arm's existing light and shadow carry continuously through skin and tattoo. Keep the existing blue-black, slate and muted red motif colors, with subdued ink contrast at the outer edges. Use clean cel-shaded shapes and no texture. Omit seams, cuff edges, fabric folds, raised borders, drop shadows or any thickness around the tattoo.

In the leftmost three-quarter and rightmost front views, apply this to the same right-arm tattoo in its existing placement and perspective. In the middle left-profile view, preserve the existing occlusion. The near left arm and its ivory gauze remain exactly as supplied. Never move or duplicate the tattoo to expose it.

Confine changes to the existing right-arm tattoo footprint and its immediate skin boundaries. Preserve the arm and hand silhouette, shirt and sleeve hem, hair, face, body proportions, pose, jeans, shoes, other colors, lighting, background, spacing and framing. Return the complete three-view sheet at the original 1536 × 1024 size.

Before finishing, check the sheet at normal display size. The approved dragon should still be recognizable as the same shared design for Thiên Bảo, with warm bare skin readable between ink shapes and no continuous cuff at the wrist.
```


## Prompt vòng 04

# NPC_GIA_HUY — PROMPT_04

Vòng tinh chỉnh · Tay áo phải che gần hết hình xăm rồng. Chỉ chừa một mẩu có thể nhận ra khi nhìn kỹ.

## Ảnh đính kèm

`image(20261205-025909).png` — sheet Gia Huy ba góc, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Gia Huy in place. Make one localized wardrobe change so it looks like he is deliberately keeping his dragon tattoo out of sight. The reference sheet controls his identity, pose, clothing palette and original tattoo artwork.

Extend the existing charcoal T-shirt sleeve on his anatomical RIGHT arm down to the lower forearm. Match the shirt's matte fabric, muted color, outline and simple cel shading. Let the sleeve hang naturally close to the arm with a plain cuff edge. Give the ending a slight natural angle so only a small outer fragment of the existing dragon near the wrist peeks out. The sleeve covers the cloud motifs, horns and most of the dragon. Set the cuff just high enough over the outward-facing part of the arm to reveal the original dragon eye and a short adjacent snout line where visible. Keep that fragment subtle at first glance and recognizable up close.

Keep the original tattoo at its existing position, scale, orientation and ink colors. Treat the sleeve as an opaque layer over the original ink. Do not shrink the tattoo into a new motif, copy it to a new spot, or make the visible fragment wrap around the wrist like a band. Let the exposed original skin show around the fragment.

In the leftmost three-quarter and rightmost front views, cover the same physical section of the right arm and show the same fragment according to perspective. In the middle left profile, the tattooed right arm is on the far side. Keep it naturally occluded and preserve the visible left arm and its bandage. Keep the existing left sleeve ending visibly above the bandage as in the source.

Limit the edit to the fabric covering the right arm and its immediate edges. Preserve his face, eyes, hair, hands, pose, the left-arm bandage, shirt body, trousers, shoes, proportions, background and layout. Return the full sheet at the original 1536 × 1024 size. Before finishing, check that the tattoo reads as an incidental clue peeking out from under the cuff and that the entire dragon head is never exposed.
```


## Prompt vòng 05

# NPC_GIA_HUY — PROMPT_05

Vòng 05 · Giữ áo ngắn tay như bản gốc và chỉ cho một mẩu hình xăm rồng ló ngay dưới gấu tay áo phải.

## Ảnh đính kèm

`image(20261205-030726).png` — sheet Gia Huy áo ngắn tay do bạn vừa gửi, với hình xăm rồng còn lộ trên tay phải. Đây là ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached original short-sleeved three-view character sheet of Gia Huy in place. Preserve both short sleeves exactly as drawn, including their length, hem shape, seam placement and color. Make exactly one change: move the visible tattoo clue from the forearm to the short right sleeve opening, with most of the original dragon artwork implied to continue up the arm beneath the shirt.

Remove the exposed tattoo from his anatomical RIGHT arm and restore the uncovered skin, matching its original tone, contour and soft shading. Then show only one small cropped fragment of the same dragon design on the outer upper arm immediately below the original short sleeve hem. Its top edge must touch the hem and appear naturally cut off by the shirt fabric. Use one recognizable detail from the original artwork, such as the small dragon eye with a short adjoining snout curve. Keep the existing muted ink colors. Confine the fragment to a small patch no deeper than about one fifth of the upper arm's width at the cuff. Keep the entire remaining arm down to the wrist bare. No full head, ring of ink, added bandage, longer sleeve, or mark on top of the fabric.

Show the same physical fragment in the leftmost three-quarter view and the rightmost front view, following the arm's perspective. In the center left profile, leave the tattoo hidden behind the body as in the input. Preserve the left-arm bandage, both short sleeves, face, hair, pose, clothing, background, and layout. Return the complete sheet at the original 1536 × 1024 dimensions.
```


## Prompt vòng 06

# NPC_GIA_HUY — PROMPT_06

Vòng 06 · Thêm một mẩu hình xăm nhỏ ló sát cổ áo, giữ nguyên mẩu hình xăm dưới tay áo phải.

## Ảnh đính kèm

`image(20261205-031226).png` — sheet Gia Huy vòng 05, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Gia Huy in place. Make exactly one local addition: show a tiny tattoo fragment on the bare skin at the lower left side of his neck, just above the existing crew-neck collar.

Place one short tapered curl of muted blue-grey ink slightly toward his anatomical LEFT shoulder, away from the center of his throat. In the front view, this is on the viewer's RIGHT. Match the ink colors and curved linework of the existing dragon tattoo as a small echo of its motif. Let the lower end meet the collar edge and disappear beneath the shirt so it reads as only a sliver of a larger tattoo. Keep the fragment within the lowest quarter of the visible neck height. Leave most of the neck bare. No complete symbol, lettering, wraparound band, or ink on the fabric.

Place the fragment in the same anatomical spot across the three views. Foreshorten it to follow the shape of the neck and let the collar hide it wherever appropriate. Keep it understated enough to notice only on a closer look.

Limit the edit to that tiny area of exposed neck skin. Preserve the existing tattoo fragment under his right sleeve, both short sleeves, left-arm bandage, collar shape, skin shading, face, hair, pose, clothing, proportions, background and layout. Return the full sheet at the original 1536 × 1024 dimensions.
```


## Prompt vòng 07 (cuối, đã duyệt)

# NPC_GIA_HUY — PROMPT_07

Vòng 07 · Đưa hình xăm ra giữa cổ trước và để lộ rõ hơn, với phần dưới vẫn khuất sau cổ áo.

## Ảnh đính kèm

`image(20261205-031614).png` — sheet Gia Huy vòng 06, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of Gia Huy in place. Make one localized correction to his existing neck tattoo. Move it to the centerline of the front of his neck, directly under his chin, and reveal more of it above the existing crew-neck collar.

Remove the old off-center ink near the side of the neck and restore the underlying skin tone and shading. Redraw the same muted blue-grey tapered curl at the lower center of the throat. In the front view, center it halfway between the two visible neck edges. Make the exposed fragment rise to about halfway up the visible neck, measured from the center of the collar to the underside of the chin. Keep its width near one third of the visible neck width and retain bare skin on both sides. Let the bottom of the curved ink shape reach the existing collar edge and disappear behind it. The collar must visibly obscure the lower part of the design. Keep the ink and the shirt edge distinct.

Use that same front-center location in all three views. In the leftmost three-quarter view, show a foreshortened version at the lower front of the throat. In the middle strict left profile, show only the narrow portion visible at the forward edge of the neck where it meets the collar. In the rightmost front view, make the centered fragment clearly visible. Preserve the tattoo's original color and understated dragon-like linework.

Limit the edit to the old and new ink areas on the neck. Preserve the existing tattoo fragment under the right short sleeve, both sleeve lengths, the left-arm bandage, the collar shape, face, hair, pose, clothing, proportions, background and layout. Return the full sheet at the original 1536 × 1024 dimensions.
```
