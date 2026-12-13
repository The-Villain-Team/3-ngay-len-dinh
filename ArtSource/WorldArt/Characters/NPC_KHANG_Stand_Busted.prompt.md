# NPC_KHANG_Stand_Busted — biểu cảm khi nói chuyện (K3), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_KHANG_K3.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_KHANG_Stand_Busted.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_KHANG_K3.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 935×1506.
- **Unity:** PPU **492.48** (lum; khớp đầu 1.1275); pivot Custom (0.4717, 0.00398) = giữa hai chân, đế.

## Prompt (PROMPT_KHANG.md)

## K3. Cuống, lộ tẩy → lưu `GPT_KHANG_K3.png`
Thoại: "À, ừm...", "Hả? À... thì... mã của tôi là BL... bộ phận... lưu động!", "Thôi... thôi tôi còn ca khác!", "Hừ... thôi được rồi, lần này tôi bỏ qua."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: caught lying, flustered, looking for a way out
1. Eyes: both eyes OPEN now: two small round dark dots, wide open, glancing to the viewer's RIGHT (away from the person in front of him). Eyebrows: two short thick eyebrow strokes in the hair colour, just under the cap brim, raised high and tilted up at the inner ends.
2. Arms and hands: his arms are NOT crossed. The hand on the viewer's RIGHT is raised behind his head, scratching the back of his neck under the cap; the hand on the viewer's LEFT is raised in front of his chest, palm open toward the viewer's LEFT, as if saying "wait, wait".
3. Head and body: upper body leaning back, away from the viewer's LEFT, shoulders hunched up.
4. Extra mark: one LARGE light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline beside the temple on the viewer's LEFT, touching the outline of the head; plus one smaller sweat drop next to it.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra marks in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the blue-grey cap, the short black hair, the blue-grey short-sleeved shirt tight over the round belly with white buttons, the dark lanyard with a plain beige card (no text), the wide black belt with a grey buckle, the dark charcoal trousers and the black shoes.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head.
13. The character fully opaque, including the light parts: the beige card and the white buttons.
14. Nothing added except the extra marks in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; eyes open as small dots; mitten hands; real transparent background.
```
