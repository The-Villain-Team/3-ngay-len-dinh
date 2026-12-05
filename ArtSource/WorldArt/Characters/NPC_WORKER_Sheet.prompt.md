# NPC_WORKER_Sheet: bảng thiết kế Anh công nhân (NPC_WORKER)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_03.png`, sau hai vòng tinh chỉnh băng bó; thay bản vòng 02 đã duyệt 2026-12-04). Dùng làm ảnh tham chiếu cho dáng của anh công nhân. Chưa làm sprite từng dáng. PROPOSED (mã màu, màu mũ vàng ocher, thước dây đỏ gạch, bên TRÁI/PHẢI của băng và túi do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_WORKER_Sheet.png` (bản `GPT_03.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `GPT_01..03.png`, `PROMPT_01..02.md`, `NPC_WORKER_PROMPT_TINH_CHINH_BANG_BO.md` và bản `_02` ở `fe-experiment\work\char_worker\`; bản vòng 02 vẫn là `GPT_02.png`).
- **Mẫu prompt:** M4 trong `fe-common/PROMPT_EXAMPLES.md`, thêm khối BUILD/VIBE riêng (`CHARACTER_STYLE.md` §2A.6b) và R12 (bảng đồng bộ 3 góc).
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 3), `Data/Investigate/WORKER.json` (áo lao động bụi xi măng, băng gạc), `Data/Dialogue/D1_WORKER_*.json`.
- **Tinh chỉnh 2026-12-05 (user chọn):** chỉ đổi **băng chân PHẢI**: từ băng gạc quấn thường thành băng **cũ, bẩn, quấn cẩu thả, hơi đáng ngờ** (nhiều dải chồng lệch, một đầu sờn nhét vào, băng keo trầy bong một góc, vệt bụi xám nâu rõ). Phần còn lại giữ nguyên. Khớp ý băng trông đáng ngờ nhưng thật ra tự băng cho đỡ tốn tiền.
- **Lệch dữ liệu:** tài liệu "bị thương ở tay và băng bó ở chân" ≠ thoại/JSON (chỉ một chân; tay vịn thanh nắm) → chỉ chân PHẢI có băng, tay không băng. JSON không nói bên; chọn PHẢI.

## Mô tả đã duyệt
Công nhân công trường ~30–35, vạm vỡ thân hộp (cao ngang cô gái REF, rộng hơn Báo), vibe mệt mỏi chân chất. Mũ bảo hộ vàng ocher trơn; tóc húi cua chỉ lộ vệt mỏng; áo lao động xanh rêu xắn tay có mảng bụi xi măng, rách nhẹ ở lai áo và cổ tay; quần kaki nâu rách nhẹ ở đầu gối TRÁI; ống chân PHẢI xắn lên để lộ băng gạc quấn thường (không nơ/nút) có 1 mẩu băng keo; thước dây đỏ gạch móc ở miệng túi hông TRÁI; giày bảo hộ nâu sờn. Chân phải bước nhích lên nửa bước ở cả 3 góc.

## Ảnh đã đính kèm (đúng thứ tự)
1. `ArtSource/_Reference/REF.png`
2. `ArtSource/_Reference/WorldArt/Character_REF.png`
3. `ArtSource/WorldArt/Characters/NPC_BAO_Sheet.png` (chỉ để thấy cùng phong cách; phải khác Báo)
4. `ArtSource/WorldArt/Characters/NPC_QUAN_Sheet.png` (chỉ để thấy cùng phong cách; phải khác Quân)

## Đầu vào user (template đã duyệt)
# INPUT — Anh công nhân (NPC_WORKER) — template đã duyệt 2026-12-03 (PROPOSED, user chọn: 30–35 / ĐỘI mũ bảo hộ / THƯỚC DÂY đỏ gạch móc túi hông TRÁI (vòng 02: thay găng, vì găng không nhận ra được) / chân PHẢI / quần áo hơi rách)

A. Anh công nhân · nam · 30–35 (pha hàng "người trẻ đi làm" + "trung niên" §2A.6, PROPOSED) · người xin ghế Ngày 1, dân công trường, tự băng chân cho đỡ tốn tiền
B. Chân chất, mệt mỏi, thật thà, hơi lém khi cười, khổ cực; KHÔNG đáng thương kiểu kịch, không bẩn ghê, không võ sĩ cơ bắp, không đẹp trai gọn gàng
   Vạm vỡ chắc nịch: thân hộp, vai rộng hơi xuôi, bụng đầy nhẹ, tay to dày, chân dày; cao NGANG cô gái REF (thấp hơn Báo ~nửa đầu), bề ngang ~1.5 lần Báo; dồn sức sang chân trái
   Silhouette: MŨ BẢO HỘ vàng cháy nắng + thân hộp rộng + thước dây đỏ gạch ở túi hông + ống quần chân phải xắn có cục băng
C. Mũ bảo hộ vàng ocher bạc màu (che tóc; húi cua chỉ lộ viền mai tóc ngắn ở thái dương, 2 tai lộ) · da ngăm cháy nắng · mắt chấm nhỏ hơi xệ (nghiêng nhẹ) ·
   áo lao động xanh rêu bạc màu, xắn tay, dính vài mảng bụi xi măng xám trắng, RÁCH nhẹ (lai áo + 1 cổ tay sờn) ·
   quần kaki nâu đất, ống rộng, RÁCH nhẹ 1 chỗ ở đầu gối TRÁI, ống chân PHẢI xắn lên gần đầu gối · giày bảo hộ nâu sẫm sờn dính bụi ·
   thước dây cuộn đỏ gạch móc ở miệng túi hông TRÁI · băng gạc quấn cẳng chân PHẢI (ngà ngả, dày mỏng không đều, KHÔNG nơ/nút/đuôi, đầu băng giấu dưới vòng cuối + 1 mẩu băng keo; không máu)
D. Điều tra (cùng độ nổi): áo lao động (bụi xi măng) · băng gạc chân PHẢI. Băng phải thấy ở góc chính diện + 3/4 (chân phải bước nhích lên nửa bước để lộ), góc sau không thấy.
E. Trầm, đất, xỉn: xanh rêu + nâu đất + xám xi măng; điểm nhấn: mũ vàng ocher, băng ngà, thước dây đỏ gạch. Khác Báo (cam/xanh đêm, tươi) và Quân (tím xám/hồng).
F. Không chữ/logo/số (kể cả trên mũ và thước dây), không máu, không găng, không búa, không nạng/gậy, không balo, không kính, không khăn, không trẻ con
Quyết định user: tuổi 30–35 · ĐỘI mũ bảo hộ (không còn tóc húi cua nhìn rõ; tóc chỉ lộ ít) · THƯỚC DÂY đỏ gạch móc túi hông TRÁI (vòng 02: thay găng, vì găng không nhận ra được; thay khăn vắt cổ) · băng chân PHẢI · quần áo hơi rách để tăng độ khổ cực.
Lệch dữ liệu: tài liệu "bị thương ở tay + băng ở chân" → thoại/JSON: chỉ một chân có băng, tay vịn thanh nắm (coi "tay" trong tài liệu là nhầm). JSON không nói bên; chọn PHẢI (PROPOSED).
Màu mũ vàng ocher #CFAE45 là đề xuất của Claude (user chưa chốt màu mũ).

Cập nhật 2026-12-04 (sau GPT_01, user: thiết kế ổn): (1) băng gạc KHÔNG nơ/nút, chỉ quấn thường; (2) găng nhìn không ra → thay bằng thước dây đỏ gạch (búa bị user loại: 'ko ai nhét búa vào túi').

## Lịch sử vòng
- **Vòng 01 (GPT_01):** user: thiết kế ổn. Sửa 2 chỗ: (1) băng gạc bị vẽ thành NƠ do dòng "nút thắt to + 2 đuôi" → bỏ nút/nơ/đuôi; (2) găng tay nhét túi quá nhỏ, không nhận ra → thay bằng vật khác. Claude thử búa nhổ đinh, user loại ("ko ai nhét búa vào túi") trước khi vẽ → chọn thước dây đỏ gạch móc ở miệng túi.
- **Vòng 02 (GPT_02):** user DUYỆT.

## Prompt cuối (vòng 02)
```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached images 3 and 4 are already approved character sheets of two other characters, Bao and Quan, shown ONLY so you can see that the same drawing style and body template must be used. The new character must NOT look like Bao (tall, lean, orange sportswear) and must NOT look like Quan (short, fat, hunched, purple hoodie).

Draw a new character in EXACTLY the same style as the two characters in image 2 (and the same as Bao and Quan in images 3 and 4). Copy them as closely as possible:
- the same body proportions style (head size vs shoulders, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same rendering
He must look like he belongs in the same game and the same scene as those characters: a construction worker of about 32, drawn in the same flat style and with the same head and hand style as the girl, but with his OWN broad, sturdy build described in the card (NOT the girl's body template, NOT Bao's body, NOT Quan's body), NOT a small child, NOT a student, NOT an old man, NOT more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO stubble, NO wrinkle lines, NO lines or strokes above the eyes. The hard hat rim sits clearly ABOVE the eyes with plain smooth skin between the rim and the eyes.
R3. Hair is hidden by the hard hat: only a thin strip of very short dark hair is visible at each temple and above the ears, and a thin strip at the nape. No bangs, no strands, no tufts anywhere. Both ears are visible. Nothing covers the eyes.
R4. The strap of any visible item and the bandage follow the orientation rules in the card; the bandage wraps around the lower leg as horizontal-ish bands that follow the leg shape.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin, hat or hair. The cement dust marks on the shirt and the small tears are the ONLY deliberate extra shapes: each is a clean, clearly outlined flat shape in one flat color, never noise or texture.
R6. All three views show the identical character: same hard hat, same face, same shirt with the same dust marks and the same tears, same trousers with the same tears, same tape measure, same bandage, same shoes, same proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere, including on the hard hat, the shirt, the tape measure (no numbers, no tick marks) and the bandage.
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and readable as a hand, exactly like his left hand: the same mitten-hand shape, the same size, and the same soft crease line that separates the fingers from the palm, NOT hidden by the shirt, the torso or the trousers. His right arm hangs slightly apart from the body so that the whole right hand shows beside the hip, with a small gap of background between hand and torso. Do not redesign the hand style.
R9. AGE AND LOOK: he must read at first glance as a tired, sturdy construction worker of about 32 to 35, clearly not a child, not a student and not an elderly man. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, realistic anatomy or any detail not listed.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same hat, shirt, trousers, tape measure, bandage, shoes, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the hard hat, eyes, shoulders, shirt hem, wrists, tape measure and pocket, knees, bandage, trouser hem, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would be visible from that side is drawn; a detail that would really be hidden from that angle (behind the body, behind an arm or leg, on the far side of the head or body) must stay hidden or be seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exceptions are R8 and the half-step of the right leg described in the card.
R12. SYNC CHECKLIST, the same fixed design in every view, nothing may change between views except what rotation hides: (1) HARD HAT: same dusty ochre-yellow dome with the same single low ridge along the top from front to back, same short brim at the front, same size, same height above the eyes in all views, plain, no text or logo. (2) EYES: same two small slightly drooping ovals, same size, same height on the head in all views, correctly placed per view (front: symmetric about the centre line, both at the same height; three-quarter: shifted toward the facing side, far eye narrower; side: one eye near the front edge of the face). (3) BODY: same broad boxy torso, same slight belly (front: wide and square; side: gently rounded in front; three-quarter: in between), same arm thickness, same leg thickness. (4) SHIRT: same rolled sleeves, same cement dust marks in the same places (chest and shoulders), same two tears (hem and one cuff). (5) TROUSERS: same khaki trousers, same small tear at the LEFT knee, the RIGHT leg rolled up to just below the knee in every view. (6) BANDAGE: same bandage on the RIGHT lower leg, same length, same crooked uneven wraps, same single strip of tape, NO knot and NO bow anywhere. (7) TAPE MEASURE: same brick-red tape measure clipped on the LEFT hip pocket edge, same size, same height, same short steel strip poking out. (8) Same outline thickness and same colors everywhere. If any of these differs between views, fix it before finishing.

CHARACTER "WORKER" (keep this design exactly the same in every image):
- Person: adult man, a construction worker of about 32 to 35. VIBE (the most important thing): tired but friendly, honest, hardworking, thrifty to the point of bandaging his own leg, a man who looks hard-up and worn out but still ready to give a small laugh. He is NOT handsome, NOT clean-cut, NOT tragic, NOT begging, NOT scary, and NOT a muscle-bound fighter. This vibe is shown ONLY with the flat-style tools listed in this card (build, posture, eye shape, worn faded clothes, small tears), never with realistic details. BUILD (his own body, NOT the girl's template, NOT Bao's, NOT Quan's): BROAD, sturdy and solid: a boxy thick torso with wide shoulders that slope slightly, a slightly full belly, thick upper arms and forearms, thick strong legs. His height is about EQUAL to the girl in image 2 (the top of his hard hat is at about the same height as the top of her head), roughly half a head SHORTER than Bao, noticeably TALLER than Quan; but his torso is about 1.5 times as wide as the girl's, wider than Bao's and narrower than Quan's belly width. No muscle lines, no joint lines. Posture: standing upright but tired, shoulders a little dropped, head slightly lowered, weight on his LEFT leg, the injured RIGHT leg taking little weight and placed a small half-step forward of the left leg with the knee very slightly relaxed (this half-step is in all three views), both arms hanging at his sides (the sheet uses hanging arms). Skin: tanned, sun-burnt Warm Tan #C99A74.
- Face: two small solid dark eyes only (R2), no eyebrows, no nose, no mouth, no bandage, no marks. Eye shape (this is how the tired friendly look is drawn): the eyes are small ovals, a little wider than tall, set at normal-to-slightly-wide spacing at mid-height of the face, each tilted very slightly downward toward the outer corner so he looks tired and kind, NOT sly, NOT angry. Eye POSITION must be physically correct in every view: in the FRONT view the two eyes are at the same height, symmetric about the vertical centre line of the face; in the THREE-QUARTER view the face is turned toward the viewer's LEFT, so the eyes sit shifted toward the left side of the face and the far (right) eye is a bit narrower and closer to the face edge; in the SIDE view there is one eye, placed near the front edge of the face at the same height. The face is a SQUARE face with a wide, firm, flat-bottomed jaw and a flat chin, plain cheeks (no blush, no stubble), the lower half of the face a little heavier than the upper half.
- Hard hat: a construction hard hat, worn on his head, in faded dusty ochre-yellow Ochre Yellow #CFAE45 with a slightly darker underside of the brim and a single low centre ridge in Dark Ochre #A88A2E. The hat is a smooth rounded dome with a short rounded brim at the front only, sitting level, its lower edge just above the eyes and covering the whole top of the head, the forehead and the upper ears' tops. It has no text, no logo, no stripes, no sticker and no chin strap. It looks old and a little scuffed, shown only by one or two small flat paler-ochre #E0C770 scuff shapes on the dome (clean flat shapes, see R5). The hat is the single brightest accent on him.
- Hair: Soft Black #2A2522, a very short buzz cut, almost entirely hidden under the hard hat (R3): only a thin strip of dark hair shows at each temple, a thin strip above each ear and a thin strip at the nape, in plain flat color. Both ears are visible below the hat, small and simple, in skin color.
- Shirt: a loose-fitting worn work shirt (plain button-less pullover cut, simple round collar) in faded Olive Green #6E7048, the sleeves ROLLED up to just below the elbow, with a simple thick roll shape at each sleeve end. It is a little too big, hanging to the hip, the hem uneven. CEMENT DUST: three or four clearly outlined, flat, soft-edged pale grey-white #CFCBBE shapes of different sizes on the upper chest, one shoulder and the lower front (like dust smudges; each a clean separate flat shape, no texture, no speckles). TEARS (he is poor and the clothes are old; keep them SMALL, only slightly torn, not ragged): (a) one small triangular notch torn out of the bottom hem on his LEFT side, showing a little flat Dark Olive #565838 behind it; (b) the cuff of one sleeve (his RIGHT sleeve roll) slightly frayed with two or three tiny pointed tips. No holes through the chest, no big rips, no patches, no stitches, no print, no pockets drawn.
- Trousers: loose heavy work trousers in Khaki Brown #8A6A4A, wide straight legs, plain, no pockets drawn except the LEFT hip pocket described under Tape measure. The RIGHT trouser leg is ROLLED UP in a thick roll to just BELOW the knee, so the whole right lower leg (calf and ankle) is exposed to carry the bandage. The LEFT trouser leg hangs down fully to the shoe top. TEAR: ONE small, slightly ragged tear on the LEFT knee of the left trouser leg, a small flat irregular patch about the size of a thumb through which a little Warm Tan #C99A74 skin shows; frayed bottom hem on the left leg with two or three tiny pointed tips. Nothing else is torn.
- Bandage (the investigation detail, must be clearly visible and equally noticeable as the cement dust): a self-wrapped gauze bandage around the lower part of his RIGHT leg (the calf), from just below the rolled trouser to just above the ankle, in dirty off-white Ivory Gauze #EFE6D2. It is wrapped in several wraps of UNEVEN thickness, slightly crooked, some wraps a little wider and some narrower, one wrap loosely overlapping the next so it looks home-made and clumsy. There is NO knot, NO bow, NO ribbon, NO loop, NO dangling tails and NO tied shape anywhere on the bandage: it is only plain wraps lying one over the other, drawn as flat slightly slanted bands. The loose end of the bandage is simply tucked flat under the last wrap, and is held there by ONE strip of tan tape #C9B58A about as long as the leg is thick, stuck across the bandage on the outer side of the leg. The bandage is plain: NO blood, NO red, NO stains, NO text, NO cross, NO pictures. It looks clumsy and odd, not clean or medical.
- Shoes: worn work boots in Dark Brown #4A3A2E with Pale Grey #B8AC98 soles, small and simple, scuffed look shown only as flat color (no texture, no laces drawn in detail, only a simple flat tongue shape). A little cement-dust pale grey #CFCBBE flat shape on the toe of each boot.
- Tape measure: a chunky builder's retractable tape measure, the normal kind every construction worker carries, clipped onto the top edge of the LEFT hip pocket of his trousers (on the viewer's RIGHT in the front view) by its small belt clip, hanging half inside and half outside the pocket, clearly recognisable at first glance. It is a thick rounded-square case about as big as his fist, in faded Brick Red #B5473A with a black rubber bumper edge #2E2A28 around the lower corners, a small silver round lock button on the top, and a short flat strip of the steel tape (Steel Silver #BFC4C9, about one finger long, with a small bent end tab) poking out of the slot at the front-bottom of the case. The case is drawn IN FRONT of the lower shirt hem, tilted very slightly outward. It is plain: NO numbers, NO tick marks, NO text, NO logo, NO brand, NO yellow tape. Size: clearly bigger than the pocket opening so it reads at a glance, and the same size in all views (see VIEW VISIBILITY). Nobody holds it.
- AGE LOOK (a tired construction worker of about 32 to 35, between a young working adult and a middle-aged man; flat simple style of image 2, no realism):
  * Face: SQUARE with a wide flat-bottomed jaw, the lower half of the face a bit heavy, not round, not oval, no cheek bulge, no wrinkle lines. Mature and tired, not a student, not a child.
  * Eyes: small, slightly drooping flat ovals, as described in Face, no extra lines.
  * Ears: visible, small, simple, in skin color below the hard hat.
  * Neck: short and thick, clearly visible below the jaw, with the round collar of the shirt around it.
  * Shoulders: broad and slightly sloping, about 1.7 head-widths wide, thick, slightly dropped from tiredness; the sleeves are rolled so the thick forearms and the mitten hands show.
  * Torso and legs: boxy thick torso, slightly full belly, thick strong legs; the whole figure about the same height as the girl, but clearly broader.
  * Overall: a sturdy, worn-out, honest working man, clearly different in build, height and vibe from Bao (tall, lean, fit, confident) and from Quan (short, fat, hunched, shifty).
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; both fully visible as described in R8 (nothing worn on them, no gloves).
- Cement dust, tears, bandage and tape measure are as noticeable as each other and as other clothing details, no more. No other accessories: no bag, no backpack, no headphones, no glasses, no scarf, no towel, no belt buckle, no other tool, no gloves, no hammer, no crutch, no cane, no second bandage, no bandage on the arms.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of the worker on a plain flat light-grey background, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping, standing with both arms hanging at his sides and the RIGHT leg a small half-step forward:
1) three-quarter view facing the viewer's LEFT (tape measure on the pocket on his LEFT hip, the left knee tear and BOTH hands fully visible with their crease lines, including his RIGHT hand on the viewer's left, per R8; the bandaged right lower leg visible),
2) pure side view facing the viewer's LEFT (only his LEFT side visible),
3) front view (the bandaged right lower leg on the viewer's LEFT; the tape measure on the pocket and the left knee tear on the viewer's RIGHT).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): the hard hat dome with its front brim and ridge, left eye and right eye (the far eye slightly narrower), the left ear, the thin hair strips, the shirt with the dust marks and the hem notch on his left side, the rolled sleeves, the left arm with the left hand, the right hand fully shown per R8, the tape measure clipped on the LEFT hip pocket, the left knee tear, the right trouser leg rolled up with the bandaged right lower leg with its plain wraps and strip of tape (no knot), both boots. The right ear and the far cheek are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, the hard hat in profile with its front brim and ridge, the left ear, a thin hair strip, the left rolled sleeve and left arm, the dust marks on the near side only, the hem notch on his left side, the tape measure clipped on the LEFT hip pocket on the near side (seen from the side as a thick rounded rectangle), the left knee tear on the near leg, the right leg a half-step forward: its rolled trouser and bandage are seen where the right lower leg is visible past the left leg, with the strip of tape only if that side of the leg is visible at that angle. His right arm and right hand, the right ear, the far cheek and the far eye are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes, the hard hat with its front brim and ridge, both ears, the full round collar, the shirt with the dust marks, the hem notch (on the viewer's RIGHT), both rolled sleeves (the frayed cuff on his right sleeve = the viewer's LEFT), both hands, the tape measure clipped on the LEFT hip pocket on the viewer's RIGHT, the left knee tear on the viewer's RIGHT leg, the bandage with its plain wraps and strip of tape (no knot) on the viewer's LEFT lower leg (his right), both boots.
SYNC DETAILS (R12) must hold in all three views, see R12. Identical hat, shirt, trousers, tape measure, bandage and boots in all three, except for what is naturally hidden as listed above. No props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows, no stubble, no wrinkle lines; the hard hat rim sits above the eyes, the eyes are not covered; (b) the hard hat is plain: no text, no logo, no stripe, no chin strap; (c) all flat colors uniform with no spots, the dust marks and tears are clean separate flat shapes; (d) the bandage is on the RIGHT lower leg only, looks clumsy and home-made (uneven slanted wraps and one strip of tape), has NO knot, NO bow, NO ribbon, NO loop and NO tails, has no blood or red, and is clearly visible in views 1 and 3; (e) a brick-red retractable tape measure is clipped on the LEFT hip pocket edge, big enough to be recognised at a glance as a tape measure (rounded-square case, belt clip, short steel strip), with no numbers or text, in all three views, and there are no gloves and no hammer anywhere; (f) in view 1 his right hand is fully visible with its crease line; (g) first impression: tired, honest, hard-up but friendly working man, NOT handsome, NOT a student, NOT scary; clothes only slightly torn, not ragged; (h) the three figures have the same height as each other and the same feature heights, and nothing hidden is drawn (no far-side eye, arm or ear where it would be hidden); (i) he is clearly different from Bao and Quan when the colors are ignored: Bao is tall and lean with spiky hair, Quan is short and fat with a hood and cat ears, this man is broad and boxy at about the girl's height with a hard hat; (j) the only extra items are the cement dust, the small tears, the bandage, the tape measure and the hard hat scuffs; (k) every item of R12 holds, the right trouser leg is rolled and the right leg is a half-step forward in all views.
If the proportions still differ from image 2, I will ask you to redo it, so match image 2's drawing style and head and hand style first.
```

## Ghi chú
- Ghi nhận khi chấm GPT_02 (không chặn duyệt): thước dây khá nhỏ (nhận ra được nhưng nên to hơn nếu làm sprite); các mảng bụi xi măng thành mảng chữ nhật phẳng trông như miếng vá (vòng 01 là mảng tròn bầu); mắt góc 3/4 có nét mí hơi giống chân mày nhẹ; mũ có hai vệt sáng nhỏ (scuff đã yêu cầu). Chưa hậu kỳ (tách nền/cắt/pivot), chưa sprite từng dáng, chưa đo khuôn so với `Character_REF.png`.
- Chiều cao trong game chưa chốt (`SKILL.md` §2.2).

## Prompt tinh chỉnh băng bó (2026-12-05)

# NPC_WORKER — Tinh chỉnh băng bó

## Ảnh đính kèm

`image(20261205-032737).png` — sheet Anh công nhân ba góc, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view character sheet of the construction worker in place. Make exactly one localized change: make the existing bandage on his anatomical RIGHT lower leg look untidy, improvised and slightly suspicious. Keep it on the same leg, within the existing wrap area between the rolled trouser cuff and the top of the boot.

Rework the wrap lines into irregular overlapping strips of dull off-white cloth. Angle one strip noticeably across the front of the shin and let two others overlap unevenly, with one short frayed end tucked under the wrap. Keep the existing tan fastening tape, but set it slightly askew and lift one small corner. Add two small muted grey-brown dust smudges near the overlap. The crooked tape and uneven layers should give the impression that the wrap was put on in a hurry. Use the existing simple soft outlines and flat cel shading. No blood, exposed wound, hanging strips or additional accessories.

Use the same physical arrangement of cloth, tape, frayed end and smudges in all views. Show it clearly on the viewer's left in the rightmost front view and project the same wrap in the leftmost three-quarter view. In the middle left-facing profile, keep the wrapped leg partly hidden behind the nearer leg as in the input. Show only the portion of the wrap actually visible from that angle.

Limit changes to the bandage surface, tape and immediate cloth edges. Preserve the rolled trouser cuff, boot, leg shape, stance, face, helmet, clothes, pocket tool, colors, linework, background and layout. Return the complete sheet at the original 1536 × 1024 dimensions.
```


## Prompt tinh chỉnh băng bó 02 (cuối, đã duyệt)

# NPC_WORKER — Tinh chỉnh băng bó 02

Vòng 02 · Cho lớp băng cũ, bám bụi rõ và quấn cẩu thả hơn.

## Ảnh đính kèm

`image(20261205-033243).png` — sheet Anh Công Nhân sau vòng chỉnh băng bó đầu tiên, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached three-view construction worker sheet in place. Change only the existing bandage on his anatomical RIGHT lower leg. Make it visibly grimier, more worn and more haphazardly wrapped than in the supplied image, like old cloth reused and wound around his shin in a hurry.

Replace the two faint round spots with clearly readable, irregular patches of dry grey-brown dirt. Add one broader uneven smear across the middle fold and a darker band of ground-in dust along the lowest folds just above the boot. Use a slightly yellowed, dirty beige base for the cloth, leaving a few pale sections so the individual strips still read as a bandage. Concentrate grime at overlaps and edges. Use simple uneven color shapes with soft edges that match the sheet's flat cel shading. The dirt should be recognizable at normal sheet size.

Make the existing diagonal overlaps a little more uneven. Let one cloth edge bunch up under the next layer, with a short frayed tip still tucked in. Make the existing tan tape scuffed and let one corner peel slightly farther away, while keeping it attached. Preserve the overall wrapped silhouette and its height. Keep the effect dry and dusty, with no blood or exposed injury.

Show the same large smear, lower-edge grime, overlapping cloth and scuffed tape in the leftmost three-quarter and rightmost front views, following perspective. In the middle profile, add wear only to the parts of the same wrapped leg that are actually visible behind the nearer leg.

Limit the edit to the bandage and its tape. Preserve the rolled trouser cuff, boots, leg proportions, stance, face, helmet, clothing, pocket tool, background and layout. Return the full sheet at its original 1536 × 1024 dimensions.
```

