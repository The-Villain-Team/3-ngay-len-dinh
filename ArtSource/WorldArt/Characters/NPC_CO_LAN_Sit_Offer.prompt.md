# NPC_CO_LAN_Sit_Offer — biểu cảm khi nói chuyện (L2), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_LAN_L2.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_CO_LAN_Sit_Offer.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_LAN_L2.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_CO_LAN_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 454×1064.
- **Unity:** PPU **507.3** (lum; khớp đầu 1.015); pivot Custom (0.6399, 0.00564) = giữa hai chân, đế.

## Prompt (PROMPT_LAN.md)

## L2. Mời xoài (ngồi) — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_CO_LAN_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_CO_LAN_Sheet.png` → lưu `GPT_LAN_L2.png`
Thoại: "Cháu ăn miếng xoài không? Ngọt lắm đó.", "Ừ, cháu ngoan quá."

```
Image 1 is one approved game character exactly as it appears in the game (seated, FRONT view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: warm, generous, offering a treat
1. Eyes: both eyes closed as small gentle upward-curved arcs (upside-down U shapes), same dark colour and line weight as image 1. Eyebrows: no eyebrows (as in image 1).
2. Arms and hands: the hand on the viewer's RIGHT still holds the clear plastic bag of fruit on her lap; the hand on the viewer's LEFT holds ONE yellow mango (the same mango as in the bag, same size) and offers it forward and to the viewer's LEFT at chest height, arm half stretched.
3. Head and body: head tilted a little toward the viewer's LEFT, upper body leaning slightly forward toward the viewer's LEFT.
4. Extra mark: two soft pink (#F2A0A8) oval blush patches on the cheeks just under the eyes, flat, no hatching.
5. LOWER BODY LOCKED: from the waist down she is IDENTICAL to image 1, as if traced: same hips, same width, same seated position, same knees, same lower legs, same sandals on the same floor line. The hips are NOT wider than in image 1, NOT shifted sideways, NOT twisted, NOT tilted; the blouse hem sits at the same height as in image 1. The fruit bag stays on her lap in the same place. Every change happens ABOVE the waist only. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the short silver-grey hair, the sage green long-sleeved blouse with round buttons, the dark brown trousers, the tan sandals, and the clear plastic bag with fruit (now an orange and a green fruit inside, the mango is in her hand).
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, sandals near the bottom with a small margin. Nothing cropped, the offered mango included.
10. Same view as image 1: FRONT view, seated, facing the camera, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the silver hair and the mango. The plastic bag stays see-through exactly as in image 1.
14. Nothing added except the extra mark in point 4: no knife, no cut mango slices, no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; front view seated like image 1; lower body identical to image 1; head the same size as in image 1; mitten hands; one whole mango offered; real transparent background.
```
