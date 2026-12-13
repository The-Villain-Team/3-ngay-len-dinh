# Walk cycle frame-by-frame (ChatGPT vẽ): sổ tay làm nhanh

> Rút ra từ 13 vòng làm Player (2026-12-08, DL-550; user duyệt vòng 13). Nhãn: quy tắc §3 và kiểm tra §7 = **CONFIRMED bằng thực tế**
> (bỏ qua chúng là khựng); quy trình nhanh §4 = **PROPOSED** (ghép từ các bước đã chạy được ở vòng 12–13, chưa chạy trọn cho một nhân vật mới).
> Nhật ký, prompt từng vòng, khung gốc: `fe-experiment/work/player_walk/` (ngoài repo). Công cụ: `fe-experiment/tools/` (ngoài repo).

## 0. Tóm tắt cho nhân vật kế tiếp (đọc trước tiên)
- Player tốn 13 vòng vì **xin ChatGPT vẽ cả vòng đi theo mô tả** rồi vá từng chỗ. ChatGPT **không** làm theo mô tả góc đùi/khoảng cách chân,
  nhưng **vẽ in-between giữa 2 khung cho sẵn khá đúng**. Vì vậy làm theo kiểu **pose-to-pose** (§4): 1 ảnh 4 tư thế khoá → 4 ảnh in-between → chọn bằng số đo.
  Dự kiến khoảng 5–6 ảnh ChatGPT và 1 session.
- 3 lỗi đã gây khựng ở Player (kiểm ngay từ ảnh đầu, §3):
  1. **Chân chéo X/V lẫn lộn** ở góc ¾: một khung vẽ đùi chân gần mọc từ sau hông (X), khung kế lại vẽ đùi mọc từ giữa hông (V) ⇒ hông/đùi nhảy ở chỗ nối.
  2. **Bàn chân trụ không lùi đều** so với thân (khung này lùi 60 px, khung sau 0 px) ⇒ chân "đơ" rồi vọt.
  3. **Một khung khác cỡ/nét** (ChatGPT vẽ đầu to hơn 2%, chân ngắn hơn 4%, nét đậm hơn 9%) ⇒ user thấy "lệch màu, lệch cỡ" dù màu từng vùng đã khớp.
- Trước khi đưa user xem: chạy đủ bảng kiểm §7 (5 phút). Đừng chỉ đo "mép trước đùi": nó không bắt được lỗi 1.

## 1. Thông số đã chốt
| Mục | Giá trị | Nhãn |
|---|---|---|
| Số khung / nhịp | **12 khung, 12 fps** (vibe 2D cổ điển, user), 1 bước = 6 khung, 1 vòng = 2 bước = 1 giây | CONFIRMED (user) |
| Di chuyển | trượt đều (`_moveOnFrameChange` = false), tốc độ = quãng thân tiến mỗi khung × fps (Player 33.25 px/khung ⇒ 1.50 u/s) | PROVISIONAL |
| Dáng (Player) | điềm tĩnh, lưng thẳng, đầu thẳng nhìn trước (cúi/chùng vai bị đọc là "đi rình"); tay gần nắm quai balo đứng yên, tay xa đung đưa | CONFIRMED (user) |
| Hướng | chỉ vẽ ¾ quay TRÁI; quay phải = scale X âm của `Body` (KHÔNG dùng `flipX`: bóng 2D không lật theo) | CONFIRMED |
| Import | Sprite Single, **Mesh Tight** (FullRect → ShadowCaster thành hình chữ nhật), pivot Custom ở đế giày, PPU theo Stand, không nén, mipmaps | CONFIRMED |

## 2. Hướng đã bị bác (đừng đề xuất lại)
- Nhân vật ghép khớp (rig/IK, cut-out, ghép nửa trên/nửa dưới): "tệ, mất tự nhiên, dị hợm".
- Claude vẽ ảnh dáng mẫu / hình nhân giấy cho ChatGPT vẽ theo: ra tay chân kỳ quặc.
- Root motion nhích theo từng khung: giật. Đổi fps: user giữ 12.
- 12 khung (hoặc 8+) trong **một** ảnh: hình nhỏ → viền dày ×4, đầu to, màu sẫm.

## 3. Quy tắc chuyển động (lý do của mọi lần khựng)
Toạ độ "theo thân" = khung đã căn như trong game (đầu/thân tiến đều). v = quãng thân tiến mỗi khung (~33 px ở chiều cao ~785 px).

| # | Quy tắc | Sai thì thấy gì | Kiểm bằng |
|---|---|---|---|
| R1 | **Góc ¾ quay trái: hông GẦN nằm ở nửa SAU của hông, hông XA ở nửa TRƯỚC.** Chân gần ra trước ⇒ đùi gần mọc từ **sau** hông, vắt chéo **đè lên** đùi xa (chữ **X** ngay dưới gấu áo). Chân xa ra trước ⇒ chữ **V** ngược, đỉnh ở giữa hông, đùi xa bị đùi gần che một phần. **Cùng một chân phải giữ cùng kiểu X hoặc V suốt nửa vòng nó ở phía trước** (từ lúc vung qua tới lúc về thẳng dưới hông). | hông → giữa đùi "nhảy" 1 khung (Player 12→1: điểm nối đùi nhảy ~50 px) | `hip_strip.py` (nhìn bằng mắt) |
| R2 | Bàn chân trụ (đang chạm đất) **lùi đều ≈ v mỗi khung** theo thân, từ lúc chạm gót tới lúc nhấc mũi (~7–8 khung). | chân "đơ" (≈0) rồi vọt (≈60) = khựng, hoặc chân trượt | `measure_feet_pool.py` + dòng "foot slide" của `register_walk` |
| R3 | Bàn chân vung đi tới **dần dần**, nhanh nhất lúc ngang chân trụ (passing), chậm lại trước khi chạm gót; không có bước > ~90 px/khung. Khung passing: bàn chân vung **ngay cạnh** cổ chân trụ. | chân bay vọt từ sau ra trước trong 1 khung | `measure_feet_pool.py` |
| R4 | 2 lần chạm gót / vòng (khung 1 và 7), mỗi đùi đi như con lắc từ hông; 2 bước giống nhau về khoảng cách chân. | "một chân bước hai lần", đi khập khiễng | `measure_feet_pool.py` (khoảng cách 2 chân) |
| R5 | Tay xa đi **một chiều**: trước nhất quanh khung 1, sau nhất quanh khung 7, không đảo chiều giữa chừng; tay xa ra trước cùng lúc **chân gần** ra trước. | tay giật | `measure_arm.py` |
| R6 | Mọi khung **cùng cỡ, cùng tỉ lệ (đầu / thân / chân), cùng độ dày nét, cùng màu** với các khung khác và với Stand. | "lệch màu, lệch cỡ", mặt "sôi" | `measure_body.py`, `match_palette.py` (in trung vị) |
| R7 | Đầu nhấp nhô đều: thấp nhất 1 khung sau chạm gót, cao nhất lúc vung. | đầu và thân giật lên xuống | `smooth_bob.py` lo |

## 4. Quy trình nhanh (pose-to-pose)
Mọi ảnh: chat mới hoặc cùng chat đều được; 1536 × 1024, 4 ô 1 hàng, nền trong suốt; mỗi lượt đính kèm **sheet khung đã xử lý** dựng bằng
`make_edit_sheet.py` (không đính ảnh gốc ChatGPT: nét/màu gốc trôi).

1. **Ảnh A, 4 tư thế khoá** (đính Stand đã duyệt; prompt §5.1):
   K1 = chạm gót, chân GẦN trước (X) · K4 = passing, chân xa vung ngang chân trụ gần · K7 = chạm gót, chân XA trước (V) · K10 = passing, chân gần vung.
   Tay xa: trước nhất ở K1, sau nhất ở K7, giữa ở K4/K10.
   **Kiểm ngay** (§7 dòng 1–3): K1 phải X, K7 phải V; tỉ lệ = Stand; 2 chạm gót cùng độ rộng bước. Sai → xin vẽ lại đúng khung đó (tối đa 1 lượt), rồi mới đi tiếp.
2. **Ảnh B–E, in-between** (prompt §5.2): mỗi ảnh = 1 đoạn giữa 2 khoá, xin **2 khung chia đều × 2 bản** (ô 1–2 = bản 1, ô 3–4 = bản 2):
   B: K1→K4 (khung 2, 3) · C: K4→K7 (5, 6) · D: K7→K10 (8, 9) · E: K10→K1 (11, 12). Ghi trong prompt kiểu X/V của **chân trước** đoạn đó (R1).
3. **Hậu kỳ** (§6): cắt chung mọi ảnh → `measure_body.py`, khung lệch cỡ/nét → `fix_frame_props.py` → `measure_feet_pool.py` chọn bản đều hơn (R2, R3)
   → `build_walk_seq.ps1` → bảng kiểm §7 → gắn → **user xem bằng mắt** → test kỹ thuật chỉ sau khi user ưng.
4. **Còn lệch 1 đoạn** (vd. chân trụ đứng yên ở 11→12): in-between lại đúng đoạn đó, KEY A/KEY B = 2 khung đang dùng ở 2 đầu (như vòng 13–14 của Player).
   Không sửa bằng mô tả góc đùi; không "edit chỉ sửa chân".

## 5. Prompt mẫu (đã chạy; thay mô tả nhân vật, mã màu, hướng)
### 5.1 Ảnh tư thế khoá
Khung prompt: `fe-experiment/work/player_walk/PROMPT_07.md` Prompt 1 (luật R1–R12: cùng diện mạo, viền mảnh + mã màu viền, mã hex từng vùng,
"flat, very soft cel shading, no blotches/glow/gradient", tỉ lệ như Stand, cùng cỡ, thái độ, tay gần/tay xa, góc nhìn không đổi, không bóng/chữ),
**sửa 2 chỗ**: (a) xin 4 tư thế khoá K1/K4/K7/K10 thay cho khung 1–4; (b) **bỏ luật cũ "chân chữ V, không bao giờ bắt chéo X"**, thay bằng:
> "Three-quarter view facing left: the NEAR hip is in the back half of the hips, the FAR hip in the front half. When the NEAR leg is forward
> (K1), its thigh starts from the BACK half of the hips and is drawn IN FRONT of the far thigh, crossing it just under the jacket. When the FAR leg
> is forward (K7), draw an upside-down V with the crotch point in the middle of the hips, the far thigh partly hidden behind the near thigh."

Mỗi hình ~860 px; hông giữa ô; đế chân trụ trên 1 đường cách đáy 40 px; cuối prompt: "Use the image tool. Do not write or run code.
Do not ask me questions" + checklist tự kiểm.

### 5.2 Ảnh in-between (mẫu tốt nhất: `PROMPT_13.md`, `PROMPT_14.md`)
Cấu trúc:
1. "The attached image shows two KEY POSES … KEY A (left) … KEY B (right)": mô tả bằng lời thường chân nào ở đâu **và kiểu chồng chân (X/V)**.
2. "TASK: draw the IN-BETWEEN frames from KEY A to KEY B, like an animator's in-betweens … figure 1: one third … figure 2: two thirds …
   figure 3/4: the same poses drawn again (a second version)".
3. "MOST IMPORTANT": giữ kiểu chồng chân như KEY A (R1); **cả hai bàn chân đi một lượng NHƯ NHAU** mỗi khung (chân trụ lùi, chân vung tiến) (R2, R3);
   tay xa đi đều từ A tới B; tay quai đứng yên.
4. "Everything else IDENTICAL … same size (height, head size, jacket length), same thin outline, same flat colors …"
5. FORMAT (như §5.1) + "Before you finish, check: (a)… (b)… (c)…".

## 6. Hậu kỳ: lệnh (thư mục `fe-experiment/tools/`)
| Bước | Lệnh | Ghi chú |
|---|---|---|
| Cắt | `py cut_walk_frames.py <pool> W --grid=1x4 <ảnh1> <ảnh2> …` | cắt **chung mọi ảnh** (cùng khung, hông giữa, đế cách đáy 6 px); đánh số liên tục, bỏ ô trống |
| Đo cỡ/nét | `py measure_body.py <pool>` | so từng khung với số đông |
| Sửa cỡ/nét | `py fix_frame_props.py <in> <out> <k> <cao> <t>` | k = rộng đầu chuẩn / rộng đầu khung lệch; cao = chiều cao các khung khác; t ≈ 0.2 nếu nét dày hơn ~0.4 px. Ghi đè vào `<pool>` (giữ bản gốc) |
| Đo chân/tay | `py measure_feet_pool.py <pool>` | chân trụ lùi ≈ v mỗi khung (R2); chân vung không vọt (R3); tay một chiều |
| Dựng chuỗi | `powershell -File build_walk_seq.ps1 -Pool <pool> -Seq "a,b,…" -Out <dir> -Stand <Stand.png>` | căn thân (W_HEAD 30) → màu theo Stand → nhấp nhô; in "foot slide" và **advance px/khung** (= `advPx`) |
| Nhìn hông | `py hip_strip.py <dir>\final <out.png>` | dải phóng to hông khung 9→4 qua chỗ nối (R1) |
| Gắn | copy `final\W_01..12` → `PLAYER_Walk_01..12.png` (giữ `.meta`), rồi `unity command "script eval" --file attach_walk_13.cs` | sửa `advPx`; Unity phải **không** ở Play Mode (script trả về `PLAYING`) |

Khác: `pick_walk_sequence.py`, `seam_search.py`, `measure_leg_motion.py`, `measure_arm.py`, `smooth_bob.py`, `make_edit_sheet.py`, `inspect_walk.py`, `world_onion.py`.
Màu da/quần/giày trong các script đo là của Player: đổi hằng số ở đầu file khi làm nhân vật khác.

## 7. Bảng kiểm trước khi đưa user (đạt hết mới đưa)
| # | Kiểm | Ngưỡng | Công cụ |
|---|---|---|---|
| 1 | Kiểu chồng chân qua chỗ nối và giữa vòng | chân gần trước = X liền từ lúc vung tới lúc thẳng; chân xa trước = V; không khung nào đổi kiểu đột ngột | `hip_strip.py` (cả thứ tự 9…4 và 3…10) |
| 2 | Cỡ / tỉ lệ | chiều cao lệch ≤ 1%; rộng đầu, cằm, thân (cằm→gấu áo) lệch ≤ ~2%; chân (gấu→đế) ở khung chạm gót gần bằng nhau | `measure_body.py` |
| 3 | Nét | độ dày viền lệch ≤ ~0.25 px so với số đông | `measure_body.py` |
| 4 | Màu | trung vị từng vùng ≈ Stand (≤ ~3/kênh); tóc p95 chênh ≤ ~5 | `match_palette.py` (tự in) |
| 5 | Chân trụ | mỗi khung lùi ~0.7–1.3 v; không khung nào ≈ 0 khi chân đang chạm đất | `measure_feet_pool.py` |
| 6 | Chân vung | không bước > ~90 px/khung; không đứng yên trước chạm gót | `measure_feet_pool.py` |
| 7 | Trượt chân sau căn | ≤ ~30 px (ở chiều cao ~785 px) | `build_walk_seq.ps1` ("foot slide") |
| 8 | Tay xa | một chiều trước→sau→trước | `measure_feet_pool.py` / `measure_arm.py` |
| 9 | Nhấp nhô | đều (sau `smooth_bob`) | dải 12 khung + khung 1 lặp lại |

## 8. Bệnh → nguyên nhân → sửa nhanh
| User thấy | Nguyên nhân hay gặp | Sửa nhanh |
|---|---|---|
| Khựng ở hông → giữa đùi tại chỗ nối | R1: cùng 1 chân đổi X ↔ V giữa 2 khung | thay các khung sai kiểu bằng in-between có ghi rõ kiểu chồng chân (vòng 13 Player) |
| Chân đơ 1–2 khung rồi vọt | R2: bàn chân trụ đứng yên rồi lùi bù | in-between lại đoạn đó với "both feet move by the same amount" |
| Chân bay vọt ra trước | R3: thiếu khung passing (bàn chân vung cạnh chân trụ) | in-between giữa khung nhấc chân sau và khung chân trước trên không |
| Một chân bước 2 lần / khập khiễng | R4: 2 khung chạm gót liền nhau, hoặc 2 bước khác độ rộng | bỏ bớt khung, chọn lại chuỗi; in-between |
| Tay giật | R5: mỗi ảnh tự đung đưa kiểu riêng | ChatGPT **edit tay** trên sheet khung đã xử lý (edit tay ăn; nhưng nó vẽ lại cả chân, đo lại hết) |
| Lệch màu / lệch cỡ ở vài khung | R6: khung từ ảnh mới vẽ khác tỉ lệ / nét đậm hơn (màu vùng vẫn khớp) | `measure_body.py` → `fix_frame_props.py` |
| Đầu/thân giật lên xuống | R7 | `smooth_bob.py` |
| Bóng 2D hình chữ nhật | Mesh FullRect | Mesh Tight |
| Code vòng lặp đúng mà vẫn khựng | luôn là lỗi hình | chạy bảng §7 |

## 9. Bẫy ChatGPT đã gặp
- Không làm theo mô tả góc đùi, tỉ lệ khoảng cách chân ("4/5 khoảng chạm gót" vẫn vẽ như chạm gót); "chỉ sửa tay" vẫn vẽ lại cả chân.
- **Làm tốt:** in-between giữa 2 khung cho sẵn; edit tay; vẽ đúng giải phẫu X ở góc ¾ nếu không bị cấm (vòng 12 Player cấm X nhưng nó vẫn vẽ X).
- Hình nhỏ → viền dày, đầu to. Mỗi ảnh mới trôi một chút về cỡ (±2%), tỉ lệ đầu/chân, độ dày nét, màu tóc ⇒ đo + hậu kỳ, đừng xin vẽ lại vì lệch 2%.
- Hay vẽ 2 khung chạm gót liền nhau, nhét 2 bước vào 1 hàng; khung "sắp đáp" dang chân rộng như chạm gót.
- **Nhấc sai đùi ở K4 / K10** (Player hay bị, user 2026-12-13): nhấc chân vừa ở PHÍA TRƯỚC thay vì chân vừa ở phía sau. Prompt phải nói rõ
  "K4 lifts the FAR leg (behind in K1), drawn behind the planted near leg; K10 lifts the NEAR leg, drawn in front", câu "the lifted leg is
  ALWAYS the leg that was behind", đính `REF_BAO_LEGS.png` làm mẫu nhịp chân; mẫu: `fe-experiment/work/walk_day1/khanh/PROMPT_A.md`.
- Vết loang trên mặt mỗi khung một chỗ (đứng yên không thấy, đi thì "sôi"); pixel alpha rác quanh hình, viền đỏ mờ ở mép (lọc khi cắt).
- Ảnh in-between thường nhỏ hơn mẫu ~2%: luôn chuẩn cỡ theo rộng đầu, không chỉ chiều cao.

## 10. Player: chuỗi đã duyệt (tham chiếu)
Kho 38 khung (`cut_walk_frames` chung: GPT_07_1, GPT_08_A, GPT_08_B, GPT_09, GPT_10_A, GPT_10_B, GPT_11_A, GPT_11_B, GPT_12, GPT_13),
chuỗi **[35, 36, 17, 5, 18, 19, 20, 8, 32, 33, 34, 12]**; 35–36 (GPT_13) qua `fix_frame_props` ×0.978, chân +17–18 px, t 0.2.
Khung 444→442×809, pivot (0.5, 0.00803), PPU 265.74, 33.25 px/khung. Còn biết: chân trụ 11→12→1 gần đứng yên (+8, −2 px), user chấp nhận;
nếu cần làm mượt hơn: `PROMPT_14.md`.
