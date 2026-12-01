# Backgrounds (cảnh ngoài cửa sổ, sân ga): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `BACKGROUND_SKILL_DRAFT.md`,
> ảnh REF1, và cấu trúc skill các thành phần trước. Chưa có lớp cảnh ngoài nào được vẽ theo skill này.
> **Khác các thành phần trước:** Backgrounds là thành phần mà **giờ trong ngày ảnh hưởng mạnh nhất** (bầu trời tự mang ánh sáng) và **có thể chuyển động** (cuộn parallax). Cả hai còn mở nên có nhiều đề xuất mặc định chờ Art Lead duyệt (Phần 3, thẻ `[CHỜ-QUYẾT]`).
> Các ngưỡng là điểm khởi đầu; Art Lead chốt sau khi thử một đoạn cảnh mẫu (§2.2).

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc về REF1, game, ánh sáng và chuyển động | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế: ngôn ngữ vẽ, lớp và độ sâu, vùng thấy và độ phủ, cấu trúc cửa sổ, bầu trời và giờ, tile và lặp, làm mềm, biến thể, màu, bóng/sáng, liền mạch và hợp lý, lớp, `data-part` | Mọi lớp cảnh ngoài |
| **Phần 2** | Làm việc với REF và với xương của game: hiện trạng, quy trình, công cụ, cổng kiểm tra, nhánh không có REF | Mọi lớp; 2.5 cho phần REF1 không có |
| **Phần 3** | Chưa chốt: ánh sáng, animation, đề xuất chờ Art Lead duyệt | Mọi lớp |
| **Phụ lục** | Sổ bẫy Backgrounds (BB) | Dò từng dòng trước khi báo xong |

**Đọc `ENVIRONMENT_COMMON.md` trước**, rồi `TRAIN_STYLE.md` §1.7 (cửa sổ và cảnh ngoài) vì cảnh ngoài chỉ thấy qua cửa sổ của toa. File này kế thừa và **không nhắc lại**:

| Kế thừa | Nội dung |
|---|---|
| `ENVIRONMENT_COMMON.md` §1.1 | Ngôn ngữ vẽ chung |
| `ENVIRONMENT_COMMON.md` §1.2 | Bóng và sáng (có ngoại lệ có kiểm soát cho bầu trời, §1.5 file này) |
| `ENVIRONMENT_COMMON.md` §1.3.1 | Năm nguyên tắc liền mạch |
| `ENVIRONMENT_COMMON.md` §1.3.2 E22–E30 | Lỗi kỹ thuật vector |
| `ENVIRONMENT_COMMON.md` §1.3.3 K1, K4, K5, K6 | Bài test chung |
| `ENVIRONMENT_COMMON.md` §1.4, §1.5, §2.1 | Sorting Layer chung, `data-part`, công cụ |
| `TRAIN_STYLE.md` §1.3, §1.7 | Giới hạn kích thước PNG; cửa sổ và cảnh ngoài (kính trong suốt, không vẽ cảnh vào khung) |

File đi kèm: `BACKGROUND_LOG.md` = mô tả sơ bộ REF1 và số đo thô. **Không phải quy tắc**; khi vẽ chỉ dùng làm điểm xuất phát cho kiểm kê (phải đo lại).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI lớp cảnh ngoài, không chứa màu/toạ độ của riêng một lớp | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI lớp | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Hồ sơ lớp, bảng kiểm kê, bảng màu, kích thước (unit), vùng phủ | CHỈ trong comment SVG của lớp đó |

Thấy mã màu hay toạ độ của một lớp lọt vào tầng A/B → chuyển về comment SVG (bẫy BB9).

**Thẻ trạng thái** (định nghĩa chung: `SKILL.md` §1.5): `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`, `[CHỜ-QUYẾT]` (liệt kê ở Phần 3).

---

## Nguyên tắc nền

1. **REF1 chỉ để đo và để xây/hiệu chỉnh skill, không phải khuôn.** REF1 chỉ lộ cảnh ngoài qua khoảng 3 ô (2 cửa sổ và 1 ô kính cửa), ở một thời điểm (14:32). Số đo và mô tả: `BACKGROUND_LOG.md`, không dùng làm quy tắc (bẫy BB9).
2. **Hai nguồn sự thật:** REF quyết định hình/màu; game (prefab, scene, camera) quyết định kích thước cửa sổ, vị trí, độ phủ cần vẽ. REF1 và prefab **không khớp** về kích thước và độ cao cửa sổ (`BACKGROUND_LOG.md` §3): lấy kích thước từ game.
3. **Cảnh ngoài là một "thế giới" riêng sau cửa sổ,** không phải một phần của toa. Chia lớp theo độ sâu; vẽ rộng hơn lỗ cửa sổ (có lề); thấy qua lỗ như một **toàn cảnh liền** chứ không phải mỗi cửa sổ một tranh.
4. **Bầu trời là ngoại lệ có kiểm soát của quy tắc "không nướng ánh sáng".** Trời tự mang giờ trong ngày, nên phải **tách thành lớp riêng** để đổi sau. Các lớp còn lại không được trộn nắng/bóng của toa vào (§1.5).
5. **Chuyển động (parallax/cuộn) chưa chốt.** Art phải sẵn sàng cuộn (tile, lề, tách lớp) mà **không giả định** cuộn và **không tự viết code** (`fe-animation`).
6. **Không tự bịa chi tiết ga, tuyến, biển tên.** Số px ước lượng bằng mắt không phải số đo (BB9).

---

# PHẦN 1. QUY TẮC THIẾT KẾ CẢNH NGOÀI

*(Tầng A. Dùng cho mọi lớp cảnh ngoài, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung

Kế thừa `ENVIRONMENT_COMMON.md` §1.1. Điểm riêng của cảnh ngoài:
- Mảng lớn, cạnh mềm, **ít chi tiết hơn toa** và nhạt hơn: nó nằm sau cùng và không được cạnh tranh với nhân vật (E19, K4).
- Không viền đen; mây và tán cây là khối bo tròn, không viền.
- **Không chữ trong ảnh:** biển ga, biển hiệu (nếu có) để trống hoặc do code/TMP vẽ (BE15).
- Cùng họ bảng màu với toa và nhân vật (`fe-common`); không neon, không đen tuyệt đối.

## 1.2 Lớp và độ sâu

Tách theo **độ sâu** để sau này cuộn parallax và đổi giờ được. REF1 cho thấy ba tầng; chia thành 5 lớp mặc định:

| Lớp | Tiền tố | Nội dung (theo REF1) | Tile? | Tint theo giờ |
|---|---|---|---|---|
| **Trời** | `BG_Sky_...` | Màu nền/gradient xanh, sáng dần về chân trời | Không (một ảnh hoặc gradient) | **Có**, lớp chính đổi giờ (§1.5) |
| **Mây** | `BG_Cloud_...` | Đám lớn, bo tròn, vài biến thể | Có thể | Có |
| **Xa** | `BG_City_Far` | Toà nhà xanh xám nhạt, cầu xa, hàng cây xa | Có | Có |
| **Giữa** | `BG_City_Near` | Toà nhà và cầu rõ hơn | Có | Có |
| **Gần** | `BG_River_...`, `BG_Trees_...` | Mặt sông, thuyền buồm, bụi cây sát đáy cửa sổ | Có; thuyền có thể là sprite riêng | Có |
| **Sân ga** (khi tàu dừng) | `BG_Station_<Tên>` | Không có trong REF1 | TBD | TBD (Q5) |

**Quy tắc độ sâu:**
- Lớp xa **nhạt hơn và ít tương phản hơn** lớp gần (phối cảnh khí quyển). Giá trị đo từng lớp từ REF.
- Phối cảnh khí quyển là **giá trị màu của lớp** (xa hơn thì nhạt hơn, trung tính xanh xám), **không** là "khói" ngả theo màu trời của một giờ cụ thể (BE12).
- Tỉ lệ vật theo độ sâu: thuyền, toà nhà, cầu nhất quán với lớp của nó (BE4).
- Tên `BG_City_Far`, `BG_City_Near` lấy từ ví dụ `FRONTEND_GUIDE` §3; số lớp thực tế do Art Lead chốt (Q3).

## 1.3 Vùng thấy và độ phủ

Chỉ cần vẽ phần **thấy qua lỗ cửa sổ** (4 cửa sổ + ô kính cửa) cộng lề; không vẽ cả màn hình, không vẽ cả đoàn tàu.

**Vùng ngang và dọc:**
- Kích thước và vị trí cửa sổ **đọc từ prefab/bảng lưới Train** (`TRAIN_STYLE.md`), không từ REF1. Greybox hiện: dải y ≈ 2.0–3.8 unit, 4 cửa sổ (3.8 và 5.3 unit rộng), cộng ô kính cửa (xem §2.1).
- Chiều cao cần vẽ ≈ chiều cao dải cửa sổ (~1.8 unit) + lề trên/dưới (đề xuất ≥ 0.2 unit mỗi phía).

**Độ phủ theo cách cuộn** (camera đi ~130 unit qua đoàn tàu, màn rộng ~10.4 unit, nên quãng cuộn ≈ 120 unit):

| Cách đặt lớp | Độ rộng cần vẽ | Ghi chú |
|---|---|---|
| **Gắn theo màn hình** (hệ số cuộn f = 0, cố định so với camera) | ≈ 10.4 unit + lề | Rẻ nhất; một đoạn panorama, không cần tile. Gắn dưới camera, không cần code |
| **Cố định trong thế giới** (f = 1) | ≈ 130 unit | Cần tile lặp; nhiều biến thể để khỏi lặp |
| **Cuộn parallax** (0 < f < 1) | ≈ 10.4 + 120 × f unit + lề | Cần code (`fe-animation`) |

- **Mỗi PNG ≤ giới hạn kích thước** (đề xuất 4096 px ≈ 11 unit, `TRAIN_STYLE.md` §1.3): lớp rộng hơn phải là tile.
- Vẽ như một **toàn cảnh liền** nhìn qua các lỗ: đường chân trời và cầu **cùng độ cao** ở mọi cửa sổ (BE2).

## 1.4 Cấu trúc cửa sổ và cảnh ngoài `[CHỜ-QUYẾT]`

Kế thừa `TRAIN_STYLE.md` §1.7 (đã chốt: kính trong suốt thật hoặc là lỗ; không vẽ cảnh ngoài vào khung/kính). Chưa chốt cấu trúc lớp (Q1, chung với Train):

| Phương án | Cách làm | Nhận xét |
|---|---|---|
| **A. Lỗ ở cả tường và `FarWall`** | Vẽ lại tường và `FarWall` có lỗ đúng 4 cửa sổ + ô kính cửa | Đơn giản về kỹ thuật; phải sửa `FarWall`, gắn chặt với bố cục cửa sổ |
| **B. Tường (Environment) có lỗ, cảnh ngoài ở Background phía trên `FarWall`** | Sprite tường/khung ở Environment có lỗ trong suốt; cảnh ngoài ở Background với `Order in Layer` cao hơn `FarWall`; không cần đục `FarWall` | **Đề xuất mặc định.** Vì cảnh ngoài chỉ nằm trong dải cửa sổ nên chỉ che `FarWall` ở dải đó, mà dải đó bị tường Environment che trừ phần lỗ |
| **C. Sprite Mask theo hình cửa sổ** | Cảnh ngoài chỉ hiện trong vùng mask | Linh hoạt nhưng thêm thành phần kỹ thuật |

Phương án B nhất quán với quy tắc kính trong suốt của Train. Cách chọn ảnh hưởng cả khung cửa sổ của Train, nên chốt chung (Q1).

## 1.5 Bầu trời và giờ trong ngày `[CHỜ-ÁNH-SÁNG]` `[CHỜ-QUYẾT]`

Khác toa và nhân vật (vẽ trung tính), bầu trời **tự nhiên mang ánh sáng** (xanh trưa, cam hoàng hôn, tối đêm). Quy tắc:

1. **Tách lớp trời** (màu/gradient riêng); lớp này là **lớp duy nhất** được phép mang màu của giờ trong ngày.
2. **Các lớp còn lại** (mây, xa, giữa, gần) vẽ ở **thời điểm chuẩn của REF1** (chiều, 14:32) nhưng **tách lớp**, để sau đổi bằng tint hoặc bộ khác. Không trộn lên chúng: mảng nắng chéo của toa, bóng đổ, phản chiếu kính (BE11).
3. **Prototype 1 chỉ có Ngày 1:** chốt **một thời điểm** (REF1) trước, nhưng thiết kế lớp tách rời để khỏi vẽ lại.
4. Hai hướng đổi giờ về sau (chưa chốt, Q4): (a) tách lớp trời + tint từng lớp bằng engine; (b) vẽ vài bộ hoàn chỉnh (sáng, chiều, hoàng hôn, tối) và đổi giữa chúng. Mặc định: (a).
5. Phần ngả hồng ở mặt dưới mây trong REF1 là ánh sáng: ghi vào comment SVG; giữ ở thời điểm chuẩn, không nhân bản sang giờ khác.
6. **Đo màu** theo ENV §1.2: lấy ở vùng không bị nắng toa chiếu vào kính; cảnh ngoài ở sau kính nên màu có thể bị kính/phản chiếu làm lệch: ghi chú khi đo.

Phần nắng chéo **trong toa** (chiếu qua cửa sổ) là ánh sáng của toa, không thuộc Backgrounds.

## 1.6 Tile và lặp

Lớp tile (xa, giữa, gần, mây) phải **ghép ngang liền** (kế thừa K1 của ENV):
- Hai đầu khớp pixel, chồng 1 px khi cần (BE6).
- **Vật dài** (cầu, đường chân trời) liền qua biên tile, không đứt (BE8).
- **Đủ biến thể** để không thấy lặp (cùng một đám mây, một toà nhà); chu kỳ lặp **khác nhau giữa các lớp** (BE7).
- Chỉ tile theo chiều ngang; chiều dọc là vùng thấy + lề (§1.3).

## 1.7 Làm mềm `[CHỜ-QUYẾT]`

REF1 hơi mềm; ARTGUIDE §5.3 cho blur nhẹ nền nhưng nhân vật và vật tương tác phải rõ nét. **Đề xuất mặc định (Q10):** không vẽ blur cứng vào sprite; cảnh ngoài ít chi tiết và cạnh mềm cùng mức môi trường (`ENVIRONMENT_COMMON.md` §1.1); độ mờ (nếu cần) do engine (Volume/shader). Nếu Art Lead chọn vẽ sẵn: chỉ lớp xa, mức nhẹ, nhất quán giữa các lớp (BE18).

## 1.8 Điểm nhìn ra cửa sổ, sân ga, các phạm vi chưa có REF

Không có trong REF1 nên **không tự bịa**; xử lý theo §2.5 và Phần 3:
- **Sân ga** khi tàu dừng (14 ga Ngày 1): chưa có tài liệu mô tả cảnh ga. Không bịa chi tiết nhận diện từng ga; lấy từ GDD hoặc hỏi (Q5).
- **Điểm nhìn ra cửa sổ** (`WindowViewpoint`/`EndingViewpoint`, Kết thúc 2): cảnh ngoài ở đó phải đủ đẹp khi nhìn gần (Q7).
- **Mini game chụp ảnh** (DL-507), **phía bên kia thành toa** (hàng ghế và cửa sổ đối diện): chưa rõ có cần cảnh ngoài không (Q8, Q9).

## 1.9 Biến thể

Ngôn ngữ vẽ chung không đổi.

| Yếu tố | Cần xét | Hướng điều chỉnh |
|---|---|---|
| **Lớp** | trời · mây · xa · giữa · gần · sân ga | Mỗi lớp một brief; tách để đổi giờ và cuộn |
| **Giờ trong ngày** | sáng · trưa · chiều · hoàng hôn · tối | Chỉ lớp trời mang giờ; các lớp khác vẽ ở thời điểm chuẩn và tint về sau (§1.5) |
| **Đoạn tuyến / ga** | sông-cầu-toà nhà · ga cụ thể | Prototype 1 một kiểu lặp (Q6); ga theo GDD, không bịa |
| **Cách đặt** | gắn màn hình · cố định thế giới · parallax | Theo Q2; art sẵn sàng cho cả ba (§1.3) |
| **Phía thành toa** | phía thấy · phía đối diện | Chỉ phía thấy (REF1); phía kia theo Q9 |
| **Toa** | T1–T4 cùng prefab | Cảnh ngoài không phụ thuộc toa trừ khi Art Lead quyết khác |

## 1.10 Màu

- **Màu mỗi lớp đo riêng** từ REF (≥ 5 điểm vùng phẳng); không dùng màu "chuẩn" chung cho trời, nước, cây.
- Cảnh ngoài **bão hoà vừa**, không cạnh tranh với nhân vật (K4); xa nhạt hơn gần.
- Bảng màu định hướng ở `fe-common` (trời `#548CDC` là màu thấy ở REF1; đo lại).
- Không chép màu từ lớp khác (bẫy BB9).

## 1.11 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `ENVIRONMENT_COMMON.md` §1.2, với ngoại lệ ở §1.5. Điểm riêng của cảnh ngoài:
- **KHÔNG vẽ:** nắng chéo/bóng/phản chiếu của **toa** lên cảnh ngoài; highlight kính; bóng đổ của khung cửa sổ.
- **ĐƯỢC vẽ:** bóng theo cấu trúc trong cảnh ngoài (mặt dưới mây, mặt khuất của toà nhà, bóng cây trên nước) **ở thời điểm chuẩn**, tách theo lớp; chỉ lớp trời mang màu giờ.
- **CHỜ CHỐT:** cách đổi giờ (tint/Volume hay bộ riêng, Q4); bao nhiêu phần bóng/sáng trong mây và toà nhà tách thành lớp riêng.

## 1.12 Liền mạch và hợp lý (tránh lỗi)

Kế thừa `ENVIRONMENT_COMMON.md` §1.3.1 (năm nguyên tắc) và §1.3.2 E22–E30. Dưới đây là phần riêng của cảnh ngoài.
Mã **BE1–BE20**. Báo cáo cuối ghi đã dò BE nào, BE nào không áp dụng.

**Cấu trúc và độ sâu**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| BE1 | Cảnh ngoài lộ ra ngoài lỗ cửa sổ (qua khe tường, khung, trụ) hoặc bị tường/`FarWall` che mất | Lỗ trong suốt đúng; `Order in Layer` đúng (§1.4); BK1 |
| BE2 | Đường chân trời/cầu **không cùng độ cao** qua các cửa sổ (mỗi cửa sổ một tranh) | Một toàn cảnh liền (§1.3); BK1 |
| BE3 | Mất độ sâu: mọi lớp cùng độ nhạt/tương phản, hoặc lớp xa đậm hơn lớp gần | Ba tầng, xa nhạt hơn (§1.2); K4 |
| BE4 | Tỉ lệ vật sai độ sâu (thuyền to hơn toà nhà, cầu dày hơn thuyền) | Đo từ REF; nhất quán theo lớp |
| BE5 | Vật chính tiếp tuyến với mép lỗ cửa sổ (toà nhà, thuyền đúng sát mép khung) nên trông bị "cắt" | Chừa khoảng thở giữa vật chính và mép lỗ; BK1 |

**Cuộn và lặp**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| BE6 | Khe nối giữa hai tile khi cuộn | Biên trùng pixel, chồng 1 px; K1, BK2 |
| BE7 | Lặp lộ rõ (cùng đám mây, toà nhà lặp đều) | Đủ biến thể; chu kỳ khác nhau giữa lớp |
| BE8 | Cầu/đường chân trời bị đứt ở biên tile | Vật dài liền qua biên |
| BE9 | Độ phủ thiếu: cuộn lộ mép trống (trái/phải/trên/dưới) ở đầu hoặc cuối đoàn tàu | Tính theo §1.3 + lề; BK2 kiểm đầu và cuối |
| BE10 | Vẽ phủ dư: cả 130 unit × cả màn hình thành một file khổng lồ | Chỉ vùng thấy + lề; tile; K6 |

**Ánh sáng và giờ**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| BE11 | Nướng nắng/bóng/phản chiếu kính của toa lên cảnh ngoài | ENV §1.2; mask loại trừ; K5 |
| BE12 | Trộn giờ hoặc không tách được lớp trời: trời một giờ, các lớp khác ngả theo giờ khác; hoặc "khói" xa nhuộm theo màu trời một giờ | Tách lớp trời; phối cảnh khí quyển là giá trị trung tính của lớp (§1.2); BK3 |
| BE13 | Tông cảnh ngoài lệch ngôn ngữ toa/nhân vật (quá bão hoà, neon) | So cạnh toa và nhân vật; K4 |

**Gameplay và nội dung**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| BE14 | Cảnh ngoài cạnh tranh nhân vật: chi tiết/tương phản cao ngay sau đầu nhân vật | Nền ít chi tiết, nhạt hơn; K4 |
| BE15 | Bịa chi tiết nhận diện (ga, biển, chữ) | Hỏi/GDD; không chữ trong ảnh (E30) |
| BE16 | Phản chiếu/highlight kính vẽ vào cảnh ngoài | Kính trong suốt thật (TRAIN §1.7); ENV §1.2 |
| BE17 | Chép UI, nhân vật, khung cửa, cột vịn tiền cảnh, nắng của toa từ REF1 vào art cảnh ngoài (mask thiếu loại trừ; cột vịn và nhân vật che một phần cảnh) | Mask REF loại trừ (§2.2 bước 2); phần bị che suy từ phần thấy |

**Kỹ thuật**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| BE18 | Blur vẽ cứng, không nhất quán giữa các lớp | Mờ do engine (Q10); hoặc nhất quán, chỉ lớp xa |
| BE19 | Nền không trong suốt ở chỗ cần (lớp mây/xa/giữa/gần phải trong suốt, chỉ lớp trời liền) | K5 trên nền caro (E28) |
| BE20 | Pivot/gốc toạ độ không nhất quán giữa các lớp nên không ghép/cuộn theo bảng được | Mọi lớp cùng quy ước pivot và hệ toạ độ, ghi trong comment SVG (E27) |

### 1.12.1 Bài test riêng của cảnh ngoài

Dùng K1, K4, K5, K6 của `ENVIRONMENT_COMMON.md` §1.3.3, thêm 3 bài:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| BK1 | **Thấy qua lỗ** | Xem qua cả 4 cửa sổ và ô kính cửa ở nhiều vị trí camera (đầu, giữa, cuối): chân trời/cầu cùng độ cao; không lộ ngoài lỗ; không thấy `FarWall`; vật chính không sát mép | BE1, BE2, BE5, BE17 |
| BK2 | **Cuộn và hai đầu** | Dời lớp (bằng tay trong Editor, không viết code) từ đầu tới cuối quãng cuộn theo cách đặt đã chọn (§1.3): không khe, không đứt cầu, không lộ lặp, không lộ mép trống | BE6, BE7, BE8, BE9 |
| BK3 | **Đổi tông** | Nhân màu thử (sáng/chiều/tối) lên từng lớp trên ảnh cảnh dựng lại: lớp trời đổi độc lập; không còn vệt nắng, halo, hay "khói" sai màu | BE11, BE12, BE13 |

Chưa có script: làm thủ công hoặc đề xuất thêm vào công cụ (`ENVIRONMENT_COMMON.md` §2.1).

## 1.13 Thứ tự lớp và Sorting Layer

Sorting Layer chung: `ENVIRONMENT_COMMON.md` §1.4. Riêng cảnh ngoài (**đọc lại từ prefab/scene**):

| Đối tượng | Sorting Layer | Ghi chú |
|---|---|---|
| Lớp trời, mây, xa, giữa, gần, sân ga | Background | Cảnh ngoài |
| `FarWall`, `Wall` (hai đoạn tường đầu toa) | Background (hiện tại) | **Thuộc Train, không phải cảnh ngoài**; dễ nhầm vì cùng layer (Q11, BB10) |
| Khung cửa sổ, tường, trụ (có lỗ trong suốt) | Environment | Thuộc `TRAIN_STYLE.md`; nằm **trên** cảnh ngoài |

**Thứ tự mặc định trong Background (sau → trước):** `FarWall` → trời → mây → xa → giữa → gần → sân ga. `Order in Layer` thật: đọc từ prefab/scene.

## 1.14 Quy ước `data-part`

Quy ước chung: `ENVIRONMENT_COMMON.md` §1.5. Tên gợi ý: `sky`, `cloud`, `skyline`, `bridge`, `river`, `boat`, `tree`, `platform`; cùng tên được dùng nhiều lần. Vùng trong suốt: `data-part="ignore"`.

---

# PHẦN 2. LÀM VIỆC VỚI REF VÀ VỚI XƯƠNG CỦA GAME

*(Tầng B. Dùng cho mọi lớp.)*

Như Train, Backgrounds có **hai nguồn** (ảnh REF và prefab/scene/camera). Bước 0 và bước 1 luôn đọc cả hai. Riêng cảnh ngoài, REF1 chỉ cho thấy **các lát nhìn qua lỗ**, nên phần còn lại của toàn cảnh là **suy ra và thiết kế**, phải ghi rõ "suy ra".
- Có ảnh REF cho lớp: làm theo 2.1 → 2.2 → 2.3 → 2.4.
- Không có (ban đêm, ga, hầm…): làm theo 2.5, rồi qua cổng thay thế ở 2.4.

## 2.1 Hiện trạng game và ràng buộc (BASELINE FOR TESTING)

**Đọc lại `Carriage.prefab`, scene, `CameraConfig.asset`, `TrainLayout` trước mỗi lần làm.**

| Điều | Hiện trạng |
|---|---|
| Art Backgrounds thật | **Chưa có.** `Frontend/WorldArt/Backgrounds/` chưa có file |
| "Cảnh ngoài" hiện nay | Chỉ là màu xanh nhạt phẳng của chính sprite `Window_n` (`#ADD1EB`), Sorting Layer `Environment`, order 1. Không sprite nào đóng vai trời, mây, cầu |
| Cửa sổ (greybox) | 4 ô: `Window_1` 3.8×1.8 tại x = 2.5; `Window_2` 5.3×1.8 tại x = 11.25; `Window_3` 5.3×1.8 tại x = 20.75; `Window_4` 3.8×1.8 tại x = 29.5; tâm y = 2.9, tức dải y ≈ 2.0–3.8 unit. Cộng ô kính cửa tàu (xem prefab) |
| Layer `Background` | Có sẵn (DL-411) nhưng chỉ chứa `Wall` và `FarWall` (32×4.4, xám sáng) của toa; **không phải cảnh ngoài** |
| Vấn đề cấu trúc | `FarWall` là mảng đặc phủ cả toa ở `Background`; cảnh ngoài ở cùng layer sẽ bị che hoặc cần lỗ/mask (§1.4) |
| Code parallax | **Không có** script nào cuộn nền. Foreground đã đề xuất "không parallax"; Backgrounds chưa chốt |
| Camera | Follow ngang, kẹp trong `TrainLayout.MinX…MaxX`; `orthographicSize 2.925` (PROPOSED); màn ~10.4 × 5.85 unit; tâm y = 2.2; nền camera hiện là màu xám tối (`#1F2126`) |
| Độ dài tàu | 4 toa × 32 unit + khớp nối ≈ **130 unit** (INFERRED; đọc lại `TrainLayout`) |
| Hành trình/giờ | 14 ga Ngày 1 (Bến Thành → Bến xe Suối Tiên, DL-119). Một ga = một đơn vị thời gian (DL-488). Có sự kiện `StationArrived` nhưng chưa có hình ảnh ga; `StationArrivalStub` chỉ là công cụ test. Prototype 1 chỉ có **Ngày 1**; ý định (ART_PLAN_FLAT_VECTOR §3): mỗi ngày một bộ màu cửa sổ nếu có Ngày 2–3 |
| Điểm nhìn ra cửa sổ | `GameplayMarkerKind.WindowViewpoint` và `EndingViewpoint` (một điểm cố định, kịch bản, DL-216, vị trí TBD): chỗ người chơi nhìn ra cửa sổ ở Kết thúc 2 |
| Thang đo | 1 unit ≈ 160.85 px REF1; PNG @2x, PPU 370 |

**Ràng buộc:**
1. **Thay áo, giữ xương:** chỉ thêm/đổi sprite. Không đổi collider, ID, marker, anchor, `Carriage.Validate()`. Đặt cảnh ngoài vào cảnh/prefab là **sửa prefab hoặc scene**: xin duyệt, một người sửa một lúc.
2. Cảnh ngoài ở `Background`, **sau** khung cửa sổ và tường của toa.
3. **Parallax, đổi giờ, sân ga là việc của nhiều skill:** Backgrounds chỉ cung cấp sprite. Cuộn thuộc `fe-animation` (`Animation/Parallax/`), tint/ánh sáng thuộc `fe-lighting-fx`. **Cần code là hỏi user trước** (`FRONTEND_GUIDE` §4.1).

## 2.2 Quy trình (có ảnh REF)

Tóm tắt: **Kiểm kê → Đo hình + quy đổi → Mask REF → Đo màu → Vẽ → Cổng kiểm tra → Sổ bẫy.**

Nên bắt đầu bằng **một đoạn cảnh mẫu** cho một cửa sổ rộng: trời + mây + toà nhà/cầu + sông + cây, **tách lớp** theo §1.2, tính đúng dải y của cửa sổ (theo bản nháp §8). Đặt vào Unity phía sau khung cửa sổ, **đứng yên trước**, so với REF1 ở kích thước thật; **sau đó mới thử cuộn**. **Chốt Q1 (cấu trúc cửa sổ) trước khi vẽ**, vì nó quyết định cả khung cửa sổ của Train.

### Bước 0. Kiểm kê (trước khi vẽ)

Lập bảng theo DANH MỤC CHUNG, ghi vào comment đầu SVG. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú. Điểm xuất phát: `BACKGROUND_LOG.md` §1 (phải đo lại).

**Hồ sơ lớp** (đầu bảng):
- tên lớp, tiền tố file (`BG_`…), loại (trời / tile / sprite đơn)
- độ sâu (xa/giữa/gần), cách đặt (gắn màn hình / thế giới / parallax) và hệ số f nếu có
- kích thước (unit) và độ phủ cần vẽ (§1.3); vùng y; lề
- Sorting Layer, `Order in Layer`, pivot
- thời điểm chuẩn (REF1 chiều) và phần mang màu giờ

**Danh mục vật thể:** trời (màu/gradient) · mây (từng đám) · toà nhà · cầu/đường cao · sông · thuyền · cây/bụi · (sân ga).

Ví dụ đúng: "cầu đường cao dạng dải ngang mảnh, trắng xanh nhạt, liền qua mọi cửa sổ"; sai: "cầu".
Sau khi vẽ, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.

### Bước 1. Đo hình và quy đổi

- `gridcrop.ps1` (phóng to, lưới 10 px) để đọc toạ độ; không đọc từ ảnh thu nhỏ; mép mờ thì quét hàng pixel.
- Đo **từng lát** thấy qua mỗi ô cửa sổ và ô kính cửa; ghi độ cao đường chân trời, cầu, toà nhà, thuyền ở từng ô; kiểm **chúng có cùng độ cao** không (BE2).
- **Dựng lại toàn cảnh liền:** ghép các lát vào một hệ toạ độ chung; phần không thấy trong REF1 là **suy ra/thiết kế**, ghi "suy ra".
- Quy đổi sang unit (1 unit = 160.85 px REF1); đối chiếu kích thước cửa sổ **từ prefab** (không từ REF1).

### Bước 2. Mask REF (trước khi vẽ)

- `mask_<ảnh REF>.svg` trong thư mục nháp; mỗi lớp ở bước 0 là 1+ đa giác có `data-part`.
- **Loại trừ khỏi mask** (BE17): khung cửa sổ, kính, trụ tường, ghế, nhân vật, cột vịn tiền cảnh, UI, bong bóng thoại, và nắng/phản chiếu của toa.
- Phần cảnh ngoài bị nhân vật/cột che: **suy từ phần thấy**.
- Đây là phép đo, làm xong rồi mới vẽ (để IoU không bị "tự khớp").

### Bước 3. Đo màu

- `pickset.ps1`, **≥ 5 điểm** ở vùng phẳng cho mỗi lớp, lấy trung vị; riêng **trời đo gradient ở nhiều độ cao** (chân trời → đỉnh).
- Đo ở vùng không bị nắng toa/phản chiếu kính; ghi chú nếu kính làm lệch (§1.5).
- Ghi bảng màu vào comment SVG; ghi riêng phần ngả hồng/cam là ánh sáng của thời điểm chuẩn.

### Bước 4. Vẽ

- Vẽ **tách lớp** theo §1.2; mỗi lớp trong `data-part` riêng (`ENVIRONMENT_COMMON.md` §1.5).
- Lớp trời liền; các lớp khác nền trong suốt.
- Tile: hai đầu khớp, vật dài liền qua biên (§1.6).
- Tuân §1.11 (không nướng ánh sáng của toa) và §1.12 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chạy các cổng ở §2.4, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục), danh mục BE1–BE20 (§1.12) và E22–E30 (`ENVIRONMENT_COMMON.md`), ghi kết quả vào báo cáo.
- Xuất PNG, gắn Unity theo `SKILL.md` §8.

## 2.3 Công cụ đo

Dùng chung: `ENVIRONMENT_COMMON.md` §2.1. Riêng cảnh ngoài:
- Chưa có công cụ ghép các lớp vào cảnh dựng lại, nhân màu thử theo giờ (BK3), hay dời lớp để thử cuộn (BK2): làm thủ công hoặc đề xuất thêm (hỏi Art Lead).
- `partcheck.ps1` (nếu dùng) chỉ so được **các lát thấy qua lỗ**, không so được toàn cảnh.

## 2.4 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Hình từng lớp | `partcheck.ps1` (nếu dùng được) trên các lát thấy qua lỗ → IoU mask REF vs bản vẽ; không thì onion + mắt | ≥ **0.90**; vật mảnh (cầu, thuyền) ≥ **0.80** + nhìn bằng mắt |
| Màu từng lớp | `partcheck.ps1` → ΔE2000 trung vị trên bản vẽ đứng riêng | < **5**; trời so ở nhiều độ cao |
| Thấy qua lỗ | BK1 | Chân trời/cầu cùng độ cao; không lộ ngoài lỗ; không thấy `FarWall` |
| Cuộn và hai đầu | BK2 | Không khe, không đứt, không lộ lặp, không mép trống |
| Đổi tông | BK3 | Lớp trời đổi độc lập; không vệt nắng/halo |
| Độ sâu và đọc gameplay | K4 | Nhân vật tách khỏi nền; xa nhạt hơn gần |
| Không nướng ánh sáng của toa, trong suốt `[CHỜ-ÁNH-SÁNG]` | K5; soát `data-light` | Không nắng/bóng/phản chiếu của toa; các lớp trừ trời trong suốt thật |
| Kích thước | K6 | Mỗi PNG ≤ giới hạn; lớp tile đúng độ phủ (§1.3) |
| **Liền mạch và hợp lý** | BK1–BK3 + K1, K4–K6 + danh mục BE1–BE20 và E22–E30 | 0 khe hở lộ, 0 đứt cầu, mọi dòng đã dò và ghi kết quả |
| Ảnh chồng lớp | Onion 50% + viền REF đè lên bản vẽ (các lát) | Viền ôm sát |
| Ảnh cạnh nhau | Cảnh ngoài cạnh toa, nhân vật đã duyệt | Cùng ngôn ngữ vẽ; nền nhạt hơn |
| Điểm tổng | `compare.ps1` sharp/soft | **Chỉ tham khảo** |
| Checklist | Sổ bẫy BB1–BB10 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

## 2.5 Lớp KHÔNG có trong REF1

REF1 không có: ban đêm, bình minh, hoàng hôn, trời mưa; sân ga hoặc ga dừng; tàu đi qua cầu hay hầm; phía bên kia thành toa; các đoạn khác của tuyến; cảnh ngoài khi camera ở toa khác; cảnh nhìn gần ở điểm nhìn ra cửa sổ. Không có REF thì **không tự bịa chi tiết nhận diện** (đặc biệt chi tiết từng ga).

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả; kiểm tra GDD, `Data/` và prefab. Không có mô tả cảnh ga thì **dừng và hỏi**.
2. **Lập brief** (tầng C, comment SVG): nguồn (ảnh / mô tả của user / GDD), tên lớp, loại, thời điểm, kích thước (unit), cách đặt, Sorting Layer, lớp đã duyệt để so cạnh (ít nhất 1).
3. **Phác 2–3 hướng** (bố cục, độ sâu, tông; chưa chi tiết) → user chọn một *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Vẽ** theo Phần 1; giờ khác (đêm, hoàng hôn) chỉ đổi **lớp trời và tint**, giữ nguyên cấu trúc lớp.
6. **Cổng thay thế:** ghép cạnh lớp đã duyệt; BK1–BK3, K1, K4–K6; cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng"; Sổ bẫy.

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, ĐỀ XUẤT CHỜ ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Backgrounds.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Tách lớp trời; các lớp khác ở thời điểm chuẩn REF1; không trộn ánh sáng của toa (§1.5, §1.11).
2. Không giả định cuộn; không tự viết code; không sửa prefab/scene khi chưa được duyệt.
3. Không tự bịa chi tiết ga/tuyến.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng/giờ | §1.5, §1.9, §1.11, §2.2 bước 3, §2.4 | Cách đổi giờ của trời và các lớp (tint/Volume hay bộ riêng)? Các lớp khác có cần tách phần sáng/bóng không? |
| Animation | §1.3, §1.6, BK2 | Cảnh ngoài có cuộn không, tốc độ, hướng (`fe-animation`)? |

**Đề xuất chờ Art Lead duyệt `[CHỜ-QUYẾT]`** (mỗi câu có đề xuất mặc định; skill tạm theo mặc định)

| # | Câu hỏi | Đề xuất mặc định | Chỗ ảnh hưởng |
|---|---|---|---|
| Q1 | **Cấu trúc cửa sổ:** lỗ ở cả tường và `FarWall` (A), tường có lỗ và cảnh ngoài trên `FarWall` (B), hay Sprite Mask (C)? (Chung `TRAIN_STYLE.md` Phần 3, Q2.) | **B** | §1.4 |
| Q2 | **Cảnh ngoài cố định hay cuộn?** Prototype 1 có cần cuộn không? | **Gắn theo màn hình (f = 0), không cuộn** trong Prototype 1: chỉ cần vẽ ~10.4 unit + lề, không cần tile hay code. Gắn dưới camera cần duyệt sửa scene. Phương án khác: cố định trong thế giới (cần ~130 unit/tile) | §1.3 |
| Q3 | Số lớp và tỉ lệ cuộn từng lớp | **5 lớp** (trời, mây, xa, giữa, gần); tỉ lệ cuộn để sau (cần code) | §1.2 |
| Q4 | Giờ trong ngày và cách đổi màu trời | **Một thời điểm** (REF1 chiều 14:32) trước; tách lớp trời; hướng (a) tint từng lớp | §1.5 |
| Q5 | Sân ga có vẽ không? Khác nhau theo 14 ga hay chỉ vài ga chính? | **Hoãn**; không có tài liệu mô tả cảnh ga; không bịa; lấy từ GDD | §1.8, §2.5 |
| Q6 | Cảnh dọc tuyến: theo ga/giờ hay lặp một kiểu? | **Một kiểu lặp** (sông, cầu, toà nhà) cho Prototype 1 | §1.9 |
| Q7 | Điểm nhìn ra cửa sổ (Kết thúc 2): cần cảnh riêng chi tiết hơn không? | Dùng cùng cảnh; chi tiết hơn nếu Art Lead yêu cầu | §1.8 |
| Q8 | Mini game chụp ảnh (DL-507): có chụp cảnh ngoài không? | Không (chưa có yêu cầu) | §1.8 |
| Q9 | Phía bên kia thành toa: có cần cảnh ngoài không? (DL-201: hàng đối diện chỉ là trang trí) | Không | §1.8, §1.9 |
| Q10 | Làm mềm: vẽ sẵn hay Volume/shader? | **Engine**; không vẽ blur cứng | §1.7 |
| Q11 | Phạm vi Backgrounds có gồm `FarWall`/`Wall` (đang ở layer `Background`) không? | **Không**: Backgrounds = cảnh ngoài; `FarWall`/`Wall` thuộc Train | §1.13, BB10 |

Giới hạn kích thước PNG: theo Train (`TRAIN_STYLE.md` Phần 3, Q9). Số lớp parallax: liên quan `TRAIN_STYLE.md` Q8.

---

# PHỤ LỤC. SỔ BẪY (BACKGROUNDS)

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể nằm ở danh mục BE (§1.12) và E22–E30 (`ENVIRONMENT_COMMON.md`); Sổ bẫy này giữ lỗi ở mức quy trình.
Chưa thử vẽ Backgrounds nên **mọi dòng dưới đây là dự phòng**.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| BB1 | Vẽ cảnh ngoài thành một ảnh khổng lồ cho cả đoàn tàu (~130 unit), không tách lớp | chép REF1 như một bức tranh | Nguyên tắc nền 3; §1.2, §1.3; BE10 | Dự phòng |
| BB2 | Nướng nắng, bóng, phản chiếu kính của toa vào cảnh ngoài | chép nguyên ánh sáng của ảnh REF | §1.11; K5; BE11 | Dự phòng |
| BB3 | Nướng giờ của REF1 (chiều) vào mọi lớp không tách được; đổi giờ thì lệch | không tách lớp trời | §1.5; BK3; BE12 | Dự phòng |
| BB4 | Vẽ cảnh ngoài vào khung/kính cửa sổ, hoặc vẽ khung cửa vào cảnh ngoài | coi cửa sổ là một phần tranh (đã chốt cấm, `TRAIN_STYLE.md` §1.7) | §1.4; BE1, BE16 | Dự phòng |
| BB5 | Mỗi cửa sổ một tranh riêng nên chân trời lệch giữa các ô | không dựng lại toàn cảnh liền | §1.3; BE2; BK1 | Dự phòng |
| BB6 | Giả định có parallax/cuộn, tự thêm code hoặc sửa scene khi chưa được duyệt | "làm cho xong" | Nguyên tắc nền 5; §2.1 ràng buộc; hỏi user | Dự phòng |
| BB7 | Tự bịa chi tiết ga, tuyến, biển tên | không có tài liệu cảnh ga | Nguyên tắc nền 6; §2.5; hỏi GDD | Dự phòng |
| BB8 | Chép UI, nhân vật, cột vịn tiền cảnh, nắng của toa trong REF1 vào cảnh ngoài | mask không loại trừ | §2.2 bước 2; BE17 | Dự phòng |
| BB9 | Áp cứng REF1 (một cầu, một sông, một thuyền, đúng 3 ô, y cửa sổ) cho mọi cảnh; lấy kích thước cửa sổ từ REF1 thay vì prefab; số px ước lượng bằng mắt như số đo | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1, 2, 6; §1.9; số đo ở `BACKGROUND_LOG.md` | Dự phòng. REF1 và greybox lệch về kích thước và độ cao cửa sổ (`BACKGROUND_LOG.md` §3) |
| BB10 | Nhầm `FarWall`/`Wall` (layer `Background`) là cảnh ngoài, hoặc sửa chúng khi vẽ cảnh ngoài | cùng layer nên dễ lẫn | §1.13; Q11 | Dự phòng |
