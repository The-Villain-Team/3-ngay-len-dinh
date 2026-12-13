# NPC_NGUYEN_Sheet: bảng thiết kế Nguyên (NPC_NGUYEN)

- **Trạng thái:** **bản mới user duyệt 2026-12-13 (vòng 04, "bớt giàu có")** thay bản 2026-12-04 (vòng 02). Dùng làm ảnh tham chiếu cho dáng đứng bưng hộp quyên góp của Nguyên. PROPOSED (mã màu, hình tem, kiểu đồng hồ, bộ đồ giản dị do Claude đề xuất, user duyệt qua ảnh).
- **Bản 2026-12-13 (vòng 03 + 04):** Nguyên tự nhận nghèo trong thoại D2 nên bỏ vẻ giàu: kính râm → kính cận gọng nâu tròng trong (thấy mắt); bỏ bông tai và dây chuyền; blazer → áo khoác kaki mỏng be xám, khóa kéo mở, **một dải khóa duy nhất** (mép bên phải của anh, mép kia vải trơn); sơ mi xanh bạc cài kín cổ; quần xám đậm; giày da → giày vải cũ bụi, đế ngà. **Đồng hồ vàng là món đắt tiền duy nhất.** Hộp rách, tem, tư thế, tỉ lệ giữ nguyên. Bản này bỏ các mục "kính râm", "bông tai", "dây chuyền", "blazer", "giày da" ở dòng Thiết kế duyệt và "Lệch so với INPUT" bên dưới (giữ lại làm lịch sử vòng 01–02).
- **Ảnh gốc:** `NPC_NGUYEN_Sheet.png` (bản `GPT_04.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..04.md` ở `fe-experiment\work\char_nguyen\`).
- **Sprite trong game làm lại 2026-12-13 theo bản mới:** `NPC_NGUYEN_Stand.png` (ChatGPT tách nền từ góc 3/4 của sheet, `fe-experiment\work\char_nguyen\GPT_05A_Stand.png`) và `NPC_NGUYEN_Sit.png` (`GPT_Nguyen_Sit_v2.png`; vibe đổi "khoe, ngẩng cằm" → "lịch sự, khiêm tốn, hơi mệt"); prompt `PROMPT_05.md`. Đóng gói để giữ nguyên `.meta` cũ (Stand PPU 454.14, pivot (0.5, 0.00417), cao 3.14 u; Sit PPU 453.6, pivot (0.5108, 0.00503), cao 2.64 u). Vị trí đồng hồ so với chân không đổi → vùng `NGUYEN_WATCH` giữ nguyên.
- **Nguồn:** `CHARACTERDOCS.docx` (Nguyên), thoại D2. ID `NPC_NGUYEN` theo `NpcIds.cs`. Hai manh mối điều tra: tem dán cẩu thả trên hộp và đồng hồ đắt tiền.
- **Thiết kế duyệt:** nam 30–35, cao mảnh, tóc đen ngôi 7/3, bông tai kim cương đinh, dây chuyền vàng mảnh, blazer xám than mở, sơ mi xanh lơ, quần đen, giày da đen; hai tay bưng hộp ngà có khe nhét tiền, tem đỏ cam méo nhăn một góc; đồng hồ vàng dây nâu ở cổ tay TRÁI.
- **Lệch so với INPUT (user chấp nhận):** (1) kính trong ảnh là **kính râm đen đặc** gọng vuông, không phải "gọng mảnh nâu than, chữ nhật hẹp"; kính che mất mắt chấm oval nên mất vẻ "mắt nhỏ theo REF". (2) Nền ảnh là **trắng** có viền sáng quanh hình, khác nền xám nhạt của các sheet khác; cần tách nền/hậu kỳ kỹ. (3) Tem có dạng bầu dục đỏ cam với vết rách nâu ở hai mép hộp.
- **Cần quyết sau:** kính râm có hợp vai "lịch thiệp, đáng tin" và thống nhất với Investigate không.

## Đầu vào user (INPUT)
# INPUT — Nguyên (NPC_NGUYEN)

## A. Nhân vật và vai trò

Nguyên, nam 30–35 tuổi, là nhân vật xin ghế Ngày 2. Anh giả danh người quyên góp từ thiện. Ấn tượng ban đầu là lịch thiệp, trí thức và đáng tin. Người chơi có thể vạch trần sau khi điều tra cả tem dán cẩu thả trên hộp và chiếc đồng hồ đắt tiền.

## B. Vóc dáng và tư thế

Cao mảnh, vai thẳng cân đối, đứng cao hơn cô gái REF khoảng một phần ba đầu ở cùng tỷ lệ. Lưng thẳng, vai thả lỏng. Bưng một hộp bằng **cả hai tay** trước phần dưới ngực, đưa nhẹ về phía trước. Hai tay đỡ hai góc dưới của hộp, giữ phần tem ở giữa mặt hộp thông thoáng.

## C. Tóc, khuôn mặt và trang phục

Tóc đen ngôi 7/3, mái vuốt nhẹ lên rồi sang một bên. Kính gọng mảnh màu nâu than, dáng chữ nhật hẹp bo góc. Mắt chấm oval nhỏ theo REF. Blazer xám than mở, sơ mi xanh lơ phẳng phiu, quần tây đen và giày da đen mũi bo. Vẻ lịch thiệp đến từ tư thế và cách bưng hộp.

- Dây chuyền vàng bản mảnh đeo ngắn, lộ một đoạn ở cổ sơ mi mở. Một đôi bông tai kim cương dạng đinh nhỏ, mỗi dái tai một viên.

## D. Hai manh mối

- Hộp quyên góp màu trắng ngà, dạng hộp đứng gọn có khe nhét tiền trên nắp. Một tem bầu dục đỏ cam nhạt hơi méo ở giữa mặt trước, dán xéo, có một góc nhăn và hơi bong. Không chữ hoặc biểu tượng.
- Đồng hồ analog sang trọng trên **cổ tay trái**, mặt tròn màu ngà, vỏ và viền mạ vàng, dây da nâu đậm. Cổ tay trái đỡ sát phía ngoài góc dưới bên trái của hộp, phần vỏ và dây nằm ngoài mép hộp. Để lộ đồng hồ ở các góc nhìn phù hợp mà vẫn giữ grip hai tay.
- Tem và đồng hồ cùng độ nổi. Khi nhìn cả nhân vật, Nguyên vẫn có vẻ đáng tin.

## E. Bảng màu dùng trong prompt

| Hạng mục | Màu |
| --- | --- |
| Tóc đen mềm, mắt | #29262B, #292530 |
| Da ấm, kính nâu than | #D5A184, #42373A |
| Blazer xám than, sơ mi xanh lơ | #41444A, #BCD3DE |
| Quần đen, giày da đen | #2F3036, #29272A |
| Hộp ngà, tem đỏ cam nhạt | #ECE2CF, #D9937E |
| Vỏ mạ vàng, mặt ngà, dây nâu | #D4AF37, #F3E9D5, #50372F |
| Dây chuyền vàng, kim cương | #D4AF37, #F7FAFF |

## F. Giới hạn

Một nhân vật, một hộp, một đồng hồ, một cặp kính, một dây chuyền vàng và một đôi bông tai kim cương. Không tiền lộ ra, cà vạt, trang sức ngoài các món đã liệt kê, thương hiệu hoặc chữ số. Giữ phong cách cel-shading phẳng, mắt nhỏ, tay mitten, viền mềm và bố cục sheet ba góc của dự án.


## Prompt vòng 01

# NPC_NGUYEN — PROMPT_01

Vòng 01 · Character sheet ba góc cho Nguyên, 30–35 tuổi, đeo kính, bưng hộp bằng hai tay, đeo đồng hồ mạ vàng, dây chuyền vàng và bông tai kim cương.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — cô gái đứng và cậu trai ngồi, chuẩn chính cho nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — sheet Báo đã duyệt, tham chiếu cách trình bày.
4. `NPC_QUAN_Sheet(1).png` — sheet Quân đã duyệt, tham chiếu cách trình bày.

```text
Draw one original NPC, Nguyên (NPC_NGUYEN), a Vietnamese man aged 30–35. Image 1 gives the game's art direction. Match the standing girl and seated boy in image 2 as closely as possible in simplified adult proportions, tiny mitten hands, small shoes, small solid dark oval eyes, soft locally tinted outlines, simple hair masses and flat soft cel-shading. Images 3 and 4 provide examples of the approved turnaround presentation. Follow Nguyên's own build, glasses, garments, donation box, gold-plated watch, gold necklace and diamond studs from the character card below.

Nguyên is a seat requester posing as a charity collector. At first glance he should read as credible, well educated, warm and polite. Show this through his upright relaxed stance, neat glasses, pressed shirt and the modest forward offer of a box held with both hands. His two subtle investigative clues are the poorly applied sticker and the expensive watch.

MANDATORY RULES

R1. Draw the same man, one pair of glasses, one box, one watch, one gold necklace and one pair of diamond studs in all three views. Left and right always refer to his own body. Keep every item in the specified position.
R2. Small solid dark oval eyes show clearly behind the unfilled lenses. Use two level eyes in front, a subtly narrower far oval in three-quarter view and one eye in strict profile. No nose, mouth, eyebrows, eyelashes, blush, separate pupils or lens glare.
R3. Give him short soft-black hair with a clean 7/3 part on HIS LEFT. The larger section lifts slightly at the front and sweeps toward his right in one low, tidy mass. Use a clean rounded crown, compact sides and short nape. Keep forehead and ears readable.
R4. He carries the box with BOTH hands. His RIGHT hand supports its lower right corner and his LEFT hand supports its lower left corner, as seen from his own position. Keep both grips outside the central area of the front panel. Keep one gold-plated watch on HIS LEFT wrist, just beyond the box's left side edge. In the front view his watch is on the viewer's RIGHT.
R5. Use smooth flat fills, a few broad soft shading shapes and thin outlines slightly darker than local colors. Render the gold plating with two restrained flat gold tones and one tiny muted edge accent. Use at most one subtle cool-grey facet per diamond. No photorealistic metal reflections, glitter, bloom, gradients or heavy fabric folds.
R6. Use one shared standing pose. Shoulders level and relaxed, torso upright, feet planted, head level and elbows bent. Hold the box centered at lower-chest height a short distance forward, with the top level and the front panel facing in the same direction as his torso.
R7. Keep the sticker, watch dial, box, glasses, jewelry and clothing free of words, digits and logos. Keep the slot empty. Use no banknotes, coins, icons or additional props.
R8. Both hands make small mitten grips at the lower outside corners. In the three-quarter and front views, keep both hand grips readable with slightly separated silhouettes. Keep the left cuff just behind the watch so the bezel and strap are not swallowed by the cuff or box. In profile, respect true overlap.
R9. AGE AND LOOK. Draw a mature adult of 30–35, tall and slim with balanced shoulders, straight posture and relaxed limbs. At the same world scale he stands about one third of the reference girl's head height taller than her, measured crown to sole. Keep the game's stylized head scale and simple silhouette. Let the demeanor stay cordial and unforced.
R10. SYNC. Rotate the same figure in place. Lock crown and eye heights, glasses, collar, necklace, studs, sleeves, wrists, box height and tilt, sticker placement, trouser hems and shoe soles across all three views. Align them on one shared baseline.
R11. The body, grips, box, sticker and watch rotate together. Show only surfaces physically exposed in each view. Keep the sticker on the front face even when the profile hides it. Keep the watch dial on the outside of the left wrist and foreshorten it naturally. Show the chain only through the opening of the shirt collar. Keep the far stud hidden whenever its earlobe is occluded.
R12. Use this table to verify the fixed design and pose.

| Feature | View 1 · Three-quarter left | View 2 · Strict left profile | View 3 · Front |
| --- | --- | --- | --- |
| Hair and glasses | Same low side sweep, two lens shapes and two eye ovals where visible | Same compact hair silhouette, one lens edge, one frame arm and one eye | Same side part, two matching lenses, small bridge and two level eyes |
| Gold necklace and diamond studs | Short gold curve at the open collar, near stud visible, far stud only if its lobe shows | Near stud only, a short piece of chain only where exposed | One centered chain curve and one stud on each exposed earlobe |
| Box and grips | Front and near side visible, both grips at lower corners, sticker on front panel | Near side and left grip visible, far grip and sticker only if truly exposed | Centered before lower chest, front panel clear, both hands at bottom corners |
| Sticker | Tilt, small crease and lifted edge readable on the front surface | Remains on the far-facing front panel, with only a real edge visible if any | One tilted uneven oval, small crease and one lifted edge |
| Gold-plated watch | On near left wrist beyond the box edge, dial foreshortened as needed | Same watch on visible left wrist, dial shown only at its projected angle | On viewer's right, at least the gold rim and dark leather strap visible outside the box |
| Clothes and shoes | Open blazer, pale collar, straight black trousers and low black shoes | Same hems and layer shapes in profile, near toe pointing left | Same collar, open blazer, straight trousers and both toes facing forward |

CHARACTER CARD

- Face and glasses. Warm medium skin #D5A184 and small solid Ink #292530 eye ovals. Thin dark-brown charcoal frames #42373A, narrow softly squared rectangular lenses with gently rounded corners, one thin bridge and slim temple arms. Clear lenses without colored fill. Keep plain forehead skin between the rim and the hairline.
- Hair. Soft Black #29262B, neatly parted 7/3 as in R3. Use one main mass and one quiet flat accent. Keep hair clean and low.
- Clothes. Open charcoal blazer #41444A with simple narrow lapels, pressed light-blue collared shirt #BCD3DE with the top button open, straight black trousers #2F3036, and small polished black leather shoes #29272A with rounded toes and one muted leather edge tone. Keep seams minimal and leave the left watch outside the cuff.
- Gold necklace. One slim short gold chain #D4AF37 at the base of the neck, visible as a shallow gold curve in the open shirt collar. Keep the rest under the fabric. No pendant, oversized links or extra chains.
- Diamond earrings. One small clear diamond stud per earlobe. Use a softly squared near-white shape #F7FAFF with at most one muted cool-grey facet #C7CBD3. Each stud is smaller than one eye oval. No dangling parts or star glints.
- Donation box. Warm Ivory #ECE2CF, a compact upright rectangular box about two thirds of his shoulder width. Use lightly softened corners and a simple closed lid with one narrow centered horizontal slot. Carry it at lower-chest height with a small gap from the shirt. Support the bottom outer corners with both hands, palms under the lower edges and thumb shapes lightly against the sides. Keep the front panel free of hand overlap near its center.
- Sticker. One muted coral oval #D9937E, slightly uneven and set at a small visible tilt at the center of the front face. Draw one subtle crease and one small lifted corner along its lower-right edge as seen from the front. Distinguish the lifted edge with a tiny lighter underside. Keep the sticker smaller than the width of one hand. No print.
- Luxury watch. One round analog dress watch on HIS LEFT wrist. A clearly gold-plated case, stepped gold bezel #D4AF37, restrained flat metal accent #E9CA70, warm-ivory dial #F3E9D5, and dark brown leather strap #50372F. On any visible dial face draw only two thin dark hands pointing near 10 and 2, with one short and one long. No numerals, branding, gems, extra subdials or second watch. Keep the dial modest relative to the wrist. Match the sticker's visual prominence at character-sheet scale.

TASK AND VIEW VISIBILITY

Place the three full-body views left to right on a horizontal 3:2 opaque light-grey #E8E8E8 sheet. Use equal scale, clear margins, no overlap and one aligned baseline.

1. Three-quarter view facing the viewer's LEFT. Show the front and left side of the body and box. Make the sticker, both grips and the left watch readable within the approved pose.
2. Strict LEFT profile facing the viewer's LEFT. Show the near eye, glasses arm, left hand bearing the lower corner and left watch. Let the box front and far hand disappear wherever genuinely hidden.
3. Front facing the viewer. Keep both hands under the lower outer corners. Show the tilted sticker between them and the left watch on the viewer's RIGHT, beyond the box's edge.

Use even soft light. No labels, arrows, scenery, floor line, ground shadow or UI.

Before finishing, verify that (a) Nguyên reads as a credible 30–35-year-old adult, (b) the glasses leave the small eye ovals readable, (c) both hands support the same single box, (d) the watch is visibly gold-plated and stays on his left wrist, (e) the tilted sticker, crease and lifted edge are readable wherever its panel is visible, and (f) all three views preserve the same pose and scale with correct occlusion, and (g) exactly one short gold necklace and a matching pair of diamond studs are shown wherever physically visible.
```


## Prompt vòng 02 (cuối, đã duyệt)

# NPC_NGUYEN — PROMPT_02

Vòng 02 · Làm thùng quyên góp rách tả tơi hơn và đổi kính thường thành kính râm.

**Ảnh đính kèm.** `image(20261204-080251).png` — sheet vòng 01, ảnh duy nhất cần chỉnh.

```text
Edit the attached image in place. Make exactly two changes to Nguyên in all three views: make his existing donation box look visibly battered and torn, and turn his existing clear glasses into sunglasses. The attached sheet is the source of truth for everything else.

1. WORN DONATION BOX. Keep the same ivory donation box, dimensions, position, level lid, coin slot and two-handed grip. Make it look like an old cardboard box that has been reused too many times. Add several clearly readable tears to the actual cardboard, with irregular edges and small exposed patches of darker kraft board.
   - On the front panel, add a short jagged split running down from the upper edge near the viewer-left corner in the front view. Add a second ragged tear on the opposite half of the front panel, below the top edge and away from the hand. Keep both tears separate from the coral sticker.
   - On the box's physical left side, add one torn patch with a lifted flap and a short crease running toward the lower corner. In the left-profile view, this side-panel tear is the main visible damage. In the three-quarter view, show the same damage wherever the corresponding surfaces are visible.
   - Keep each tear legible at normal sheet size. Use a few angular cuts, muted kraft-brown exposed edges and short flat crease shapes in the sheet's existing soft cel-shaded style. Keep the box intact enough to hold donations. Preserve the existing empty coin slot and peeling coral oval sticker, including its color, placement and scale. Keep all fingers and cuffs clear of the damaged areas.

2. SUNGLASSES. Keep the original soft rectangular frame, bridge, temples, size and position on his face. Fill the interior of the visible lenses with opaque dark smoke charcoal (#353239) so the eyes are hidden. Keep the tint flat and matte, with no reflections or gradients. Use the same sunglasses in the leftmost three-quarter, center left-profile and rightmost front views. In profile, follow the existing near lens and temple exactly.

These are the same box and glasses rotating with the same character. Keep the tears attached to their original panels as the box turns. Preserve the existing hair, face outline, pose, two-hand grip, body proportions, outfit, gold necklace, diamond studs, gold-plated watch, shoes, lighting, background, view order, figure spacing and framing. Limit the edit to the box surfaces and the visible lens interiors. Return the full sheet at the original 1536 × 1024 size.

Before finishing, check at normal display size that the damage reads as multiple tears in cardboard, the front sticker remains readable, and the glasses read as dark sunglasses in every view. Compare with the input to verify that every other detail is unchanged.
```
