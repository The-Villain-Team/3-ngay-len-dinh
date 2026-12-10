# NPC_THIEN_BAO_Sheet: bảng thiết kế Thiên Bảo (NPC_THIEN_BAO)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-04 (vòng 01, duyệt ngay lần đầu). Dùng làm ảnh tham chiếu cho dáng đứng của Thiên Bảo. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu tóc fade, hình ví và khóa do Claude đề xuất, user duyệt qua ảnh).
- **Ảnh gốc:** `NPC_THIEN_BAO_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `INPUT.md`, `PROMPT_01.md` ở `fe-experiment\work\char_thienbao\`).
- **Nguồn:** `CHARACTERDOCS.docx` (Thiên Bảo), thoại D3. ID `NPC_THIEN_BAO`. Đồng bọn của Gia Huy trong tuyến móc túi.
- **Thiết kế duyệt:** nam ~28–33, lực lưỡng vai xuôi, bụng đầy, tóc đen fade cao; bomber xám khói mở khóa xắn tay, áo thun đen, jean đen, sneaker đen đế ngà; hình xăm rồng (cùng mẫu `NPC_GIA_HUY_Sheet`) ở cẳng tay TRÁI, tay PHẢI để trơn; ví da nâu có khóa bấm nhô khỏi túi áo bên PHẢI của Bảo (bên trái người xem ở chính diện), là vật nhận dạng để dùng lại cho Thiên Ân.
- **Ghi chú:** rồng trên Thiên Bảo được chuyển sang tay trái không lật gương. Đối chiếu với `NPC_GIA_HUY_Sheet.png` khi làm sprite/Investigate. Ví trong ảnh nhô ở mép túi quần/áo thấp ngang hông; user chấp nhận.

## Đầu vào user (INPUT)
# INPUT — Thiên Bảo (NPC_THIEN_BAO)

## A. Nhân vật

Thiên Bảo, nam 28–33 tuổi, là đồng bọn của Gia Huy trong tuyến móc túi Ngày 3. Hình xăm rồng giống Gia Huy và chiếc ví của Thiên Ân lộ khỏi túi áo khoác là hai manh mối.

## B. Vóc dáng và tư thế

Người lực lưỡng, vai rộng xuôi, ngực dày, bụng hơi đầy và cổ ngắn. Cao ngang cô gái REF ở cùng tỷ lệ. Đứng hơi dạng chân, hai tay thả tự nhiên và tách nhẹ khỏi thân để đọc rõ manh mối. Mắt oval nhỏ hơi dẹt, nhìn thẳng. Vẻ lầm lì và dè chừng.

## C. Tóc và trang phục

Tóc đen fade cao hai bên, đỉnh ngắn gần phẳng, tai lộ. Bomber xám khói mở khóa, hai tay áo xắn gần khuỷu. Áo thun đen, jean đen và sneaker đen.

## D. Hai manh mối

- **Tay trái của Thiên Bảo:** hình xăm rồng dùng đúng họa tiết, màu mực và khoảng da của sheet Gia Huy đã duyệt. Chuyển nguyên mẫu rồng sang tay trái, giữ chiều họa tiết trên bề mặt cẳng tay, không lật gương hình rồng. Tay phải để trơn. Ở chính diện, hình xăm nằm bên phải người xem.
- **Túi phải của Thiên Bảo:** ví da nâu hình chữ nhật nhô khoảng một phần ba khỏi túi áo khoác thấp ngang hông. Một khóa bấm kim loại nhỏ nằm trên phần ví lộ ra. Ở chính diện, ví nằm bên trái người xem. Đây là vật nhận dạng để dùng lại cho Thiên Ân.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt, tóc | #BC846A, #29252D, #2C292E |
| Bomber xám khói, bo áo | #62636B, #4F5057 |
| Áo thun, jean và sneaker đen | #333137, #38383E, #2C2B30 |
| Ví da, khóa bấm | #88604A, #B9B6AE |
| Hình xăm | Lấy trực tiếp từ NPC_GIA_HUY_Sheet.png |

## F. Phạm vi

Một sheet ba góc toàn thân của cùng một tư thế. Cel-shading phẳng, viền mảnh mềm, mắt oval nhỏ và tay mitten theo REF. Không thêm băng gạc, mũ, kính, vũ khí, chữ, logo hoặc phụ kiện ngoài mô tả.


## Prompt vòng 01 (đã duyệt)

# NPC_THIEN_BAO — PROMPT_01

Vòng 01 · Thiên Bảo, 28–33 tuổi. Bomber xám khói, hình xăm rồng ở tay trái và ví nâu lộ khỏi túi áo khoác bên phải.

## Ảnh đính kèm theo thứ tự

1. `REF(3).png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF(3).png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet(2).png` — tham chiếu cách trình bày sheet.
4. `NPC_QUAN_Sheet(1).png` — tham chiếu cách trình bày sheet.
5. `NPC_GIA_HUY_Sheet.png` — sheet Gia Huy đã duyệt, tham chiếu riêng cho hình xăm rồng.

```text
Draw one original Vietnamese NPC named Thiên Bảo (NPC_THIEN_BAO), a man aged 28–33. Image 1 establishes the game's art direction. Match the standing girl and seated boy in image 2 in simplified adult proportions, tiny mitten hands, small shoes, small solid oval eyes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Use image 5 only to reproduce the approved dragon tattoo artwork. Give Thiên Bảo his own broad, stocky build, high fade haircut, open smoke-grey bomber and visible wallet.

Thiên Bảo is Gia Huy's accomplice. His two readable story clues are a matching dragon tattoo and a brown wallet in his jacket pocket. Give him a reserved, guarded manner through the stance, short neck and slightly flattened eyes.

MANDATORY RULES

R1. Draw the same Thiên Bảo in all three views with one dragon tattoo and one wallet. Left and right always refer to Thiên Bảo's own body.
R2. Use small solid dark ovals with subtly flattened tops for a guarded forward look. Keep two ovals in front, a slightly narrower far eye in three-quarter view and one eye in strict profile. No eyebrows, lashes, pupils, nose, mouth, facial hair or expression lines.
R3. Draw a short black flat-top with a high fade, compact square crown and both ears uncovered where visible. Use two or three clean flat masses with soft boundaries. No scalp texture, sharp shaved line or loose curls.
R4. Put the approved dragon tattoo on HIS LEFT arm only, even though image 5 shows Gia Huy wearing it on the opposite arm. In front view, Thiên Bảo's tattoo is on the viewer's RIGHT. Copy the motif itself without mirroring it. HIS RIGHT forearm is bare. Both hands are empty and hang naturally.
R5. Use uniform flat fills, short broad soft shade shapes and thin outlines slightly darker than local colors. Keep the tattoo flat on the skin, with visible skin gaps and individual ink endings near the wrist. No band or cuff around the ink.
R6. Use one shared standing pose. Feet are set slightly apart, shoulders are broad and relaxed, neck short, arms lowered. Give the right arm a small natural clearance from the jacket pocket so the wallet can read in front and wherever exposed in three-quarter view.
R7. No letters, numbers, logos, weapons, glasses, hats, bandages or extra accessories. The only small hardware is the jacket zipper and the wallet's single snap.
R8. Keep the hands small and mitten-shaped with a soft thumb shape where visible. Roll both jacket sleeves to just above the elbows. Preserve the bare skin between each rolled cuff and hand. The sleeve never shifts between views to reveal more of the tattoo.
R9. AGE AND BUILD. He reads as a stocky adult aged 28–33, approximately the standing girl's height at the same world scale. Broad shoulders, thick chest, short neck, slightly full middle and a planted stance. Retain the reference game's simplified head, hands and footwear.
R10. SYNC. Rotate one character in place. Keep crown, eyes, shoulders, rolled cuffs, tattoo landmarks, pocket height, wallet angle, trouser hems and soles consistent. Align all figures on one ground line.
R11. Respect occlusion. The visible left forearm carries only the portion of the same tattoo exposed at that view. The wallet stays in the right jacket pocket and is hidden in strict left profile if the body occludes it. Never move the wallet onto the near side or turn it independently to reveal it.
R12. Check the same feature mapping through all three views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Build and head | Broad chest, short neck, same compact flat-top and near eye | Same square crown, high fade and one near eye | Broad balanced shoulders, two small oval eyes, level compact crown |
| Left-arm dragon | Tattoo on the near left arm, motifs wrap naturally around the forearm | Same near left tattoo, only the visible surface appears | Tattoo on viewer's RIGHT, same head and exposed skin gaps |
| Right side and wallet | Bare far right forearm where exposed, wallet visible only where its pocket is exposed | Right pocket and wallet hidden wherever occluded | Bare right forearm and wallet in hip pocket on viewer's LEFT |
| Jacket and feet | Open bomber, rolled cuffs, same planted stance | Same raised cuff, hem and sole height | Open bomber, both rolled cuffs and both dark shoes |

CHARACTER CARD

- Face and hair. Warm skin #BC846A, small Ink #29252D eyes and Soft Black #2C292E high fade with a short nearly flat top.
- Clothing. Open smoke-grey #62636B bomber with darker ribbed collar and hem #4F5057, one plain zipper and two low slanted hand pockets. Roll both sleeves to just above the elbows. Use a plain near-black tee #333137, black denim #38383E and small dark sneakers #2C2B30.
- Shared dragon tattoo. Use the front view in image 5 as the master for the motif, with the three-quarter view as support for how it wraps. Transfer the same dragon head and swept horns, the same direction of the snout, curves of the body, cloud shapes, muted red accents and visible warm skin gaps as one consistent design. Keep the same size relative to the forearm and the same placements relative to elbow and wrist, on Thiên Bảo's LEFT arm. Let the tattoo extend under the rolled sleeve. Color the ink from image 5 and preserve the irregular endings just above the wrist. No dark continuous background or straight cuff line.
- Wallet. One compact rectangular brown leather wallet #88604A, tucked inside HIS RIGHT bomber pocket at hip height. Show approximately its top third above the pocket opening. On that exposed piece, show one small muted metal snap #B9B6AE as its identifying detail. Keep the wallet and snap clear in front and naturally foreshortened wherever seen from the side. No duplicate wallet, lettering, chain or logo.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 character sheet on an opaque plain light-grey #E8E8E8 background. Show three full-body figures at the same scale with clear margins and one baseline.

1. Three-quarter facing viewer's LEFT. Show the near left tattoo and the right pocket only to the extent the turn exposes it.
2. Strict LEFT profile facing viewer's LEFT. Show the near left tattoo in true side projection and keep far-side features hidden where appropriate.
3. Front facing the viewer. Make the tattoo clearly readable on the viewer's RIGHT and the upper third of the brown wallet with its snap readable on the viewer's LEFT.

Use even soft light. No scenery, labels, arrows, floor markings, UI or cast shadows. Check that the tattoo matches image 5 without flipping the artwork, appears only on Thiên Bảo's left, and the same single wallet remains in his right jacket pocket.
```
