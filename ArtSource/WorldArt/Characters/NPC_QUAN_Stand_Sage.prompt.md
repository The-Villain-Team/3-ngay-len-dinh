# NPC_QUAN_Stand_Sage — biểu cảm khi nói chuyện (Q1), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_QUAN_Q1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_QUAN_Stand_Sage.png` (= `fe-experiment\work\dialogue_expr\GPT_QUAN_Q1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_QUAN_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 891×1472.
- **Unity:** PPU **569.43** (đầu khớp `NPC_QUAN_Stand`: tỉ lệ 1.3675); pivot Custom (0.564, 0.00476) = giữa hai giày, đế.

## Prompt (PROMPT_QUAN.md)

## Q1. "Cao nhân" bí hiểm — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_QUAN_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_QUAN_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_QUAN_Q1.png`

Thoại: "Được, nhưng cậu không biết mình đang đắc tội với cao nhân nào đâu...", "Này đồng bạn học ơi..."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: theatrical, mysterious, playing a hidden master
1. Eyes: the eye on the viewer's left visible as a sharp half-closed dark half oval with a flat top; the other eye hidden behind his hand. Eyebrows: one short thin eyebrow stroke in the hair colour, angled down sharply over the visible eye.
2. Arms and hands: his LEFT hand (on the viewer's RIGHT) is raised to his face, covering the eye on that side with the palm, elbow pointing out; his RIGHT arm is swept out low and to the side, open.
3. Head and body: body turned a little more sideways in a dramatic lean, head tilted down so he looks out from under the hood.
4. Extra mark: none.
5. Standing: legs and feet planted as in image 1 unless point 3 says otherwise; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the purple cat-ear hoodie worn open with the hood up, the shaggy black hair, star badge, lavender shirt, lanyard ID card, pens in the shirt pocket, dark trousers, light grey shoes and the pink watch on his LEFT wrist.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The pink watch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between a raised arm and the head, between the cat ears of the hood.
13. The character fully opaque, including the light parts: the lavender shirt, the ID card and the light grey shoes.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
