# Train (toa tàu): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `TRAIN_SKILL_DRAFT.md`,
> ảnh REF1, và cấu trúc skill Characters (`CHARACTER_STYLE.md`). Chưa có mô-đun toa nào được vẽ theo skill này.
> Các ngưỡng là điểm khởi đầu; Art Lead chốt sau khi thử một cụm mẫu (§2.2).
> Số liệu game (32 đơn vị, 12 ghế…) là **BASELINE FOR TESTING** lấy từ code/prefab; luôn đọc lại prefab trước khi làm (§2.1).
>
> **Cập nhật 2026-12-03 (DL-532, DL-533, DL-534):** mô-đun toa nay do **ChatGPT vẽ** từ prompt Claude viết; Claude chấm (mã KT1–KT8 / PC1–PC6 ở
> `fe-common/PROMPT_GUIDE.md` §4, bẫy GB1–GB12 ở §8), yêu cầu sửa, hậu xử lý PNG và gắn Unity. **Chưa có mẫu prompt đã thử cho toa.** Cách viết prompt: §2.2 bước 4.
> **2026-12-06 (DL-538):** user duyệt template (bản Claude điền, `fe-experiment\work\train_kit\INPUT.md`), **tách lớp** (§1.3.1), Q2–Q5, cách lặp Q7.
> Vòng prompt đầu: bảng kit `fe-experiment\work\train_kit\PROMPT_01.md` (chưa có kết quả).
> Phần dự phòng vẽ SVG đã bỏ theo user (DL-534), còn trong lịch sử Git: §1.10 (quy ước `data-part`), §2.2 bước 2 (mask REF) và bước 3 (đo màu bằng script),
> §2.3 (công cụ đo), các cổng IoU/ΔE/onion/lượng bóng/điểm tổng ở §2.4. Số mục và mã còn lại giữ nguyên, nên có chỗ trống.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc về cách dùng REF1, game và file này | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế toa tàu: ngôn ngữ vẽ chung, bố cục, mô-đun/tile, biến thể, màu, bóng/sáng, cửa sổ, liền mạch và hợp lý, lớp | Mọi mô-đun của toa |
| **Phần 2** | Làm việc với REF và với xương của game: hằng số, quy trình (kiểm kê → prompt → chấm), cổng kiểm tra, nhánh không có REF | Mọi mô-đun; 2.5 cho phần REF1 không có |
| **Phần 3** | Chưa chốt: ánh sáng, animation, các quyết định của Art Lead | Mọi mô-đun |
| **Phụ lục** | Sổ bẫy Train (BT) | Dò từng dòng trước khi báo xong |

File đi kèm: `TRAIN_LOG.md` = mô tả sơ bộ REF1 và số đo thô. **Không phải quy tắc**; chỉ dùng làm điểm xuất phát cho kiểm kê.

**Đọc `ENVIRONMENT_COMMON.md` trước:** phần dùng chung của môi trường (ngôn ngữ vẽ, ánh sáng, năm nguyên tắc liền mạch, lỗi kỹ thuật ảnh E22–E30, test K1/K4/K5/K6, Sorting Layer) nằm ở đó. File này giữ phần riêng của toa. `SEAT_STYLE.md` và `FOREGROUND_STYLE.md` cũng kế thừa file chung đó và tham chiếu file này cho bảng lưới độ cao, Sorting Layer của toa và lỗi E1–E21.

**Ba tầng, không trộn** (giống Characters):

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI mô-đun toa, không chứa màu/toạ độ của riêng một mô-đun | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI mô-đun | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Hồ sơ mô-đun, bảng kiểm kê, bảng màu, kích thước (unit), bảng lưới | CHỈ trong brief/prompt của mô-đun đó (số đo REF: `TRAIN_LOG.md`) |

Thấy mã màu hay toạ độ của một mô-đun lọt vào tầng A/B → chuyển về brief của mô-đun (bẫy BT9).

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
5. **Mốc số là khoảng tham khảo.** Số px ước lượng bằng mắt không phải số đo (bẫy BT11). Kích thước và vị trí trong game lấy từ prefab (§2.1), không lấy từ REF.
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
- Chiều rộng mô-đun tính theo **bước lưới (unit)**, chia khớp lòng toa 32 unit và vị trí ghế/cửa/cửa sổ trong prefab. Ghi **bảng chia lưới** (mô-đun × số lần × độ rộng = tổng) vào brief (E6).

**Kích thước file**
- Lòng toa 32 unit × PPU 370 ≈ 11,840 px: **không làm một ảnh** (E7).
- Mỗi PNG ≤ giới hạn kích thước *(đề xuất ≤ 4096 px cạnh dài, chờ Art Lead chốt)*.

**Pivot**
- Mỗi loại mô-đun một quy ước pivot nhất quán, ghi trong brief và đặt khi import (E27). Quy ước từng loại: TBD, chốt khi thử. Mặc định theo `FRONTEND_GUIDE` §4: Center.

### 1.3.1 Tách lớp (user 2026-12-06, DL-538)

**Nguyên tắc:** toa là **chồng lớp**, mỗi lớp (và mỗi thành phần nhỏ trong lớp) là **một sprite riêng**: sửa / thay một lớp không phải vẽ lại lớp khác,
hỏng một lớp không hỏng cả toa. **Không** vẽ nguyên khung toa rồi ghép vào. Áp dụng tương tự cho Seats / Foreground / Backgrounds (thành phần lặp).

| # | Lớp (sau → trước) | Loại | Tên đề xuất | Ghi chú |
|---|---|---|---|---|
| 0 | Cảnh ngoài cửa sổ | — | `BG_…` | Thuộc Backgrounds; nằm sau tường, lộ qua lỗ |
| 1 | Tường dưới + chân tường (y 0 → đáy cửa sổ) | tile | `TRN_Wall_Lower` | |
| 2 | Tường trên (đỉnh cửa sổ → trần) | tile | `TRN_Wall_Upper` | Có nẹp tối sát đỉnh cửa sổ |
| 3 | Trụ tường (phần tường trong dải cửa sổ, giữa các lỗ) | tile | `TRN_Wall_Plain` | Cùng chất tường |
| 4 | Khung cửa sổ **có lỗ trong suốt** | đơn, **9-slice** | `TRN_WindowFrame` | Một sprite cho mọi độ rộng (3.8 / 5.3), góc bo giữ nguyên |
| 5 | Cửa: khung + cánh trái + cánh phải | 3 sprite | `TRN_Door_Frame`, `TRN_Door_LeafL`, `TRN_Door_LeafR` | Tạm chỉ **đóng**; cánh tách để sau làm mở |
| 6 | Cột tường cạnh cửa | đơn | `TRN_DoorPillar` | |
| 7 | Đồ gắn tường (nút, bản đồ, bảng, áp phích) | mỗi món một sprite | `TRN_Deco_<Món>` | Khác nhau giữa các toa (nếu có) chỉ ở lớp này |
| 8 | Trần + thanh đèn + thanh vịn trần | tile + đơn | `TRN_Ceiling`, `TRN_LightBar`, `TRN_CeilingRail` | Tay nắm treo: Q6 (bàn ở Foreground) |
| 9 | Sàn (gờ mép) | tile | `TRN_Floor` | |
| 10 | Vách đầu toa · khớp nối | đơn | `TRN_EndWall`, `TRN_Connector` | §2.5 (không có REF) |

**Gắn Unity (duyệt, làm ở bước implement):** thêm nhóm `TrainArt` trong `Carriage.prefab` chứa các lớp; greybox `Geometry` tắt hiển thị (không xoá, giữ xương);
tile dùng SpriteRenderer `drawMode` **Tiled**, khung cửa sổ **Sliced** (9-slice). Vị trí/kích thước theo prefab (§2.1).
**⚠ Thay bởi DL-540 (2026-12-06):** mọi sprite toa do ChatGPT vẽ ở độ chi tiết REF, Claude chỉ cắt/gắn; thử cách A = một mảng tường lớn (tường + khung cửa sổ, kính khoét), mẫu `work\train_wall\`. Đoạn dưới là cách cũ, giữ để tham khảo.
**(Cũ) Tile màu phẳng (trần, tường trên/trơn/dưới, sàn):** không cần ChatGPT vẽ lại; Claude **dựng bằng script** từ màu + tỷ lệ dải đo trong kit, sắc nét ở mọi cỡ
(`fe-experiment\tools\build_train_tiles.ps1`, ngoài repo; chạy lại khi chốt lưới/thang đo). Tường trên theo kit (lavender + nẹp chàm ở đáy), không theo dải chàm đậm của REF (Claude chọn, user để tuỳ, 2026-12-06).
Mô-đun có hình (khung cửa sổ, cửa…): ChatGPT vẽ riêng cỡ lớn, đính `TRN_Kit.png`. Cửa: vẽ **nguyên bộ** (khung + 2 cánh) rồi Claude cắt thành 3 sprite.
**Ghép lớp (thấy khi ghép thử 2026-12-06):** (1) khung cửa sổ mang **màu tường ở 4 góc ngoài** (tô ở hậu kỳ) để tường chữ nhật ghép khít, nếu không góc bo lộ cảnh ngoài;
(2) dải tường trong vùng cửa sổ (`TRN_Wall_Plain`) **chừa trống** ở mỗi cửa sổ và **ở mỗi cửa** (kính cửa phải thấy cảnh ngoài); tường trên / dưới chạy liền (cửa che);
(3) cảnh ngoài (Backgrounds) phải phủ cả độ cao kính cửa. Ảnh ghép: `fe-experiment\tools\preview_train_wall.ps1`.
**Bước vẽ đầu:** một ảnh **bảng kit** (trần, tường trên, khung cửa sổ, tường trơn, tường dưới, sàn: 6 mảnh tách rời) để khoá chất liệu (GB3); rồi từng mô-đun.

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

- **Chuẩn màu toa = `ArtSource/WorldArt/Train/TRN_Kit.png`** (user duyệt 2026-12-06, DL-538): nhạt và hơi xám hơn vùng bóng của REF, theo ý user. Mô-đun mới **đính ảnh kit** làm tham chiếu màu; không đo HEX từ vùng bóng REF (ra quá đậm, BT12).
- **Vật liệu nhất quán:** cùng vật liệu cùng họ màu ở mọi mô-đun (tường, khung cửa, ghế, sàn, kim loại…). Màu theo REF (so bằng mắt, vùng không nắng); bảng màu định hướng ở `fe-common`.
- **Ấm/lạnh:** ấm (kem, đào, hồng) cho vật liệu sáng; lạnh (xanh lam, tím, indigo) cho môi trường và vùng tối. Không đen tuyệt đối, không neon (`fe-common`).
- **Đọc gameplay:** nhân vật và điểm tương tác phải tách khỏi nền (K4). Ghế được phép màu nổi (ARTGUIDE), nhưng không được làm nhân vật chìm.
- **Màu trong vùng có nắng và vùng bóng khác nhau trong REF1.** Cách so và dùng: `ENVIRONMENT_COMMON.md` §1.2 `[CHỜ-ÁNH-SÁNG]`. Không chép màu "đẹp" từ vùng có nắng làm màu nền.
- Không chép màu từ mô-đun khác (bẫy BT9); mỗi mô-đun đo riêng.
- **Đồng bộ giữa các mảnh (user 2026-12-06):** mỗi lần ChatGPT vẽ là một lần "đoán" lại màu và kiểu (mảng ngắn vẽ riêng lệch dải trên #2A2A56 so với #2E346E, khung đậm hơn, gờ dày hơn). Nên:
  (1) **Biến thể cùng họ** (mảng ngắn / dài, cùng khung) → **cắt ghép từ mảnh gốc đã duyệt**, không vẽ lại (mẫu: `TRN_WallBay_Short` cắt 2 dải giữa từ `train_wall\GPT_03`, `work\train_wall_short\out`).
  (2) **Mảnh mới phải vẽ** (cửa, cột, đồ gắn tường…) → đính mảnh gốc đã duyệt; khi chấm **đo màu trung bình từng phần chung** (dải trên, tường, khung, chân tường) so với mảnh gốc; lệch rõ thì chỉnh màu ở hậu kỳ (lớp 3) hoặc vẽ lại.

## 1.6 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `ENVIRONMENT_COMMON.md` §1.2 (KHÔNG vẽ / ĐƯỢC vẽ / CHỜ CHỐT, phân biệt viền vật liệu với viền sáng, cách đo màu vùng nắng và vùng bóng). REF1 có nắng chéo đậm nên đây là chỗ dễ sai nhất của toa. Điểm riêng của toa:

**KHÔNG vẽ vào sprite toa**
- Mảng nắng trên sàn, cửa, ghế, tường và các vệt sáng của chúng; viền sáng kem do nắng ở mép trong khung cửa sổ.
- Phản chiếu/highlight trên kính; bóng hắt của khung cửa sổ.
- Bóng đổ của người, ghế, cột, tay nắm lên sàn/tường.

**ĐƯỢC vẽ riêng của toa**
- Chân ghế và đáy ghế tối hơn mặt ghế; phần lõm giữa khung cửa sổ và tường; nẹp/viền kem của khung cửa là vật liệu (hết nắng vẫn còn).

**CHỜ CHỐT riêng của toa:** bóng hắt hẹp dưới gờ trần, dưới gối tựa, dưới thanh đèn; tông chung "trung tính-ấm" của tường/sàn/ghế so với màu đo từ REF.

**Chống vệt sáng lệch (user 2026-12-06, DL-540): 3 lớp, áp dụng cho mọi mô-đun**
1. **Phòng (prompt):** một quy tắc bóng duy nhất. Chỉ có ánh sáng môi trường chiếu thẳng từ trên xuống: mặt hướng lên hơi sáng, mặt hướng xuống hơi tối, chỗ lõm hơi tối. Trái phải giống hệt nhau. Mỗi phần (gờ, khung, nẹp) giữ cùng một độ sáng suốt chiều dài, kể cả đoạn cong. Không có điểm sáng, vệt bóng loáng, mảng loang riêng lẻ. Có câu tự kiểm tra riêng cho điều này. Kèm 2 câu cứng (user 2026-12-06): **chỉ dùng công cụ tạo ảnh, không code** và **mọi mép mượt, khử răng cưa** (BT13). Mẫu: `work\train_wall_short\PROMPT_02.md` (R-EDGE, R-LIGHT). **Viền / gờ cong hay bị sáng lên** (mô hình quen vẽ mép cong bắt sáng): tả chúng là vật liệu **mờ (matte, cao su / sơn mờ)**, "đoạn cong cùng màu với đoạn thẳng" (mẫu: `work\train_door_v2\PROMPT_02.md`). Ảnh gốc còn có **viền xanh** ở mép kính do pha với nền xanh: hậu kỳ khử, không lên game.
2. **Phát hiện (chấm):** đo độ sáng dọc từng gờ, khung, nẹp bằng script; so trái với phải, góc với cạnh. Lệch > ~8 % thì báo user kèm ảnh phóng to. Phóng to 8× mép cong để bắt răng cưa; vân = 0 hoặc số đo trùng ảnh cũ = ảnh làm bằng code (BT13).
3. **Sửa (hậu kỳ):** lỗi nhỏ thì lật nửa sạch của mảnh đối xứng, hoặc kéo vết lẻ về màu của chính phần đó (vẫn là cắt ghép ảnh ChatGPT). Lỗi nhiều thì xin vẽ lại.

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
| E20 | Chép UI, nhân vật, hiệu ứng trong REF vào art (nút pause, đồng hồ, xu, ba lô, gợi ý phím, bong bóng "Nói chuyện", nhân vật, bóng lá tiền cảnh) | Prompt liệt kê thứ không được vẽ (§2.2 bước 4); ảnh có thì yêu cầu sửa; các thứ đó thuộc `fe-ui`, Characters, Foreground |
| E21 | Che mất cảnh ngoài: kính đục, khung quá to; không thấy parallax | K5; §1.7 |

**Kỹ thuật ảnh (E22–E30)**

Dùng chung: `ENVIRONMENT_COMMON.md` §1.3.2 (halo/khe, đường cong méo, chi tiết nhỏ, cắt mép ảnh, mảng rời, pivot, trong suốt, nướng ánh sáng, chữ trong ảnh).

### 1.8.3 Bài test (dùng ở cổng §2.4)

K1, K4, K5, K6 dùng chung: `ENVIRONMENT_COMMON.md` §1.3.3. Hai bài riêng của toa:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| K2 | **Overlay xương** | Chụp Game view có gizmo (`SeatAnchor`, `DoorAnchor`, `WindowMarker`) hoặc vẽ vị trí từ prefab lên art | E5, E6 |
| K3 | **Đối chiếu nhân vật** | Ghép nhân vật đứng và ngồi đã duyệt vào cảnh đúng vị trí; xem tỉ lệ, chạm sàn, che nhau, chỗ ngồi | E4, E15, E17 |

K1–K6 làm thủ công: xem ảnh PNG, hoặc ghép thử trong Unity rồi chụp Game view.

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

Tóm tắt: **Kiểm kê → Quy đổi lưới → Prompt ChatGPT → Cổng kiểm tra → Sổ bẫy.** (Bước 2 và 3 cũ của nhánh SVG đã bỏ.)

Nên bắt đầu bằng **một cụm mẫu**: một cửa sổ + một đoạn băng ghế + một đoạn tường/sàn/trần (theo ARTGUIDE §9). Chốt quy tắc trên cụm mẫu rồi mới nhân rộng ra 4 toa.

### Bước 0. Kiểm kê (trước khi viết prompt)

Lập bảng theo DANH MỤC CHUNG, ghi vào brief của mô-đun. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú. Điểm xuất phát: `TRAIN_LOG.md` §1 (chỉ tham khảo).
**Đầu vào user (DL-535):** template `templates/TRAIN_TEMPLATE.md` đã điền (hỏi user trước); mô tả cảm nhận trong đó quyết định màu/vật liệu/kiểu dáng, Claude quy ra các dòng kiểm kê.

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
Khi chấm ảnh, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.

### Bước 1. Quy đổi lưới

- REF1 bị che bởi nhân vật, UI và nắng: phần bị che **suy từ mô-đun cùng loại**, ghi rõ "suy ra" trong kiểm kê.
- Quy đổi sang unit (1 unit = 160.85 px REF1) và lập **bảng lưới độ cao** + **bảng chia lưới ngang** (§1.3), đối chiếu prefab (§2.1). Lệch thì tin prefab.

### Bước 4. Prompt ChatGPT

- Công thức `fe-common/PROMPT_GUIDE.md` §0, khối "Môi trường trong toa" (§2.1, chưa thử), dạng B (một mô-đun một ảnh, nền xám nhạt), dòng ánh sáng §2.3.
- "Look ONLY at the <mô-đun> in image 1". Liệt kê thứ không được vẽ (E20): người, UI, bong bóng thoại, ghế và cột khác, cảnh ngoài kính, bóng lá tiền cảnh, nắng/bóng đổ `[CHỜ-ÁNH-SÁNG]`.
- Đính kèm REF + mô-đun đã duyệt cùng họ (giữ góc bo, màu, độ dày nét). Tuân §1.6 (không nướng ánh sáng) và §1.8 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chấm theo các cổng ở §2.4; chưa qua thì yêu cầu ChatGPT sửa (bước 4) tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục) và danh mục E1–E30 (§1.8.2), ghi kết quả vào báo cáo.
- Hậu xử lý PNG, gắn Unity theo `SKILL.md` §8.

## 2.4 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách kiểm | Ngưỡng (BASELINE) |
|---|---|---|
| Hình và màu từng mô-đun | So bằng mắt cạnh REF; mã KT1–KT8 / PC1–PC6 (`PROMPT_GUIDE.md` §4) | Hình, góc bo, màu nền (vùng không nắng) không lệch rõ so với REF |
| Khớp lưới và xương | K2 + bảng lưới (§1.3) | Mọi mô-đun khớp anchor/marker; đúng số lượng; `Carriage.Validate()` không lỗi |
| Ghép liền | K1 | Không thấy khe, không lộ lặp ở kích thước thật |
| Tỉ lệ với nhân vật | K3 | Tỉ lệ, chạm sàn, thứ tự che đúng |
| Đọc gameplay | K4 | Nhân vật và điểm tương tác tách khỏi nền; không bị che |
| Không nướng ánh sáng, trong suốt `[CHỜ-ÁNH-SÁNG]` | K5 | Không nắng, bóng đổ, viền sáng trong sprite; kính trong suốt thật; bóng hắt hẹp được chấp nhận đã ghi lý do vào báo cáo |
| Kích thước | K6 | Mỗi PNG ≤ giới hạn (§1.3); chi tiết đọc được ở kích thước thật |
| **Liền mạch và hợp lý** | K1–K6 + danh mục E1–E30 (§1.8.2) | 0 vật lơ lửng, 0 khe hở lộ, mọi dòng E đã dò và ghi kết quả |
| Ảnh cạnh nhau | Mô-đun cạnh nhân vật đã duyệt, ×2–4 | Cùng ngôn ngữ vẽ (nét, độ mềm, độ bão hoà) |
| Checklist | Sổ bẫy BT1–BT11 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

## 2.5 Mô-đun KHÔNG có trong REF1

REF1 không có: đầu toa, khớp nối, cửa ở trạng thái mở, các toa khác, mặt ngoài toa, cửa sổ/ghế ngoài khung hình. Không có REF thì **không tự bịa chi tiết nhận diện**.

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả; kiểm tra GDD và prefab (`ConnectorLeft/Right`, `ConnectorEnd_n`, `EndWallLeft/Right`) cho kích thước và vị trí có sẵn.
2. **Lập brief** (tầng C): nguồn (ảnh / mô tả của user / GDD / prefab), tên mô-đun, loại, kích thước (unit), đối tượng prefab, Sorting Layer, điểm bám, mô-đun đã duyệt để so cạnh (ít nhất 1).
3. **Phác 2–3 hướng** (ChatGPT vẽ khối, silhouette, chưa chi tiết) → user chọn một trước khi làm chi tiết *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Prompt** theo Phần 1 và §2.2 bước 4; đính mô-đun đã duyệt thay cho REF.
6. **Cổng thay thế** (không có REF để so hình/màu):
   - Ghép cạnh ≥ 1 mô-đun đã duyệt (cùng thang toạ độ) để so ngôn ngữ vẽ, độ bão hoà, độ dày nét.
   - K1 (ghép liền với mô-đun kề), K2, K3, K4, K5, K6.
   - Cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng".
   - Sổ bẫy.

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, QUYẾT ĐỊNH CỦA ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Train.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.6), đặc biệt nắng chéo của REF1.
2. Một mô-đun một ảnh (dạng B), để thay từng phần khi chốt ánh sáng/animation.
3. Vẽ đủ phần bị che (§1.8.1 nguyên tắc 3).
4. Không tự tách layer, không đổi cấu trúc prefab, không đổi `drawMode`/kích thước SpriteRenderer khi chưa được duyệt.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.5, §1.6, §2.2 bước 4, §2.4 (không nướng ánh sáng) | REF1 là thời điểm nào? Màu đo có khử ánh sáng REF không? Bóng của ghế/nhân vật lên sàn: sprite riêng hay Light 2D? |
| Animation | §1.8.1 nguyên tắc 3, §2.2 | Tay nắm treo và cột vịn: tĩnh hay lắc theo tàu? Cửa tàu có animation không? Cuộn parallax ngoài cửa sổ (thuộc `fe-animation`) |

**Quyết định của Art Lead `[CHỜ-QUYẾT]`** (cần trước khi viết skill chính thức)

| # | Câu hỏi | Chỗ ảnh hưởng |
|---|---|---|
| Q1 | Nắng chéo tạo bằng Light 2D + cookie, hay sprite "mảng nắng" chồng lên (đổi tông theo giờ)? | §1.6 |
| Q2 | ~~Kính cửa sổ: khung là sprite có lỗ, hay kính là lớp riêng?~~ **Trả lời (user 2026-12-06, DL-538):** khung là sprite có lỗ trong suốt (9-slice), cảnh ngoài ở Background phía sau | §1.7, §1.3.1 |
| Q3 | ~~Cửa tàu chỉ đóng hay có mở?~~ **Trả lời (user 2026-12-06, PROVISIONAL):** tạm chỉ đóng; cánh cửa là sprite riêng để sau thiết kế trạng thái mở / animation | §1.4, E11 |
| Q4 | ~~T1–T4 có khác nhau?~~ **Trả lời (user 2026-12-06, PROVISIONAL):** chung bộ lớp; khác nhau (nếu có) chỉ ở lớp đồ gắn tường; Prototype 1 có thể giống hệt | §1.4 |
| Q5 | Đầu toa và khớp nối trông thế nào? **Hướng (user 2026-12-06, PROPOSED):** vách trơn + cửa thông toa đóng có ô kính nhỏ; khớp nối = ống xếp nếp chàm đậm; xin ChatGPT 2–3 hướng, user chọn | §2.5 |
| Q6 | Tay nắm treo thuộc Environment hay Foreground? | §1.9 |
| Q7 | Kích thước chuẩn từng mô-đun và cách chia 32 unit. **Cách lặp đã duyệt (user 2026-12-06, DL-538):** tách lớp §1.3.1, nhóm `TrainArt`, Tiled/Sliced. Còn mở: kích thước từng mô-đun (theo prefab + thang đo, chốt khi ghép thử) | §1.3, §2.1 |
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
| BT2 | Nướng nắng chéo, bóng đổ, viền sáng của REF1 vào sprite; đổi giờ thì lệch | chép nguyên ánh sáng của ảnh REF | §1.6; K5; prompt cấm nắng/bóng (§2.2 bước 4) | Dự phòng |
| BT3 | Vẽ cảnh ngoài (trời, toà nhà, cầu, sông) vào kính/khung; mất parallax | coi cửa sổ là một phần của tranh | §1.7; E21, E28 | Dự phòng |
| BT4 | Đoán kích thước/lưới/số lượng thay vì đọc prefab; lệch anchor/marker | vẽ theo REF mà bỏ nguồn thứ hai (game) | Nguyên tắc nền 3; §2.1; K2 | Dự phòng |
| BT5 | Chép UI, nhân vật, bong bóng "Nói chuyện", bóng lá tiền cảnh trong REF1 vào art | prompt không liệt kê thứ cần loại trừ | §2.2 bước 4; E20 | Dự phòng |
| BT6 | Chỉ vẽ cho một màn hình (1/3 toa), không tính toa dài 32 unit, khe nối, lặp | coi REF1 là toàn bộ toa | Nguyên tắc nền 1; §1.2; E6 | Dự phòng |
| BT7 | Tile lộ lặp hoặc có khe khi cuộn | chi tiết duy nhất trong tile; biên không khớp pixel | §1.3; K1; E1, E2 | Dự phòng |
| BT8 | Cột, tay nắm, khung che nhân vật, NPC, nhãn, hover outline | không kiểm ở nhiều vị trí camera | E18; K3, K4 | Dự phòng |
| BT9 | Quy tắc hoặc số liệu bị áp cứng từ REF1 (ví dụ "ghế đỏ 4 chỗ", "hai cửa sổ cùng rộng", màu một mô-đun chép sang mô-đun khác) | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1, 5; §1.4; số đo ở `TRAIN_LOG.md` | Dự phòng. Bản nháp từng ghi "hai cửa sổ ~535 px mỗi cái"; đo thô cho thấy cửa sổ thứ hai hẹp hơn nhiều |
| BT10 | Đổi xương: marker, anchor, collider, ID, số ghế/cửa; hoặc đổi `drawMode`/kích thước khi chưa được duyệt | "sửa cho vừa art" | §2.1 ràng buộc; hỏi user trước | Dự phòng |
| BT12 | Màu ra quá đậm so với ý user | Lấy HEX từ vùng bóng REF (đã nhuốm ánh sáng lạnh của cảnh) ép vào prompt | Dùng ảnh kit đã duyệt làm chuẩn màu (§1.5); HEX nếu cần thì đo từ kit | Bảng kit vòng 02 (2026-12-06): đậm hơn vòng 01, user loại |
| BT13 | Ảnh "vẽ" ra mép răng cưa, khung tô phẳng tuyệt đối, số đo trùng ảnh trước tới từng số lẻ | ChatGPT **dùng code Python sửa ảnh cũ** thay vì vẽ; prompt có quá nhiều % chính xác / "bản lật y hệt" / đính ảnh cũ để sửa | Câu bắt buộc "dùng công cụ tạo ảnh, KHÔNG code"; tả tỉ lệ bằng lời (lệch vài % thì Claude cắt chỉnh); yêu cầu cứng mép mượt (anti-aliased); chấm thêm: phóng to 8× mép cong, vân = 0 là dấu hiệu code. User kiểm lúc gửi: ChatGPT hiện "Analyzing" / khối code → bảo vẽ lại bằng công cụ tạo ảnh | `train_wall\GPT_03` và `train_wall_short\GPT_01` (2026-12-06); GPT_03 giữ trong game (user: răng cưa không lộ ở cỡ thật) |
| BT14 | Mảnh nối liền toa (vách đầu toa, khớp nối) lệch dải ngang với toa: trần / dải chàm / chân tường không nối | Xin ChatGPT vẽ cả tấm, tả dải bằng % và một màu, trong khi toa có nhiều dải từ nhiều sprite | Dải ngang lấy từ chính sprite toa đã duyệt (cắt / lặp gương ở mép nối); ChatGPT chỉ vẽ "vật" (cửa, tay vịn, nếp) để dán lên | Vách đầu toa 2026-12-07 (`build_endwall.py`) |
| BT11 | Dùng số px ước lượng bằng mắt như số đo | bản nháp ghi INFERRED nhưng bị coi là quy tắc | Nguyên tắc nền 5; số dùng cho game lấy từ prefab (§2.1) | Dự phòng |
