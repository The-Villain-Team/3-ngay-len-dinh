# NPC_KHANH_Sit_Couple — vòng 2 biểu cảm (2026-12-13)

- **Là gì:** sau cầu hôn: Khánh + Minh Anh ngồi tựa đầu (1 hình cho cả hai; đặt ở ghế của Khánh, ẩn hình ngồi của Minh Anh).
- **Trạng thái:** user duyệt 2026-12-13 (`GPT_PAIR_LEAN.png`).
- **Đầu vào user:** user: thêm pose tựa đầu; 1 hình chung; Minh Anh ôm hoa.
- **Ảnh gốc:** `NPC_KHANH_Sit_Couple.png` (= `fe-experiment\work\expr_round2\GPT_PAIR_LEAN.png`). Sprite gốc: `NPC_KHANH_Sit`.
- **Xử lý:** `fe-experiment\tools\pack_expr_r2b.py`: dọn alpha, cắt sát + đệm 6 px → 672×965.
- **Unity:** PPU **382.0** (head match unreliable (ncc 0.475): blend of head width 0.90 and seated height 0.826 vs NPC_KHANH_Sit); pivot Custom (0.1843, 0.00725).

## Prompt (PROMPT_KHANH_LISTEN_PAIR.md)

## PAIR. Khánh + Minh Anh ngồi tựa đầu vào nhau (sau màn đen) → lưu `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\GPT_PAIR_LEAN.png`

Đính: 1) `D:\Project\3ngaylendinh\fe-experiment\work\expr_round2\REF_PAIR_SEATED.png`
2) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_Sheet.png`
3) `D:\Project\3ngaylendinh\3-ngay-len-dinh\ArtSource\WorldArt\Characters\NPC_KHANH_GIRLFRIEND_Sheet.png`

```
Image 1 shows two approved game characters exactly as they appear in the game: a young man (left) and a young woman (right), both seated, front view, on a transparent background. It sets their designs, their size relative to each other, the pixel scale and where each one sits.
Image 2 is the young man's approved design sheet. Image 3 is the young woman's approved design sheet.
Draw THE SAME two characters in ONE picture, sitting side by side exactly where they sit in image 1, changing ONLY what is described below. Give me the result as a PNG with a real transparent background.

THE MOMENT: he has just proposed to her on a train; now they sit together, calm and happy, leaning their heads against each other.
1. Her (on the RIGHT): her upper body leans toward the viewer's LEFT and her head rests gently on his shoulder (his shoulder on the viewer's right side of his body). Eyes: both closed as small upward-curved arcs (peaceful). Eyebrows: two short thin strokes in the hair colour, relaxed. Faint soft rose (#D77A91) blush patch on each cheek.
2. Her hands: her phone is put away and NOT visible. With both mitten hands she holds HIS pink bouquet in kraft paper on her lap, hugging it lightly, the flowers pointing up toward her chest. The bouquet is the SAME size as the bouquet in image 1.
3. Him (on the LEFT): his head tilts toward the viewer's RIGHT and rests lightly on the top of her head. Eyes: both closed as small upward-curved arcs inside the glasses. Eyebrows: relaxed. Faint soft rose (#D77A91) blush patch on each cheek below the glasses.
4. His hands: his phone is put away and NOT visible; he does NOT hold the bouquet any more. Both mitten hands rest on his thighs. The silver watch stays tight on his LEFT wrist.
5. Seats: from the hips down each of them is IDENTICAL to image 1, as if traced: the same hips, thighs, knees, lower legs and shoes in the same places on the same floor line. Only the upper bodies and heads lean toward each other. Do NOT draw the seats or any furniture.
6. Her shoulder bag with the two bear charms stays on her LEFT side (the viewer's RIGHT, away from him), like in image 1.

MANDATORY RULES
7. Same face style as image 1: NO mouth, NO nose, no teeth, no tongue, for both. The feeling is shown ONLY by the closed eyes, the eyebrows, the blush, the head angles, the arms, the hands and the posture.
8. Identical designs, colours, proportions, outline thickness and flat soft shading as image 1. Him: dark side-parted hair, black-framed glasses (eyes drawn inside the lenses), black shirt, black trousers, black shoes, silver watch. Her: long dark hair, sage green cardigan, cream top, beige long skirt, cream shoes, cream shoulder bag with the two bear charms.
9. She stays shorter than him exactly as in image 1; do not make her taller or bigger.
10. Hands: small rounded mitten hands with NO separated fingers. At most ONE very faint short curved crease in a slightly darker skin tone, open at both ends; never a line in the outline colour.
11. Same pixel scale as image 1: both heads exactly the same size as in image 1. Landscape canvas 1536x1024, the pair centred horizontally, shoes near the bottom with a small margin. Nothing cropped.
12. FRONT view, both facing the camera like image 1. Do not mirror the picture: he stays on the LEFT, she stays on the RIGHT.

TRANSPARENCY
13. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any colour.
14. No background halo around the outlines; every gap that shows background is fully transparent: between the two of them below the shoulders, between each arm and the body, between the legs, between the bag strap and her body.
15. Both characters fully opaque, including the cream top, the cream bag, the cream shoes, the kraft paper and the pink flowers.
16. Nothing added except the blush in points 1 and 3: no seat, no shadow, no glow, no hearts, no sparkles, no ring box, no speech bubble, no text, no watermark. Use the image tool; do not write or run code.

SELF-CHECK before answering: he is on the left, she is on the right; her head rests on his shoulder and his head rests on top of hers; both have eyes closed and a faint blush; she holds the bouquet on her lap, he holds nothing; no phones; from the hips down both are the same as in image 1; heads the same size as in image 1; no mouth and no nose; real transparent background.
```
