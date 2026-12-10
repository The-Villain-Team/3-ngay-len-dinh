# Prompt mẫu đã chứng minh (thử nghiệm ChatGPT, trước 2026-12-03)

> Ba prompt dưới đây do user dùng (soạn cùng Claude Desktop) để thử ChatGPT; kết quả đạt vibe của `REF.png` và là lý do chọn workflow ChatGPT (DL-539).
> **Đây là chuẩn để so:** prompt mới cho cùng loại asset phải giữ cấu trúc và các câu then chốt của mẫu tương ứng (`PROMPT_GUIDE.md` §0, §2).
> Ảnh nằm ngoài repo: `D:\Project\3ngaylendinh\fe-experiment\result\scene_d1_bao\chatgpt\` (gọi tắt `chatgpt\`).
> Prompt giữ **nguyên văn** (kể cả tên "REF1" = `REF.png`). Không sửa mẫu; muốn cải tiến thì thêm mẫu mới có kết quả kèm theo.
> **Kết quả thử chỉ là thử nghiệm, không phải thiết kế chính thức (DL-541):** bảng Báo ở M1 chưa được duyệt; trong M2 nó đóng vai "thiết kế đã duyệt" chỉ để thử.
> Với asset thật, ảnh 2 phải là thiết kế **user đã duyệt**; mỗi thành phần sẽ còn tinh chỉnh khi làm thật.
> **Thêm 2026-12-03: M4** = bản làm thật đầu tiên của nhân vật (Báo, 5 vòng, user duyệt tạm), có khối quy tắc bắt buộc, tuổi, đồng bộ/thực tế 3 góc. **Nhân vật mới dùng M4 làm mẫu chuẩn** (M1 là bản gốc để hiểu lịch sử).

| # | Loại | Ảnh đính kèm | Kết quả | Kích thước ra |
|---|---|---|---|---|
| M1 | Nhân vật: bảng thiết kế (character sheet) | `chatgpt\REF.png` + `chatgpt\Character_REF.png` (2 nhân vật cắt từ REF) | `chatgpt\Character_Result.png` | 1536×1024, RGB không alpha, nền xám nhạt phẳng |
| M2 | Ảnh cận cảnh đồ vật điều tra | `chatgpt\REF.png` + `chatgpt\Character_Result.png` (bảng thiết kế Báo) | `chatgpt\Investigate_Result.png` | 1254×1254, RGB, tràn khung |
| M3 | Cảnh ngoài cửa sổ (panorama) | `chatgpt\REF.png` | `chatgpt\Background_Result.png` | 1536×1024, RGB, tràn khung |
| M5 | Nhân vật ở **đồ họa B** (màn investigate: ink graphic novel, semi-realistic), toàn thân — Báo v3, **user duyệt 2026-12-05** (DL-543) | `ArtSource\WorldArt\Characters\NPC_BAO_Sheet.png` + ảnh thử S3_L2 | `ArtSource\_Reference\WorldArt\InvestigateCharacter_REF.png`; prompt nguyên văn ở `.prompt.md` cùng tên (không chép lại ở đây) | 1024×1536, RGB, nền xám nhạt phẳng |
| M4 | Nhân vật: bảng thiết kế **chặt** (quy tắc bắt buộc, tuổi, đồng bộ/thực tế 3 góc) — Báo vòng 5, **user duyệt tạm 2026-12-03** | `ArtSource\_Reference\REF.png` + `ArtSource\_Reference\WorldArt\Character_REF.png` + ảnh vật mẫu (vòng đeo tay) | `fe-experiment\work\char_bao\GPT_05.png` | 1536×1024, RGB, nền xám nhạt phẳng |

---

## M1. Nhân vật — bảng thiết kế Báo

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy).

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those two characters: an adult, drawn at the same scale and with the same body template as the girl, NOT a child, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

CHARACTER "BAO" (keep this design exactly the same in every image):
- Young adult man, slim ordinary build, skin Peach Skin #F5C0B1.
- Short black hair, soft rounded masses, slightly messy fringe. Hair hugs the head, not wider than the head.
- Short-sleeve sports tee in Warm Amber #F4BE8A, collar trim and sleeve-cuff trim in Night Blue #343C74.
- Knee-length sports shorts in Deep Indigo #2D346C with a thin Soft Blue #A9C3E8 stripe down each side.
- Simple off-white sneakers #FFF1E6 with Soft Rose #D77A91 soles.
- Small sports watch on his LEFT wrist: round face, Night Blue strap, dark face with tick marks only.
- One small skin-colored adhesive bandage on his LEFT cheek.
- Watch and bandage are subtle, no more noticeable than the clothing details. No other accessories.

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere.

TASK: A character reference sheet of Bao on a plain flat light-grey background, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping, standing relaxed with both arms hanging at his sides:
1) three-quarter view facing the viewer's LEFT (watch and bandage visible),
2) pure side view facing the viewer's LEFT,
3) front view.
Identical hair, outfit, watch and bandage in all three. No props, labels, arrows or swatches.

If the proportions still differ from image 2, I will ask you to redo it, so match image 2's body proportions first.
```

**Kết quả:** đúng khuôn người của REF (đầu to vừa ≈ 3.5–4 đầu cho cả người, bàn tay "găng" nhỏ, mắt elip đặc, không mũi/miệng, gần như không nếp vải,
viền mảnh cùng tông), đúng màu theo HEX, đồng hồ và băng keo thấy được nhưng không nổi bật, 3 góc nhìn giống nhau. Nền xám nhạt phẳng, không bóng.
Điểm cần chú ý: Báo trông **trẻ** (gần thiếu niên) dù prompt nói "adult, NOT a child" — trong phong cách này dấu hiệu người lớn rất nhẹ (cô gái REF cũng trẻ).

**Vì sao đạt (bài học):**
1. **Phong cách đi bằng ảnh, không bằng chữ.** Ảnh 1 = cả cảnh (vibe chung); ảnh 2 = **ảnh cắt riêng chủ thể cùng loại** từ REF, nhân vật to rõ → ChatGPT chép khuôn người chính xác hơn so với nhìn nhân vật nhỏ trong cả cảnh.
2. **"EXACTLY the same style … Copy them as closely as possible" + danh sách thuộc tính nhìn thấy được**, gọi bằng từ cụ thể: *tiny mitten hands, small solid dark oval eyes, no nose, no mouth, almost no fabric folds, no muscle or joint lines, thin soft outline slightly darker than the local color*. Không dùng tính từ chung chung ("cute", "warm").
3. **Rào hai phía:** *NOT a child, NOT taller and more realistic, NOT chibi-er than them* — chặn cả hai hướng ChatGPT hay trôi.
4. **Tách phong cách khỏi nội dung:** *Do not copy their faces, hair, clothes or colors, only the drawing style and body template.*
5. **Thẻ thiết kế khoá:** tên nhân vật + "keep this design exactly the same in every image"; mỗi món: loại cụ thể + màu (tên + HEX) + chi tiết viền; phụ kiện có **bên trái/phải**; đồ vật điều tra: *subtle, no more noticeable than the clothing details* (cùng độ nổi); *No other accessories*.
6. **Ánh sáng trung tính** (một dòng) + **cấm chữ** (một dòng).
7. **TASK ở cuối, cụ thể về sản phẩm giao:** loại ảnh (reference sheet), nền phẳng xám nhạt, tỉ lệ khung, số lần vẽ, góc nhìn từng cái, cùng thang, không chồng nhau, tư thế tay; *No props, labels, arrows or swatches* (ChatGPT hay tự thêm nhãn/ô màu vào character sheet).
8. **Hướng mặt chọn theo chi tiết điều tra:** đồng hồ và băng keo ở bên TRÁI của Báo → quay mặt về phía TRÁI người xem thì bên trái của Báo hướng ra người xem, nên thấy được.
9. **Câu ưu tiên ở cuối:** nói thẳng điều quan trọng nhất (khớp tỉ lệ ảnh 2) và rằng sẽ bắt vẽ lại nếu sai.

---

## M2. Ảnh cận cảnh đồ vật điều tra — đồng hồ của Báo

```text
Attached image 1 (REF1) is the art style reference. Attached image 2 is the official character sheet of Bao, who already matches the style of REF1.

Draw a square 1:1 CLOSE-UP INSPECTION IMAGE of the sports watch on Bao's LEFT wrist, for an "investigate" screen in a 2D game.

The watch must be the same design as in image 2 (round face, Night Blue strap, muted dark face with simple tick marks only), and his arm, skin and Warm Amber sleeve must match image 2 in color and style. Keep the same drawing style as REF1: soft cel-shaded, clean rounded shapes, soft edges, thin inner lines slightly darker than the local color, no thick black outlines. Not photorealistic and not 3D.

Composition:
- The watch is centered and large in the frame. His wrist and part of his forearm are visible, and the edge of his sleeve is softly visible at one side.
- Slightly more detail than the full-body sprite is allowed (strap holes, two small side buttons, a thin bezel), but still the simple shapes and flat colors of image 2. Do not make it realistic.
- Background: a soft, slightly blurred continuation of his arm and clothing in the same palette, calm and uncluttered. No objects, no floor, no room.
- Full-bleed square image, no border, no frame, no rounded corners.

Lighting: flat, even, soft. No cast shadow, no rim light, no reflection or glare on the watch glass.
No text, letters, numbers, brand names or logos on the watch or anywhere in the image.
```

**Kết quả:** cùng thiết kế đồng hồ với bảng Báo (dây xanh đêm, mặt tối, vạch), tay áo cam viền xanh đúng màu; hình phẳng mềm, không bóng loáng, không chữ số.

**Vì sao đạt:**
1. **Chuỗi tham chiếu:** ảnh 1 = phong cách (REF), ảnh 2 = **thiết kế đã duyệt** của chính nhân vật ("who already matches the style") → giữ thiết kế và phong cách cùng lúc.
2. **Nói mục đích trong game** ("close-up inspection image … for an investigate screen") → ChatGPT tự chọn bố cục đúng loại.
3. **Cho phép thêm chi tiết nhưng có giới hạn và liệt kê cụ thể** (lỗ dây, hai nút bên, viền mặt) + *still the simple shapes and flat colors … Do not make it realistic* — cận cảnh là chỗ ChatGPT dễ trôi sang ảnh thật/3D nhất.
4. **Nền là phần kéo dài mờ của chính cơ thể/quần áo** → ảnh tràn khung mà không bịa phòng ốc, đồ vật.
5. **Định dạng giao:** vuông 1:1, tràn khung, không viền/khung/bo góc (khung do UI vẽ).
6. **Chặn riêng các lỗi của đồng hồ:** không phản chiếu/loá trên kính; không chữ, **số**, thương hiệu trên mặt đồng hồ.

---

## M3. Cảnh ngoài cửa sổ — panorama

```text
The attached image (REF1) is a game screenshot of a metro train interior. Look ONLY at the outdoor scenery visible through the train windows: the blue sky with big soft clouds, the pale blue city buildings, the long horizontal bridge, the calm river with a small white sailboat, and the green trees on the riverbank.

Paint that same outdoor scenery as a wide panoramic background, copying exactly how it is drawn in REF1:
- the same soft painterly cel-shaded look and brush feel, the same soft edges
- the same colors and color mood (clear blue sky getting lighter toward the horizon, white clouds with pale pink-lavender undersides, hazy blue-grey buildings, lavender-blue bridge, blue river with soft light ripples, rounded green trees)
- the same atmospheric depth: far things pale and low contrast, near things (trees) a bit stronger
- the same level of detail and simplicity. Not more detailed, not more realistic.

Do NOT draw the train, window frames, seats, poles, characters, UI or any reflections. Only the outdoor view.

Composition (landscape 3:2):
- Top: mostly sky with a few large rounded clouds.
- Middle band: a low row of buildings and one long elevated bridge running perfectly HORIZONTAL across the ENTIRE width at one constant height (no slope, no curve).
- Bottom: calm river with one small white sailboat, and rounded green trees along the near bank.
- The left and right edges should look similar so the image can be cropped anywhere horizontally.
- Soft, even daylight, no strong sun, no lens flare, no light rays, no glare.
- No text, letters, numbers, signs, billboards or logos. No people.
```

**Kết quả:** rất gần phần cảnh thấy qua cửa sổ của REF: trời xanh nhạt dần về chân trời, mây lớn mặt dưới hồng-tím nhạt, nhà xanh xám mờ, cầu
tím-xanh nằm ngang một độ cao suốt chiều rộng, sông, thuyền buồm, cây. Hai mép trái/phải tương tự nhau. Trời hơi đậm và trong hơn REF (REF bị
lớp nắng/bloom của toa phủ lên; phần đó sẽ do Unity làm).

**Vì sao đạt:**
1. **Chỉ chỗ cần nhìn trong ảnh tham chiếu:** *Look ONLY at the outdoor scenery visible through the train windows* + **kê lại nội dung thấy được** trong REF (trời, mây, nhà, cầu, sông, thuyền, cây).
2. **"copying exactly how it is drawn in REF1" + màu tả bằng lời rất cụ thể**, đọc ra từ REF (*pale pink-lavender undersides, hazy blue-grey buildings, lavender-blue bridge*) — tả độ ngả màu chứ không chỉ tên màu.
3. **Quy tắc độ sâu** bằng một câu (xa nhạt, ít tương phản; gần đậm hơn) + rào *Not more detailed, not more realistic.*
4. **Liệt kê thứ phải bỏ** (toa, khung cửa, ghế, cột, nhân vật, UI, phản chiếu) vì chúng có trong ảnh tham chiếu.
5. **Bố cục theo dải** (trên/giữa/dưới) + **ràng buộc phục vụ game:** cầu nằm ngang một độ cao suốt chiều rộng (để nhìn qua nhiều cửa sổ vẫn liền), hai mép giống nhau (cắt ở đâu cũng được).
6. **Ánh sáng ban ngày đều**, không nắng gắt/loá/tia sáng; không chữ, biển hiệu, người.

---

## M4. Nhân vật — bảng thiết kế Báo, bản chặt (vòng 5, user duyệt tạm 2026-12-03)

> Kế thừa M1. Năm vòng (`work\char_bao\PROMPT_01..05.md`): 01 = M1 sửa theo template; 02 = vòng đeo tay thay đồng hồ; 03 = thêm khối MANDATORY RULES + mô tả chi tiết (sửa màn hình dọc, chân mày);
> 04 = quy tắc R8 (tay phải ở xa lộ rõ); 05 = AGE LOOK + R9 (tuổi) + R10/R11 (đồng bộ, thực tế 3 góc) + `VIEW VISIBILITY`. Mỗi vòng giữ nguyên prompt trước, chỉ thêm.
> Thứ tự số của R trong prompt không theo 1..11 vì mỗi vòng chèn thêm; khi tạo prompt mới hãy xếp R1…R11 theo `PROMPT_GUIDE.md` §2.5.

```text
Attached image 1 is the full art reference. Attached image 2 shows two characters from it (a standing girl and a seated boy). Attached image 3 is a photo of a fitness-tracker band, used ONLY as the shape reference for the band Bao wears.

Draw a new character in EXACTLY the same style as the two characters in image 2. Copy them as closely as possible:
- the same body proportions (head-to-body ratio, head size vs shoulders, leg length, arm thickness, tiny mitten hands, small shoes)
- the same face style (small solid dark oval eyes, no nose, no mouth)
- the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)
- the same outline (thin, soft, slightly darker than the local color), the same soft colors and the same hair rendering
He must look like he belongs in the same game and the same scene as those two characters: a grown adult in his early twenties, drawn at the same scale and with the same body template as the girl, NOT a child, NOT a teenager, NOT taller and more realistic, NOT chibi-er than them.
Do not copy their faces, hair, clothes or colors, only the drawing style and body template.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in a given view (see R11).
R2. The face has ONLY two small solid dark oval eyes. NO eyebrows, NO eyelashes, NO nose, NO mouth, NO blush, NO cheek marks, NO lines or strokes above the eyes. The skin between the headband and the eyes is plain smooth skin.
R3. No strand of hair may hang in front of the headband, over the forehead or over the eyes. Hair exists only above the headband, and around and behind the ears.
R4. The tracker band follows the orientation rule below exactly. Wherever the screen is visible it is HORIZONTAL (wider than tall). Never draw it upright along the forearm.
R5. Every color area is ONE perfectly flat, uniform fill with soft shape edges. No blotches, no uneven patches, no speckles, no bright spots, no glow, no burnt-out highlights, no gradients inside clothing, skin or hair.
R6. All three views show the identical character: same hair shape, same headband, same shirt band, same shorts, same shoes, same tracker band, same bandage, same proportions.
R7. Do not add text, letters, numbers, logos, symbols or icons anywhere.
R10. SYNC: the three views are one single character turned around, not three different drawings. Same hair shape, headband, shirt, chest band, shorts, stripes, shoes, tracker band, bandage, colors, outline thickness and proportions. All three figures stand on the same ground line and have exactly the same height, and the same features sit at the same heights in all three: top of the headband, eyes, shoulders, shirt hem, shorts hem, knees, wrists, shoe soles.
R11. PHYSICAL REALISM OF EACH VIEW: draw each view exactly as that real figure would look from that angle. A detail that would be visible from that side is drawn; a detail that would really be hidden from that angle (behind the body, behind an arm, on the far side of the head or body, or turned away from the viewer) must stay hidden or be seen only at its true foreshortened edge. NEVER draw a hidden detail anyway just to show it. Use the VIEW VISIBILITY list in the TASK. The only deliberate exception is R8 (his right hand in view 1 is shown fully).
R9. AGE: Bao must read at first glance as a young working adult of about 23 years old: clearly older than the seated boy in image 2 and clearly NOT a schoolboy or teenager. Show this ONLY through the proportions and shapes listed in the AGE LOOK block of the character card, drawn in the same flat simple style. Do NOT use wrinkles, stubble, beard, realistic anatomy or any detail not listed. Do not change anything else.
R8. In the three-quarter view (view 1), his RIGHT hand (the hand on the viewer's left side of the image) must be fully visible and fully readable as a hand, exactly like his left hand: the same mitten-hand shape, the same size, and the same soft crease line that separates the fingers from the palm, fully drawn and NOT covered or cut off by the shirt, the torso or the shorts. His right arm hangs straight down slightly apart from the body so that the whole right hand shows clearly beside the hip, with a small gap of background or leg visible between hand and torso. His right hand must not look missing, cut off or hidden. This changes ONLY the visibility of the right hand: do not redesign the hand style, and do not change anything else in the character, the colors or the other views.

CHARACTER "BAO" (keep this design exactly the same in every image):
- Person: young adult man in his early twenties, lean and fit but ordinary build (no muscle lines), slightly taller than the girl, skin Peach Skin #F5C0B1. Confident, showy posture: chest slightly out, chin slightly raised, both arms hanging relaxed at his sides.
- Face: two small solid dark oval eyes only (R2). No eyebrows, no nose, no mouth. One small skin-colored adhesive bandage on his LEFT cheek: a small rounded rectangle, slightly darker than the skin, placed on the cheek below the eye, with a tiny pad in the middle, no text.
- Hair: short black hair, soft rounded masses. The front is pushed up into 4 or 5 short soft rounded tufts that point up and slightly forward, all sitting ABOVE the headband (R3). The sides are short, tucked above and around the ears, and the back is short. The hair hugs the head and is not wider than the head; the tufts rise only a little above the head. No long fringe, no strands over the forehead.
- Headband: one thin sports sweatband in Warm Cream #F8E2D2 wrapping around the forehead horizontally, fully visible, sitting low on the forehead just above the eyes with plain skin between it and the eyes. Flat plain band, no pattern, no text, no knot.
- Shirt: fitted short-sleeve running tee in Warm Amber #F4BE8A, clean and new. One single diagonal band in Night Blue #343C74 crossing the chest from the shoulder down to the opposite side of the waist, plain color band with straight edges. Collar trim (round neckline) and the two sleeve-cuff trims also in Night Blue #343C74.
- Shorts: knee-length running shorts in Deep Indigo #2D346C with a thin Soft Blue #A9C3E8 stripe running down the outer side of each leg.
- Shoes: clean running shoes in off-white #FFF1E6 with Soft Rose #D77A91 soles, looking brand new, small and simple.
- Tracker band (his only accessory) on his LEFT wrist: a slim fitness-tracker band for runners, NOT a round watch, with the same kind of shape as the band in image 3 but redrawn in the flat simple style of image 2, small and not a photo. Details: a narrow rubber strap in Night Blue #343C74 wraps once around the wrist and shows as a horizontal band across the wrist; on the outer side of the wrist sits a small rounded-rectangle screen with a thin light grey-silver frame, the screen very dark navy, showing only two or three short simple light-blue horizontal bars (no digits, no icons). ORIENTATION: the long side of the screen runs HORIZONTALLY around the wrist, across the width of the wrist (perpendicular to the forearm), the same direction as the strap; the screen is about twice as wide as it is tall. In image 3 the band is photographed upright, but on Bao's hanging arm it must be turned so the screen lies horizontally across the wrist. A tiny strap buckle only. Do not copy the photo's text, numbers, icons, glare or shading.
- AGE LOOK (these shapes make him read as about 23, not as a teenager; keep the flat simple style of image 2, no realism):
  * Face: a slightly longer and narrower soft oval than the seated boy's round face, with a visible but soft jawline and a slightly squarer chin. No plump round cheeks. The lower half of the face is a little longer.
  * Eyes: still two solid dark ovals, but slightly smaller than the seated boy's eyes, with more space between them, set at the middle height of the face (not low on the face). A calm, confident look, no big childlike eyes.
  * Ears: small.
  * Neck: clearly visible, slightly longer and thicker than the girl's neck.
  * Shoulders: broad and straight, clearly wider than the head (about one and a half head-widths), with the chest slightly filled out.
  * Torso and legs: a longer torso and longer legs than the seated boy; the whole figure is about half a head taller than the girl. The tee fits his shoulders and chest well, not oversized, with the sleeves ending at mid upper arm.
  * His head is a little smaller in proportion to his body than the seated boy's head, while staying inside the same head-to-body template as the girl.
- Hands: both hands are the same small mitten hands as in image 2, each with one soft crease line; both fully visible in the views as described in R8.
- Tracker band, bandage and outfit are subtle, no more noticeable than the other clothing details. No other accessories (no bag, no medal, no race number, no glasses, no necklace, no second watch).

Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.
No text, letters, numbers or logos anywhere (the chest band is a plain color band, no writing).

TASK: A character reference sheet of Bao on a plain flat light-grey background, landscape 3:2. Show the SAME character three times, full body, same scale, side by side, not overlapping, standing with both arms hanging at his sides:
1) three-quarter view facing the viewer's LEFT (tracker band on his LEFT wrist and bandage on his LEFT cheek both visible; BOTH hands fully visible with their crease lines, including his RIGHT hand on the viewer's left, per R8),
2) pure side view facing the viewer's LEFT (tracker band visible, screen horizontal across the wrist),
3) front view (tracker band on the wrist on the viewer's RIGHT side, bandage on the cheek on the viewer's RIGHT side, because that is his left; the screen is seen edge-on here, see VIEW VISIBILITY).
VIEW VISIBILITY (follow exactly, R10 and R11):
- View 1 (three-quarter, facing the viewer's LEFT, so the viewer sees his LEFT side and front): his left cheek with the bandage, left eye and right eye (the far eye slightly narrower), headband, left ear, the left wrist's outer side with the tracker screen fully visible, the chest band, the left stripe of the shorts; his right hand shown fully per R8. The back of the head and the far (right) cheek are not shown.
- View 2 (pure side, facing the viewer's LEFT, so the viewer sees only his LEFT side): ONE eye, ONE ear, the left cheek with the bandage in profile, the tracker band on the left wrist seen from the side with the screen horizontal, the left arm in front, the left stripe of the shorts, the chest band seen only where it crosses the near side of the torso. His right arm, right hand, right cheek, right eye and the far stripe are hidden behind the body and are NOT drawn.
- View 3 (front, facing the viewer): both eyes, both ears, the bandage on his left cheek (on the viewer's RIGHT), the full headband, the full chest band, both sleeve cuffs, both outer stripes of the shorts, both shoes. His left wrist hangs at the viewer's RIGHT with its outer side turned away from the viewer, so the tracker screen faces sideways and is seen only edge-on as a thin dark sliver with the strap around the wrist; do NOT draw the full screen face here. The right hand shows its normal hand shape.
Identical hair, headband, outfit, tracker band and bandage in all three, except for what is naturally hidden as listed above. No props, labels, arrows or swatches.

Before you finish, check each point and fix the image if any fails: (a) no eyebrows and no hair over the forehead; (b) tracker screen horizontal wherever it is visible, and seen edge-on in the front view; (h) the three figures have the same height and the same feature heights, and nothing hidden is drawn (no far-side eye, ear, arm or stripe in the side view); (c) all flat colors uniform with no spots; (d) bandage on his left cheek; (e) no extra items; (g) he reads as a young working man of about 23: longer narrower face, small eyes at mid-face, visible neck, broad shoulders, long torso and legs, not a teenager; (f) in view 1 his right hand is fully visible with its crease line like the left hand, not hidden by the body.
If the proportions still differ from image 2, I will ask you to redo it, so match image 2's body proportions first.
```

**Kết quả** (`GPT_05.png`): ba góc cùng chiều cao và cùng độ cao chi tiết; mặt chỉ có hai mắt chấm, không chân mày, trán sạch; tóc dựng trên băng đô; vòng đeo tay nằm ngang ở cổ tay trái,
thấy trọn mặt ở góc 3/4, thấy bên ở góc nghiêng, chỉ thấy dây + mép ở góc chính diện; băng dán má trái; tay phải ở xa lộ đủ ở góc 3/4; góc nghiêng chỉ một mắt, một tai, không tay/sọc phía xa;
Báo đọc ra lớn tuổi hơn M1 (mặt thon, cổ rõ, vai rộng). Màu phẳng đều. Chưa có bản đo kỹ (khuôn người đặt cạnh `Character_REF.png` là việc của bước chấm chính thức).

**Vì sao tốt hơn M1 (bài học thêm):**
1. **Khối `MANDATORY RULES` (R1–R11) trước thẻ nhân vật:** ra lệnh "vẽ đúng và đủ, không đoán, không thêm" thay vì để ChatGPT tự điền chỗ trống.
2. **Mỗi lỗi đã gặp thành một câu cấm đúng chỗ:** không chân mày, không lọn tóc đè trán, màu phẳng đều, không chữ/icon.
3. **Tả hướng và vị trí cụ thể:** "long side runs HORIZONTALLY across the wrist", bên TRÁI/PHẢI, cỡ so với ảnh 2; ảnh vật mẫu chỉ là "shape reference" và nói rõ cách xoay.
4. **Khối `AGE LOOK` + R9:** tuổi bằng tỉ lệ/hình khối so với nhân vật có sẵn ở ảnh 2, không bằng nếp nhăn/râu.
5. **`VIEW VISIBILITY` + R10/R11:** từng góc thấy gì, che gì; ba góc là một người xoay; chi tiết bị che thật thì không vẽ.
6. **Ngoại lệ có chủ đích ghi thành quy tắc riêng (R8):** "this changes ONLY the visibility … do not change anything else".
7. **Câu tự kiểm tra cuối** (a)…(h) liệt kê đúng các lỗi đã từng gặp.
---

## M5. Nhân vật ở đồ họa B (màn investigate) — Báo v3 (user duyệt 2026-12-05)

> Prompt nguyên văn + lịch sử vòng + đầu vào mẫu: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.prompt.md`. Khung cho nhân vật khác: `fe-world-art/INVESTIGATE_CHARACTER_STYLE.md` §2.3.
> Điểm mới so với M4: khối **RENDERING STYLE** + **DETAIL LEVEL** (đổi cách vẽ, giữ người); **R13 kiểm kê đủ món** (gồm cả hai tay, hai chân, giày);
> **R14 ngân sách chi tiết** (để dành chi tiết siêu nhỏ cho màn cận cảnh, đều cho mọi món); khối **ITEM DETAIL** từng món; R9 bắt vẽ tay phía xa ở góc 3/4.

## Điểm chung của cả ba (công thức)

`[1 Vai trò từng ảnh đính kèm] → [2 Nhiệm vụ một câu + dùng vào đâu trong game] → [3 "EXACTLY the same style as image N" + thuộc tính
nhìn thấy được] → [4 Rào hai phía: NOT more X, NOT more Y] → [5 Tách phong cách / nội dung] → [6 Thẻ nội dung cụ thể: loại vật, màu tên + HEX,
bên trái/phải, độ nổi] → [7 Bố cục + định dạng giao] → [8 Ánh sáng trung tính] → [9 Cấm chữ / cấm thêm thứ] → [10 Câu ưu tiên]`

Từ M4 (nhân vật), thêm hai bước: **[11 Khối MANDATORY RULES trước thẻ]** và **[12 Câu tự kiểm tra cuối]** (`PROMPT_GUIDE.md` §0, §2.5).

Điều **không** có trong cả ba: khối mô tả phong cách chung chép từ ARTGUIDE (bảng 11 màu, "warm welcoming atmosphere"…). HEX chỉ dùng cho **màu nội dung**
(áo, quần, dây đồng hồ), không dùng để tả phong cách.
