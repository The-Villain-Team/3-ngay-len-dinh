# Foreground (tiền cảnh): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `FOREGROUND_SKILL_DRAFT.md`,
> ảnh REF1, và cấu trúc skill Characters/Train/Seats. Chưa có mô-đun tiền cảnh nào được vẽ theo skill này.
> **Khác Train và Seats:** game hiện **chưa có gì** ở Foreground (chưa có art, chưa có đối tượng trong prefab, chưa có code), nên nhiều điểm ở đây là **thiết kế mới** và có sẵn một **đề xuất mặc định** chờ Art Lead duyệt (Phần 3). Các đề xuất ghi `[CHỜ-QUYẾT]`.
> Các ngưỡng là điểm khởi đầu; Art Lead chốt sau khi thử một cột mẫu (§2.2).

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc về REF1, game, mặt phẳng sâu và gameplay | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế tiền cảnh: ngôn ngữ vẽ, mặt phẳng sâu, cột vịn, tay nắm, vật khung, che gameplay, biến thể, màu, bóng/sáng, liền mạch và hợp lý, lớp, `data-part` | Mọi mô-đun tiền cảnh |
| **Phần 2** | Làm việc với REF và với xương của game: hiện trạng, quy trình, công cụ, cổng kiểm tra, nhánh không có REF | Mọi mô-đun; 2.5 cho phần REF1 không có |
| **Phần 3** | Chưa chốt: ánh sáng, animation, đề xuất chờ Art Lead duyệt | Mọi mô-đun |
| **Phụ lục** | Sổ bẫy Foreground (BF) | Dò từng dòng trước khi báo xong |

**Đọc `ENVIRONMENT_COMMON.md` trước**, rồi `TRAIN_STYLE.md` cho phần toa mà tiền cảnh dựa vào. File này kế thừa và **không nhắc lại**:

| Kế thừa | Nội dung |
|---|---|
| `ENVIRONMENT_COMMON.md` §1.1 | Ngôn ngữ vẽ chung |
| `ENVIRONMENT_COMMON.md` §1.2 | Bóng và sáng: không nướng ánh sáng |
| `ENVIRONMENT_COMMON.md` §1.3.1 | Năm nguyên tắc liền mạch |
| `ENVIRONMENT_COMMON.md` §1.3.2 E22–E30 | Lỗi kỹ thuật vector |
| `ENVIRONMENT_COMMON.md` §1.3.3 K1, K4, K5, K6 | Bài test chung |
| `ENVIRONMENT_COMMON.md` §1.4, §1.5, §2.1 | Sorting Layer chung, `data-part`, công cụ |
| `TRAIN_STYLE.md` | Bảng lưới độ cao của toa (E3), kích thước PNG (§1.3), E9/E10 (tay nắm, cột vịn), E18 (che gameplay), K2/K3 |

File đi kèm: `FOREGROUND_LOG.md` = mô tả sơ bộ REF1 và số đo thô. **Không phải quy tắc**; khi vẽ chỉ dùng làm điểm xuất phát cho kiểm kê (phải đo lại).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI mô-đun tiền cảnh, không chứa màu/toạ độ của riêng một mô-đun | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI mô-đun | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Hồ sơ mô-đun, bảng kiểm kê, bảng màu, kích thước (unit), vị trí | CHỈ trong comment SVG của mô-đun đó |

Thấy mã màu hay toạ độ của một mô-đun lọt vào tầng A/B → chuyển về comment SVG (bẫy BF8).

**Thẻ trạng thái** (định nghĩa chung: `SKILL.md` §1.5): `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`, `[CHỜ-QUYẾT]` (liệt kê ở Phần 3).

---

## Nguyên tắc nền

1. **REF1 chỉ để đo và để xây/hiệu chỉnh skill, không phải khuôn.** REF1 chỉ có một cột tiền cảnh, vài dây tay nắm và một mảng bóng lá, trong một góc máy. Số đo và mô tả: `FOREGROUND_LOG.md`, không dùng làm quy tắc (bẫy BF8).
2. **Hai nguồn sự thật:** REF quyết định hình/màu; game quyết định lớp, vị trí, số lượng. Riêng Foreground, game **chưa có gì**: vị trí, số lượng và cách đặt vào prefab là quyết định mới của Art Lead (Phần 3). Không tự bịa.
3. **Tiền cảnh là một mặt phẳng sâu riêng.** Nó nằm gần camera hơn nhân vật nên có **đường chân riêng** (§1.2), vật dày hơn vật cùng loại ở toa, và vẽ **trên** `Characters`.
4. **Gameplay trước.** Tiền cảnh nằm trên nhân vật nên là loại art dễ che gameplay nhất: ít, mảnh, tránh điểm tương tác, không có collider (§1.7).
5. **Mốc số là khoảng tham khảo.** Số px ước lượng bằng mắt không phải số đo (BF9): bản nháp ghi cột rộng ~25 px, đo thô cho thấy đó là bề ngang của bát gắn sàn, còn thân cột chỉ ~13–16 px (`FOREGROUND_LOG.md` §3).
6. **Ánh sáng và animation chưa chốt** (Phần 3): sprite không mang sẵn ánh sáng.

---

# PHẦN 1. QUY TẮC THIẾT KẾ TIỀN CẢNH

*(Tầng A. Dùng cho mọi mô-đun tiền cảnh, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung

Kế thừa `ENVIRONMENT_COMMON.md` §1.1. Điểm riêng của tiền cảnh:
- **Cùng vật liệu và cùng màu** với vật cùng loại ở toa (cột tiền cảnh cùng màu với cột phía sau); chỉ khác độ dày theo độ sâu (§1.3).
- **Rõ nét:** vật tiền cảnh có thể che nhân vật nên không được làm mờ thêm; nhân vật và vật tương tác phải luôn rõ nét (ARTGUIDE §5.3). Mờ (nếu có) do engine, không vẽ cứng (§1.10).
- Ít chi tiết hơn nữa: tiền cảnh chỉ để tạo chiều sâu.

## 1.2 Mặt phẳng sâu và đường chân tiền cảnh `[CHỜ-QUYẾT]`

Hai mặt phẳng sâu hiện có (đã chốt, `SEAT_STYLE.md` Q11): **toa và nhân vật cùng một đường chân `y = 0`**. Tiền cảnh là mặt phẳng thứ ba, gần camera hơn.

**Đề xuất mặc định (Q1, chờ Art Lead duyệt):**
- Tiền cảnh có **đường chân riêng `y = −d`** (d > 0), thấp hơn `y = 0`. Đế/chân mọi vật tiền cảnh (cột vịn…) nằm trên đường này.
- **d là một hằng số duy nhất** cho mọi vật tiền cảnh, đo từ REF: khoảng cách từ đế cột tiền cảnh tới đế giày người đứng. Đo thô REF1: ~76 px ≈ **0.47 unit** (`FOREGROUND_LOG.md` §2). Phải đo lại bằng công cụ.
- Lý do: vật gần camera thì chân nằm thấp hơn trên màn hình; nếu đặt đế ở `y = 0` thì một cột dày hơn mà cùng đường chân với cột sau sẽ trông như cùng độ sâu, mất cảm giác "ở gần".
- Đây chỉ là **vị trí hiển thị** (offset theo y), không có logic game, không collider.
- Quyết định Q11 (gộp phối cảnh tranh về `y = 0`) **chỉ áp cho toa và nhân vật**, không áp cho tiền cảnh.

**Phương án thay thế:** đế ở `y = 0` (đơn giản hơn, mất chiều sâu). Nếu Art Lead chọn, bỏ `d` và sửa §1.2, §1.3, FE1–FE3.

## 1.3 Cột vịn tiền cảnh

**Cấu tạo:** thân cột · bát/khoá gắn trần (nếu thấy) · bát/đế gắn sàn. Một sprite cho cả cột.

**Mốc tỉ lệ (đo thô REF1, chỉ tham khảo, đo lại khi vẽ)**

| Thứ | Mốc | Ghi chú |
|---|---|---|
| Chiều cao | ≈ 5.1 unit (đỉnh ở dải trần tới đế trên đường chân tiền cảnh) | Đỉnh trong REF1 nằm sau bảng UI; phần che suy từ phần thấy |
| Độ dày thân | ≈ 0.08–0.10 unit | ≈ 1.3–1.5 lần cột phía sau (cột sau ≈ 0.07 unit) |
| Bề ngang bát/đế | ≈ 0.16 unit, cao ≈ 0.23 unit | Rộng gần gấp đôi thân |
| Màu | **cùng màu cột phía sau** | Đo thô: cả hai ≈ indigo-tím đậm |

**Quy tắc:**
1. Đỉnh cột bám dải trần (vật gắn vào chỗ chịu lực), đế bám đường chân tiền cảnh (§1.2) (FE4).
2. Thân thẳng đứng, độ dày đều; bát/đế đo từ REF (FE5, FE6).
3. **Không collider, không hover** (§1.7).
4. **Vẽ đúng chiều cao**, không kéo giãn bằng scale không đều (FE18). Cột cao ≈ 5.1 × 370 ≈ 1900 px, nằm trong giới hạn kích thước PNG (`TRAIN_STYLE.md` §1.3).
5. **Pivot:** Bottom Center tại chân đế, nên khi đặt `y = −d` thì pivot trùng đường chân tiền cảnh *(đề xuất)*.
6. Tên file đề xuất: `FG_Pole_Front` (`FRONTEND_GUIDE` §3).
7. Cột sau nhân vật (x ≈ 620 trong REF1) **không** thuộc Foreground: là mô-đun của toa (Environment).

## 1.4 Tay nắm treo `[CHỜ-QUYẾT]`

REF1 có hai hàng (gần lớn và đậm hơn, xa nhỏ hơn). Quy tắc cấu tạo (dây từ thanh trần, thả thẳng, vòng cùng hình): `TRAIN_STYLE.md` E9.

**Đề xuất (Q3):** tay nắm treo thuộc **Train/Environment**, không thuộc Foreground, vì chúng treo từ trần và nằm trên đầu nhân vật (không che vùng nhân vật đi lại). Chỉ chuyển hàng gần lên Foreground nếu kiểm FK1 thấy chúng che nhân vật hoặc bong bóng thoại. Hai hàng độ sâu khác nhau về cỡ và `Order in Layer`.

## 1.5 Tay vịn ngang

REF1 không có; `FRONTEND_GUIDE` §2 có ghi. Chưa biết dạng nào, có hay không: theo §2.5 (hỏi Art Lead). Quy tắc chung: gắn hai đầu vào cột/vách (ENV nguyên tắc 1), cùng vật liệu với cột.

## 1.6 Vật khung tạo chiều sâu (bóng lá) `[CHỜ-QUYẾT]`

REF1 có mảng lá xanh teal rất đậm, hơi mờ, ở góc phải dưới, che một phần ghế và cột. Nó không phải một phần của toa.

**Đề xuất (Q5): hoãn, không làm trong bản đầu.** Lý do: chưa rõ có đưa vào game không, đặt theo màn hình hay theo thế giới, mờ bằng cách nào, và là cây gì khi ở trong toa tàu. Nếu Art Lead muốn:
- Là lớp "khung" riêng, không thuộc prefab toa.
- Không che UI, bong bóng thoại, hay điểm tương tác (FE9–FE11).
- Độ mờ do engine (Volume/shader), không vẽ cứng (§1.10).

## 1.7 Che gameplay

Foreground nằm **trên** `Characters` nên có thể che NPC, nhãn, hover outline, bong bóng thoại. Quy tắc:
1. **Ít và mảnh:** cột thân ≈ 0.1 unit; không mảng lớn.
2. **Khoảng an toàn:** đặt vật tiền cảnh ở khoảng trống, cách mép `Body` của ghế (0.9 unit), cửa và mọi điểm tương tác ≥ **0.5 unit** *(đề xuất, chốt khi thử)*. Vị trí cụ thể: Q2.
3. **Không collider, không raycast chặn:** click ghế/NPC phải xuyên qua tiền cảnh (FE12, FK2).
4. **Camera cuộn:** tiền cảnh đứng yên trong thế giới (không parallax, Q6), nên nhân vật sẽ đi **qua sau** cột. Cột mảnh nên chỉ che thoáng qua.
5. **Kiểm ở nhiều vị trí camera** (FK1), không chỉ ở khung REF1.

## 1.8 Biến thể

Ngôn ngữ vẽ chung không đổi.

| Yếu tố | Cần xét | Hướng điều chỉnh |
|---|---|---|
| **Loại** | cột vịn · tay vịn ngang · vật khung | Mỗi loại một brief; vật khung hoãn (§1.6) |
| **Vị trí** | giữa toa · gần cửa · gần ghế · đầu toa | Theo bảng lưới độ cao/bảng bước x của toa; tránh điểm tương tác (§1.7) |
| **Toa** | T1–T4 dùng cùng prefab | Tiền cảnh làm một lần, cùng vị trí cho cả 4 toa; khác nhau giữa toa chỉ khi Art Lead duyệt `[CHỜ-QUYẾT]` |
| **Độ sâu** | gần · xa | Chỉ một mặt phẳng tiền cảnh (một `d`); hàng xa của tay nắm thuộc Environment |
| **Giờ trong ngày** | sáng · chiều · tối | **Không** vẽ biến thể theo giờ `[CHỜ-ÁNH-SÁNG]` |

## 1.9 Thứ tự lớp và Sorting Layer

Sorting Layer chung: `ENVIRONMENT_COMMON.md` §1.4. Riêng tiền cảnh (**đọc lại từ prefab/scene**):

| Đối tượng | Sorting Layer | Ghi chú |
|---|---|---|
| Cột vịn tiền cảnh, tay vịn ngang | Foreground | Nằm trên `Characters` |
| Vật khung (nếu làm) | Foreground | `Order in Layer` cao nhất |
| Tay nắm treo | Environment (đề xuất, Q3) | Hàng gần có thể lên Foreground nếu cần |
| Hình thoi `Diamond` debug trong scene test | Foreground | **Không phải art**; dễ lẫn khi chụp ảnh kiểm |

Thứ tự trong Foreground (sau → trước): tay vịn ngang → cột vịn → vật khung. `Order in Layer` thật: đọc từ prefab.

## 1.10 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `ENVIRONMENT_COMMON.md` §1.2. Điểm riêng của tiền cảnh:
- **KHÔNG vẽ:** bóng đổ của cột lên sàn/nhân vật; vệt nắng chạy qua cột; highlight kim loại; **độ mờ (depth of field)** và "khói" làm nhạt hay đậm hơn theo khoảng cách.
- **ĐƯỢC vẽ:** phần dưới/đáy bát tối hơn phần trên theo cấu trúc; gờ, viền bát.
- **CHỜ CHỐT:** tạo độ mờ và nhấn chiều sâu bằng Volume/shader hay vẽ sẵn (`ARTGUIDE` §5.3 cho phép blur nhẹ); bóng của cột đổ lên sàn do Light 2D hay lớp riêng (`fe-lighting-fx`).

## 1.11 Liền mạch và hợp lý (tránh lỗi)

Kế thừa `ENVIRONMENT_COMMON.md` §1.3.1 (năm nguyên tắc) và §1.3.2 E22–E30. Dưới đây là phần riêng của tiền cảnh.
Mã **FE1–FE20**. Báo cáo cuối ghi đã dò FE nào, FE nào không áp dụng.

**Chiều sâu và đường chân**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| FE1 | Đế tiền cảnh đặt sai đường chân: ở `y = 0` nên vật dày mà cùng độ sâu với vật mỏng; hoặc thấp quá nên lệch | Theo §1.2: đế trên `y = −d`, d đo từ REF; FK3 |
| FE2 | Tỉ lệ độ sâu sai: cột tiền cảnh mỏng hơn hoặc bằng cột sau, hoặc quá dày nên che nhiều màn hình | Dày hơn cột sau ≈ 1.3–1.5 lần (đo lại); thân ≈ 0.1 unit |
| FE3 | Trộn mặt phẳng: vài vật dùng `y = 0`, vài vật dùng `y = −d`, hoặc mỗi vật một `d` | Một `d` chung cho mọi vật tiền cảnh |

**Cấu trúc và vật lý**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| FE4 | Cột lơ lửng: đỉnh không bám trần, hoặc đế không chạm đường chân tiền cảnh | Đỉnh bám dải trần, đế trên `y = −d`; `TRAIN_STYLE.md` E10 |
| FE5 | Cột nghiêng, độ dày không đều, lệch trục giữa các đoạn | Thẳng đứng, một độ dày |
| FE6 | Bát/đế sai tỉ lệ: quá to/nhỏ so với thân, không cùng họ với cột sau | Đo từ REF (bát ≈ gấp đôi thân); cùng họ hình |
| FE7 | Tay nắm treo (nếu thuộc Foreground): dây không nối thanh trần, vòng méo, hai hàng khác cấu trúc | `TRAIN_STYLE.md` E9 |
| FE8 | Tay vịn ngang không có điểm gắn hai đầu | Gắn vào cột/vách; chồng mép |
| FE9 | Vật khung (lá) vẽ như một vật có kết cấu thật trong toa (cây mọc trong toa) | Hoãn; nếu làm, hỏi bối cảnh (Q5) |

**Gameplay**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| FE10 | Che gameplay: đè NPC, nhãn, hover outline, điểm tương tác, bong bóng thoại | §1.7; FK1 |
| FE11 | Vật khung che UI hoặc bong bóng thoại | Không đặt trong vùng UI/bong bóng; FK1 |
| FE12 | Có collider/raycast nên chặn click ghế/NPC | Không collider; FK2 |
| FE13 | Sai Sorting Layer: tiền cảnh dưới `Characters`; hoặc lẫn với hình thoi debug ở `Foreground` | §1.9; kiểm khi chụp ảnh |
| FE14 | Quá nhiều vật tiền cảnh hoặc chiếm nhiều màn hình, gây rối | Ít và mảnh; K4 |

**Ánh sáng và hiệu ứng**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| FE15 | Nướng bóng đổ, vệt nắng, highlight lên cột | §1.10; K5; soát `data-light` |
| FE16 | Vẽ cứng blur/độ mờ lên vật tiền cảnh, hoặc làm mờ vật gameplay | Rõ nét; mờ do engine `[CHỜ-QUYẾT]` |
| FE17 | Chép UI, nhân vật, bong bóng thoại của REF1 vào art (đồng hồ che đỉnh cột trong REF1) | Mask REF loại trừ (§2.2 bước 2); đỉnh bị che thì suy từ phần thấy |

**Kích thước và kỹ thuật**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| FE18 | Kéo giãn sprite cột bằng scale không đều cho vừa chiều cao nên bát/đế méo | Vẽ đúng chiều cao; không scale không đều |
| FE19 | Pivot sai nên đế lơ lửng hoặc chìm so với đường chân tiền cảnh | Pivot Bottom Center tại chân đế (E27) |
| FE20 | Một sprite cột lặp ở nhiều vị trí nhưng trùng ghế/cửa/điểm tương tác hoặc lệch lưới | Vị trí theo bảng lưới/bảng bước x; §1.7 khoảng an toàn |

### 1.11.1 Bài test riêng của tiền cảnh

Dùng K1, K4, K5, K6 của `ENVIRONMENT_COMMON.md` §1.3.3 và K2, K3 của `TRAIN_STYLE.md` §1.8.3, thêm 3 bài:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| FK1 | **Quét camera** | Camera ở ≥ 5 vị trí dọc toa; nhân vật đi qua, đứng cạnh, đứng sau cột; có NPC, nhãn, hover, bong bóng thoại gần cột | FE10, FE11, FE14 |
| FK2 | **Xuyên click và hover** | Click ghế/NPC sát và sau cột vẫn chọn được; hover và nhãn vẫn hiện; xác nhận không collider | FE12 |
| FK3 | **Chiều sâu** | Ghép cột với nhân vật đứng và cụm ghế: đế cột thấp hơn chân người đúng `d`; cột đọc là "ở gần hơn" nhưng không lấn chiếm nhân vật | FE1, FE2, FE3 |

Chưa có script: làm thủ công hoặc đề xuất thêm vào công cụ (`ENVIRONMENT_COMMON.md` §2.1).

## 1.12 Quy ước `data-part`

Quy ước chung: `ENVIRONMENT_COMMON.md` §1.5. Tên gợi ý cho tiền cảnh: `pole`, `bracket`, `base`, `rail`, `strap`, `cord`, `loop`, `leaf`; cùng tên được dùng nhiều lần.

---

# PHẦN 2. LÀM VIỆC VỚI REF VÀ VỚI XƯƠNG CỦA GAME

*(Tầng B. Dùng cho mọi mô-đun.)*

Khác Train/Seats: game **chưa có** đối tượng tiền cảnh, nên "nguồn thứ hai" (game) chủ yếu là các ràng buộc ở §2.1, và bước 0–1 cần Art Lead duyệt vị trí và cách đặt.
- Có ảnh REF cho mô-đun: làm theo 2.1 → 2.2 → 2.3 → 2.4.
- Không có (tay vịn ngang, đầu toa, các toa khác, vật khung): làm theo 2.5, rồi qua cổng thay thế ở 2.4.

## 2.1 Hiện trạng game và ràng buộc (BASELINE FOR TESTING)

**Đọc lại `Carriage.prefab`, scene (`TrainSlice_Test`, `BaoEvent_Test`, `BaoInvestigate_Test`) và scripts trước mỗi lần làm.**

| Điều | Hiện trạng |
|---|---|
| Sorting Layer | **`Foreground` đã có** (DL-411, PROVISIONAL), nằm **trên** `Characters` |
| Art Foreground thật | **Chưa có.** `Carriage.prefab` không có đối tượng nào ở layer này |
| Cái đang dùng layer `Foreground` | Các hình thoi `Diamond` (marker gameplay) trong scene test: không phải art |
| Code đụng tới Foreground | **Không có** script nào đặt hoặc đọc `Foreground` |
| Cột vịn, tay nắm trong prefab | **Chưa có** (prefab chỉ có `Floor`, `Wall`, `FarWall`, `Ceiling`, `Window_n`, `Door_n`, `Seat_nn`, `Decorative_nn`, khớp nối, đầu toa, `Anchors`) |
| Khung nhìn | Màn cao 5.85 unit, rộng ~10.4 unit; camera cuộn ngang, giới hạn trong toa |
| Tương tác | Chọn ghế/NPC bằng collider; sprite không collider không cản click (cần xác nhận khi làm, FK2) |

**Ràng buộc:**
1. **Thêm đối tượng Foreground vào `Carriage.prefab` là sửa prefab:** xin duyệt, một người sửa một lúc. **Đề xuất (Q10):** thêm một nhóm `FG_Group` (con của toa) chứa các đối tượng tiền cảnh; vì prefab dùng chung 4 toa nên sửa một lần là có ở cả 4 toa.
2. Không đổi collider, ID, marker, anchor, vị trí 12 ghế, số cửa, `Carriage.Validate()`.
3. Đặt vật tiền cảnh **tránh** điểm tương tác (§1.7).
4. Cần sửa code (ví dụ parallax, fade) → hỏi user trước.

## 2.2 Quy trình (có ảnh REF)

Tóm tắt: **Kiểm kê → Đo hình + quy đổi → Mask REF → Đo màu → Vẽ → Cổng kiểm tra → Sổ bẫy.**

Nên bắt đầu bằng **một cột vịn tiền cảnh mẫu** (thân, bát gắn trần, đế), cùng họ vật liệu với cột phía sau, đặt vào Game view cùng nhân vật đứng/ngồi và một cụm ghế (theo bản nháp §8). **Chốt Q1 (đường chân tiền cảnh) với Art Lead trước khi vẽ**, vì nó quyết định kích thước và vị trí mọi vật tiền cảnh.

### Bước 0. Kiểm kê (trước khi vẽ)

Lập bảng theo DANH MỤC CHUNG, ghi vào comment đầu SVG. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú. Điểm xuất phát: `FOREGROUND_LOG.md` §1 (phải đo lại).

**Hồ sơ mô-đun** (đầu bảng):
- tên mô-đun, tiền tố file (`FG_`…), loại (cột vịn / tay vịn ngang / vật khung)
- mặt phẳng sâu và `d` đã chọn; kích thước (unit); vị trí x trong toa
- Sorting Layer, `Order in Layer`, pivot
- điểm bám (trần, sàn); vùng an toàn quanh điểm tương tác
- biến thể so với mô-đun cùng loại (§1.8)

**Danh mục vật thể:** thân cột · bát gắn trần · bát/đế gắn sàn · (dây + tay nắm) · (tay vịn ngang) · (vật khung).

Ví dụ đúng: "cột vịn đứng, thân tròn đều, bát gắn trần hình trụ, đế hình trụ có vành đáy"; sai: "cột".
Sau khi vẽ, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.

### Bước 1. Đo hình và quy đổi

- `gridcrop.ps1` (phóng to, lưới 10 px) để đọc toạ độ; không đọc từ ảnh thu nhỏ; mép mờ thì quét hàng pixel.
- Đo **chiều cao, độ dày thân, kích thước bát/đế** của cột tiền cảnh và của cột sau (để lấy hệ số độ dày).
- Đo **d**: khoảng cách đế cột tiền cảnh tới đế giày người đứng (§1.2); quy đổi sang unit (1 unit = 160.85 px REF1).
- REF1 bị UI che đỉnh cột: phần bị che **suy từ phần thấy**, ghi "suy ra".

### Bước 2. Mask REF (trước khi vẽ)

- `mask_<ảnh REF>.svg` trong thư mục nháp; mỗi mô-đun ở bước 0 là 1+ đa giác có `data-part`.
- **Loại trừ khỏi mask** (FE17): UI (pause, đồng hồ, xu, ba lô, phím gợi ý), bong bóng thoại, nhân vật, ghế, toa, cảnh ngoài kính, và nắng/bóng đổ `[CHỜ-ÁNH-SÁNG]`.
- Đây là phép đo, làm xong rồi mới vẽ (để IoU không bị "tự khớp").

### Bước 3. Đo màu

- `pickset.ps1`, **≥ 5 điểm** ở vùng phẳng giữa thân cột, lấy trung vị; `maxdev` lớn = có điểm rơi vào mép/bóng.
- Đo cột sau để **đối chiếu cùng màu** (Nguyên tắc: cùng vật liệu).
- Đo ở vùng không nắng; ghi riêng vùng nắng `[CHỜ-ÁNH-SÁNG]`. Ghi bảng màu vào comment SVG.

### Bước 4. Vẽ

- Vẽ theo §1.9. Mọi phần tử nằm trong một `data-part` (`ENVIRONMENT_COMMON.md` §1.5).
- Thân cột, bát, đế là `path` hoặc hình đúng cấu tạo; `rect` chỉ cho mảng đúng là chữ nhật.
- Tuân §1.10 (không nướng ánh sáng) và §1.11 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chạy các cổng ở §2.4, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục), danh mục FE1–FE20 (§1.11) và E22–E30 (`ENVIRONMENT_COMMON.md`), ghi kết quả vào báo cáo.
- Xuất PNG, gắn Unity theo `SKILL.md` §8.

## 2.3 Công cụ đo

Dùng chung: `ENVIRONMENT_COMMON.md` §2.1. Chưa có công cụ ghép mô-đun tiền cảnh vào cảnh dựng lại và chưa có script cho FK1–FK3: làm thủ công hoặc đề xuất thêm (hỏi Art Lead).

## 2.4 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Hình từng mô-đun | `partcheck.ps1` (nếu dùng được) → IoU mask REF vs bản vẽ; không thì onion + mắt | ≥ **0.90**; mô-đun mảnh (thân cột, dây) ≥ **0.80** + nhìn bằng mắt |
| Màu nền | `partcheck.ps1` → ΔE2000 trung vị trên bản vẽ đứng riêng; đối chiếu màu cột sau | < **5**; **cùng màu** với vật cùng loại ở toa |
| Chiều sâu | FK3 | Đế đúng `y = −d`; dày hơn cột sau đúng hệ số đo; đọc là "ở gần hơn" |
| Không che gameplay | FK1 + K4 | NPC, nhãn, hover, bong bóng thoại, điểm tương tác không bị che đáng kể |
| Xuyên click | FK2 | Không collider; click/hover xuyên qua |
| Khớp xương | Prefab/scene | Không đổi xương; đối tượng ở `FG_Group`; Sorting Layer đúng (§1.9) |
| Không nướng ánh sáng, trong suốt `[CHỜ-ÁNH-SÁNG]` | K5; soát `data-light` | Không bóng đổ, nắng, highlight, blur vẽ cứng; nền trong suốt thật |
| Kích thước | K6 | PNG ≤ giới hạn; không scale không đều |
| **Liền mạch và hợp lý** | FK1–FK3 + K1, K4–K6 + danh mục FE1–FE20 và E22–E30 | 0 vật lơ lửng, 0 khe hở lộ, mọi dòng đã dò và ghi kết quả |
| Ảnh chồng lớp | Onion 50% + viền REF đè lên bản vẽ | Viền ôm sát mô-đun |
| Ảnh cạnh nhau | Mô-đun cạnh cột sau, nhân vật và ghế đã duyệt | Cùng ngôn ngữ vẽ |
| Điểm tổng | `compare.ps1` sharp/soft | **Chỉ tham khảo** |
| Checklist | Sổ bẫy BF1–BF10 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

## 2.5 Mô-đun KHÔNG có trong REF1

REF1 không có: tay vịn ngang, tiền cảnh ở các toa khác, đầu toa/khớp nối, bóng lá ở mép trái, tiền cảnh chuyển động. Không có REF thì **không tự bịa chi tiết nhận diện**.

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả; kiểm tra GDD và prefab.
2. **Lập brief** (tầng C, comment SVG): nguồn, tên mô-đun, loại, kích thước (unit), mặt phẳng sâu, vị trí, Sorting Layer, điểm bám, vùng an toàn, mô-đun đã duyệt để so cạnh (ít nhất 1).
3. **Phác 2–3 hướng** (khối, vị trí, chưa chi tiết) → user chọn một *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Vẽ** theo Phần 1.
6. **Cổng thay thế:** ghép cạnh mô-đun đã duyệt; FK1–FK3, K1, K4–K6; cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng"; Sổ bẫy.

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, ĐỀ XUẤT CHỜ ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Foreground.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.10): không bóng đổ cột, vệt nắng, highlight, blur vẽ cứng.
2. Giữ SVG chia theo `data-part`; vẽ đủ phần bị che.
3. Không tự sửa prefab/code; không đổi cấu trúc khi chưa được duyệt.
4. Không collider, không hover.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.10, §2.2 bước 2–3, §2.4 | Bóng cột lên sàn: Light 2D hay lớp riêng? Độ mờ/chiều sâu: Volume/shader hay vẽ sẵn? |
| Animation | §1.7 (parallax, fade), §1.4 | Tiền cảnh có parallax không? Cột/tay nắm có lắc theo tàu không (`fe-animation`)? |

**Đề xuất chờ Art Lead duyệt `[CHỜ-QUYẾT]`** (mỗi câu có đề xuất mặc định; skill tạm theo mặc định)

| # | Câu hỏi | Đề xuất mặc định | Chỗ ảnh hưởng |
|---|---|---|---|
| Q1 | **Đế cột tiền cảnh đặt ở đâu?** `y = 0` hay thấp hơn? (câu quan trọng nhất) | Thấp hơn: `y = −d`, d đo từ REF (~0.47 unit), một d chung cho mọi vật tiền cảnh | §1.2, §1.3, FE1–FE3 |
| Q2 | Mấy cột tiền cảnh mỗi toa, đặt ở đâu so với 12 ghế, 3 cửa, 4 cửa sổ? | Chưa đề xuất số cột; vị trí trong khoảng trống, cách điểm tương tác ≥ 0.5 unit | §1.7, §1.8 |
| Q3 | Tay nắm treo thuộc Foreground hay Environment (chung `TRAIN_STYLE.md` Q6)? | **Environment** (treo từ trần, không che gameplay) | §1.4, §1.9 |
| Q4 | Có tay vịn ngang không, dạng nào? | Chưa làm; hỏi Art Lead | §1.5, §2.5 |
| Q5 | Bóng lá/vật khung: có đưa vào game không? | **Hoãn** khỏi bản đầu | §1.6 |
| Q6 | Parallax tiền cảnh | **Không**: đứng yên trong thế giới (game chưa có code parallax) | §1.7 |
| Q7 | Fade tiền cảnh khi nhân vật đi sau? | **Không**: thiết kế cột mảnh | §1.7 |
| Q8 | Tiền cảnh ở đầu toa/khớp nối? | REF1 không có; theo §2.5 | §2.5 |
| Q9 | Tiền cảnh có khác nhau giữa các toa? | **Giống hệt** (cùng prefab) | §1.8 |
| Q10 | Thêm đối tượng Foreground vào `Carriage.prefab` thế nào? | Nhóm `FG_Group` con của toa, sửa một lần cho cả 4 toa; cần duyệt sửa prefab | §2.1 |

Giới hạn kích thước PNG: theo `TRAIN_STYLE.md` (Phần 3, Q9). Đường `y = 0`: đã chốt ở `SEAT_STYLE.md` Q11.

---

# PHỤ LỤC. SỔ BẪY (FOREGROUND)

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể nằm ở danh mục FE (§1.11) và E22–E30 (`ENVIRONMENT_COMMON.md`); Sổ bẫy này giữ lỗi ở mức quy trình.
Chưa thử vẽ Foreground nên **mọi dòng dưới đây là dự phòng**.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| BF1 | Cột tiền cảnh trông như cùng độ sâu với cột sau, hoặc đế lơ lửng/chìm | đặt đế sai đường chân, hoặc áp `y = 0` của Q11 cho tiền cảnh | §1.2; FE1–FE3; FK3 | Dự phòng |
| BF2 | Che nhân vật, NPC, nhãn, hover, bong bóng thoại | không kiểm nhiều vị trí camera; cột dày hoặc đặt sát điểm tương tác | §1.7; FK1; FE10 | Dự phòng |
| BF3 | Click ghế/NPC không ăn khi có cột phía trước | sprite tiền cảnh có collider/raycast | §1.7; FK2; FE12 | Dự phòng |
| BF4 | Nướng bóng đổ, vệt nắng, highlight, blur vào cột; đổi giờ thì lệch | chép nguyên ánh sáng của ảnh REF | §1.10; K5; soát `data-light` | Dự phòng |
| BF5 | Chép UI, nhân vật, bong bóng thoại của REF1 vào art | mask không loại trừ | §2.2 bước 2; FE17 | Dự phòng |
| BF6 | Tự thêm đối tượng vào `Carriage.prefab` hoặc sửa code khi chưa được duyệt | "làm cho xong" | §2.1 ràng buộc; hỏi user | Dự phòng |
| BF7 | Lẫn hình thoi `Diamond` debug (layer `Foreground`) với art thật khi chụp kiểm | scene test dùng chung layer | §1.9; FE13 | Dự phòng |
| BF8 | Quy tắc hoặc số liệu bị áp cứng từ REF1 ("một cột ở x ≈ 1385", "bóng lá ở góc phải", màu) | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1; §1.8; số đo ở `FOREGROUND_LOG.md` | Dự phòng |
| BF9 | Dùng số px ước lượng bằng mắt như số đo | bản nháp ghi INFERRED nhưng bị coi là quy tắc | Nguyên tắc nền 5; đo bằng `gridcrop.ps1` | Dự phòng. Bản nháp ghi cột rộng ~25 px; đo thô: thân ~13–16 px, bát/đế ~26 px |
| BF10 | Tự quyết các câu mở (số cột, parallax, bóng lá, tay vịn) như đã chốt | bỏ qua Phần 3 | Phần 3; hỏi user | Dự phòng |
