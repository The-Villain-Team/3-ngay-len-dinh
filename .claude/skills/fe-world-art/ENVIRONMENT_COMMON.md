# Environment: quy tắc chung cho WorldArt môi trường

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Tách ra từ `TRAIN_STYLE.md` khi có thành phần môi trường thứ ba
> (Foreground), theo ghi chú trong `SKILL.md`. Nội dung giữ nguyên ý, chỉ viết lại cho dùng chung; **mã lỗi E22–E30 và bài test K1, K4, K5, K6 giữ nguyên số** để các file khác không phải đánh số lại.
>
> **Cập nhật 2026-12-03 (DL-532, DL-533, DL-534):** ChatGPT vẽ môi trường từ prompt Claude viết (`fe-common/PROMPT_GUIDE.md`); Claude chấm ảnh PNG
> (mã KT1–KT8 / PC1–PC6 ở `PROMPT_GUIDE.md` §4, bẫy GB1–GB12 ở §8), yêu cầu sửa, hậu xử lý và gắn Unity. Mọi quy tắc ở đây dùng để **viết prompt hoặc chấm bằng mắt**.
> Phần dự phòng vẽ SVG đã bỏ theo user (DL-534), còn trong lịch sử Git: §1.5 (quy ước `data-part`), Phần 2 (công cụ đo chung, §2.1),
> giá trị blur, ghi chú "comment SVG". Số mục và mã còn lại giữ nguyên, nên có chỗ trống.
> Môi trường trong toa **chưa có mẫu prompt đã thử**; khối mô tả đề xuất ở `PROMPT_GUIDE.md` §2.1 "Môi trường trong toa" (dạng B: một mô-đun một ảnh, nền xám nhạt).
> REF: `ArtSource/_Reference/REF.png`.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền chung** | 5 nguyên tắc về REF1, game, mô-đun, số đo, ánh sáng | Đọc trước tiên |
| **Phần 1** | Quy tắc chung: ngôn ngữ vẽ, bóng/sáng, liền mạch (5 nguyên tắc, lỗi kỹ thuật ảnh E22–E30, bài test chung), Sorting Layer | Mọi thành phần môi trường |

**Ai kế thừa file này:**

| Thành phần | File quy tắc riêng | Quan hệ |
|---|---|---|
| Train (toa tàu) | `TRAIN_STYLE.md` | Kế thừa toàn bộ; giữ phần riêng của toa |
| Seats (ghế) | `SEAT_STYLE.md` | Kế thừa; giữ phần riêng của ghế |
| Foreground (tiền cảnh) | `FOREGROUND_STYLE.md` | Kế thừa; giữ phần riêng của tiền cảnh |
| Backgrounds (cảnh ngoài cửa sổ) | `BACKGROUND_STYLE.md` | Kế thừa; giữ phần riêng (độ sâu, độ phủ, bầu trời/giờ, parallax). Có ngoại lệ có kiểm soát cho bầu trời ở §1.2 |
| InvestigateSpots | `INVESTIGATE_STYLE.md` | **Không kế thừa file này**: là chi tiết trên người NPC, kế thừa `CHARACTER_STYLE.md` (dữ liệu nguồn là JSON) |

**Thứ tự đọc:** file này → file quy tắc riêng của thành phần (nó trỏ ngược về đây cho phần dùng chung). Nhân vật và InvestigateSpots không dùng file này (xem `CHARACTER_STYLE.md`, `INVESTIGATE_STYLE.md`), nhưng cùng ngôn ngữ vẽ (§1.1).

**Thẻ trạng thái** (định nghĩa chung: `SKILL.md` §1.5): `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`, `[CHỜ-QUYẾT]`.

---

## Nguyên tắc nền chung

1. **REF là khuôn phong cách (DL-533); số đo REF1 không phải quy tắc.** REF1 chỉ lộ một góc nhỏ của cảnh (khoảng 1/3 một toa), ở một thời điểm, một góc máy. Số đo và mô tả REF1 nằm ở file `*_LOG.md` của từng thành phần, không dùng làm quy tắc.
2. **Hai nguồn sự thật:**
   - REF quyết định **hình dáng và màu**.
   - Game (prefab, scene, code) quyết định **lưới, vị trí, số lượng, ID, collider, layer**.
   - Hai bên lệch nhau → vị trí/kích thước theo game, hình/màu theo REF; không rõ thì hỏi user.
3. **Mô-đun, không phải bức tranh.** Không vẽ cả cảnh như một ảnh liền. Từng mô-đun có hồ sơ riêng.
   Với ChatGPT: **một mô-đun một ảnh** (dạng B trong `PROMPT_GUIDE.md` §2.2), đính REF + ảnh mô-đun đã duyệt cùng họ để giữ góc bo, màu, độ dày nét.
   Ngoại lệ: cảnh ngoài cửa sổ mặc định là **một panorama** (`BACKGROUND_STYLE.md` §1.2).
4. **Mốc số là khoảng tham khảo.** Số px ước lượng bằng mắt không phải số đo. Kích thước và vị trí trong game lấy từ prefab/scene, không lấy từ REF.
5. **Ánh sáng và animation chưa chốt** (`SKILL.md` §1.5): sprite không mang sẵn ánh sáng (§1.2).

---

# PHẦN 1. QUY TẮC CHUNG

*(Tầng A. Dùng cho mọi thành phần môi trường, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung (đồng bộ với nhân vật)

**Nhìn từ REF (DL-533: REF thắng chữ khi lệch).** Môi trường trong REF **mềm, hơi "painterly"** hơn nhân vật: mảng màu lớn có chuyển sắc rất nhẹ, góc bo tròn to,
nét viền mảnh cùng tông (không đen), ít chi tiết nhỏ. Nhân vật thì phẳng hơn (cel-shading mềm). Bảng màu toa: tường tím nhạt (lavender-periwinkle), khung cửa
tím chàm đậm bo tròn, đệm ghế đỏ san hô với gối tựa be ấm, cột vịn xám tím nhạt.

**Câu prompt:** dùng khối "Môi trường trong toa" ở `PROMPT_GUIDE.md` §2.1 (chưa thử). Các quy tắc dưới đây vẫn đúng để **chấm**; khi prompt chỉ tả **cái thấy được**,
không dán nguyên các gạch đầu dòng này vào prompt.

**Hình khối**
- Khối rõ, hơi bo tròn, ít chi tiết thừa (ARTGUIDE, tóm tắt ở `fe-common`).
- Cùng một họ góc bo cho cùng họ vật thể: đo từ REF, không mỗi mô-đun một bán kính.
- Thiết kế **modular**.

**Nét và viền**
- Không viền đen; tách mảng bằng **khác màu**.
- Nét trong (khe, rãnh, gờ, nẹp) mảnh, màu = base đậm/nhạt hơn một chút. Độ dày nét: cùng mức với nhân vật khi đặt cạnh nhau (con số chốt khi thử, TBD).

**Làm mềm cạnh**
- Môi trường và nhân vật phải cùng "độ mềm" khi đặt cạnh nhau. Chấm bằng mắt: đặt ảnh mô-đun cạnh nhân vật đã duyệt, so với REF.

**Mức chi tiết**
- Mảng màu **phẳng** là chính. Không texture ảnh chụp, không gradient trên từng chi tiết (`fe-common`).
- Nền có ít chi tiết hơn nhân vật; chi tiết nào cũng phải đọc được ở kích thước hiển thị thật (E24).
- Nền **không cạnh tranh** với nhân vật và điểm tương tác (E19, K4).

**Chữ**
- **Không chữ trong ảnh.** Chữ do code/TMP vẽ (E30).

## 1.2 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Ánh sáng dự kiến do Unity đảm nhận nên **sprite không được mang sẵn ánh sáng**. REF1 có nắng chéo đậm, nên quy tắc này đặc biệt quan trọng với môi trường.

**Trong prompt ChatGPT:** dòng ánh sáng trung tính ở `PROMPT_GUIDE.md` §2.3, cộng thêm cho môi trường trong toa:
"Do NOT copy the sunlight patches, light rays or shadows from image 1". Ảnh ra sẽ phẳng và "kém hồn" hơn REF: **đúng ý đồ**, phần nắng do `fe-lighting-fx`.

**KHÔNG vẽ vào sprite**
- Nắng chéo / mảng nắng trên sàn, cửa, ghế, tường, cột, và các vệt sáng của chúng.
- Viền sáng do nắng, phản chiếu/highlight trên kính hoặc kim loại.
- Bóng đổ của người, ghế, cột, tay nắm lên sàn/tường; bóng hắt của khung cửa sổ.
- Ánh màu của nguồn cụ thể (nắng, đèn).
- Chuyển sắc sáng–tối giả; biến thể tông theo giờ.
- Nếu REF có những thứ này: không đưa vào sprite (prompt nói rõ không vẽ; ảnh có thì yêu cầu sửa), ghi vào báo cáo để `fe-lighting-fx` xử lý sau.

**ĐƯỢC vẽ (khác màu theo cấu trúc, không phụ thuộc hướng sáng)**
1. **Mặt khuất/mặt dưới theo cấu trúc:** chân và đáy tối hơn mặt trên; phần lõm giữa khung và tường.
2. **Gờ, rãnh, khe, nẹp:** nét mảnh.
3. **Viền vật liệu:** nẹp/viền của khung là một phần vật liệu.

**Phân biệt "viền vật liệu" với "viền sáng":** nếu hết nắng mà viền vẫn còn thì là vật liệu (vẽ); nếu mất thì là ánh sáng (không vẽ).

**CHỜ CHỐT (chấp nhận tối thiểu, ghi vào báo cáo để sau này gỡ được)**
- Bóng hắt hẹp dưới vật nhô (dưới gờ, dưới gối tựa, dưới thanh đèn): chỉ chấp nhận khi thật cần để đọc hình khối.
- Tông chung "trung tính-ấm" của vật liệu so với màu trong REF (REF đã nhuốm ánh sáng cảnh).
- So màu: **lấy vùng không nắng của REF làm màu nền**; màu vùng nắng chỉ ghi vào báo cáo để đối chiếu khi chốt ánh sáng.

Cách tạo nắng chéo trong game (Light 2D + cookie, hay sprite "mảng nắng" chồng lên): `[CHỜ-QUYẾT]`, xem `TRAIN_STYLE.md` Phần 3 (Q1).

**Ngoại lệ có kiểm soát cho cảnh ngoài (Backgrounds):** bầu trời tự mang giờ trong ngày nên là lớp **duy nhất** được phép mang màu giờ; **khi tách lớp** thì trời là lớp riêng (mặc định hiện tại là một panorama, `BACKGROUND_STYLE.md` Nguyên tắc nền 4); các lớp cảnh ngoài khác vẫn không được trộn nắng/bóng/phản chiếu của toa. Chi tiết: `BACKGROUND_STYLE.md` §1.5.

## 1.3 Liền mạch và hợp lý (dùng chung)

Mục đích: môi trường đọc được như một không gian thật đơn giản hoá, không có vật lơ lửng, khe hở lộ, lệch lưới, sai vật lý. Lỗi riêng của từng thành phần nằm ở file của nó (Train: E1–E21; Seats: SE1–SE20; Foreground: FE1–FE20).

### 1.3.1 Năm nguyên tắc nền

1. **Mỗi vật gắn vào một chỗ chịu lực.** Vật treo tường gắn vào một mảng tường; tay nắm treo vào thanh trần; cột vịn nối trần–sàn; ghế đứng trên sàn; cửa nằm trong khung. Không có chỗ bám = lơ lửng.
2. **Chồng mép, không chỉ chạm mép.** Phần con chồng vào phần mẹ khoảng 2–3 px REF1 (phần chồng nằm dưới lớp trên); tile ghép chồng 1 px.
3. **Vẽ đủ phần bị che** (tường sau ghế, cửa sau cột, sàn sau chân ghế); lớp trên che. Chừa chỗ cho ghép và animation `[CHỜ-ANIMATION]`.
4. **Trọng lực và kết cấu:** dây thả thẳng, cột thẳng đứng, chân đỡ chạm sàn, vật nặng có đế.
5. **Một kiểu nhìn, một lưới, một đường sàn:** mọi mô-đun cùng mặt phẳng sâu thì cùng kiểu nhìn, cùng bước lưới, cùng đường sàn. Mặt phẳng sâu khác có quy tắc riêng: tiền cảnh có đường chân riêng (`FOREGROUND_STYLE.md`); cảnh ngoài là toàn cảnh liền sau cửa sổ (`BACKGROUND_STYLE.md`).

### 1.3.2 Lỗi kỹ thuật ảnh (E22–E30)

Mã giữ nguyên số từ `TRAIN_STYLE.md`. Chấm trên ảnh PNG (ảnh ChatGPT hoặc sau hậu xử lý).

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| E22 | Khe hở/halo giữa hai mảng kề nhau, hoặc viền sáng/xám quanh mô-đun sau khi tách nền | Hậu xử lý tách nền sạch; K5 |
| E23 | Đường cong méo hoặc lăn tăn; góc bo không đều | Zoom ×4 kiểm; lệch rõ thì yêu cầu sửa |
| E24 | Chi tiết nhỏ hơn ngưỡng đọc hoặc quá nhiều (`fe-common`: không quá nhiều chi tiết nhỏ) | Bỏ chi tiết không đọc được ở kích thước thật; K6 |
| E25 | Mô-đun bị cắt mép ảnh (khung cửa sổ, gờ, bóng cấu trúc) | Prompt yêu cầu cả mô-đun nằm trọn trong ảnh, có lề; tile thì biên đúng lưới khi cắt |
| E26 | Mảng rời, đốm lạc (thường sau khi tách nền) | Xem trên nền caro, xoá đốm lạc khi hậu xử lý |
| E27 | Pivot không nhất quán giữa các mô-đun cùng loại → ghép lệch | Quy ước pivot từng loại ghi trong brief và đặt khi import |
| E28 | Chỗ phải trong suốt (kính, lỗ khung) không trong suốt thật, hoặc có halo viền | K5 trên nền caro |
| E29 | Nướng ánh sáng (nắng, bóng, viền sáng, gradient) | §1.2; K5 |
| E30 | Chữ trong ảnh | §1.1; chữ do TMP |

### 1.3.3 Bốn bài test chung (K1, K4, K5, K6)

Mã giữ nguyên số. K2 (overlay xương) và K3 (đối chiếu nhân vật) có phiên bản riêng ở `TRAIN_STYLE.md` §1.8.3; Seats và Foreground dùng bản riêng của mình (SK1–SK3; FK1–FK3).

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| K1 | **Ghép liền** | Ghép mỗi tile/mô-đun lặp ×3 liên tiếp ở kích thước thật; xem cả khi camera ở vị trí lẻ (cuộn) | E1, E2, E3, E6 (Train), E26 |
| K4 | **Đọc gameplay** | Làm mờ hoặc chuyển xám ảnh cảnh: nhân vật, NPC, nhãn, điểm tương tác vẫn tách khỏi nền | E18, E19 (Train) |
| K5 | **Nền caro/tối/sáng** | Xem mô-đun đứng riêng trên nền caro, đen, trắng | E21, E22, E28, E29 |
| K6 | **Kích thước thật và dung lượng** | Xem ở 1080p (1 unit = 160.85 px REF1); kiểm kích thước PNG | E7 (Train), E24 |

Các bài test làm thủ công: xem ảnh PNG, hoặc ghép thử trong Unity rồi chụp Game view.

## 1.4 Sorting Layer (dùng chung)

`Background → Environment → DecorativeSeats → Characters → Foreground` (`FRONTEND_GUIDE` §4, DL-411).

| Layer | Chứa | File quy tắc |
|---|---|---|
| Background | Cảnh ngoài cửa sổ (trời, mây, xa, giữa, gần, sân ga). Hiện layer này còn chứa `FarWall` và `Wall` của **toa** (thuộc Train, không phải cảnh ngoài) | `BACKGROUND_STYLE.md` §1.13 |
| Environment | Tường xa, tường, sàn, trần, thanh đèn, khung cửa sổ, trụ tường, cửa, cột tường, vật gắn tường; thân ghế ngồi được (`Body`/băng) | `TRAIN_STYLE.md` §1.9, `SEAT_STYLE.md` §1.9 |
| DecorativeSeats | Ghế trang trí | `SEAT_STYLE.md` |
| Characters | Nhân vật, NPC, bóng hành khách nền | `CHARACTER_STYLE.md` |
| Foreground | Vật gần camera hơn nhân vật (cột vịn tiền cảnh, …) | `FOREGROUND_STYLE.md` §1.9 |

`Order in Layer` thật: **đọc từ prefab/scene**, không đoán.
