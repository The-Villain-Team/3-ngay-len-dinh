# NPC_SLEEPY_COUPLE_Sleep: cặp đôi ngủ tựa nhau, ngồi chính diện, 1 sprite chung (PROPOSED)

- **Trạng thái:** user duyệt vòng 01 ngày 2026-12-11. Ảnh gốc ChatGPT (nền trong suốt) = `NPC_SLEEPY_COUPLE_Sleep.png` (= `fe-experiment\work\char_couple_sleep\GPT_01.png`).
- **Thiết kế:** bảng `NPC_SLEEPY_COUPLE_BOY_Sheet.png` + `NPC_SLEEPY_COUPLE_GIRL_Sheet.png`. Nam trái, nữ phải tựa vai TRÁI nam; tai nghe dây chung (nam tai TRÁI, nữ tai PHẢI) chẻ Y xuống điện thoại tay TRÁI nữ; nam ôm túi tote; mắt nhắm. Chi tiết "nam tựa má lên đầu nữ" ChatGPT không vẽ, user chấp nhận.
- **Đo:** sàn y ≈ 991; tâm chân nam x 616.5, nữ x 894 → cách 277.5 px; mặt nam rộng 196 px (bảng 202) → thang 0.97 × (944 px / 3.14 u) = **PPU 291.7**; hai hông cách 0.95 u (ghế cách 1.0 u, lệch 0.025 u mỗi bên).
- **Alpha:** alpha thật; "quầng" chỉ là màu trong pixel alpha 0 (~9.5k pixel alpha 1–25). Hậu kỳ: alpha ≤ 25 → 0, RGB của pixel trong suốt → 0.
- **PNG game:** `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_SLEEPY_COUPLE_Sleep.png` 596×893, PPU 291.7, pivot Custom (0.5122, 0.00672) = giữa hai ghế, đế giày; cỡ 2.04 × 3.06 u. Hậu kỳ bằng PowerShell/System.Drawing (máy này chưa có Pillow).
- **Ảnh đính kèm vòng 01:** 1 bảng nam · 2 bảng nữ · 3 `PLAYER_Sit.png` (mẫu cách vẽ ngồi).

## Prompt vòng 01 (đạt)
```text
Image 1 is the approved design sheet of a young man (the BOY); it also sets the pixel scale.
Image 2 is the approved design sheet of his girlfriend (the GIRL).
Image 3 is another approved character from the same game sitting in front view: use it ONLY as the example of how a seated front-view figure is drawn in this game (thighs, knees, lower legs, hands on an invisible seat). Do not copy that person.
Draw THE BOY and THE GIRL together in ONE image, both SITTING ASLEEP side by side on two invisible seats, seen from the FRONT, and give me the result as a PNG with a real transparent background.

MANDATORY RULES (follow them literally; do NOT guess, do NOT add anything that is not written here):
R1. Both characters keep EXACTLY their approved designs from images 1 and 2: same hair shapes and colors, same clothes, same colors, same proportions, same thin soft outline and flat soft shading, same small mitten hands. The ONLY additions are the shared wired earphones and the phone described below. Nothing else is added.
R2. Faces: because they are asleep, each eye is drawn as ONE short, soft, downward-curved closed-eye arc (a gentle "u" shape) in Ink #28252D, at the same place and about the same width as the open eye ovals in the sheets. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO "Zzz", NO sweat drops, NO symbols.
R3. Every color area is ONE perfectly flat, uniform fill. No blotches, speckles, glow, shine or gradients.
R4. No text, letters, numbers, logos or icons anywhere, including on the phone.
R5. Both characters are fully FRONT VIEW (bodies facing the viewer), like the front views in images 1 and 2. Only the heads and the girl's upper body tilt as described; hips, knees and feet face straight at the viewer.

LAYOUT AND SCALE
1. Canvas: landscape 3:2, 1536x1024, the same pixel scale as image 1: the BOY's head is exactly the same size as his head in image 1.
2. Floor line: the bottoms of all shoes and boots sit on one horizontal floor line about 40 px above the bottom edge of the canvas.
3. The BOY sits on the viewer's LEFT, the GIRL on the viewer's RIGHT. The centre of the boy's hips is about 150 px LEFT of the canvas centre, the centre of the girl's hips about 150 px RIGHT of the canvas centre (the two seat centres are about 300 px apart). The pair as a whole is centred horizontally. Do not crop or zoom; leave a small empty margin on every side.
4. Heights: the girl is about half a head SHORTER than the boy (if both stood up, she would be about 92% of his height); keep her own proportions from image 2.
5. Seat height: both sit on invisible seats whose top surface is 244 px above the floor line. NATURAL THIGHS, as in image 3: the thighs point straight at the viewer, so from the front they are seen end-on and almost hidden behind the knees; each knee reads only as the softly rounded top of its trouser leg, about the same width as the lower leg; NO bulging or ballooning thighs, no round blobs at the knees, nothing sticking out sideways at the hips; lower legs vertical, feet flat on the floor line. Do NOT draw the seats, a bench, a backrest or any furniture.

POSE
6. THE BOY (viewer's LEFT): asleep, sitting upright with his back against the invisible backrest, knees together, both feet flat on the floor. His plain Dusty Terracotta tote bag from image 1 stands upright on his lap, and he hugs it gently with both arms wrapped around it in front of his belly, both mitten hands visible on the front of the bag. His head tilts toward HIS LEFT (toward the viewer's RIGHT, toward the girl) and rests lightly with his cheek on the top of the girl's head. Shoulders relaxed and slightly dropped. Calm, peaceful.
7. THE GIRL (viewer's RIGHT): asleep, her hips on her own seat, her upper body leaning sideways toward HER RIGHT (toward the viewer's LEFT, toward the boy) so that her head rests on the boy's LEFT shoulder (the shoulder on the viewer's right side of his body). Her knees relaxed, about hip-width apart, both boots flat on the floor. Both hands rest in her lap; her LEFT hand (viewer's RIGHT) loosely holds a small plain dark phone #2E2A2C lying face-down on her thigh. Her open charcoal jacket, burgundy top, choker, teal under-layer of the hair and olive cargo pockets stay as in image 2.
8. Contact: her head sits on his shoulder and his cheek touches the top of her hair; the two characters overlap only there and at the sides of their arms. Draw them as one natural, cozy moment of a couple dozing on a train.

EARPHONES AND EARRINGS
9. One pair of plain small white wired earbuds #F2F0EC, shared: ONE earbud in the BOY's LEFT ear (the ear on the viewer's right side of his head, next to the girl) and ONE earbud in the GIRL's RIGHT ear (the ear on the viewer's left side of her head, next to the boy). From each earbud a thin white cable hangs down; the two cables join at one small white Y-split at about the height of the girl's chest, between them, and a single thin white cable runs from there down to the phone in her LEFT hand. The cables are thin, smooth and simple; no extra loops.
10. The GIRL's three small silver earrings stay ONLY on HER LEFT ear (the ear on the viewer's RIGHT, away from the boy), as in image 2. Her right ear has the earbud and NO earrings.
11. The boy has no other accessories. The girl has no other accessories than in image 2 plus the phone.

TRANSPARENCY
12. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any color.
13. No background halo around the outline; every gap that shows background is fully transparent: between arms and bodies, between the legs, under the thighs, and inside any gap between the two characters.
14. Both characters fully opaque, including the light parts: the cream T-shirt, the off-white shoes and the white earphones.
15. Nothing added: no seat, no shadow under the characters, no glow, no border, no text, no watermark. Use the image tool; do not write or run code.

Before you finish, check each point and fix the image if any fails: (a) the boy is on the viewer's LEFT and the girl on the viewer's RIGHT, and her head rests on his shoulder; (b) both have closed-eye arcs only, no eyebrows, no mouth; (c) the earbuds are in his LEFT ear and her RIGHT ear, the two ears that face each other, joined by thin white cables to the phone; (d) her earrings are only on her left ear (viewer's right); (e) bodies, hips, knees and feet face the viewer, thighs not bulging, all feet on one floor line; (f) the tote bag is in his arms on his lap; (g) both designs match images 1 and 2 exactly; (h) the background is truly transparent with no checkerboard.
```
