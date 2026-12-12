# NPC_KHANH_Sit_Apologetic — biểu cảm khi nói chuyện (K1), Ngày 1

- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_K1_02.png`, vòng 02). Danh sách + câu thoại: `fe-experiment\work\dialogue_expr\PROPOSAL.md` (v2); gắn trong data bằng `"expression"` (DL-596).
- **Đầu vào user:** biểu cảm = sprite khác của chính nhân vật, art style thường (REF), không mũi không miệng; chỉ vẽ biểu cảm thoại cần (2026-12-12).
- **Ảnh gốc:** `NPC_KHANH_Sit_Apologetic.png` (= `fe-experiment\work\dialogue_expr\GPT_KHANH_K1_02.png`, 1024×1536 RGBA). Sprite dáng gốc: `NPC_KHANH_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr.py`: alpha ≤25 → 0, ≥250 → 255, xoá màu dưới alpha 0; cắt sát + đệm 6 px → 590×1478.
- **Unity:** PPU **542.92** (đầu khớp `NPC_KHANH_Sit`: tỉ lệ 1.1925; cả người cao hơn gốc 6% → lấy cỡ giữa khớp đầu 528.4 và khớp chiều cao (user 2026-12-13)); pivot Custom (0.5805, 0.00406) = giữa hai giày, đế.

## Prompt (PROMPT_KHANH.md)

## K1. Ngại / lo, xin lỗi — đính 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_Sit.png` 2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_Sheet.png` → lưu `D:\Project\3ngaylendinh\fe-experiment\work\dialogue_expr\GPT_KHANH_K1_02.png`

Thoại: "À... xin lỗi nhé anh bạn...", "...Ừ. Tôi xin lỗi.", "Nhưng tôi căng thẳng quá..."

```
Image 1 is one approved game character exactly as it appears in the game (seated, front view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: apologetic and nervous, awkward smile
1. Eyes: both eyes closed as small upward-curved arcs inside the glasses (awkward smile). Eyebrows: two short thin eyebrow strokes in the hair colour, tilted up at the inner ends (worried).
2. Arms and hands: his RIGHT hand (on the viewer's LEFT), STILL HOLDING THE PHONE, is raised and rubs the back of his head with the back of the hand, the phone sticking out of the fist beside his head; his LEFT hand holds the bouquet upright on his lap as in image 1.
3. Head and body: shoulders raised and tense, head bowed slightly.
4. Extra mark: one small light-blue (#A9C3E8) teardrop-shaped sweat drop with a thin darker blue outline, beside the temple, touching the outline of the head or hair.
5. LOWER BODY LOCKED: from the waist down he is IDENTICAL to image 1, as if traced: same hips, same width, same seated position, same knees, same lower legs, same shoes on the same floor line. The hips are NOT wider than in image 1, NOT shifted sideways, NOT twisted, NOT tilted; no bulge or bump at the hips, waist or thighs; the shirt hem sits at the same height as in image 1. Every change happens ABOVE the belt line only. Do NOT draw the seat or any furniture.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows listed in point 1, the extra mark in point 4, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes, the silver watch on his LEFT wrist, the SAME pink bouquet in kraft paper as in image 1 and the SAME plain dark phone as in image 1 (a small dark rounded rectangle, no logo, no text). The phone is ALWAYS in his RIGHT hand (on the viewer's LEFT), never dropped, never missing, never moved to the other hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour. The silver watch stays on his LEFT wrist, tight right next to the hand.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped, raised hands included.
10. Same view as image 1: FRONT view, seated, facing the camera squarely, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs, between the bouquet and the arms.
13. The character fully opaque, including the light parts: the kraft paper wrapping and the pink flowers.
14. Nothing added except the extra mark in point 4: no seat, no shadow under the character, no glow, no speech bubble, no motion lines, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no mouth and no nose; same facing direction as image 1; head the same size as in image 1; mitten hands; real transparent background.
```
