# NPC_CO_LAN_Stand_Smile — biểu cảm khi nói chuyện (L1), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_LAN_L1.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CO_LAN_Stand_Smile.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_LAN_L1.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CO_LAN_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 464×1482.
- **Unity:** PPU **605.51** (lum; khớp đầu 1.21); pivot Custom (0.5884, 0.00472) = giữa hai chân, đế.

## Prompt (PROMPT_LAN.md)

## L1. Cười hiền, khen (đứng) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_CO_LAN_Stand.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_CO_LAN_Sheet.png` → lưu `GPT_LAN_L1.png`
Thoại: "Cháu ngoan quá. Cảm ơn cháu nha.", "Ừ, không sao đâu cháu.", "Cô đi thăm đứa cháu ngoại. Nó thích ăn xoài lắm."

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: kind grandmotherly smile, warm praise
1. Eyes: both eyes closed as small gentle upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1. Eyebrows: no eyebrows (as in image 1).
2. Arms and hands: the hand on the viewer's LEFT still holds the clear plastic bag of fruit hanging at her side exactly as in image 1; the hand on the viewer's RIGHT is raised and rests softly on her chest.
3. Head and body: head tilted a little to the side and slightly forward, a small kind nod, shoulders relaxed.
4. Extra mark: two soft pink (#F2A0A8) oval blush patches on the cheeks just under the eyes, flat, no hatching.
5. Standing: legs and feet planted as in image 1; sandals on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the short silver-grey hair with a low bun, the sage green long-sleeved blouse with round buttons, the dark brown trousers, the tan sandals, and the clear plastic bag with a yellow mango, an orange and a green fruit inside.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1, the fruit bag the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, sandals near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the bag and the leg.
13. The character fully opaque, including the light parts: the silver hair. The plastic bag stays see-through exactly as in image 1.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head and bag the same size as in image 1; mitten hands; real transparent background.
```
