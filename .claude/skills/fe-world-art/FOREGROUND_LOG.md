# Foreground: nhật ký, mô tả sơ bộ REF1 và số đo thô

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Chỉ dùng làm điểm xuất phát cho kiểm kê (`FOREGROUND_STYLE.md` §2.2 bước 0).
>
> **Mục đích:** lưu bằng chứng dùng để xây skill Foreground (mô tả REF1, số đo, kết quả các lần thử), để quy tắc chung không bị nhiễm số liệu của một cảnh (bẫy BF8).
>
> **Độ tin cậy:** mô tả và số trong §1 lấy từ bản nháp `FOREGROUND_SKILL_DRAFT.md`, là **INFERRED** (ước lượng bằng mắt). Chỗ ghi **MEASURED (thô)** ở §2 là đo bằng cách quét màu và quan sát ảnh phóng to ×4 trên `REF.png` (1672×941, nay ở `ArtSource/_Reference/REF.png`), sai số ~±5 px; phải đo lại trước khi dùng trong prompt hay khi chấm ảnh.
>
> **Cách dùng:** mở khi bắt đầu kiểm kê một mô-đun, hoặc khi hiệu chỉnh mốc/ngưỡng, hoặc khi thêm kết quả thử mới (ghi vào §5). Không chép số ở đây vào quy tắc chung.

## 1. Kiểm kê sơ bộ tiền cảnh trong REF1 (INFERRED)

Chỉ có vài thứ nằm **gần camera hơn nhân vật**:

| Thứ | Vị trí (px REF1) | Quan sát |
|---|---|---|
| **Cột vịn tiền cảnh** | x ≈ 1385, từ trần xuống sàn | Dày hơn cột phía sau (x ≈ 620), cao hết khung hình, có đế/bát gắn ở dưới cùng, thấp hơn đường chân người (phối cảnh: vật gần camera thì chân nằm thấp hơn trên màn hình) |
| **Dây treo tay nắm** | x ≈ 435, 850, 1240 (hàng gần, lớn); x ≈ 1325, 1600 (hàng xa, nhỏ) | Thanh mảnh rủ xuống từ thanh trần, kết thúc bằng tay nắm hình tam giác. Hàng gần lớn hơn và đậm hơn |
| **Bóng lá cây** | x ≈ 1430 – 1672, y ≈ 560 – 941 (góc phải dưới) | Mảng lá xanh teal rất đậm, hơi mờ, che một phần ghế và cột. Tạo chiều sâu như "khung" ở mép tranh. Không phải một phần của toa |

**REF1 không cho thấy:** tiền cảnh ở các toa khác, tay vịn ngang, tiền cảnh khi camera cuộn sang vị trí khác, bóng lá ở mép trái, tiền cảnh có chuyển động (lắc theo tàu) hay không.

**Không thuộc tiền cảnh** (dù nằm trong ảnh): cột vịn phía sau nhân vật (x ≈ 620, thuộc toa), ghế, nhân vật, cảnh ngoài cửa sổ, UI (pause, đồng hồ, xu, ba lô, phím gợi ý), bong bóng "Nói chuyện".

## 2. Số đo thô (MEASURED, thô, ±5 px)

### 2.1 Cột vịn tiền cảnh và cột phía sau

| Thứ | Kết quả đo thô (px REF1) | Quy đổi |
|---|---|---|
| Tâm cột tiền cảnh | x ≈ 1385 | |
| **Thân** cột tiền cảnh (bề ngang) | ≈ 13–16 px (x ≈ 1377–1392) | ≈ 0.08–0.10 unit |
| Thân cột phía sau (x ≈ 620) | ≈ 10–12 px (x ≈ 614–626) | ≈ 0.06–0.075 unit |
| Tỉ lệ dày tiền cảnh / sau | ≈ 1.3–1.5 | |
| **Bát/đế gắn sàn** (bề ngang) | ≈ 26 px (x ≈ 1371–1397) | ≈ 0.16 unit |
| Bát/đế (chiều cao) | ≈ 37 px (y ≈ 804–841), có vành mảnh ở đáy | ≈ 0.23 unit |
| Đỉnh cột | y ≈ 16 (nằm sau bảng UI đồng hồ, nên chỉ thấy gián tiếp) | |
| Chiều cao cột | ≈ 825 px (y ≈ 16 → 841) | ≈ 5.1 unit |
| Màu thân cột tiền cảnh | ≈ RGB (84, 75, 131) | indigo-tím đậm |
| Màu thân cột phía sau | ≈ RGB (80, 74, 134) | **cùng màu** với cột tiền cảnh |

### 2.2 Đường chân tiền cảnh

| Thứ | y đo thô (px) | Khoảng cách tới đế cột tiền cảnh (y ≈ 841) |
|---|---|---|
| Đế giày người đứng | ≈ 765 | ≈ 76 px ≈ **0.47 unit** |
| Chỗ tường gặp sàn / đáy ghế | ≈ 750 | ≈ 91 px ≈ 0.57 unit |

`d` đề xuất trong `FOREGROUND_STYLE.md` §1.2 lấy theo dòng đầu (~0.47 unit). Phải đo lại.

## 3. Lệch giữa bản nháp và ảnh

| Điều bản nháp ghi | Điều đo được | Hệ quả |
|---|---|---|
| "Độ rộng cột vịn tiền cảnh ≈ 25 px (≈ 0.15 unit)" | Thân ≈ 13–16 px; **~26 px là bề ngang bát/đế** | Cột thật mảnh hơn nhiều; bát/đế rộng gần gấp đôi thân (`FOREGROUND_STYLE.md` §1.3) |
| "Đế thấp hơn đường chân người ~50 px" | Đế (đáy) ở y ≈ 841: thấp hơn đế giày ≈ 76 px, thấp hơn chỗ tường gặp sàn ≈ 91 px. ~50 px gần với **đỉnh** của bát (y ≈ 804) so với tường–sàn | `d` ≈ 0.47 unit, không phải ~0.3 |
| "Cột màu xanh xám cùng họ vật liệu" | Cùng họ là đúng, nhưng màu đo là **indigo-tím đậm** (≈ 84, 75, 131), giống hệt cột sau | Cùng màu, không phải xanh xám |
| "Cột tiền cảnh từ trần (y ~20) xuống sàn" | Đỉnh y ≈ 16, nằm sau UI | Đỉnh bị che trong REF1: suy từ phần thấy |
| Số px khác trong §1 (dây tay nắm, bóng lá) | INFERRED | Đo lại trước khi vẽ (bẫy BF9) |

## 4. Hiện trạng game (tham khảo, đọc lại từ prefab/scene khi làm)

Ghi nhận lúc viết bản nháp (BASELINE FOR TESTING): Sorting Layer `Foreground` đã có (DL-411, PROVISIONAL) nằm trên `Characters`; chưa có art Foreground; `Carriage.prefab` không có đối tượng nào ở layer này (đã kiểm: không có `1163689760` trong prefab); các hình thoi `Diamond` debug trong `TrainSlice_Test`, `BaoEvent_Test`, `BaoInvestigate_Test` dùng layer `Foreground`; không script nào đặt hoặc đọc `Foreground` (hai chỗ đọc `sortingLayerID`, `StorySystemsHost` và `InvestigateStage`, chỉ sao chép layer của nguồn); prefab chưa có cột vịn hay tay nắm. Bảng đầy đủ: `FOREGROUND_STYLE.md` §2.1.

## 5. Kết quả các lần thử

> **2026-12-07 — đợt 1 đạt, đã gắn** (`fe-experiment/work/foreground`, user duyệt INPUT: Q1 d = 0.55 u, Q2 2 cột trước / toa ở giữa cửa 1 và 3 + 6 cột sau sát hai bên cửa, Q5 lá làm, `DecorativeRow` tắt; "sau có giai đoạn tinh chỉnh visual").
> GPT_01 (cột + lá trên #00FF00) → `cut_multi.py` → `FG_Pole.png` (PPU 250 → thân 0.10 u, dài 5.83 u, pivot đáy) + `FG_Leaves.png` (PPU 262).
> Prefab `Carriage`: `FG_Group/Pole_Front` ×2 (x 6.5, 25.5; đế y −0.55; Foreground o=0) · `TrainArt/Poles/Pole_Back` ×6 (cùng sprite scale đều 0.76, đế y 0, Environment o=−9; x 4.6/8.35/14.15/17.85/23.65/27.4) · tint cột (0.63, 0.66, 0.79) ≈ `#4B4783` · 12 renderer `DecorativeRow` tắt (object giữ, test đạt).
> Lá: prefab `Prefabs/Train/FG_ScreenLeaves.prefab` con `Main Camera` (3 scene test), local (5.2, −2.55, 10), Foreground o=100, tint (0.85, 0.66, 0.8). Lá che chân NPC sát mép phải màn hình (như REF); neo theo 16:9 — màn rộng hơn cần neo theo mép (để giai đoạn tinh chỉnh). Lá ra sáng / chi tiết hơn REF một chút.
> **2026-12-13 (DL-611):** lá con camera bị user chê (đi đâu cũng dính góc màn hình) → gỡ `FG_ScreenLeaves` + `ScreenCornerAnchor`; nay 2 cây/toa trong `FG_Group` (`FG_Plant_1` x 9.5, `FG_Plant_2` x 28 lật, y −0.39) + `ForegroundParallax` 0.25. Tay nắm `Straps_Short` lắc theo tàu (`StrapSway`). Tiếp theo: hành lý trên sàn (hỏi template trước). Cùng ngày: nắp cột trước lơ lửng giữa dải trần (cột 5.83 u, đỉnh 5.28 < mép màn 5.61) → 9-slice `FG_Pole` (đáy 60 px, đỉnh 42 px), `Pole_Front` Sliced cao 7.0 u (thân chạy ra khỏi mép trên). → **đã hoàn tác**; lỗi thật (`Err.png`): cột trước đứng trơ trọi trước cửa, đỉnh không bám vào gì → user chọn **tắt cả 2 `Pole_Front`** (giữ object). Cột tiền cảnh cần điểm bám thấy được, nếu không thì bỏ. **Bài học:** ảnh lỗi user gửi mà không chỉ rõ chỗ → hỏi lại đúng chỗ trước khi sửa. Chậu cây: prompt `PROMPT_02_pot.md` đạt vòng 1 (chậu gốm chàm, nền xanh sạch) → `FG_PlantPot.png`, lần 1 chậu vẽ đè lên lá → user chê "kì". **Bài học:** chậu luôn nằm SAU lá, lá dưới phủ qua miệng chậu; ráp thử offline (PIL, cùng màu phủ) trước khi gắn. Nay: gốc cây y 0.40, lá scale 1, chậu ×1.15 sau lá, đáy chậu sát mép dưới màn hình.

| Ngày | Mô-đun | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| (chưa có) | | | | Chưa làm mô-đun tiền cảnh nào theo skill này |

Việc nên làm đầu tiên: chốt Q1 (đế cột ở đâu) với Art Lead, rồi nhờ ChatGPT vẽ một cột vịn tiền cảnh mẫu (thân, bát gắn trần, đế), đặt vào Game view cùng nhân vật đứng/ngồi và một cụm ghế, kiểm ở nhiều vị trí camera, rồi ghi kết quả vào bảng này.

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-12-03 | Theo user (DL-541): gỡ phần vẽ SVG dự phòng khỏi `FOREGROUND_STYLE.md` (§2.2 bước 1–6, §2.3, cổng IoU/ΔE/onion/điểm tổng ở §2.4, §1.12 `data-part`, `data-light`, comment SVG, mask REF, tham chiếu E22–E30/E27). Giữ quy tắc thiết kế, FE1–FE20, FK1–FK3, đề xuất Q1–Q10. Thêm cổng chấm ảnh ChatGPT (KT/PC, GB). LOG bỏ tên công cụ đo; số đo REF giữ nguyên. Bản cũ trong lịch sử Git |
| 2026-11-30 | Tạo `FOREGROUND_STYLE.md` và `FOREGROUND_LOG.md` từ bản nháp `FOREGROUND_SKILL_DRAFT.md`, kế thừa `ENVIRONMENT_COMMON.md` (tách từ `TRAIN_STYLE.md` cùng lúc). Đo thô lại REF1: thân cột mảnh hơn bản nháp ghi, đế thấp hơn đế giày ~0.47 unit, cột tiền cảnh cùng màu cột sau. Mọi đề xuất mặc định ở Phần 3 chờ Art Lead duyệt |
