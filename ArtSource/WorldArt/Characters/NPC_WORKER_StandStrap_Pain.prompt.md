# NPC_WORKER_StandStrap_Pain — biểu cảm khi nói chuyện (W1), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_WORKER_W1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_WORKER_StandStrap_Pain.png` (= `fe-experiment\work\dialogue_expr\GPT_WORKER_W1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_WORKER_StandStrap`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 671×1446.
- **Unity:** PPU **520.33** (đầu khớp `NPC_WORKER_StandStrap`: tỉ lệ 1.2725); pivot Custom (0.4337, 0.00484) = giữa hai giày, đế.

## Prompt (PROMPT_WORKER.md)

## W1. Đau, vịn thanh nắm — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_WORKER_StandStrap.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_WORKER_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_WORKER_W1.png`

Thoại: "(Anh ấy khẽ nhăn mặt, tay vịn chặt thanh nắm, dồn sức sang chân còn lại.)"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: in pain, gritting through a hurt leg
1. Eyes: both eyes squeezed shut, each a short sideways V stroke (like > and <). Eyebrows: two short thin eyebrow strokes in the hair colour, pulled down hard toward the nose.
2. Arms and hands: his RIGHT arm (on the viewer's LEFT) stays raised high exactly as in image 1, the fist gripping an invisible hand strap tightly (do NOT draw the strap or rail); his LEFT hand presses on his LEFT thigh.
3. Head and body: weight shifted onto his LEFT leg, the bandaged RIGHT leg lifted slightly off the floor with only the toe touching, body bent a little forward and tense.
4. Extra mark: one small light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline, beside the temple, touching the outline of the head or hair.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the yellow hard hat, the patched olive T-shirt with rolled sleeves, torn brown trousers rolled up on the RIGHT leg over the bandaged shin, the red tape measure in the pocket and the brown boots.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. Any watch or band sits tight at the wrist right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head, between the tools in the trouser pocket and the trousers.
13. The character fully opaque, including the light parts: the beige patches, the bandage and the yellow hard hat.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
