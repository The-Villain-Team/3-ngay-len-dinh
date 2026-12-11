# 3 Ngày lên đỉnh — Art Direction (bản hiện tại)

> Viết 2026-12-10 theo **những gì đang có trong game** (scene `Scenes/Test/BaoEvent_Test.unity`) và các quyết định đã ghi trong
> `DECISION_LOG.md`. Đây là bản tổng hợp để team nhìn một chỗ; chi tiết kỹ thuật nằm ở các file nguồn ghi cuối mỗi mục.
> Quan hệ với tài liệu khác: `ARTGUIDE.md` = định hướng gốc (mood, màu, nguyên tắc), vẫn đúng ở tinh thần; **ảnh `REF.png` thắng chữ
> ARTGUIDE** ở những gì nhìn thấy được (DL-540). Nhãn trạng thái theo quy ước dự án: CONFIRMED · PROVISIONAL · PROPOSED · TBD.

## Mục lục
1. [Tinh thần chung](#1-tinh-thần-chung) · 2. [Hai lớp hình ảnh: A và B](#2-hai-lớp-hình-ảnh-a-và-b) · 3. [Nhân vật](#3-nhân-vật-graphic-a) ·
4. [Toa tàu và bối cảnh](#4-toa-tàu-và-bối-cảnh) · 5. [Ánh sáng và hiệu ứng](#5-ánh-sáng-và-hiệu-ứng) · 6. [Chuyển động](#6-chuyển-động) ·
7. [UI](#7-ui) · 8. [Linh vật Hệ thống](#8-linh-vật-hệ-thống-lốp-trưởng) · 9. [Màn Điều tra (graphic B)](#9-màn-điều-tra-graphic-b) ·
10. [Bảng màu](#10-bảng-màu) · 11. [Nên / Không nên](#11-nên--không-nên) · 12. [Cách sản xuất](#12-cách-sản-xuất) · 13. [Còn mở](#13-còn-mở)

---

## 1. Tinh thần chung

**Một câu:** một chuyến tàu metro Sài Gòn buổi sáng, vẽ 2D nhìn ngang, **mềm, ấm, đời thường và dễ thương nhưng không trẻ con**:
nắng vàng chéo qua cửa sổ, bóng xanh tím, người đi tàu đơn giản mà mỗi người một vẻ.

- **Ảnh chuẩn:** `ArtSource/_Reference/REF.png` (toa tàu, cô gái đứng, cậu ngồi bấm điện thoại, chip UI bo tròn). Mọi asset mới so với REF trước tiên.
- **Từ khoá:** soft cel-shading · side-view 2D · nắng ấm + bóng xanh tím · màu tươi nhưng dịu · hình khối tròn gọn · nền có không khí.
- **Thứ bậc nhìn:** nhân vật và vật tương tác phải đọc rõ nhất; nền giàu chi tiết nhưng không giành mắt; UI hoà vào thế giới, không lạc tông.
- **Câu chuẩn (ARTGUIDE §10, vẫn dùng):** *"Simple shapes, warm atmosphere, natural colors, and expressive characters."*

## 2. Hai lớp hình ảnh: A và B

| | **Graphic A** — thế giới trong game | **Graphic B** — màn Điều tra |
|---|---|---|
| Dùng ở | Toa tàu, nhân vật đi/đứng/ngồi, UI | Màn tổng quan + ảnh cận chi tiết khi điều tra một người |
| Phong cách | Soft cel-shading theo REF, rất đơn giản | Ink graphic novel bán thực (viền mực indigo, gạch bóng, ~7 đầu, mặt đầy đủ) |
| Trạng thái | CONFIRMED (DL-540) | CONFIRMED hướng (DL-543/544); phần Spot còn mở |

Chuyển A → B giữ **cùng một người**: không mất, không đổi món đồ, tóc, vóc dáng, màu nào (DL-543).

## 3. Nhân vật (graphic A)

**Khuôn người theo REF** (DL-540, `CHARACTER_STYLE.md` §1.1–1.2):
- Cả người ≈ **3.5–4 đầu**; không chibi hơn REF, không cao và thực hơn REF.
- **Mặt:** hai mắt bầu dục dọc nhỏ, đặc, màu tối, không tròng trắng; **không mũi, không miệng, không lông mày**. Cảm xúc nằm ở hướng nhìn, dáng
  người, cỡ mắt (ví dụ giật mình = mắt to hơn + nhún vai; dấu "!" do Unity làm, không vẽ).
- **Tay:** khối "găng" nhỏ, không vẽ ngón; **một lằn tay rất mờ** màu da đậm hơn (không phải màu viền), bỏ khi tư thế che. Đồng hồ / vòng đeo
  đúng **ở cổ tay**.
- **Viền:** mảnh, mềm, đậm hơn màu tại chỗ một chút; không viền đen dày. Mảng màu phẳng là chính, ít nếp vải, không đường cơ/khớp.
- **Tóc:** mảng lớn bo tròn, vài rãnh tách lọn; tóc ngắn ôm đầu.
- **Không vẽ ánh sáng vào sprite:** không rim light, không bóng đổ, không bóng dưới chân (ánh sáng do Unity, §5).

**Mỗi người một vẻ** (user 2026-12-03): vóc dáng, chiều cao, tóc, "vibe" riêng; tuổi phải đọc ra được (trẻ em, người lớn, người già khác nhau
rõ). Nhân vật chính không phải khuôn mặc định. **Khách nền (crowd) vẽ cùng độ chi tiết, cùng nét với NPC chính**, không "đơn giản hơn" (2026-12-10).

**Cỡ trong game** (DL-548, BASELINE FOR TESTING): người lớn chuẩn (cô gái REF) = **2.9 u**; mỗi nhân vật theo tỉ lệ bảng thiết kế đã duyệt
(ví dụ Nhân vật chính 2.96, Khánh 3.14, Bé Bi 1.45). Nhân vật ngồi phải **chạm đệm ghế**, không lơ lửng, không lún (DL-552).

**Góc nhìn:** sprite 3/4 như cô gái REF (PROVISIONAL, DL-541); camera nhìn ngang toa.

**Dáng có trong game:** đứng, ngồi (mọi NPC + 12 khách nền), đi (Nhân vật chính, 12 khung). Cảnh mở đầu có thêm dáng diễn: Nhân vật chính
giật mình / nhìn trái / nhìn phải; Nhi lướt điện thoại; chị Thư gõ laptop; ông Tư đọc báo khổ lớn (DL-562).

## 4. Toa tàu và bối cảnh

- **Vẽ như tranh, ngang REF** (DL-547): đổ bóng mềm, có chiều sâu và chất liệu; ChatGPT vẽ, Claude cắt và lắp. Không dùng mảng phẳng do script vẽ.
- **Dựng theo lớp** (DL-545): tường, khung cửa sổ (lỗ trong suốt), cửa (hai cánh riêng), trụ, ghế, trần, sàn, đồ trang trí là sprite riêng để sửa
  từng phần. Thứ tự: Train → Seat → Background (cảnh ngoài cửa sổ) → Foreground (cây lá tối ở mép gần camera).
- **Toa v2** (DL-553): mảng tường 1.5 u hai bên mỗi cửa để treo bình chữa cháy, bảng **NỘI QUY**, sơ đồ tuyến.
- **Màu bối cảnh:** tường indigo tím, ghế đỏ ấm, tựa đầu kem, trời xanh, nắng vàng.
- **Độ nét:** vẽ đủ cho **1440p** (≥ 236 px/u); camera ortho 3.45 (nhìn cao 6.9 u), màn rộng hơn 16:9 thấy thêm hai bên (DL-546, DL-548).
- **Chiều sâu nhân vật** (DL-554): ngồi vẽ sau đứng; người đi ngang qua người khác hạ thấp 0.3 u và vẽ đè lên, không trượt xuyên nhau phẳng lì.

## 5. Ánh sáng và hiệu ứng

**Ánh sáng làm trong Unity (URP 2D), không vẽ vào ảnh** (DL-549, PROVISIONAL):
- Một hướng nắng: **trên phải → dưới trái**; mảng nắng chéo (Sprite Light + cookie), ánh trần, ambient theo lớp, Volume `PP_Day1`.
- Bóng chỉ ở chỗ nắng chiếu tới; người không đổ bóng lên nhau; bóng tiếp xúc hình elip dưới chân.
- **"Tự nhiên nhưng không khó chịu":** chuyển động ánh sáng nhỏ, chậm, mượt; mảng nắng chập chờn nhẹ (~12 %) khi tàu chạy, đứng yên ở ga.
- Hiệu ứng nhỏ: **ánh màn hình** điện thoại / laptop hắt lên mặt (sáng dịu lên xuống, không nhấp nháy; DL-562); viền hover kem theo dáng
  sprite, "thở" nhẹ (DL-556); tàu rung nhẹ + giật mỗi 6–12 s khi chạy (DL-560).

## 6. Chuyển động

- **Đi bộ:** vẽ tay từng khung (frame-by-frame) bằng ChatGPT, **12 khung / 12 fps**, cảm giác 2D cổ điển; bước đi bình thản, thẳng người (DL-550).
  Rig cắt ghép và khung hướng dẫn của Claude đã bị loại.
- **Đứng ↔ ngồi:** đổi sprite tức thì (DL-551). **Dáng diễn / vòng lặp nhỏ:** vài khung đổi theo nhịp ngẫu nhiên (lướt điện thoại 0.7–1.8 s,
  gõ phím 0.18–0.55 s, đọc báo 1.2–2.6 s), giữ nguyên thân, chỉ đổi phần cử động (DL-562).
- **UI:** hiện mờ dần 0.1–0.2 s, lựa chọn hiện lần lượt, mũi tên nhấp nhô (DL-556); panel bật ra mềm có quá đà nhỏ, không chớp nhiễu (DL-564).

## 7. UI

**UI skin v1** (DL-555/556/564), Claude tự vẽ kit theo REF:
- **Hình:** panel và chip **bo tròn mềm**, nền navy gradient + viền sáng mảnh bên trong, bóng đổ mềm nằm sẵn trong sprite (9-slice).
- **Màu:** nền navy · chữ kem · **điểm nhấn hổ phách** (tên người nói, nút đồng ý, "+Công đức", tiêu đề Hệ thống) · suy nghĩ màu tím.
- **Chữ:** **Nunito** (SemiBold thường, ExtraBold đậm, MediumItalic nghiêng), có đủ tiếng Việt.
- **Thành phần:** hộp thoại (chip tên hổ phách, cột lựa chọn bên phải, hover kem), bong bóng suy nghĩ, hộp xác nhận (Thôi trái / Đồng ý phải
  hổ phách), toast, HUD góc (chip "GA n / 9", chip Công đức có hoa sen), gợi ý hover ("Nói chuyện" / "Xem" / "Ngồi xuống" + icon chuột trái),
  Focus View, màn "Ngày N" (`#1B1F48`).
- **Khung Hệ thống Tích Đức** (DL-564): panel navy, chip tiêu đề hổ phách có hoa sen, thanh kích hoạt viên viền kem + phần tô hổ phách,
  dòng kết quả hổ phách, gợi ý chuột; nền tối navy; "Ting!" màu hổ phách.
- **Quy tắc bố cục:** UI không che nhân vật đang nói / được hỏi; không đặt chữ ở dải đáy khi bong bóng suy nghĩ có thể hiện (~300 px).

## 8. Linh vật Hệ thống "Lốp Trưởng"

Lốp xe xám than, 12 gai khối bo góc, mâm bạc làm mặt (mắt chấm đặc + một gạch miệng nhếch, vì linh vật cần biểu cảm hơn người thường), hai
cánh bầu dục trắng kem; tính cách lanh lợi, hơi "sếp nhỏ", thân thiện. Không tay chân, không chữ, không logo (DL-563).
Chuyển động: hiện "bụp" (phóng quá đà rồi thu về + vòng sáng và hạt lấp lánh hổ phách), bay hình số 8 nằm trên đầu nhân vật chính, vỗ cánh,
nghiêng theo hướng bay; lên giữa phía trên khung Hệ thống và to hơn chút khi khung mở; biến mất phồng–xoay–thu nhỏ kèm vòng sáng.

## 9. Màn Điều tra (graphic B)

- Nhân vật vẽ lại ở B, **cùng một người** với A; màn tổng quan giữ lại chi tiết nhỏ nhất cho ảnh cận để điều tra luôn "thấy thêm" (DL-543).
- **Nền B = đúng chỗ người đó đang ở lúc bị điều tra** (mỗi người một nền), chi tiết ngang nhân vật, **giữ bảng màu A** nhưng dịu hơn ~25 %
  để nhân vật nổi; đậm / sáng / rực nhất chỉ ở nhân vật; không vùng sáng sau đầu (DL-544). Khung: nhân vật giữa, gần hết chiều cao, tỉ lệ ≈ 4:7.
- Ảnh chuẩn: `ArtSource/_Reference/WorldArt/InvestigateCharacter_REF.png`, `InvestigateBackground_REF.png` (+ `.prompt.md`).

## 10. Bảng màu

| Nhóm | Màu | Dùng cho |
|---|---|---|
| Tối, bóng | Deep Indigo `#2D346C`, Night Blue `#343C74`, Soft Purple `#6C5C94` | Bóng, khung, tường trên, chữ trên nền sáng |
| Bối cảnh | Sky Blue `#548CDC`, Soft Blue `#A9C3E8`, Burgundy `#9C3C5C` (ghế) | Trời, vật liệu sáng, ghế tàu |
| Ấm | Warm Cream `#F8E2D2`, Peach Skin `#F5C0B1`, Warm Amber `#F4BE8A`, Soft Rose `#D77A91` | Nắng, da, điểm nhấn phụ |
| UI | Panel `#3B4381 → #2B3166`, chữ `#FFF1E6`, nhấn `#F8CD9E → #EFAE76`, suy nghĩ `#7A6AA3 → #5F5088`, dim `#1B1F48` | Mọi thành phần UI |

Quy tắc: không đen tuyền cho bóng (dùng indigo / tím); màu nền vừa phải, màu nhân vật đủ nổi; không neon cho vật thường (ARTGUIDE §2.2).
Mỗi nhân vật có màu da / mắt / tóc riêng, không dùng màu "chuẩn" chung (`CHARACTER_STYLE.md` §1.4).

## 11. Nên / Không nên

**Nên:** so với REF trước tiên · bóng xanh tím + nắng vàng · silhouette riêng cho mỗi người · kiểm tra ở đúng cỡ trong game, trong Play Mode ·
dựng theo lớp để sửa từng phần · ánh sáng trong Unity · UI dùng lại kit v1.

**Không nên:** nhân vật chibi hoặc thực quá · viền đen dày · mũi, miệng, lông mày, ngón tay ở nhân vật A · ánh sáng vẽ sẵn trong sprite ·
khách nền vẽ đơn giản hơn NPC chính · nhân vật ngồi lơ lửng / lún ghế · UI màu lạ ngoài bảng (ví dụ cyan sci-fi cũ) · chữ / logo thật trên đồ vật.

## 12. Cách sản xuất

- **ChatGPT vẽ, Claude Code viết prompt, chấm, sửa, cắt và lắp vào Unity**; user duyệt (DL-539). Ngoại lệ: kit UI do Claude vẽ (DL-555).
- Mỗi món bắt đầu bằng **phiếu mô tả theo cảm nhận** của user (với nhân vật: Claude đề xuất phiếu, user duyệt) (DL-542).
- Prompt phải **nói rõ từng chi tiết** (hình, vị trí, hướng, bên trái/phải, cái gì KHÔNG có) + khối quy tắc bắt buộc + câu tự kiểm tra; vòng sau
  kế thừa prompt cũ.
- Ảnh chuẩn đính kèm thay cho chữ: REF + một asset đã duyệt cùng loại. Ảnh nháp ở `fe-experiment\work\`, ảnh gốc đã duyệt ở `ArtSource/`,
  file trong game ở `Game/Assets/_Project/Frontend/<Nhóm>/<Loại>/` (`FRONTEND_GUIDE.md`).
- Nền trong suốt: dùng PNG trong suốt của ChatGPT; ảnh nền đặc thì Claude tách nền.

## 13. Còn mở

Thời điểm khác trong ngày (chỉ có ánh sáng ngày 1) · dáng đi của các NPC khác · phần Spot (ảnh cận) của Điều tra và cách hiện ảnh B trong Focus View ·
khung tổng kết cuối ngày và các mini game chưa theo kit UI · font mặc định TMP (Dev Panel, mini game còn Liberation Sans) · số đo cỡ / thời gian
đang PROPOSED (xem `OPEN_QUESTIONS.md`, ST-25).

---

**Nguồn chi tiết:** `ArtSource/_Reference/` (ảnh chuẩn) · `ARTGUIDE.md` (định hướng gốc) · `FRONTEND_GUIDE.md` (thư mục, đặt tên, quy trình) ·
`.claude/skills/fe-common` (quy tắc chung, prompt) · `fe-world-art/CHARACTER_STYLE.md`, `TRAIN_STYLE.md`, `INVESTIGATE_*_STYLE.md` ·
`fe-ui/SKILL.md` (UI skin v1) · `fe-lighting-fx`, `fe-animation` · `DECISION_LOG.md` DL-538 → DL-564.
