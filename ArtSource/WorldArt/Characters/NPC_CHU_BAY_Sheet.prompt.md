# NPC_CHU_BAY_Sheet: bảng thiết kế Chú Bảy (NPC_CHU_BAY)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 03). Dùng làm ảnh tham chiếu cho dáng đứng xách bình nước của Chú Bảy. Chưa làm sprite từng dáng. PROPOSED (mã màu, bên băng/bình do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CHU_BAY_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01..03.md` ở `fe-experiment\work\char_chu7\`).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 8, Chú Bảy), thoại D2. Thư mục nháp tên `char_chu7`; ID dùng `NPC_CHU_BAY` (theo INPUT, cần đối chiếu `NpcIds.cs` `ChuBay`).
- **Thiết kế duyệt:** nam 41, shipper nước, gầy rắn rỏi, tóc đen ngắn, polo xanh lá rừng, kaki nâu xám, giày thể thao xám; tay TRÁI quấn gạc ngà, tay PHẢI xách bình nhựa xanh 20 lít không nhãn.
- **Lưu ý:** ảnh có bạc thái dương và tóc xoăn nhẹ rất nhạt (khó thấy ở cỡ nhỏ); user chấp nhận.

## Đầu vào user (INPUT)
# INPUT — Chú Bảy (NPC_CHU_BAY)

## A. Nhân vật

Chú Bảy, 41 tuổi, là shipper giao nước xuất hiện Ngày 2. Chú bị trầy tay do té xe hôm trước, vẫn đi giao vì nhà khách đã đặt nước. Chú từ chối ghế vì sắp xuống ga. Người chơi có thể giúp chú mang bình xuống ga.

## B. Dáng và nét mặt

Dáng gầy rắn rỏi, cao ngang cô gái REF ở cùng tỷ lệ, vai hơi khom và vai phải chùng nhẹ vì xách nặng. Đứng vững trên hai chân, mắt oval nhỏ và hiền, trông hơi mệt. Mặt thuôn, hàm vuông mềm, da sạm nắng. Tóc đen ngắn hơi xoăn, trán hơi cao, bạc nhẹ ở hai thái dương.

## C. Trang phục

Áo polo xanh lá rừng trơn, quần kaki nâu xám và giày thể thao xám đã cũ. Áo polo ngắn tay để đọc rõ băng gạc. Không mũ, áo khoác, túi đeo, hộp giao hàng hoặc logo.

## D. Băng gạc và bình nước

- **Tay trái** quấn gạc ngà sạch từ lòng bàn tay qua cổ tay tới phần dưới cẳng tay, đầu ngón tay và ngón cái vẫn lộ. Tay thả tự nhiên.
- **Tay phải** xách một bình nhựa xanh dương trong 20 lít bằng quai ngắn ở cổ bình. Bình đứng thẳng, nắp kín, buông thấp cạnh đùi phải. Trong góc chính diện, bình ở bên trái người xem. Tay trái chỉ quấn băng và không đỡ bình.

## E. Bảng màu

| Chi tiết | Màu |
| --- | --- |
| Da sạm nắng, mắt | #BA8767, #27252C |
| Tóc đen, tóc bạc | #302A2D, #8B8582 |
| Polo xanh lá rừng | #3E604D |
| Kaki nâu xám, giày thể thao xám | #777064, #73767A |
| Gạc ngà | #E9DFCA |
| Bình xanh trong, nắp và quai | #A5CBDA, #5E8EAA |

## F. Phạm vi

Sheet ba góc toàn thân của cùng một tư thế. Bảng màu phẳng, bóng đổ nhẹ theo mảng, viền mảnh cùng tông. Bình không có nhãn, chữ hoặc thương hiệu. Băng gạc sạch, không vẽ máu hoặc vết thương hở.


## Prompt vòng 01

# NPC_CHU_BAY — PROMPT_01

Vòng 01 · Sheet ba góc cho Chú Bảy, shipper giao nước 41 tuổi. Polo xanh lá rừng, băng tay trái, tay phải xách bình nước 20 lít.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — bối cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Chú Bảy (NPC_CHU_BAY), a 41-year-old water delivery worker. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small dark oval eyes, mitten hands, small shoes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Chú Bảy his own lean, wiry build, sun-tanned skin, cropped wavy hair and slightly weighted carry pose.

He injured his left hand in a fall the day before and is still carrying a large water jug on his route. His first impression is gentle, hardworking and a little tired. Show that through the small eyes, relaxed bandaged arm, lowered carrying shoulder and stable feet on the ground.

MANDATORY RULES

R1. Draw only this character, clothing, one dressing and one jug. All anatomical side assignments hold in each view.
R2. Draw only small solid dark eye ovals. Place both eyes on one line in front, slightly narrow the far eye in three-quarter view and show one eye in profile. Keep the eyes gentle through their soft contours. No brows, lashes, white sclera, nose, mouth or expression marks.
R3. His short black hair has a modestly receded hairline, two or three broad soft waves and a small ash-grey patch at each temple. Keep the ears readable and the nape neat. Use clean hair masses rather than individual strands.
R4. HIS LEFT hand and lower forearm are bandaged. HIS RIGHT hand alone holds the jug by the short handle attached to its neck collar. In front view, the jug is on the viewer's LEFT and the bandage on the viewer's RIGHT. Keep the same points of attachment as the figure rotates.
R5. Use uniform flat fills with limited broad shadow shapes. Suggest the jug's translucent blue plastic with a pale blue body and two broad soft blue shapes for thickness and water. No glass glare, shiny reflections, realistic refraction or surface texture.
R6. Use one fixed standing pose. Both feet are planted. The right shoulder drops a little under the jug's weight, with a subtle counterbalance through the torso. The right arm hangs low next to the thigh and slightly clear of it. The bandaged left arm hangs loosely at his other side. The jug hangs upright with its base clear of the ground.
R7. No labels, text, digits, logos, brand colors arranged as a logo, extra bags, helmets, or other props. The jug is capped.
R8. Draw small mitten hands with one soft thumb shape where exposed. Make the right hand visibly close around the handle when its grip is exposed. Its arm stays in the same pose when hidden. Keep a few bare fingertip shapes and the tip of the thumb visible outside the left dressing without adding finger anatomy lines.
R9. AGE AND BUILD. Read as a 41-year-old adult at roughly the standing girl's height in image 2, at the same world scale. Use a lean torso, modest shoulders, narrow limbs, softly square jaw and slightly sun-tanned face. Keep the worker's bearing composed and unforced.
R10. SYNC. Rotate one character in place. Match the crown, eyes, shoulder drop, sleeve hems, hands, dressing limits, jug neck and base, trouser hems and shoe soles across views. All three figures use one scale and stand on one baseline.
R11. Respect occlusion. The right jug and grip sit on the far side in left-facing views. Show only surfaces genuinely visible. Keep the jug's slight clearance to the right of the thigh in the fixed pose so some of its silhouette can naturally read in three-quarter view. If the torso and legs hide it in left profile, leave it hidden there.
R12. Check the feature mapping throughout the sheet.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair and eyes | Same short wavy hair, near grey temple and two ovals where exposed | Same hair silhouette, one grey temple and one eye | Same short waves, both temple accents and two level ovals |
| Left dressing | Near hand and forearm show the same ivory wrap and exposed fingertips | Same near-side dressing and limits | Dressing on viewer's RIGHT, one wrap around the hand and lower forearm |
| Right-hand jug | Far jug and grip appear only as physically exposed beside the far thigh | Show only a genuine exposed edge, if any | Full capped jug on viewer's LEFT, suspended from the right mitten grip |
| Load and stance | Same dropped right shoulder and balanced footing | Same arm heights and stance projected sideways | Right shoulder slightly lower, both shoes grounded and toes facing forward |
| Clothes and shoes | Same polo collar, straight trousers and low sneakers | Same hems and near toe pointing left | Same outfit, both sneaker silhouettes visible |

CHARACTER CARD

- Face and hair. Sun-tanned skin #BA8767, softly narrow face and a rounded-square jaw. Small eyes in Soft Ink #27252C. Cropped Soft Black #302A2D hair and two subtle Ash Grey #8B8582 temple patches where visible.
- Polo. Plain short-sleeved forest-green #3E604D polo with two simple collar tips and a short flat placket. Sleeves end above the elbows. Soft relaxed fit and a straight hem over the waistband. Minimal folds and no print or patches.
- Trousers and shoes. Straight grey-brown khaki trousers #777064. Small faded grey sneakers #73767A with rounded toes and a lightly muted sole #AAA59A. Suggest wear with one quiet flat toe accent, with no detailed lacing or tread.
- Left dressing. Clean Ivory #E9DFCA gauze wraps around the palm and back of the left hand, then continues over the wrist to the lower forearm. Keep it snug and clean, with two or three soft overlap boundaries. Leave fingertips and thumb tip exposed. No blood, open wounds, splint or sling.
- Water jug. One full-size reusable 20-litre pale translucent blue #A5CBDA plastic delivery jug, reaching from beside the right hand toward the lower leg without touching the floor. Use a softly rounded cylindrical body, simple rounded shoulder that narrows to the neck, one small base ring and at most two broad molded bands. Close the neck with a simple muted-blue #5E8EAA cap. One compact carry handle is secured to the neck collar below the cap. Its grip sits in the right hand and visibly supports the upright container. Keep the body intact, with no label or print.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 character sheet with three full-body views in this order, on an opaque light-grey #E8E8E8 background. Keep the same size and ground line, with clear margins and no overlap.

1. Three-quarter facing the viewer's LEFT. The bandaged left hand is near. Show the jug and right grip only where visible beyond the far leg and torso.
2. Strict LEFT profile facing the viewer's LEFT. Show the near bandage and the near eye. Let the body occlude the far jug and carrying hand where appropriate.
3. Front facing the viewer. Show the jug and carrying grip on the viewer's LEFT and the bandaged hand and forearm on the viewer's RIGHT.

Use flat, even light. No labels, scenery, UI, cast shadows or ground line. Check that the 20-litre jug is clearly carried by its attached handle, the bandage stays on the left, and the three views retain one shared pose and scale.
```


## Prompt vòng 02

# NPC_CHU_BAY — PROMPT_02

Vòng 02 · Đổi riêng kiểu tóc của Chú Bảy sang tóc húi cua sát đầu, hai bên và gáy cắt ngắn hơn theo ảnh mẫu.

## Ảnh đính kèm theo thứ tự

1. `image(20261204-132445).png` — sheet vòng 01 và ảnh duy nhất cần chỉnh.
2. `image(20261204-132605).png` — ảnh thực tế tham chiếu cho kiểu tóc húi cua.

```text
Edit image 1 in place. Make exactly one design change across all three views: replace Chú Bảy's existing short wavy hair with a close-cropped buzz cut inspired by image 2. Image 1 controls the character, face, head proportions, rendering and layout. Use both photos in image 2 only to reference the shape and cut of the hair.

Shape the new hair as a low, softly rounded cap that closely follows the original skull. Keep a very short, even layer across the top and crop the sides and nape closer. Use a clean, softly squared hairline with a slight natural recession at the temples. Remove the tall wavy silhouette, swept locks and outward tufts. Keep the existing soft dark hair color and blend the existing grey at the temples into two small, muted clippered side areas. Use two or three flat color shapes and thin soft contours in the sheet's existing style. Suggest the close taper with a single muted side tone and a soft edge. Avoid individual hairs, scalp stippling and realistic gradients.

Use the same haircut in the leftmost three-quarter view, middle left profile and rightmost front view. Keep the cap of short hair equally close to the skull in every view. In profile, show the clipped side and nape around the unchanged ear. Keep the same receding temple shape in the front and three-quarter views. Preserve Chú Bảy's existing clean-shaven face, small eye ovals, age, skin tone and expression. The haircut is the only detail taken from the photos.

Limit the edit to the old and new hair footprints and their immediate edges. Where the smaller haircut exposes space formerly occupied by hair, restore the existing background or skin as appropriate. Preserve the skull and head scale, ears, face contour, neck, pose, green polo, trousers, shoes, left-hand bandage, right-hand water jug, lighting, background, spacing and framing. Return the full three-view sheet at its original 1536 × 1024 size.

Before finishing, compare with image 1. Confirm that only the hair changes and all three views show the same low buzz cut with closely clipped sides and nape.
```


## Prompt vòng 03 (cuối, đã duyệt)

# NPC_CHU_BAY — PROMPT_03

Vòng 03 · Đổi riêng tóc Chú Bảy sang kiểu ngắn chải lệch nhẹ, chân tóc lùi nhẹ ở hai góc trán và bạc vừa phải ở thái dương.

**Ảnh đính kèm.** `image(20261204-133043).png` — sheet vòng 02, ảnh duy nhất cần chỉnh.

```text
Edit the attached character sheet in place. Change only Chú Bảy's hairstyle in all three views. Give this 41-year-old delivery worker a plain, short, softly side-combed haircut with a slightly receded hairline and a little grey at both temples. Use the attached sheet as the source of truth for all other aspects of the character and layout.

Replace the buzz cut with a low, close-fitting shape. The top is just long enough to lie flat and sweep gently toward HIS RIGHT, with a subtle natural part on HIS LEFT. Keep the crown nearly as low as it is in the input. The sides are short and softly scissor-trimmed, with hair visible above each ear and a tidy nape. Give the front hairline a gently irregular curve that recedes slightly at both temples. Keep the center hairline close to its original height and leave the forehead open. The haircut should feel ordinary and unfussy. Avoid a razor-straight hairline, high fade, shaved sides, carved part, lifted quiff, spikes, and prominent wavy locks.

Keep the soft dark base and use one muted ash-grey accent at each temple, blended into the adjacent hair as a simple flat shape. The grey stays localized and subtle. Preserve the sheet's flat color treatment, soft contours and simplified shape language. Omit strands, speckles and glossy highlights.

Apply the same low crown, natural part, hairline recession and temple-grey placement to the leftmost three-quarter view, middle left profile and rightmost front view. The front view shows both temple accents, and the left profile shows the near accent only. Keep the original head placement, skull proportions, ears, face contour, eye ovals and expression. Convey his age through the haircut alone.

Confine changes to the hair and its immediate boundary, including only the tiny background or forehead areas revealed by the new outline. Preserve the poses, body proportions, skin tone, green polo, trousers, shoes, left-hand dressing, right-hand water jug, lighting, background, figure spacing and framing. Return the complete three-view sheet at the original 1536 × 1024 canvas size.

Before finishing, compare with the input at normal display size. All three views should show the same short, practical, lightly greying haircut. Check that the hair is the only change.
```
