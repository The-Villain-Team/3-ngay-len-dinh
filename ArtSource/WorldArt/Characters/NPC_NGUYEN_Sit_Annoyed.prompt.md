# NPC_NGUYEN_Sit_Annoyed — biểu cảm khi nói chuyện (NG3), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_NGUYEN_NG3.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_NGUYEN_Sit_Annoyed.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_NGUYEN_NG3.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_NGUYEN_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 570×1498.
- **Unity:** PPU **599.89** (lum; khớp đầu 1.3225); pivot Custom (0.5009, 0.00467) = giữa hai chân, đế.

## Prompt (PROMPT_NGUYEN.md)

## NG3. Khó chịu, gắt (ngồi) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_NGUYEN_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_NGUYEN_Sheet.png` → lưu `GPT_NGUYEN_NG3.png`

Thoại: như NG1, khi Nguyên đã được nhường ghế.

```
Image 1 is one approved game character exactly as it appears in the game (seated, FRONT view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: irritated, cold and defensive, looking down on the person in front of him
1. Eyes: both eyes half-closed: each eye a dark half oval with a FLAT top edge, inside the glasses. Eyebrows: two short thin eyebrow strokes in the hair colour, just above the glasses frame, angled DOWN toward the middle (inner ends low).
2. Arms and hands: both hands hold the donation box, pulled from his lap up against his stomach and chest, both forearms wrapped around it. His LEFT wrist (on the viewer's RIGHT, with the gold watch) is pulled back so the watch is half hidden behind the side of the box.
3. Head and body: chin raised, head tipped slightly back, shoulders stiff, upper body leaning back a little.
4. Extra mark: one small dark grey (#5A5A66) angry "vein" mark (four short curved strokes in a cross shape) beside the temple, touching the outline of the hair.
5. LOWER BODY LOCKED: from the waist down he is IDENTICAL to image 1, as if traced: same hips, same width, same seated position, same knees, same lower legs, same shoes on the same floor line. The hips are NOT wider than in image 1, NOT shifted sideways, NOT twisted, NOT tilted; the jacket hem sits at the same height as in image 1. Every change happens ABOVE the belt line only. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the rectangular brown glasses (eyes drawn inside the lenses), the short black side-swept hair, the open grey-brown zip jacket, the light blue collared shirt, the dark charcoal trousers, the grey shoes with two light stripes, the ivory donation box with the slot on top, the torn brown tape at its corners and the pale coral oval sticker on its front, and the gold watch with a brown leather strap on his LEFT wrist.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The gold watch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1, the box the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the light blue shirt, the ivory box and the gold watch face.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no money, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; front view seated like image 1; lower body identical to image 1; head and box the same size as in image 1; mitten hands; box and watch present; real transparent background.
```
