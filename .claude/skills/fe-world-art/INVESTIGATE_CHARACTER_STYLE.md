# Investigate Character (đồ họa B): phong cách, quy trình, khung prompt, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md` (Phần 7). Trạng thái 2026-12-05 (DL-536):
> - **Đồ họa B = ink graphic novel, mức semi-realistic** (team duyệt, CONFIRMED). Ảnh mốc: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png`
>   (Báo, đồ họa B, user duyệt 2026-12-05); prompt đã đạt + đầu vào mẫu: `InvestigateCharacter_REF.prompt.md` cùng thư mục.
> - **Bảng đầu vào riêng cho từng nhân vật** (`templates/INVESTIGATE_CHARACTER_TEMPLATE.md`): CONFIRMED (user); các ô là bản đầu (PROPOSED).
> - **Đầu vào từng nhân vật** (bảng đầu vào đã điền + pose + nền + 3 prompt; mục 0 = điểm CHƯA CHỐT phải hỏi user trước): `ArtSource/WorldArt/Investigate/Inputs/<NPC_ID>.md`
>   (`INDEX.md`, `_TEMPLATE.md`; user 2026-12-05). Bước 2 của §2.1 dùng file này thay cho `fe-experiment\work\inv_<npc>\INPUT.md`.
> - Mới làm thật **một** nhân vật (Báo). Khung prompt §2.3 rút từ prompt đó: **chưa thử với nhân vật thứ hai**.
> - Thành phần **Investigate** gồm **3 phần** (bảng ở `SKILL.md` §7.0): **1. Character** (file này) · **2. Background** (`INVESTIGATE_BACKGROUND_STYLE.md`, style chốt DL-537) ·
>   **3. Spot** (`INVESTIGATE_SPOT_STYLE.md`, chưa làm). Q1 và Q2 ở Phần 3 dưới đây chuyển sang hai file đó; các Q khác dùng chung.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | Luồng A → B, giữ người, chi tiết từng người, ba tầng chi tiết | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế đồ họa B | Mọi nhân vật |
| **Phần 2** | Quy trình ChatGPT: bảng đầu vào → prompt → chấm → sửa; **khung prompt §2.3** | Mọi nhân vật |
| **Phần 3** | Chưa chốt: Background, Spot (gộp InvestigateSpots), code, pose/animation/juice, tên file | Trước khi làm phần mới |
| **Phụ lục** | Sổ bẫy (IC) | Dò trước khi báo xong |

**Đọc trước:** `fe-common/SKILL.md`, `fe-common/PROMPT_GUIDE.md` §0 (12 nguyên tắc), `CHARACTER_STYLE.md` §2A.6b (mỗi nhân vật khác nhau) và §2A.7 (thấy gì, che gì).
`INVESTIGATE_STYLE.md` (InvestigateSpots cũ) vẫn đúng cho **dữ liệu** (JSON, `region`, cùng độ nổi, không sửa dữ liệu cốt truyện); phần art của nó là đồ họa A.

---

## Nguyên tắc nền

1. **Luồng (user 2026-12-05):** nhân vật trong toa = **đồ họa A** (như `REF.png`) → người chơi điều tra nhân vật → **màn hình investigate tổng** (đồ họa B) →
   giữ vào một đặc điểm (có ô sáng) → **màn hình cận cảnh** đặc điểm đó (đồ họa B) → thoát về màn tổng → điều tra xong → về lại đồ họa A.
2. **Cùng một người, chỉ đổi cách vẽ.** Khi chuyển A → B **không được mất, bỏ sót, đổi** bất kỳ món nào: quần áo, phụ kiện, vật mang, tóc, vóc dáng, màu, bên trái/phải.
   Nguồn nhận dạng là bảng thiết kế A đã duyệt (`<NPC_ID>_Sheet.png` + `.prompt.md`).
3. **Chi tiết hóa, không đại khái.** Đồ họa A cố ý đơn giản; đồ họa B phải mô tả **từng món** (chất liệu, cấu tạo, đường may, nếp) và **tình trạng** của người và đồ.
4. **Mỗi nhân vật một tình trạng riêng.** Cơ, gân, mỡ, da, nếp nhăn, độ sạch/cũ/bẩn của đồ… lấy từ **bảng đầu vào** của nhân vật đó, không lấy theo ảnh mốc (Báo).
   Nguồn không nói → mặc định "bình thường, trung tính" và hỏi user.
5. **Ba tầng chi tiết, tăng dần:** A (trong toa: nhận ra loại vật) < **B tổng** (rõ loại, hình, màu, cấu tạo chính) < **B cận cảnh** (chi tiết siêu nhỏ).
   Màn tổng **cố ý để dành** chi tiết nhỏ nhất cho màn cận cảnh, để người chơi có lý do soi và có cảm giác bất ngờ khi soi (user 2026-12-05).
6. **Cùng độ nổi** (giữ từ `INVESTIGATE_STYLE.md` §1.3): ở mỗi tầng, mọi món (manh mối hay không) vẽ cùng mức chi tiết, cùng tương phản; prompt không dùng từ "clue".

---

# PHẦN 1. QUY TẮC THIẾT KẾ ĐỒ HỌA B

## 1.1 Phong cách (thuộc tính nhìn thấy được; câu nguyên văn ở khung §2.3)
- Viền mực **xanh chàm đậm `#1E2250`** (không đen), dày ở viền ngoài, mảnh ở trong, nét hơi đổi độ dày như bút lông.
- Bóng bằng **nét gạch (hatching), gạch chéo** và vài mảng mực đặc cùng màu; dưới mực là **màu phẳng hơi nhạt** đúng bảng màu của nhân vật.
- **Vân giấy rất nhẹ** trên nhân vật. Không chấm halftone, không khung truyện, không bong bóng thoại, không chữ.
- **Mức semi-realistic (L2):** tỉ lệ người thật (người lớn ≈ 7 đầu); mặt đủ khối: mắt có mí, tròng, con ngươi; **có chân mày, mũi, miệng** (khác đồ họa A);
  bàn tay đủ 5 ngón; tóc chia lọn; nếp vải tự nhiên. Da mịn, không lỗ chân lông. Không phải ảnh chụp, không 3D, không thật hơn mức này.
- Trẻ em, người già: tỉ lệ đầu và dấu hiệu tuổi theo bảng đầu vào (mục A, B), vẫn trong mức L2.

## 1.2 Giữ người (khóa nhận dạng)
- Đính **bảng thiết kế A** làm ảnh nhận dạng; đính **ảnh mốc B** chỉ để lấy **cách vẽ** (với nhân vật khác Báo: cấm chép mặt, tóc, vóc dáng, quần áo, màu, tình trạng của Báo).
- **Kiểm kê R13** trong prompt: đánh số **mọi** món + **mọi bộ phận cơ thể lộ ra** (hai tay, hai bàn tay, hai chân, giày/dép). Thiếu một mục là hỏng (bẫy IC1, IC3).
- Màu đúng HEX của bảng A; bên TRÁI/PHẢI là của nhân vật.

## 1.3 Chi tiết hóa từng món (khối `ITEM DETAIL`)
Mỗi món một dòng: chất liệu, cấu tạo, đường may/nút/túi, nếp, **tình trạng** (từ bảng đầu vào). Chi tiết cấu tạo Claude thêm (hợp lý theo loại vật, không mang
thông tin cốt truyện) phải liệt kê trong gói prompt để user gạch nếu không muốn. Không thêm chi tiết mang thông tin cốt truyện mà JSON/hồ sơ không có.

## 1.4 Tình trạng riêng của nhân vật (khối `BODY CONDITION` + `CLOTHING CONDITION`)
- Lấy từ bảng đầu vào mục B–F. Viết **cả điều có và điều không**: "NO visible veins", "clothes slightly faded and wrinkled, NOT new".
- Ảnh mốc B là người gầy khỏe, tay có cơ, đồ mới sạch: prompt cho nhân vật khác **luôn** có câu không chép tình trạng của ảnh mốc (R15).
- Với Báo (đầu vào ở `InvestigateCharacter_REF.prompt.md`): gầy khỏe, không gân, không cơ phồng, đồ mới sạch.

## 1.5 Ngân sách chi tiết cho màn tổng (R14)
- Vẽ: đúng loại vật, hình, màu, đường cấu tạo chính, đường may chính, nếp, cảm giác chất liệu qua nét gạch.
- **Không vẽ ở màn tổng** (để dành cho cận cảnh): sợi vải/vân dệt từng sợi, lỗ dây, chốt khóa, nút bấm nhỏ, nội dung màn hình (ngoài vài vạch đơn giản),
  vân bên trong miếng dán, vết mòn nhỏ, đầu dây giày, vân đế giày, chữ nhỏ.
- Áp **đều cho mọi món**; không món nào to hơn, nét hơn, sáng hơn, tương phản hơn, không viền sáng/quầng riêng.

## 1.6 Khung, nền, ánh sáng (theo ảnh mốc đã duyệt)
- **Toàn thân** (từ đỉnh tóc tới đế giày), dọc **2:3 (1024 × 1536)**, nhân vật chiếm ≈ 92% chiều cao, ở giữa. Khung "tới giữa đùi" làm mất giày (IC3): không dùng.
- Góc **3/4 quay về bên TRÁI người xem**, như góc 1 của bảng thiết kế A; hai tay buông thả, **cả hai tay và hai bàn tay đều thấy** (tay phía xa bị thân che một phần).
- Nền **xám nhạt phẳng `#E6E6E8`** (để tách nhân vật làm lớp riêng). Nền toa ở đồ họa B là thành phần Background (`INVESTIGATE_BACKGROUND_STYLE.md`).
- Ánh sáng: nắng ấm mềm từ **trên bên phải**, bóng xanh chàm, không đen; không bóng đổ lên nền, không lóa, không quầng (BASELINE, theo ảnh mốc; khác quy tắc
  "không nướng ánh sáng" của đồ họa A; ánh sáng màn investigate trong Unity chưa bàn).
- Dáng: dáng đứng thả tay để khóa thiết kế. Dáng riêng, animation, juice của màn investigate: **chưa chốt** (Phần 3).

---

# PHẦN 2. QUY TRÌNH VỚI CHATGPT

## 2.1 Các bước
1. **Kiểm tra điều kiện:** nhân vật đã có bảng thiết kế A **user duyệt** (`ArtSource/WorldArt/Characters/<NPC_ID>_Sheet.png`). Chưa có → làm A trước (`CHARACTER_STYLE.md` Phần 2A).
2. **Bảng đầu vào:** Claude đọc nguồn (Sheet + `.prompt.md`, `CHARACTERDOCS.docx`, `Data/Investigate/<NPC_ID>.json`, thoại), điền `templates/INVESTIGATE_CHARACTER_TEMPLATE.md`
   ra `fe-experiment\work\inv_<npc>\INPUT.md`, ghi nguồn từng dòng; **user góp ý / duyệt**.
3. **Gói prompt** `PROMPT_<nn>.md` (`PROMPT_GUIDE.md` §1) theo khung §2.3; ghi "Chi tiết Claude thêm" và "Từ bảng đầu vào → prompt".
4. User chạy ChatGPT, lưu `GPT_<nn>.png`. **Chấm** theo §2.4.
5. **Sửa:** vòng sau kế thừa nguyên văn, chỉ thêm/sửa đúng chỗ lỗi, ghi "Tóm tắt (vòng n)" (`PROMPT_GUIDE.md` §0).
6. **Đạt:** user duyệt mắt → lưu `ArtSource/WorldArt/Characters/<NPC_ID>_Investigate.png` + `.prompt.md` (tên PROPOSED, Phần 3) kèm đầu vào đã duyệt.

## 2.2 Ảnh đính kèm
1. Bảng thiết kế A đã duyệt của nhân vật (nhận dạng).
2. `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png` (cách vẽ B).
3. (tùy) ảnh vật mẫu đã dùng ở bảng A (chỉ lấy kiểu dáng).

## 2.3 Khung prompt (rút từ prompt Báo đã đạt; `<...>` = điền từ bảng đầu vào)
Nguyên văn prompt đã đạt: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.prompt.md`. Khung dưới giữ đúng các câu đã chứng minh; phần mới so với prompt Báo:
câu tách phong cách ở ảnh 2, khối `BODY CONDITION` / `CLOTHING CONDITION`, R15 (**chưa thử** trên nhân vật thứ hai).

```text
Attached image 1 is the APPROVED character design sheet of "<NAME>": three views of the same <person>, drawn in the game's normal simplified art style. Image 1 is used ONLY as the identity reference (<his/her> hair shape, outfit, colors, accessories, age and build). Do NOT copy its layout, its three-view arrangement or its grey sheet look.
Attached image 2 is an APPROVED "investigate" rendering of a DIFFERENT character (a young man in running clothes). Copy ONLY its drawing style EXACTLY: the deep indigo ink outlines, the hatching and cross-hatching, the flat slightly desaturated color fills under the ink, the subtle paper grain, the way the face is structured. Do NOT copy his face, hair, body, build, muscles, clothes, colors, accessories or how clean or new his clothes look.

Draw ONE new illustration: a larger, more detailed portrait of exactly the SAME character as image 1, for an "investigate" screen in a 2D narrative game. In the game <he/she> normally appears in the simple style of image 1; this picture shows the SAME person redrawn with MORE detail and a different, richer rendering. <He/She> is NOT a new character and NOT a redesign: same person, same hair, same outfit, same colors, same accessories, same age, same build. ONLY the rendering style and the level of detail change.
RENDERING STYLE (follow literally, do not mix with any other style): INK GRAPHIC NOVEL / COMIC ILLUSTRATION.
- Confident ink outlines in deep indigo #1E2250 (NOT black), thick on the outer contour and thinner inside, with slightly varied line weight like brush-pen inking.
- Shadows are made with hatching, cross-hatching and a few solid ink-filled shadow shapes in deep indigo #1E2250. Under the ink, the color fills are mostly flat in the given palette, slightly desaturated.
- A very subtle paper grain over the figure. NO halftone dots, NO panel borders, NO speech bubbles, NO text.
DETAIL LEVEL L2 - "SEMI-REALISTIC":
- Proportions: realistic <age group> proportions, about <7> heads tall.
- Face: a fully structured face. Eyes with eyelids, iris and pupil, light eyelashes; eyebrows with natural shape<placement note>; a nose with a bridge and soft nostril shading; lips with a clear upper and lower form; soft cheekbone and jaw modelling. Skin is smooth with soft shading, NO pores<, age marks ONLY as listed in BODY CONDITION>.
- Hands: anatomically correct, five fingers, relaxed, with soft knuckle and nail indications.
- Hair: many separate locks with highlights, still in the same <hair shape> as image 1.
- Clothing: natural fabric folds at the shoulder, chest, sleeve and waist; collar and seam hints.
- Overall detail density: medium to high.
MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt; if something is not described here, leave it out):
R1. SAME PERSON. Draw EXACTLY the items listed in the character card below, in exactly the listed colors, on exactly the listed side. Nothing extra, nothing missing, except details that are naturally hidden in this view (see R9). <He/She> must be recognizable as the same person as in image 1.
R2. The ONLY things that change compared with image 1 are the rendering style (see RENDERING STYLE) and the amount of detail (see DETAIL LEVEL). Do not change the hair shape, the outfit design, the colors, the accessories or the age.
R3..R5. <one rule per special item: hair vs headwear, marks on the face/skin, small accessories with an orientation; copy the wording style of the Bao prompt>
R6. COLORS: keep every clothing color from the card exactly (hue stays the same; the style may only add shading and highlights). Shadows are tinted cool blue-indigo (#343C74 or #6C5C94), never pure black, never gray. No neon, no oversaturation, no color tint over the whole picture.
R7. NO text, letters, numbers, logos, brand names or symbols anywhere<, including on ...>.
R8. AGE AND BUILD: <age sentence>; <face shape>; <build from input B: muscles, veins, fat, shoulders, posture> — write what is NOT there too (e.g. NO visible veins, NO bulging muscles).
R9. VISIBILITY: in this three-quarter view the viewer sees mostly <his/her> LEFT side and front. <Near arm/hand and its items>. <HIS/HER> RIGHT ARM MUST BE DRAWN: it is the far arm, on the viewer's LEFT side of the body; it hangs relaxed straight down, its upper arm partly overlapped by the chest, but the sleeve, the forearm and the WHOLE right hand are clearly visible beside the front of the right thigh, slightly smaller because it is farther away. A person with only one visible arm is WRONG. Both legs and both <shoes> are visible. Never draw a hidden detail just to show it.
R10. STYLE PURITY: use ONLY the RENDERING STYLE named above. Do not blend in another style. It must NOT be a photograph.
R11. LEVEL PURITY: follow the DETAIL LEVEL block exactly: not simpler and not more realistic than it describes.
R12. ONE figure only, full body from the top of the hair to the <shoe> soles: one person, no second person, no sheet layout, no multiple views, no props, no seat, no train, no window.
R13. COMPLETE INVENTORY: every one of these <N> items MUST appear, each exactly as described in the card and in ITEM DETAIL. If any one is missing, cropped out, merged into another or simplified away, the image is wrong:
  <1 ... ; every clothing item, trim, accessory, mark; BOTH arms and BOTH hands; both legs; both shoes>.
R14. DETAIL BUDGET (this is the overview picture; every item will also get its own extreme close-up picture later, so leave the finest details for those): draw EVERY item clearly readable at a glance as its exact type, with its correct shape, color, construction lines, main seams, folds and material feel shown through the hatching. Do NOT draw micro-details: <list per character from input G: tiny parts, screen contents, weave threads, wear marks, small print...>. Apply this budget EQUALLY to every item: no item is drawn larger, sharper, brighter, more contrasted or more detailed than the others, and no item gets an extra outline, glow or highlight.
R15. CONDITION: draw the body and the clothes EXACTLY in the condition written in BODY CONDITION and CLOTHING CONDITION, not cleaner, not dirtier, not newer, not older, not more muscular and not less. Do NOT take the build, muscles, veins or the clean new clothes of image 2.

CHARACTER "<NAME>" (keep this design exactly the same as in image 1):
- Person: <age, build, skin base color name + HEX (the style may add natural shading, it must stay this tone)>.
- Face and expression: <face from input C; default expression; gaze toward the viewer's left>.
- Hair: <shape from Sheet>; condition: <input D>.
- <one line per clothing item: type, color name + HEX, fit, side>.
- <one line per accessory: type, color, side>.
- No other accessories: <list of things that must not appear>.
BODY CONDITION: <input B as visible attributes, including what is NOT there>.
CLOTHING CONDITION: <input E/F per item: new / clean / faded / wrinkled / stained where / torn where>.
ITEM DETAIL (how to render each item at this detail level; obey R14):
- <one line per item: material, construction, seams, folds, condition>.
Lighting: a soft warm key light from the upper right of the picture (like gentle window sunlight), with cool blue-indigo shadows. No cast shadow on the background, no lens flare, no strong glare, no glow, no bloom, no rim-light halo.
Background: one plain flat very light grey #E6E6E8, no gradient, no vignette, no texture, no objects.
No text, letters, numbers or logos anywhere.
TASK: ONE full-body portrait illustration of <NAME>, portrait orientation 2:3 (1024 x 1536). Three-quarter view: body and head turned toward the viewer's LEFT so the viewer sees <his/her> LEFT side and front. Framing: from the top of the hair down to the soles of the <shoes>, standing on an invisible ground line, the figure centered and filling about 92% of the canvas height, with a small margin of plain background around <him/her>. Both arms hang relaxed at the sides: <near hand + items> on the near side, and the right forearm and whole right hand visible on the far side, beside the right thigh (R9). The picture is a detailed "investigate" portrait of the same person as image 1, in the drawing style of image 2.

Before you finish, check each point and fix the image if any fails: (a) it is clearly the same person as image 1: <key identity items>; (b) the rendering style matches image 2 and the RENDERING STYLE block and is not mixed with another; (c) the detail level matches the DETAIL LEVEL block, not more and not less realistic; (d) <special items: sides, orientation>; (g) no text, numbers or logos anywhere; (h) one figure only, plain light-grey background, no train; (i) <age check>; (j) no extra accessories; (k) it is an illustration, not a photograph; (l) all <N> items of R13 are present, the full body including both <shoes> is in the frame; (m) <build check from R8>; (n) no item is more detailed or more noticeable than the others, and no micro-details listed in R14 are drawn; (o) TWO arms and TWO hands, the right hand visible beside the right thigh; (p) body and clothes match BODY CONDITION and CLOTHING CONDITION, nothing copied from image 2's build or clothes.
If anything still differs from image 1's character design, I will ask you to redo it, so keep <his/her> identity (hair, outfit, colors, accessories) first.
```

## 2.4 Chấm ảnh (thêm vào KT/PC của `PROMPT_GUIDE.md` §4)
| # | Kiểm | Cách |
|---|---|---|
| ICK1 | **Đủ món** | Đánh dấu từng mục R13 trên ảnh; thiếu một mục → SỬA |
| ICK2 | **Cùng người** | Đặt cạnh bảng A: tóc, màu, món, bên trái/phải, tuổi |
| ICK3 | **Đúng phong cách B** | Đặt cạnh ảnh mốc: viền chàm, nét gạch, màu phẳng, vân giấy; không pha style khác |
| ICK4 | **Đúng tình trạng** | So với bảng đầu vào B–F: cơ/gân/đồ sạch bẩn đúng như ghi; không giống ảnh mốc ở những điểm bảng không ghi |
| ICK5 | **Ngân sách chi tiết** | Không có chi tiết siêu nhỏ trong danh sách R14; mọi món cùng độ nổi (làm mờ/xám ảnh mà vẫn không món nào nổi hẳn) |
| ICK6 | **Giải phẫu** | Hai tay, hai bàn tay 5 ngón, hai chân; không thừa/thiếu ngón; tay xa có thấy |
| ICK7 | **Khung** | Toàn thân, đủ giày, nền xám phẳng, 2:3 |

---

# PHẦN 3. CHƯA CHỐT

| # | Chủ đề | Hiện trạng | Cần chốt |
|---|---|---|---|
| Q1 | **Investigate Background** (chi tiết: `INVESTIGATE_BACKGROUND_STYLE.md`) | **Đã chốt (DL-537):** nền riêng theo bối cảnh thật quanh từng nhân vật, cùng nét/gạch với nhân vật, giữ bộ màu A làm dịu; nhân vật giữa, toàn thân, khung Zoom 2. Ảnh mốc: `InvestigateBackground_REF.png` | Còn mở ở file Background: ngoài cửa sổ, tách lớp, đặt trên màn 16:9, dáng ngồi |
| Q2 | **Investigate Spot** (màn cận cảnh; chi tiết: `INVESTIGATE_SPOT_STYLE.md`) | Ảnh cận cảnh đã thử (M2) là đồ họa A. Theo luồng mới, cận cảnh dùng đồ họa B, chi tiết **hơn** màn tổng (Nguyên tắc nền 5). Chưa có prompt B | Soạn và thử prompt cận cảnh B; khi chốt, **gộp** phần InvestigateSpots (`INVESTIGATE_STYLE.md`) vào thành phần Investigate (user: "chắc sẽ gộp", PROPOSED) |
| Q3 | **Code / UI** | Focus View hiện **sao chép sprite A** của NPC (`InvestigateStage`) và vẽ ô `region` theo tọa độ của NPC trong toa. Đồ họa B là **ảnh khác** (khác tỉ lệ, khung) nên cần cách hiển thị mới và tọa độ ô sáng riêng cho ảnh B | Cần user duyệt thay đổi code/UI và cách đặt vùng; Frontend không tự sửa JSON/code |
| Q4 | Pose, animation, juice của màn investigate | Chưa bàn (user: Character "sẽ xây kĩ hơn") | Dáng riêng? chuyển động vào/ra? hiệu ứng chuyển A ↔ B? (`fe-animation`, `fe-lighting-fx`) |
| Q5 | Tên file, độ phân giải, hậu kỳ | Đề xuất `<NPC_ID>_Investigate.png` (+ `.prompt.md`) ở `ArtSource/WorldArt/Characters/`; ảnh ChatGPT 1024 × 1536 | Tên, thư mục trong `Frontend/`, cỡ xuất, tách nền |
| Q6 | Ánh sáng | Ảnh B mang sẵn nắng nhẹ (theo ảnh mốc) | Có để Unity thêm ánh sáng ở màn investigate không (`fe-lighting-fx`) |

---

# PHỤ LỤC. SỔ BẪY (INVESTIGATE CHARACTER)

Mỗi lần gặp lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn → ví dụ, ngày).

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| IC1 | Mất tay phía xa (chỉ có một tay) | **Prompt** ghi "right arm … NOT drawn" cho góc 3/4 | R9 bắt vẽ tay xa (cẳng tay + bàn tay cạnh đùi); R13 có "BOTH arms and BOTH hands"; câu kiểm (o) | Báo v2, 2026-12-05 |
| IC2 | Nhân vật cơ bắp, nổi gân dù bảng A gầy | Mức L2 + nét gạch khiến ChatGPT mặc định dáng thể thao | R8 ghi rõ vóc dáng và điều KHÔNG có; R15 + bảng đầu vào mục B | Báo S3_L2 (ảnh đầu), 2026-12-05 |
| IC3 | Mất giày / món ở thấp | Khung "tới giữa đùi" | Khung toàn thân (§1.6); R13 | Báo S3_L2, 2026-12-05 |
| IC4 | Nhân vật khác bị vẽ giống Báo (cơ, đồ mới, sạch) | Ảnh mốc B là Báo | Câu tách phong cách ở ảnh 2 + R15 + bảng đầu vào | Dự phòng |
| IC5 | Màn tổng đã lộ hết chi tiết, cận cảnh không còn gì mới | Không giới hạn chi tiết | R14 + danh sách để dành ở bảng đầu vào mục G | Dự phòng |
