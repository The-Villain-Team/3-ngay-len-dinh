# Investigate màn tổng dạng KHUNG DỌC: quy trình và số đã chốt (2026-12-11)

> File phụ của `fe-world-art/SKILL.md`. Đọc **trước** khi làm màn Investigate (màn tổng) của bất kỳ NPC nào ở đồ họa B.
> - Đây là cách làm **mới nhất**. Nó thay bố cục toàn màn 16:9 (phương án C) trong `INVESTIGATE_BACKGROUND_STYLE.md` / `INVESTIGATE_CHARACTER_STYLE.md`. Phần nét vẽ chung của hai file đó vẫn dùng được, trừ khi file này nói khác.
> - **Màn Investigate của Báo đã được user DUYỆT CHÍNH THỨC (2026-12-11) và là MẪU CHUẨN cho màn Investigate của mọi NPC khác.** Quyết định: **DL-575** (khung, lớp, nền mờ), **DL-576** (viền sáng spot), **DL-577** (duyệt, làm mẫu chuẩn), **DL-579** (UI hai bên, linh vật hướng dẫn), **DL-580** (cận cảnh + đường nón, dòng manh mối, độ trong). NPC mới phải **trông và hoạt động giống Báo**. Chỉ khác những gì riêng của NPC đó: dáng, đạo cụ, các spot. Muốn làm khác Báo ở bất kỳ điểm nào thì **hỏi user trước**.

## 0. Mẫu chuẩn Báo: những gì NPC mới phải giống

Xem tận mắt: `BaoEvent_Test` → Play → Investigate Báo. Asset: `Frontend/UI/FocusView/UI_FocusView_NPC_BAO.asset`.

| Phần | Như Báo (đã duyệt) |
|---|---|
| Bố cục | khung dọc giữa màn, viền truyện tranh, nền hai bên = cả toa 16:9 mờ + tối, chuyển động khớp (§1, §2) |
| Nhân vật | video lặp dọc trên nền xanh, đúng style và màu video mẫu, căn giữa theo khung bao cả dáng, phóng 1,30 |
| **Báo chỉ là ref nét vẽ (user 2026-12-11)** | ảnh Báo đính vào prompt chỉ để lấy **nét mực, độ chi tiết, cách tô màu, nền xanh, khung**. **Không chép** dáng mặt, kiểu mắt/chân mày, màu tóc, kiểu tóc, vóc dáng của Báo. Prompt phải tả riêng mặt + màu tóc của NPC và ghi rõ "khác Báo"; chấm ảnh thì đặt cạnh Báo KS_02 so mặt và tóc (Quân KS_03 bị giống Báo → sửa ở KS_04) |
| **Mặt + dáng kể đúng cảm xúc lúc điều tra (user 2026-12-11)** | đọc thoại của đúng lúc có nút Investigate, gọi tên cảm xúc chính, rồi **mọi** nét mặt và dáng phải nói cảm xúc đó. Bẫy ChatGPT: "smile / uneven smile" + "looking down" → mí khép hờ + nhếch mép = láo cá; "knees apart, leaning, relaxed shoulders" → dạng chân thư thái. Người đang run: mắt mở to, mày chau nhướng, môi mím, **không cười**, vai căng, gù (Khánh KS_02 → KS_03). **Lưu ý:** cuối cùng user chọn **Khánh KS_02** làm bản chính thức (video từ KS_02 đẹp, tự nhiên) → các quy tắc trên là gợi ý chấm, **user duyệt mới là chốt**; đừng ép bản "đúng quy tắc" nếu user đã chọn bản khác |
| **Art style đồng bộ toàn thân, nhất là MẶT (user 2026-12-11)** | mặt NPC phải vẽ đúng **"ngữ pháp nét" của mặt Báo KS_02**: da màu phẳng + bóng bằng **nét gạch chéo** (không airbrush, không ửng hồng loang); mắt hạnh nhân, **mí trên = 1 nét mực đậm** kéo ra đuôi, tròng nhỏ bị mí che một phần; mũi và miệng **chỉ vài nét mực** (không cục mũi tô khối, không răng, không môi tô màu); viền mặt dày mỏng, có góc. Biểu cảm diễn trong ngữ pháp đó (độ mở mắt, mày, khe miệng). **Luôn đính ảnh cắt cận mặt Báo** (`chars/QUAN/BAO_FACE_STYLE_REF.png`) làm mẫu riêng cho mặt; prompt có mục FACE DRAWING tả từng bộ phận như trên. Bẫy: "big round eyes, large pupils, catchlight, goofy, anime-fan" → mặt hoạt hình (Quân KS_05, KS_06); mặt tròn béo dễ bị ChatGPT vẽ kiểu Pixar (KS_04 cũng đã lệch). **Chấm:** cắt mặt NPC đặt cạnh mặt Báo cùng cỡ, so da / mắt / mũi / miệng / viền; không chấm bằng ảnh toàn thân thu nhỏ |
| **Video NPC: bộ phận nào nên động thì PHẢI động (user 2026-12-11)** | không phải bộ phận nào cũng động, nhưng bộ phận mà người thật sẽ động ở tình huống đó thì phải có chuyển động nhẹ, nếu không nhìn cứng đơ, mất tự nhiên (Khánh: thở và chớp mắt tốt, nhưng tay cầm hoa + điện thoại đứng yên cứng → làm lại). **Đừng ghi "đứng yên tuyệt đối" cho tay/đạo cụ cầm trên tay**: cho phép run nhẹ, siết nới, ngón gõ, đạo cụ nhích theo nhịp thở. Chỉ khóa cứng: camera, chân/ống chân/ghế (mép cắt), **hình mắt và đầu không xoay** (mắt méo khi đầu xoay, Quân VP_01). Chấm video: đo chuyển động từng vùng (tay, đạo cụ, vai, đầu) xem có vùng nào đứng yên bất thường không |
| Chuyển động | lắc toa, rung, chuột lệch lớp, tay nắm đung đưa, **bóng cột** lướt qua thỉnh thoảng. **KHÔNG có vệt nắng trôi ngang** (user xóa: `_lightColor` alpha 0) |
| Spot lúc rảnh | **không có gì** đánh dấu (không khung, không ngoặc, không dấu sao) |
| Spot khi rê chuột | **viền sáng ấm, lõi kem, mảnh khoảng 3 px** (ở độ phân giải video), ôm **sát dáng đúng món đồ**, kèm quầng nhẹ, hiện dần trong 0,15 s, **đứng yên** (không "thở") |
| Viền ổn định | **một dáng cố định** mỗi món, chỉ **trượt** theo chuyển động đã làm mượt. Không cắt lại dáng từng khung (giật, user chê) |
| Spot quần áo | **chỉ viền cái áo** (không quần); vùng rê chuột = vừa cái áo |
| Giữ chuột | màu vàng (màu Fill cũ: 1, .8, .2, .35) **tô bên trong dáng món đồ, từ trái sang phải** theo tiến trình; không còn khung chữ nhật vàng. Viền sáng mạnh hơn khi giữ |
| Spot đã điều tra | rê chuột vào vẫn hiện viền nhưng mờ hơn (0,35) |
| Đã thử và bị loại | vạch hổ phách đậm, dày (round 3): user quay lại bản kem mảnh; ngoặc mực, dấu sao, viền xanh lơ (ảnh mẫu `spot_highlight/SHEET_ALL.png`) |
| Cận cảnh sau khi điều tra (DL-580) | **một khung** mỗi lúc, ở cột trống bên phải; tâm khung **ngang hàng đặc điểm**, không lấn UI, không ra khỏi màn; hiện trong lúc khung suy nghĩ mở, đóng thì ẩn. Viền = **đúng file khung truyện tranh của khung tổng**. Mock: `investigate_video/ui_layout/MOCK_DETAIL_SINGLE_*.png` |
| Đường nón (DL-580) | ý tưởng từ `ui_layout/Ref.png`, nét vẽ của game: 2 dải **cắt từ viền khung**; mép ngoài chạy **đúng vào 2 đỉnh trái** của khung, không lồi ra; 2 đường **rời chấm ở hai phía** (tiếp tuyến), không chen chúc; trong nón tô kem rất mờ; chấm kem viền navy trên đặc điểm |
| Dòng manh mối (DL-580) | dòng cam góc trên phải, **mỗi đặc điểm một dòng, theo thứ tự điều tra**, cách nhau rộng; chữ = `info`, không có thì dùng `thought`; **ẩn ngay khi khung cận cảnh hiện**, hiện lại sau; mở lại NPC thì vẫn còn |
| Linh vật hướng dẫn | Lốp Trưởng + bubble ở **giữa cột phải** (theo chiều dọc) |
| Độ trong suốt | nền thẻ lượt điều tra / hướng dẫn và bubble linh vật **70%**, dòng manh mối **50%**; chữ vẫn đậm |
| Cận cảnh: đã thử và bị loại | xếp chồng nhiều khung (lệch hay thành cột); vòng tròn + 4 tia ở đặc điểm; vẽ lại khung + nón thành **một khối bằng code** ("xấu quá"); đường mảnh kiểu HUD tách rời khung |
> - Thư mục làm việc (ngoài repo): `D:\Project\3ngaylendinh\fe-experiment\work\investigate_video\`. Nhật ký chi tiết: `BACKGROUND_COMMON.md` (khối đầu file). Ghi chú bàn giao: `SESSION_NOTE_2026-12-11.md`.

## 1. Hình dung màn

- Giữa màn hình là một **khung dọc** có **viền truyện tranh**. Trong khung là NPC (video lặp) đứng trong toa tàu.
- Hai bên là **cả toa 16:9** (nhìn xa hơn trong khung), làm mờ nhẹ, tô tối. Nền này **chuyển động khớp** với khung, kiểu nền story Instagram.
- **Art style và màu nhân vật = video mẫu** `fe-experiment\work\investigate_style\Investigate_General.mp4` (884×1536, 24 fps). Team từng chê bản vẽ khác video mẫu: "xấu hơn, sai màu".
- Các lớp trong khung, từ sau ra trước:
  - **L0:** cảnh ngoài, cuộn ngang;
  - **L1:** tường toa, ô kính trong suốt;
  - **L2:** ray và tay nắm (Claude dựng cho từng NPC);
  - **L3:** video NPC trên nền xanh;
  - bóng cột (Unity vẽ). Vệt nắng trôi ngang đã **tắt** (user 2026-12-11);
  - viền sáng spot: nằm trong chính video (atlas dưới khung hình), Unity chỉ bật lên khi rê chuột.

## 2. Số đã chốt (đừng đổi nếu user không yêu cầu)

| Mục | Giá trị | Ghi chú |
|---|---|---|
| Khung (ô trong) | cao **90%** màn hình, tỉ lệ **0,90** (rộng/cao) | `_panelHeight` 0.9; ảnh khung vẽ cho ô 876×972 ở 1080p |
| Viền truyện tranh | dải giấy **18 px** + bóng **40 px** (ở 1080p) | mực (30,34,80) · giấy (236,226,206) · gạch chéo (206,194,180), cách 6 px · nét ngoài 6 run tay · nét trong 3 · mép ô 2 |
| Sân khấu 16:9 | nền 1536×864 (cắt hàng 80–944 của ảnh 1536×1024) | sân khấu = nền phóng **Z = 1,12** từ tâm |
| NPC trong sân khấu | cao **85%** sân khấu, đế giày ở **98%** | **căn giữa theo khung bao CẢ dáng người**, tính cả tay giơ, không theo thân |
| Phóng NPC trong khung | **ZF = 1,30**, đỉnh tóc cách mép trên khoảng **2,1%** | Báo bị cắt ngay dưới gối. Chỉ cắt chân, không bao giờ cắt đầu |
| Ray | tâm ray ở **7,5%** chiều cao sân khấu | |
| Tay nắm | cách nhau **125 px sân khấu**, bỏ cái ngay sau đầu NPC; cái NPC cầm khớp vào thanh trong nắm tay | tỉ lệ bộ ray k = rộng tam giác trong video × s / 135 |
| Nền hai bên | mờ **8 px** màn hình, tô tối **×0,62** | user hai lần xin nhẹ hơn (48 → 18 → 8). Không phóng vào NPC: cả toa |
| Màu tường (BG05) | `grade_bg.py` **1.45 +8 1.0 1.08**, rồi bản trong game **0.72 −12** (user chốt `MOCK_SAT_S105_BLUE`) | lần 1 user thấy "nhạt, buồn"; lần 2 "tươi quá"; cuối cùng chốt dịu, hơi xanh dương |
| Màu L0 / ray | L0 `1.2 0 1.03 1.05`; bộ ray `1.25 0 1.0 1.05` | |
| Chuyển động (prefab) | lắc 4 / 1,5, chu kỳ 4 s, rung 0,6, chuột 8, cảnh ngoài ×0,4, lớp trước ×1,12, tay nắm 1,6°, theo lắc 0,35°/đv, nắng **tắt** (alpha 0), bóng cột (.07, .05, .2, .22) mỗi 4–9 s, lướt qua trong 0,45 s | trên `InvestigateVideoView` trong `FocusView.prefab`; dùng chung mọi NPC |
| Viền sáng spot (bake) | vạch `RING` **3 px**, quầng 3,5 px × 0,45, tính ở 2× rồi thu nhỏ; đường chuyển động làm mượt σ = 2 khung (vòng lặp) | `spot_highlight/tools/stable_glow.py` |
| Viền sáng spot (Unity) | rê chuột 0,75, giữ 1, đã điều tra/bị khóa 0,35, hiện dần 0,15 s, thở 0; `MAT_SpotGlowUI`: màu (1, .77, .43), lõi (1, .97, .9) từ 0,75 × 0,55, gain 1,33, floor 0,04 | `FocusView` + `InvestigateVideoView` trong `FocusView.prefab` |
| Khung cận cảnh + nón (PROPOSED, ST-28) | khung **396** (ref px, cạnh ngoài nhìn thấy), cách trên **132**, cách các cạnh khác **24**; đường nón **13 px**; chấm **10 + viền 3 px**; nền nón kem 13% | `InvestigateVideoView` (mục "Detail card") |
| Dòng manh mối / độ trong (PROPOSED, ST-28) | cách nhau **22**; nền dòng 50%; nền thẻ + bubble 70% | `FocusView._clueBackgroundAlpha`, `_sideBackgroundAlpha`, `MascotGuideView.BackgroundAlpha` |
| Atlas viền trong video | ảnh dưới khung hình cao 768 px, mỗi spot một ô, lề **16 px** (`_glowCellMargin`), khe 8 px; ngoài món v = 0,5 × glow, trong món v = 0,5 + 0,5 × mask | video Báo 1024×2304 |

## 3. Quy trình cho một NPC mới

1. **Ảnh khóa đầu (KS)** dọc **1024×1536**, nền xanh **#00FF00**, đủ người, đúng style video mẫu.
   - Báo: cắt từ khung đầu video mẫu (`chars/BAO/PROMPT_KS_02_RECUT.md`).
   - NPC khác: ChatGPT vẽ mới theo style Báo. **Mẫu đã duyệt: Quân `chars/QUAN/KS_07.png`** (user 2026-12-11, 7 vòng); prompt vòng đầu `chars/QUAN/PROMPT_KS_01.md`, prompt chốt `PROMPT_KS_07.md`; lịch sử góp ý trong `chars/QUAN/INPUT.md`.
   - Bắt buộc: nền xanh **dừng đúng ở nét viền**, không ăn vào mặt hay tóc (KS_01 từng lỗi này).
   - Đạo cụ NPC chạm vào (tay nắm, ghế, đồ cầm) **vẽ chung** với NPC.
   - **Checklist KS cho NPC mới (rút từ Quân KS_01–07 và Khánh KS_01–03, user 2026-12-11).** Làm đủ từ vòng ĐẦU để khỏi tốn lượt:
     1. **Cảm xúc từ thoại:** trích các câu thoại đúng lúc có nút Investigate, gọi tên cảm xúc chính, ghi vào INPUT; mọi nét mặt và dáng phải nói cảm xúc đó (xem dòng "Mặt + dáng kể đúng cảm xúc" ở §0).
     2. **Đính kèm (thứ tự):** Báo `chars/BAO/KS_02.png` (style toàn thân) → **cận mặt Báo `chars/QUAN/BAO_FACE_STYLE_REF.png`** (style mặt) → sprite game của NPC (chỉ để biết là ai, đồ gì, bên nào). Vòng sửa: thay sprite bằng bản KS trước, nói rõ "giữ hết trừ F1…".
     3. **Mục FACE DRAWING** trong prompt, tả theo ngữ pháp nét mặt Báo (da gạch nét, mí trên một nét đậm, mũi/miệng vài nét, không airbrush, không mắt hoạt hình) + câu "same artist, same pen". Biểu cảm chỉ dùng độ mở mắt, mày, khe miệng; **cấm từ** "big round eyes", "large pupils", "catchlight", "goofy", "anime", "cute".
     4. **Khác Báo:** tả riêng dáng mặt, mắt, mày, mũi, miệng, **màu tóc** của NPC; ghi "do NOT copy Bao's face / hair color". Không viết HEX tóc ánh tím/xanh nếu user muốn đen (Quân: đen tuyền #121212).
     5. **Giới tính đọc được ngay:** nhân vật nam thì không mi cong, không ửng má, không môi hồng; tóc con trai (hai bên ngắn trên tai); mày dày vừa.
     6. **Mức cảm xúc vừa phải:** tả "chỉ hơi…" và kèm danh sách KHÔNG (Quân "bẽn lẽn" bị vẽ quá lố ở KS_02). Không dùng "smile" lệch cho người lo lắng (ra láo cá, Khánh KS_02).
     7. **Tỉ lệ tay:** mỗi bàn tay ≤ chiều cao mặt (cằm → chân mày), ngón ngắn hợp vóc dáng.
     8. **Dáng "nam tính" ≠ thư thái:** muốn men hơn thì đổi khép/chụm → mở vừa (gối ngang hông), nhưng giữ cảm xúc bằng vai, lưng, tay (Khánh: gù, vai căng, gót nhấc).
   - **Claude chấm KS:** chạy `fe-experiment\tools\face_compare_sheet.py` (sửa vùng cắt) để **cắt mặt NPC cạnh mặt Báo cùng cỡ**, so da / mắt / mũi / miệng / viền; so cảm xúc với thoại; đủ món, đúng bên. Không chấm bằng ảnh toàn thân thu nhỏ. Chỉ user duyệt mới là chốt.
2. **Video VP:** dọc 2:3, khoảng 6–9 s, 24 fps. Khung prompt `chars/BAO/PROMPT_VP_OVERVIEW_PORTRAIT.md`.
   - **CHUẨN CHUYỂN ĐỘNG CHUNG cho MỌI nhân vật** (user chốt 2026-12-12; mẫu prompt: `chars/CHUONG/PROMPT_VP_04.md`):
     1. **Nhịp thở:** ai cũng thở, thể hiện bằng **nhấp nhô lên xuống nhẹ** (ngực, vai, đầu), người xem **thấy được, không quá mạnh, không quá nhẹ**, khoảng 1 hơi / 3–4 s, hơi khác nhau mỗi hơi. Thở bằng **thân trên nâng/hạ như khối vẽ liền**, **cấm phình, kéo, bóp, méo hình** để làm thở (nhìn lố, kỳ).
     2. **Chớp mắt:** ai cũng chớp, **nhịp như ngoài đời**: khoảng 1 lần / 3–5 s, lệch nhịp (2–3 lần trong 8 s), mỗi lần khoảng 1/4 giây (không quá nhanh, không quá chậm); mi khép thành nét cong rồi mở lại **đúng hình mắt KS**; cấm mờ, mắt đôi.
     3. **Rung lắc trái phải theo tàu:** ai cũng có, **siêu nhẹ, như video Báo**: thân trên lắc chậm sang một bên rồi về, mỗi bên 3–4 s, mỗi lần hơi khác; đầu theo thân, trễ nhịp, động hơn thân một chút. Không lố, không chao đảo, không gượng.
     - Luôn kèm: chuyển động **liên tục, mượt từng khung** (R0; cấm stop-motion, cấm chữ "frozen/pausing/notice only when watching closely"); camera khóa; chân/ghế đứng yên; tay nắm (thanh/quai) đứng yên tuyệt đối, nắm tay cố định, tay giơ xoay nhẹ ở vai/khuỷu như Báo; tay/đạo cụ cầm động nhẹ; một nhịp diễn nhỏ đúng tính cách; lặp liền.
     - **Mỗi nhân vật khác nhau:** khi đề xuất prompt, **ghi rõ mục "Khác chuẩn chung"** (nhân vật này tăng/giảm/đổi gì so với 3 điểm trên và vì sao: ngồi thì lắc nhỏ hơn, người buồn thở chậm, người thẹn đung đưa rụt rè, nhịp diễn riêng...).
     - Lịch sử góp ý dẫn tới chuẩn này: đứng im rồi nhảy (GF/Chương/Quân, "giật"); không chớp mắt ("tại sao không cho chớp"); lắc ngang rõ ("kỳ") rồi "siêu nhẹ" ("nhẹ quá"); thở dài kịch ("kỳ"); ngón lướt điện thoại nhấp nhô (Nhi, bỏ).
   - Claude đo:
     - **độ mượt:** số khung liền kề có chuyển động ở thân trên (Báo 196/215, Khánh 204/204; GF bản đầu 32/239 = hỏng);
     - khung đầu trùng ảnh khóa;
     - nền xanh phẳng;
     - chân và tay đứng yên;
     - khung cuối ≈ khung đầu;
     - màu giữ đúng.
3. **Hậu kỳ:** `tools/erase_held_handle.py <in> <out> [y0 y1 x0 x1]` xóa tay nắm vẽ sẵn, giữ nắm tay, re-encode yuv420p (Unity không đọc được gbrp). Vùng xử lý của Báo: 0–205 / 250–425.
4. **Đo NPC và ghép thử:** `tools/mock_v3.py - 0.90 1.30 g` rồi `tools/frame_comic.py 0.90 18 <out>`. Hằng số trong `mock_v3.py` hiện là của Báo, NPC mới phải đo lại:
   - `HAIR` / `SOLE`: đỉnh tóc / đế giày;
   - `CXS`: tâm khung bao dáng người;
   - `BARX` / `BARY`: thanh tay nắm trong nắm tay;
   - `VTRI`: bề rộng tam giác tay nắm trong video.
5. **Xuất cho Unity:** `tools/export_unity_panel.py unity_export` (bức tranh = cả 16:9, E = 2 → 3072×1728). File ra:
   - các ảnh: Background, Rail, Handle, Outside, ComicFrame;
   - `PANEL_DATA.json`: các rect (view / character / outside / handles).
   
   Sau đó chạy lại `grade_bg.py <Background> <out> 0.72 −12` cho màu tường đã chốt.
6. **Vào Unity** (Editor đang mở, qua `unity` CLI):
   - chép ảnh vào `Game/Assets/_Project/Frontend/UI/FocusView/`;
   - cài import: không mipmap, NPOT None, Clamp, CompressedHQ, kích thước tối đa 4096;
   - tạo hoặc điền asset `UI_FocusView_NPC_<ID>.asset` (`InvestigateVisual`):
     - các ảnh nền, ray, tay nắm;
     - `_viewRect`, `_characterRect`, `_outsideRect`, `_handles` (đúng một cái `_held`);
     - `_overview` = video;
     - **rect spot theo khung VIDEO**, gốc dưới-trái, đo trên ảnh khóa;
   - thêm asset vào `_visuals` của `FocusView.prefab`.
7. **Viền sáng spot (DL-576, kiểu A1, chỉ hiện khi rê chuột):** tool ở `fe-experiment/work/investigate_video/spot_highlight/tools/`. Các tool đang đặt cứng số của Báo, nên **tham số hóa khi làm NPC thứ hai**: vùng bám, ngưỡng màu, đường gấu áo, dáng con nhộng, đường dẫn scratch.
   - **"Cách nhanh" `fast_glow.py` (cắt dáng một lần trên khung 1): ĐÃ THỬ, USER CHÊ (2026-12-12), KHÔNG DÙNG.** Luôn làm cách cũ bên dưới, **mỗi NPC một lượt**. File còn để tham khảo (user quyết định có xóa không).
   - **Mẫu đã duyệt cho NPC thứ hai: Quân, `quan_glow.py`** (2026-12-12): `track` → `masks` → `debug <khung>` → `consensus` → `preview <khung>` (cho user duyệt) → `build` → `pack` (atlas + video 30 fps vào Unity + `u_apply_quan.cs` điền `_rect`/`_glowRect`/`_glowUv`/`_overviewUv`). Cắt từng khung trong ROI đa giác trượt theo chuyển động, mảnh lồi (thẻ, túi, ảnh, mặt + dây đồng hồ) thay bằng **bao lồi** cho mép sạch, rồi nới 2 px phủ nét mực. Cả 324 khung ~4,5 phút (14 tiến trình). NPC sau: chép file, đổi `BOXES`/`ROI`/hàm cắt.
   - **Khánh, `khanh_glow.py` (user duyệt + vào Unity 2026-12-12): MẪU MỚI, dùng cho các NPC sau.** **Chỉ cắt dáng trên khung mẫu cách 6 khung (`SAMPLE`, 34 khung)**: dáng cuối là trung bình nên đủ; user chê cắt cả video vì lâu và tốn RAM (14 tiến trình bị hết RAM, dùng `Pool(8)`). `build`/`pack` vẫn đủ mọi khung. Cả quy trình ~3 phút. Field trộn theo hàng (hoa trên lắc ±9 px → tay dưới; ngực → đùi). Spot "áo": viền = dáng ngoài thân trên (áo + món phía trước + tay, khóa `SIL`), vùng tô = riêng áo, cắt ở đùi (`CUT`) và mờ dần 40 px. Bẫy: bó hoa chia đôi áo (giữ mọi mảng lớn, không chỉ mảng lớn nhất); nét tô sáng vai màu tím hồng phải tính là áo; sọc mực ghế dính ống tay (`opn` 7); **hoa sát ghế đỏ cùng màu → ghế = pixel khớp trung vị theo thời gian của vùng ghế** (ghế đứng yên, hoa lắc). Áo to nên atlas xếp 2 hàng, cao 800 px (video 1024×2336).
   - **Viền phải bao cả món + phần gắn liền** (user 2026-12-12): đồng hồ kèm dây, túi kèm ảnh ló, thẻ kèm dây đeo tới cổ áo. Bẫy đã gặp: bao lồi lấn sang da cổ tay (khoét da ra); đầu dây thẻ bị thót (làm vuông đầu dây bằng bao lồi 28 hàng trên cùng, phần còn lại giữ dáng sát). Vùng tô khi giữ chuột phải **mép sắc** (mép mềm bị shader đọc thành viền). PIL 13: `ImageDraw.floodfill` hỏng, dùng hàm `grow`.
   - Chạy song song nhiều tiến trình ngay từ đầu (máy có 16 nhân). Chạy tuần tự mất khoảng 20 s một khung, user thấy chậm.
   - Mỗi món của NPC mới: chọn cách cắt hợp với món (theo màu, hay hình dựng tay rồi bám theo), rồi **cho user xem ảnh phóng to trước**.
   - `bake_masks.py`: cắt dáng từng món trên **mọi khung** video (đồng hồ, bộ đồ theo màu; băng dán = viên con nhộng bám theo đầu).
   - `glow_preview.py <khung…>`: ảnh phóng to để duyệt độ khéo **trước** khi làm tiếp.
   - `stable_glow.py track` rồi `build2` (bản đang dùng: bộ đồ chỉ lấy áo, ghi cả dáng bên trong để tô khi giữ chuột): **một dáng cố định** mỗi món (trung bình mọi khung) chỉ trượt theo đường chuyển động đã làm mượt; vạch 3 px. Không dùng dáng cắt riêng từng khung (viền bị giật, user 2026-12-11).
   - `build_video.py`: nướng viền (vạch mảnh + quầng) vào atlas xám đặt **dưới** khung hình trong cùng video, ghi `atlas.json`.
   - ffmpeg: `libx264 -crf 14 -pix_fmt yuv420p`, 24 fps; giữ file `.meta` cũ khi thay video.
   - `gen_apply.py` → `unity command script eval --file u_apply.cs`: điền `_overviewUv`, `_glowRect`, `_glowUv`, `_glowCellMargin`, rect spot áo, gán `MAT_SpotGlowUI`.
   - Trước khi chạy lệnh vào Editor: kiểm Editor **không ở Play Mode** (user hay đang chạy thử). Sau `unity recompile` chờ khoảng 20 s Editor tải lại rồi mới gọi lệnh tiếp.
8. **Kiểm:** test `CongQuaExpress.Tests.EditMode.FocusViewTests`, rồi Play Mode chụp màn (DEV_NOTES § Tooling). Chỉ chạy khi user cho phép test.

## 4. Lưu ý và bẫy đã gặp

- **Prompt ChatGPT chỉ ghi vào file**, kèm luật R1…Rn. Câu trả lời cho user ghi đường dẫn đầy đủ của prompt, ảnh đính kèm và chỗ lưu.
- Xanh còn sót ở mép cửa sổ: nới mặt nạ 2 px (MaxFilter 5). Nắm tay dính điểm ảnh tay nắm: giữ da nới rộng (MaxFilter 9) trừ điểm ảnh kim loại.
- Ghép tay nắm vào nền thì lệch màu, sai chỗ buộc: **luôn dùng lớp L2 riêng**.
- User muốn NPC **luôn ở giữa** (lệch thì "khó chịu").
- Một scene từng có Focus View lệch nhầm (115, 15) px. Khi hai bên khung lộ ra, kiểm `m_AnchoredPosition` của Focus View.
- Đổi màu theo hue mà không khoanh vùng sẽ đổi cả đồ vật (chậu cây ngả vàng). Có thể giới hạn khoảng hue (xem `BG_S105B2`). User đã chốt bản đổi toàn ảnh `0.72 −12`.
- **Còn mở:**
  - hai ô "Lượt điều tra" và gợi ý đè lên mép trên khung;
  - bóng cột chưa có ở nền mờ;
  - video cận cảnh (detail): kiểm lại trạng thái trước khi làm (một phiên khác đã thêm `UI_FocusView_NPC_BAO_Detail_BAO_OUTFIT.mp4` / `..._FACE_TAPE.mp4`);
  - vùng rê/giữ chuột vẫn là hình chữ nhật (viền thì theo dáng); đổi sang theo dáng nếu user muốn.
