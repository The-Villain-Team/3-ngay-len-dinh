# PLAYER_Sheet: bảng thiết kế nhân vật chính (người chơi)

- **Trạng thái:** user duyệt bảng thiết kế ngày 2026-12-05 (`GPT_01.png`, vòng 01). Dùng làm ảnh tham chiếu cho nhân vật chính. Chưa làm sprite từng dáng. PROPOSED (mã màu, kiểu kính, balo do Claude đề xuất, user duyệt qua ảnh). Tên riêng của nhân vật chính chưa chốt.
- **Ảnh gốc:** `PLAYER_Sheet.png` (bản `GPT_01.png` tải về từ ChatGPT, chưa hậu kỳ; nháp `PLAYER_INPUT.md`, `PLAYER_PROMPT_01..02.md` ở `fe-experiment\work\char_main\`). Chưa có ID NPC (nhân vật người chơi), nên đặt tên file `PLAYER_`.
- **Thiết kế duyệt:** nam ~20–21, sinh viên năm ba CNTT, dáng vừa; tóc đen ngắn hơi rối với một lọn dựng trên đỉnh và một lọn lệch trước trán; kính chữ nhật bo góc gọng mảnh màu than; áo khoác xanh chàm mở phía trước, áo thun kem, quần xám ống thẳng, giày vải thấp trắng ngà; balo nhỏ xám than hai quai. Ba góc: ¾ hướng trái, nghiêng trái, chính diện; kèm dải 3 đầu nhỏ phía dưới.
- **Lưu ý:** (1) `PLAYER_PROMPT_02.md` (khôi phục nét lằn ngón cái trên bàn tay) là prompt sửa; ảnh duyệt là `GPT_01` nên **chưa có nét lằn ngón cái**, vòng 02 không được dùng hoặc chưa xác nhận. (2) Dải 3 đầu phía dưới trông gần như cùng một biểu cảm (chỉ khác góc nhìn), chưa thể hiện rõ ba biểu cảm quan sát, ngạc nhiên, bối rối như INPUT; cần vẽ riêng bảng biểu cảm khi làm sprite.

## Đầu vào user (INPUT)
# INPUT — Nhân vật chính

## A. Vai trò

Nam, khoảng 20–21 tuổi, sinh viên năm ba CNTT. Ngoại hình học thức, biểu cảm linh hoạt. Đây là nhân vật người chơi; tên riêng chưa chốt.

## B. Tỷ lệ và tư thế

Giữ tỷ lệ người trưởng thành đầu tuổi 20 và thang đo của nhân vật đứng trong Character_REF. Dáng vừa, vai thả lỏng, hai tay buông tự nhiên, mắt hướng theo đầu.

## C. Tóc, kính và biểu cảm

Tóc đen ngắn hơi rối, một lọn lệch nhẹ trên trán. Kính chữ nhật bo góc, gọng mảnh màu than, tròng trong. Mắt oval tối nhỏ, không mũi hoặc miệng. Biểu cảm quan sát, ngạc nhiên và bối rối thể hiện bằng độ mở mắt, hướng nhìn và góc nghiêng đầu.

## D. Trang phục và phụ kiện

Áo khoác nhẹ xanh chàm trầm mở phía trước, áo thun trơn màu kem, quần xám ống thẳng, giày vải thấp màu trắng ngà. Balo nhỏ xám than đeo bằng hai quai.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Tóc, kính và mắt | #2D282C, #37363E, #28252D |
| Da | #E8AD91 |
| Áo khoác chàm, áo thun kem | #455773, #EFE5D4 |
| Quần xám, giày trắng ngà | #777982, #EAE4DC |
| Balo xám than | #454651 |

## F. Phạm vi

Sheet ngang gồm ba góc toàn thân với cùng tư thế trung tính. Thứ tự ¾ hướng trái, nghiêng trái và chính diện. Dải tham khảo nhỏ phía dưới gồm ba biểu cảm để đối chiếu diễn xuất.


## Prompt vòng 01 (đã duyệt)

# PLAYER — PROMPT_01

Vòng 01 · Nhân vật chính, nam sinh viên năm ba CNTT, tóc đen ngắn, kính mảnh, áo khoác chàm và balo nhỏ.

## Ảnh đính kèm theo thứ tự

1. `REF.png` — định hướng mỹ thuật tổng thể của game.
2. `Character_REF.png` — chuẩn tỷ lệ, thang đo và nét vẽ. Dùng cô gái đứng để đối chiếu chiều cao và dùng cả hai nhân vật để đối chiếu cách giản lược hình khối.
3. Sheet Báo đã duyệt — tham chiếu bố cục ba góc.
4. Sheet Quân đã duyệt — tham chiếu bố cục ba góc.

## Prompt

```text
Draw one original playable character for the game: a 20–21-year-old Vietnamese man in his third year of university, studying information technology. He has a quiet, attentive look, slightly tousled short black hair, slim rounded-rectangular glasses, an open muted indigo jacket and a small backpack. Use image 1 for the game's art direction, image 2 for character scale, proportions and rendering, and images 3 and 4 for turnaround presentation. Draw only this character.

MANDATORY RULES

R1. Use the standing adult in image 2 as the standing-height reference at the same scale. Match the head-to-body ratio, leg length, slim arm thickness, tiny mitten hands and small shoes. Give him a young adult build with relaxed shoulders.
R2. Use two small solid dark oval eyes in front, a narrower far eye at three-quarter, and one eye in strict profile. Keep the face simplified, with no nose or mouth.
R3. Give him short black hair close to the sides and a soft, slightly untidy sweep over the forehead. Use a few broad hair masses and one small off-center tuft. Keep the hairline and any asymmetry consistent as he turns.
R4. Use thin matte charcoal frames with softly rounded rectangular lenses. Keep the lenses clear and the eyes visible. Show the bridge and both lenses in front, the near temple arm in profile, and natural foreshortening in three-quarter.
R5. Use thin, soft local-color contours and flat, soft cel shading. Keep jacket folds, seam details and fabric texture minimal. Match the visual simplicity of image 2.
R6. Use one neutral standing pose in the three full-body panels. Feet planted, shoulders relaxed, arms resting at his sides and head upright. Keep the hands and feet small and simple.
R7. Use a light muted indigo jacket, open over a plain cream crew-neck shirt, straight grey trousers and low off-white canvas shoes. Keep all shapes and colors consistent.
R8. Put one compact charcoal backpack high on his back, with both narrow padded straps over his shoulders. In front show the two straps. In profile show the slim pack body behind his torso. Keep straps, pack and jacket naturally layered.
R9. Make him read as an early-twenties university student through age, posture, glasses and everyday clothing. Keep the cheek, jaw and neck shapes simplified.
R10. SYNC. Rotate the same character in the same pose on a shared ground line. Align crown, eyes, shoulders, jacket hem, wrists, knees and soles at the same scale.
R11. Preserve natural occlusion. In the left-facing profile show one eye, one lens, the near arm and the backpack behind him. Show the far limbs and accessories only where the geometry exposes them.
R12. Cross-check the three full-body panels: the short hair silhouette and part stay consistent, the glasses retain the same frame, the jacket stays open, the backpack has two straps at matching heights, and the palette and outline thickness match in all views.

CHARACTER CARD

- Hair #2D282C, skin #E8AD91, eyes #28252D, thin glasses #37363E.
- Muted indigo jacket #455773, open over a plain cream tee #EFE5D4.
- Straight grey trousers #777982 and small off-white canvas shoes #EAE4DC.
- One compact charcoal backpack #454651, carried on both shoulders.

TASK AND VIEW VISIBILITY

Create one horizontal 3:2 character sheet on opaque flat light grey #E8E8E8. Keep the three full-body views prominent, with clear margins and an aligned baseline. From left to right show three-quarter facing viewer's left, strict profile facing viewer's left and straight front. Give all three the same neutral expression and standing pose.

Use a compact strip below the turnaround for three small head-only expression studies. Keep the same face, glasses and hair. Show attentive observation with slightly lowered, directed eyes; surprise with slightly wider ovals; and uncertainty with a subtle head tilt and sidelong eyes. Express the difference through eye shape, gaze and head angle while keeping the same simplified face. Keep the studies evenly spaced and visually secondary to the full-body views.

Use even soft lighting and a plain background. Omit text, logos, props, scenery and cast shadows. Before finishing, check that every view shows the same young adult and that the expression studies preserve his glasses, hairstyle and face proportions.
```


## Prompt vòng 02 (soạn để sửa nét lằn ngón cái; chưa dùng cho bản duyệt)

# PLAYER — PROMPT_02

Vòng 02 · Khôi phục nét lằn ngón cái trên các bàn tay nhìn thấy.

## Ảnh đính kèm

`image(20261205-035148).png` — sheet nhân vật chính vòng 01, ảnh duy nhất cần chỉnh.

## Prompt

```text
Edit the attached playable-character sheet in place. Make exactly one localized correction: restore the small thumb-to-palm crease inside each visible hand in the three full-body views.

Keep each hand's existing small mitten silhouette, position, scale and skin color. Add one short, gently curved line inside the hand at the base of the thumb, following the anatomy and angle of the relaxed hand. Use a thin, soft warm-brown stroke slightly darker than the skin and lighter than the outer hand outline. Keep the crease inside the hand silhouette and short enough to read as a thumb crease at the original sheet scale. Add no separate fingers, nails, knuckle lines or extra palm creases.

In the leftmost three-quarter and rightmost front views, add the crease to both visible hands. In the middle profile, add it only to the one visible hand. Place the crease according to the visible thumb in each view, mirroring the anatomical placement between the left and right hands in front view.

Limit the edit to those five small interior lines. Keep the hand outlines, wrists, sleeves, clothes, backpack, hair, glasses, poses, all three expression studies, background and layout unchanged. Return the full sheet at the original 1536 × 1024 dimensions.
```
