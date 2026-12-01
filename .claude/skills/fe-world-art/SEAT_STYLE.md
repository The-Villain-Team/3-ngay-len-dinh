# Seats (ghế): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `SEAT_SKILL_DRAFT.md`,
> ảnh REF1, và cấu trúc skill Characters/Train. Chưa có mô-đun ghế nào được vẽ theo skill này.
> Các ngưỡng là điểm khởi đầu; Art Lead chốt sau khi thử một cụm mẫu (§2.2).
> Số liệu game (12 ghế, bước 1.0 unit, collider 0.9 × 1.95…) là **BASELINE FOR TESTING** lấy từ code/prefab; luôn đọc lại prefab trước khi làm (§2.1).
> **Đã chốt (Art Lead, 2026-11-30):** Q1 băng liền · Q2 art ở object riêng, `Body` giữ collider và tắt hiển thị · Q10 giữ khung hover hiện tại · Q11 `y = 0` là đường chân người, đo ghế từ đáy ghế (Phần 3). Vẫn chưa thử trên sản phẩm.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc về cách dùng REF1, game và file này | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế ghế: ngôn ngữ vẽ chung, cấu tạo và tỉ lệ, băng liền, thành phần liên quan, biến thể, màu, bóng/sáng, liền mạch và hợp lý, lớp, `data-part` | Mọi mô-đun ghế |
| **Phần 2** | Làm việc với REF và với xương của game: hằng số, quy trình, công cụ, cổng kiểm tra, nhánh không có REF | Mọi mô-đun; 2.5 cho phần REF1 không có |
| **Phần 3** | Chưa chốt: ánh sáng, animation, quyết định của Art Lead | Mọi mô-đun |
| **Phụ lục** | Sổ bẫy Seats (BS) | Dò từng dòng trước khi báo xong |

**Ghế gắn chặt với toa. Đọc `ENVIRONMENT_COMMON.md` rồi `TRAIN_STYLE.md` trước.** File này kế thừa các phần sau và **không nhắc lại**, chỉ nói phần riêng của ghế:

| Kế thừa | Nội dung |
|---|---|
| `ENVIRONMENT_COMMON.md` §1.1 | Ngôn ngữ vẽ chung (không viền đen, nét trong mảnh, độ mềm cạnh, không chữ trong ảnh) |
| `ENVIRONMENT_COMMON.md` §1.2 | Bóng và sáng: không nướng ánh sáng, phân biệt viền vật liệu với viền sáng |
| `ENVIRONMENT_COMMON.md` §1.3.1 | Năm nguyên tắc liền mạch (có chỗ bám, chồng mép, vẽ đủ phần bị che, trọng lực, một kiểu nhìn) |
| `ENVIRONMENT_COMMON.md` §1.3.2 E22–E30 | Lỗi kỹ thuật vector (halo, đường cong gãy, chi tiết nhỏ, cắt mép khung, mảng rời, pivot, trong suốt, nướng ánh sáng, chữ trong ảnh) |
| `ENVIRONMENT_COMMON.md` §1.3.3 K1, K4, K5, K6 | Bài test ghép liền, đọc gameplay, nền caro, kích thước thật |
| `ENVIRONMENT_COMMON.md` §1.4, §1.5, §2.1 | Sorting Layer chung, quy ước `data-part`, công cụ đo |
| `TRAIN_STYLE.md` | Phần riêng của toa mà ghế dựa vào: bảng lưới độ cao (E3), kích thước PNG (§1.3), Sorting Layer của toa (§1.9), K2/K3 |

File đi kèm: `SEAT_LOG.md` = mô tả sơ bộ REF1 và số đo thô. **Không phải quy tắc**; khi vẽ chỉ dùng làm điểm xuất phát cho kiểm kê (phải đo lại).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI mô-đun ghế, không chứa màu/toạ độ của riêng một mô-đun | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI mô-đun | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Hồ sơ mô-đun, bảng kiểm kê, bảng màu, kích thước (unit), bảng lưới | CHỈ trong comment SVG của mô-đun đó |

Thấy mã màu hay toạ độ của một mô-đun lọt vào tầng A/B → chuyển về comment SVG (bẫy BS8).

**Thẻ trạng thái** (định nghĩa chung: `SKILL.md` §1.5): `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`, `[CHỜ-QUYẾT]` (liệt kê ở Phần 3).

---

## Nguyên tắc nền

1. **REF1 chỉ để đo và để xây/hiệu chỉnh skill, không phải khuôn.** REF1 chỉ lộ một băng ghế gần đủ và một phần băng thứ hai, ở một thời điểm, một góc máy. Mô tả sơ bộ và số đo thô: `SEAT_LOG.md`, không dùng làm quy tắc (bẫy BS8).
2. **Hai loại quy tắc, không lẫn:** ngôn ngữ vẽ chung (kế thừa từ Train: §1.1) và biến thể theo mô-đun/loại ghế (§1.5).
3. **Hai nguồn sự thật:**
   - REF quyết định **hình dáng và màu**.
   - Game (prefab, `Seat.cs`) quyết định **lưới, ID, collider, trạng thái, layer** (§2.1).
   - Hai bên lệch nhau → vị trí/kích thước theo game, hình/màu theo REF; không rõ thì hỏi user. (REF1 và prefab đang lệch về cách xếp băng ghế: `SEAT_LOG.md` §3.)
4. **Ghế và người ngồi là một cặp.** Mọi quyết định về kích thước, chiều cao, thứ tự lớp phải kiểm với nhân vật ngồi (SK2). Dáng `Sit` của nhân vật còn TBD (`SKILL.md` §2.4).
5. **Art ghế không đổi theo trạng thái.** Code hiện chỉ tô màu `Body` và bật/tắt `Passenger`, `HoverOutline`. Trạng thái (trống, có người, giữ chỗ) thể hiện bằng lớp phủ/ẩn hiện, không bằng sprite ghế khác (BS4). Vì art đặt ở object riêng (Q2), màu trạng thái trên `Body` không còn hiện trong game (dev có thể bật lại hiển thị `Body` để debug).
6. **Mốc số là khoảng tham khảo.** Số px ước lượng bằng mắt không phải số đo (BS8); mọi số dùng để vẽ phải đo bằng công cụ. Ánh sáng và animation chưa chốt (Phần 3): sprite không mang sẵn ánh sáng.

---

# PHẦN 1. QUY TẮC THIẾT KẾ GHẾ

*(Tầng A. Dùng cho mọi mô-đun ghế, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung

Kế thừa `ENVIRONMENT_COMMON.md` §1.1. Điểm riêng của ghế:
- Khối **hơi bo tròn** (lưng ghế, mép ghế, vách chắn, gối tựa): cùng một họ góc bo với cửa sổ và cửa của toa; đo từ REF.
- Ghế được phép **màu nổi** (ARTGUIDE, `fe-common`: "ghế form rõ, màu nổi") nhưng không được làm nhân vật chìm vào ghế (K4).
- Khung/chân ghế dùng họ màu xanh tím đậm như khung cửa và thanh vịn (`fe-common`).
- Không vẽ nhãn ID ghế: chữ do TMP vẽ.

## 1.2 Cấu tạo ghế và tỉ lệ

**Bộ phận (nhìn ngang, từ cạnh bên):** lưng ghế · mặt ngồi (đệm + mép trước) · đáy/hộp ghế · chân ghế · gối tựa (nếu có) · vách chắn đầu băng (nếu có) · tay vịn (nếu có).

**Mốc tỉ lệ (đo thô trên REF1, tương đối theo chiều cao nhân vật người lớn đứng ~2.47 unit; chỉ có một kiểu ghế trong REF1)**

| Thứ | Mốc | Ghi chú |
|---|---|---|
| Mặt ngồi (mép trên đệm) | ≈ 1/4 chiều cao nhân vật (~0.6 unit) | Đo **từ đáy ghế** (Q11 đã chốt, SE4) |
| Đỉnh lưng ghế | ≈ 0.55–0.57 chiều cao nhân vật (~1.4 unit) | Đo từ đáy ghế; ngay dưới đáy cửa sổ trong REF1 |
| Đỉnh đầu người lớn ngồi | ≈ 0.8 chiều cao nhân vật (~2.0 unit) | INFERRED |
| Chiều rộng một chỗ | bước **1.0 unit** (từ game) | Không đo từ REF |

Mốc chỉ để so sánh; kiểu ghế khác (ghế đơn, ghế đầu toa, hàng đối diện) lệch theo brief và REF của chúng.

**Collider không đổi.** `Body` (vùng bấm) cao 1.95 unit vì phủ cả ghế và người ngồi; art ghế (đỉnh lưng ~1.4 unit) thấp hơn khối này là **bình thường**. **Không** kéo giãn hay độn art để lấp 0.9 × 1.95 (SE3).

**Đường chân (Q11, đã chốt):** `y = 0` của game là **một đường duy nhất** = đường chân người = đáy ghế = chân tường. Đo ghế **từ đáy ghế**, rồi đặt đáy ghế lên `y = 0`. Không cộng thêm khoảng lệch ~0.1 unit giữa "chỗ tường gặp sàn" và "đế giày người đứng" trong REF1: đó là phối cảnh của tranh, không mang vào game (`SEAT_LOG.md` §2.2).

## 1.3 Băng liền (đã chốt Q1)

Game có 12 ghế mỗi toa, nhóm **2 + 4 + 4 + 2**, bước 1.0 unit giữa hai ghế liền nhau; hover và chọn chạy **theo từng chỗ** (0.9 unit). **Đã chốt:** vẽ **băng liền theo nhóm**, không vẽ từng chỗ.

**Sprite băng:** một sprite cho mỗi nhóm ghế, hai kiểu:
- **Băng 2 chỗ** (≈ 2.0 unit rộng): nhóm 01–02 và 11–12.
- **Băng 4 chỗ** (≈ 4.0 unit rộng): nhóm 03–06 và 07–10 (dùng một sprite cho cả hai nếu hai nhóm giống nhau).
- Băng có thể rộng hơn nhóm ghế một đoạn nếu có vách chắn ở đầu (ghi vào bảng lưới). Tâm và độ rộng từng băng: bảng suy ra ở §2.1.

**Vì sao băng liền:** REF1 là băng dài liền, gối tựa cách nhau ~2.5 unit chứ không theo bước 1.0; ít file và không có khe nối; vùng bấm vẫn chạy theo từng chỗ nên không bị ảnh hưởng.

**Quy tắc:**
1. Băng khớp nhóm **2 + 4 + 4 + 2** và vị trí x của ghế; đọc từ prefab (§2.1), không đoán.
2. **Gối tựa và vách chắn vẽ trong sprite băng** (mặc định). Tách thành mô-đun riêng chỉ khi cần nhiều biến thể (Q9); không nhân theo từng chỗ.
3. **Không có đường chia giữa các chỗ** nếu REF không có (SE2). Đệm là một dải liền.
4. Phần ghế bị người ngồi che (lưng ghế sau người, mặt ngồi dưới đùi) vẫn **vẽ đủ** vì ghế có thể trống (`ENVIRONMENT_COMMON.md` §1.3.1 nguyên tắc 3).
5. **Pivot:** **Bottom Center tại tâm nhóm ghế**, đáy băng nằm trên `y = 0` *(đề xuất, đã duyệt; khác mặc định Center của `FRONTEND_GUIDE` §4 vì có lý do chạm sàn)*.
6. **Kích thước:** băng 4 chỗ ≈ 4.0 × 370 ≈ 1480 px rộng (+ lề), thấp hơn xa giới hạn đề xuất 4096 px (`TRAIN_STYLE.md` §1.3).
7. **Tên file đề xuất:** `SEAT_Bench_Two`, `SEAT_Bench_Four` (`FRONTEND_GUIDE` §3). Hai băng 2 chỗ ở hai đầu toa dùng chung một sprite (lật ngang) hay hai sprite riêng: Q7.
8. **Art đặt ở object riêng, không đặt vào `Body`** (Q2, đã chốt): xem §1.4.

## 1.4 Thành phần liên quan và ai vẽ

| Thành phần | Đối tượng game | Thuộc skill nào | Ràng buộc |
|---|---|---|---|
| **Thân ghế (băng)** (lưng, mặt ngồi, đáy, chân) | Object **mới** `SeatBand_<nhóm>` (cha: toa; ví dụ `SeatBand_03_06`) | **Skill này** | Art đặt ở đây, **không** đặt vào `Body` (Q2). `Body` giữ nguyên collider 0.9 × 1.95 và **tắt hiển thị SpriteRenderer**. Cần sửa prefab nhỏ: báo user thay đổi cụ thể trước khi lưu |
| **Gối tựa lưng** | trong sprite băng (mặc định) | **Skill này** | Tách riêng chỉ khi cần biến thể (Q9) |
| **Vách chắn đầu băng** | trong sprite băng (mặc định) | **Skill này** | Nối băng, không che người ngồi (SE8) |
| **Viền hover ghế trống** | `Seat_nn/HoverOutline` (1.06 × 2.09 unit, mặc định tắt) | `fe-lighting-fx` (InteractionFX) | Q10 đã chốt: giữ khung hình chữ nhật hiện tại cho bản thử (lớn hơn art ghế thấp hơn, và cho thấy chỗ người sẽ ngồi). Skill này chỉ kiểm khung hiển thị đúng khi `Body` bị tắt (SE14); sửa khung thuộc `fe-lighting-fx` |
| **Bóng hành khách nền** | `Seat_nn/Passenger` (0.66 × 2.45 unit, mặc định tắt) | Dùng chung với Characters/đám đông | Chỉ là bóng, không hover, không tương tác (`SeatSetupKind.BackgroundNpc`); kích thước và kiểu TBD (Q5) |
| **Ghế trang trí** (hàng đối diện) | `Decorative_01..12` (0.9 × 0.65 unit, y = −0.675 so với toa) | **Skill này** | Không có script `Seat`, không tương tác (DL-201); REF1 không có (§2.5, Q6) |
| **Người ngồi** | NPC cốt truyện là object riêng ở `SeatAnchor`; người chơi theo `PlayerPose` | Characters (dáng `Sit`, TBD) | Luôn vẽ **trước** thân ghế (layer Characters) |
| **Nhãn ID/trạng thái** | `Label` (TMP) | Code | Không chữ trong ảnh |

## 1.5 Biến thể giữa các mô-đun ghế

Khi lập hồ sơ mô-đun, xét từng dòng. Ngôn ngữ vẽ chung **không đổi**.

| Yếu tố | Cần xét | Hướng điều chỉnh |
|---|---|---|
| **Loại** | ghế ngồi được · ghế trang trí · bóng hành khách | Ba loại khác hẳn nhau về kích thước, layer, mức chi tiết (§1.4) |
| **Vị trí** | giữa băng · đầu băng · cặp ở đầu toa (01–02, 11–12) | Đầu băng/đầu toa có thể có vách chắn riêng; REF1 không có đầu toa (§2.5) `[CHỜ-QUYẾT]` |
| **Trạng thái** | trống · có người chơi · NPC · hành khách nền · giữ chỗ | **Không** đổi sprite theo trạng thái (Nguyên tắc nền 5); dùng lớp phủ/ẩn hiện |
| **Toa** | T1–T4 dùng cùng prefab | Art làm một lần; khác nhau giữa các toa chỉ khi Art Lead duyệt (màu vải, trang trí) `[CHỜ-QUYẾT]` |
| **Kiểu ghế** | băng dài · ghế đơn | Mỗi kiểu một brief riêng; không nhân bản một kiểu cho mọi vị trí |
| **Giờ trong ngày** | sáng · chiều · tối | **Không** vẽ biến thể theo giờ trong sprite `[CHỜ-ÁNH-SÁNG]` |

## 1.6 Màu

- **Vật liệu nhất quán:** vải ghế, gối tựa, khung/chân mỗi thứ một họ màu, giống nhau ở mọi mô-đun ghế và nhất quán với toa. Bảng màu định hướng ở `fe-common`.
- **Ghế REF1 có hai trạng thái màu:** dưới nắng (ngả san hô/cam) và trong bóng (đỏ đậm tím). Cả hai là ánh sáng cảnh. Đo cả hai; **màu nền lấy ở vùng không nắng**; ghi riêng vùng nắng để đối chiếu khi chốt ánh sáng `[CHỜ-ÁNH-SÁNG]`.
- **Màu debug của code (Q2 đã chốt):** `Body.color` bị code nhân màu theo trạng thái (trống xanh xám, người chơi xanh lá, NPC xám, giữ chỗ vàng). Art **không** nằm trên `Body` nên không bị nhuộm; `Body` bị tắt hiển thị nên màu trạng thái không hiện trong game (dev bật lại hiển thị `Body` khi cần debug). Art thiết kế ở `color` trắng. **Không tự sửa code**; trước khi gắn, kiểm `Seat.cs` không bật lại hiển thị `Body` (§2.1).
- Không chép màu từ mô-đun khác (bẫy BS8); mỗi mô-đun đo riêng.

## 1.7 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `ENVIRONMENT_COMMON.md` §1.2. Điểm riêng của ghế:

**KHÔNG vẽ vào sprite ghế**
- Nắng san hô/cam trên ghế, vệt sáng, viền sáng do nắng.
- Bóng đổ của người ngồi, đùi, chân lên ghế/sàn; bóng đổ của vách chắn lên mặt ghế.

**ĐƯỢC vẽ (khác màu theo cấu trúc)**
1. Đáy/hộp và chân ghế tối hơn mặt ghế (vật liệu và mặt khuất theo cấu trúc).
2. Gờ, rãnh giữa lưng và mặt ngồi, đường may: nét mảnh.
3. Viền vật liệu (nẹp, mép đệm).

**CHỜ CHỐT:** bóng hắt hẹp dưới gối tựa hoặc dưới mép đệm (làm tối thiểu, gắn `data-light="baked"`).

## 1.8 Liền mạch và hợp lý (tránh lỗi)

Kế thừa `ENVIRONMENT_COMMON.md` §1.3.1 (năm nguyên tắc) và §1.3.2 E22–E30 (lỗi kỹ thuật vector). Dưới đây là phần riêng của ghế.
Mã **SE1–SE20**. Báo cáo cuối ghi đã dò SE nào, SE nào không áp dụng.

**Lưới, xương và đường sàn**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| SE1 | Băng lệch nhóm 2 + 4 + 4 + 2 hoặc lệch tâm nhóm; chỗ ngồi không nằm đúng trên băng | Đọc vị trí x của 12 ghế từ prefab; SK1 overlay; vẽ không đổi số lượng |
| SE2 | Băng bị ngắt thành "từng chỗ" trong khi REF là băng liền: đường chia, đệm giống hệt từng chỗ theo bước 1.0 nên lộ lặp máy móc | Đệm là một dải liền; chỉ vẽ đường chia nếu REF có; chi tiết nhỏ không lặp đều theo bước ghế |
| SE3 | Kéo giãn hoặc độn art cho vừa collider 0.9 × 1.95; đổi collider cho vừa art | Collider giữ nguyên; art thấp hơn collider là bình thường (§1.2) |
| SE4 | Ghế lơ lửng hoặc chìm: đáy băng không nằm đúng `y = 0`, hoặc cộng thêm ~0.1 unit lệch giữa "tường–sàn" và "đế giày đứng" của REF1 | Đo độ cao ghế **từ đáy ghế**, đặt đáy băng lên `y = 0` (Q11 đã chốt); SK2 |
| SE5 | Ghế không khớp cửa sổ/tường phía sau (lưng ghế chồng vào cửa sổ, hoặc hở một dải) | Dùng bảng lưới độ cao của Train (`TRAIN_STYLE.md` E3): đỉnh lưng ghế dưới đáy cửa sổ |

**Cấu trúc và vật lý**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| SE6 | Ghế sai cấu tạo: tựa lưng không nối mặt ngồi; mặt ngồi lơ lửng không có đáy/hộp; đáy/chân không chạm sàn | Mặt ngồi nằm trên đáy/khung; khung chạm sàn; tựa–mặt ngồi liền một khối |
| SE7 | Gối tựa lơ lửng, nhô khỏi lưng ghế, hoặc sát mép | Nằm trọn trên lưng ghế, có lề, chồng mép 2–3 px (kế thừa nguyên tắc 2) |
| SE8 | Vách chắn hở khỏi băng ghế, hoặc đè lên chỗ ngồi / che người ngồi | Nối băng; không che chỗ ngồi; chiều cao theo REF/brief |
| SE9 | Mặt ngồi sai độ dày/độ nhô: quá mỏng, quá dày, mép trước sai | Bám đo; kiểm SK2 với nhân vật ngồi |
| SE10 | Tỉ lệ ghế–người sai: người ngồi như đứng trên ghế hoặc chìm vào ghế; đùi không đặt trên mặt ghế; chân không chạm sàn | SK2: ghép nhân vật ngồi đã duyệt tại `SeatAnchor` |
| SE11 | Hai băng giống hệt từng chi tiết nhỏ (vết, nếp) nên lộ lặp | Băng chỉ có nền đồng nhất; chi tiết riêng làm mô-đun trang trí |

**Lớp và gameplay**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| SE12 | Sai thứ tự lớp: thân ghế (Environment) che người ngồi (Characters), hoặc `Passenger` đè sai | Theo §1.9; SK2 |
| SE13 | Lưng ghế/gối tựa/vách chắn che đầu, vai người ngồi hoặc nhãn | Đối chiếu độ cao với nhân vật ngồi (SK2); gối tựa thấp hơn vai |
| SE14 | Ghế trống không đọc được là "bấm được": lẫn vào nền; hoặc khung hover hiện sai khi `Body` bị tắt hiển thị (ví dụ lộ thành khối đặc sau art) | SK3; kiểm hover với `Body` đã tắt; khung sai → hỏi user (thuộc `fe-lighting-fx`, Q10) |
| SE15 | Vùng bấm lệch art: người chơi thấy ghế ở chỗ này nhưng bấm được chỗ khác | SK1 overlay collider lên art; khoảng lệch lớn → hỏi, không tự đổi collider |
| SE16 | Vẽ theo trạng thái trong sprite (ghế có người, giữ chỗ) | Nguyên tắc nền 5; dùng lớp phủ/ẩn hiện; cần sprite trạng thái → xin duyệt sửa code nhỏ |
| SE17 | Art vô tình đặt vào `Body` (hoặc `Body` bật lại hiển thị) nên bị màu debug nhuộm | Art ở object riêng (Q2); `Body` tắt hiển thị; kiểm SK1/K5 với màu debug đang bật |
| SE18 | Chép người ngồi, điện thoại, UI, bong bóng thoại từ REF1 vào art ghế | Mask REF loại trừ (§2.2 bước 2) |

**Hành khách nền và ghế trang trí**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| SE19 | Bóng hành khách nền: dùng khung người đứng (0.66 × 2.45) cho người ngồi; kiểu khác ngôn ngữ nhân vật | Kích thước theo dáng ngồi; cùng ngôn ngữ vẽ với nhân vật; chờ Q5 |
| SE20 | Ghế trang trí vẽ chi tiết và tương phản như ghế ngồi được nên người chơi tưởng bấm được | Ít chi tiết, tương phản thấp hơn; REF1 không có nên theo §2.5 |

### 1.8.1 Bài test riêng của ghế

Dùng K1, K4, K5, K6 của `ENVIRONMENT_COMMON.md` §1.3.3 và thêm 3 bài:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| SK1 | **Overlay xương ghế** | Vẽ/chụp gizmo lên art: `Body` collider 0.9 × 1.95, `SeatAnchor`, `HoverOutline`, `Passenger`; bật cả màu debug | SE1, SE3, SE15, SE17 |
| SK2 | **Ngồi thật** | Ghép nhân vật ngồi đã duyệt tại `SeatAnchor`: đùi trên mặt ghế, chân chạm sàn, lưng ghế sau người, gối tựa không che đầu/vai, thứ tự lớp. Dáng `Sit` chưa có thì dùng ảnh nhân vật ngồi ngoài repo hoặc khối tạm đúng kích thước, ghi rõ | SE4, SE9, SE10, SE12, SE13 |
| SK3 | **Ghế trống đọc được** | Làm mờ/xám ảnh cảnh, bật hover ghế trống: ghế vẫn tách khỏi nền; ghế có người không hover | SE14 |

Chưa có script cho các bài test: làm thủ công hoặc đề xuất thêm vào công cụ (`ENVIRONMENT_COMMON.md` §2.1).

## 1.9 Thứ tự lớp và Sorting Layer

Sorting Layer chung: `ENVIRONMENT_COMMON.md` §1.4 và `TRAIN_STYLE.md` §1.9. Riêng ghế (**đọc lại từ prefab**):

| Đối tượng | Sorting Layer | Order (từ prefab) |
|---|---|---|
| `SeatBand_<nhóm>` (art băng, object mới) | Environment | Đọc prefab; đặt sau người ngồi; vị trí so với `HoverOutline` xác định khi kiểm hover (SE14) |
| `Seat_nn/Body` (tắt hiển thị, giữ collider) | Environment | 3 |
| `Seat_nn/HoverOutline` | Environment | 2 |
| `Seat_nn/Passenger` | Characters | |
| `Decorative_nn` | DecorativeSeats | |
| Người ngồi (nhân vật, NPC cốt truyện) | Characters | |

**Thứ tự mặc định trong một mô-đun ghế (sau → trước):** đáy/chân → khung/hộp → lưng ghế → mặt ngồi + mép đệm → gối tựa → vách chắn. Toàn bộ nằm **sau** người ngồi (người ngồi ở layer Characters nên chân và đùi che mặt ghế). Muốn mép đệm phía trước che đùi thì phải tách ghế thành lớp sau/lớp trước `[CHỜ-QUYẾT]` (Q8).

## 1.10 Quy ước `data-part`

- Mỗi phần tử nằm trong `<g data-part="tên">` hoặc có `data-part` riêng. Tên gợi ý: `back`, `seat`, `base`, `leg`, `cushion`, `partition`, `armrest`; cùng tên được dùng nhiều lần.
- Vùng trong suốt: `data-part="ignore"`.
- Phần tử ánh sáng/bóng hắt chờ chốt (§1.7): thêm `data-light="baked"`.
- Nét không tô (stroke) phải ghi `fill="none"` **trên chính phần tử**.
- Tên `data-part` trong SVG trùng tên trong mask.

---

# PHẦN 2. LÀM VIỆC VỚI REF VÀ VỚI XƯƠNG CỦA GAME

*(Tầng B. Dùng cho mọi mô-đun.)*

Như Train, Seats có **hai nguồn** (ảnh REF và prefab/code). Bước 0 và bước 1 luôn đọc cả hai.
- Có ảnh REF cho mô-đun: làm theo 2.1 → 2.2 → 2.3 → 2.4.
- Không có (ghế đầu toa, hàng đối diện, bóng hành khách…): làm theo 2.5, rồi qua cổng thay thế ở 2.4.

## 2.1 Hằng số game và "xương" (BASELINE FOR TESTING)

**Đọc lại `Seat.cs`, `SeatSetupKind.cs`, `SeatSetupConfig.cs` và `Prefabs/Train/Carriage.prefab` trước mỗi lần làm. Khác bảng này thì tin prefab.**

| Điều | Giá trị hiện tại |
|---|---|
| Số ghế gameplay mỗi toa | **12**, ID `T<toa>-<nn>` (vd `T1-04`), số 01–12 từ trái qua phải |
| Vị trí x trong toa (unit, tâm ghế) | 01: 1.5 · 02: 2.5 · 03–06: 9.75 / 10.75 / 11.75 / 12.75 · 07–10: 19.25 / 20.25 / 21.25 / 22.25 · 11: 29.5 · 12: 30.5 |
| Nhóm | 2 + 4 + 4 + 2; **bước 1.0 unit** giữa hai ghế liền nhau |
| `Body` (sprite ghế greybox + vùng bấm) | **0.9 × 1.95 unit**, tâm ở y = 0.975 (đáy chạm sàn). **Collider cùng kích thước** |
| `HoverOutline` | 1.06 × 2.09 unit, mặc định tắt; bật khi rê chuột lên ghế **đang trống** |
| `Passenger` | 0.66 × 2.45 unit, bóng người ngồi cho hành khách nền; mặc định tắt |
| `SeatAnchor` | tại gốc ghế (0, 0): chỗ người ngồi được đặt vào |
| `Label` | chữ TMP hiện ID ghế và trạng thái (do code) |
| Ghế trang trí | 12 ô ở `DecorativeRow`: 0.9 × 0.65 unit, y = −0.675 so với toa, màu tối nửa trong suốt |
| Sorting Layer | `Body`, `HoverOutline`: Environment (order 3 và 2); `Passenger`: Characters; `Decorative_nn`: DecorativeSeats |
| Màu hiện tại | Chỉ là màu debug theo trạng thái (trống xanh xám, người chơi xanh lá, NPC xám, giữ chỗ vàng) |

**Băng ghế suy ra từ vị trí ghế** (BASELINE, đọc lại prefab; x tính theo toa, đơn vị unit):

| Nhóm | Ghế | Tâm băng | Rộng (chưa tính vách chắn) | Kiểu băng |
|---|---|---|---|---|
| `SeatBand_01_02` | 01–02 | 2.0 | 2.0 (1.0 → 3.0) | 2 chỗ |
| `SeatBand_03_06` | 03–06 | 11.25 | 4.0 (9.25 → 13.25) | 4 chỗ |
| `SeatBand_07_10` | 07–10 | 20.75 | 4.0 (18.75 → 22.75) | 4 chỗ |
| `SeatBand_11_12` | 11–12 | 30.0 | 2.0 (29.0 → 31.0) | 2 chỗ |

Khoảng trống giữa các băng (≈ 6.25, 5.5, 6.25 unit) là chỗ của cửa/lối đi. Băng thật có thể rộng hơn nếu có vách chắn: ghi vào bảng lưới.

**Luật chơi liên quan hình ảnh:**
- Ghế **chỉ click được khi trống** (BASELINE, DL-462/463), nên cần **trạng thái hover cho ghế trống**.
- Ghế có hành khách nền: người ngồi chỉ là **bóng**, không hover, không tương tác (`SeatSetupKind.BackgroundNpc`, GDD §5.2).
- Ghế có NPC cốt truyện: NPC là **object riêng** ngồi ở `SeatAnchor` (`SeatSetupKind.StoryNpc`).
- Ghế giữ chỗ (`Reserved`): trạng thái trong code, chưa rõ cần hiển thị gì (Q4).
- Người chơi bắt đầu ngồi ở **T1-04** (CONFIRMED, DL-206). Toa 1 đầy ghế; toa 2–4 mỗi toa còn một ghế trống (DL-505).

**Ràng buộc xương (đã chốt, không tự đổi):**
1. **Thay áo, giữ xương:** chỉ đổi sprite. Không đổi ID ghế, `SeatAnchor`, collider (0.9 × 1.95), vị trí x của 12 ghế, số ghế, layer `Interactable` của ghế.
2. Chỗ người ngồi = `SeatAnchor` (gốc ghế, đáy chạm sàn). Dáng `Sit` của nhân vật phải khớp điểm này.
3. Ghế dùng lại cho **cả 4 toa** (cùng prefab): art làm một lần.
4. Ghế đổi theo trạng thái **chỉ nhờ lớp phủ/ẩn hiện** (hover, bóng); nếu cần khác thì xin duyệt sửa code nhỏ (`FRONTEND_GUIDE` §4.1).
5. Cần sửa code/prefab ngoài việc đổi sprite → hỏi user trước.
6. **Art ghế đặt ở object mới `SeatBand_<nhóm>`; `Body` giữ collider và tắt hiển thị SpriteRenderer** (Q2, đã chốt). Trước khi sửa prefab: kiểm `Seat.cs` không bật lại hiển thị `Body`; báo user thay đổi cụ thể trước khi lưu.

## 2.2 Quy trình (có ảnh REF)

Tóm tắt: **Kiểm kê → Đo hình + quy đổi lưới → Mask REF → Đo màu → Vẽ → Cổng kiểm tra → Sổ bẫy.**

Nên bắt đầu bằng **một cụm mẫu chung với toa**: băng ghế 4 chỗ + vách chắn + một cửa sổ phía trên (`TRAIN_STYLE.md` §2.2), rồi gắn Unity và ghép nhân vật ngồi (SK2) trước khi nhân ra 4 toa.

### Bước 0. Kiểm kê (trước khi vẽ)

Lập bảng theo DANH MỤC CHUNG, ghi vào comment đầu SVG. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú. Điểm xuất phát: `SEAT_LOG.md` §1 (phải đo lại).

**Hồ sơ mô-đun** (đầu bảng):
- tên mô-đun, tiền tố file (`SEAT_`…), loại (băng 2 chỗ / băng 4 chỗ / ghế trang trí / bóng hành khách / gối tựa hoặc vách chắn nếu tách riêng)
- số chỗ phủ và ID ghế tương ứng; độ rộng × cao (unit); quan hệ với bước 1.0
- đối tượng prefab, Sorting Layer, pivot
- quan hệ với nhân vật ngồi (độ cao mặt ngồi, đỉnh lưng, chỗ gối tựa so với vai)
- biến thể so với mô-đun cùng loại (§1.5)

**Danh mục vật thể:**
- lưng ghế · mặt ngồi + mép đệm · đáy/hộp ghế · chân ghế
- gối tựa · vách chắn đầu băng · tay vịn (nếu có)
- (bóng hành khách) · (ghế trang trí)

Ví dụ đúng: "băng ghế dài 4 chỗ, đệm đỏ bo, chân đứng indigo ở hai đầu, vách chắn bo tròn"; sai: "ghế".
Sau khi vẽ, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.

### Bước 1. Đo hình và quy đổi lưới

- `gridcrop.ps1` (phóng to, lưới 10 px) để đọc toạ độ; không đọc từ ảnh thu nhỏ; mép mờ thì quét hàng pixel.
- **Đường y = 0 (Q11, đã chốt):** đo độ cao ghế **từ đáy ghế** (trong REF1 ≈ y 748), rồi đặt đáy ghế lên `y = 0`. Không dùng đế giày người đứng (≈ y 765) làm gốc đo ghế. Ghi đường đã dùng vào comment SVG.
- REF1 bị người ngồi che (đùi, lưng, tay) và bị nắng: phần bị che **suy từ phần cùng loại**, ghi "suy ra".
- Quy đổi sang unit (1 unit = 160.85 px REF1); lập **bảng lưới độ cao ghế** (đáy, mặt ngồi, đỉnh lưng, đỉnh gối) liên kết với bảng của Train, và **bảng bước x** đối chiếu prefab (§2.1).

### Bước 2. Mask REF (trước khi vẽ)

- `mask_<ảnh REF>.svg` trong thư mục nháp; mỗi mô-đun ở bước 0 là 1+ đa giác có `data-part`, thứ tự sau → trước.
- **Loại trừ khỏi mask** (SE18): người ngồi, điện thoại, UI, bong bóng thoại, cảnh ngoài kính, nắng/bóng đổ lên ghế `[CHỜ-ÁNH-SÁNG]`.
- Đây là phép đo, làm xong rồi mới vẽ (để IoU không bị "tự khớp").

### Bước 3. Đo màu

- `pickset.ps1`, **≥ 5 điểm** ở vùng phẳng giữa mảng cho mỗi vật liệu (vải, gối tựa, khung), lấy trung vị.
- Đo ở **vùng không nắng** cho màu nền; đo riêng vùng nắng và ghi vào comment SVG `[CHỜ-ÁNH-SÁNG]` (§1.6).
- Ghi bảng màu vào comment SVG.

### Bước 4. Vẽ

- Vẽ theo "Thứ tự lớp" (§1.9). Mọi phần tử nằm trong một `data-part` (§1.10).
- Lưng ghế, mặt ngồi, đáy, chân, gối tựa, vách chắn là `path` bám toạ độ đo và góc bo đo; `rect` chỉ cho mảng đúng là chữ nhật.
- Tuân §1.7 (không nướng ánh sáng) và §1.8 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chạy các cổng ở §2.4, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục), danh mục SE1–SE20 (§1.8) và E22–E30 (`ENVIRONMENT_COMMON.md`), ghi kết quả vào báo cáo.
- Xuất PNG, gắn Unity theo `SKILL.md` §8.

## 2.3 Công cụ đo

Dùng chung: `ENVIRONMENT_COMMON.md` §2.1 (cái nào dùng được, cái nào còn thiếu). Ghế bổ sung:
- Chưa có công cụ ghép mô-đun ghế vào cảnh dựng lại, và chưa có script cho SK1–SK3, K1, K4–K6: làm thủ công hoặc đề xuất thêm (hỏi Art Lead).
- Trong lúc chưa có: đặt PNG đã xuất đè lên REF1 (onion 50%), chụp Game view có gizmo, ghép ảnh nhân vật ngồi vào bằng tay.

## 2.4 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Hình từng mô-đun | `partcheck.ps1` (nếu dùng được) → IoU mask REF vs bản vẽ; không thì onion + mắt | ≥ **0.90**; bộ phận mảnh (nẹp, tay vịn) ≥ **0.80** + nhìn bằng mắt |
| Màu nền từng vật liệu | `partcheck.ps1` → ΔE2000 trung vị trên bản vẽ đứng riêng, đối chiếu màu đo vùng không nắng | < **5** |
| Khớp lưới và xương | SK1 + bảng bước x (§2.1) | Mọi mô-đun khớp `SeatAnchor`, bước 1.0, nhóm 2 + 4 + 4 + 2; collider/ID/số ghế không đổi |
| Ngồi thật | SK2 | Đùi trên mặt ghế, chân chạm sàn, thứ tự lớp đúng, gối tựa không che đầu/vai |
| Ghế trống đọc được | SK3 | Ghế trống tách khỏi nền; hover khớp; ghế có người không hover |
| Ghép liền | K1 (`ENVIRONMENT_COMMON.md`) | Không thấy khe, không lộ lặp ở kích thước thật |
| Đọc gameplay | K4 (`ENVIRONMENT_COMMON.md`) | Nhân vật ngồi và nhãn không bị che hay chìm |
| Không nướng ánh sáng, trong suốt `[CHỜ-ÁNH-SÁNG]` | K5 (`ENVIRONMENT_COMMON.md`); soát `data-light`; kiểm với màu debug bật | Không nắng, bóng đổ, viền sáng trong sprite; phần tử `data-light="baked"` đã ghi lý do |
| Kích thước | K6 (`ENVIRONMENT_COMMON.md`) | Mỗi PNG ≤ giới hạn; chi tiết đọc được ở kích thước thật |
| **Liền mạch và hợp lý** | SK1–SK3 + K1, K4–K6 + danh mục SE1–SE20 và E22–E30 | 0 bộ phận lơ lửng, 0 khe hở lộ, mọi dòng đã dò và ghi kết quả |
| Lượng bóng `[CHỜ-ÁNH-SÁNG]` | `partcheck.ps1` cột `dark%R / dark%M` | Bóng cấu trúc ≤ ~30% mảng; bóng do ánh sáng không tính |
| Ảnh chồng lớp | Onion 50% + viền REF đè lên bản vẽ | Viền ôm sát mọi mô-đun |
| Ảnh cạnh nhau | Mô-đun cạnh nhân vật và mô-đun toa đã duyệt, ×2–4 | Cùng ngôn ngữ vẽ (nét, độ mềm, độ bão hoà) |
| Điểm tổng | `compare.ps1` sharp/soft | **Chỉ tham khảo**, không dùng để báo đạt |
| Checklist | Sổ bẫy BS1–BS10 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

## 2.5 Mô-đun KHÔNG có trong REF1

REF1 không có: ghế ở đầu toa, ghế trống nhìn thế nào so với ghế có người, hàng ghế đối diện, ghế nhìn từ phía sau, ghế khi người chơi vừa đứng dậy, bóng hành khách nền, ghế giữ chỗ. Không có REF thì **không tự bịa chi tiết nhận diện**.

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả; kiểm tra GDD và prefab cho kích thước, vị trí có sẵn.
2. **Lập brief** (tầng C, comment SVG): nguồn (ảnh / mô tả của user / GDD / prefab), tên mô-đun, loại, kích thước (unit), đối tượng prefab, Sorting Layer, điểm bám, quan hệ với nhân vật ngồi, mô-đun đã duyệt để so cạnh (ít nhất 1).
3. **Phác 2–3 hướng** (khối, silhouette, chưa chi tiết) → user chọn một trước khi vẽ chi tiết *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Vẽ** theo Phần 1; không có mask nên không có bước đo hình/màu từ REF.
6. **Cổng thay thế** (thay cho IoU/ΔE/onion):
   - Ghép cạnh ≥ 1 mô-đun ghế/toa đã duyệt để so ngôn ngữ vẽ, độ bão hoà, độ dày nét.
   - SK1–SK3, K1, K4, K5, K6.
   - Cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng".
   - Sổ bẫy.

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, QUYẾT ĐỊNH CỦA ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Seats.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.7), đặc biệt nắng san hô và bóng đổ trên ghế của REF1.
2. Giữ SVG chia theo `data-part` (§1.10); vẽ đủ phần bị che.
3. Không đổi collider, ID, `SeatAnchor`, cấu trúc prefab, và không tự sửa màu debug trong code.
4. Không tách layer, không xuất nhiều PNG cho một ghế khi chưa được duyệt.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.6, §1.7, §2.2 bước 2–3, §2.4 (không nướng ánh sáng, lượng bóng) | Màu đo có khử ánh sáng REF không? Bóng của người ngồi lên ghế/sàn: sprite riêng hay Light 2D? |
| Animation | §1.8 (kế thừa nguyên tắc 3), §1.9 | Người chơi ngồi xuống/đứng dậy (`PlayerPose`: Sitting / StandingUp / Standing) có cần frame chuyển cảnh hay lớp trước/sau ghế không (`fe-animation`)? |

**Đã chốt (Art Lead, 2026-11-30)**

| # | Quyết định | Chỗ áp dụng |
|---|---|---|
| Q1 | **Băng liền** theo nhóm (băng 2 chỗ và băng 4 chỗ), không vẽ từng chỗ | §1.3 |
| Q2 | **Cách B:** art ghế đặt ở object riêng `SeatBand_<nhóm>`; `Body` giữ nguyên collider và **tắt hiển thị SpriteRenderer**; không sửa code. Khi sửa prefab, báo user thay đổi cụ thể trước khi lưu | §1.4, §1.6, §2.1, SE17, `SKILL.md` §8.5 |
| Q10 | **Giữ khung hover hiện tại** (hình chữ nhật 1.06 × 2.09) cho bản thử; sửa khung thuộc `fe-lighting-fx`. Skill này chỉ kiểm khung hiển thị đúng khi `Body` tắt | §1.4, SE14 |
| Q11 | **`y = 0` là một đường duy nhất = đường chân người.** Đáy ghế, chân tường, mép sàn của toa nằm trên đường này. Đo ghế từ đáy ghế; khoảng lệch ~0.1 unit trong REF1 là phối cảnh tranh, không mang vào game. Áp dụng chung cho Train và Characters | §1.2, SE4, §2.2 bước 1, `SKILL.md` §1.2, `TRAIN_STYLE.md` §1.2 |

**Còn mở `[CHỜ-QUYẾT]`** (cần trước khi viết skill chính thức)

| # | Câu hỏi | Chỗ ảnh hưởng |
|---|---|---|
| Q3 | Ghế trống và ghế có người nhìn có khác nhau không? Ghế trống chỉ cần viền hover, hay còn gì nữa? | §1.5, SE14 |
| Q4 | Ghế giữ chỗ (`Reserved`) có cần dấu hiệu nhìn thấy không (túi, áo)? Hiện chỉ tô vàng debug | §2.1 |
| Q5 | Bóng hành khách nền: kích thước (hiện 0.66 × 2.45 là cao bằng người **đứng**), kiểu (silhouette phẳng hay người đơn giản), khác nhau giữa các hành khách không? Liên quan NPC đám đông (`StorySystemsHost`, đang xám cứng) | §1.4, SE19 |
| Q6 | Ghế trang trí hàng đối diện: greybox đặt thấp (y = −0.675), REF1 không có. Vẽ thế nào, có thấy được không, hay chỉ thấy lưng ghế ở mép dưới màn hình? | §1.4, §2.5, SE20 |
| Q7 | Ghế đầu toa (01–02, 11–12): vách chắn và hình dạng khác băng giữa không? Hai băng 2 chỗ ở hai đầu dùng chung một sprite lật ngang hay hai sprite riêng? | §1.5, §2.5 |
| Q8 | Mép đệm phía trước có cần che đùi người ngồi (tách ghế thành lớp sau/trước) không? | §1.9 |
| Q9 | Các toa giống hệt hay đổi màu vải ghế? Bao nhiêu biến thể ghế (ARTGUIDE chỉ nói ghế "màu nổi")? | §1.5 |
| Q12 | **Layout:** REF1 cho thấy hai băng ghế liền nhau (có khe/vách ở giữa), còn prefab đặt hai băng 03–06 và 07–10 cách 6.5 unit. Xác nhận layout lấy từ prefab; REF1 không phải bản đồ vị trí | Nguyên tắc nền 3, `SEAT_LOG.md` §3 |

Giới hạn kích thước PNG: theo Train (`TRAIN_STYLE.md` Phần 3, Q9).
**Liên quan skill khác:** dáng `Sit` của nhân vật (pivot, điểm ngồi) còn TBD (`SKILL.md` §2.4); ghế và dáng `Sit` phải được chốt cùng nhau.

---

# PHỤ LỤC. SỔ BẪY (SEATS)

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể nằm ở danh mục SE (§1.8) và E22–E30 (`ENVIRONMENT_COMMON.md`); Sổ bẫy này giữ lỗi ở mức quy trình.
Chưa thử vẽ Seats nên **mọi dòng dưới đây là dự phòng** (xây từ bản nháp và kinh nghiệm Characters/Train), chưa gặp thực tế.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| BS1 | Vẽ cả hàng ghế (hoặc cả toa) thành một ảnh, không theo nhóm 2 + 4 + 4 + 2 | chép REF1 như một bức tranh | Nguyên tắc nền 1; §1.3 (băng theo nhóm); SE1, SE2 | Dự phòng |
| BS2 | Nướng nắng san hô, bóng người ngồi vào ghế; đổi giờ thì lệch | chép nguyên ánh sáng của ảnh REF | §1.7; K5; soát `data-light` | Dự phòng |
| BS3 | Đổi collider/ID/vị trí hoặc kéo giãn art cho vừa nhau | "sửa cho vừa art" | §1.2; §2.1 ràng buộc; hỏi user | Dự phòng |
| BS4 | Ghế đổi sprite theo trạng thái (có người, giữ chỗ) | bỏ qua cách code hiện xử lý trạng thái | Nguyên tắc nền 5; SE16 | Dự phòng |
| BS5 | Art bị nhuộm màu vì đặt vào `Body` | màu debug của code nhân lên `Body.color` | §1.6; SE17; art ở object riêng (Q2); SK1 với màu debug bật | Dự phòng |
| BS6 | Chép người ngồi, điện thoại, UI, bong bóng thoại của REF1 vào art ghế | mask không loại trừ | §2.2 bước 2; SE18 | Dự phòng |
| BS7 | Ghế lệch ~0.1 unit so với sàn hoặc so với chân người ngồi | đo độ cao từ đế giày người đứng, hoặc đáy ghế không ở `y = 0` | §2.2 bước 1; SE4; Q11 (đáy ghế = `y = 0`) | Dự phòng. Đo thô: đáy ghế y ≈ 748, đế giày đứng y ≈ 765 |
| BS8 | Quy tắc hoặc số liệu bị áp cứng từ REF1 ("băng 4 chỗ", "hai gối tựa", màu đỏ, số px ước lượng bằng mắt) cho mọi ghế | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1, 6; §1.5; số đo ở `SEAT_LOG.md` | Dự phòng. Bản nháp từng suy "mỗi gối tựa ứng một chỗ"; đo thô cho thấy gối tựa cách ~2.5 unit |
| BS9 | Ghế đẹp nhưng người ngồi lệch (đùi không trên mặt ghế, chân lơ lửng) | dáng `Sit` chưa có nên không ghép thử | SK2 (dùng ảnh/khối tạm ghi rõ) | Dự phòng |
| BS10 | Gối tựa/vách chắn che người ngồi hoặc nhãn | không kiểm với nhân vật ngồi | SE13; SK2; K4 | Dự phòng |
