# InvestigateCharacter_REF: Báo ở đồ họa B (ảnh mốc phong cách Investigate Character)

- **Trạng thái:** user (team) duyệt 2026-12-05 làm **ảnh mốc** cho đồ họa B (ink graphic novel, semi-realistic) của mọi nhân vật ở màn investigate (DL-543).
  Đồng thời là thiết kế B đã duyệt của Báo (`NPC_BAO`).
- **Ảnh:** `InvestigateCharacter_REF.png` (ChatGPT, 1024×1536, nền xám phẳng, chưa hậu kỳ). Nháp: `fe-experiment\work\investigate_style\InvestigateChar_Result2.png`.
- **Quy tắc và khung prompt cho nhân vật khác:** `.claude/skills/fe-world-art/INVESTIGATE_CHARACTER_STYLE.md`.

## Ảnh đã đính kèm (đúng thứ tự)
1. `ArtSource/WorldArt/Characters/NPC_BAO_Sheet.png` (thiết kế A đã duyệt)
2. Ảnh thử S3_L2 đã duyệt style (`fe-experiment\work\investigate_style\InvestigateChar_REF.png`, cắt giữa đùi; ảnh đó **không** đưa vào repo)

## Lịch sử vòng (mỗi vòng giữ nguyên vòng trước, chỉ thêm/sửa đúng chỗ)
1. **Thử style (2026-12-04):** 5 phong cách × 3 mức; team chọn **S3 ink graphic novel, L2 semi-realistic** (`PROMPT_INV_S3_L2.md`). Ảnh cắt giữa đùi, tay có cơ.
2. **v2:** thêm ảnh 2, R13 kiểm kê đủ món, khối ITEM DETAIL, R14 ngân sách chi tiết (để dành cho cận cảnh), siết vóc dáng R8, khung toàn thân. Lỗi: **mất tay phải** (do R9 ra lệnh không vẽ).
3. **v3:** R9 bắt vẽ tay xa, R13 thêm "cả hai tay", câu kiểm (o). **Đạt, user duyệt.**

## Đầu vào (bảng `INVESTIGATE_CHARACTER_TEMPLATE.md`, điền lại sau khi duyệt để làm mẫu)
| Mục | Nội dung | Nguồn |
|---|---|---|
| A. Tuổi, hoàn cảnh | Nam ~23, người đi làm trẻ; khoe mẽ, ra vẻ dân chạy bộ | Sheet, Docs |
| B. Vóc dáng | Gầy khỏe, hơi cao; cơ mềm nhẹ, **không gân, không cơ phồng**; ưỡn ngực, cằm hơi hất | Sheet; "không gân" User (2026-12-05, qua v2) |
| B. Da, dấu vết | Da sáng hồng (#F5C0B1); một băng dán trên má TRÁI; không sẹo, nốt ruồi | Sheet, JSON `BAO_FACE_TAPE` |
| C. Mặt, biểu cảm | Mặt oval hơi dài, hàm rõ mềm; chân mày dưới băng đô; tự tin, hơi khoe, nhìn về trái | Sheet; biểu cảm Claude đề xuất (đã duyệt qua ảnh) |
| D. Tóc | Đen ngắn, 4–5 chỏm dựng phía trước trên băng đô; gọn | Sheet |
| E. Áo | Áo thun chạy bộ cam hổ phách #F4BE8A, ôm vừa, **mới, sạch**; dải chéo + viền cổ + viền tay Night Blue #343C74 | Sheet; "mới, đẹp" JSON `BAO_OUTFIT` |
| E. Quần | Short chạy xanh chàm #2D346C, sọc Soft Blue #A9C3E8 hai bên; mới | Sheet |
| E. Giày | Giày chạy trắng ngà #FFF1E6, đế Soft Rose #D77A91; mới | Sheet |
| F. Phụ kiện | Băng đô kem #F8E2D2; vòng tracker tay TRÁI (dây Night Blue, màn hình ngang, 2–3 vạch, không số) | Sheet |
| G. Điểm điều tra | Trang phục · băng dán má · vòng tracker. Màn tổng: rõ loại, hình, màu. Để dành cận cảnh: lỗ dây, khóa, nút, nội dung màn hình, vân vải, miếng gạc trong băng dán | JSON |
| H. Không được | Không gân, không cơ phồng, không phụ kiện khác, không chữ/số/logo | Sheet, User |

## Prompt cuối cùng (v3, nguyên văn)
```text
Attached image 1 is the APPROVED character design sheet of "Bao": three views of the same young man, drawn in the game's normal simplified art style. Image 1 is used ONLY as the identity reference (his hair shape, headband, bandage, outfit, colors, accessories, age and build). Do NOT copy its layout, its three-view arrangement or its grey sheet look.
Attached image 2 is the APPROVED "investigate" rendering of Bao. Copy its drawing style EXACTLY: the deep indigo ink outlines, the hatching and cross-hatching, the flat slightly desaturated color fills under the ink, the subtle paper grain, the face structure. Image 2 is cropped at mid-thigh; this new picture shows his full body.

Draw ONE new illustration: a larger, more detailed portrait of exactly the SAME character, for an "investigate" screen in a 2D narrative game. In the game he normally appears in the simple style of image 1; this picture shows the SAME person redrawn with MORE detail and a different, richer rendering. He is NOT a new character and NOT a redesign: same person, same hair, same outfit, same colors, same accessories, same age, same build. ONLY the rendering style and the level of detail change.
RENDERING STYLE (follow literally, do not mix with any other style): INK GRAPHIC NOVEL / COMIC ILLUSTRATION.
- Confident ink outlines in deep indigo #1E2250 (NOT black), thick on the outer contour and thinner inside, with slightly varied line weight like brush-pen inking.
- Shadows are made with hatching, cross-hatching and a few solid ink-filled shadow shapes in deep indigo #1E2250. Under the ink, the color fills are mostly flat in the given palette, slightly desaturated.
- A very subtle paper grain over the figure. NO halftone dots, NO panel borders, NO speech bubbles, NO text.
DETAIL LEVEL L2 - "SEMI-REALISTIC":
- Proportions: realistic young-adult proportions, about 7 heads tall.
- Face: a fully structured face. Eyes with eyelids, iris and pupil, light eyelashes; eyebrows with natural shape placed BELOW the headband; a nose with a bridge and soft nostril shading; lips with a clear upper and lower form; soft cheekbone and jaw modelling. Skin is smooth with soft shading, NO pores.
- Hands: anatomically correct, five fingers, relaxed, with soft knuckle and nail indications.
- Hair: many separate locks with highlights, still in the same short upward tufts shape as image 1.
- Clothing: natural fabric folds at the shoulder, chest, sleeve and waist; collar and seam hints.
- Overall detail density: medium to high.
MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. SAME PERSON. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in this view (see R9). He must be recognizable as the same man as in image 1.
R2. The ONLY things that change compared with image 1 are the rendering style (see RENDERING STYLE) and the amount of detail (see DETAIL LEVEL). Do not change the hair shape, the headband, the outfit design, the colors, the accessories or the age.
R3. HAIR AND HEADBAND: the cream headband runs horizontally across the forehead, fully visible, sitting low just above the eyes. All hair sits ABOVE the headband (the short upward tufts) and around and behind the ears. NO strand of hair hangs in front of the headband, over the forehead or over the eyes. The eyebrows sit below the headband, on plain skin.
R4. BANDAGE: ONE small skin-colored adhesive bandage on his LEFT cheek only (the cheek on the viewer's side in this view): a small rounded rectangle with a tiny pad in the middle, slightly darker than the skin, no text. No other bandage, scar, mark or blush anywhere.
R5. TRACKER BAND on his LEFT wrist only: a slim fitness-tracker band, NOT a round watch. A narrow strap in Night Blue #343C74 wraps the wrist horizontally; on the outer side of the wrist sits a small rounded-rectangle screen with a thin light grey-silver frame, the screen very dark navy showing only two or three short light-blue horizontal bars. The long side of the screen runs HORIZONTALLY across the wrist (perpendicular to the forearm). The screen shows NO digits, NO letters, NO icons.
R6. COLORS: keep every clothing color from the card exactly (hue stays the same; the style may only add shading and highlights). Shadows are tinted cool blue-indigo (#343C74 or #6C5C94), never pure black, never gray. No neon, no oversaturation, no color tint over the whole picture.
R7. NO text, letters, numbers, logos, brand names or symbols anywhere, including on the shirt, the shorts and the tracker screen.
R8. AGE AND BUILD: he reads at first glance as a young working adult of about 23, NOT a teenager and NOT a child: a slightly long, narrow oval face with a visible but soft jawline and a slightly squarer chin; eyes of normal adult size set at the middle height of the face; a visible neck; broad straight shoulders; lean and fit, ordinary build, NO bodybuilder muscles. A calm, confident, slightly showy look: chin slightly raised, chest slightly out. BUILD DETAIL: a lean runner's build exactly like image 1: slim arms and legs with only soft, smooth muscle shapes; NO visible veins, NO bulging biceps or forearms, NO defined chest or ab lines under the shirt. His arms are clearly slimmer than in image 2; keep everything else of image 2's style.
R9. VISIBILITY: in this three-quarter view the viewer sees mostly his LEFT side and front. His left arm (the near arm, on the viewer's RIGHT side of his body) hangs relaxed at his side so the whole left hand and the tracker band are clearly visible. HIS RIGHT ARM MUST BE DRAWN: it is the far arm, on the viewer's LEFT side of his body; it hangs relaxed straight down along his right side, its upper arm partly overlapped by his chest, but the right sleeve with its Night Blue cuff trim, the right forearm and the WHOLE right hand are clearly visible beside the front of his right thigh, slightly smaller than the left hand because it is farther away, with a small gap of background between the right forearm and his torso. The right hand has the same anatomy as the left hand (five relaxed fingers) and NO tracker band. A man with only one visible arm is WRONG. Both legs and both shoes are visible (the right leg partly behind the left). Never draw a hidden detail just to show it.
R10. STYLE PURITY: use ONLY the RENDERING STYLE named above. Do not blend in another style. It must NOT be a photograph.
R11. LEVEL PURITY: follow the DETAIL LEVEL block exactly: not simpler and not more realistic than it describes.
R12. ONE figure only, full body from the top of the hair to the shoe soles: one man, no second person, no sheet layout, no multiple views, no props, no seat, no train, no window.
R13. COMPLETE INVENTORY: every one of these 13 items MUST appear, each exactly as described in the card and in ITEM DETAIL. If any one is missing, cropped out, merged into another or simplified away, the image is wrong:
  1 hair with 4-5 upward front tufts; 2 cream headband; 3 two eyebrows below the headband; 4 bandage on the LEFT cheek; 5 amber tee; 6 ONE diagonal Night Blue chest band; 7 Night Blue round collar trim; 8 Night Blue sleeve-cuff trim; 9 Deep Indigo shorts; 10 Soft Blue side stripe on the shorts; 11 tracker band on the LEFT wrist; 12 off-white running shoes with Soft Rose soles; 13 BOTH arms and BOTH hands (the right arm partly behind the torso, its forearm and whole hand visible, see R9).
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
- Tee: athletic knit fabric; stitched hems at the bottom and at the sleeve cuffs shown as one thin line each; a side seam; folds where the body bends and at the waist; the diagonal band is a sewn-in panel with clean straight edges; crisp and new, no stains.
- Shorts: light running fabric with soft folds; the side stripe is a narrow piping strip running straight down; a simple hem.
- Shoes: off-white upper with a few panel seams and a subtle mesh feel shown by light hatching; off-white laces drawn as a few simple crossing strokes; Soft Rose sole as a clean band.
- Tracker band: the strap wraps the wrist; the screen is a rounded rectangle with a thin silver frame and the two or three short light-blue bars; nothing else on it.
Lighting: a soft warm key light from the upper right of the picture (like gentle window sunlight), with cool blue-indigo shadows. No cast shadow on the background, no lens flare, no strong glare, no glow, no bloom, no rim-light halo.
Background: one plain flat very light grey #E6E6E8, no gradient, no vignette, no texture, no objects.
No text, letters, numbers or logos anywhere.
TASK: ONE full-body portrait illustration of Bao, portrait orientation 2:3 (1024 x 1536). Three-quarter view: his body and head turned toward the viewer's LEFT so the viewer sees his LEFT side and front. Framing: from the top of his hair down to the soles of his shoes, standing on an invisible ground line, the figure centered and filling about 92% of the canvas height, with a small margin of plain background around him. Both arms hang relaxed at his sides: the whole left hand and the tracker band clearly visible on the near side, and the right forearm and whole right hand visible on the far side, beside his right thigh (R9). The picture is a detailed "investigate" portrait of the same man as image 1, in the drawing style of image 2.

Before you finish, check each point and fix the image if any fails: (a) it is clearly the same man as image 1: same hair tufts, cream headband, amber tee with one diagonal Night Blue chest band, Deep Indigo shorts with a light stripe; (b) the rendering style matches image 2 and the RENDERING STYLE block and is not mixed with another; (c) the detail level matches the DETAIL LEVEL block, not more and not less realistic; (d) no hair over the forehead or the headband, eyebrows below the headband; (e) the bandage is on his LEFT cheek only; (f) the tracker band is on his LEFT wrist, the screen horizontal, no digits or icons; (g) no text, numbers or logos anywhere; (h) one figure only, plain light-grey background, no train; (i) he reads as about 23 years old, not a teenager; (j) no extra accessories; (k) it is an illustration, not a photograph; (l) all 13 items of R13 are present, the full body including both shoes is in the frame; (m) slim runner's arms, no veins, no bulging muscles; (n) no item is more detailed or more noticeable than the others, and no micro-details listed in R14 are drawn; (o) he has TWO arms and TWO hands: the right forearm and the whole right hand are visible on the viewer's left side of his body, beside his right thigh, without a tracker band.
If anything still differs from image 1's character design, I will ask you to redo it, so keep his identity (hair, headband, outfit, colors, accessories) first.
```
