# Train (toa tàu): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `TRAIN_SKILL_DRAFT.md`,
> ảnh REF1, và cấu trúc skill Characters (`CHARACTER_STYLE.md`). Chưa có mô-đun toa nào được vẽ theo skill này.
> Các ngưỡng là điểm khởi đầu; Art Lead chốt sau khi thử một cụm mẫu (§2.2).
> Số liệu game (32 đơn vị, 12 ghế…) là **BASELINE FOR TESTING** lấy từ code/prefab; luôn đọc lại prefab trước khi làm (§2.1).

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc về cách dùng REF1, game và file này | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế toa tàu: ngôn ngữ vẽ chung, bố cục, mô-đun/tile, biến thể, màu, bóng/sáng, cửa sổ, liền mạch và hợp lý, lớp, `data-part` | Mọi mô-đun của toa |
| **Phần 2** | Làm việc với REF và với xương của game: hằng số, quy trình, công cụ, cổng kiểm tra, nhánh không có REF | Mọi mô-đun; 2.5 cho phần REF1 không có |
| **Phần 3** | Chưa chốt: ánh sáng, animation, các quyết định của Art Lead | Mọi mô-đun |
| **Phụ lục** | Sổ bẫy Train (BT) | Dò từng dòng trước khi báo xong |

File đi kèm: `TRAIN_LOG.md` = mô tả sơ bộ REF1 và số đo thô. **Không phải quy tắc**; khi vẽ chỉ dùng làm điểm xuất phát cho kiểm kê (phải đo lại).

**Đọc `ENVIRONMENT_COMMON.md` trước:** phần dùng chung của môi trường (ngôn ngữ vẽ, ánh sáng, năm nguyên tắc liền mạch, lỗi vector E22–E30, test K1/K4/K5/K6, Sorting Layer, công cụ) nằm ở đó. File này giữ phần riêng của toa. `SEAT_STYLE.md` và `FOREGROUND_STYLE.md` cũng kế thừa file chung đó và tham chiếu file này cho bảng lưới độ cao, Sorting Layer của toa và lỗi E1–E21.

**Ba tầng, không trộn** (giống Characters):

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI mô-đun toa, không chứa màu/toạ độ của riêng một mô-đun | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI mô-đun | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Hồ sơ mô-đun, bảng kiểm kê, bảng màu, kích thước (unit), bảng lưới | CHỈ trong comment SVG của mô-đun đó |

Thấy mã màu hay toạ độ của một mô-đun lọt vào tầng A/B → chuyển về comment SVG (bẫy BT9).

**Thẻ trạng thái dùng trong file** (định nghĩa chung: `SKILL.md` §1.5):
- `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`: phụ thuộc quyết định về ánh sáng/animation.
- `[CHỜ-QUYẾT]`: phụ thuộc quyết định khác của Art Lead (kính cửa sổ, cửa mở, khác biệt giữa các toa…), liệt kê ở Phần 3.

---

## Nguyên tắc nền

1. **REF1 chỉ để đo và để xây/hiệu chỉnh skill, không phải khuôn.** REF1 chỉ lộ khoảng 1/3 một toa, ở một thời điểm, một góc máy. Toa trong game dài 32 đơn vị và có 4 toa. Mô tả sơ bộ và số đo thô REF1: `TRAIN_LOG.md`, không dùng làm quy tắc (bẫy BT9).
2. **Hai loại quy tắc, không lẫn:**
   - **Ngôn ngữ vẽ chung** (cùng ngôn ngữ với nhân vật và các WorldArt khác): §1.1.
   - **Biến thể theo mô-đun/toa** (khác nhau theo REF/brief): §1.4.
3. **Hai nguồn sự thật:**
   - REF quyết định **hình dáng và màu**.
   - Game (prefab, code) quyết định **lưới, vị trí, số lượng, ID** (§2.1).
   - Hai bên lệch nhau → vị trí/kích thước theo game, hình/màu theo REF; không rõ thì hỏi user.
4. **Mô-đun, không phải bức tranh.** Không vẽ cả cảnh như một ảnh liền (bẫy BT1). Từng mô-đun có hồ sơ riêng (§2.2 bước 0).
5. **Mốc số là khoảng tham khảo.** Số px ước lượng bằng mắt không phải số đo (bẫy BT11); mọi số dùng để vẽ phải đo bằng công cụ.
6. **Ánh sáng và animation chưa chốt** (Phần 3). Sprite không được mang sẵn ánh sáng (§1.6); REF1 có nắng chéo rất đậm nên đây là chỗ dễ sai nhất.

---

# PHẦN 1. QUY TẮC THIẾT KẾ TOA TÀU

*(Tầng A. Dùng cho mọi mô-đun của toa, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung (đồng bộ với nhân vật)

Kế thừa `ENVIRONMENT_COMMON.md` §1.1 (hình khối, nét và viền, làm mềm cạnh, mức chi tiết, không chữ trong ảnh). Điểm riêng của toa:
- Cùng một họ góc bo cho cửa sổ, ô kính cửa, vách chắn ghế, gối tựa: đo từ REF, không mỗi mô-đun một bán kính (E13).
- Chữ như nhãn `T3-04` do code/TMP vẽ; bản đồ tuyến, bảng, áp phích vẽ bằng hình (E30).

## 1.2 Bố cục toa và kiểu nhìn

**Kiểu nhìn**
- Camera nhìn **ngang (side-view)**, thấy **một bên thành toa**. Sàn là dải chạy dọc phía trước. **Cả toa dùng một kiểu nhìn** (E4).

**Thứ tự vùng theo chiều dọc (trên → dưới)**
1. trần (thanh đèn/bảng hiển thị, thanh gắn tay nắm)
2. tường trên cửa sổ
3. dải cửa sổ
4. tường dưới cửa sổ + ghế
5. chân tường
6. sàn

Vị trí và độ cao tương đối từng vùng: **đo từ REF** (`TRAIN_LOG.md` chỉ là điểm xuất phát), rồi ghi thành **bảng lưới độ cao** dùng chung (E3).

**Chiều ngang**
- Toa lặp theo mô-đun: cụm cửa (cửa + cột tường + vật gắn kèm) · cụm ghế–cửa sổ · trụ tường giữa các cửa sổ · … tới đầu toa/khớp nối.
- Một màn hình rộng ~10.4 unit, chỉ thấy khoảng 1/3 toa; camera cuộn ngang theo người chơi. Mô-đun phải ghép liền khi cuộn (E1).

**Quan hệ với nhân vật**
- Sàn `y = 0` là chỗ chân nhân vật. Mọi mô-đun đặt theo tỉ lệ **nhân vật chuẩn đã duyệt** trong cùng khung (tay nắm, cửa, ghế, đáy cửa sổ): kiểm bằng K3 (E15).
- **Đường `y = 0` (đã chốt 2026-11-30, từ `SEAT_STYLE.md` Q11):** một đường duy nhất = đường chân người; chân tường, mép sàn của toa và đáy ghế nằm trên đường này. REF1 có hai đường (chỗ tường gặp sàn ≈ y 750, đế giày người đứng ≈ y 765); khoảng lệch ~0.1 unit là phối cảnh của tranh, không mang vào game.

## 1.3 Mô-đun, tile và ghép liền

**Hai loại mô-đun**
- **Tile lặp** (tường, sàn, trần): nội dung đồng nhất, **không có chi tiết duy nhất** (E2).
- **Mô-đun đơn** (cửa sổ, cửa, cột tường, áp phích, tay nắm, cột vịn…): mỗi cái một sprite.

**Chi tiết nhận diện** (áp phích, bản đồ, nút, bảng) **không đặt trong tile**. Làm thành mô-đun trang trí riêng, gắn lên tường (E8).

**Ghép liền**
- Mép tile/mô-đun kề nhau trùng pixel; chồng mép 1 px khi cần (E1).
- Chiều rộng mô-đun tính theo **bước lưới (unit)**, chia khớp lòng toa 32 unit và vị trí ghế/cửa/cửa sổ trong prefab. Ghi **bảng chia lưới** (mô-đun × số lần × độ rộng = tổng) vào comment SVG hoặc brief (E6).

**Kích thước file**
- Lòng toa 32 unit × PPU 370 ≈ 11,840 px: **không làm một ảnh** (E7).
- Mỗi PNG ≤ giới hạn kích thước *(đề xuất ≤ 4096 px cạnh dài, chờ Art Lead chốt)*.

**Pivot**
- Mỗi loại mô-đun một quy ước pivot nhất quán, ghi trong comment SVG (E27). Quy ước từng loại: TBD, chốt khi thử. Mặc định theo `FRONTEND_GUIDE` §4: Center.

## 1.4 Biến thể giữa các mô-đun và toa

Khi lập hồ sơ mô-đun, xét từng dòng. Ngôn ngữ vẽ chung (§1.1) **không đổi**.

| Yếu tố | Cần xét | Hướng điều chỉnh |
|---|---|---|
| **Toa** | T1–T4 dùng cùng một prefab, chỉ khác `CarIndex` | Art làm một lần. Khác nhau giữa các toa chỉ qua trang trí (áp phích, bản đồ) và **phải hỏi trước** `[CHỜ-QUYẾT]` |
| **Vị trí trong toa** | giữa toa · đầu toa · khớp nối | Đầu toa/khớp nối không có trong REF1: theo §2.5 |
| **Cửa** | đóng · mở | Hiện chỉ có `Door_n` (đóng) `[CHỜ-QUYẾT]`; nếu có trạng thái mở thì chừa chỗ cho cánh trượt (E11) |
| **Cửa sổ** | số lượng, độ rộng khác nhau, có bị cột/trụ che | REF1 có cửa sổ **không cùng độ rộng**: mỗi cửa sổ đo riêng, không nhân bản một cửa sổ |
| **Trang trí** | áp phích, bản đồ, bảng, nút | Nhiều biến thể cùng ngôn ngữ vẽ; có điểm bám (E8) |
| **Độ sâu** | hàng gần · hàng xa (tay nắm, cột vịn) | Hàng xa nhỏ hơn, ít tương phản hơn, cùng cấu trúc (E9, E10) |
| **Giờ trong ngày** | sáng · chiều · tối | **Không** vẽ biến thể theo giờ trong sprite; do ánh sáng của engine `[CHỜ-ÁNH-SÁNG]` |

## 1.5 Màu

- **Vật liệu nhất quán:** cùng vật liệu cùng họ màu ở mọi mô-đun (tường, khung cửa, ghế, sàn, kim loại…). Màu lấy từ REF (§2.2 bước 3); bảng màu định hướng ở `fe-common`.
- **Ấm/lạnh:** ấm (kem, đào, hồng) cho vật liệu sáng; lạnh (xanh lam, tím, indigo) cho môi trường và vùng tối. Không đen tuyệt đối, không neon (`fe-common`).
- **Đọc gameplay:** nhân vật và điểm tương tác phải tách khỏi nền (K4). Ghế được phép màu nổi (ARTGUIDE), nhưng không được làm nhân vật chìm.
- **Màu trong vùng có nắng và vùng bóng khác nhau trong REF1.** Cách đo và dùng: §2.2 bước 3 `[CHỜ-ÁNH-SÁNG]`. Không chép màu "đẹp" từ vùng có nắng làm màu nền.
- Không chép màu từ mô-đun khác (bẫy BT9); mỗi mô-đun đo riêng.

## 1.6 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `ENVIRONMENT_COMMON.md` §1.2 (KHÔNG vẽ / ĐƯỢC vẽ / CHỜ CHỐT, phân biệt viền vật liệu với viền sáng, cách đo màu vùng nắng và vùng bóng). REF1 có nắng chéo đậm nên đây là chỗ dễ sai nhất của toa. Điểm riêng của toa:

**KHÔNG vẽ vào sprite toa**
- Mảng nắng trên sàn, cửa, ghế, tường và các vệt sáng của chúng; viền sáng kem do nắng ở mép trong khung cửa sổ.
- Phản chiếu/highlight trên kính; bóng hắt của khung cửa sổ.
- Bóng đổ của người, ghế, cột, tay nắm lên sàn/tường.

**ĐƯỢC vẽ riêng của toa**
- Chân ghế và đáy ghế tối hơn mặt ghế; phần lõm giữa khung cửa sổ và tường; nẹp/viền kem của khung cửa là vật liệu (hết nắng vẫn còn).

**CHỜ CHỐT riêng của toa:** bóng hắt hẹp dưới gờ trần, dưới gối tựa, dưới thanh đèn; tông chung "trung tính-ấm" của tường/sàn/ghế so với màu đo từ REF.

Cách tạo nắng chéo trong game (Light 2D + cookie, hay sprite "mảng nắng" chồng lên) `[CHỜ-QUYẾT]`: Phần 3 (Q1).

## 1.7 Cửa sổ và cảnh ngoài `[CHỜ-QUYẾT]`

- Kính phải **trong suốt thật** (hoặc khoét) để thấy cảnh `Backgrounds` phía sau (E21, E28). Quy tắc vẽ cảnh ngoài (lớp, độ phủ, trời và giờ): `BACKGROUND_STYLE.md`.
- **Không vẽ cảnh ngoài** (bầu trời, toà nhà, cầu, sông, cây) vào khung hay kính: sẽ mất parallax và không đổi được theo giờ.
- Phản chiếu/vệt sáng trên kính là ánh sáng (§1.6), không vẽ.
- Cấu trúc chưa chốt: khung cửa sổ là một sprite có lỗ, hay kính là lớp riêng; Phần 3.

## 1.8 Liền mạch và hợp lý (tránh lỗi)

Mục đích: toa đọc được như một không gian thật đơn giản hoá, không có vật lơ lửng, khe hở lộ, lệch lưới, sai vật lý. Cách kiểm: §2.4, dòng "Liền mạch và hợp lý".

### 1.8.1 Năm nguyên tắc nền

Dùng chung: `ENVIRONMENT_COMMON.md` §1.3.1 (có chỗ bám, chồng mép, vẽ đủ phần bị che, trọng lực và kết cấu, một kiểu nhìn/một lưới/một đường sàn). Các lỗi E1–E21 bên dưới là phần riêng của toa.

### 1.8.2 Danh mục lỗi và cách tránh

Mã E1–E21 (riêng toa, bảng dưới) và E22–E30 (dùng chung, `ENVIRONMENT_COMMON.md` §1.3.2). Báo cáo cuối ghi đã dò E nào, E nào không áp dụng.

**Ghép liền và lưới**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| E1 | Đường nối lộ giữa tile/mô-đun khi cuộn (khe sáng hoặc tối ~1 px) | Biên trùng pixel, chồng 1 px, Mesh FullRect; kiểm K1 ở vị trí camera lẻ |
| E2 | Tile lộ lặp (cùng vết/chi tiết lặp đều) | Tile chỉ có nền đồng nhất; chi tiết nhận diện tách thành mô-đun trang trí; hoặc làm vài biến thể tile |
| E3 | Gờ ngang không khớp giữa các vùng (chân tường lệch sàn, trần lệch tường, hai cửa sổ khác độ cao) | **Bảng lưới độ cao** dùng chung (đường trần, đỉnh/đáy cửa sổ, đường tựa lưng, chân tường, sàn); mọi mô-đun lấy từ bảng |
| E4 | Trộn kiểu nhìn: mô-đun nhìn thẳng, mô-đun nhìn từ trên xuống/phối cảnh sâu | Chọn một kiểu nhìn theo REF; kiểm K3 |
| E5 | Lệch xương: cửa/cửa sổ/ghế lệch anchor/marker trong prefab, hoặc khác số lượng (12 ghế, 3 cửa, 4 cửa sổ) | Đọc prefab trước; K2 overlay marker; vẽ không đổi số lượng |
| E6 | Lòng toa 32 unit mà mô-đun không chia hết, hở hoặc dư ở cuối | Bảng chia lưới (§1.3): mô-đun × số lần × độ rộng = 32 |
| E7 | Một ảnh khổng lồ thay vì mô-đun (vượt giới hạn texture, không tái dùng) | Mô-đun + tile; mỗi PNG ≤ giới hạn (§1.3); K6 |

**Cấu trúc và vật lý**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| E8 | Vật gắn tường lơ lửng hoặc vắt qua mép (nút, bản đồ, bảng, áp phích nhô khỏi cột tường hoặc đè lên khe nối) | Nằm trọn trong một mảng tường, cách mép có lề; có khung/đế gắn |
| E9 | Tay nắm treo không nối thanh trần; dây xiên; vòng méo | Dây bắt đầu từ thanh trên trần, thả thẳng đứng; vòng cùng hình. Nếu có hai hàng độ sâu, hàng xa nhỏ và ít tương phản hơn nhưng cùng cấu trúc |
| E10 | Cột vịn lơ lửng, nghiêng, không có đế | Thẳng đứng, nối trần–sàn có bát gắn hai đầu; cột tiền cảnh dày hơn cột sau nhưng cùng vật liệu |
| E11 | Cửa trượt sai cấu tạo: hai cánh không gặp giữa, thiếu khe/ray, ô kính lệch; không có chỗ cho cánh trượt khi mở | Hai cánh đối xứng, khe giữa, ray trên/dưới; nếu có trạng thái mở thì chừa hộp vách chứa cánh `[CHỜ-QUYẾT]` |
| E12 | Ghế sai cấu tạo: chân không chạm sàn, tựa lưng không nối mặt ngồi, gối tựa lơ lửng, vách chắn hở khỏi băng ghế (Seats đi cùng toa) | Chân đỡ chạm sàn; tựa–mặt ngồi liền; gối tựa dán trên lưng ghế; vách chắn nối băng ghế |
| E13 | Cửa sổ sai: bo góc khác nhau giữa các cửa sổ, khung dày không đều, khung hở khỏi tường | Một họ bán kính bo đo từ REF; độ dày khung đều trừ khi REF khác; khung chồng vào tường |
| E14 | Thanh đèn/bảng hiển thị lơ lửng, không gắn trần | Gắn vào dải trần; chi tiết nhỏ (chấm đỏ…) nằm trong thanh |
| E15 | Tỉ lệ sai so với nhân vật: tay nắm thấp hơn đầu, ghế quá cao/thấp, cửa thấp hơn nhân vật | K3: ghép nhân vật đứng và ngồi đã duyệt vào cảnh |
| E16 | Chiều sâu sai: mọi thứ cùng một mặt phẳng như tranh dán, hoặc mâu thuẫn (cột sau che cột trước) | Xếp lớp theo độ sâu (§1.9): tường xa → tường → ghế → nhân vật → tiền cảnh |

**Lớp và gameplay**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| E17 | Sai Sorting Layer / thứ tự: ghế đè nhân vật, tường đè cột | Theo §1.9; K3 |
| E18 | Che gameplay: cột, tay nắm, khung che nhân vật, NPC, nhãn, hover outline, điểm tương tác | Cột/tay nắm mảnh; không đặt mảng lớn tối ở vùng nhân vật đi lại; kiểm ở nhiều vị trí camera |
| E19 | Nền cạnh tranh với nhân vật: quá nhiều chi tiết/tương phản sát nhân vật | K4 (làm mờ/xám ảnh) |
| E20 | Chép UI, nhân vật, hiệu ứng trong REF vào art (nút pause, đồng hồ, xu, ba lô, gợi ý phím, bong bóng "Nói chuyện", nhân vật, bóng lá tiền cảnh) | Mask REF loại trừ (§2.2 bước 2); các thứ đó thuộc `fe-ui`, Characters, Foreground |
| E21 | Che mất cảnh ngoài: kính đục, khung quá to; không thấy parallax | K5; §1.7 |

**Kỹ thuật vector (E22–E30)**

Dùng chung: `ENVIRONMENT_COMMON.md` §1.3.2 (halo/khe, đường cong gãy, chi tiết nhỏ, cắt mép khung, mảng rời, pivot, trong suốt, nướng ánh sáng, chữ trong ảnh).

### 1.8.3 Bài test (dùng ở cổng §2.4)

K1, K4, K5, K6 dùng chung: `ENVIRONMENT_COMMON.md` §1.3.3. Hai bài riêng của toa:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| K2 | **Overlay xương** | Chụp Game view có gizmo (`SeatAnchor`, `DoorAnchor`, `WindowMarker`) hoặc vẽ vị trí từ prefab lên art | E5, E6 |
| K3 | **Đối chiếu nhân vật** | Ghép nhân vật đứng và ngồi đã duyệt vào cảnh đúng vị trí; xem tỉ lệ, chạm sàn, che nhau, chỗ ngồi | E4, E15, E17 |

Chưa có script cho K1–K6: làm thủ công hoặc đề xuất thêm vào công cụ (`ENVIRONMENT_COMMON.md` §2.1, hỏi Art Lead).

## 1.9 Thứ tự lớp và Sorting Layer

**Sorting Layer** (`FRONTEND_GUIDE` §4, DL-411): `Background → Environment → DecorativeSeats → Characters → Foreground`. Danh sách chung: `ENVIRONMENT_COMMON.md` §1.4.

| Mô-đun | Sorting Layer | Ghi chú |
|---|---|---|
| Cảnh ngoài cửa sổ | Background | Thuộc `Backgrounds/` (`BACKGROUND_STYLE.md`) |
| Tường xa, tường, sàn, trần, thanh đèn, khung cửa sổ, trụ tường, cửa, cột tường, áp phích, bản đồ, bảng | Environment | |
| Ghế trang trí | DecorativeSeats | Thuộc `Seats/` (`SEAT_STYLE.md`) |
| Ghế ngồi được | Environment (`Body`, theo prefab); xem `SEAT_STYLE.md` §1.9 | Thuộc `Seats/` |
| Nhân vật | Characters | |
| Cột vịn tiền cảnh, tay vịn | Foreground | Thuộc `Foreground/` (`FOREGROUND_STYLE.md`) |
| Tay nắm treo | Environment (đề xuất, `FOREGROUND_STYLE.md` Q3) | `[CHỜ-QUYẾT]` |

**Thứ tự mặc định trong Environment (sau → trước):** tường xa → tường + tile trần/sàn → khung cửa sổ và trụ tường → cửa → cột tường → vật gắn tường (áp phích, bản đồ, nút, bảng) → thanh đèn. `Order in Layer` thật: đọc từ prefab.

## 1.10 Quy ước `data-part`

Quy ước chung (vùng trong suốt `ignore`, `data-light`, `fill="none"`, tên trùng mask): `ENVIRONMENT_COMMON.md` §1.5. Tên gợi ý cho toa: `wall`, `floor`, `ceiling`, `frame`, `door`, `pillar`, `panel`, `poster`, `strap`, `pole`; cùng tên được dùng nhiều lần.

---

# PHẦN 2. LÀM VIỆC VỚI REF VÀ VỚI XƯƠNG CỦA GAME

*(Tầng B. Dùng cho mọi mô-đun.)*

Khác Characters: Train có **hai nguồn** (ảnh REF và prefab/code). Bước 0 và bước 1 luôn đọc cả hai.

- Có ảnh REF cho mô-đun: làm theo 2.1 → 2.2 → 2.3 → 2.4.
- Không có (đầu toa, khớp nối, cửa mở…): làm theo 2.5, rồi qua cổng thay thế ở 2.4.

## 2.1 Hằng số game và "xương" (BASELINE FOR TESTING)

**Đọc lại `Carriage.cs`, `TrainLayout.cs` và `Prefabs/Train/Carriage.prefab` trước mỗi lần làm. Khác bảng này thì tin prefab.** Bảng chỉ để định hướng.

| Điều | Giá trị hiện tại |
|---|---|
| Số toa | **4** (T1 → T4), cùng một prefab, chỉ khác `CarIndex` |
| Chiều dài lòng toa | **32 đơn vị** (`_innerLength`) |
| Khớp nối mỗi đầu | **1.3 đơn vị** (`_connectorStub`) |
| Ghế mỗi toa | **12**, một hàng, số 01–12 từ trái qua phải; nhóm 2 + 4 + 4 + 2 |
| Cửa mỗi toa | **3** (Door 1 trái, 2 giữa, 3 phải) |
| Cửa sổ | **4** đoạn (`Window_1..4`, kèm `WindowMarker`) |
| Đầu toa | T1 bên trái và T4 bên phải là **đầu đóng**; còn lại nối sang toa kế |
| Đối tượng trong prefab | `Floor`, `Wall`, `FarWall`, `Ceiling`, `Window_n`, `Door_n`, `Seat_nn` (có `SeatAnchor`, `Body`, `HoverOutline`, `Passenger`, `Label`), `Decorative_nn`, `ConnectorLeft/Right`, `ConnectorEnd_n`, `EndWallLeft/Right`, `Anchors` |
| Hình hiện tại | Ô màu phẳng (greybox), nhãn chữ như `T3-04`; chưa có art thật |
| Khung nhìn | Màn cao 5.85 unit, rộng ~10.4 unit; cuộn ngang |

**Ràng buộc xương (đã chốt, không tự đổi):**
1. **Thay áo, giữ xương:** chỉ đổi sprite. Không đổi collider, ID ghế (`T<toa>-<nn>`), `SeatAnchor`, `DoorAnchor`, `WindowMarker`, vị trí marker, số ghế/cửa (có `Carriage.Validate()` kiểm tra 12 ghế, 3 cửa).
2. Toa là prefab dùng lại cho cả 4 toa: art làm một lần.
3. Vị trí ghế/cửa/cửa sổ là BASELINE, có thể chỉnh trong Editor. Art phải **khớp lưới này**, không đoán.
4. Cần sửa code/prefab ngoài việc đổi sprite → hỏi user trước.

## 2.2 Quy trình (có ảnh REF)

Tóm tắt: **Kiểm kê → Đo hình + quy đổi lưới → Mask REF → Đo màu → Vẽ → Cổng kiểm tra → Sổ bẫy.**

Nên bắt đầu bằng **một cụm mẫu**: một cửa sổ + một đoạn băng ghế + một đoạn tường/sàn/trần (theo ARTGUIDE §9). Chốt quy tắc trên cụm mẫu rồi mới nhân rộng ra 4 toa.

### Bước 0. Kiểm kê (trước khi vẽ)

Lập bảng theo DANH MỤC CHUNG, ghi vào comment đầu SVG. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú. Điểm xuất phát: `TRAIN_LOG.md` §1 (phải đo lại).

**Hồ sơ mô-đun** (đầu bảng):
- tên mô-đun, tiền tố file (`TRN_`…), loại (tile/đơn)
- độ rộng × cao (unit), số lần lặp trong lòng 32
- đối tượng prefab tương ứng, Sorting Layer, pivot
- điểm bám (E8–E10), quan hệ với ghế/nhân vật
- biến thể so với mô-đun cùng loại (§1.4)

**Danh mục vật thể:**
- tường dưới + chân tường · sàn · trần + thanh đèn/bảng
- cửa sổ (khung, kính, nẹp) · trụ tường
- cửa (loại cụ thể, ô kính) · cột tường cạnh cửa + vật gắn kèm (nút, bản đồ, bảng, tấm ốp)
- áp phích · tay nắm treo · cột vịn
- ghế (thuộc Seats, ghi quan hệ) · khớp nối + đầu toa

Ví dụ đúng: "cửa trượt hai cánh, ô kính tròn bo, ray dưới"; sai: "cửa".
Sau khi vẽ, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.

### Bước 1. Đo hình và quy đổi lưới

- `gridcrop.ps1` (phóng to, lưới 10 px) để đọc toạ độ; không đọc từ ảnh thu nhỏ; mép mờ thì quét hàng pixel.
- REF1 bị che bởi nhân vật, UI và nắng: phần bị che **suy từ mô-đun cùng loại**, ghi rõ "suy ra" trong kiểm kê.
- Quy đổi sang unit (1 unit = 160.85 px REF1) và lập **bảng lưới độ cao** + **bảng chia lưới ngang** (§1.3), đối chiếu prefab (§2.1).

### Bước 2. Mask REF (trước khi vẽ)

- `mask_<ảnh REF>.svg` trong thư mục nháp; mỗi mô-đun ở bước 0 là 1+ đa giác có `data-part`, thứ tự sau → trước.
- **Loại trừ khỏi mask** (E20): UI (pause, đồng hồ, xu, ba lô, phím gợi ý, bong bóng thoại), nhân vật, cảnh ngoài kính, bóng lá tiền cảnh, và nắng/bóng đổ `[CHỜ-ÁNH-SÁNG]`.
- Đây là phép đo, làm xong rồi mới vẽ (để IoU không bị "tự khớp").

### Bước 3. Đo màu

- `pickset.ps1`, **≥ 5 điểm** ở vùng phẳng giữa mảng cho mỗi mô-đun, lấy trung vị; `maxdev` lớn = có điểm rơi vào mép/bóng → đổi điểm.
- REF1 có vùng nắng và vùng bóng: **đo ở vùng không nắng cho màu nền**, đo riêng vùng nắng và ghi vào comment SVG để đối chiếu khi chốt ánh sáng `[CHỜ-ÁNH-SÁNG]`.
- Ghi bảng màu vào comment SVG.

### Bước 4. Vẽ

- Vẽ theo "Thứ tự lớp" (§1.9). Mọi phần tử nằm trong một `data-part` (§1.10).
- Mảng đúng là chữ nhật (tile tường, sàn, trần) được dùng `rect`. Khung cửa sổ, cửa, ghế, tay nắm, cột, gối tựa là `path` bám toạ độ đo và góc bo đo.
- Tuân §1.6 (không nướng ánh sáng) và §1.8 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chạy các cổng ở §2.4, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục) và danh mục E1–E30 (§1.8.2), ghi kết quả vào báo cáo.
- Xuất PNG, gắn Unity theo `SKILL.md` §8.

## 2.3 Công cụ đo

Dùng chung: `ENVIRONMENT_COMMON.md` §2.1 (cái nào dùng được, cái nào còn thiếu). Riêng toa chưa có thêm công cụ.

## 2.4 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Hình từng mô-đun | `partcheck.ps1` (nếu dùng được) → IoU mask REF vs bản vẽ; không thì onion + mắt | ≥ **0.90**; mô-đun mảnh (cột vịn, dây tay nắm, nẹp) ≥ **0.80** + nhìn bằng mắt |
| Màu nền từng mô-đun | `partcheck.ps1` → ΔE2000 trung vị trên bản vẽ đứng riêng, đối chiếu màu đo vùng không nắng | < **5** |
| Khớp lưới và xương | K2 + bảng lưới (§1.3) | Mọi mô-đun khớp anchor/marker; đúng số lượng; `Carriage.Validate()` không lỗi |
| Ghép liền | K1 | Không thấy khe, không lộ lặp ở kích thước thật |
| Tỉ lệ với nhân vật | K3 | Tỉ lệ, chạm sàn, thứ tự che đúng |
| Đọc gameplay | K4 | Nhân vật và điểm tương tác tách khỏi nền; không bị che |
| Không nướng ánh sáng, trong suốt `[CHỜ-ÁNH-SÁNG]` | K5; soát phần tử `data-light` | Không nắng, bóng đổ, viền sáng trong sprite; kính trong suốt thật; phần tử `data-light="baked"` đã ghi lý do |
| Kích thước | K6 | Mỗi PNG ≤ giới hạn (§1.3); chi tiết đọc được ở kích thước thật |
| **Liền mạch và hợp lý** | K1–K6 + danh mục E1–E30 (§1.8.2) | 0 vật lơ lửng, 0 khe hở lộ, mọi dòng E đã dò và ghi kết quả |
| Lượng bóng `[CHỜ-ÁNH-SÁNG]` | `partcheck.ps1` cột `dark%R / dark%M` | Bóng cấu trúc ≤ ~30% mảng; bóng do ánh sáng không tính |
| Ảnh chồng lớp | Onion 50% + viền REF đè lên bản vẽ | Viền ôm sát mọi mô-đun |
| Ảnh cạnh nhau | Mô-đun cạnh nhân vật đã duyệt, ×2–4 | Cùng ngôn ngữ vẽ (nét, độ mềm, độ bão hoà) |
| Điểm tổng | `compare.ps1` sharp/soft | **Chỉ tham khảo**, không dùng để báo đạt |
| Checklist | Sổ bẫy BT1–BT11 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

## 2.5 Mô-đun KHÔNG có trong REF1

REF1 không có: đầu toa, khớp nối, cửa ở trạng thái mở, các toa khác, mặt ngoài toa, cửa sổ/ghế ngoài khung hình. Không có REF thì **không tự bịa chi tiết nhận diện**.

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả; kiểm tra GDD và prefab (`ConnectorLeft/Right`, `ConnectorEnd_n`, `EndWallLeft/Right`) cho kích thước và vị trí có sẵn.
2. **Lập brief** (tầng C, comment SVG): nguồn (ảnh / mô tả của user / GDD / prefab), tên mô-đun, loại, kích thước (unit), đối tượng prefab, Sorting Layer, điểm bám, mô-đun đã duyệt để so cạnh (ít nhất 1).
3. **Phác 2–3 hướng** (khối, silhouette, chưa chi tiết) → user chọn một trước khi vẽ chi tiết *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Vẽ** theo Phần 1; không có mask nên không có bước đo hình/màu từ REF.
6. **Cổng thay thế** (thay cho IoU/ΔE/onion):
   - Ghép cạnh ≥ 1 mô-đun đã duyệt (cùng thang toạ độ) để so ngôn ngữ vẽ, độ bão hoà, độ dày nét.
   - K1 (ghép liền với mô-đun kề), K2, K3, K4, K5, K6.
   - Cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng".
   - Sổ bẫy.

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, QUYẾT ĐỊNH CỦA ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Train.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.6), đặc biệt nắng chéo của REF1.
2. Giữ SVG chia theo `data-part` (§1.10).
3. Vẽ đủ phần bị che (§1.8.1 nguyên tắc 3).
4. Không tự tách layer, không đổi cấu trúc prefab, không đổi `drawMode`/kích thước SpriteRenderer khi chưa được duyệt.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.5, §1.6, §2.2 bước 2–3, §2.4 (không nướng ánh sáng, lượng bóng) | REF1 là thời điểm nào? Màu đo có khử ánh sáng REF không? Bóng của ghế/nhân vật lên sàn: sprite riêng hay Light 2D? |
| Animation | §1.8.1 nguyên tắc 3, §2.2 | Tay nắm treo và cột vịn: tĩnh hay lắc theo tàu? Cửa tàu có animation không? Cuộn parallax ngoài cửa sổ (thuộc `fe-animation`) |

**Quyết định của Art Lead `[CHỜ-QUYẾT]`** (cần trước khi viết skill chính thức)

| # | Câu hỏi | Chỗ ảnh hưởng |
|---|---|---|
| Q1 | Nắng chéo tạo bằng Light 2D + cookie, hay sprite "mảng nắng" chồng lên (đổi tông theo giờ)? | §1.6 |
| Q2 | Kính cửa sổ: khung là sprite có lỗ, hay kính là lớp riêng? (Chung `BACKGROUND_STYLE.md` Q1: đề xuất mặc định **tường/khung ở Environment có lỗ trong suốt, cảnh ngoài ở Background phía trên `FarWall`**) | §1.7 |
| Q3 | Cửa tàu chỉ đóng, hay có trạng thái mở (khi ga đến)? Có animation? (GDD đã đọc chưa thấy: TBD) | §1.4, E11 |
| Q4 | T1–T4 có khác nhau (màu, trang trí) không? Hiện chỉ có `CarIndex` | §1.4 |
| Q5 | Đầu toa và khớp nối trông thế nào? REF1 không có | §2.5 |
| Q6 | Tay nắm treo thuộc Environment hay Foreground? | §1.9 |
| Q7 | Kích thước chuẩn từng mô-đun (unit) và cách chia để vừa 32 unit; tile lặp hay vẽ "unique" cho từng đoạn; cách lặp trong Unity (Tiled draw mode hay nhiều SpriteRenderer; đụng prefab) | §1.3, §2.1 |
| Q8 | Số lớp parallax ngoài cửa sổ và cách đổi theo giờ (thuộc `Backgrounds`; đề xuất mặc định ở `BACKGROUND_STYLE.md` Q3, Q4) | §1.7 |
| Q9 | Giới hạn kích thước PNG (đề xuất ≤ 4096 px) | §1.3 |

Nền UI (Pause, đồng hồ, ba lô…) trong REF1 **không thuộc toa tàu**, thuộc `fe-ui`.

---

# PHỤ LỤC. SỔ BẪY (TRAIN)

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể nằm ở danh mục E (§1.8.2); Sổ bẫy này giữ lỗi ở mức quy trình.
Chưa thử vẽ Train nên **mọi dòng dưới đây là dự phòng** (xây từ bản nháp và kinh nghiệm Characters), chưa gặp thực tế.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| BT1 | Vẽ cả khung cảnh thành một ảnh liền; không tile, không tái dùng, vượt giới hạn texture | chép REF1 như một bức tranh | Nguyên tắc nền 4; §1.3; E7 | Dự phòng |
| BT2 | Nướng nắng chéo, bóng đổ, viền sáng của REF1 vào sprite; đổi giờ thì lệch | chép nguyên ánh sáng của ảnh REF | §1.6; K5; soát `data-light` | Dự phòng |
| BT3 | Vẽ cảnh ngoài (trời, toà nhà, cầu, sông) vào kính/khung; mất parallax | coi cửa sổ là một phần của tranh | §1.7; E21, E28 | Dự phòng |
| BT4 | Đoán kích thước/lưới/số lượng thay vì đọc prefab; lệch anchor/marker | vẽ theo REF mà bỏ nguồn thứ hai (game) | Nguyên tắc nền 3; §2.1; K2 | Dự phòng |
| BT5 | Chép UI, nhân vật, bong bóng "Nói chuyện", bóng lá tiền cảnh trong REF1 vào art | mask không loại trừ | §2.2 bước 2; E20 | Dự phòng |
| BT6 | Chỉ vẽ cho một màn hình (1/3 toa), không tính toa dài 32 unit, khe nối, lặp | coi REF1 là toàn bộ toa | Nguyên tắc nền 1; §1.2; E6 | Dự phòng |
| BT7 | Tile lộ lặp hoặc có khe khi cuộn | chi tiết duy nhất trong tile; biên không khớp pixel | §1.3; K1; E1, E2 | Dự phòng |
| BT8 | Cột, tay nắm, khung che nhân vật, NPC, nhãn, hover outline | không kiểm ở nhiều vị trí camera | E18; K3, K4 | Dự phòng |
| BT9 | Quy tắc hoặc số liệu bị áp cứng từ REF1 (ví dụ "ghế đỏ 4 chỗ", "hai cửa sổ cùng rộng", màu một mô-đun chép sang mô-đun khác) | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1, 5; §1.4; số đo ở `TRAIN_LOG.md` | Dự phòng. Bản nháp từng ghi "hai cửa sổ ~535 px mỗi cái"; đo thô cho thấy cửa sổ thứ hai hẹp hơn nhiều |
| BT10 | Đổi xương: marker, anchor, collider, ID, số ghế/cửa; hoặc đổi `drawMode`/kích thước khi chưa được duyệt | "sửa cho vừa art" | §2.1 ràng buộc; hỏi user trước | Dự phòng |
| BT11 | Dùng số px ước lượng bằng mắt như số đo | bản nháp ghi INFERRED nhưng bị coi là quy tắc | Nguyên tắc nền 5; đo bằng `gridcrop.ps1`/quét pixel | Dự phòng |
