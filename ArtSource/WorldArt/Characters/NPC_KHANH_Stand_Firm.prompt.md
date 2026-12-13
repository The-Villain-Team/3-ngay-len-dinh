# NPC_KHANH_Stand_Firm — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: "Không!" (p5).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_S2.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13.
- **Ảnh gốc:** `NPC_KHANH_Stand_Firm.png` (= `fe-experiment\work\expr_round2\GPT_KHANH_S2.png`). Sprite dáng gốc: `NPC_KHANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 816×1482.
- **Unity:** PPU **511.65** (đầu khớp sprite gốc); pivot Custom (0.5711, 0.00405).

## Prompt (PROMPT_PROPOSAL.md)

## KS2. Khánh đứng — "Không!" dứt khoát (p5) → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_KHANH_S2.png`

Đính: như KS1.

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: firm and urgent, interrupting: "No!"
1. Eyes: the same dark ovals inside the glasses, wide open, looking toward the viewer's left. Eyebrows: two short thick strokes in the hair colour, straight and pulled down slightly toward the nose (determined, not angry).
2. Arms and hands: the phone is put away and NOT visible. The arm on the viewer's LEFT (the front arm) is stretched straight out toward the viewer's left at chest height, the mitten hand open with the palm facing forward (a "wait, stop" gesture). The other hand holds the SAME pink bouquet in kraft paper low at his side, SAME size as in image 1, with the silver watch tight on that LEFT wrist.
3. Head and body: one step forward: the front foot (on the viewer's left) moved a little forward, upper body leaning toward the viewer's left.
4. Extra mark: one short pale yellow (#F4BE8A) emphasis burst (three tiny straight strokes) beside his head on the viewer's left.
5. Shoes on the same floor line as image 1.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the extra mark, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes and the silver watch tight on his LEFT wrist right next to the hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, the stretched hand included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the kraft paper wrapping and the pink flowers.
14. Nothing added except the mark in point 4: no seat, no shadow, no glow, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no phone; front hand stretched toward the viewer's left, palm out; bouquet in the other hand, same size; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; real transparent background.
```
