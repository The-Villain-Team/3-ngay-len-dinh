# NPC_KHANH_Stand_Kneel — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: quỳ một gối, chìa bó hoa + hộp nhẫn mở (kneel_*); thay greybox ép dẹt.
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_S3_nodrop.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: thêm móc nhẫn cùng lúc chìa hoa; bỏ giọt mồ hôi → Claude xoá bằng script (GPT_KHANH_S3_nodrop.png).
- **Ảnh gốc:** `NPC_KHANH_Stand_Kneel.png` (= `fe-experiment\work\expr_round2\GPT_KHANH_S3_nodrop.png`). Sprite dáng gốc: `NPC_KHANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 877×1214.
- **Unity:** PPU **510.54** (đầu khớp sprite gốc); pivot Custom (0.5177, 0.00577).

## Prompt (PROMPT_PROPOSAL.md)

## KS3. Khánh quỳ một gối, chìa hoa + mở hộp nhẫn ("Hãy lấy anh nhé, Minh Anh.") → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_KHANH_KNEEL.png`

Đính: như KS1. (Thay cho "quỳ" greybox đang ép dẹt sprite.)

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, now KNEELING ON ONE KNEE to propose marriage, as described below. Give me the result as a PNG with a real transparent background.

POSE: proposing on one knee
1. Legs: he kneels on one knee, seen from the side, facing the viewer's LEFT. The FRONT leg (on the viewer's left) is bent at a right angle: the foot flat on the floor, the knee pointing up toward the viewer's left. The BACK leg (on the viewer's right) has the knee resting on the floor, the lower leg lying flat behind him, the toe of the shoe touching the floor. Both shoes and the back knee sit on ONE straight floor line at the bottom.
2. Arms and hands: the phone is put away and NOT visible. BOTH arms reach forward toward the viewer's left at the same time:
   (a) the arm on the viewer's LEFT (the front arm) holds out a small OPEN ring box at chest height: a little burgundy (#9C3C5C) box about half the size of his hand, its lid open upward, showing one small gold (#E8B44C) ring with one tiny white sparkle;
   (b) the other arm holds out the SAME pink bouquet in kraft paper, a little higher and behind the ring box, the flowers pointing toward the viewer's left. The bouquet is the SAME size as in image 1: the cluster of pink flowers about as wide as his face. The silver watch stays tight on his LEFT wrist (the bouquet hand).
3. Head and body: back straight, head tilted up toward the viewer's left (looking up at the woman he proposes to).
4. Eyes: the same dark ovals inside the glasses, each with one tiny white highlight dot, looking up toward the viewer's left. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (hopeful, nervous).
5. Extra mark: a soft rose (#D77A91) blush patch on each cheek below the glasses, and one small light-blue (#A9C3E8) sweat drop with a thin darker blue outline beside his head on the viewer's right.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes and the silver watch tight on his LEFT wrist right next to the hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head EXACTLY the same size as in image 1 (kneeling makes the figure shorter, NOT smaller). Portrait canvas 1024x1536, the figure centred horizontally, the floor line (front shoe, back knee, back shoe) near the bottom with a small margin. Nothing cropped, the outstretched hands, ring box and bouquet included.
10. Same view as image 1: three-quarter / side view, body and face turned toward the viewer's LEFT. Do not mirror the character.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between the arms and the body, between the two arms, under the bent front knee, between the legs.
13. The character fully opaque, including the kraft paper wrapping, the pink flowers, the ring box and the ring.
14. Nothing added except the marks in point 5: no floor, no seat, no shadow, no glow, no hearts, no petals, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: kneeling on one knee facing the viewer's left; open ring box in the front hand AND bouquet in the other hand, both held out at the same time; no phone; head the same size as in image 1; no mouth and no nose; mitten hands; real transparent background.
```
