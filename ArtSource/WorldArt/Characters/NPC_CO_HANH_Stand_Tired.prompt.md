# NPC_CO_HANH_Stand_Tired — biểu cảm khi nói chuyện (H1), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_HANH_H1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CO_HANH_Stand_Tired.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_HANH_H1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CO_HANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 610×1418.
- **Unity:** PPU **552.96** (lum; khớp đầu 1.27); pivot Custom (0.5344, 0.00423) = giữa hai chân, đế.

## Prompt (PROMPT_HANH.md)

## H1. Mệt, nài nỉ / cam chịu → lưu `GPT_HANH_H1.png`
Thoại: "Cháu ơi... cho cô ngồi nhờ một lát được không? Cái túi này nặng quá…", "Ừ... không sao, để cô ra kia đứng.", "Ừ... không sao, để cô tự lo."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: worn out, pleading softly, resigned
1. Eyes: both eyes half-closed and drooping: each eye a dark half oval with a FLAT top edge, tilted down at the outer ends. Eyebrows: two short thin eyebrow strokes in the hair colour, just under the cap brim, tilted UP at the inner ends (tired, sad).
2. Arms and hands: both gloved hands still hold the big cloth bundle bag, but it sags lower, held at hip height, as if it is too heavy.
3. Head and body: back slightly hunched, shoulders drooping, head tilted forward and a little down.
4. Extra mark: one small light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline beside the temple, touching the outline of the cap or hair.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: the white face mask still covers the lower face; NO mouth, NO nose drawn. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark grey cap, the short black hair, the white face mask with its ear loop, the dark grey zip jacket with a stand collar, the dark grey mitten gloves, the big cream cloth bundle bag tied with a knot on top, the black trousers and the black shoes.
8. Hands: the dark grey gloves are small rounded mittens with NO separated fingers.
9. Same pixel scale: the head exactly the same size as in image 1, the bag the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the white mask and the cream bag.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: mask still on, no mouth and no nose; same facing direction as image 1; head and bag the same size as in image 1; mitten gloves; real transparent background.
```
