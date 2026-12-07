# TRN_Kit — bảng kit chất liệu toa (user duyệt 2026-12-06)

- **Ảnh:** `TRN_Kit.png` (ChatGPT, vòng 01, 1536×1024, chưa hậu kỳ). 6 mảnh: dải trần, dải tường trên (lavender + nẹp chàm đáy), khung cửa sổ có lỗ, tường trơn, tường dưới + chân tường, dải sàn.
- **Đầu vào user:** template Train do Claude điền, user duyệt (DL-538). Ảnh đính: `ArtSource/_Reference/REF.png`.
- **Vai trò:** chuẩn màu + chất liệu cho mọi lớp Train (và Seats / Foreground đi cùng). Mô-đun sau **đính ảnh này** làm ảnh tham chiếu.
- **Quyết định màu (user):** giữ màu vòng 01 (nhạt, hơi xám hơn vùng bóng của REF). Vòng 02 dùng HEX đo từ REF vùng bóng ra **quá đậm**, bị loại.
- **Bảng màu đo (trung bình 7×7 px):** trần trên #3F3D65 · trần dưới #645F81 · tường #746B8F · nẹp tường trên #48446C · khung cửa sổ #4C4870, viền ngoài #70678C · chân tường #49456C · gờ sàn #7D7496 · sàn #57527C · dải dưới sàn #46436C.
- **Ghi chú hậu kỳ:** dải trần / tường / sàn là màu phẳng → cắt từ kit làm tile được ngay. Khung cửa sổ chỉ cao 255 px (game @2x cần ~666 px) → vẽ riêng hoặc dựng lại sắc nét ở vòng mô-đun.

## Prompt đã dùng (vòng 01, nguyên văn)
Xem `fe-experiment\work\train_kit\PROMPT_01.md` (ngoài repo); khối prompt chép dưới đây.

```text
Attached image 1 is a game screenshot of a metro train interior; it is the full art reference. Look ONLY at the train carriage itself: the lavender-periwinkle walls, the big rounded window frames, the two-band ceiling and the floor. Ignore the people, the seats, the poles, the hand straps, the long light bar, the doors, the posters and map, the scenery outside, the UI, the speech bubble and the plant.

TASK: A material kit sheet for this train carriage: six separate flat pieces of the carriage, drawn in exactly the same style as image 1, laid out apart from each other on one plain flat light-grey background, landscape 3:2. This sheet will be cut into separate pieces for a 2D side-view game.

Draw every piece copying exactly how the carriage is drawn in image 1:
- the same soft painterly cel-shaded look, clean rounded shapes, soft edges, only very gentle soft gradients inside large color areas
- the same colors and color mood (soft muted lavender-periwinkle walls, deep indigo-violet window frames and trims, a dark indigo upper ceiling band with a lighter dusty lavender-grey lower band, a muted blue-violet matte floor with a thin pale lavender edge)
- thin inner lines slightly darker than the local color, no thick black outlines
- the same level of detail and simplicity. NOT more detailed, NOT more realistic, NOT glossy, NOT 3D, no photo textures.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the six pieces listed in the KIT below, each exactly once. Nothing extra, nothing missing.
R2. Flat straight-on side view for every piece, as if looking straight at the carriage wall: no perspective, no vanishing point, no visible top or underside faces, no depth tilt. Every horizontal line is perfectly horizontal and every vertical line perfectly vertical.
R3. The six pieces are separate objects with clear empty light-grey space between them. They do not touch, do not overlap, and none is cut off by the image edge; leave an empty margin on all sides of the image.
R4. All six pieces are drawn at the same scale and in the same material language. The same material has exactly the same color in every piece: the lavender-periwinkle wall color is identical in pieces 2, 4 and 5; the deep indigo-violet trim color is identical in pieces 2, 3 and 5.
R5. Every color area is a clean, even fill with soft shape edges; only very gentle painterly variation like the walls in image 1. No blotches, no speckles, no grain, no noise, no dirt, no scratches, no wear marks, no tile or plank pattern.
R6. NO lighting effects: do NOT copy the warm sunlight patches, light rays or shadows from image 1. No cast shadows, no shadow under any piece, no rim light, no highlights or reflections, no glow. Even, neutral color everywhere.
R7. No text, letters, numbers, logos, symbols, icons, signs, posters, maps or buttons anywhere.
R8. Nothing from image 1 other than these carriage materials: no people, no seats or cushions, no poles, no hand straps, no light bar, no lamps, no rails, no doors, no scenery, no sky, no UI.
R9. The window opening in piece 3 is filled with the SAME plain flat light grey as the background. Nothing is visible through it: no sky, no scenery, no glass tint, no reflection, no curtain.
R10. Pieces 1, 2, 4, 5 and 6 are samples cut from a longer repeating surface: their left and right ends are clean straight vertical cuts with square corners (not rounded), and the left end matches the right end so the piece can repeat side by side without a visible seam. No decoration that appears only once inside them.
R11. No labels, numbers, arrows, color swatches or captions next to the pieces.

KIT (six pieces, arranged in this layout, top to bottom):
- Piece 1, CEILING STRIP (top row, across about 90% of the image width, about 10 times wider than tall): a long horizontal strip made of two flat horizontal bands. The upper 40% is a deep indigo band; the lower 60% is a lighter dusty lavender-grey band. A thin darker line separates the two bands. Nothing hangs from it and nothing is mounted on it.
- Piece 2, UPPER WALL STRIP (second row, the same width as piece 1, about 8 times wider than tall): plain soft lavender-periwinkle wall. Along its BOTTOM edge runs one slim deep indigo-violet horizontal trim band, about one sixth of the strip height, straight and continuous across the whole width.
- Piece 3, WINDOW FRAME (third row, on the LEFT, about half the image width, about 3 times wider than tall): one big rounded-rectangle window frame seen straight on, exactly like the big window frames in image 1. The frame is a ring of equal thickness on all four sides, about one twelfth of the window height: an outer soft recessed border in a slightly darker lavender, then the main frame band in muted deep indigo-violet, then a very thin slightly lighter violet lip on the inner edge (this lip is part of the material, not light). The four corners are large and evenly rounded, all four with the same radius, about one fifth of the window height. The opening inside follows R9. Draw only the frame ring with no wall around it.
- Piece 4, PLAIN WALL SWATCH (third row, on the RIGHT, square, about as tall as piece 3): only plain soft lavender-periwinkle wall, the same color as piece 2. No trim, no details.
- Piece 5, LOWER WALL PANEL (fourth row, on the LEFT under piece 3, the same width as piece 3, about 2.5 times wider than tall): the upper five sixths are plain soft lavender-periwinkle wall, the same color as piece 4; the bottom sixth is a deep indigo-violet baseboard band running straight across the whole width, with one thin slightly lighter line along its top edge.
- Piece 6, FLOOR STRIP (bottom row, the same width as piece 1, about 8 times wider than tall): a muted blue-violet matte vinyl floor seen straight on from the side as a flat horizontal band. Along its TOP edge runs a thin pale lavender lip, about one eighth of the strip height. The lower part of the strip has one wide band that is only slightly darker than the rest. No tiles, no planks, no reflections, no sunlight patches.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

Before you finish, check each point and fix the image if any fails: (a) exactly six separate pieces in the layout above, none touching and none cut off; (b) no sunlight patches, shadows, highlights or reflections anywhere; (c) the window opening is the same flat light grey as the background with nothing inside it; (d) the four window corners have the same radius and the frame has the same thickness on all sides; (e) the wall color is identical in pieces 2, 4 and 5; (f) the strip ends are straight vertical cuts and nothing appears only once inside a strip; (g) no people, seats, poles, straps, lamps, doors, posters, text or scenery; (h) flat side view with perfectly horizontal lines.
Match image 1's wall and frame colors and its soft painterly look first.
```
