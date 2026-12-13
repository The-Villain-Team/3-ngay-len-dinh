# NPC_BAO_Stand_Angry — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** giận kìm nén sau lựa chọn "Không" (node refuse).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_BAO_B4_noblush.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13; user: bỏ má hồng → Claude xoá bằng script (GPT_BAO_B4_noblush.png).
- **Ảnh gốc:** `NPC_BAO_Stand_Angry.png` (= `fe-experiment\work\expr_round2\GPT_BAO_B4_noblush.png`). Sprite dáng gốc: `NPC_BAO_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 444×1475.
- **Unity:** PPU **489.76** (đầu khớp sprite gốc); pivot Custom (0.4718, 0.00475).

## Prompt (PROMPT_BAO.md)

## B4. Giận kìm nén → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_BAO_B4.png`

Thoại (sau khi NVC chọn "Không, tôi cũng mệt mà."): "À, không sao đâu. Anh hỏi thử thôi." — nói nhẹ nhưng rõ là đang giận (hài).

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: angry but holding it in, offended and sulking
1. Eyes: dark oval eyes narrowed to short thick slanted lines, glaring sideways toward the viewer's left. Eyebrows: two short thick eyebrow strokes in the hair colour, slanted steeply DOWN toward the nose (angry V), just under the headband.
2. Arms and hands: both arms held straight down at his sides, both mitten hands clenched into tight round fists, held slightly away from the body; the smartwatch stays on his LEFT wrist.
3. Head and body: shoulders raised and stiff; the body half-turned away toward the viewer's RIGHT while the head and glare still point toward the viewer's LEFT; chin tucked down.
4. Extra marks: (a) a flat soft rose (#D77A91) blush patch across both cheeks, under the bandage, showing his face is red with anger; (b) one small red-pink (#C0405A) "anger vein" mark — four short curved strokes forming a cross-shaped popping-vein symbol — on the side of his forehead above the headband, on the viewer's right.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra marks in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the cream headband, spiky dark hair, cheek bandage, orange T-shirt with navy trims, navy crossbody strap, navy shorts with the light stripe, the smartwatch on his LEFT wrist and the cream shoes.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The smartwatch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the cream headband, the bandage and the cream shoes.
14. Nothing added except the marks in point 4: no seat, no shadow under the character, no steam, no fire, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; angry V eyebrows; clenched fists; blush + one anger-vein mark only; face toward the viewer's left like image 1; head the same size as in image 1; mitten hands; real transparent background.
```
