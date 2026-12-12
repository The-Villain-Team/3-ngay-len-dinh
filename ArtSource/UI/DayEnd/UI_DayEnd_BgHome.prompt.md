# UI_DayEnd_BgHome — nền phía sau màn tổng kết cuối ngày (phòng nhân vật chính, đã về nhà) — vòng 02

## Tóm tắt (tiếng Việt, 2–3 dòng)
Vòng 01 lấy nhầm ảnh mốc (nền REF có phối cảnh sâu). User (2026-12-13): lấy **đúng nền đang dùng trong màn Investigate trong game**
(`UI_FocusView_NPC_BAO_Background.png`: tường toa nhìn thẳng, gạch chéo dày khắp mặt tường, đồ vật viền mực). Vòng 02 giữ nội dung phòng của vòng 01,
đổi ảnh đính kèm + cách vẽ + góc nhìn cho khớp nền đó: **nhìn thẳng vào bức tường phòng**, phẳng, khung 16:9.

## Từ yêu cầu → prompt (tiếng Việt, ngắn)
| Ý user / team | Claude đưa vào prompt thành | Ghi chú |
|---|---|---|
| "nhân vật chính đã về nhà rồi" | bức tường phòng trọ nhỏ của bạn trẻ thành phố VN, buổi tối, không người | **PROPOSED** (GDD không tả nhà) |
| "background hiện tại trong game khi investigate" = nền trong PREVIEW_B | đính `BG05_16x9_PREVIEW.png` (cùng tranh với `UI_FocusView_NPC_BAO_Background.png`, có sẵn cảnh ngoài cửa sổ); chép cách vẽ + bố cục nhìn thẳng (dải trần trên, tường giữa, chân tường + sàn dưới), không chép đồ trong toa | thay cho ảnh REF của vòng 01 |
| thời điểm | chạng vạng tối: cửa sổ trời chàm-tím, viền cam, vài ô cửa nhà xa sáng | PROPOSED |
| "vừa về nhà" | balo treo móc cạnh cửa, giày để dưới; đèn bàn vừa bật | PROPOSED |
| đồng bộ UI | bên trái tối + yên cho chữ "NGÀY 1 / Kết thúc hành trình"; đèn bàn ấm ở giữa-phải (sau tay + điện thoại) | theo vị trí chữ và tay trên màn |

Bỏ so với vòng 01: góc giường ở tiền cảnh (phá kiểu nhìn thẳng phẳng của ảnh mốc).

## Ảnh cần đính kèm (đúng thứ tự)
1. `D:\Project\3ngaylendinh\fe-experiment\work\investigate_video\BG05_16x9_PREVIEW.png` — chính là nền phía sau bản PREVIEW_B (= nền Investigate trong game, có cảnh ngoài cửa sổ) — **cách vẽ + bộ màu + kiểu bố cục nhìn thẳng** (không lấy đồ trong toa)

## Prompt (copy nguyên khối dưới đây vào ChatGPT, mở chat MỚI)
```text
Attached image 1 is the background my 2D narrative game uses RIGHT NOW on its "investigate" screen: the wall of a train carriage seen straight on. Use image 1 for THREE things only:
- its DRAWING STYLE: deep indigo ink outlines (not black); every large surface (wall, ceiling band, skirting band, floor) covered with a dense, fine, diagonal hatching texture that looks like soft woven strokes; objects drawn with clean ink outlines, flat color fills and fine hatching for their shading; a soft, slightly desaturated, calm look;
- its COLOR FAMILY: muted indigo-violet walls, a darker indigo band at the top and at the bottom, cream, warm red, fresh green, soft blue;
- its LAYOUT TYPE: a FLAT, FRONT-FACING view of one wall: a darker band along the top edge (ceiling edge), the big wall in the middle, a darker skirting band and a strip of floor along the bottom edge, objects standing or hanging against that wall, all seen straight on with almost no perspective.
Do NOT copy its content: no train window and no river/city view from it, no rules sign, no route map, no fire extinguisher, no carriage. Do not copy the plant pot either (draw a new small plant as described below).

Draw ONE new background in exactly that style and that front-facing layout: one wall of the small bedroom of a young adult in a Vietnamese city, in the early evening (blue hour), right after he came home at the end of a long day. There are NO people in the picture.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt):
R1. ONE STYLE: same ink outlines, same dense diagonal hatching texture on every large surface, same flat fills and the same level of detail as image 1. NOT a photograph, NOT 3D, NOT a soft painterly anime background, NOT a vector style without texture.
R2. VIEW: perfectly front-facing like image 1. The back wall of the room is parallel to the picture. A darker band runs along the top edge (about the top 8% of the picture: the ceiling edge with a simple cornice line). A darker skirting band and a strip of floor run along the bottom (about the bottom 17% of the picture). All horizontal lines are perfectly HORIZONTAL across the ENTIRE width (no slope, no curve); all vertical lines perfectly VERTICAL. Objects show only their front faces, with at most a very slight hint of their side, like the plant pot and the extinguisher in image 1.
R3. ROOM CONTENT, LEFT TO RIGHT (only these things, nothing else):
  - LEFT part (from the left edge to about 30% of the width): the closed wooden door of the room, seen straight on, its left side cut by the left picture edge. On the wall right next to the door: two simple wall hooks; a dark navy backpack hangs on one of them, slightly slumped as if just hung there. On the floor strip below it: a pair of sneakers side by side, placed a little carelessly. This left part is CALM and fairly DARK (away from the lamp): large quiet surfaces, little detail, no bright spots.
  - CENTER and slightly right (about 35% to 75% of the width): a simple wooden study desk standing against the wall, a wooden chair pushed under it. On the desk top: a small desk lamp that is switched ON, a closed laptop, a short stack of three or four books lying flat, one mug, one small green plant in a small pot. On the wall above the desk: ONE home window with a light frame and a thin cream curtain pulled open to one side, showing the evening city outside.
  - RIGHT part (from about 78% of the width to the right edge): a standing electric fan (round, with a protective cage), switched off, standing on the floor strip; behind and beside it a narrow wooden wardrobe, its right side cut by the right picture edge.
R4. WINDOW VIEW: an early-evening blue-hour sky: deep soft indigo at the top fading to violet, a thin warm orange band just above the skyline; below it, distant apartment blocks and low roofs as simple soft shapes with light ink and little hatching, a few small windows lit warm yellow. Lower contrast than the room. No readable buildings, no signs, no billboards, no moon, no stars.
R5. LIGHT: only two lights. (a) The desk lamp: a warm golden pool of light on the desk top and on the wall just behind the lamp, fading softly outward. (b) Cool soft indigo light from the window. The rest of the wall is in soft cool indigo-violet evening shade, never black. No ceiling lamp. No lens flare, no light rays, no bloom, no glow halo, no glare on the glass.
R6. PALETTE (image 1's family, a little darker because it is evening): walls a muted indigo-lavender like image 1's wall; darker indigo top band and skirting band like image 1; warm honey-brown wood for the door, desk, chair and wardrobe; cream for the curtain and lamp shade; the backpack dark navy; small accents of fresh green (plant) and warm muted red (mug or one book spine). The brightest area of the whole picture is the lamp pool on the desk. NO color filter over the whole picture, NO purple haze, NO grey desaturated look.
R7. NO PEOPLE, no hands or body parts, no pets, NO phone. No text, letters, numbers, logos, signs, posters, calendars, clock faces, screens with images, or icons anywhere (book spines are plain colors, the laptop is closed, the wall is bare apart from what is listed).
R8. DETAIL: every object clearly built like the objects of image 1 (a few hatching lines for wood grain, folds on the curtain, the fan's cage as a simple ring grid, the lamp with a visible arm and shade), but keep shapes LARGE and READABLE because the picture is shown blurred and darkened behind other UI. No clutter: no cables, papers, clothes on the floor, stickers.

COMPOSITION: LANDSCAPE, as wide as you can make it (16:9 if possible, otherwise 3:2 at 1536 x 1024). If you make 3:2, it will be cropped to 16:9 by cutting about 80 px from the top and 80 px from the bottom, so keep the window, the desk top, the lamp, the backpack and the fan inside the middle 864 px of height (the top band and the floor strip may be cut a little).

Before you finish, check each point and fix the image if any fails: (a) same ink outlines and dense diagonal hatching texture as image 1 on every large surface; (b) flat front-facing wall like image 1, top band + wall + skirting band + floor strip, horizontals perfectly horizontal; (c) left to right: door + hanging backpack + sneakers / desk with lit lamp, closed laptop, books, mug, small plant, window with curtain above it / standing fan + wardrobe; nothing from the train and nothing else added; (d) the lamp pool is the brightest area, the left part is calm and fairly dark, the window shows an indigo-to-violet sky with a thin orange band and a few lit windows; (e) colors from image 1's family (indigo-lavender wall, darker bands, honey wood, cream), no purple haze, no grey look; (f) no people, no phone, no text, numbers, posters, clocks or screens; (g) landscape, important objects inside the safe middle area.
```

## Tiêu chí đạt (Claude sẽ kiểm ở bước 4)
- Đặt cạnh `BG05_16x9_PREVIEW.png` thấy rõ cùng một bộ: nét, gạch chéo dày, màu, kiểu nhìn thẳng.
- Đọc ra ngay "phòng mình, buổi tối, vừa về"; bên trái tối yên cho chữ; đèn bàn ấm ở giữa-phải.
- Không người, không điện thoại, không chữ/số/poster/đồng hồ; cắt 16:9 không mất đồ quan trọng.

## Sau khi vẽ
Tải PNG về `D:\Project\3ngaylendinh\fe-experiment\work\end_screen\GPT_BG_02.png` (nhiều ảnh: `GPT_BG_02a.png`, `GPT_BG_02b.png`).
