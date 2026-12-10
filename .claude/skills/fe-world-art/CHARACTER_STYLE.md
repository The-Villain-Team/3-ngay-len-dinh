# Characters: phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **BASELINE FOR TESTING**. Cập nhật 2026-11-30: tổng quát hoá quy tắc (không bám
> hình dáng một nhân vật), thêm §1.6 (liền mạch và hợp lý), thêm Phần 3 (ánh sáng/animation chưa chốt), chuyển số liệu và kết quả
> thử nghiệm từ REF1 sang `CHARACTER_LOG.md`. Các ngưỡng là điểm khởi đầu; Art Lead chốt sau vài nhân vật nữa.
>
> **Cập nhật 2026-12-03 (DL-539, DL-540): ChatGPT vẽ nhân vật.** Quy trình hiện tại là **Phần 2A** (theo mẫu M1 trong `fe-common/PROMPT_EXAMPLES.md`).
> Phần 1 đã chỉnh theo REF và kết quả thử (§1.1, §1.2, §1.5); Phần 1 dùng để **soạn thẻ nhân vật và chấm ảnh**.
>
> **Cập nhật 2026-12-03 (DL-541, user duyệt): đã bỏ phần dự phòng SVG** (quy trình vẽ SVG, `data-part`/`data-light`, mask, cổng IoU/ΔE/onion,
> công cụ đo, F26/F27/F30, T1, B10, B15, §1.8, §2.2, §2.3). Bản cũ nằm trong lịch sử Git. Mã và số mục còn lại giữ nguyên, chỗ trống là chỗ đã bỏ.
>
> **Cập nhật 2026-12-03 (làm thật nhân vật đầu tiên, Báo, 5 vòng; user yêu cầu tổng quát hoá):** thêm quy trình đề xuất template cho từng nhân vật (§2A.1 bước 0), hàng
> thẻ Mặt/Tay/AGE LOOK (§2A.2), **bảng tuổi §2A.6**, **khung thấy/che theo góc §2A.7**, các dòng chấm mới (§2A.4), bẫy B19–B23. Quy tắc viết prompt chặt: `fe-common/PROMPT_GUIDE.md` §0, §2.5; mẫu: M4.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 5 nguyên tắc về cách dùng REF và cách đọc file này | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế nhân vật: ngôn ngữ vẽ chung, tỉ lệ, biến thể theo nhân vật, màu, bóng/sáng, liền mạch và hợp lý, thứ tự lớp | Mọi nhân vật |
| **Phần 2A** | **Làm việc với ChatGPT**: quy trình, thẻ nhân vật, ảnh tham chiếu, chấm ảnh, **bảng tuổi (§2A.6)**, **khung thấy/che theo góc (§2A.7)** | Mọi nhân vật |
| **Phần 2** | Danh mục kiểm kê (§2.1 bước 0) và brief khi chưa có thiết kế (§2.4) | Khi soạn thẻ nhân vật |
| **Phần 3** | Ánh sáng và animation: CHƯA CHỐT, ràng buộc tạm | Mọi nhân vật |
| **Phụ lục** | Sổ bẫy: các lỗi quy trình đã gặp hoặc dự phòng | Dò từng dòng trước khi báo xong |

File đi kèm: `CHARACTER_LOG.md` = nhật ký và số liệu đo từ REF1. **Không phải quy tắc**; khi soạn prompt hay chấm ảnh không cần đọc.

**Nhân vật có bộ điều tra** (chi tiết như đồng hồ, kẹp tóc, huy hiệu, băng gạc, hình xăm mà người chơi điều tra được): các chi tiết đó là một phần của nhân vật và theo thêm `INVESTIGATE_STYLE.md` (cùng độ nổi, chi tiết dùng chung, vùng điều tra).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI nhân vật, không chứa màu/toạ độ của riêng ai | Phần 1 |
| **B. Quy trình + chấm** | Dùng cho MỌI nhân vật | Phần 2A, Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Brief, thẻ nhân vật, bảng màu (HEX) của từng nhân vật | CHỈ trong `<Tên>.prompt.md` / `PROMPT_<nn>.md` của nhân vật đó |

Thấy mã màu hay số đo của một nhân vật lọt vào tầng A/B → chuyển về file prompt của nhân vật (bẫy B9). Ngoại lệ có chủ đích: `fe-common/PROMPT_EXAMPLES.md`
giữ nguyên văn prompt mẫu M1 (Báo) làm ví dụ, không phải quy tắc.

**Thẻ trạng thái dùng trong file:**
- `[CHỜ-ÁNH-SÁNG]`: quy tắc phụ thuộc quyết định về ánh sáng (Phần 3; định nghĩa chung: `SKILL.md` §1.5). Làm theo mức "tạm" ghi tại chỗ.
- `[CHỜ-ANIMATION]`: quy tắc phụ thuộc quyết định về animation (Phần 3).
- Khi Phần 3 được chốt, tìm hai thẻ này để sửa.

---

## Nguyên tắc nền

1. **REF là khuôn phong cách và khuôn người (body template), không phải khuôn nội dung.** REF chỉ có hai nhân vật; game có nhiều nhân vật khác
   về tuổi, vóc dáng, tóc, trang phục, phụ kiện. Chép từ REF: **cách vẽ và khuôn người** (tỉ lệ, mặt, tay, mức đơn giản, viền). Không chép: mặt, tóc,
   quần áo, màu của hai nhân vật REF ("Do not copy their faces, hair, clothes or colors", M1). Số đo REF1 ở `CHARACTER_LOG.md` (bẫy B9, B12).
2. **Hai loại quy tắc, không lẫn:**
   - **Ngôn ngữ vẽ chung** (giống nhau ở mọi NPC, theo ARTGUIDE: cùng độ dày nét, mức chi tiết, cách vẽ tóc và bóng): §1.1.
   - **Biến thể theo nhân vật** (khác nhau theo brief/REF của từng người): §1.2, §1.3.
3. **Nguồn thông tin cho từng nhân vật:** nội dung (tuổi, tóc, quần áo, phụ kiện, chi tiết điều tra) từ GDD/`CHARACTERDOCS.docx`/JSON/user → thẻ nhân vật (§2A.2);
   phong cách từ ảnh REF + nhân vật đã duyệt (§2A.3). Không tự bịa chi tiết nhận diện.
4. **Mốc số trong file là khoảng tham khảo**, không áp cứng. Nhân vật cụ thể lệch mốc thì ghi lý do trong brief.
5. **Ánh sáng và animation chưa chốt** (Phần 3). Sprite không được mang sẵn ánh sáng (§1.5); prompt dùng câu ánh sáng của M1.

---

# PHẦN 1. QUY TẮC THIẾT KẾ NHÂN VẬT

*(Tầng A. Dùng cho mọi nhân vật, dù có REF hay không.)*

## 1.1 Ngôn ngữ vẽ chung (giống nhau ở mọi NPC)

> Mỗi mục có **câu prompt** (tiếng Anh, từ M1) để dùng nguyên văn.

**Nét và viền** — prompt: *the same outline (thin, soft, slightly darker than the local color)*
- Viền ngoài **mảnh, mềm, đậm hơn màu tại chỗ một chút** (thấy trên REF và kết quả M1); không viền đen dày. Bộ phận tách nhau bằng khác màu + viền mảnh này.
- Nét bên trong (gấu, rãnh tách lọn tóc) rất ít, cùng kiểu viền. Nét phụ kiện (gọng kính) cũng mảnh.

**Làm mềm cạnh**
- Cạnh mềm như REF (prompt: *soft*).

**Mức chi tiết** — prompt: *the same level of simplification (flat soft cel-shading, almost no fabric folds, no muscle or joint lines)*
- Mảng màu **phẳng** là chính; bóng mềm chiếm phần nhỏ; gần như không nếp vải, không đường cơ/khớp.
- Ít chi tiết nhỏ; chi tiết nào cũng phải đọc được ở kích thước hiển thị thật (F28).

**Mắt, mũi, miệng, biểu cảm** — prompt: *the same face style (small solid dark oval eyes, no nose, no mouth)*
- Mắt: **elip dọc đặc, nhỏ, màu tối**, không tròng trắng; mắt thứ hai (nếu thấy) nhỏ hơn chút. **Không mũi, không miệng** (REF; đổi chỉ khi Art Lead duyệt).
- Biểu cảm nằm ở hướng nhìn, tư thế (chân mày chỉ khi tóc không che và brief cần).

**Tay, chân** — prompt: *tiny mitten hands, small shoes*
- Bàn tay là khối "găng" nhỏ, không vẽ ngón; giày nhỏ, đơn giản.

**Tóc** — prompt: *the same hair rendering* (+ thẻ: *soft rounded masses … hugs the head, not wider than the head* cho tóc ngắn)
- Mảng lớn bo tròn, vài rãnh tách lọn; tóc ngắn ôm đầu, không phình ra ngoài đầu (lỗi "mũ bảo hiểm", F3).

**Bộ phận có hình đặc trưng**
- Cổ áo, túi, giày, mũ… vẽ đúng **loại** đã kiểm kê (bẫy B2).

## 1.2 Tỉ lệ và bộ phận chính

**Mốc tham khảo (tương đối, theo chiều cao đầu của CHÍNH nhân vật đó)**

| Thứ | Mốc | Ghi chú |
|---|---|---|
| Đầu | cả người ≈ **3.5–4 lần** chiều cao đầu (gồm tóc) — **theo REF**, không theo chữ "đầu không quá lớn" của ARTGUIDE (DL-540). Prompt: *NOT chibi-er than them, NOT taller and more realistic* | Ước lượng bằng mắt trên cô gái REF (~3.7) và bảng Báo M1 (~3.6), 2026-12-03; đo lại khi chốt. Mốc cũ "≈ 1/4" vẫn trong khoảng. Trẻ em, người cao tuổi, vóc dáng khác: xem §1.3 |
| Mắt | bán kính dọc ≈ 6.5–7%, ngang ≈ 3–3.5% chiều cao đầu | Quy đổi từ số đo REF1 |
| Cổ (đoạn lộ) | ≈ 10–20% chiều cao đầu, hẹp hơn mặt nhiều | |
| Tay | bề ngang ≈ 18–20% chiều cao đầu | Theo vóc dáng |

Chiều cao nhân vật (unit) và tỉ lệ đầu/thân/chân: **ghi trong brief của từng nhân vật** (§2.1 bước 0, §2.4). Chiều cao người lớn tham chiếu: xem `SKILL.md` §2.2.

**Đầu và mặt**
- Hướng nhìn mặc định: **3/4 như cô gái REF** (PROVISIONAL, DL-541); camera game vẫn nhìn ngang toa (side-view).
- Hình mặt cụ thể theo brief/REF. Cách vẽ mặc định của style khi nhìn nghiêng: mép trước gần thẳng, **hàm phía trước bo tròn**, góc sau bo nhỏ.

**Cổ**
- Ngắn, hẹp hơn mặt, một màu khác da mặt (tối hơn nếu REF/brief có) `[CHỜ-ÁNH-SÁNG]`. Không gradient dài.

**Tay**
- Mặc định gần thẳng, buông hai bên (M1: *standing relaxed with both arms hanging at his sides*); bàn tay "găng" nhỏ. Tay áo (nếu có) che đầu cánh tay. Tư thế tay theo REF/brief.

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
| **Độ tuổi** | trẻ em · thiếu niên · người lớn · người cao tuổi | Trẻ em: đầu và mắt tương đối lớn hơn, thân-chân-tay ngắn hơn, ít chi tiết. Người cao tuổi: dáng, tóc (thưa/bạc theo brief), nếp mặt rất tối giản. Vẫn không chibi hơn REF. **Lưu ý ChatGPT:** trong phong cách này người lớn dễ trông trẻ (M1: Báo trông gần thiếu niên dù prompt ghi "adult, NOT a child"); tín hiệu tuổi nằm ở chiều cao, vóc vai, kiểu tóc, trang phục — ghi rõ trong thẻ và so với cô gái REF |
| **Vóc dáng** | gầy · cân đối · đậm · cao · thấp | Đổi bề ngang thân, vai, hông, tay, chân và độ rộng cổ; giữ ngôn ngữ vẽ chung |
| **Tóc** | dài · ngắn · xoăn · tết · búi/buộc · trọc · mũ/khăn | Theo bảng ở §1.2; mỗi kiểu có lớp và đuôi riêng |
| **Trang phục** | áo/quần/váy/khoác/đồng phục | Xác định loại (cổ áo, tay áo, gấu, ống quần) ở kiểm kê; mỗi loại có nếp và mép riêng, không dùng chung hình |
| **Phụ kiện** | kính · mũ · túi · balo · gậy · khăn · đồ cầm tay | Mỗi phụ kiện có điểm bám (F23, F24) và thứ tự lớp riêng |
| **Dáng** | đứng · ngồi · đi | Đổi trục, vị trí chân/hông và điểm tiếp xúc sàn/ghế (F20, F21). Dáng `Sit`/`Walk` còn TBD, xem `SKILL.md` §2.4 |
| **Điểm nhận diện** | silhouette riêng (tóc, màu áo, phụ kiện, dáng) | Nhận ra từ xa, không dựa vào khuôn mặt (fe-common/ARTGUIDE) |

## 1.4 Màu

- Màu mỗi nhân vật khác nhau, kể cả da, mắt, tóc. **Không dùng màu "chuẩn" chung cho da, mắt, tóc.** Lấy theo REF hoặc brief.
- Không chép màu từ nhân vật khác (bẫy B4).
- Nhân vật có REF riêng: lấy màu theo REF (lấy mẫu ở vùng phẳng giữa mảng, ghi HEX vào thẻ), không đoán, không áp quy tắc ngả màu chung.
- Màu trung tính (trắng, kem, be, xám) trong REF đã nhuốm ánh sáng cảnh. Với nhân vật có REF: **lấy đúng số đo**, không "sửa" về trắng/kem chuẩn, không nhuộm thêm `[CHỜ-ÁNH-SÁNG]`.
- Nhân vật không có REF: chọn màu theo brief, trong bảng màu định hướng của `fe-common`, rồi so cạnh nhân vật đã duyệt về độ sáng và độ bão hoà (§2.4).
- **Với ChatGPT:** ghi màu từng món trong thẻ nhân vật bằng **tên + HEX** (M1: ChatGPT theo khá sát); thêm *the same soft colors* để giữ độ dịu của REF.
  Màu ngoài bảng `fe-common`: tả bằng lời cụ thể + HEX gần đúng.

## 1.5 Bóng và sáng `[CHỜ-ÁNH-SÁNG]`

Ánh sáng dự kiến do Unity đảm nhận nên **sprite không được mang sẵn ánh sáng**. Cơ chế cụ thể chưa chốt (Phần 3); quy tắc tạm:

**Câu prompt (M1, đã thử):** `Lighting: flat, even, soft. No cast shadow, no ground shadow, no rim light, no reflections.` — ChatGPT vẫn giữ bóng mềm theo khối
(cel-shading) như REF, nên không cần dặn thêm. Ảnh ra phẳng hơn nhân vật trong REF (REF có nắng chéo): **đúng ý**, không chê khi chấm.

**KHÔNG vẽ vào sprite chính**
- Viền sáng (rim light), vệt sáng/highlight theo hướng.
- Bóng đổ (cast shadow) một hướng.
- Bóng dưới chân.
- Ánh màu của nguồn cụ thể (cửa sổ, đèn, nắng).
- Chuyển sắc sáng–tối giả.
- Nếu REF có những thứ này: không đưa vào thẻ/prompt; ảnh ra có thì yêu cầu sửa (KT8). Ghi vào `.prompt.md` của nhân vật nếu cần xử lý sau.

**ĐƯỢC vẽ (khác màu theo cấu trúc, không phụ thuộc hướng sáng)**
1. **Bộ phận phía sau / khuất**: cả mảng một màu tối hơn (tay sau, chân/ống quần sau, giày sau). Đây là 2 bộ phận khác nhau, không phải "chia đôi một mảng".
2. **Nếp/gấu**: nét mảnh.

**CHỜ CHỐT (chấp nhận ở mức tối thiểu)**
- Bóng hắt hẹp dưới vật che (dưới mái, cằm, tay áo, mép gấu): chỉ chấp nhận khi hẹp, mềm như REF và thật cần để đọc được hình khối.
- Màu đo từ REF vốn chứa ánh sáng của REF (xem §1.4); việc "khử" ánh sáng này chưa quyết.

Mọi màu bóng lấy từ REF/brief, không suy từ quy tắc ngả màu chung.

## 1.6 Liền mạch và hợp lý (tránh lỗi hình dáng)

Mục đích: nhân vật đọc được như một cơ thể thật đơn giản hoá, không có bộ phận lơ lửng, gãy khớp, sai vật lý.
Quy tắc áp dụng cho mọi nhân vật. Cách kiểm: §2A.4, dòng "Liền mạch".
**Với ảnh ChatGPT:** dò F1–F25, F28, F29 bằng mắt khi chấm (ChatGPT ít khi làm bộ phận lơ lửng nhưng hay sai: phụ kiện đổi bên, số ngón/bàn tay, dây túi, chi tiết khác
nhau giữa các góc nhìn). Viền, halo sau tách nền: KT6 của `PROMPT_GUIDE.md`. Bài test trên ảnh: T2–T6 (§1.6.3).

### 1.6.1 Năm nguyên tắc nền

1. **Mỗi bộ phận có một "mẹ" để bám.** Tóc → đầu; tai → đầu; cổ → đầu + thân; tay → vai; chân → hông; giày → chân; phụ kiện → điểm treo hoặc bàn tay. Không có mẹ = lơ lửng.
2. **Chồng mép, không chỉ chạm mép.** Bộ phận con nối liền vào bộ phận mẹ, chỗ nối nằm dưới lớp che; không có khe hở ở khớp.
3. **Vẽ đủ phần bị che**, để lớp trên che; không cắt cụt đúng sát mép lớp che (cũng chống lỗi B11 và chừa chỗ cho animation `[CHỜ-ANIMATION]`).
4. **Trọng lực:** vải, tóc, dây, túi rủ xuống; vật nặng kéo dây căng. Không bay ngược khi không có lý do.
5. **Một góc nhìn nhất quán:** đầu, mắt, thân, chân, giày, phụ kiện cùng một góc nhìn (3/4 hoặc nghiêng); không trộn hai góc.

### 1.6.2 Danh mục lỗi và cách tránh

Mã F1–F29 (F26, F27, F30 đã bỏ cùng phần SVG). Báo cáo cuối ghi đã dò F nào, F nào không áp dụng.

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
| F15 | Chân không nối ống quần: hở giữa gấu quần và cổ chân, hoặc cổ chân đè lên gấu (B11) | Ống quần kết thúc phía trên cổ chân; cổ chân nằm DƯỚI lớp quần, lộ đoạn ngắn; giày nối với cổ chân |
| F16 | Áo/quần xuyên nhau; thắt lưng đứt hoặc lệch eo | Mép áo nằm trên eo hoặc rủ trên quần; thắt lưng một dải liên tục qua eo |
| F17 | Nếp vải vô cớ, không có điểm chịu lực | Nếp xuất phát từ khớp (vai, khuỷu, hông, đầu gối), ít nếp, kết thúc ở gấu/mép |
| F18 | Vải/tóc bay ngược, gấu không rủ | Theo nguyên tắc 4 (§1.6.1); chỉ bay khi dáng/brief có lý do (đang đi, có gió) |
| F19 | Cổ áo/nút lệch: cổ áo không ôm cổ, hai vạt sai góc, nút nằm ngoài nẹp | Cổ áo đi vòng quanh gốc cổ; nút thẳng hàng trên nẹp, thu hẹp theo góc nhìn |

**Chân và dáng**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F20 | Chân không chạm sàn: giày lơ lửng hoặc chìm dưới sàn; hai chân lệch sàn vô lý | Đáy giày chạm đường sàn (`y = 0`) hoặc mặt ghế; chân xa cao hơn chút nếu có phối cảnh; kẻ đường sàn ngang đáy giày để kiểm (T3) |
| F21 | Mất thăng bằng: trọng tâm ngoài đế; nghiêng mà không bù | Đường dọc từ giữa thân rơi vào giữa hai bàn chân; phụ kiện nặng một bên thì người nghiêng ngược nhẹ. Dáng ngồi: hông trên ghế, đùi và gối đúng hướng, bàn chân chạm sàn hoặc gác |
| F22 | Giày/chân thành hộp, hai chân cùng hướng cứng đơ (B1) | Chân trước/sau lệch nhẹ về hướng và độ mở; giày có mũi và gót |

**Phụ kiện**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F23 | Túi/dây lơ lửng: dây không bắt đầu từ vai hoặc không kết thúc ở túi; túi cách xa cơ thể | Dây liên tục từ điểm treo đến vật; túi rủ dưới điểm treo, tựa vào hông/đùi; dây căng nếu nặng, chùng nếu nhẹ |
| F24 | Phụ kiện thiếu điểm tựa (đồng hồ không ở cổ tay, balo không quai, gậy không chạm tay và sàn) | Mỗi phụ kiện ghi "điểm bám" ở kiểm kê |
| F25 | Phụ kiện xuyên cơ thể hoặc thứ tự lớp sai (túi đè tay sai chỗ) | Theo REF/brief, chọn trước/sau rõ ràng (§1.7) |

**Ảnh và khung**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| F28 | Chi tiết nhỏ hơn ngưỡng đọc ở kích thước thật | Bỏ (hoặc yêu cầu bỏ) chi tiết không đọc được ở kích thước hiển thị thật (T6) |
| F29 | Bị cắt mép khung: tóc, túi, đế giày chạm viền ảnh | Prompt yêu cầu cả người trong khung, có lề; ảnh ra bị cắt thì yêu cầu vẽ lại |

### 1.6.3 Bài test trên ảnh (dùng khi chấm §2A.4)

T1 (liền khối, cần SVG) đã bỏ. Các test dưới đây làm trên PNG.

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| T2 | **Bóng đen (silhouette)** | Tô đen nhân vật, nhìn ở kích thước thật; nếu có REF thì so cạnh bóng đen REF | Tóc "mũ", tay ống, giày hộp, silhouette không riêng (B1, F3, F22) |
| T3 | **Trọng lực** | Kẻ đường dọc từ trọng tâm xuống sàn; kiểm chân chạm sàn, dây/vải rủ | F18, F20, F21, F23 |
| T4 | **Khớp ×4** | Phóng to ×4 từng chỗ nối: vai, cổ, hông, cổ tay, cổ chân, gốc tóc, tai | F2, F9, F11, F15, F16 |
| T5 | **Nền tối/sáng** | Xem ảnh đã tách nền trên nền đen và nền trắng | Halo, viền bẩn (KT6), ánh sáng nướng (B13) |
| T6 | **Kích thước thật** | Xem ở kích thước hiển thị thật trong game | F28 |

## 1.7 Thứ tự lớp mẫu (sau → trước)

Ảnh ChatGPT là một lớp liền; mục này dùng để kiểm "cái gì nằm trước cái gì" khi viết thẻ và khi chấm (túi trước/sau tay, tóc trên/dưới dây đeo). Đây là **mặc định**. Bớt lớp không có, thêm lớp cho bộ phận riêng của nhân vật, đổi vị trí "trước/sau" theo REF/brief.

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

Vị trí "trước/sau" của tay, lọn tóc, dây đeo: **xem trên REF/brief**, ghi vào thẻ nếu dễ nhầm.

*(§1.8 `data-part` đã bỏ, 2026-12-03.)*

---

# PHẦN 2A. LÀM VIỆC VỚI CHATGPT (quy trình hiện tại, DL-539)

*(Tầng B. Mẫu chuẩn: M1 trong `fe-common/PROMPT_EXAMPLES.md`. Cách soạn gói prompt, chấm KT/PC, prompt sửa, hậu kỳ: `fe-common/PROMPT_GUIDE.md`.)*

## 2A.1 Quy trình

**Lấy dữ liệu → Thẻ nhân vật → Ảnh tham chiếu → Bảng thiết kế (M1) → Chấm → User duyệt → Sprite từng dáng → Chấm → User duyệt → Hậu kỳ, gắn.**

0. **Template đầu vào (DL-542):** hỏi user `templates/CHARACTER_TEMPLATE.md` (bảng thiết kế) hoặc `templates/CHARACTER_POSE_TEMPLATE.md` (dáng); là nguồn chính cho thẻ nhân vật.
   **Khi làm hàng loạt theo thứ tự `Documentation/Design/CHARACTERDOCS.docx` (user 2026-12-03):** Claude đọc mô tả nhân vật trong tài liệu + `Data/Investigate/<NPC>.json` + thoại,
   rồi **đề xuất bản template đã điền** (sáng tạo nhưng phải toát **vibe riêng** của nhân vật và khác các nhân vật khác; đánh dấu PROPOSED; nêu chỗ tài liệu và dữ liệu game lệch nhau; kèm vài câu hỏi chốt)
   → user góp ý/duyệt → mới soạn prompt. Chưa duyệt thì chưa viết prompt. Tài liệu `.docx` bị khoá khi đang mở trong Word: copy bằng `FileStream` (share ReadWrite) rồi đọc `word/document.xml`; bỏ qua đoạn lạ dán nhầm (tên website…).
1. **Lấy dữ liệu (bổ sung, đối chiếu template):** GDD, `Documentation/Design/CHARACTERDOCS.docx`, `Data/Dialogue`, `Data/Investigate/<NPC>.json`, `NpcIds.cs`. Thiếu thông tin nhận diện → hỏi user, dừng.
2. **Thẻ nhân vật** (§2A.2), dùng danh mục kiểm kê (§2.1 bước 0) để không sót món.
3. **Ảnh tham chiếu** (§2A.3).
4. **Bảng thiết kế** theo M1: 3 góc nhìn trong một ảnh, nền xám nhạt phẳng (`PROMPT_GUIDE.md` §2.2-A). Đây là bước **khoá thiết kế**.
5. **Chấm** (§2A.4) → SỬA/LOẠI thì prompt sửa; quá 3 vòng → hỏi user. Vòng mới do **user thêm yêu cầu** (đổi món, thêm chi tiết) không tính vào 3 vòng; mỗi vòng kế thừa prompt trước, chỉ thêm (`PROMPT_GUIDE.md` §0).
6. **User duyệt bảng thiết kế** → lưu `ArtSource/WorldArt/Characters/<NPC_ID>_Sheet.png` + `.prompt.md` (đề xuất).
7. **Sprite từng dáng** (`Stand`, `Sit`…): `PROMPT_GUIDE.md` §2.2-A2 (**chưa thử**), đính bảng thiết kế đã duyệt. Góc nhìn trong game: **3/4 như cô gái REF** (PROVISIONAL, DL-541; Phần 3).
8. Chấm, user duyệt, hậu kỳ (`SKILL.md` §2.3), gắn (`SKILL.md` §8.3).

## 2A.2 Thẻ nhân vật (khối nội dung trong prompt)

Viết tiếng Anh, dạng gạch đầu dòng, ngay sau phần phong cách (thứ tự như M1). Mỗi dòng **một món, loại cụ thể** (bẫy B2: "pointed shirt collar", không phải "collar").

| Dòng | Nội dung | Ví dụ cách viết (M1) |
|---|---|---|
| Đầu thẻ | `CHARACTER "<TÊN>" (keep this design exactly the same in every image):` | |
| Người | nhóm tuổi, giới, vóc dáng, da (tên + HEX) | `Young adult man, slim ordinary build, skin Peach Skin #F5C0B1.` |
| Tóc | màu, độ dài, kiểu, mái, giới hạn khối | `Short black hair, soft rounded masses, slightly messy fringe. Hair hugs the head, not wider than the head.` |
| Áo trên | loại, tay áo, màu tên + HEX, viền/cổ | `Short-sleeve sports tee in Warm Amber #F4BE8A, collar trim and sleeve-cuff trim in Night Blue #343C74.` |
| Áo dưới | loại, độ dài, màu, sọc/túi | `Knee-length sports shorts in Deep Indigo #2D346C with a thin Soft Blue #A9C3E8 stripe down each side.` |
| Giày | loại, màu thân, màu đế | `Simple off-white sneakers #FFF1E6 with Soft Rose #D77A91 soles.` |
| Mặt | chỉ **mắt** + chi tiết mặt thẻ ghi (băng dán, kính…) tả hình, vị trí, cỡ; kèm câu cấm | `Face: two small solid dark oval eyes only. NO eyebrows, no nose, no mouth. One small skin-colored bandage on his LEFT cheek: a small rounded rectangle below the eye.` (M4) |
| Tay | cùng bàn tay găng nhỏ như ảnh 2; nếu tay ở xa dễ bị thân che ở góc 3/4 thì thêm quy tắc lộ (R8) | `Hands: the same small mitten hands as image 2, each with one soft crease line; both fully visible as described in R8.` |
| AGE LOOK | khối gạch con theo nhóm tuổi (§2A.6): mặt, mắt, tai, cổ, vai, thân/chân, đầu so với thân, độ vừa của áo | M4 (người trẻ đi làm) |
| Phụ kiện / chi tiết điều tra | loại, hình, màu, **bên TRÁI/PHẢI của nhân vật**, điểm bám | `Small sports watch on his LEFT wrist: round face, Night Blue strap, dark face with tick marks only.` |
| Độ nổi | câu cùng độ nổi (`INVESTIGATE_STYLE.md` §1.3) | `Watch and bandage are subtle, no more noticeable than the clothing details.` |
| Chốt | không thêm gì | `No other accessories.` |

Silhouette riêng (§1.3 "Điểm nhận diện"): kiểm thẻ trước khi gửi — tóc/màu áo/phụ kiện/dáng phải khác các NPC đã duyệt.

**Thẻ phải đủ để ChatGPT không còn chỗ đoán** (user 2026-12-03; `PROMPT_GUIDE.md` §0, §2.5): khối `MANDATORY RULES` đứng ngay trước thẻ. Với mỗi món: hình + vị trí + **hướng** + bên TRÁI/PHẢI + cỡ so với thứ có sẵn trong ảnh 2.
Phụ kiện đeo (đồng hồ, vòng, kính…): ghi nó nằm ở mặt ngoài hay mặt trong, cạnh dài chạy ngang hay dọc, cách xoay nếu ảnh vật mẫu (ảnh 3) chụp khác hướng; nó thấy được ở góc nào và chỉ thấy mép ở góc nào (§2A.7).
Hình dáng hơi "tự do" của tóc phải tả từng phần (đỉnh, mái, hai bên, gáy) và nói rõ **không được rủ trước trán**. Mỗi lỗi từng gặp ở bất kỳ nhân vật nào (Phụ lục) thành một câu cấm trong quy tắc.

## 2A.3 Ảnh tham chiếu và câu phong cách

- **Ảnh 1:** `REF.png` ("the full art reference"). **Ảnh 2:** ảnh cắt nhân vật từ REF (`Character_REF.png`: cô gái đứng + cậu trai ngồi), về sau có thể thay/bổ sung
  bằng nhân vật **đã duyệt** cùng nhóm tuổi. Nhân vật mới luôn bám khuôn người của **cô gái REF** (người lớn đứng) trừ khi khác nhóm tuổi.
- Câu phong cách + rào: chép nguyên khối "Nhân vật" của `PROMPT_GUIDE.md` §2.1 (từ M1), gồm *Do not copy their faces, hair, clothes or colors, only the drawing style and body template.*
- Kết thúc prompt bằng câu ưu tiên của M1 (khớp tỉ lệ ảnh 2 trước).
- Dáng ngồi: cậu trai ngồi trong ảnh 2 là mẫu dáng; nói rõ "draw only the character, no bench".

## 2A.4 Chấm ảnh nhân vật (thêm vào KT/PC của `PROMPT_GUIDE.md` §4)

| Kiểm | Cách |
|---|---|
| Khuôn người (PC1, PC2) | Đặt cạnh cô gái trong `Character_REF.png`, **scale cho cùng chiều cao đầu**: so số "đầu" của cả người, độ rộng vai, độ dài chân, cỡ bàn tay/giày |
| Mặt | Mắt elip đặc nhỏ; không mũi, không miệng; không thêm má hồng/lông mày đậm nếu thẻ không có |
| Mức đơn giản | Không nếp vải thừa, không đường cơ; viền mảnh cùng tông, không viền đen |
| Thẻ (PC3) | Từng dòng thẻ có trong ảnh, đúng màu, **đúng bên** ở mọi góc nhìn; không món thêm |
| Nhất quán (PC6) | 3 góc nhìn giống nhau: tóc, áo, phụ kiện; chi tiết điều tra thấy được ở góc đã yêu cầu |
| Nhóm tuổi | Đọc ra đúng nhóm tuổi so với cô gái REF (bẫy GB6 `PROMPT_GUIDE.md`) |
| Liền mạch | F1–F25, F28, F29 bằng mắt (§1.6); T2 bóng đen ở kích thước thật để kiểm silhouette riêng; T3–T6 khi cần (§1.6.3) |
| Ánh sáng (KT8) | Không bóng chân, bóng đổ, viền sáng |
| Tuổi (PC7) | Đặt cạnh nhân vật REF/đã duyệt cùng chiều cao đầu, đối chiếu từng dòng `AGE LOOK` và bảng §2A.6: mặt, mắt, cổ, vai, thân/chân. Đọc ra đúng nhóm tuổi **và** khác nhóm tuổi của các nhân vật đã duyệt (B23) |
| Mặt: không chân mày (B19) | Phóng to mặt: chỉ mắt; không nét/vạch trên mắt; không lọn tóc đè trán; băng đô/mũ lộ trọn |
| Tay (B21) | Cả hai bàn tay thấy được và đọc ra là tay ở góc yêu cầu; không bị thân che thành "cụt tay" |
| Đồng bộ + thực tế (PC8, B22) | Kẻ đường ngang qua đỉnh băng đô/mũ, mắt, vai, gấu áo, gấu quần, cổ tay, đế giày: ba góc cùng độ cao. Đối chiếu `VIEW VISIBILITY` (§2A.7): thấy đúng, che đúng (góc nghiêng không có mắt/tai/tay/sọc phía xa) |
| Màu đều (PC9) | Phóng to 200–300%: không đốm sáng, loang, cháy sáng trong mảng màu (`PROMPT_GUIDE.md` GB17) |

## 2A.5 Nhân vật chưa có thiết kế (khám phá) — chưa thử

Khi dữ liệu chỉ có mô tả chung (ví dụ NPC phụ): có thể xin ChatGPT **2–3 phương án trang phục trong cùng một ảnh** (cùng khuôn người, đứng cạnh nhau, chính diện),
user chọn một, rồi mới làm bảng thiết kế M1. Không tự chọn thay user.

## 2A.6 Bảng tuổi: để nhân vật khác tuổi trông khác tuổi (user 2026-12-03)

**Vấn đề:** khuôn người của REF trẻ và tròn; nếu mọi nhân vật dùng nguyên khuôn thì ai cũng toát vibe 15–18 tuổi (Báo vòng 4). **Cách giải:** tuổi chỉ thể hiện bằng **tỉ lệ và hình khối** trong khuôn REF, không bằng nếp nhăn/râu/giải phẫu thật.
Mỗi thẻ có khối `AGE LOOK` lấy theo hàng của nhóm tuổi, **so với nhân vật có sẵn trong ảnh 2** ("slightly smaller than the seated boy's eyes", "about half a head taller than the girl").
Bảng dưới là khung để điền; số đo trong ngoặc chỉ là cách nói bằng mắt, chốt khi làm thật. **Chỉ hàng "người trẻ đi làm" đã thử (M4, user duyệt tạm); các hàng khác PROPOSED.**

| Nhóm | Mặt | Mắt | Cổ + vai | Thân + chân + đầu | Tín hiệu thêm |
|---|---|---|---|---|---|
| Trẻ em (~5 tuổi), PROPOSED | rất tròn, má đầy, ngắn | to hơn, thấp trên mặt | cổ gần như không thấy, vai hẹp | thân ngắn, đầu ≈ 1/3 chiều cao, tay chân ngắn | tóc đơn giản/buộc cao, đồ dễ thương |
| Thiếu niên / sinh viên, PROPOSED | tròn vừa, cằm mềm | vừa, thấp–giữa mặt | cổ ngắn, vai ~1.2 bề ngang đầu | thân và chân vừa | đồ rộng, thoải mái |
| **Người trẻ đi làm (22–28), đã thử M4** | **bầu dục thon dài hơn cậu trai REF, hàm rõ nhưng mềm, cằm hơi vuông, không má phúng** | **nhỏ hơn, cách xa nhau, nằm giữa mặt** | **cổ rõ; vai thẳng, rộng ~1.5 bề ngang đầu** | **thân và chân dài, cao hơn cô gái REF ~nửa đầu; đầu nhỏ hơn một chút so với thân** | **áo vừa vai/ngực, không thùng thình; tai nhỏ** |
| Trung niên (40–55), PROPOSED | dài, hàm vuông, phần dưới mặt hơi nặng | nhỏ, mí phẳng (nhìn mệt), vẫn chấm đặc | cổ dày, vai chắc hoặc hơi xuôi | thân dày, đầu nhỏ hơn so với thân | tóc ngắn/lùi, đồ đơn giản đã qua dùng |
| Cao tuổi (60+), PROPOSED | dài, gầy | nhỏ | cổ mảnh hơi chúi, vai tròn | hơi khom, thấp hơn | tóc bạc/trắng, đồ giản dị; nếp nhăn chỉ khi user đồng ý |

Quy tắc: (1) ghi nhóm tuổi **và** khối AGE LOOK trong thẻ, kèm R9 (`PROMPT_GUIDE.md` §2.5); (2) khi chấm, đặt cạnh các nhân vật **đã duyệt khác nhóm tuổi** để chắc chắn nhìn ra khác tuổi (B23); (3) không vượt khuôn REF
(không thật hơn, không cao gầy kiểu người thật: GB5); (4) thấy mức tuổi ra "sai" thì sửa bằng cách chỉnh **dòng cụ thể** của AGE LOOK (cộng quy tắc "change only …"), không viết lại thẻ.

### 2A.6b Vóc dáng, chiều cao, vibe và tóc RIÊNG cho từng nhân vật (user 2026-12-03, từ Quân vòng 01)

Khuôn REF chỉ là **phong cách vẽ** (mắt chấm, tay bao, nét, màu phẳng), KHÔNG phải vóc dáng bắt buộc của mọi người. Mỗi thẻ phải có khối `BUILD` và `VIBE` viết cụ thể theo mô tả nhân vật:
- **BUILD:** gầy / bình thường / mập / vạm vỡ; vai (hẹp/rộng, xuôi/thẳng); ngực-bụng; tay chân dài-ngắn; **chiều cao so với cô gái REF bằng "nửa đầu / một đầu cao hơn hay thấp hơn"**; dáng (gù, ưỡn, khom, cứng).
- **VIBE:** cảm giác đầu tiên người xem phải có (ví dụ: tự tin khoe mẽ, lén lút đáng ngờ, hiền lành, mệt mỏi). Nói rõ **điều không được** (ví dụ "không đẹp trai, không sạch sẽ gọn gàng"). Vibe thể hiện bằng công cụ phẳng: dáng, vóc, hình tóc, **hình dạng và hướng nhìn của mắt chấm** (tròn/dẹt, gần/xa nhau, liếc nghiêng), độ nhăn/rộng của quần áo; không bằng chi tiết thật.
- **TÓC:** silhouette riêng cho từng nhân vật (dựng/phẳng bết/dài rèm/ngắn gọn/trọc...), khác các nhân vật đã duyệt; ghi rõ độ dài, rẽ ngôi, che tai hay không, độ phồng.
- Khi chấm (thêm vào PC7/B23): đặt cạnh Báo và các nhân vật đã duyệt, **che màu đi**: nếu hình bóng (đầu, tóc, vai, chiều cao) vẫn giống nhau thì chưa đạt. Cẩn thận: bản mẫu M4 của Báo (vừa vặn, khoẻ, tự tin) KHÔNG được dùng làm mặc định cho người khác.
## 2A.7 Khung "thấy gì, che gì" theo góc nhìn (VIEW VISIBILITY, user 2026-12-03)

Dùng cho bảng thiết kế 3 góc (`PROMPT_GUIDE.md` §2.2-A) cùng quy tắc R10 (SYNC) và R11 (PHYSICAL REALISM). Viết riêng cho từng góc; nhân vật quay mặt về TRÁI người xem thì người xem thấy bên **TRÁI** của nhân vật.

| Góc | Thấy | Phải che (không vẽ) |
|---|---|---|
| 3/4, quay về TRÁI người xem | má, mắt gần + mắt xa (mắt xa hẹp hơn), tai gần, băng đô, mặt ngoài cổ tay trái, các chi tiết bên trái; **ngoại lệ có chủ đích:** tay phải ở xa lộ đủ (R8) | gáy, má xa, tai xa |
| Nghiêng hẳn, quay về TRÁI người xem | **MỘT** mắt, **MỘT** tai, má gần ở dạng nghiêng, phụ kiện ở bên trái nhìn từ bên, sọc/đường may bên gần, đường chéo áo chỉ ở phần vắt qua thân gần | tay phải, má phải, mắt phải, sọc xa (bị thân che) |
| Chính diện | hai mắt, hai tai, toàn bộ băng đô/mũ, cả hai tay áo, hai đường sọc ngoài của quần, hai giày | vật đeo ở **mặt ngoài** cổ tay (quay ra hai bên) chỉ thấy **mép mỏng** + dây, không vẽ trọn mặt |

Quy tắc: (1) ghi mỗi phụ kiện nằm ở mặt nào của cơ thể (ngoài/trong/trước) để suy ra góc thấy; (2) muốn một chi tiết thấy ở góc nó vốn bị che thì phải là **quyết định của user**, viết thành quy tắc riêng như R8 (không để ChatGPT tự thêm);
(3) nhân vật quay về PHẢI: đảo bên (thấy bên phải); (4) khi chấm: đối chiếu từng ô của bảng (PC8). Ví dụ đầy đủ: M4.

---

# PHẦN 2. KIỂM KÊ VÀ BRIEF

*(Tầng B. Dùng để soạn thẻ nhân vật §2A.2. Quy trình vẽ SVG cũ — đo hình, mask, đo màu, vẽ, §2.2 công cụ, §2.3 cổng IoU/ΔE — đã bỏ 2026-12-03, xem lịch sử Git.)*

## 2.1 Kiểm kê

### Bước 0. Kiểm kê (trước khi soạn thẻ)

Lập bảng theo DANH MỤC CHUNG, ghi vào `.prompt.md` của nhân vật. Mỗi dòng: **tên loại cụ thể** + chi tiết nhỏ + ghi chú.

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
Khi chấm ảnh, đánh `[x]` từng dòng thấy đúng trong ảnh; dòng chưa `[x]` = chưa xong.
Nhân vật có bộ điều tra: thêm vào kiểm kê danh sách điểm điều tra của nhân vật (từ `Data/Investigate/<NPC>.json`) theo `INVESTIGATE_STYLE.md` §2.2 bước 2.

*(Bước 1–6 cũ, §2.2 công cụ đo và §2.3 cổng IoU/ΔE đã bỏ, 2026-12-03. Chấm ảnh: §2A.4.)*

## 2.4 Nhân vật KHÔNG có ảnh REF riêng

Đây là trường hợp phổ biến. Không có REF thì **không tự bịa chi tiết nhận diện** (kiểu tóc, phụ kiện, màu đặc trưng).

1. **Hỏi user (Art Lead)** ảnh tham chiếu hoặc mô tả. Kiểm tra `NpcIds.cs` và GDD cho thông tin có sẵn.
2. **Lập brief** (tầng C, ghi vào `.prompt.md` của nhân vật):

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

3. **Nhiều phương án** → user chọn một trước khi làm bảng thiết kế (với ChatGPT: §2A.5) *(đề xuất, chờ Art Lead chốt)*.
4. **Kiểm kê** (§2.1 bước 0) từ brief, cột "nguồn" ghi rõ.
5. **Soạn thẻ và prompt** theo Phần 1 (ngôn ngữ vẽ chung + biến thể theo brief) và §2A.2.
6. **Kiểm khi chấm** (thêm vào §2A.4):
   - So các tỉ lệ ở §1.2 trên ảnh, đối chiếu brief.
   - Đặt cạnh ≥ 1 nhân vật đã duyệt (cùng chiều cao đầu) để so tỉ lệ, cỡ mắt, độ dày nét, độ bão hoà.
   - Kiểm silhouette riêng: có phân biệt được với các NPC khác không (T2).
   - Liền mạch (§1.6), không nướng ánh sáng (§1.5).
   - Sổ bẫy.

---

# PHẦN 3. ÁNH SÁNG VÀ ANIMATION (CHƯA CHỐT)

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5. Phần này chỉ liệt kê chỗ gắn thẻ riêng của Characters. Khi chốt xong sẽ quay lại sửa các chỗ gắn thẻ.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.5).
2. Ảnh ChatGPT là một lớp liền; tách lớp (nếu animation cần) phải xin riêng.
3. Vẽ đủ phần bị che (§1.6.1 nguyên tắc 3).
4. Không tự tách layer, không xuất nhiều PNG cho một dáng, không đổi cây NPC trong scene khi chưa được duyệt. Hiện NPC trong scene chỉ có một `Body` (`SKILL.md` §8.3).
5. **Góc nhìn sprite trong game:** **3/4 như cô gái REF** (PROVISIONAL, user 2026-12-03, DL-541). Còn `[CHỜ-QUYẾT]`: hướng mặt mặc định; xử lý chi tiết lệch bên khi `flipX`. Chốt ở lần thử sprite đầu tiên.

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.2 (cổ), §1.4 (màu trung tính), §1.5, §1.7 (bóng chân, bóng mái), §2A.4 (KT8), `SKILL.md` §2.3 (chừa chỗ bóng chân) | REF1 là thời điểm nào, có coi là "chuẩn" không? Màu đo từ REF có khử ánh sáng REF không? Bóng chân tách riêng hay vẽ trong sprite? Pivot: Custom hay Bottom Center (FRONTEND_GUIDE §4)? |
| Animation | §1.6.1 nguyên tắc 3, Phần 3 ràng buộc 2 | Cấp nào (đổi pose, chuyển động Transform, tách layer, bone)? Mắt/tay có tách layer không? Có lật trái/phải nhân vật không? NPC đám đông vẽ tay hay đổi palette? |

---

# PHỤ LỤC. SỔ BẪY

*(Bắt buộc dò trước khi báo xong. Áp dụng cho Phần 1, Phần 2A và Phần 2. Ví dụ "Thử nghiệm 1/2" là các lần Claude vẽ SVG trước 2026-12-03; số liệu: `CHARACTER_LOG.md`. B10, B15 (chỉ của SVG) đã bỏ.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể của từng vùng cơ thể nằm ở danh mục F (§1.6.2); Sổ bẫy này giữ lỗi ở mức quy trình.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| B1 | Bộ phận thành blob/chữ nhật/bán nguyệt/ống (tóc "mũ bảo hiểm", giày hộp, tay ống) | dùng hình mặc định thay vì bám đường viền | thẻ tả rõ hình (vd. "hair hugs the head"); so silhouette từng bộ phận với REF/thẻ (T2) | Thử nghiệm 1: tóc khối tròn, tay sau ống thẳng |
| B2 | Sai loại (cổ Peter Pan thay cổ sơ mi nhọn…) | đoán loại, không nhận diện | bước 0 (§2.1) ghi tên loại cụ thể; so ảnh phóng to | Thử nghiệm 1: cổ áo nhọn bị vẽ thành cổ tròn bản to |
| B3 | Thiếu chi tiết nhận diện nhỏ (chân mày, nút, túi quần, nốt ruồi, khe mái) | không có danh mục | bước 0 (§2.1) + tick `[x]` | Thử nghiệm 1: thiếu chân mày phải, túi quần |
| B4 | Màu bị "trôi" | đoán màu / áp quy tắc ngả màu chung / chép màu nhân vật khác | thẻ ghi tên + HEX từng món (§1.4); so màu ảnh với HEX | Thử nghiệm 1: tai lệch màu. Thử nghiệm 2: chép màu mắt từ nhân vật 1 |
| B4b | Thấy màu "lệch" bằng mắt nhưng đo không lệch | ngữ cảnh/hình dáng làm mắt đánh lừa | lấy mẫu màu trên ảnh, so với HEX trong thẻ trước khi yêu cầu sửa màu | Thử nghiệm 1: túi/quần/giày thấy lệch nhưng đo lệch rất nhỏ |
| B5 | Bóng sai cấu trúc: mảng bóng rộng/đậm ở vùng nhỏ; hoặc thiếu bóng hắt | quy tắc bóng chung | §1.5 | Thử nghiệm 1: cổ tô gradient dài sáng |
| B6 | Artifact trang trí (highlight elip, nét thừa, nét bóng đè lên tóc) | thêm hình không theo khối; sai thứ tự lớp | không vẽ sáng (§1.5); lớp bóng nằm DƯỚI lớp che | Thử nghiệm 1: elip sáng ngang trên tóc |
| B7 | Mặt trống, dáng cứng | bỏ chân mày/hướng nhìn | bước 0 (§2.1) có dòng biểu cảm/thần thái | Thử nghiệm 1: mất chân mày |
| B8 | Tổng thể trông giống nhưng từng bộ phận sai | chỉ đánh giá chung cả hình | chấm từng bộ phận / từng dòng thẻ (§2A.4) | Thử nghiệm 1: điểm tổng cao nhưng gần hết bộ phận trượt |
| B9 | Quy tắc chung chứa số liệu của 1 nhân vật | ghi màu/toạ độ mẫu vào skill | tầng C chỉ trong file prompt của nhân vật; số đo REF1 ở `CHARACTER_LOG.md` | Skill cũ ghi màu da/tóc/mắt một nhân vật làm quy tắc |
| B11 | Bộ phận bị che lộ ra ở mép (trán lộ trên mái, cổ chân đè gấu quần) | hình bên dưới quá to / sai lớp | kiểm thứ tự lớp (§1.7); T4 phóng to chỗ nối | Thử nghiệm 1 lần 2: hở đỉnh "cửa sổ" mái, cổ chân đè gấu |
| B12 | Quy tắc hoặc tỉ lệ bị áp cứng từ hình dáng một nhân vật (tóc dài, kính, túi đeo, áo sơ mi, tỉ lệ người lớn) sang nhân vật khác | dùng REF làm khuôn thay vì nguồn đo | Nguyên tắc nền 1–4; xét từng dòng §1.3 khi lập brief | Dự phòng (chưa gặp thực tế) |
| B13 | Ánh sáng nướng sẵn trong sprite (viền sáng, vệt sáng, bóng đổ, bóng chân) | chép nguyên ánh sáng của ảnh REF | §1.5; câu ánh sáng M1; test T5; KT8 | Dự phòng (chưa gặp thực tế) |
| B14 | Bộ phận lơ lửng, khớp hở, vật lý sai | không kiểm kết nối giữa các bộ phận | §1.6 (năm nguyên tắc, F1–F29, T2–T6) | Dự phòng (chưa gặp thực tế) |
| B16 | (ChatGPT) Nhân vật mới cao/thật hơn hoặc chibi hơn hai nhân vật REF | chỉ đính cả cảnh REF (nhân vật nhỏ) hoặc thiếu câu rào | Ảnh 2 = ảnh cắt nhân vật; danh sách thuộc tính + rào hai phía + câu ưu tiên (§2A.3) | Thử M1 (trước 2026-12-03): phải nhắc "if the proportions still differ" |
| B17 | (ChatGPT) Chi tiết điều tra không thấy hoặc sai bên | thẻ không ghi bên TRÁI/PHẢI; hướng mặt làm khuất phía có chi tiết | Ghi bên viết hoa; chọn hướng mặt theo bên có chi tiết (`SKILL.md` §2.3) | Bài học M1: quay về TRÁI người xem để thấy đồng hồ/băng keo bên trái |
| B18 | (ChatGPT) Người lớn trông như thiếu niên | phong cách đầu to, mặt tối giản; mặt tròn, mắt thấp, cổ ngắn, vai hẹp | Khối `AGE LOOK` theo bảng §2A.6 + quy tắc R9; so với nhân vật trẻ trong ảnh 2; user quyết mức chấp nhận | M1, Báo vòng 4: trông 15–18 → vòng 5 dùng AGE LOOK, user duyệt tạm |
| B19 | (ChatGPT) Mặt có **chân mày**/nét thừa trên mắt | lọn tóc mái đè trán bị đọc thành chân mày; mặc định của ChatGPT | R2 + R3 + câu cấm đúng chỗ (§2A.2); chấm "Mặt: không chân mày" | Báo vòng 2 (user: "mắc gì mặt nhân vật có chân mày") |
| B20 | (ChatGPT) Phụ kiện đeo sai hướng (màn hình dọc theo cánh tay) | mô tả hướng mơ hồ ("taller than wide") + ảnh vật mẫu chụp đứng | R4: ghi cạnh dài chạy ngang/dọc, cách xoay; ảnh 3 chỉ "shape reference" | Báo vòng 2 |
| B21 | (ChatGPT) Tay ở xa bị thân che ở góc 3/4, chỉ lòi nắm tay → trông cụt tay | thân đè lên cánh tay phía xa | Quy tắc lộ riêng (R8): tay thả hơi tách thân, bàn tay + đường lằn lộ đủ, "change ONLY the visibility" | Báo vòng 3 |
| B22 | (ChatGPT) Ba góc lệch chiều cao/độ cao chi tiết, hoặc chi tiết bị che vẫn bị vẽ ra | coi ba góc là ba bức tranh | R10 SYNC + R11 PHYSICAL REALISM + `VIEW VISIBILITY` (§2A.7); chấm PC8 | Báo vòng 5 (user thêm yêu cầu) |
| B23 | Các nhân vật khác tuổi nhưng cùng vibe tuổi | dùng nguyên khuôn mặt/tỉ lệ REF cho mọi người | bảng §2A.6; so cạnh các nhân vật **đã duyệt khác nhóm tuổi** trước khi duyệt | user báo 2026-12-03 |
