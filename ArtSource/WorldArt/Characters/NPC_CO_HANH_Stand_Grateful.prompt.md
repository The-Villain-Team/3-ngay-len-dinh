# NPC_CO_HANH_Stand_Grateful — biểu cảm khi nói chuyện (H4), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_HANH_H4.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CO_HANH_Stand_Grateful.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_HANH_H4.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CO_HANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 545×1348.
- **Unity:** PPU **487.07** (height (head match locked on the cap, 2026-12-14); khớp đầu 1.28); pivot Custom (0.5596, 0.00519) = giữa hai chân, đế.

## Prompt (PROMPT_HANH.md)

## H4. Mừng, cảm ơn → lưu `GPT_HANH_H4.png`
Thoại: "Gọn gàng hết rồi! Cảm ơn cháu nhiều nha.", "Cơm nhà cô nấu đem cho chồng con đó…", "Cảm ơn cháu nhiều nha. Đồ ăn mà để nghiêng là đổ hết."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: relieved and warmly grateful
1. Eyes: both eyes closed as small upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1 (smiling eyes above the mask). Eyebrows: two short thin eyebrow strokes in the hair colour, just under the cap brim, relaxed and slightly raised.
2. Arms and hands: both gloved arms hug the big cloth bundle bag against her chest, a little higher than in image 1, the knot near her chin, gently and happily.
3. Head and body: head tilted a little forward and to the side in a small grateful bow, shoulders relaxed.
4. Extra mark: two soft pink (#F2A0A8) oval blush patches on the cheeks just under the eyes, above the mask, flat, no hatching.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: the white face mask still covers the lower face; NO mouth, NO nose drawn. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark grey cap, the short black hair, the white face mask with its ear loop, the dark grey zip jacket with a stand collar, the dark grey mitten gloves, the big cream cloth bundle bag tied with a knot on top, the black trousers and the black shoes.
8. Hands: the dark grey gloves are small rounded mittens with NO separated fingers.
9. Same pixel scale: the head exactly the same size as in image 1, the bag the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between the legs and around the arms.
13. The character fully opaque, including the light parts: the white mask and the cream bag.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no hearts, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: mask still on, no mouth and no nose; same facing direction as image 1; head and bag the same size as in image 1; mitten gloves; real transparent background.
```
