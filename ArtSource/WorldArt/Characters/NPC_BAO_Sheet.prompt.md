# NPC_BAO_Sheet: bảng thiết kế Báo (NPC_BAO)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-03 (vòng 05). Dùng làm ảnh tham chiếu cho dáng của Báo. Chưa làm sprite từng dáng.
- **Ảnh gốc:** `NPC_BAO_Sheet.png` (bản tải về từ ChatGPT, 1536×1024, chưa hậu kỳ; nháp `GPT_05.png` ở `fe-experiment\work\char_bao\`).
- **Mẫu prompt:** M4 trong `fe-common/PROMPT_EXAMPLES.md`.
- **Nguồn:** `CHARACTERDOCS.docx` (nhân vật 1), `Data/Investigate/BAO.json` (quần áo, băng dán mặt, đồng hồ), `Data/Dialogue/D1_BAO_*.json`.

## Ảnh đã đính kèm (đúng thứ tự)
1. `ArtSource/_Reference/REF.png`
2. `ArtSource/_Reference/WorldArt/Character_REF.png`
3. `Ref_Watch.png` (ảnh vòng đeo tay do user cung cấp, chỉ lấy kiểu dáng; ở `fe-experiment\work\char_bao\`, chưa đưa vào repo)

## Đầu vào user (template đã duyệt)
# INPUT — Báo (NPC_BAO) — template đã duyệt 2026-12-03
(Claude đề xuất, user duyệt: vibe khoe mẽ; có băng đô; băng dán má TRÁI... xem dưới; đồng hồ tay TRÁI)

A. Báo · nam · người trẻ 22–25 (người lớn) · người xin ghế, nói dối chạy marathon · đồ chạy bộ nhìn "chuẩn dân thể thao"
B. Khoe mẽ, tự tin quá đà, ra vẻ dân chạy bộ · gầy khỏe, hơi cao · ưỡn ngực, cằm hất nhẹ, chống hông (dáng game; sheet thả tay)
   Silhouette: tóc dựng chỏm + băng đô + dáng ưỡn ngực chống hông
C. Tóc đen ngắn dựng phía trước thành vài mảng bo tròn, ôm đầu · băng đô ngang trán (màu kem) · da sáng hồng hào · mắt chấm,
   1 miếng băng dán trên má · áo thun thể thao ôm vừa cam hổ phách, khối xanh đêm chéo ngang ngực, viền cổ/tay xanh đêm ·
   short chạy bộ xanh chàm, sọc xanh nhạt hai bên · giày chạy trắng ngà đế hồng nhạt · chỉ đồng hồ, không phụ kiện khác
D. Điều tra: quần áo (mới, đẹp) · băng dán má · đồng hồ tay TRÁI (mặt tròn tối, chỉ vạch, dây xanh đêm; thấy rõ ở góc 3/4). Cùng độ nổi.
E. Ấm, tươi, sáng chói hơn người xung quanh · cam hổ phách + xanh đêm/chàm
F. Không trẻ con/thiếu niên, không cơ bắp, không chữ/logo/số, không kính
Quyết định user: 1 vibe khoe mẽ ĐÚNG · 2 băng đô CÓ · 3 băng dán ở MÁ · 4 đồng hồ TAY TRÁI.


## Lịch sử vòng (mỗi vòng giữ nguyên vòng trước, chỉ thêm)
1. 01: bảng thiết kế theo template (dựa M1); đồng hồ tròn.
2. 02: đổi đồng hồ tròn thành vòng đeo tay sức khỏe kiểu chạy bộ (ảnh 3 Ref_Watch.png). Lỗi: màn hình dựng dọc, có chân mày.
3. 03: thêm khối MANDATORY RULES, mô tả chi tiết, hướng màn hình NGANG, cấm chân mày/tóc rủ trán, màu phẳng đều.
4. 04: thêm R8, tay phải ở góc 3/4 lộ đủ bàn tay (không bị thân che).
5. 05: thêm AGE LOOK + R9 (tuổi 22–25, không như học sinh), R10 SYNC, R11 PHYSICAL REALISM, VIEW VISIBILITY, câu tự kiểm tra. **Vòng này được duyệt.**

## Prompt cuối cùng (vòng 05)
```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is a photo of a fitness-tracker band, used ONLY as the shape reference for the band Bao wears.

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those two characters: a grown adult in his early twenties, drawn at the same scale and with the same body template as the girl, NOT a child, NOT a teenager, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The skin between the headband and the eyes is plain smooth skin.
R3. No strand of hair may hang in front of the headband, over the forehead or over the eyes. Hair exists only above the headband, and around and behind the ears.
R4. The tracker band follows the orientation rule below exactly. Wherever the screen is visible it is HORIZONTAL (wider than tall). Never draw it upright along the forearm.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character: same hair shape, same headband, same shirt band, same shorts, same shoes, same tracker band, same bandage, same proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same hair shape, headband, shirt, chest band, shorts, stripes, shoes, tracker band, bandage, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the headband, eyes, shoulders, shirt hem, shorts hem, knees, wrists, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would be visible from that side is drawn; a detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body, or turned away from the viewer) must stay hidden or be seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8 (his right hand in view 1 is shown fully).
R9. AGE: Bao must read at first glance as a young working adult of about 23 years old: clearly older than the seated boy in image 2 and clearly NOT a schoolboy or teenager. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, beard, realistic anatomy or any detail not listed. Do not change anything else.
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and fully readable as a hand, exactly like his left hand: the same mitten-hand shape, the same size, and the same soft crease line that separates the fingers from the palm, fully drawn and NOT covered or cut off by the shirt, the torso or the shorts. His right arm hangs straight down slightly apart from the body so that the whole right hand shows clearly beside the hip, with a small gap of background or leg visible between hand and torso. His right hand must not look missing, cut off or hidden. This changes ONLY the visibility of the right hand: do not redesign the hand style, and do not change anything else in the character, the colors or the other views.

CHARACTER "BAO" (keep this design exactly the same in every image):
- Person: young adult man in his early twenties, lean and fit but ordinary build (no muscle lines), slightly taller than the girl, skin Peach Skin #F5C0B1. Confident, showy posture: chest slightly out, chin slightly raised, both arms hanging relaxed at his sides.
- Face: two small solid dark oval eyes only (R2). No eyebrows, no nose, no mouth. One small skin-colored adhesive bandage on his LEFT cheek: a small rounded rectangle, slightly darker than the skin, placed on the cheek below the eye, with a tiny pad in the middle, no text.
- Hair: short black hair, soft rounded masses. The front is pushed up into 4 or 5 short soft rounded tufts that point up and slightly forward, all sitting ABOVE the headband (R3). The sides are short, tucked above and around the ears, and the back is short. The hair hugs the head and is not wider than the head; the tufts rise only a little above the head. No long fringe, no strands over the forehead.
- Headband: one thin sports sweatband in Warm Cream #F8E2D2 wrapping around the forehead horizontally, fully visible, sitting low on the forehead just above the eyes with plain skin between it and the eyes. Flat plain band, no pattern, no text, no knot.
- Shirt: fitted short-sleeve running tee in Warm Amber #F4BE8A, clean and new. One single diagonal band in Night Blue #343C74 crossing the chest from the shoulder down to the opposite side of the waist, plain color band with straight edges. Collar trim (round neckline) and the two sleeve-cuff trims also in Night Blue #343C74.
- Shorts: knee-length running shorts in Deep Indigo #2D346C with a thin Soft Blue #A9C3E8 stripe running down the outer side of each leg.
- Shoes: clean running shoes in off-white #FFF1E6 with Soft Rose #D77A91 soles, looking brand new, small and simple.
- Tracker band (his only accessory) on his LEFT wrist: a slim fitness-tracker band for runners, NOT a round watch, with the same kind of shape as the band in image 3 but redrawn in the flat simple style of image 2, small and not a photo. Details: a narrow rubber strap in Night Blue #343C74 wraps once around the wrist and shows as a horizontal band across the wrist; on the outer side of the wrist sits a small rounded-rectangle screen with a thin light grey-silver frame, the screen very dark navy, showing only two or three short simple light-blue horizontal bars (no digits, no icons). ORIENTATION: the long side of the screen runs HORIZONTALLY around the wrist, across the width of the wrist (perpendicular to the forearm), the same direction as the strap; the screen is about twice as wide as it is tall. In image 3 the band is photographed upright, but on Bao's hanging arm it must be turned so the screen lies horizontally across the wrist. A tiny strap buckle only. Do not copy the photo's text, numbers, icons, glare or shading.
- AGE LOOK (these shapes make him read as about 23, not as a teenager; keep the flat simple style of image 2, no realism):
  * Face: a slightly longer and narrower soft oval than the seated boy's round face, with a visible but soft jawline and a slightly squarer chin. No plump round cheeks. The lower half of the face is a little longer.
  * Eyes: still two solid dark ovals, but slightly smaller than the seated boy's eyes, with more space between them, set at the middle height of the face (not low on the face). A calm, confident look, no big childlike eyes.
  * Ears: small.
  * Neck: clearly visible, slightly longer and thicker than the girl's neck.
  * Shoulders: broad and straight, clearly wider than the head (about one and a half head-widths), with the chest slightly filled out.
  * Torso and legs: a longer torso and longer legs than the seated boy; the whole figure is about half a head taller than the girl. The tee fits his shoulders and chest well, not oversized, with the sleeves ending at mid upper arm.
  * His head is a little smaller in proportion to his body than the seated boy's head, while staying inside the same head-to-body template as the girl.
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; both fully visible in the views as described in R8.
- Tracker band, bandage and outfit are subtle, no more noticeable than the other clothing details. No other accessories (no bag, no medal, no race number, no glasses, no necklace, no second watch).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere (the chest band is a plain color band, no writing).

TASK: A character reference sheet of Bao on a plain flat light-grey background, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping, standing with both arms hanging at his sides:
1) three-quarter view facing the viewer's LEFT (tracker band on his LEFT wrist and bandage on his LEFT cheek both visible; BOTH hands fully visible with their crease lines, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (tracker band visible, screen horizontal across the wrist),
3) front view (tracker band on the wrist on the viewer's RIGHT side, bandage on the cheek on the viewer's RIGHT side, because that is his left; the screen is seen edge-on here, see VIEW VISIBILITY).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): his left cheek with the bandage, left eye and right eye (the far eye slightly narrower), headband, left ear, the left wrist's outer side with the tracker screen fully visible, the chest band, the left stripe of the shorts; his right hand shown fully per R8. The back of the head and the far (right) cheek are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, ONE ear, the left cheek with the bandage in profile, the tracker band on the left wrist seen from the side with the screen horizontal, the left arm in front, the left stripe of the shorts, the chest band seen only where it crosses the near side of the torso. His right arm, right hand, right cheek, right eye and the far stripe are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes, both ears, the bandage on his left cheek (on the viewer's RIGHT), the full headband, the full chest band, both sleeve cuffs, both outer stripes of the shorts, both shoes. His left wrist hangs at the viewer's RIGHT with its outer side turned away from the viewer, so the tracker screen faces sideways and is seen only edge-on as a thin dark sliver with the strap around the wrist; do NOT draw the full screen face here. The right hand shows its normal hand shape.
Identical hair, headband, outfit, tracker band and bandage in all three, except for what is naturally hidden as listed above. No props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows and no hair over the forehead; (b) tracker screen horizontal wherever it is visible, and seen edge-on in the front view; (h) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far-side eye, ear, arm or stripe in the side view); (c) all flat colors uniform with no spots; (d) bandage on his left cheek; (e) no extra items; (g) he reads as a young working man of about 23: longer narrower face, small eyes at mid-face, visible neck, broad shoulders, long torso and legs, not a teenager; (f) in view 1 his right hand is fully visible with its crease line like the left hand, not hidden by the body.
If the proportions still differ from image 2, I will ask you to redo it, so match image 2's body proportions first.
```

## Ghi chú
- Ghi nhận khi duyệt: màn hình vòng đeo tay ở góc chính diện chỉ thấy mép mỏng (đúng thực tế, vì nằm ở mặt ngoài cổ tay).
- Chưa đo khuôn người so với `Character_REF.png` (KT/PC bằng số); chưa hậu kỳ (tách nền, cắt, pivot).
- Chiều cao nhân vật trong game (`SKILL.md` §2.2) chưa chốt; khi làm sprite thì hỏi lại.