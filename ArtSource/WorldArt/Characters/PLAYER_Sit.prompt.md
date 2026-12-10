# PLAYER_Sit: dáng ngồi chính diện của nhân vật chính

- **Trạng thái:** user duyệt 2026-12-09 (vòng 3; nháp `fe-experiment\work\char_sit\GPT_Main_Sit*.png`). DL-551.
- **Vòng 1:** ngồi 3/4 hướng trái → user muốn ngồi **chính diện**. **Vòng 2:** chính diện nhưng đùi phồng, viền balo lòi hai bên → thêm luật đùi tự nhiên + balo khuất. **Vòng 3:** đạt.
- **Game:** `Frontend/WorldArt/Characters/PLAYER_Sit.png` (`tools\pack_sit.py`, PPU 361.6 theo tỉ lệ khung, pivot (0.5, sole)); gán `PlayerController._sittingSprite` trong `BaoEvent_Test`.

## Prompt vòng 3 (ảnh 1 `char_alpha\PLAYER_Input.png`, ảnh 2 `PLAYER_Sheet.png`)

``
Image 1 shows one approved game character, standing, in three-quarter view, on a light-grey background: it sets the pixel scale and canvas.
Image 2 is the same character's approved design sheet, including a front view.
Draw THE SAME character SITTING, seen from the FRONT, and give me the result as a PNG with a real transparent background.

POSE
1. FRONT VIEW, facing the camera squarely: face, chest, hips, knees and feet all point straight at the viewer; the body is not turned to either side. Both eyes visible on one level, like the front view in image 2.
2. Seated on an invisible bench seat: do NOT draw the seat, bench, backrest or any furniture.
3. Seat height: the hips rest on a seat surface 195 px above the bottom of the shoes in image 1 (the floor line). NATURAL THIGHS: the thighs point straight at the viewer, so from the front they are seen end-on and almost hidden behind the knees. Each knee reads only as the softly rounded top of its trouser leg, about the SAME width as the lower leg below it; a short, slightly lighter top plane of the thigh may show just above each knee, flat and slim. The two knees are about hip-width apart, with a narrow gap between the legs. NO bulging, ballooning, swollen or oversized thighs, no round blobs at the knees, nothing sticking out sideways at the hips or knees; the hips are no wider than in the standing front view of image 2. Lower legs vertical and straight, both feet flat on the floor line, side by side.
4. Relaxed, back upright against the (invisible) backrest, both hands resting on his knees, head level.
5. Both hands visible (small mitten hands, as in the images).

SAME CHARACTER
6. Identical design, colors, proportions, outline and flat soft shading; small solid oval eyes, no added mouth, nose or eyebrows. Keep the glasses, open jacket and T-shirt. The small backpack stays worn on his back but is completely hidden behind his body: from the front ONLY its two shoulder straps show; no part of the backpack body sticks out beside his arms, shoulders or waist.
7. Same pixel scale as image 1: the head exactly the same size as in image 1. Same 2:3 canvas (683x1024). Keep the floor line at the same height as the shoes in image 1, the figure centred horizontally. Do not crop or zoom.

TRANSPARENCY
8. Real alpha channel: every background pixel fully transparent. Do NOT draw a grey-and-white checkerboard and do not fill the background with any color.
9. No background halo around the outline; every gap that shows background is fully transparent: between each arm and the body, between the legs and under the thighs.
10. The character fully opaque, including the light parts: the cream T-shirt and the white shoes.
11. Nothing added: no seat, no shadow under the character, no glow, no border, no text, no watermark. Use the image tool; do not write or run code.
``

---
