# NPC_ANH_HUNG_Sheet: bảng thiết kế Anh Hưng (NPC_ANH_HUNG)

- **Trạng thái:** user duyệt bảng thiết kế (làm 2026-12-06, user xác nhận đưa vào 2026-12-09). Ảnh trong thư mục nháp tên `GPT_01.png` là kết quả sau prompt vòng 04. Dùng làm ảnh tham chiếu cho dáng đứng cầm đồng hồ của Anh Hưng. PROPOSED (mã màu, kiểu đồng hồ, kính một tròng do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_ANH_HUNG_Sheet.png` (chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md`, `NPC_ANH_HUNG_PROMPT_02..04.md` ở `fe-experiment\work\char_anhhung\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Anh Hưng), thoại `D2_ANH_HUNG*.json`, mini game sửa đồng hồ (DL-520–525). ID `NPC_ANH_HUNG` khớp `NpcIds.cs`.
- **Thiết kế duyệt:** thợ sửa đồng hồ ~36–42, dáng mảnh hơi khom; tóc đen rối, băng đô đen; **kính một tròng (monocle) có dây** ở mắt TRÁI của anh (bên phải người xem ở chính diện); sơ mi kem xắn tay; tạp dề jean xanh xám có túi ngực, cán tua vít ló ra; quần kaki nâu nhạt, giày nâu; **tay TRÁI đỡ đồng hồ để bàn gỗ chạm khắc** (mặt kem, hai kim đen) ngang ngực, tay PHẢI buông.
- **Lệch so với INPUT (quyết định của user vòng 02–04):** INPUT vòng 01 ghi kính lúp nhấc trên trán và đồng hồ tròn viền đồng; vòng 02 đổi sang **đồng hồ để bàn bằng gỗ** và hạ kính xuống mắt, vòng 03–04 đổi kính thành **kính một tròng có dây** phối tông xanh xám.

## Đầu vào user (INPUT vòng 01)
# INPUT — Anh Hưng (NPC_ANH_HUNG)

## A. Nhân vật

Anh Hưng, khoảng 36–42 tuổi, là thợ sửa đồng hồ xuất hiện ở Ngày 2. Anh cho người chơi thử mini-game chỉnh kim giờ và kim phút trên chiếc đồng hồ cũ đang sửa.

## B. Vóc dáng và tư thế

Dáng mảnh, cao ngang cô gái REF ở cùng tỷ lệ khi bỏ qua kính lúp. Vai hơi xuôi và khom nhẹ như quen cúi sát bàn sửa. Mắt nhỏ, hiền và hơi mỏi. Đứng vững trên hai chân. Tay trái giữ đồng hồ ngang ngực, đưa nhẹ về trước. Tay phải thả tự nhiên.

## C. Tóc, kính lúp và trang phục

Tóc đen ngắn hơi rối, ép nhẹ ở vị trí băng đô. Một kính lúp tròn viền đồng đỏ gắn bản lề trên băng đô đen, nhấc lên trên trán. Hai mắt lộ rõ. Sơ mi kem mở một khuy, xắn tay đến khuỷu. Tạp dề jean xanh có một túi ngực, hai tua vít nhỏ ló cán. Quần kaki nâu nhạt và giày vải nâu.

## D. Đồng hồ

Một chiếc đồng hồ cũ dạng tròn, mặt kem, viền đồng đỏ, lớn khoảng một bề ngang bàn tay rưỡi. Tay trái đỡ cạnh dưới, để mặt đồng hồ hướng ra trước theo thân người. Hai kim đen chỉ khoảng 10 giờ 10 phút. Dùng vạch giờ đơn giản, không chữ hoặc chữ số. Ở góc nghiêng, mặt đồng hồ thu hẹp theo góc nhìn.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt, tóc | #C89475, #29252D, #302B30 |
| Băng đô, tròng kính lúp | #343238, #B6C5C6 |
| Viền đồng, mặt đồng hồ | #A66E54, #EDE0C6 |
| Sơ mi kem, tạp dề jean | #E8DDC6, #536F86 |
| Kaki nâu nhạt, giày nâu | #A68E72, #795F4E |
| Cán tua vít | #655A54, #8B6655 |

## F. Phạm vi

Một sheet ba góc toàn thân của cùng một tư thế. Dùng cel-shading phẳng, viền mảnh mềm, mắt oval tối và tay mitten theo REF. Đồng hồ cầm tay, không có dây đeo. Không thêm kính cận, túi, đồ nghề rời, chữ hoặc logo.


## Prompt vòng 01

# NPC_ANH_HUNG — PROMPT_01

Vòng 01 · Anh Hưng, thợ sửa đồng hồ 36–42 tuổi. Kính lúp nhấc trên trán, tạp dề jean, đồng hồ cũ cầm tay trái.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Anh Hưng (NPC_ANH_HUNG), a watch repairer aged 36–42. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small dark oval eyes, tiny mitten hands, small shoes, thin soft local-color outlines and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Anh Hưng his own slim build, slightly work-bent posture, raised watchmaker's loupe, denim apron and round handheld timepiece.

Anh Hưng is patient and absorbed in his craft. His eyes are a little tired after close work. In the sheet he gently presents the old timepiece to the player.

MANDATORY RULES

R1. Draw one character, one raised loupe, one apron with two small screwdriver handles, and one handheld round timepiece. Keep all items, colors and anatomical sides consistent.
R2. Use small solid dark oval eyes with gently flattened tops. Show two in front, a narrower far eye in three-quarter view and one eye in strict profile. Keep the loupe above the eyes. No eyebrows, lashes, eye whites, nose, mouth, wrinkles or facial hair.
R3. Draw short dark hair in a few uneven, softly rounded shapes. It is slightly compressed under the headband. Fix one circular copper-rimmed loupe to a short hinge on the band above HIS LEFT brow. Keep the lens flipped up in all three views.
R4. HIS LEFT hand alone holds the round timepiece at chest height, with the palm under its lower edge and a small thumb touching its rim. Its dial faces forward relative to his torso. In front view the timepiece is on the viewer's RIGHT. HIS RIGHT arm hangs loosely at his side.
R5. Use even flat fills and thin contours tinted to the neighboring shapes. Render copper with a restrained second flat tone. Keep denim matte and graphic, with no weave texture, hard metal reflections, glass glare or gradients.
R6. Use one fixed standing pose. Feet are planted, head slightly inclined, shoulders gently forward and left elbow comfortably bent. Extend the old timepiece a short distance in front of the left chest. Keep both eyes, the two dial hands and the lower apron readable when their angles allow.
R7. Keep the dial, apron, loupe and tools free of digits, letters, symbols and branding. Use only plain hour tick marks and two dark hands on the dial. No wrist strap, chain, extra glasses, loose tools or other accessories.
R8. Draw small mitten hands. Show the left grip around the lower outer rim without covering the dial center. Keep the right hand separate from the torso in front and three-quarter views where naturally exposed. Hide any blocked parts in profile.
R9. AGE AND BUILD. Show a lean adult aged 36–42, with slightly sloping shoulders and a modest forward inclination from close work. His crown without the loupe is roughly level with the standing girl in image 2 at the same world scale. Keep an unforced, gentle demeanor.
R10. SYNC. Rotate the same person as a whole. Keep crown, loupe hinge, eye line, shoulders, rolled cuffs, pocket, tools, active wrist, dial center, trouser hems and soles coordinated. Use equal figures on one baseline.
R11. Let the headband, raised loupe, grip and timepiece turn with the body. In profile, show the timepiece as its actual rim and edge with only physically visible dial surface. Never swivel the dial toward the viewer for a side angle.
R12. Check this feature mapping before finishing.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair and loupe | Same short hair, near hinge and tilted lens above his left brow | Near band and hinge visible, raised lens foreshortened naturally | One raised lens above his left brow on viewer's right, both eyes uncovered |
| Apron and tools | Simple denim bib, one chest pocket and both handle tips where exposed | Same bib and apron depth, tools only where the turn reveals them | One square chest pocket and two short handle tips |
| Timepiece and grip | Near left hand beneath rim, dial foreshortened | Same left grip and narrow side of the rim; dial only where actually visible | Round cream dial facing out on viewer's right, left hand under it |
| Outfit and stance | Cream rolled sleeves, denim apron and tan trousers | Same cuffs, hems and low shoes, near toe points left | Both cuffs, straight trouser legs and shoes, right arm at rest |

CHARACTER CARD

- Face and hair. Warm skin #C89475, small soft Ink #29252D eye ovals, short slightly tousled Dark Brown Black #302B30 hair with compact sides and exposed ears.
- Loupe. Plain dark charcoal headband #343238 fitted close to the hair. One compact circular watchmaker's loupe with a muted copper rim #A66E54, pale grey-blue lens #B6C5C6 and one short hinge above his left brow. Flip the lens up so it rests above the brow line without blocking the eyes. Keep the hardware small and readable.
- Shirt and apron. Light cream shirt #E8DDC6 with one open collar button and simple cuffs rolled to the elbows. Muted blue denim apron #536F86 with one neck loop, waist tie, knee-length hem and one square chest pocket. Exactly two short screwdriver handles poke out of that pocket, one warm charcoal #655A54 and one muted brown #8B6655. Keep the tool shafts inside.
- Trousers and shoes. Straight light brown khaki trousers #A68E72 and small softly rounded brown canvas shoes #795F4E. Minimal seams and a simple sole edge.
- Old timepiece. One compact round clock or watch movement in its case, about one and a half mitten-hand widths in diameter. Softly worn copper rim #A66E54, cream dial #EDE0C6 and a shallow case. Use twelve restrained hour ticks, one short dark hour hand near 10 and one longer dark minute hand near 2. Keep the same 10:10 setting and proportions through the turn. No digits, lettering, second hand, subdials or wristband.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 sheet with an opaque flat light-grey #E8E8E8 background and three full-body figures in this order. Keep equal scale, comfortable margins and one shared baseline.

1. Three-quarter facing viewer's LEFT. Show the front and near left side. Show the raised loupe, the nearby dial as it foreshortens, and the natural right arm at rest.
2. Strict LEFT profile facing viewer's LEFT. Show the near hinge and temple, the left hand supporting the case, and the actual narrow projection of the dial.
3. Front facing the viewer. Keep both eyes uncovered and show the loupe and held timepiece on the viewer's RIGHT. Show both dial hands and the two screwdriver handles where exposed.

Use even soft light. No scenery, labels, arrows, UI or cast shadows. Before finishing, verify that the same raised loupe leaves the eyes clear, the two tool handles stay in the apron pocket, and one old timepiece remains in the left hand with exactly two hands on its dial.
```


## Prompt vòng 02

# NPC_ANH_HUNG — PROMPT_02

Vòng 02 · Thay đồng hồ đang cầm và hạ kính lúp sửa đồng hồ xuống một mắt.

## Ảnh đính kèm theo thứ tự

1. `image(20261206-014923).png` — sheet Anh Hưng ba góc, ảnh duy nhất cần chỉnh.
2. `image(20261206-015610).png` — tham chiếu kiểu đồng hồ. Dùng chiếc đồng hồ gỗ lớn ở đầu ảnh chụp màn hình.

## Prompt

```text
Edit image 1, the three-view character sheet of Anh Hưng, in place. Make exactly two localized changes across the three views. Use image 1 as the source of truth for the character, pose, clothing, art style and layout. Use only the large wooden tabletop clock at the top of image 2 as the clock design reference. Ignore the shopping interface and the smaller product thumbnails.

1. Replace the round clock he holds with a compact wooden tabletop clock based on the reference. Use a warm reddish-brown case with a raised curved crown, gently curved sides and a stepped base with two low feet. Keep a round ivory dial with a thin brass-colored rim and two dark hands. Preserve the original hands' approximate positions. Simplify the carved scrollwork into a few shallow, readable accents and use fine hour markers suited to the sheet's scale. Omit branding, text and photographic texture. Keep the clock roughly in the same footprint, held upright in his anatomical LEFT hand in the same place at chest height. His existing hand should read as supporting the lower edge of the case. Keep his forearm and wrist pose, and adjust only the immediate hand-to-clock overlap as needed. Draw the same clock in perspective across the views. The strict profile should show the case's side thickness and stepped base, with only as much of the dial as the angle truly reveals.

2. Lower the existing watchmaker's magnifier from the forehead to his anatomical LEFT eye, on the viewer's RIGHT in the frontal view. Reuse the current headband and convert the flipped-up lens into one compact, single-eye watchmaker's loupe in its working position. Give it a short cylindrical barrel, a muted bronze-brown rim and one round pale lens. Attach the loupe securely to the existing headband with a short hinged support, so it is visibly wearable and both hands remain free of the loupe. Center the lens over the left eye while leaving the right eye unobstructed wherever visible. There is one loupe only. Remove the raised lens from the forehead and keep the rest of the headband as in image 1. In the middle left-facing profile, show the short barrel projecting naturally in front of the near eye.

Match the original thin outlines, simple shapes and soft cel shading. Preserve the face and hair outside the loupe area, arms and hands outside the clock overlap, tools in the apron pocket, clothing, shoes, proportions, poses, grounding, background and layout. Return the complete 1536 × 1024 sheet with all three views.
```


## Prompt vòng 03

# NPC_ANH_HUNG — PROMPT_03

Vòng 03 · Thu nhỏ kính lúp và đổi sang kiểu đeo bằng gọng dây mảnh như ảnh mẫu.

## Ảnh đính kèm theo thứ tự

1. `image(20261206-020714).png` — sheet Anh Hưng vòng 02, ảnh duy nhất cần chỉnh.
2. `image(20261206-020805).png` — ảnh mẫu cho hình dáng và cách đeo kính lúp sửa đồng hồ.

## Prompt

```text
Edit image 1, the three-view character sheet of Anh Hưng, in place. Change only the existing watchmaker's loupe and its mounting hardware. Use image 2 only as the reference for the loupe's shape and the way its wire holder is worn.

Replace the large bronze loupe with one small, short, matte black cylindrical watchmaker's loupe with a thin silver-grey rim and dark glass. Reduce the outer diameter to roughly 60% of the current loupe and shorten its projection proportionally. Seat it close over his anatomical LEFT eye, on the viewer's right in the front view. It should cover that eye area while leaving the other eye and most of the cheek unobstructed wherever visible.

Remove the bronze tab and the vertical arm linking the old loupe to his forehead band. Mount the new loupe on a single thin silver-grey retaining wire that leaves the outer side of the barrel and curves up and back toward the temple, disappearing naturally into the hair where it is occluded, as in image 2. Keep the existing dark headband in its original position as a plain accessory, separate from the loupe. Leave a visible separation between the wire and the band wherever both are visible.

Show the same compact loupe consistently across the three views. In the leftmost three-quarter view, show the foreshortened rim and a little barrel depth. In the middle strict left profile, show the short barrel seated close to the near eye, with the wire sweeping back toward the temple. In the rightmost front view, show the small round rim centered over the left eye. Use the original thin outlines and soft cel shading.

Limit the edit to the loupe, its old and new mounts, and the tiny areas revealed when removing the old mount. Preserve the wooden tabletop clock, both hands and their poses, face and hair outside the edit, headband shape and color, clothes, apron tools, proportions, background and layout. Return the complete 1536 × 1024 sheet.
```


## Prompt vòng 04 (cuối; ảnh duyệt là GPT_01.png)

# NPC_ANH_HUNG — PROMPT_04

Vòng 04 · Thay kính lúp dạng ống bằng kính một tròng có dây, phối cùng tông xanh xám của tạp dề.

## Ảnh đính kèm theo thứ tự

1. `image(20261206-021839).png` — sheet Anh Hưng vòng 03, ảnh duy nhất cần chỉnh.
2. `image(20261206-021950).png` — chỉ tham chiếu hình dáng kính một tròng và vị trí dây gắn vào viền.

## Prompt

```text
Edit image 1, the three-view character sheet of Anh Hưng, in place. Make exactly one accessory replacement: swap the cylindrical watchmaker's loupe and its temple wire for a small, flat, round monocle with a hanging cord. Use image 2 only for the monocle's circular shape and the cord attachment at the outer edge.

Fit one clear round lens in a thin, matte slate-blue metal rim, close against Anh Hưng's anatomical LEFT eye (viewer-right in the front view). Keep it compact, just large enough to frame the eye with a little breathing room. Show his original small dark oval eye through the lens at the same size and position. Where the removed tube covered the eye, restore it from the character's existing eye style. Avoid a thick barrel, dark glass, strong reflections, a bridge or a second lens.

Use a muted slate-blue rim (approximately #536171) and a thin, slightly darker blue-grey cord (approximately #475260), drawn to harmonize with the existing apron. Attach the cord to a tiny eyelet at the outer edge of the rim. Let it hang in a short relaxed curve down the same side of the face and disappear naturally behind the existing left apron strap near the upper chest. Remove the old temple wire completely. Keep the dark headband as a separate accessory, preserving its exact shape, color and placement. Keep both hands in their original poses.

Show the same monocle and cord in all three views. In the front view the single lens is round and the uncovered eye stays unchanged. Foreshorten the lens in the three-quarter view. In the strict profile, show its slim edge close to the near eye and the cord where visible. Keep the cord's anchor and route physically consistent across the views.

Limit edits to the old loupe and wire, the local eye area they uncover, and the path of the new rim and cord. Match the thin outlines and soft cel shading of image 1. Preserve the wooden tabletop clock, hand positions, facial expression, hair, headband, clothes, apron and tools, shoes, poses, proportions, background and layout. Return the complete 1536 × 1024 character sheet.
```
