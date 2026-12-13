# NPC_NGUYEN_Sit_Busted — biểu cảm khi nói chuyện (NG4), Ngày 2

- **Trạng thái:** user duyệt 2026-12-14 (`GPT_NGUYEN_NG4.png`). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr_day2\PROPOSAL.md`; gắn trong data bằng `"expression"` (DL-598).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12; Ngày 2 duyệt 2026-12-14).
- **Ảnh gốc:** `NPC_NGUYEN_Sit_Busted.png` (= `fe-experiment\work\dialogue_expr_day2\GPT_NGUYEN_NG4.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_NGUYEN_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py` (SET=day2): làm sạch alpha, cắt sát + đệm 6 px → 560×1513.
- **Unity:** PPU **595.35** (lum; khớp đầu 1.3125); pivot Custom (0.4955, 0.00463) = giữa hai chân, đế.

## Prompt (PROMPT_NGUYEN.md)

## NG4. Chột dạ, chuồn (ngồi) — đính như NG3 → lưu `GPT_NGUYEN_NG4.png`

Thoại: như NG2, khi Nguyên đã được nhường ghế.

```
Image 1 is one approved game character exactly as it appears in the game (seated, FRONT view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: caught out, nervous forced calm, about to get up and slip away
1. Eyes: both eyes closed as small upward-curved arcs (a forced, awkward "smile" with the eyes), inside the glasses. Eyebrows: two short thin eyebrow strokes in the hair colour, just above the glasses frame, raised and tilted up at the inner ends (worried).
2. Arms and hands: he hugs the donation box tightly against his chest with both arms, like protecting it, lifted off his lap; the gold watch on his LEFT wrist (viewer's RIGHT) stays visible at the side of the box.
3. Head and body: shoulders raised up toward the ears, head pulled in a little, upper body leaning slightly forward as if he is about to stand up; head and shoulders turned a little toward the viewer's RIGHT.
4. Extra mark: one LARGE light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline beside the temple on the viewer's LEFT, touching the outline of the head or hair; plus one smaller sweat drop next to it.
5. LOWER BODY LOCKED: from the waist down he is IDENTICAL to image 1, as if traced: same hips, same width, same seated position, same knees, same lower legs, same shoes on the same floor line. The hips are NOT wider than in image 1, NOT shifted sideways, NOT twisted, NOT tilted; the jacket hem sits at the same height as in image 1. Every change happens ABOVE the belt line only. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra marks in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the rectangular brown glasses (eyes drawn inside the lenses), the short black side-swept hair, the open grey-brown zip jacket, the light blue collared shirt, the dark charcoal trousers, the grey shoes with two light stripes, the ivory donation box with the slot on top, the torn brown tape at its corners and the pale coral oval sticker on its front, and the gold watch with a brown leather strap on his LEFT wrist.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The gold watch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1, the box the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: FRONT view, seated, facing the camera, exactly like image 1 (only the small turn in point 3). Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the light parts: the light blue shirt, the ivory box and the gold watch face.
14. Nothing added except the extra marks in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no money, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; front view seated like image 1; lower body identical to image 1; head and box the same size as in image 1; mitten hands; box and watch present; real transparent background.
```
