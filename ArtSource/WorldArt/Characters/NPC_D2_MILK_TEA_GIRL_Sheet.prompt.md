# NPC_D2_MILK_TEA_GIRL_Sheet: bảng thiết kế Hoa Mai (NPC_D2_MILK_TEA_GIRL)

- **Trạng thái:** user duyệt 2026-12-09 (vòng 01, nháp `GPT_01.png` ở `fe-experiment\work\char_hoamai\`). Thiết kế PROPOSED do Claude đề xuất từ thoại (DL-517/518), user duyệt qua ảnh.
- **Thiết kế:** nữ 19–21, nhỏ nhắn, co vai cúi đầu; hai bím tết thấp buộc thun vàng; hoodie tím oải hương; chân váy xếp ly kem; sneaker trắng; hai tay ôm ly trà sữa nắp kín, ống hút còn vỏ giấy.
- **Chiều cao trong game (PROPOSED):** 2.76 u (thấp hơn cô gái REF ~1/5 đầu).

## INPUT.md

# INPUT — Hoa Mai (NPC_D2_MILK_TEA_GIRL)

Trạng thái: PROPOSED (Claude đề xuất 2026-12-09; user duyệt làm prompt luôn, chưa duyệt từng chi tiết).

## A. Nhân vật

Hoa Mai, nữ khoảng 19–21 tuổi, sinh viên năm nhất, xuất hiện ở Ngày 2. Khang (giả nhân viên ga) bắt phạt cô vì mang một ly trà sữa **chưa mở nắp** lên tàu (DL-517/518). Cô khóc mãi không nói được gì; nếu người chơi vạch trần Khang thì cô cảm ơn, vui lại.

## B. Vóc dáng và tư thế

Nhỏ nhắn, thấp hơn cô gái REF khoảng một phần năm chiều cao đầu. Vai nhô lên và co lại, đầu cúi, như đang nức nở và sợ. Hai tay ôm ly trà sữa sát trước ngực. Hai chân khép, mũi giày hơi chụm vào nhau.

## C. Tóc, mặt và trang phục

- Tóc nâu đen, **hai bím tết thấp** buông trước vai, buộc bằng hai dây thun **vàng hoa mai** nhỏ. Mái thưa ngắn. Khác Đào (bob hồng), Bé Bi (hai búi), Chị Xuân (đuôi ngựa), Quỳnh Anh (đuôi gà vàng).
- Mắt oval nhỏ, hơi cụp, buồn. Không vẽ nước mắt (vẻ khóc thể hiện bằng dáng; PROPOSED, có thể thêm sau).
- Áo hoodie rộng **màu tím oải hương** nhạt, mũ hoodie nằm sau gáy, không dây rút, không chữ. Chân váy xếp ly **kem** dài quá gối. Giày sneaker trắng, tất trắng ngắn.

## D. Đạo cụ

Một ly trà sữa nhựa trong, **nắp vòm đóng kín**, ống hút **còn trong vỏ giấy** gài bên cạnh ly (chưa chọc). Trà sữa màu nâu kem, vài hạt trân châu đen ở đáy. Không nhãn, không chữ, không logo.

## E. Bảng màu

| Hạng mục | Màu |
| --- | --- |
| Da, mắt | #E4AC8F, #28252D |
| Tóc, dây thun | #3A2E2C, #F0C24B |
| Hoodie tím oải hương | #B7A6D1 |
| Chân váy kem | #E9DFCC |
| Giày trắng, đế | #F2EEE8, #CFC6BA |
| Ly trong, trà sữa, trân châu | #DDE6E6, #C9A27E, #2F2A2B |
| Vỏ giấy ống hút | #F1E6D2 |

## F. Phạm vi

Sheet ngang 3:2, ba góc toàn thân cùng một tư thế: ¾ hướng trái, nghiêng trái, chính diện. Không túi, kính, trang sức, chữ, logo.


## PROMPT_01.md

# NPC_D2_MILK_TEA_GIRL — PROMPT_01

Vòng 01 · Hoa Mai, 19–21 tuổi, ôm ly trà sữa chưa mở nắp, đang khóc vì bị phạt oan. Hai bím tết thấp, hoodie tím oải hương, chân váy kem.

## Ảnh đính kèm theo thứ tự

1. `REF.png` — cảnh tàu và định hướng mỹ thuật.
2. `Character_REF.png` — chuẩn nét vẽ, tỷ lệ và thang đo.
3. `NPC_BAO_Sheet.png` — tham chiếu cách trình bày sheet.
4. `NPC_PINK_HAIR_GIRL_Sheet.png` — tham chiếu cách trình bày sheet; Hoa Mai phải khác cô gái này.

```text
Draw one original Vietnamese NPC named Hoa Mai (NPC_D2_MILK_TEA_GIRL), a first-year university student aged 19–21. Image 1 establishes the game's art direction; use it only for style and ignore its lighting. Match the standing girl and seated boy in image 2 in simplified adult proportions, tiny mitten hands, small shoes, small solid oval eyes, thin soft local-color contours and flat soft cel-shading. Images 3 and 4 show the approved turnaround presentation. Hoa Mai must look clearly different from the pink-haired girl in image 4: different hair, colors and silhouette.

This sheet depicts the moment she is being wrongly fined for carrying an unopened milk tea onto the train. She is upset and close to tears, small and timid. Communicate this through a lowered head, raised hunched shoulders and both hands hugging the cup close to her chest.

MANDATORY RULES

R1. Draw only Hoa Mai, the garments below and one milk tea cup. Keep the same anatomical sides, pose, scale and colors across all views.
R2. Use small solid dark oval eyes, slightly drooping at their outer ends, both on one level in front view. Narrow the far eye a little in three-quarter view and keep one near eye in strict profile. No eyebrows, lashes, eye whites, pupils, nose, mouth, tears, blush or expression marks.
R3. Hair: dark brown hair parted in the middle with a short, thin, wispy fringe. Two LOW braids, one from behind each ear, both hanging forward over the front of her shoulders and ending at upper chest height. Each braid is drawn as simple stacked rounded segments and is tied near its end with one small apricot-yellow hair tie. Keep the hair close to the head. No bangs covering the eyes, no buns, no ponytail, no bob.
R4. BOTH hands hold the cup together at the centre of her chest: her mitten hands wrap around the lower half of the cup from both sides, the cup upright, lid on top, touching her hoodie. Elbows close to her body. Both hands stay visible in three-quarter and front views.
R5. The cup is UNOPENED: a clear plastic cup with a closed, rounded dome lid. The straw is NOT inserted: it is still in its paper wrapper and rests diagonally against the outside of the cup, held under her right thumb. Milk tea fill is light caramel brown with a few small black tapioca pearls at the bottom. No label, text, logo, sticker or seal print.
R6. Use even flat fills and thin soft contours slightly darker than the local fill. Only a few broad shading shapes. No textures, gradients, specular highlights or detailed folds.
R7. One linked standing pose in all views: feet close together with toes turned slightly inward, knees together, shoulders raised and drawn in, head tilted down toward the cup.
R8. No bag, backpack, glasses, jewelry, hat, hood worn on the head, drawstrings, lettering or logos.
R9. AGE AND BUILD. A petite young woman, about one fifth of a reference head SHORTER than the standing girl in image 2 at shared world scale. Slim, narrow shoulders, the game's compact adult anatomy (not a child).
R10. SYNC. Rotate one figure as a whole. Keep crown, eyes, braid ends, hair ties, cup height, hoodie hem, skirt hem, sock tops and soles coordinated across all three views. Align soles on one baseline.
R11. Respect occlusion. In strict left profile the cup is seen from the side in front of her chest, the far braid is hidden behind her head and shoulder, and the far hand is hidden behind the cup.
R12. Check this feature mapping across all views.

| Feature | Three-quarter left | Strict left profile | Front |
| --- | --- | --- | --- |
| Face and hair | Two small drooping eyes, near braid in front of the near shoulder, far braid partly visible | One eye, one braid over the near shoulder, low tie | Both eyes, middle part, both braids hanging in front of both shoulders, two yellow ties |
| Pose | Head down, shoulders hunched, knees together | Head tilted down toward the cup, back slightly curved | Same hunched symmetric pose, toes slightly inward |
| Cup | Held at chest by both hands, dome lid and wrapped straw visible | Cup in profile at chest, near hand around it | Cup centred on chest, wrapped straw diagonal on the viewer's LEFT side of the cup |
| Clothes and shoes | Loose lavender hoodie, hood lying flat behind the neck, cream pleated skirt below the knee | Same hood shape behind the neck, same hems | Same garments, both shoes forward |

CHARACTER CARD (keep this design exactly the same in every image)

- Face and hair. Warm light skin #E4AC8F, Ink #28252D eyes. Dark brown hair #3A2E2C, two low braids with apricot-yellow ties #F0C24B.
- Hoodie. Loose, oversized pale lavender #B7A6D1 hoodie, long sleeves reaching her wrists, ribbed cuffs and hem in the same color, hood lying flat behind the neck. No pocket print, no drawstrings, no text.
- Skirt and shoes. Cream #E9DFCC pleated skirt ending just below the knee, a few simple vertical pleat lines. Short white socks. Small white sneakers #F2EEE8 with a light warm grey sole edge #CFC6BA.
- Prop. One clear plastic cup #DDE6E6 with closed dome lid, caramel milk tea #C9A27E, a few black pearls #2F2A2B, unopened straw in a cream paper wrapper #F1E6D2.

TASK AND VIEW VISIBILITY

Output one horizontal 3:2 character sheet on an opaque flat light-grey #E8E8E8 background. Show three full-body views in this order, with equal scale, clear spacing and one baseline.

1. Three-quarter facing viewer's LEFT.
2. Strict LEFT profile facing viewer's LEFT.
3. Front facing the viewer.

Use even soft light. No scenery, labels, arrows, UI, floor marks or cast shadows. Before finishing, verify: two low braids with yellow ties, lavender hoodie, cream pleated skirt, both hands on one sealed cup with the straw still wrapped, the same timid hunched pose, and the same height in all three views.
```
