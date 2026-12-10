# NPC_THIEN_AN_Sheet: bảng thiết kế Thiên Ân (NPC_THIEN_AN)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 01, duyệt ngay lần đầu). Dùng làm ảnh tham chiếu cho dáng đứng "vừa phát hiện mất ví" của Thiên Ân. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu mái, bên tay chạm túi do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_THIEN_AN_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md` ở `fe-experiment\work\char_thienan\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Thiên Ân), thoại D3. ID `NPC_THIEN_AN`. Nạn nhân của tuyến móc túi (Gia Huy, Thiên Bảo).
- **Thiết kế duyệt:** nam ~26–30, lập trình viên, gầy vai hẹp, hơi khom, đầu cúi; tóc đen nâu mái ngố lệch, sơ mi cộc xanh lam xám mở ngoài áo thun kem, chinos be, giày vải trắng cũ. Không có ví trên sheet (khoảnh khắc mất ví).
- **Ghi chú:** biến thể sau khi lấy lại ví dùng mẫu ví da nâu có khóa bấm tròn trong `NPC_THIEN_BAO_Sheet.png`.
- **Lệch nhỏ so với INPUT (user chấp nhận):** tay PHẢI chạm túi sau chỉ đọc rõ ở góc chính diện (tay đưa ra sau hông); ở hai góc còn lại tay trông chỉ buông gần hông, không thấy rõ chạm túi sau. Cần xem lại khi làm sprite.

## Đầu vào user (INPUT)
# INPUT — Thiên Ân (NPC_THIEN_AN)

## A. Nhân vật

Thiên Ân, nam 26–30 tuổi, là lập trình viên xuất hiện ở Ngày 3. Anh vừa phát hiện mất ví và giấy tờ. Anh hiền, có vẻ buồn nhẹ và lo lắng. Nếu được giúp, anh có thể lấy lại ví và vui hơn.

## B. Vóc dáng và tư thế

Dáng gầy, vai hẹp xuôi, cao hơn cô gái REF khoảng một phần năm đầu khi cùng tỷ lệ. Lưng hơi khom, đầu và mắt hơi cúi, hai chân đặt vững. Tay phải chạm nhẹ mặt ngoài quần ở vùng túi sau bên phải. Tay trái buông tự nhiên.

## C. Tóc, mặt và trang phục

Tóc đen nâu, mái ngố mềm chải lệch, đuôi mái dừng trên mắt. Mắt oval nhỏ, đầu ngoài hơi cụp. Sơ mi cộc tay xanh lam xám nhạt mở ngoài áo thun trắng kem, quần chinos be, giày vải trắng cũ.

## D. Cảnh vừa mất ví

Túi quần sau bên phải trống và phẳng. Bàn tay chạm vải gần mép túi. Sheet này vẽ khoảnh khắc phát hiện mất ví. Khi vẽ biến thể sau khi lấy lại, dùng mẫu ví da nâu có khóa bấm kim loại tròn trong `NPC_THIEN_BAO_Sheet.png`.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt, tóc | #C89074, #29252D, #352D2E |
| Sơ mi xanh lam xám nhạt | #A6BCC8 |
| Áo thun trắng kem | #F1E8D9 |
| Chinos be | #B5A185 |
| Giày vải trắng cũ, đế | #E5DDCF, #BEAE98 |

## F. Phạm vi

Sheet ba góc toàn thân, cùng một tư thế. Nét viền mềm, mảng màu phẳng, mắt oval nhỏ và tay mitten theo REF. Không thêm ví, laptop, balo, kính, thẻ công ty, chữ hoặc logo.


## Prompt vòng 01 (đã duyệt)

# NPC_THIEN_AN — PROMPT_01

Vòng 01 · Thiên Ân, 26–30 tuổi, lúc vừa phát hiện mất ví. Dáng gầy, mái ngố lệch mềm, áo xanh lam xám nhạt và quần be.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Thiên Ân (NPC_THIEN_AN), a software developer aged 26–30. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, tiny mitten hands, small shoes, small solid oval eyes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Give Thiên Ân his own lean build, soft side-swept fringe, light open shirt and subdued pocket-checking pose.

This sheet depicts the moment he realizes his wallet is missing. He looks gentle, quietly concerned and slightly dejected. Communicate this through lowered eyes, gently rounded shoulders and a small checking gesture.

MANDATORY RULES

R1. Draw only Thiên Ân and the garments below. Keep the same anatomical sides, pose, scale and colors across all views.
R2. Use small solid dark oval eyes. Give them a subtle downward tilt at their outer ends, with both eyes on the same level in front. Narrow the far eye a little in three-quarter view and keep one near eye in strict profile. No eyebrows, lashes, eye whites, pupils, nose, mouth or expression marks.
R3. Draw short dark brown-black hair with a loose, soft fringe swept slightly toward HIS RIGHT. Form the fringe with two or three rounded locks. Leave a clear strip of forehead between the hair and eyes. Use a compact crown, soft temples and simple short nape.
R4. HIS RIGHT hand rests lightly against the outside fabric near his empty right rear pocket. Keep it at the side of the right hip and slightly toward the back, with the fingertips pointing down. HIS LEFT hand hangs naturally, empty. In front view the checking hand is on the viewer's LEFT.
R5. Use even flat fills and thin soft contours slightly darker than the local fill. Keep only a few broad shading shapes. No weave texture, gradients, specular highlights, exaggerated folds or detailed anatomy.
R6. Use one linked standing pose in all views. Both feet are planted, knees relaxed, shoulders narrow and gently rounded, head slightly inclined. Keep the pocket-checking gesture small. Leave the checked pocket flat, with no bulge or object.
R7. No visible wallet, banknotes, documents, phone, computer, badge, bag, glasses, jewelry, lettering or logos.
R8. Keep both hands small and mitten-shaped. The checking hand touches the trouser fabric without going inside. Keep its wrist and exposed edge readable in front view. Let the turn hide parts of the hand naturally in the left-facing views. Do not put the free hand on the pocket.
R9. AGE AND BUILD. Draw a lean young adult aged 26–30, roughly one fifth of a reference head taller than the standing girl at shared world scale. Use narrow shoulders, a lightly forward neck and slender limbs while preserving the game's compact adult anatomy.
R10. SYNC. Rotate one figure as a whole. Keep the crown, eyes, shoulders, shirt hems, sleeve hems, wrist heights, pocket position, trouser hems and soles coordinated across all three views. Align the soles on a single baseline.
R11. Respect occlusion. The checked right rear pocket is on the far side in left profile. Show the right hand and pocket only where the body actually exposes them. Keep the overshirt open at the same angle and let each layer turn with the torso.
R12. Check this feature mapping across all views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Face and fringe | Two small eyes with far eye narrowing, same soft fringe | One eye, slight forward head angle and soft short nape | Both eyes clear beneath the same off-center fringe |
| Build and pose | Same lean silhouette and slight shoulder rounding | Near left arm hangs free, head and shoulders show the slight incline | Same grounded stance, narrow shoulders and relaxed knees |
| Pocket check | Far right hand at the right hip where exposed | Far right hand and pocket hidden wherever blocked | Right hand brushes his hip on the viewer's LEFT; left hand hangs free |
| Clothes and shoes | Open light-blue overshirt and ivory tee, beige chinos | Same sleeves, hems and low canvas shoes | Both layers readable, straight hems and both toes forward |

CHARACTER CARD

- Face and hair. Warm skin #C89074, Ink #29252D eyes and soft dark brown-black hair #352D2E. Keep the softly rounded face and eye-only facial rendering. The loose fringe sits above the eyes, with a few asymmetrical rounded shapes and no separate strands.
- Shirt layers. Muted powder blue-grey #A6BCC8 short-sleeved collared overshirt, worn open, over a plain ivory #F1E8D9 crew-neck T-shirt. Simple collar and clean placket edges, no chest print or decoration.
- Trousers and shoes. Straight light beige chinos #B5A185, with minimal seams and a simple flat empty right rear pocket. Small worn off-white canvas shoes #E5DDCF with a subdued warm sole edge #BEAE98. Both shoes have softly rounded toes.
- Pose and props. Right mitten hand lightly pats the fabric beside the empty rear pocket and left mitten hand rests at his side. Both hands are empty.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 character sheet on an opaque flat light-grey #E8E8E8 background. Show three full-body views in the following order, with equal scale, clear spacing and one baseline.

1. Three-quarter facing viewer's LEFT. Show the front and near left side, and the far pocket-checking hand only where naturally exposed.
2. Strict LEFT profile facing viewer's LEFT. Show one eye, the slightly forward head and free near hand. Let the body hide the right pocket and right hand if they are blocked.
3. Front facing the viewer. Show the layered shirt and empty hands. The checking hand sits close to the hip on the viewer's LEFT.

Use even soft light. No scenery, labels, arrows, UI, floor marks or cast shadows. Before finishing, verify the same gentle expression, consistent thin silhouette, light blue and beige clothing, right-side pocket check and empty hands throughout.
```
