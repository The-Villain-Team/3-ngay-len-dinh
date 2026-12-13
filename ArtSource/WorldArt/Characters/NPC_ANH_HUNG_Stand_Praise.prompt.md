# NPC_ANH_HUNG_Stand_Praise — biểu cảm khi nói chuyện (U2), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_HUNG_U2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_ANH_HUNG_Stand_Praise.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_HUNG_U2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_ANH_HUNG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 579×1517.
- **Unity:** PPU **537.09** (lum; khớp đầu 1.6875); pivot Custom (0.5406, 0.00461) = giữa hai chân, đế.

## Prompt (PROMPT_HUNG.md)

## U2. Khen, phấn khởi → lưu `GPT_HUNG_U2.png`
Thoại: "Trời, chuẩn từng phút luôn! Em khéo tay ghê.", "Nè, anh tặng em cái đồng hồ này. Anh tự sửa đó, chạy ngon lắm.", "Có gì đâu, em giúp anh trước mà."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: delighted, impressed, praising
1. Eyes: both eyes closed as upward-curved arcs (upside-down U shapes), a bit bigger and bolder than gentle ones, same dark colour as image 1; the monocle stays on its eye. Eyebrows: two short thin eyebrow strokes in the hair colour, raised high.
2. Arms and hands: the hand on the viewer's RIGHT still holds the wooden mantel clock on its palm at chest height as in image 1; the hand on the viewer's LEFT is raised forward at shoulder height giving a thumbs-up toward the viewer's LEFT (a rounded mitten fist with ONE short rounded thumb pointing up).
3. Head and body: chest lifted, head tilted back a little, cheerful.
4. Extra mark: two tiny four-point star sparkles in warm cream (#FFF1E6) with a thin soft-gold outline, touching the outline of the head.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the messy dark hair, the dark grey headband, the round monocle with its thin chain, the cream shirt with rolled sleeves, the blue-grey apron with its side tie and the tools in its chest pocket, the tan trousers, the brown shoes, and the brown wooden mantel clock with a cream face and dark hands (same size as image 1, no numbers, no text).
8. Hands: small rounded mitten hands with NO separated fingers, except the one short rounded thumb in point 2. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1, the clock the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, the raised hand included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the raised arm and the head.
13. The character fully opaque, including the light parts: the cream shirt and the clock face.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head and clock the same size as in image 1; monocle present; mitten hands with only one thumb; real transparent background.
```
