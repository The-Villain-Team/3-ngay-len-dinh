# NPC_BAO_Stand_Arrogant — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** kiêu ngạo sau lựa chọn "Ngầu..." (node praise_2).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_BAO_B3.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13.
- **Ảnh gốc:** `NPC_BAO_Stand_Arrogant.png` (= `fe-experiment\work\expr_round2\GPT_BAO_B3.png`). Sprite dáng gốc: `NPC_BAO_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 471×1493.
- **Unity:** PPU **496.77** (đầu khớp sprite gốc); pivot Custom (0.4002, 0.00402).

## Prompt (PROMPT_BAO.md)

## B3. Kiêu ngạo → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_BAO_B3.png`

Thoại (sau khi NVC chọn "Ngầu..."): "Haha, cũng ít thôi em. Có 30 km thôi mà."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: arrogant, looking down on someone, smug and superior
1. Eyes: half-closed, heavy-lidded: each eye is a dark oval with its top third cut off by a straight lid line, looking DOWN toward the viewer's left. Eyebrows: two short thin eyebrow strokes in the hair colour, one raised higher than the other, just under the headband.
2. Arms and hands: arms folded tightly across his chest, both mitten hands tucked under the opposite upper arm; the smartwatch on his LEFT wrist stays visible on top of the folded arms.
3. Head and body: chin lifted very high and head tipped back so he looks down his face; one shoulder pushed back; weight on the back leg, upper body leaning slightly back.
4. Extra mark: one small four-point sparkle in pale yellow (#F4BE8A) beside the top of his head, on the viewer's right.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue, no smirk line. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the cream headband, spiky dark hair, cheek bandage, orange T-shirt with navy trims, navy crossbody strap, navy shorts with the light stripe, the smartwatch on his LEFT wrist and the cream shoes.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The smartwatch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between the arms and the body, between the legs.
13. The character fully opaque, including the light parts: the cream headband, the bandage and the cream shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; half-closed eyes looking down; chin high; arms folded; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
