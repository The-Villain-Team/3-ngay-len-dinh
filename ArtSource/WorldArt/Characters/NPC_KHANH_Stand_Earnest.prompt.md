# NPC_KHANH_Stand_Earnest — vòng 2 biểu cảm / cử chỉ (góp ý team 2026-12-13)

- **Là gì:** cầu hôn: tha thiết (p2, p6, p7, p8).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_KHANH_S1.png`). Kế hoạch + quyết định: `fe-experiment\work\expr_round2\PROPOSAL.md`.
- **Đầu vào user:** góp ý team 2026-12-13.
- **Ảnh gốc:** `NPC_KHANH_Stand_Earnest.png` (= `fe-experiment\work\expr_round2\GPT_KHANH_S1.png`). Sprite dáng gốc: `NPC_KHANH_Stand`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2.py` (+ `idle_leg_check.py` cho khung idle): dọn alpha, cắt sát + đệm 6 px → 422×1433.
- **Unity:** PPU **435.07** (đầu khớp sprite gốc); pivot Custom (0.5249, 0.00419).

## Prompt (PROMPT_PROPOSAL.md)

## KS1. Khánh đứng — tha thiết (p2, p6, p7, p8) → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_KHANH_S1.png`

Đính: 1) `D:\Project\3ngaylendinh\3-ngay-len-dinh\Game\Assets\_Project\Frontend\WorldArt\Characters\NPC_KHANH_Stand.png`
2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_Sheet.png`

Thoại: "Em ơi, hãy nghe anh nói trước một điều đã.", "Anh không muốn ngăn em đi…", "Nhưng anh càng không muốn để mất em.", "Chúng ta hãy cùng thử cùng nhau tìm cách được không em?"

```
Image 1 is one approved game character exactly as it appears in the game (standing, three-quarter view), on a transparent background. It sets the design, the pixel scale and the view.
Image 2 is the same character's approved design sheet.
Draw THE SAME character in the SAME view, changing ONLY the facial expression, the arms and hands and the posture described below. Give me the result as a PNG with a real transparent background.

EXPRESSION: earnest and heartfelt, pleading gently with the woman he loves
1. Eyes: the same dark ovals inside the glasses, slightly bigger, each with one tiny white highlight dot, looking toward the viewer's left. Eyebrows: two short thin strokes in the hair colour, tilted up at the inner ends (sincere, a little worried).
2. Arms and hands: the phone is put away and NOT visible. Both mitten hands hold the SAME pink bouquet in kraft paper with both hands, upright in front of his chest, the flowers at chin height. The bouquet is the SAME size as in image 1: the cluster of pink flowers about as wide as his face. The silver watch stays tight on his LEFT wrist.
3. Head and body: upper body leaning slightly forward toward the viewer's left, head a little forward.
4. Extra mark: a faint soft rose (#D77A91) blush patch on each cheek below the glasses.
5. Standing: legs and feet planted as in image 1; shoes on the same floor line.

MANDATORY RULES
6. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue. The feeling is shown ONLY by the eye shape, the eyebrows, the blush, the head angle, the arms, the hands and the posture.
7. Identical design, colours, proportions, outline thickness and flat soft shading as image 1. Keep the dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes and the silver watch tight on his LEFT wrist right next to the hand.
8. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
9. Same pixel scale: the head exactly the same size as in image 1. Portrait canvas 1024x1536, the figure centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
10. Same view as image 1: three-quarter view, body and face turned toward the viewer's LEFT, exactly like image 1. Do not mirror the character or turn it to face the other way.

TRANSPARENCY
11. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
12. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs.
13. The character fully opaque, including the kraft paper wrapping and the pink flowers.
14. Nothing added except the blush in point 4: no seat, no shadow, no glow, no hearts, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: no phone; bouquet held in both hands, same size as image 1; facing the viewer's left like image 1; head the same size as in image 1; no mouth and no nose; mitten hands; real transparent background.
```
