# NPC_KHANG_Stand_Shrug — biểu cảm khi nói chuyện (K2), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_KHANG_K2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_KHANG_Stand_Shrug.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_KHANG_K2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 666×1468.
- **Unity:** PPU **468.46** (lum; khớp đầu 1.0725); pivot Custom (0.4144, 0.00409) = giữa hai chân, đế.

## Prompt (PROMPT_KHANG.md)

## K2. Giả bộ khó xử → lưu `GPT_KHANG_K2.png`
Thoại: "Haiz, cậu xem, tôi cũng đâu có muốn làm khó cô ấy.", "Nhưng mà luật trên tàu đã ghi rất rõ ràng rồi…"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: fake helpless sigh, "what can I do, rules are rules"
1. Eyes: the same two flat dark closed eye lines as image 1. Eyebrows: two short thick eyebrow strokes in the hair colour, just under the cap brim, raised and tilted UP at the inner ends (mock sympathy).
2. Arms and hands: his arms are NOT crossed. Both forearms are raised out to the sides at belly height, elbows bent, both mitten hands open with the palms turned UP: a shrug.
3. Head and body: shoulders lifted in a shrug, head tilted a little to the viewer's RIGHT.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the blue-grey cap, the short black hair, the blue-grey short-sleeved shirt tight over the round belly with white buttons, the dark lanyard with a plain beige card (no text), the wide black belt with a grey buckle, the dark charcoal trousers and the black shoes.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, both hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the beige card and the white buttons.
14. Nothing added: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; arms not crossed, palms up; mitten hands; real transparent background.
```
