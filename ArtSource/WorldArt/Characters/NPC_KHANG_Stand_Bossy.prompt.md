# NPC_KHANG_Stand_Bossy — biểu cảm khi nói chuyện (K1), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_KHANG_K1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_KHANG_Stand_Bossy.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_KHANG_K1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANG_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 916×1490.
- **Unity:** PPU **491.39** (lum; khớp đầu 1.125); pivot Custom (0.5388, 0.00403) = giữa hai chân, đế.

## Prompt (PROMPT_KHANG.md)

## K1. Hống hách, ra lệnh → lưu `GPT_KHANG_K1.png`
Thoại: "Tôi không cần biết, tôi chỉ làm theo luật thôi.", "Luật là luật…", "Cậu là ai mà hỏi lắm thế?", "Biết điều vậy là tốt.", "Vậy mới phải chứ."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: bossy, arrogant, laying down the law
1. Eyes: the same two flat dark closed eye lines as image 1, slightly tilted down toward the middle. Eyebrows: two short thick eyebrow strokes in the hair colour, just under the cap brim, angled DOWN toward the middle (stern).
2. Arms and hands: his arms are NOT crossed. The hand on the viewer's LEFT points forward and a little down toward the viewer's LEFT, arm stretched out, with ONE short rounded index finger; the hand on the viewer's RIGHT rests on his hip, elbow out.
3. Head and body: chin raised high, head tipped back, round belly pushed forward, standing tall.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the blue-grey cap, the short black hair, the blue-grey short-sleeved shirt tight over the round belly with white buttons, the dark lanyard with a plain beige card (no text), the wide black belt with a grey buckle, the dark charcoal trousers and the black shoes.
8. Hands: small rounded mitten hands with NO separated fingers, except the one short rounded index finger in point 2. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, the stretched arm included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the beige card and the white buttons.
14. Nothing added: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; arms not crossed; mitten hands with only one index finger; real transparent background.
```
