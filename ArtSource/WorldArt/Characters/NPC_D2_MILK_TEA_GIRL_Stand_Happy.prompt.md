# NPC_D2_MILK_TEA_GIRL_Stand_Happy — biểu cảm khi nói chuyện (M2), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_HOAMAI_M2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_D2_MILK_TEA_GIRL_Stand_Happy.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_HOAMAI_M2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_D2_MILK_TEA_GIRL_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 437×1496.
- **Unity:** PPU **526.85** (lum; khớp đầu 1.6375); pivot Custom (0.4657, 0.00401) = giữa hai chân, đế.

## Prompt (PROMPT_HOAMAI.md)

## M2. Vui, cảm ơn → lưu `GPT_HOAMAI_M2.png`
Thoại: "Cảm ơn anh nhiều nha! Suýt nữa em bị phạt oan rồi.", "Lần sau gặp ai đòi phạt kiểu đó em cũng hỏi biên lai trước!", "Cảm ơn anh đã trả giúp em..."

```
Image 1 is one approved game character exactly as it appears in the game (standing, front view turned very slightly to the viewer's left), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: relieved and happy, grateful
1. Eyes: both eyes closed as small upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1. Eyebrows: two short thin eyebrow strokes in the hair colour, relaxed and slightly raised.
2. Arms and hands: both hands hug the milk tea cup close to her chest, happily, like a treasure.
3. Head and body: head up and tilted a little to the side, shoulders relaxed and slightly raised in joy.
4. Extra mark: two soft pink (#F2A0A8) oval blush patches on the cheeks just under the eyes, flat, no hatching.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark brown hair with side-swept bangs and two braids with yellow hair ties, the lavender hoodie, the beige pleated skirt, the white socks, the cream shoes, and the milk tea cup with a dome lid, black pearls and a beige straw (lid still closed).
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1, the cup the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the braids and the body.
13. The character fully opaque, including the light parts: the skirt, the socks, the shoes and the cup.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no tears, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same view as image 1; head and cup the same size as in image 1; mitten hands; real transparent background.
```
