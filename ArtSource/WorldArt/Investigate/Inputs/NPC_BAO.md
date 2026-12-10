# NPC_BAO (Báo): đầu vào Investigate

- **Trạng thái:** Claude điền 2026-12-05 từ các vòng thử đã duyệt; **file mẫu** cho 12 nhân vật còn lại. Ảnh A: `ArtSource/WorldArt/Characters/NPC_BAO_Sheet.png` (duyệt 2026-12-03, vòng 05) ·
  Ảnh B nhân vật: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png` (duyệt 2026-12-05, dáng thả tay) · Nền B: `InvestigateBackground_REF.png` (ảnh ghép, dáng nắm tay nắm) + `InvestigateBackground_Empty_REF.png` (nền trống) (duyệt 2026-12-05).
- **Xuất hiện:** Ngày 1, sự kiện xin ghế D1-E01 (đoạn Bến Thành → Nhà hát Thành phố), toa 1 đầy khách · **Điểm điều tra:** `BAO_OUTFIT`, `BAO_FACE_TAPE`, `BAO_WATCH`.

## 0. CHƯA CHỐT (hỏi user trước khi chạy prompt)
| # | Điểm | Ảnh đã duyệt nói | Mô tả trong game nói | Đề xuất của Claude |
|---|---|---|---|---|
| 1 | Người khác quanh Báo lúc bị điều tra | Ảnh nền đã duyệt: ghế băng **trống** | Lúc điều tra, Báo đứng cạnh ghế T1-04 của **nhân vật chính (đang ngồi)**, cô gái kẹp tóc hồng ngồi T1-03, T1-05/06 có khách (`SCENE_BRIEF` D1, DL-498); toa đầy (DL-505) | Giữ nền **không người** (đúng quy tắc nền, nhân vật nổi); hỏi user có muốn thêm khách ngồi mờ/cắt khung không |
| 2 | Ngoài cửa sổ | Trời xanh, thành phố ban ngày | Bến Thành → Nhà hát chạy **ngầm** (đường hầm) | Giữ thành phố ban ngày như ảnh duyệt (BASELINE) cho tới khi chốt BG3 |
| 3 | Pose chính thức ở màn investigate | Ảnh B mốc: thả hai tay; ảnh ghép: **tay phải nắm tay nắm** (user chọn 2026-12-05) | Sheet "dáng game": ưỡn ngực, **chống hông**; thoại: kêu "mệt vãi" sau marathon (giả vờ) | Dùng dáng nắm tay nắm (user đã chọn khi thử); hỏi có đổi sang chống hông / vẻ giả mệt không |
| 4 | Vẻ mặt | Tự tin, hơi khoe (user duyệt "vibe khoe mẽ") | GDD §8.1: "vẻ mệt mỏi"; thoại nói mệt | Đã chốt khoe mẽ (quyết định user ở Sheet); chỉ hỏi nếu muốn thêm chút "giả mệt" |

## 1. Nguồn đã đọc
- `ArtSource/WorldArt/Characters/NPC_BAO_Sheet.png` + `.prompt.md` (thẻ nhân vật, HEX, "Đầu vào user", 4 quyết định user).
- `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.prompt.md` (bảng đầu vào B đã duyệt), `InvestigateBackground_REF.prompt.md`, `InvestigateBackground_Empty_REF.prompt.md`.
- `Documentation/Design/CHARACTERDOCS.docx` (nhân vật 1: đồ tập, đồng hồ thể thao, nói dối tập luyện); GDD Ngày 1 §8.1 qua `fe-experiment\result\scene_d1_bao\SCENE_BRIEF.md`.
- `Data/Investigate/BAO.json`; `Data/Dialogue/D1_BAO_INTRO.json`, `D1_BAO_REQUEST.json` ("Anh mới thi chạy Marathon nên giờ mệt vãi!", đồng hồ báo 300m).

## 2. Đầu vào nhân vật (đã duyệt qua ảnh B, 2026-12-05)
| Mục | Nội dung | Nguồn |
|---|---|---|
| A. Tuổi, hoàn cảnh | Nam ~23, người đi làm trẻ; khoe mẽ, ra vẻ dân chạy bộ; nói dối vừa chạy marathon | Sheet, Docs, Thoại |
| B. Vóc dáng | Gầy khỏe, hơi cao; cơ mềm nhẹ, **không gân, không cơ phồng**; ưỡn ngực, cằm hơi hất | Sheet; User |
| B. Da, dấu vết | Da sáng hồng #F5C0B1; một băng dán trên má TRÁI | Sheet, JSON |
| C. Mặt, biểu cảm | Oval hơi dài, hàm rõ mềm; chân mày dưới băng đô; tự tin, hơi khoe, nhìn về trái | Sheet; User |
| D. Tóc | Đen ngắn, 4–5 chỏm dựng trước trên băng đô; gọn | Sheet |
| E. Áo | Thun chạy bộ Warm Amber #F4BE8A, ôm vừa, mới, sạch; dải chéo + viền cổ + viền tay Night Blue #343C74 | Sheet, JSON (`BAO_OUTFIT` "khá đẹp") |
| E. Quần | Short chạy Deep Indigo #2D346C, sọc Soft Blue #A9C3E8 hai bên; mới | Sheet |
| E. Giày | Giày chạy off-white #FFF1E6, đế Soft Rose #D77A91; mới | Sheet |
| F. Băng đô | Warm Cream #F8E2D2, ngang trán | Sheet |
| F. Tracker | Tay TRÁI; dây Night Blue, màn hình ngang, 2–3 vạch, không số | Sheet (user chọn vòng tracker thay đồng hồ tròn) |
| G. Điểm điều tra | Trang phục · băng dán má · vòng tracker. Màn tổng: rõ loại, hình, màu. Cận cảnh: lỗ dây, khóa, nút, **số "300m" trên màn hình**, vân vải, miếng gạc | JSON |
| H. Không được | Không gân, không cơ phồng, không phụ kiện khác, không chữ/số/logo ở màn tổng | Sheet, User |

## 3. Pose ở màn investigate
| Mục | Nội dung | Nguồn / nhãn |
|---|---|---|
| Đứng / ngồi | Đứng ở lối đi | Game (đứng xin ghế) |
| Tay | Tay PHẢI (tay xa) giơ lên nắm một tay nắm treo tam giác trên đầu; tay TRÁI thả lỏng, thấy rõ tracker | User 2026-12-05 (khi thử) · [CHƯA CHỐT #3] |
| Hướng | 3/4 quay về TRÁI người xem, đầu và mắt nhìn về trái | Ảnh B |
| Vật cầm | Tay nắm treo (thuộc toa) | User |

## 4. Đầu vào nền
| Mục | Nội dung | Nguồn / nhãn |
|---|---|---|
| Ngày, đoạn | Ngày 1, Bến Thành → Nhà hát Thành phố | GDD, SCENE_BRIEF |
| Vị trí | Toa 1, lối đi, đứng cạnh băng ghế 4 chỗ T1-03…06 (bên phải ghế nhân vật chính) | SCENE_BRIEF |
| Quanh Báo | Tường bên có hàng cửa sổ bo tròn; băng ghế đỏ + tựa kem sau lưng (ngang hông); thanh vịn trên trần + tay nắm treo (một cái Báo cầm); trần; sàn lối đi; cột chỉ ở khe nền phía sau | Ảnh nền duyệt |
| Người khác | Thực tế có nhân vật chính + cô gái kẹp tóc hồng + khách ngồi; nền vẽ **trống** | [CHƯA CHỐT #1] |
| Ngoài cửa sổ | Trời xanh, mây, thành phố ban ngày tương phản thấp | [CHƯA CHỐT #2] |
| Góc máy | Lối đi, cách ~1 m, thấp hơn ngực, xoay ~35°, toa chạy sâu về TRÁI | Ảnh nền duyệt |

## 5. Prompt 1: nhân vật B có pose (nắm tay nắm)
Đính kèm: 1. `ArtSource/WorldArt/Characters/NPC_BAO_Sheet.png` · 2. `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png`. Lưu: `GPT_CHAR_01.png`.
Kế thừa nguyên văn prompt v3 đã đạt (`InvestigateCharacter_REF.prompt.md`); chỉ đổi: ảnh 2 là Báo B đã duyệt, R9 + R12 + R13 mục 13 + TASK + câu kiểm (o) theo pose. **Chưa chạy** (pose này mới thử trong ảnh ghép). `[CHƯA CHỐT #3]`
```text
Attached image 1 is the APPROVED character design sheet of "Bao": three views of the same young man, drawn in the game's normal simplified art style. Image 1 is used ONLY as the identity reference (his hair shape, headband, bandage, outfit, colors, accessories, age and build). Do NOT copy its layout, its three-view arrangement or its grey sheet look.
Attached image 2 is the APPROVED "investigate" rendering of Bao, full body. Copy its drawing style EXACTLY and keep him exactly as he looks there: the deep indigo ink outlines, the hatching and cross-hatching, the flat slightly desaturated color fills under the ink, the subtle paper grain, the face structure, his build. ONLY his pose changes, as described in R9.

Draw ONE new illustration: a larger, more detailed portrait of exactly the SAME character, for an "investigate" screen in a 2D narrative game. In the game he normally appears in the simple style of image 1; this picture shows the SAME person redrawn with MORE detail and a different, richer rendering. He is NOT a new character and NOT a redesign: same person, same hair, same outfit, same colors, same accessories, same age, same build. ONLY the rendering style, the level of detail and the pose change.
RENDERING STYLE (follow literally, do not mix with any other style): INK GRAPHIC NOVEL / COMIC ILLUSTRATION.
- Confident ink outlines in deep indigo #1E2250 (NOT black), thick on the outer contour and thinner inside, with slightly varied line weight like brush-pen inking.
- Shadows are made with hatching, cross-hatching and a few solid ink-filled shadow shapes in deep indigo #1E2250. Under the ink, the color fills are mostly flat in the given palette, slightly desaturated.
- A very subtle paper grain over the figure. NO halftone dots, NO panel borders, NO speech bubbles, NO text.
DETAIL LEVEL L2 - "SEMI-REALISTIC":
- Proportions: realistic young-adult proportions, about 7 heads tall.
- Face: a fully structured face. Eyes with eyelids, iris and pupil, light eyelashes; eyebrows with natural shape placed BELOW the headband; a nose with a bridge and soft nostril shading; lips with a clear upper and lower form; soft cheekbone and jaw modelling. Skin is smooth with soft shading, NO pores.
- Hands: anatomically correct, five fingers, with soft knuckle and nail indications.
- Hair: many separate locks with highlights, still in the same short upward tufts shape as image 1.
- Clothing: natural fabric folds at the shoulder, chest, sleeve and waist; collar and seam hints.
- Overall detail density: medium to high.
MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. SAME PERSON. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in this view (see R9). He must be recognizable as the same man as in image 1 and image 2.
R2. The ONLY things that change compared with image 1 are the rendering style (see RENDERING STYLE), the amount of detail (see DETAIL LEVEL) and the pose (see R9). Do not change the hair shape, the headband, the outfit design, the colors, the accessories or the age.
R3. HAIR AND HEADBAND: the cream headband runs horizontally across the forehead, fully visible, sitting low just above the eyes. All hair sits ABOVE the headband (the short upward tufts) and around and behind the ears. NO strand of hair hangs in front of the headband, over the forehead or over the eyes. The eyebrows sit below the headband, on plain skin.
R4. BANDAGE: ONE small skin-colored adhesive bandage on his LEFT cheek only (the cheek on the viewer's side in this view): a small rounded rectangle with a tiny pad in the middle, slightly darker than the skin, no text. No other bandage, scar, mark or blush anywhere.
R5. TRACKER BAND on his LEFT wrist only: a slim fitness-tracker band, NOT a round watch. A narrow strap in Night Blue #343C74 wraps the wrist horizontally; on the outer side of the wrist sits a small rounded-rectangle screen with a thin light grey-silver frame, the screen very dark navy showing only two or three short light-blue horizontal bars. The long side of the screen runs HORIZONTALLY across the wrist (perpendicular to the forearm). The screen shows NO digits, NO letters, NO icons.
R6. COLORS: keep every clothing color from the card exactly (hue stays the same; the style may only add shading and highlights). Shadows are tinted cool blue-indigo (#343C74 or #6C5C94), never pure black, never gray. No neon, no oversaturation, no color tint over the whole picture.
R7. NO text, letters, numbers, logos, brand names or symbols anywhere, including on the shirt, the shorts and the tracker screen.
R8. AGE AND BUILD: he reads at first glance as a young working adult of about 23, NOT a teenager and NOT a child: a slightly long, narrow oval face with a visible but soft jawline and a slightly squarer chin; eyes of normal adult size set at the middle height of the face; a visible neck; broad straight shoulders; lean and fit, ordinary build, NO bodybuilder muscles. A calm, confident, slightly showy look: chin slightly raised, chest slightly out. BUILD DETAIL: a lean runner's build exactly like image 2: slim arms and legs with only soft, smooth muscle shapes; NO visible veins, NO bulging biceps or forearms, NO defined chest or ab lines under the shirt, even with the arm raised.
R9. POSE AND VISIBILITY: three-quarter view, body and head turned toward the viewer's LEFT, so the viewer sees mostly his LEFT side and front; same legs and stance as image 2. His RIGHT arm (the far arm, on the viewer's LEFT side of his body) is raised up: his right hand grips one hanging triangle strap handle above and slightly in front of his head, all five fingers wrapped around the bottom bar of the triangle; the right sleeve with its Night Blue cuff trim and the whole right forearm are visible. His LEFT arm (the near arm, on the viewer's RIGHT side of his body) hangs relaxed at his side, the hand open and relaxed, so the whole left hand and the tracker band are clearly visible. A man with only one visible arm is WRONG. Both legs and both shoes are visible (the right leg partly behind the left). Never draw a hidden detail just to show it.
R10. STYLE PURITY: use ONLY the RENDERING STYLE named above. Do not blend in another style. It must NOT be a photograph.
R11. LEVEL PURITY: follow the DETAIL LEVEL block exactly: not simpler and not more realistic than it describes.
R12. ONE figure only, full body from his raised hand to the shoe soles: one man, no second person, no sheet layout, no multiple views, no seat, no train, no window. The ONLY prop is the single triangle strap handle in his right hand with a short piece of its strap, cut off just above the handle (no rail, no ceiling).
R13. COMPLETE INVENTORY: every one of these 13 items MUST appear, each exactly as described in the card and in ITEM DETAIL. If any one is missing, cropped out, merged into another or simplified away, the image is wrong:
  1 hair with 4-5 upward front tufts; 2 cream headband; 3 two eyebrows below the headband; 4 bandage on the LEFT cheek; 5 amber tee; 6 ONE diagonal Night Blue chest band; 7 Night Blue round collar trim; 8 Night Blue sleeve-cuff trim; 9 Deep Indigo shorts; 10 Soft Blue side stripe on the shorts; 11 tracker band on the LEFT wrist; 12 off-white running shoes with Soft Rose soles; 13 BOTH arms and BOTH hands (the right arm raised holding the strap handle, the left arm hanging, see R9).
R14. DETAIL BUDGET (this is the overview picture; every item will also get its own extreme close-up picture later, so leave the finest details for those): draw EVERY item clearly readable at a glance as its exact type, with its correct shape, color, construction lines, main seams, folds and material feel shown through the hatching. Do NOT draw micro-details: no individual knit loops or weave threads, no strap holes, no buckle prong, no side buttons, nothing on the tracker screen beyond the two or three bars, no texture inside the bandage pad, no wear marks, no lace aglets, no shoe sole tread. Apply this budget EQUALLY to every item: no item is drawn larger, sharper, brighter, more contrasted or more detailed than the others, and no item gets an extra outline, glow or highlight.

CHARACTER "BAO" (keep this design exactly the same as in image 1):
- Person: young adult man, about 23, lean and fit, ordinary build. Skin base color Peach Skin #F5C0B1 (the style may add natural shading and warm/cool variation, but it must stay a light peach skin tone).
- Face and expression: calm, confident, a little showy; eyes looking slightly toward the viewer's left, head turned toward the viewer's left, chin slightly raised. One small skin-colored bandage on the LEFT cheek (R4).
- Hair: short BLACK hair; the front pushed up into 4 or 5 short rounded tufts pointing up and slightly forward, all ABOVE the headband; short at the sides and back, tucked around the ears; hugs the head and is not wider than the head. No long fringe.
- Headband: one thin sports sweatband in Warm Cream #F8E2D2 across the forehead, flat plain band, no pattern, no text, no knot.
- Shirt: fitted short-sleeve running tee in Warm Amber #F4BE8A, clean and new, with ONE single diagonal band in Night Blue #343C74 crossing the chest from the shoulder down toward the opposite side of the waist (plain band, straight edges, no writing); round collar trim and the sleeve-cuff trim also in Night Blue #343C74. The sleeve ends at mid upper arm.
- Shorts: knee-length running shorts in Deep Indigo #2D346C with a thin Soft Blue #A9C3E8 stripe down the outer side of each leg.
- Shoes: clean running shoes in off-white #FFF1E6 with Soft Rose #D77A91 soles, looking brand new.
- Tracker band: his only accessory, on his LEFT wrist, as in R5.
- No other accessories: no bag, no glasses, no medal, no race number, no necklace, no second watch, no earphones, no socks pattern, no logo on the shoes.
ITEM DETAIL (how to render each item at this detail level; obey R14):
- Hair: the tufts are built from several inked strand groups with a few hatching lines in the shadows; short tapered sides above and around the ear; nothing in front of the headband.
- Headband: soft terry-cloth sweatband with a little thickness; a few fine horizontal ribbing lines; it slightly presses the hair above it.
- Bandage: a clean rounded rectangle on the cheekbone, its slightly darker central pad shown only as a simple soft shape; thin ink edge.
- Tee: athletic knit fabric; stitched hems at the bottom and at the sleeve cuffs shown as one thin line each; a side seam; folds where the body bends, at the waist and at the raised shoulder; the diagonal band is a sewn-in panel with clean straight edges; crisp and new, no stains.
- Shorts: light running fabric with soft folds; the side stripe is a narrow piping strip running straight down; a simple hem.
- Shoes: off-white upper with a few panel seams and a subtle mesh feel shown by light hatching; off-white laces drawn as a few simple crossing strokes; Soft Rose sole as a clean band.
- Tracker band: the strap wraps the wrist; the screen is a rounded rectangle with a thin silver frame and the two or three short light-blue bars; nothing else on it.
- Strap handle (prop): a firm grey-blue plastic triangle grip with rounded corners and a short strap above it.
Lighting: a soft warm key light from the upper right of the picture (like gentle window sunlight), with cool blue-indigo shadows. No cast shadow on the background, no lens flare, no strong glare, no glow, no bloom, no rim-light halo.
Background: one plain flat very light grey #E6E6E8, no gradient, no vignette, no texture, no objects.
No text, letters, numbers or logos anywhere.
TASK: ONE full-body portrait illustration of Bao, portrait orientation 2:3 (1024 x 1536). Three-quarter view: his body and head turned toward the viewer's LEFT so the viewer sees his LEFT side and front. Framing: from his raised right hand at the top down to the soles of his shoes, standing on an invisible ground line, the figure centered and filling about 92% of the canvas height, with a small margin of plain background around him. Right hand raised gripping the strap handle, left arm hanging relaxed with the tracker band clearly visible (R9). The picture is a detailed "investigate" portrait of the same man as image 1 and image 2.

Before you finish, check each point and fix the image if any fails: (a) it is clearly the same man as image 1 and image 2: same hair tufts, cream headband, amber tee with one diagonal Night Blue chest band, Deep Indigo shorts with a light stripe; (b) the rendering style matches image 2 and the RENDERING STYLE block and is not mixed with another; (c) the detail level matches the DETAIL LEVEL block, not more and not less realistic; (d) no hair over the forehead or the headband, eyebrows below the headband; (e) the bandage is on his LEFT cheek only; (f) the tracker band is on his LEFT wrist, the screen horizontal, no digits or icons; (g) no text, numbers or logos anywhere; (h) one figure only, plain light-grey background, no train, the strap handle is the only prop; (i) he reads as about 23 years old, not a teenager; (j) no extra accessories; (k) it is an illustration, not a photograph; (l) all 13 items of R13 are present, the full body including both shoes and the raised hand is in the frame; (m) slim runner's arms, no veins, no bulging muscles, even on the raised arm; (n) no item is more detailed or more noticeable than the others, and no micro-details listed in R14 are drawn; (o) he has TWO arms and TWO hands: the right hand grips the strap handle above his head with five fingers, the left hand hangs relaxed with the tracker band.
If anything still differs from image 1's and image 2's character design, I will ask you to redo it, so keep his identity (hair, headband, outfit, colors, accessories) first.
```

## 6. Prompt 2: nền B quanh Báo (không người)
Đính kèm: 1. `ArtSource/_Reference/REF.png` · 2. `ArtSource/_Reference/WorldArt/InvestigateBackground_Empty_REF.png`. Lưu: `GPT_BG_01.png`.
**Khung mới, chưa thử** (cách đã chứng minh để có nền trống là ghép rồi xóa: §7 + `INVESTIGATE_BACKGROUND_STYLE.md` §2.4). Với Báo, nền trống đã có sẵn (`InvestigateBackground_Empty_REF.png`); prompt này là **khung mẫu** cho nhân vật khác. `[CHƯA CHỐT #1, #2]`
```text
Attached image 1 shows the inside of the game's train carriage in the game's NORMAL art style, as the player sees it during normal play. Use image 1 for THREE things only: WHAT is in the carriage (large rounded windows, red bench seats with cream headrests, vertical poles, hanging triangle strap handles, indigo-violet walls and frames), its COLOR PALETTE (soft indigo-violet walls and frames, warm red benches, cream headrests, bright blue sky with white clouds) and its LIGHT MOOD (warm golden daylight coming through the windows). Do NOT copy its simple flat shapes, its low level of detail, its drawing style, its characters, its UI, its icons or its text: redraw every part as a real, well-built object with the detail described below.
Attached image 2 is an APPROVED "investigate" background from the same game. Use image 2 ONLY to learn HOW TO DRAW the background: its ink lines, its hatching, its softened palette, its paper grain and its level of construction detail. Do NOT copy its viewpoint, its layout, its objects or its composition: draw the place described below.

Draw ONE background illustration for an "investigate" screen in a 2D narrative game: the EMPTY part of the carriage around the spot where a young man stands in the aisle, in front of a long bench seat, holding an overhead strap handle. Do NOT draw any person: the character will be added later as a separate layer, standing in the CENTER of this picture on the floor of the aisle, so the center of the picture must show exactly what is behind a standing adult at that spot. Framed like a tight vertical shot from a film: the carriage is seen at an angle, going away into depth, cut by the picture edges.

RENDERING STYLE (whole picture): INK GRAPHIC NOVEL / COMIC ILLUSTRATION, copied from image 2: deep indigo #1E2250 ink outlines (NOT black), hatching and cross-hatching for shadows, mostly flat slightly desaturated color fills under the ink, a very subtle paper grain. Semi-realistic proportions and perspective. NO halftone dots, NO panel borders, NO speech bubbles, NO text.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt):
R1. NO PEOPLE: no person, no body part, no hand on a strap handle, no shadow or silhouette of a person anywhere. The picture is the empty carriage only.
R2. ONE STYLE: the whole background uses exactly the ink style, line weight and hatching of image 2. It must NOT be in the soft simple style of image 1, NOT a photograph, NOT 3D.
R3. SAME PALETTE AS THE NORMAL GAME, TONED DOWN (a character will stand in front of it): the background uses the SAME hues as image 1: soft indigo-violet painted walls and window frames, warm red benches, cream headrests, bright blue sky with white clouds, warm golden window light. The walls are PAINTED panels in image 1's indigo-violet, NOT bare grey steel. Compared with image 1, every color is about 25% less saturated and slightly lighter, as if seen through a thin veil of soft air: the whole picture sits in a soft mid-to-light value range, with no near-black and no near-white areas. The indigo-violet wall in the center, behind where the character will stand, is clearly mid-light, so that dark indigo clothing will stand out against it. The benches stay a warm red, softened, never a glowing red block. In the upper center, where a standing person's head will be, there is NO very bright area: the wall, a window frame, or a soft, slightly lighter blue sky. Keep image 1's warm golden daylight from the windows, gentle and soft. NO color filter or tint over the whole picture, NO purple haze, NO grey desaturated look. Keep the baked lighting gentle (the game adds its own lighting later). NO blur, NO depth-of-field, NO glow.
R4. CARRIAGE CONTENT: draw ONLY these carriage parts: one side wall of the carriage with a row of large rounded windows, running away into depth; the long red bench seat with cream headrests running along that wall, its backrest top at the hip height of a standing adult, EMPTY; a horizontal rail near the ceiling with hanging triangle strap handles, one of them hanging straight down just above the center of the picture; a plain ceiling with simple panel seams; the floor of the aisle in the lower part of the picture; at most one vertical pole, only near a side edge. Nothing else: no extra objects, no people, no stickers, no ads, no litter, no doors, no bags.
R5. WINDOW VIEW: the windows show a bright, soft daytime view in image 1's colors: blue sky with a few white clouds and low-contrast city shapes at the bottom, drawn with light ink and very little hatching. No readable buildings, no signs.
R6. No text, letters, numbers, logos, signs, maps, posters or icons anywhere (no posters on the wall, no route map, no UI).
R7. CAMERA AND PERSPECTIVE: the camera stands in the aisle at the chest height of a standing adult, slightly lower, turned about 35 degrees from the side wall, so the wall, the bench, the windows and the rail recede in two-point perspective toward the LEFT side of the picture. Everything has believable real-world size for an adult standing in the center: the headrests at about hip height, the strap handles just above head height.
R8. LIGHT: a soft warm golden light comes from the windows (upper right of the picture); soft cool indigo shadows, never pure black. No lens flare, no light rays, no bloom, no glare on the glass.

BACKGROUND DETAIL (render each part as a real object at a semi-realistic level; construction and material, not clutter):
- Wall: painted metal wall panels with thin seam lines between panels and a few small flush screw heads along the seams; a slightly rounded edge where the wall meets the window frames.
- Windows: thick rounded rubber gaskets around each glass pane, a deeper inner frame with a sill at the bottom edge; on the glass only two or three faint diagonal reflection strokes.
- Bench: upholstered seat and backrest in woven transit fabric, its weave suggested by fine hatching (not drawn thread by thread); piped seams along the cushion edges; the seat cushion with visible thickness and a soft front edge; a metal base panel under the seat with a shadowed gap at the floor.
- Headrests: padded cream vinyl pads with a stitched border, slightly rounded, attached to the backrest.
- Poles: brushed metal tubes with a soft vertical highlight streak and a round mounting flange where they meet the floor.
- Strap handles: firm plastic triangle grips with rounded corners hanging from short straps, each strap clipped to the rail with a small clamp; the rail held by small brackets.
- Ceiling: plain light panels with thin seams, no lamps drawn as bright spots.
- Floor: non-slip rubber flooring with a fine texture suggested by light hatching, a slightly darker edge strip along the base of the bench.
- Detail budget: every part is clearly built and believable but calm; the center of the picture is not busier than the sides; parts farther away get slightly fewer hatching lines.

COMPOSITION: PORTRAIT 2:3 (1024 x 1536), vertical. The picture covers the space from the ceiling rail at the top to the aisle floor at the bottom, as if around an adult standing in the center whose head is near the top and whose feet are near the bottom edge. The center vertical band (about the middle 50% of the width) is where the character will stand: it shows the wall, part of a window, the bench backrest with one headrest and the floor, with no pole and no strong detail there.

Before you finish, check each point and fix the image if any fails: (a) there is no person or trace of a person; (b) the whole picture is in image 2's ink style, with real construction detail (panel seams, gaskets, fabric weave, stitched headrests), not in image 1's simple flat shapes; (c) the palette is image 1's (indigo-violet painted walls, warm red bench, cream headrests, blue sky, golden light), only softer and less saturated, NOT grey steel and NOT a purple haze; (d) the center is mid-light with no very bright area in the upper center; (e) only the listed carriage parts are present, no pole in the center band; (f) no text, signs, posters or icons; (g) no blur, glow or vignette; (h) the picture is PORTRAIT 2:3 and its perspective fits an adult standing in the center.
```

## 7. Prompt 3: ảnh ghép Báo + nền
**Đã chạy, đạt** (v4): nguyên văn ở `ArtSource/_Reference/WorldArt/InvestigateBackground_REF.prompt.md`. Đính kèm: 1. `REF.png` · 2. `InvestigateCharacter_REF.png`.
Sau đó: cắt Zoom 2 (`x = 0…884`) → xóa Báo (`InvestigateBackground_Empty_REF.prompt.md`). Đã có cả hai ảnh mốc.
Nếu Prompt 1 (pose nắm tay nắm) được duyệt, lần sau đính ảnh đó làm ảnh 2 và bỏ câu "The ONLY change from image 2 is his RIGHT arm…" trong R1 (Báo đã ở đúng pose).
