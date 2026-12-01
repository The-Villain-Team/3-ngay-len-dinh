# Characters: phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **BASELINE FOR TESTING**. Cập nhật 2026-11-30: tổng quát hoá quy tắc (không bám
> hình dáng một nhân vật), thêm §1.6 (liền mạch và hợp lý), thêm Phần 3 (ánh sáng/animation chưa chốt), chuyển số liệu và kết quả
> thử nghiệm từ REF1 sang `CHARACTER_LOG.md`. Các ngưỡng là điểm khởi đầu; Art Lead chốt sau vài nhân vật nữa.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 5 nguyên tắc về cách dùng REF1 và cách đọc file này | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế nhân vật: ngôn ngữ vẽ chung, tỉ lệ, biến thể theo nhân vật, màu, bóng/sáng, liền mạch và hợp lý, thứ tự lớp, `data-part` | Mọi nhân vật |
| **Phần 2** | Làm việc với ảnh REF: quy trình, công cụ, cổng kiểm tra, nhánh không có REF | Mọi nhân vật; 2.4 cho nhân vật không có REF |
| **Phần 3** | Ánh sáng và animation: CHƯA CHỐT, ràng buộc tạm | Mọi nhân vật |
| **Phụ lục** | Sổ bẫy: các lỗi quy trình đã gặp hoặc dự phòng | Dò từng dòng trước khi báo xong |

File đi kèm: `CHARACTER_LOG.md` = nhật ký và số liệu đo từ REF1. **Không phải quy tắc**; khi vẽ không cần đọc.

**Nhân vật có bộ điều tra** (chi tiết như đồng hồ, kẹp tóc, huy hiệu, băng gạc, hình xăm mà người chơi điều tra được): các chi tiết đó là một phần của nhân vật và theo thêm `INVESTIGATE_STYLE.md` (cùng độ nổi, chi tiết dùng chung, vùng điều tra).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI nhân vật, không chứa màu/toạ độ của riêng ai | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI nhân vật | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Brief, bảng kiểm kê, bảng màu, toạ độ của từng nhân vật | CHỈ trong comment SVG của nhân vật đó |

Thấy mã màu hay toạ độ của một nhân vật lọt vào tầng A/B → chuyển về comment SVG (bẫy B9).

**Thẻ trạng thái dùng trong file:**
- `[CHỜ-ÁNH-SÁNG]`: quy tắc phụ thuộc quyết định về ánh sáng (Phần 3; định nghĩa chung: `SKILL.md` §1.5). Làm theo mức "tạm" ghi tại chỗ.
- `[CHỜ-ANIMATION]`: quy tắc phụ thuộc quyết định về animation (Phần 3).
- Khi Phần 3 được chốt, tìm hai thẻ này để sửa.

---

## Nguyên tắc nền

1. **REF1 chỉ để đo và để xây/hiệu chỉnh skill, không phải khuôn hình dáng.** REF1 chỉ có vài nhân vật; game sẽ có nhiều nhân vật khác
   về tuổi, vóc dáng, tóc, trang phục, phụ kiện. Số liệu, màu, kết quả đo từ REF1 nằm ở `CHARACTER_LOG.md`, không dùng làm quy tắc (bẫy B9, B12).
2. **Hai loại quy tắc, không lẫn:**
   - **Ngôn ngữ vẽ chung** (giống nhau ở mọi NPC, theo ARTGUIDE: cùng độ dày nét, mức chi tiết, cách vẽ tóc và bóng): §1.1.
   - **Biến thể theo nhân vật** (khác nhau theo brief/REF của từng người): §1.2, §1.3.
3. **Nguồn thông tin cho từng nhân vật:** có ảnh REF → đo từ REF (Phần 2). Không có REF → brief từ user/GDD + so cạnh nhân vật đã duyệt (§2.4). Không tự bịa chi tiết nhận diện.
4. **Mốc số trong file là khoảng tham khảo**, không áp cứng. Nhân vật cụ thể lệch mốc thì ghi lý do trong brief.
5. **Ánh sáng và animation chưa chốt** (Phần 3). Sprite không được mang sẵn ánh sáng (§1.5).

---

# PHẦN 1. QUY TẮC THIẾT KẾ NHÂN VẬT

*(Tầng A. Dùng cho mọi nhân vật, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung (giống nhau ở mọi NPC)

**Nét và viền**
- Không viền ngoài quanh bộ phận; tách bộ phận bằng **khác màu**.
- Nét bên trong (nếp, gấu, đỉa, rãnh tách lọn) mảnh 1–1.5 px REF1, màu = base đậm/nhạt hơn một chút.
- Nét phụ kiện mảnh (gọng kính…) ~3.6 px REF1.

**Làm mềm cạnh**
- Cả nhóm nhân vật `feGaussianBlur stdDeviation .45` (mềm cạnh).

**Mức chi tiết**
- Mảng màu **phẳng** là chính. Bóng chỉ chiếm phần nhỏ của mảng (ngưỡng ở §2.3).
- Ít chi tiết nhỏ; chi tiết nào cũng phải đọc được ở kích thước hiển thị thật (F28).

**Mắt, miệng, biểu cảm** (mặc định của style; đổi khi brief yêu cầu và Art Lead duyệt)
- Mắt: **elip dọc đặc**, không tròng trắng; mắt thứ hai (nếu thấy) nhỏ hơn chút.
- Không vẽ miệng khi REF/brief không có. Biểu cảm nằm ở chân mày, hướng nhìn, tư thế.

**Bộ phận có hình đặc trưng**
- Cổ áo, túi, giày, mũ… vẽ đúng **loại** đã kiểm kê (bẫy B2).

## 1.2 Tỉ lệ và bộ phận chính

**Mốc tham khảo (tương đối, theo chiều cao đầu của CHÍNH nhân vật đó)**

| Thứ | Mốc | Ghi chú |
|---|---|---|
| Đầu | ≈ 1/4 chiều cao nhân vật; không chibi (ARTGUIDE) | Mốc đo trên 2 nhân vật REF1 (người lớn/thiếu niên). Trẻ em, người cao tuổi, vóc dáng khác: xem §1.3 |
| Mắt | bán kính dọc ≈ 6.5–7%, ngang ≈ 3–3.5% chiều cao đầu | Quy đổi từ số đo REF1 |
| Cổ (đoạn lộ) | ≈ 10–20% chiều cao đầu, hẹp hơn mặt nhiều | |
| Tay | bề ngang ≈ 18–20% chiều cao đầu | Theo vóc dáng |

Chiều cao nhân vật (unit) và tỉ lệ đầu/thân/chân: **ghi trong brief của từng nhân vật** (§2.1 bước 0, §2.4). Chiều cao người lớn tham chiếu: xem `SKILL.md` §2.2.

**Đầu và mặt**
- Hướng nhìn mặc định: nghiêng 3/4 hoặc nghiêng hẳn (game side-view).
- Hình mặt cụ thể theo brief/REF. Cách vẽ mặc định của style khi nhìn nghiêng: mép trước gần thẳng, **hàm phía trước bo tròn**, góc sau bo nhỏ.

**Cổ**
- Ngắn, hẹp hơn mặt, một màu khác da mặt (tối hơn nếu REF/brief có) `[CHỜ-ÁNH-SÁNG]`. Không gradient dài.

**Tay**
- Mặc định gần thẳng; bàn tay là đầu tròn. Tay áo (nếu có) phồng che đầu cánh tay. Tư thế tay theo REF/brief.

**Tóc**
- Tách lớp theo **cấu trúc thật của kiểu tóc**: khối sau/đỉnh (khối chính) · phần phủ trước mặt (mái, nếu có) · lọn che mép mặt/trước vai (nếu có).
- Tóc dài hoặc có mái: đủ 3 lớp. Tóc ngắn, xoăn, búi, buộc, trọc, đội mũ/khăn: kiểm kê ghi lớp nào có, lớp nào không. **Không ép 3 lớp.**
- Ngọn/đuôi tóc đúng kiểu tóc, đúng số lọn và vị trí trên REF/brief. Định hướng:

| Kiểu tóc | Đuôi / đường viền |
|---|---|
| Thẳng dài | Ngọn nhọn, tách lọn |
| Cắt ngang (bob…) | Đuôi bo hoặc vuông có bậc nhẹ |
| Xoăn, sóng | Đuôi bo lượn, đường viền gợn |
| Ngắn, cua | Viền sát đầu, ít lọn |
| Búi, đuôi ngựa | Khối buộc nối từ một điểm buộc, gốc thắt rõ |
| Trọc, hói, thưa | Không có (hoặc ít) khối tóc; lộ da đầu đúng chỗ |

- Mái có chỗ so le / khe hở nếu REF/brief có.

## 1.3 Biến thể theo nhân vật

Mỗi nhân vật mới phải xét từng dòng dưới đây khi lập brief. Ngôn ngữ vẽ chung (§1.1) **không đổi**, chỉ đổi hình và tỉ lệ.

| Yếu tố | Cần xét | Hướng điều chỉnh (định tính; số cụ thể chốt qua phác thảo với Art Lead) |
|---|---|---|
| **Độ tuổi** | trẻ em · thiếu niên · người lớn · người cao tuổi | Trẻ em: đầu và mắt tương đối lớn hơn, thân-chân-tay ngắn hơn, ít chi tiết. Người cao tuổi: dáng, tóc (thưa/bạc theo brief), nếp mặt rất tối giản. Vẫn không chibi |
| **Vóc dáng** | gầy · cân đối · đậm · cao · thấp | Đổi bề ngang thân, vai, hông, tay, chân và độ rộng cổ; giữ ngôn ngữ vẽ chung |
| **Tóc** | dài · ngắn · xoăn · tết · búi/buộc · trọc · mũ/khăn | Theo bảng ở §1.2; mỗi kiểu có lớp và đuôi riêng |
| **Trang phục** | áo/quần/váy/khoác/đồng phục | Xác định loại (cổ áo, tay áo, gấu, ống quần) ở kiểm kê; mỗi loại có nếp và mép riêng, không dùng chung hình |
| **Phụ kiện** | kính · mũ · túi · balo · gậy · khăn · đồ cầm tay | Mỗi phụ kiện có điểm bám (F23, F24) và thứ tự lớp riêng |
| **Dáng** | đứng · ngồi · đi | Đổi trục, vị trí chân/hông và điểm tiếp xúc sàn/ghế (F20, F21). Dáng `Sit`/`Walk` còn TBD, xem `SKILL.md` §2.4 |
| **Điểm nhận diện** | silhouette riêng (tóc, màu áo, phụ kiện, dáng) | Nhận ra từ xa, không dựa vào khuôn mặt (fe-common/ARTGUIDE) |

## 1.4 Màu

- Màu mỗi nhân vật khác nhau, kể cả da, mắt, tóc. **Không dùng màu "chuẩn" chung cho da, mắt, tóc.** Lấy theo REF hoặc brief.
- Không chép màu từ nhân vật khác (bẫy B4).
- Nhân vật có REF: đo màu từ REF (§2.1 bước 3), không đoán, không áp quy tắc ngả màu chung.
- Màu trung tính (trắng, kem, be, xám) trong REF đã nhuốm ánh sáng cảnh. Với nhân vật có REF: **lấy đúng số đo**, không "sửa" về trắng/kem chuẩn, không nhuộm thêm `[CHỜ-ÁNH-SÁNG]`.
- Nhân vật không có REF: chọn màu theo brief, trong bảng màu định hướng của `fe-common`, rồi so cạnh nhân vật đã duyệt về độ sáng và độ bão hoà (§2.4).

## 1.5 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Ánh sáng dự kiến do Unity đảm nhận nên **sprite không được mang sẵn ánh sáng**. Cơ chế cụ thể chưa chốt (Phần 3); quy tắc tạm:

**KHÔNG vẽ vào sprite chính**
- Viền sáng (rim light), vệt sáng/highlight theo hướng.
- Bóng đổ (cast shadow) một hướng.
- Bóng dưới chân.
- Ánh màu của nguồn cụ thể (cửa sổ, đèn, nắng).
- Chuyển sắc sáng–tối giả.
- Nếu REF có những thứ này: bỏ khỏi sprite chính, ghi vào comment SVG để xử lý sau.

**ĐƯỢC vẽ (khác màu theo cấu trúc, không phụ thuộc hướng sáng)**
1. **Bộ phận phía sau / khuất**: cả mảng một màu tối hơn (tay sau, chân/ống quần sau, giày sau). Đây là 2 bộ phận khác nhau, không phải "chia đôi một mảng".
2. **Nếp/gấu**: nét mảnh.

**CHỜ CHỐT (làm tối thiểu, đánh dấu để gỡ được)**
- Bóng hắt hẹp dưới vật che (dưới mái, cằm, tay áo, mép gấu): chỉ vẽ khi REF/brief có và thật cần để đọc được hình khối. Gắn `data-light="baked"` lên các phần tử này để sau này gỡ bằng script.
- Màu đo từ REF vốn chứa ánh sáng của REF (xem §1.4); việc "khử" ánh sáng này chưa quyết.

Mọi màu bóng lấy từ REF/brief, không suy từ quy tắc ngả màu chung.

## 1.6 Liền mạch và hợp lý (tránh lỗi hình dáng)

Mục đích: nhân vật đọc được như một cơ thể thật đơn giản hoá, không có bộ phận lơ lửng, gãy khớp, sai vật lý.
Quy tắc áp dụng cho mọi nhân vật. Cách kiểm: §2.3, dòng "Liền mạch và hợp lý".

### 1.6.1 Năm nguyên tắc nền

1. **Mỗi bộ phận có một "mẹ" để bám.** Tóc → đầu; tai → đầu; cổ → đầu + thân; tay → vai; chân → hông; giày → chân; phụ kiện → điểm treo hoặc bàn tay. Không có mẹ = lơ lửng.
2. **Chồng mép, không chỉ chạm mép.** Bộ phận con chồng vào bộ phận mẹ khoảng 2–3 px REF1, phần chồng nằm dưới lớp che.
3. **Vẽ đủ phần bị che**, để lớp trên che; không cắt cụt đúng sát mép lớp che (cũng chống lỗi B11 và chừa chỗ cho animation `[CHỜ-ANIMATION]`).
4. **Trọng lực:** vải, tóc, dây, túi rủ xuống; vật nặng kéo dây căng. Không bay ngược khi không có lý do.
5. **Một góc nhìn nhất quán:** đầu, mắt, thân, chân, giày, phụ kiện cùng một góc nhìn (3/4 hoặc nghiêng); không trộn hai góc.

### 1.6.2 Danh mục lỗi và cách tránh

Mã F1–F30. Báo cáo cuối ghi đã dò F nào, F nào không áp dụng.

**Tóc**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F1 | Lọn tóc mọc vô lý: từ giữa trán, từ trên mặt, hoặc đầu lọn không thuộc khối nào | Mỗi lọn truy ngược được về gốc (chân tóc, đường rẽ, khối tóc sau) và đi theo hướng rủ. Lọn trước vai xuất phát từ cạnh đầu/sau tai |
| F2 | Tóc hở khỏi đầu: lộ da đầu giữa các khối tóc, lộ trán trên mái (B11) | Khối tóc sau phủ trọn hộp sọ; mặt vẽ đủ trán nằm dưới mái; mái bắt đầu ở đường chân tóc |
| F3 | Silhouette tóc phình hoặc cụt: "mũ bảo hiểm", thùy phình một bên, đuôi cụt | Bám đường viền đo/brief; đuôi đúng kiểu tóc (§1.2); không phình thêm |
| F4 | Tóc xuyên thân, vai, dây đeo, hoặc xếp lớp sai | Tóc sau nằm sau thân; lọn trước nằm trên vai; chọn rõ tóc nằm trên hay dưới dây đeo và giữ nhất quán |
| F5 | Tóc không có khối lượng: quá nhiều lọn nhỏ, hoặc mỏng như sợi | Ít lọn lớn theo khối; rãnh tách lọn là nét mảnh |

**Đầu và mặt**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F6 | Tai lơ lửng hoặc sai chỗ: dán ngoài đầu, quá cao/thấp, thấy cả hai tai ở góc nghiêng | Tai nằm trong hộp sọ, chiều dọc khoảng từ chân mày đến đáy mũi, ở nửa sau mặt theo hướng nhìn; tóc che nếu tóc phủ |
| F7 | Mắt/chân mày sai chỗ: nằm ngoài mặt, bị mái che nửa, hướng nhìn lệch hướng đầu | Mắt nằm trong mặt, hướng nhìn khớp hướng đầu; so vị trí đường mắt với nhân vật đã duyệt (người lớn: khoảng giữa chiều cao đầu; trẻ em thấp hơn) |
| F8 | Kính/mũ không bám đầu: gọng không nối tai, kính lơ lửng | Gọng chạy tới tai, cầu kính trên sống mũi; ở góc nghiêng thấy một gọng. Mũ ôm đầu, không nổi |
| F9 | Đầu không nối cổ: cổ xiên, lệch, hoặc chui vào giữa mặt | Cổ nằm dưới cằm/hàm phía sau, gốc cổ cắm vào thân dưới cổ áo; trục đầu–cổ–thân liên tục |
| F10 | Mặt đối xứng gương ở dáng nghiêng, trông phẳng | Mắt/mày xa nhỏ hơn hoặc bị mũi che; chỉ thấy một tai; cằm theo hướng nhìn |

**Thân và tay**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F11 | Tay không nối vai: tay bắt đầu giữa ngực, hoặc hở giữa tay áo và cánh tay | Tay bắt đầu ở điểm vai; tay áo phủ đầu cánh tay và chồng mép |
| F12 | Tay quá dài/ngắn, khuỷu sai chỗ | Khi buông thẳng, đầu ngón khoảng giữa đùi (tham khảo); so ảnh nhân vật đã duyệt cùng kiểu |
| F13 | Bàn tay như cái bóng hoặc cục tròn; cầm vật mà vật xuyên tay | Bàn tay là khối có hướng; khi cầm, ngón/bàn tay phủ lên vật, vật không xuyên qua |
| F14 | Thân cứng như ống; vai–hông lệch trục | Vai và hông là hai khối lệch nhẹ theo dáng; thân thu theo vóc dáng |

**Quần áo**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F15 | Chân không nối ống quần: hở giữa gấu quần và cổ chân, hoặc cổ chân đè lên gấu (B11) | Ống quần kết thúc phía trên cổ chân; cổ chân nằm DƯỚI lớp quần, lộ đoạn ngắn, chồng mép 2–3 px; giày nối với cổ chân |
| F16 | Áo/quần xuyên nhau; thắt lưng đứt hoặc lệch eo | Mép áo nằm trên eo hoặc rủ trên quần; thắt lưng một dải liên tục qua eo |
| F17 | Nếp vải vô cớ, không có điểm chịu lực | Nếp xuất phát từ khớp (vai, khuỷu, hông, đầu gối), ít nếp, kết thúc ở gấu/mép |
| F18 | Vải/tóc bay ngược, gấu không rủ | Theo nguyên tắc 4 (§1.6.1); chỉ bay khi dáng/brief có lý do (đang đi, có gió) |
| F19 | Cổ áo/nút lệch: cổ áo không ôm cổ, hai vạt sai góc, nút nằm ngoài nẹp | Cổ áo đi vòng quanh gốc cổ; nút thẳng hàng trên nẹp, thu hẹp theo góc nhìn |

**Chân và dáng**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F20 | Chân không chạm sàn: giày lơ lửng hoặc chìm dưới sàn; hai chân lệch sàn vô lý | Đáy giày chạm đường sàn (`y = 0`) hoặc mặt ghế; chân xa cao hơn chút nếu có phối cảnh; kiểm trên onion với đường sàn |
| F21 | Mất thăng bằng: trọng tâm ngoài đế; nghiêng mà không bù | Đường dọc từ giữa thân rơi vào giữa hai bàn chân; phụ kiện nặng một bên thì người nghiêng ngược nhẹ. Dáng ngồi: hông trên ghế, đùi và gối đúng hướng, bàn chân chạm sàn hoặc gác |
| F22 | Giày/chân thành hộp, hai chân cùng hướng cứng đơ (B1) | Chân trước/sau lệch nhẹ về hướng và độ mở; giày có mũi và gót |

**Phụ kiện**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F23 | Túi/dây lơ lửng: dây không bắt đầu từ vai hoặc không kết thúc ở túi; túi cách xa cơ thể | Dây liên tục từ điểm treo đến vật; túi rủ dưới điểm treo, tựa vào hông/đùi; dây căng nếu nặng, chùng nếu nhẹ |
| F24 | Phụ kiện thiếu điểm tựa (đồng hồ không ở cổ tay, balo không quai, gậy không chạm tay và sàn) | Mỗi phụ kiện ghi "điểm bám" ở kiểm kê |
| F25 | Phụ kiện xuyên cơ thể hoặc thứ tự lớp sai (túi đè tay sai chỗ) | Theo REF/brief, chọn trước/sau rõ ràng (§1.7) |

**Kỹ thuật vector**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F26 | Khe hở/halo giữa hai mảng kề nhau (lộ sau blur) | Chồng mép 0.5–1 px; mảng dưới tô đầy phía dưới mảng trên; kiểm trên nền tối và nền sáng |
| F27 | Đường cong gãy hoặc lăn tăn: nhiều điểm neo, tiếp tuyến không liên tục | Ít điểm, nút trơn; zoom ×4 kiểm |
| F28 | Chi tiết nhỏ hơn ngưỡng đọc, mất sau blur hoặc ở kích thước thật | Nét ≥ 1 px REF1; bỏ chi tiết không đọc được ở kích thước hiển thị thật |
| F29 | Bị cắt mép khung: tóc, túi, đế giày chạm viền `viewBox` | Chừa lề đủ quanh silhouette (blur + phần nhô); khoảng ~6 px REF1 là mốc tham khảo |
| F30 | Mảng rời, đốm lạc sau khi gộp path | Test liền khối (§1.6.3) |

### 1.6.3 Sáu bài test (dùng ở cổng §2.3)

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| T1 | **Liền khối** | Bản sao SVG: đặt mọi phần tử một màu, xuất PNG, đếm mảng rời | Lơ lửng, đốm lạc (F1, F6, F23, F24, F30) |
| T2 | **Bóng đen (silhouette)** | Tô đen nhân vật, nhìn ở kích thước thật; nếu có REF thì so cạnh bóng đen REF | Tóc "mũ", tay ống, giày hộp, silhouette không riêng (B1, F3, F22) |
| T3 | **Trọng lực** | Kẻ đường dọc từ trọng tâm xuống sàn; kiểm chân chạm sàn, dây/vải rủ | F18, F20, F21, F23 |
| T4 | **Khớp ×4** | Zoom ×4 từng chỗ nối: vai, cổ, hông, cổ tay, cổ chân, gốc tóc, tai | F2, F9, F11, F15, F16 |
| T5 | **Nền tối/sáng** | Xem bản vẽ đứng riêng trên nền đen và nền trắng | Halo, khe hở, ánh sáng nướng (F26, B13) |
| T6 | **Kích thước thật** | Xem ở kích thước hiển thị thật (1 unit = 160.85 px REF1) | F28 |

Chưa có script cho T1 (đếm mảng rời): làm thủ công, hoặc đề xuất thêm vào công cụ (hỏi Art Lead).

## 1.7 Thứ tự lớp mẫu (sau → trước)

Đây là **mặc định**. Bớt lớp không có, thêm lớp cho bộ phận riêng của nhân vật, đổi vị trí "trước/sau" theo REF/brief.

**Nhóm 1. Sau người**
1. bóng dưới chân `[CHỜ-ÁNH-SÁNG]` (tạm: không đưa vào sprite chính, §1.5)
2. phụ kiện sau người
3. **tóc sau** (khối tóc phía sau, nếu có)
4. tay/chân phía sau (nếu bị thân che)

**Nhóm 2. Thân dưới và chân**
5. trang phục dưới (quần, váy…)
6. tay sau (nếu nằm trước trang phục dưới, xem REF)
7. cổ chân + giày/dép

**Nhóm 3. Thân trên**
8. thân áo trên
9. cổ
10. cổ áo
11. thắt lưng / chi tiết eo (nếu có)

**Nhóm 4. Phụ kiện và tay trước**
12. lọn tóc trước vai (nếu nằm dưới phụ kiện)
13. phụ kiện trước người (túi…)
14. tay trước
15. tay áo
16. lọn tóc trước vai (nếu nằm trên tay áo)
17. dây đeo / quai

**Nhóm 5. Đầu**
18. tai
19. **mặt** (vẽ đủ cả trán)
20. bóng mái trên trán (nếu có) `[CHỜ-ÁNH-SÁNG]`
21. **mái / tóc phủ trước mặt** (nếu có)
22. **lọn trước mặt** (nếu có)
23. mắt, chân mày
24. kính / mũ / phụ kiện đầu
25. vật cầm tay (trước bàn tay)

Vị trí "trước/sau" của tay, lọn tóc, dây đeo: **xem trên REF/brief** rồi đặt.

## 1.8 Quy ước `data-part`

- Mỗi phần tử nằm trong `<g data-part="tên">` hoặc có `data-part` riêng; cùng tên được dùng nhiều lần (vd. tóc sau + mái + lọn = `hair`).
- Bóng dưới chân (nếu vẽ để xem): `data-part="ignore"`.
- Phần tử ánh sáng/bóng hắt chờ chốt (§1.5): thêm `data-light="baked"`.
- Nét không tô (stroke) phải ghi `fill="none"` **trên chính phần tử**, không để kế thừa từ `<g>` (partcheck tô màu theo phần tử).
- Tên `data-part` trong SVG trùng tên trong mask.

---

# PHẦN 2. LÀM VIỆC VỚI ẢNH REFERENCE

*(Tầng B. Dùng cho mọi nhân vật.)*

**"Ảnh REF" = ảnh tham chiếu của chính nhân vật đó.** Hiện REF1 là ảnh duy nhất; nhân vật mới có thể có ảnh khác.
- Có ảnh REF: làm theo 2.1 → 2.2 → 2.3.
- Không có ảnh REF: làm theo 2.4, rồi qua cổng thay thế ở 2.3.

## 2.1 Quy trình (có ảnh REF)

Tóm tắt: **Kiểm kê → Đo hình → Mask REF → Đo màu → Vẽ → Cổng kiểm tra → Sổ bẫy.**

### Bước 0. Kiểm kê (trước khi vẽ)

Lập bảng theo DANH MỤC CHUNG, ghi vào comment đầu SVG. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú.

**Hồ sơ chung** (đầu bảng):
- nhóm tuổi · vóc dáng · chiều cao (unit) · tỉ lệ đầu/thân/chân · hướng nhìn · dáng (Stand/Sit/Walk)
- điểm nhận diện từ xa (silhouette)
- biến thể so với mốc §1.2 và lý do

**Bộ phận:**
- tóc sau · mái · lọn trước · buộc/búi (nếu có)
- mặt (hình, chân mày, mắt, miệng, đặc điểm riêng: nốt ruồi, kính…)
- tai · cổ
- áo trên (loại cổ áo, tay áo, nút, túi)
- áo dưới (loại, túi, ly, gấu)
- tay ×2 (tư thế bàn tay, trước/sau vật nào)
- giày/dép
- phụ kiện (túi, mũ, đồng hồ, balo, điện thoại…): mỗi cái ghi **điểm bám** (F24)
- thần thái/dáng

Ví dụ đúng: "cổ sơ mi nhọn 2 vạt"; sai: "cổ áo".
Sau khi vẽ, đánh `[x]` từng dòng; dòng chưa `[x]` = chưa xong.
Nhân vật có bộ điều tra: thêm vào kiểm kê danh sách điểm điều tra của nhân vật (từ `Data/Investigate/<NPC>.json`) theo `INVESTIGATE_STYLE.md` §2.2 bước 2.

### Bước 1. Đo hình

- `gridcrop.ps1` (phóng to, lưới 10 px) để đọc toạ độ.
- Chỗ mép mờ thì quét hàng pixel (in màu theo x trên vài y) để biết biên thật.
- Không đọc toạ độ từ ảnh thu nhỏ.

### Bước 2. Mask REF (trước khi vẽ)

- `mask_<ảnh REF>.svg` trong thư mục nháp; mỗi bộ phận ở bước 0 là 1+ đa giác có `data-part`, thứ tự sau → trước.
- Mask **loại bỏ** viền sáng, vệt sáng, bóng đổ (§1.5) `[CHỜ-ÁNH-SÁNG]`.
- Đây là phép đo, làm xong rồi mới vẽ (để IoU không bị "tự khớp").

### Bước 3. Đo màu

- `pickset.ps1`, **≥ 5 điểm** ở vùng phẳng giữa mảng cho mỗi bộ phận, lấy trung vị.
- Đo riêng màu bóng ở vùng bóng thật (chỉ loại bóng được phép, §1.5).
- `maxdev` lớn = có điểm rơi vào mép/bóng → đổi điểm.
- Ghi bảng màu vào comment SVG.

### Bước 4. Vẽ

- Vẽ theo "Thứ tự lớp" (§1.7). Mọi phần tử nằm trong một `data-part` (§1.8).
- Hình cuối của tóc, mặt, áo, quần, phụ kiện lớn, giày, tay là `path` bám toạ độ đo.
- **Không** dùng `ellipse/rect/circle` làm hình cuối cho các bộ phận đó (được dùng cho mắt, nút, cổ chân nhỏ).
- Tuân §1.5 (không nướng ánh sáng) và §1.6 (liền mạch).

### Bước 5. Cổng kiểm tra

- Chạy các cổng ở §2.3, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao

- Dò **Sổ bẫy** (Phụ lục) và danh mục F1–F30 (§1.6.2), ghi kết quả vào báo cáo.
- Xuất PNG, gắn Unity theo `SKILL.md` §8.

## 2.2 Công cụ đo

Công cụ nằm ngoài repo: `D:\Project\3ngaylendinh\art-wip\tools\`.

| Script | Việc | Cú pháp / kết quả |
|---|---|---|
| `pickset.ps1` | Đo màu: trung vị từng bộ phận + `maxdev` | `pickset.ps1 -Src REF1.png -Sets "tóc:x,y x,y x,y x,y x,y;mặt:..."` |
| `scene.ps1` | Ghép nhân vật vào cảnh dựng lại `art-wip\uikit\ref1.svg`, thay nhóm cũ | `scene.ps1 -Char <svg> -Out <png> [-From <dòng> -To <dòng>]`; `-From/-To` là dòng của nhóm cần thay trong `ref1.svg` (giá trị đã dùng: `CHARACTER_LOG.md`) |
| `partcheck.ps1` | Bảng IoU/ΔE/dark% + `partdiff.png` (xanh = trùng, đỏ = REF có mình thiếu, lam = mình thừa, vàng = sai bộ phận) + `onion.png` + `report.txt`. Chạy ~1 phút (Edge headless) | `partcheck.ps1 -Char <svg> -Mask <mask.svg> -Mine <ảnh scene.ps1> -OutDir <thư mục>` |
| `compare.ps1` | Ảnh cạnh nhau + sharp/soft | như cũ |
| `gridcrop.ps1` | Phóng to REF có lưới toạ độ 10 px | như cũ |
| `export.ps1` | Xuất SVG → PNG | như cũ |

Thư mục làm việc:
- Nháp: `fe-experiment\work\<asset>\` (mask, scene, pc_*, cmp_*).
- Kết quả: `fe-experiment\result\<asset>\`.

Chưa có công cụ cho T1 (đếm mảng rời) và kiểm `data-light`: làm thủ công hoặc đề xuất thêm.

## 2.3 Cổng kiểm tra (phải qua HẾT)

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Hình từng bộ phận | `partcheck.ps1` → IoU mask REF vs bản vẽ | ≥ **0.90**; bộ phận nhỏ (< ~300 px hoặc bề ngang < 8 px: cổ chân, cổ, mắt, quai, điện thoại) ≥ **0.80** + nhìn bằng mắt |
| Màu nền từng bộ phận | `partcheck.ps1` → ΔE2000 trung vị (đo trên bản vẽ đứng riêng, không qua grade của cảnh) | < **5**; nét mảnh (gọng kính) bỏ qua ΔE, xem bằng mắt |
| Lượng bóng `[CHỜ-ÁNH-SÁNG]` | cột `dark%R / dark%M` | bóng của mình ≤ ~30% mảng và không vượt REF rõ rệt; REF có bóng theo cấu trúc (§1.5) mà mình 0% → xem lại; bóng/sáng do ánh sáng không tính |
| Không nướng ánh sáng `[CHỜ-ÁNH-SÁNG]` | Xem bản vẽ đứng riêng trên nền tối/sáng (T5); soát phần tử có `data-light` | Không có viền sáng, vệt sáng, bóng đổ, bóng chân trong sprite chính; phần tử `data-light="baked"` đã ghi lý do |
| **Liền mạch và hợp lý** | Sáu bài test T1–T6 (§1.6.3) + danh mục F1–F30 (§1.6.2) | 0 bộ phận lơ lửng, 0 khớp hở/gãy, mọi dòng F đã dò và ghi kết quả |
| Ảnh chồng lớp | `onion.png`: REF · mình · chồng 50% + viền REF hồng | viền hồng ôm sát mọi bộ phận |
| Ảnh cạnh nhau | `compare.ps1` (vùng nhân vật, đầu, thân, ×2–4) | nhìn bằng mắt theo Sổ bẫy |
| Điểm tổng | `compare.ps1` sharp/soft | **chỉ tham khảo** (bị nền cảnh dựng lại làm lệch; không dùng để báo đạt) |
| Checklist | Sổ bẫy B1–B15 + bảng kiểm kê đủ `[x]` | ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

Nhân vật không có REF: các cổng cần mask (IoU, ΔE, onion) thay bằng cổng thay thế ở §2.4 bước 6; cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng" **vẫn áp dụng đủ**.

## 2.4 Nhân vật KHÔNG có ảnh REF

Đây sẽ là trường hợp phổ biến. Không có REF thì **không tự bịa chi tiết nhận diện** (kiểu tóc, phụ kiện, màu đặc trưng).

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả. Kiểm tra `NpcIds.cs` và GDD cho thông tin có sẵn.
2. **Lập brief** (tầng C, ghi vào comment đầu SVG):

   | Mục | Ghi |
   |---|---|
   | Nguồn | ảnh tham chiếu / mô tả của user / GDD (ghi rõ nguồn từng mục) |
   | NPC_ID | đúng ID trong `NpcIds.cs` |
   | Nhóm tuổi, vóc dáng, chiều cao (unit) | theo §1.3 |
   | Tóc | kiểu, độ dài, màu |
   | Mặt, biểu cảm | hình mặt, chân mày, đặc điểm riêng |
   | Trang phục | áo trên, áo dưới, giày (loại cụ thể) |
   | Phụ kiện | loại và điểm bám |
   | Dáng | Stand / Sit / Walk |
   | Điểm nhận diện từ xa | silhouette riêng của nhân vật này |
   | Nhân vật đã duyệt để so cạnh | ít nhất 1 |

3. **Phác 2–3 hướng silhouette** (bóng đen, chưa chi tiết) → user chọn một trước khi vẽ chi tiết *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (§2.1 bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Vẽ** theo Phần 1 (ngôn ngữ vẽ chung + biến thể theo brief), không có mask nên không có bước đo hình/màu từ REF.
6. **Cổng thay thế** (thay cho IoU/ΔE/onion):
   - Đo các tỉ lệ ở §1.2 trên bản vẽ, đối chiếu brief.
   - Ghép cạnh ≥ 1 nhân vật đã duyệt (cùng thang toạ độ REF1) để so tỉ lệ, chiều cao đầu, cỡ mắt, độ dày nét, độ bão hoà.
   - Kiểm silhouette riêng: có phân biệt được với các NPC khác không (T2).
   - Cổng "Liền mạch và hợp lý" và "Không nướng ánh sáng" (§2.3).
   - Sổ bẫy.

---

# PHẦN 3. ÁNH SÁNG VÀ ANIMATION (CHƯA CHỐT)

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Characters. Khi chốt xong sẽ quay lại sửa các chỗ gắn thẻ.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.5).
2. Giữ SVG chia theo `data-part` (§1.8) để sau này có thể xuất tách lớp.
3. Vẽ đủ phần bị che (§1.6.1 nguyên tắc 3).
4. Không tự tách layer, không xuất nhiều PNG cho một dáng, không đổi cây NPC trong scene khi chưa được duyệt. Hiện NPC trong scene chỉ có một `Body` (`SKILL.md` §8.3).

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.2 (cổ), §1.4 (màu trung tính), §1.5, §1.7 (bóng chân, bóng mái), §2.1 bước 2, §2.3 (lượng bóng, không nướng ánh sáng), `SKILL.md` §2.3 (chừa chỗ bóng chân) | REF1 là thời điểm nào, có coi là "chuẩn" không? Màu đo từ REF có khử ánh sáng REF không? Bóng chân tách riêng hay vẽ trong sprite? Pivot: Custom hay Bottom Center (FRONTEND_GUIDE §4)? |
| Animation | §1.6.1 nguyên tắc 3, §1.8 | Cấp nào (đổi pose, chuyển động Transform, tách layer, bone)? Mắt/tay có tách layer không? Có lật trái/phải nhân vật không? NPC đám đông vẽ tay hay đổi palette? |

---

# PHỤ LỤC. SỔ BẪY

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2. Số liệu của các ví dụ: `CHARACTER_LOG.md`.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể của từng vùng cơ thể nằm ở danh mục F (§1.6.2); Sổ bẫy này giữ lỗi ở mức quy trình.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| B1 | Bộ phận thành blob/chữ nhật/bán nguyệt/ống (tóc "mũ bảo hiểm", giày hộp, tay ống) | dùng hình mặc định thay vì bám đường viền | bước 1–2 (§2.1), path theo toạ độ đo; IoU từng bộ phận | Thử nghiệm 1: tóc khối tròn, tay sau ống thẳng |
| B2 | Sai loại (cổ Peter Pan thay cổ sơ mi nhọn…) | đoán loại, không nhận diện | bước 0 (§2.1) ghi tên loại cụ thể; so ảnh phóng to | Thử nghiệm 1: cổ áo nhọn bị vẽ thành cổ tròn bản to |
| B3 | Thiếu chi tiết nhận diện nhỏ (chân mày, nút, túi quần, nốt ruồi, khe mái) | không có danh mục | bước 0 (§2.1) + tick `[x]` | Thử nghiệm 1: thiếu chân mày phải, túi quần |
| B4 | Màu bị "trôi" | đoán màu / áp quy tắc ngả màu chung / chép màu nhân vật khác | pickset ≥ 5 điểm, ΔE từng bộ phận | Thử nghiệm 1: tai lệch màu. Thử nghiệm 2: chép màu mắt từ nhân vật 1 |
| B4b | Thấy màu "lệch" bằng mắt nhưng đo không lệch | ngữ cảnh/hình dáng làm mắt đánh lừa | luôn đo ΔE trước khi sửa màu | Thử nghiệm 1: túi/quần/giày thấy lệch nhưng ΔE nhỏ |
| B5 | Bóng sai cấu trúc: mảng bóng rộng/đậm ở vùng nhỏ; hoặc thiếu bóng hắt | quy tắc bóng chung | §1.5; cột dark% | Thử nghiệm 1: cổ tô gradient dài sáng |
| B6 | Artifact trang trí (highlight elip, nét thừa, nét bóng đè lên tóc) | thêm hình không theo khối; sai thứ tự lớp | không vẽ sáng (§1.5); lớp bóng nằm DƯỚI lớp che | Thử nghiệm 1: elip sáng ngang trên tóc |
| B7 | Mặt trống, dáng cứng | bỏ chân mày/hướng nhìn | bước 0 (§2.1) có dòng biểu cảm/thần thái | Thử nghiệm 1: mất chân mày |
| B8 | Điểm cao nhưng hình sai | điểm tổng trung bình cả vùng | cổng theo bộ phận + onion + mắt | Thử nghiệm 1: sharp cao nhưng gần hết bộ phận trượt |
| B9 | Quy tắc chung chứa số liệu của 1 nhân vật | ghi màu/toạ độ mẫu vào skill | tầng C chỉ trong comment SVG; số đo REF1 ở `CHARACTER_LOG.md` | Skill cũ ghi màu da/tóc/mắt một nhân vật làm quy tắc |
| B10 | IoU = 1.000 cho bộ phận nhỏ | mask và bản vẽ cùng một hình học (tự khớp) | mask làm trước, từ gridcrop/quét pixel; tin onion hơn IoU ở bộ phận nhỏ | Thử nghiệm 2: mắt |
| B11 | Bộ phận bị che lộ ra ở mép (trán lộ trên mái, cổ chân đè gấu quần) | hình bên dưới quá to / sai lớp | mặt vẽ đủ trán nhưng nằm dưới mái; xem partdiff | Thử nghiệm 1 lần 2: hở đỉnh "cửa sổ" mái, cổ chân đè gấu |
| B12 | Quy tắc hoặc tỉ lệ bị áp cứng từ hình dáng một nhân vật (tóc dài, kính, túi đeo, áo sơ mi, tỉ lệ người lớn) sang nhân vật khác | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1–4; xét từng dòng §1.3 khi lập brief | Dự phòng (chưa gặp thực tế) |
| B13 | Ánh sáng nướng sẵn trong sprite (viền sáng, vệt sáng, bóng đổ, bóng chân) | chép nguyên ánh sáng của ảnh REF | §1.5; test T5; soát `data-light` | Dự phòng (chưa gặp thực tế) |
| B14 | Bộ phận lơ lửng, khớp hở, vật lý sai | vẽ từng mảng riêng, không kiểm kết nối | §1.6 (năm nguyên tắc, F1–F30, T1–T6) | Dự phòng (chưa gặp thực tế) |
| B15 | Khe hở/halo giữa các mảng sau blur | hai path chỉ chạm mép | F26; test T5 | Dự phòng (chưa gặp thực tế) |
