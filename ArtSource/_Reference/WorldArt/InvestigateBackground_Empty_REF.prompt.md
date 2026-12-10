# InvestigateBackground_Empty_REF: nền investigate trống (đồ họa B), ảnh mốc LỚP NỀN

- **Trạng thái:** user duyệt 2026-12-05 làm **reference cho phần Investigate Background** (DL-544): đúng art style nền đã chốt (`InvestigateBackground_REF.png`), khung **Zoom 2**, **không nhân vật**. Chỉ là mẫu **cách vẽ** lớp nền; nội dung (chỗ Báo đứng) không áp cho nhân vật khác.
- **Ảnh:** `InvestigateBackground_Empty_REF.png` (ChatGPT, 951×1653 ≈ 4:7, chưa hậu kỳ). Bối cảnh: chỗ Báo đứng ở lối đi (tường cửa sổ, ghế băng đỏ + tựa kem, thanh vịn + 2 tay nắm, sàn).
- **Cách tạo (đã chứng minh):** ảnh ghép Báo + nền (prompt v4, `InvestigateBackground_REF.prompt.md`) → cắt khung Zoom 2 cho Báo vào giữa (`x = 0…884` của ảnh 1024×1536) → **sửa ảnh**: xóa Báo, vẽ bù nền (prompt dưới).
- **Quy tắc:** `.claude/skills/fe-world-art/INVESTIGATE_BACKGROUND_STYLE.md`.

## Ảnh đã đính kèm
1. Ảnh ghép đã cắt khung Zoom 2 (`fe-experiment\work\investigate_style\bg_levels\ZOOM2_v4_centered.png`, ngoài repo; = `InvestigateBackground_REF.png` cắt `x = 0…884`).

## Prompt (nguyên văn)
```text
Attached image 1 is a finished, APPROVED illustration of a train carriage interior with one man (Bao) standing in it, drawn in an ink graphic-novel style. This is an EDIT task, not a new drawing: REMOVE the man completely and fill in the carriage behind him, so the result is the SAME carriage, EMPTY.

MANDATORY RULES (follow them literally; do NOT guess, do NOT improvise, do NOT add anything that is not written in this prompt):
R1. REMOVE THE MAN ENTIRELY: no person, no body part, no hand on the strap handle, no shoes, no shadow of him on the floor or the bench, no outline, ghost or silhouette where he stood.
R2. KEEP EVERYTHING ELSE IDENTICAL: every part of the carriage that is visible in image 1 stays exactly where it is, with the same shapes, colors, ink lines, hatching and light: the side wall with its painted panels and screws, the rounded windows with their rubber gaskets and the soft daytime city view, the red bench and the cream headrests, the ceiling rail with its clamps and the triangle strap handles, the floor. Same picture size and framing as image 1. Do not re-draw, re-light, re-color, sharpen, smooth or move anything that is already visible.
R3. FILL IN WHAT WAS BEHIND HIM, continuing the existing parts with the same perspective: the window behind his head and chest continues (its frame, gasket, sky and low city shapes); the wall panels continue; the red bench backrest and seat cushion continue at the same height with their piped seams, and the cream headrest that was partly hidden by his legs is completed as a whole stitched pad like the others; the metal base under the bench and the floor continue. The strap handle that he was holding now hangs straight down and still from its strap, like the other handle.
R4. SAME STYLE FOR EVERY FILLED AREA: exactly the style of image 1: deep indigo #1E2250 ink outlines (not black) with the same line weight, the same hatching and cross-hatching, the same softened palette (soft indigo-violet painted walls, warm muted red bench, cream headrests, blue sky with white clouds, soft golden window light), the same subtle paper grain and the same level of construction detail. The filled areas must be impossible to tell apart from the original parts.
R5. NOTHING NEW: no other people, no bags or objects on the bench or the floor, no doors, no extra poles, no text, letters, numbers, logos, signs, maps, posters or icons anywhere.
R6. NO EFFECTS: no blur, no depth-of-field, no glow, no vignette, no color filter, no lens flare, no light rays.

Before you finish, check: (a) there is no trace of the man anywhere (body, hand, shadow, outline); (b) all original parts of the carriage are unchanged; (c) the filled areas continue the window, wall, bench, headrest and floor correctly, with the same perspective, and the freed strap handle hangs straight down; (d) the whole picture has one consistent ink style and palette, with no visible seams; (e) no new objects, no text, no effects.
```
