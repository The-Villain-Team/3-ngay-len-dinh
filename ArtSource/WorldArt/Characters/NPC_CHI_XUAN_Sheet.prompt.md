# NPC_CHI_XUAN_Sheet: bảng thiết kế Chị Xuân (NPC_CHI_XUAN)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 01, duyệt ngay lần đầu). Dùng làm ảnh tham chiếu cho dáng đứng của Chị Xuân (mẹ bé Bi). Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu buộc tóc, cỡ túi do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_CHI_XUAN_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md` ở `fe-experiment\work\char_chixuan\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Chị Xuân), thoại D3. ID `NPC_CHI_XUAN` khớp `NpcIds.cs`. Mẹ bé Bi; sheet vẽ riêng để ghép với bé Bi sau.
- **Thiết kế duyệt:** nữ ~32–36, dáng vừa hơi đầy đặn; tóc đen dài buộc đuôi ngựa thấp bằng dây thun tối, hai lọn mái ôm mặt; áo cộc cổ vuông xanh ngọc xám, quần kem ống rộng, giày vải trắng ngà; túi tote vải be đeo vai PHẢI (bên trái người xem ở chính diện), tay PHẢI giữ quai, tay TRÁI buông chếch nhẹ chờ nắm tay Bi.
- **Lưu ý:** tay TRÁI "chờ nắm tay Bi" chỉ hơi chếch ra ở ảnh, khó thấy là bàn tay mở; cần xem lại khi ghép với bé Bi. Tote ở góc nghiêng trái bị che (nằm phía xa), đúng thực tế.

## Đầu vào user (INPUT)
# INPUT — Chị Xuân (NPC_CHI_XUAN)

## A. Nhân vật

Chị Xuân, khoảng 32–36 tuổi, là mẹ bé Bi và xuất hiện ở Ngày 3. Chị đưa Bi đi Suối Tiên. Ba Bi thường xuyên vắng nhà vì công việc nên chuyến này chỉ có hai mẹ con. Chị dịu dàng, kiên nhẫn và hơi mệt.

## B. Vóc dáng và tư thế

Dáng người vừa, hơi đầy đặn, thấp hơn cô gái REF một chút khi cùng tỷ lệ. Vai thả lỏng, người nghiêng rất nhẹ về bên trái. Tay trái đưa ra chếch nhẹ ở ngang đùi, bàn tay mở vừa đủ để sau này ghép với tay bé Bi. Tay phải giữ nhẹ quai túi ở trước người.

## C. Tóc, mặt và trang phục

Tóc đen dài qua vai, buộc đuôi ngựa thấp ở gáy bằng dây thun tối màu. Hai lọn mái mềm ôm mặt, để lộ một phần tai. Mắt oval nhỏ hơi tròn, nét hiền. Áo cộc tay cổ vuông xanh ngọc xám, quần kem ống rộng, giày vải trắng ngà.

## D. Túi và bố cục

Một túi tote vải be cỡ vừa đeo trên vai phải, thân túi chạm hông phải. Trong góc chính diện, tote ở bên trái người xem và tay chờ nắm tay Bi ở bên phải. Sheet chỉ vẽ Chị Xuân để có thể ghép riêng với bé Bi.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt, tóc | #CA967A, #29252D, #342D30 |
| Dây thun buộc tóc | #54464B |
| Áo xanh ngọc xám | #648D88 |
| Quần ống rộng màu kem | #E4D7BF |
| Giày vải trắng ngà | #EEE5D5 |
| Túi tote vải be | #CDB79D |

## F. Phạm vi

Một sheet ba góc toàn thân của cùng một tư thế, giữ cel-shading phẳng, viền mềm và tay mitten theo REF. Không thêm người thứ hai, mũ rơm, chai nước lộ khỏi túi, phụ kiện, chữ hoặc logo.


## Prompt vòng 01 (đã duyệt)

# NPC_CHI_XUAN — PROMPT_01

Vòng 01 · Chị Xuân, 32–36 tuổi. Tóc đuôi ngựa thấp, áo xanh ngọc xám, quần kem ống rộng, tote vai phải và tay trái đưa nhẹ ra để ghép tư thế nắm tay bé Bi.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.

```text
Draw one original Vietnamese NPC named Chị Xuân (NPC_CHI_XUAN), a woman aged 32–36 taking her young daughter Bi on an outing to Suối Tiên. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, small solid oval eyes, tiny mitten hands, small shoes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show approved turnaround presentation. Give Chị Xuân her own softly rounded adult build, low ponytail, muted teal top and right-shoulder tote.

She is patient and affectionate, with a little quiet fatigue. Convey this through the small rounded eyes, relaxed shoulders and a restrained lean toward the side where her daughter will stand. Draw Chị Xuân alone on the sheet.

MANDATORY RULES

R1. Draw only Chị Xuân, the listed clothing and one canvas tote. Keep the same anatomical sides, colors, pose and proportions across all views.
R2. Use small solid dark oval eyes with softly rounded contours. Show two at the same height in front, a slightly narrower far eye in three-quarter view and one eye in strict profile. No eyebrows, lashes, eye whites, separate pupils, nose, mouth or facial marks.
R3. Draw dark hair that reaches just past the shoulders when loose, gathered at the nape into a low ponytail that falls just below the shoulder line. Add two broad soft face-framing locks, one per side, with each ear partly exposed. Keep a single simple dark hair tie and preserve the same hair shapes through the turn.
R4. The canvas tote is on HER RIGHT shoulder, with the bag resting against her right hip. HER RIGHT mitten hand lightly holds the strap around lower-chest height. HER LEFT arm relaxes down and reaches slightly away from the left thigh, with its hand open a little at mid-thigh height. In front view the tote is on viewer's LEFT and the offered hand on viewer's RIGHT.
R5. Use uniform flat fills, a few broad soft shade shapes and thin outlines slightly darker than local colors. Keep the canvas and garment fabrics matte. No gradients, photo texture, hard highlights or dense folds.
R6. Use one fixed standing pose. Feet planted, knees relaxed, shoulders soft and torso leaning very gently to her left. Keep her right elbow comfortably bent. The left hand should be low enough to join a small child's hand in a separate sprite composition, with a little clear space around it.
R7. Keep the bag, shoes and clothing free of text and logos. No visible bag contents, water bottle, hat, jewelry, glasses, phone or additional props.
R8. Keep both hands simple and mitten-shaped. The right hand closes gently around the tote strap. The left hand has one softly separated thumb and a relaxed mitten shape, ready to close around a child's hand. Keep it clearly visible where the pose exposes it. Draw no child, extra hand or objects touching that hand.
R9. AGE AND BUILD. Draw an adult woman aged 32–36 at the game's scale, about one tenth of the REF girl's head height shorter than the standing girl. Medium shoulders, softly rounded waist and hips, and grounded adult proportions. The warmth comes from her posture and gently rounded eyes.
R10. SYNC. Rotate one figure in place. Keep crown, ponytail tie, eye height, shoulders, neckline, wrists, bag height, trouser hems and soles coordinated across all three views. Use one scale and baseline.
R11. Respect occlusion. Keep the tote on the right side, including when it is hidden in strict left profile. Keep the right hand on the same strap and the left hand at the same height as she turns. Preserve the actual projection of the ponytail behind her neck.
R12. Check this feature mapping across all views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Hair and eyes | Two small eye ovals, near framing lock and low ponytail where exposed | One eye and ponytail tied low at the nape | Both eyes and framing locks, ponytail only where visible beside the neck |
| Left hand | Near arm reaches slightly outward at mid-thigh height | Same low near hand seen in its true projection | Offered hand on viewer's RIGHT, softly open |
| Right tote and hand | Far right strap and bag only as exposed, same grip | Far-side tote and hand hidden wherever blocked | One strap and tote on viewer's LEFT, right hand holding the strap |
| Clothes and shoes | Square neckline and loose cream trouser legs | Same garment hems, near toe pointing left | Square neckline, both wide legs and both off-white shoes |

CHARACTER CARD

- Face and hair. Warm skin #CA967A, small Ink #29252D eyes, dark brown-black hair #342D30 and plain muted tie #54464B. Soft side locks partly frame the ears and a tidy low ponytail balances the silhouette.
- Top. Muted grey teal #648D88 short-sleeved top with a simple softened square neckline, plain front and relaxed fit. No decorative trim.
- Trousers and shoes. Cream #E4D7BF wide-leg trousers, with full hems ending just above the small off-white #EEE5D5 canvas flats. Keep two separate leg shapes and a simple sole edge.
- Tote. One medium rectangular canvas tote #CDB79D, softly rounded at the lower corners, with a plain shoulder strap over HER RIGHT shoulder. The bag hangs beside her right hip. Its opening has no visible contents. Her right hand lightly steadies the strap.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 character sheet with an opaque light-grey #E8E8E8 background. Place three full-body figures at the same scale and baseline, with clear gaps between figures and comfortable margins.

1. Three-quarter facing the viewer's LEFT. Show the left ready-to-hold hand, near eye and visible side of the low ponytail. Show the far tote wherever it is physically exposed.
2. Strict LEFT profile facing the viewer's LEFT. Show the low ponytail, one eye, and the offered near hand only in its actual projection. Keep the far tote hidden where blocked.
3. Front facing the viewer. Show the tote on viewer's LEFT and the subtly offered hand on viewer's RIGHT. Leave clear empty space beside the left hand.

Use even soft light. No labels, arrows, scenery, UI, floor marks or cast shadows. Before finishing, verify the same ponytail and stance, the right-side tote, the left hand at child-hand height, and one character alone in each view.
```
