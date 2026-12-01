# InvestigateSpots (chi tiết điều tra trên người NPC): phong cách, quy trình, cổng kiểm tra

> File phụ của `fe-world-art/SKILL.md`. Trạng thái: **PROPOSED, chưa thử trên sản phẩm** (2026-11-30). Xây từ bản nháp `INVESTIGATE_SKILL_DRAFT.md`,
> dữ liệu `Data/Investigate/*.json`, và cấu trúc skill các thành phần trước. Chưa có chi tiết điều tra nào được vẽ theo skill này.
> **Khác mọi thành phần trước:** InvestigateSpots **không phải môi trường**. Nó là **chi tiết vẽ trên người NPC**, nên **kế thừa `CHARACTER_STYLE.md`**, không kế thừa `ENVIRONMENT_COMMON.md`. Nó cũng gắn với **dữ liệu cốt truyện** (JSON, cờ, manh mối) mà Frontend **không được đổi**.
> Mọi tên, câu thoại trong JSON có chữ `[PLACEHOLDER]` là **chưa chốt** (Ngày 3), không coi là nội dung cuối.
> Phần lớn câu mở có đề xuất mặc định chờ Art Lead duyệt (Phần 3, thẻ `[CHỜ-QUYẾT]`). Các ngưỡng là điểm khởi đầu.

## Bản đồ file

| Phần | Nội dung | Dùng khi |
|---|---|---|
| **Nguyên tắc nền** | 6 nguyên tắc: nguồn, cùng độ nổi, không bịa, không đổi dữ liệu | Đọc trước tiên |
| **Phần 1** | Quy tắc thiết kế: ngôn ngữ vẽ, nhóm chi tiết, cùng độ nổi, chi tiết dùng chung, cách tổ chức, phóng to, vùng điều tra, ánh sáng, biến thể, liền mạch và hợp lý, lớp, `data-part` | Mọi chi tiết điều tra |
| **Phần 2** | Làm việc với dữ liệu và với xương của game: hiện trạng, quy trình (nguồn là JSON, không phải ảnh REF), công cụ, cổng kiểm tra | Mọi chi tiết |
| **Phần 3** | Chưa chốt: ánh sáng, animation, đề xuất chờ Art Lead duyệt | Mọi chi tiết |
| **Phụ lục** | Sổ bẫy InvestigateSpots (BI) | Dò từng dòng trước khi báo xong |

**Đọc `CHARACTER_STYLE.md` trước** (nhất là Nguyên tắc nền, Phần 1, Phần 3). File này kế thừa và **không nhắc lại**:

| Kế thừa từ `CHARACTER_STYLE.md` | Nội dung |
|---|---|
| §1.1 | Ngôn ngữ vẽ chung (không viền ngoài, nét trong mảnh, blur nhóm) |
| §1.4, §1.5 | Màu; **không nướng ánh sáng** |
| §1.6 (F1–F30, T1–T6) | Liền mạch và hợp lý: điểm bám, chồng mép, lỗi vật lơ lửng, bài test |
| §1.7, §1.8 | Thứ tự lớp; quy ước `data-part` |
| §2.2 | Công cụ đo |
| §2.4 | Quy trình khi **không có ảnh REF** (phần lớn chi tiết điều tra thuộc loại này) |
| Phần 3 | Ánh sáng và animation chưa chốt |

File đi kèm: `INVESTIGATE_LOG.md` = kiểm kê 25 điểm điều tra từ JSON, số tính phóng to, lệch greybox. **Không phải quy tắc**; khi vẽ chỉ dùng làm nguồn kiểm kê (phải đọc lại JSON).

**Ba tầng, không trộn:**

| Tầng | Là gì | Nằm ở đâu |
|---|---|---|
| **A. Phong cách chung** | Dùng cho MỌI chi tiết điều tra, không chứa tên/toạ độ của riêng một NPC | Phần 1 |
| **B. Quy trình + cổng** | Dùng cho MỌI chi tiết | Phần 2 (và Phụ lục) |
| **C. Dữ liệu riêng** | Danh sách điểm của từng NPC, vùng, nguồn câu `info`/`thought`, kiểm kê, bảng màu | CHỈ trong comment SVG của nhân vật đó (danh sách gốc ở `INVESTIGATE_LOG.md` §1) |

Thấy tên NPC, toạ độ hay câu thoại của một điểm lọt vào tầng A/B → chuyển về comment SVG hoặc LOG (bẫy BI11).

**Thẻ trạng thái** (định nghĩa chung: `SKILL.md` §1.5): `[CHỜ-ÁNH-SÁNG]`, `[CHỜ-ANIMATION]`, `[CHỜ-QUYẾT]` (liệt kê ở Phần 3).

---

## Nguyên tắc nền

1. **Nguồn của hình là JSON và GDD, không phải ảnh REF.** REF1 không có chi tiết điều tra nào (nhân vật duy nhất có art thật, Ánh Dương, không có bộ điều tra). Hình lấy từ câu `info`/`thought` trong `Data/Investigate/*.json`; REF1 chỉ dùng làm mẫu phong cách. Chi tiết nào JSON không nói thì **hỏi, không bịa**.
2. **Chi tiết điều tra là một phần của NPC.** Cửa sổ Focus View hiển thị **bản sao hình ảnh** của NPC (sao chép mọi `SpriteRenderer` đang bật, kể cả sprite con). Nên chi tiết phải cùng ngôn ngữ vẽ, cùng dáng, cùng quy tắc ánh sáng với nhân vật.
3. **Cùng độ nổi.** Giao diện cố ý không biết điểm nào là manh mối. Art cũng không được để lộ: chi tiết manh mối và không-manh-mối có **cùng kích thước, tương phản, mức chi tiết** (§1.3).
4. **Frontend không sửa dữ liệu cốt truyện.** JSON (vùng, cờ, `clue`, thoại) không thuộc Frontend. Art lệch vùng thì **báo và đề xuất**, không tự sửa (§1.7, Q3).
5. **Không bịa; PLACEHOLDER không phải nội dung cuối.** Chi tiết Ngày 3 trong JSON đang là `[PLACEHOLDER]`.
6. **Ánh sáng và animation chưa chốt** (Phần 3): sprite không mang sẵn ánh sáng (`CHARACTER_STYLE.md` §1.5). Chi tiết phải đọc được ở **độ phóng to thật** (§1.6).

---

# PHẦN 1. QUY TẮC THIẾT KẾ CHI TIẾT ĐIỀU TRA

*(Tầng A. Dùng cho mọi chi tiết điều tra.)*

## 1.1 Ngôn ngữ vẽ chung

Kế thừa `CHARACTER_STYLE.md` §1.1. Điểm riêng của chi tiết điều tra:
- **Đủ chi tiết để nhận ra loại vật** (đồng hồ khác vòng tay, kẹp tóc khác trâm) khi phóng to, nhưng **cùng mức chi tiết** với phần còn lại của nhân vật (không chi tiết hơn thân, không texture ảnh chụp).
- **Không chữ trong ảnh:** mã `LC-07`, logo, thẻ sinh viên vẽ bằng **ký hiệu/khối**, không chữ đọc được; chữ do dòng `info` (UI) mang. Đề xuất mặc định (Q7).
- Nét ≥ 1 px REF1; chi tiết nhỏ hơn ngưỡng đọc thì bỏ hoặc gộp (E24 của Train áp dụng tương tự).

## 1.2 Các nhóm chi tiết

Đặt tên theo **món** (không theo NPC) khi dùng chung; theo NPC khi riêng (§1.4).

| Nhóm | Ví dụ | Ghi chú |
|---|---|---|
| **Đồ đeo / phụ kiện nhỏ** | đồng hồ, kẹp tóc, vòng cổ, huy hiệu, băng keo trên mặt | Vật nhỏ, đặt đúng chỗ trên người |
| **Vật cầm / mang** | bó hoa, điện thoại, túi xách + móc khoá, ví | Có điểm bám (tay, vai) |
| **Giấy tờ / vật trong túi** | thẻ sinh viên, ảnh trong túi áo | Có thể cần ảnh cận cảnh (Q2) |
| **Trang phục đặc trưng** | quần áo, đồng phục, áo sơ mi, đồ lao động | Vùng lớn; là **phần của áo**, không phải vật rời |
| **Dấu vết trên người** | băng gạc, hình xăm | Nằm trên da/vải |

**Trang phục đặc trưng nghiêng về thiết kế nhân vật** (`CHARACTER_STYLE.md`): áo phải *đọc ra* đúng tính chất mà câu `thought` nói ("đẹp", "gọn gàng", "phẳng phiu", "lấm lem bụi"). Thể hiện bằng **mảng màu và nét đơn giản** theo phong cách (nếp phẳng, vài vệt bẩn dạng mảng), không dùng texture. Đây là yêu cầu cho art nhân vật, không phải mô-đun `INV_` riêng.

## 1.3 Cùng độ nổi (không làm lộ manh mối)

Quy tắc cốt lõi của thành phần này. Với mọi chi tiết của một NPC, kể cả chi tiết không phải manh mối:
1. **Cùng nhóm kích thước:** chi tiết cùng loại có cỡ tương đương; không chi tiết nào lớn hơn rõ rệt so với vùng điều tra của nó.
2. **Cùng tương phản:** không chi tiết nào có màu nhấn, sáng hơn, hay tương phản mạnh hơn các chi tiết khác.
3. **Cùng mức chi tiết:** không bỏ trống chi tiết không-manh-mối cho nhàm, không dồn chi tiết cho manh mối.
4. **Không dấu hiệu phụ:** không viền sáng, quầng, đổ bóng riêng, hay vị trí "nổi bật" cho manh mối.
5. Cặp cùng loại (hai đồng hồ hồng, một cái là manh mối) vẽ **cùng mức** (§1.4).
6. Biết điểm nào là manh mối là thông tin **để kiểm kê**, không được ảnh hưởng độ nổi khi vẽ.

Kiểm: IK1 (§1.10.1).

## 1.4 Chi tiết dùng chung giữa các nhân vật

Một số chi tiết phải **trùng khớp** ở nhiều nhân vật (danh sách ở `INVESTIGATE_LOG.md` §1: đồng hồ hồng, kẹp tóc hồng, hình mặt trời, hình xăm). Quy tắc:
- **Một file nguồn SVG cho mỗi món chung** (`INV_<Món>.svg` ở `ArtSource/WorldArt/InvestigateSpots/`); mọi chỗ dùng đều lấy từ file này, chỉ khác tỉ lệ/vị trí (BI5).
- Chi tiết xuất hiện **hai nơi trong cốt truyện** (ví dụ kẹp tóc thật trên tóc cô và kẹp trong các ảnh ở túi áo Quân) phải **nhận ra là cùng một món**: cùng hình, cùng màu.
- **Tên file:** `INV_<Món>` cho vật chung (ví dụ `INV_PinkWatch`, `INV_PinkHairClip`); `INV_<NPC_ID>_<Món>` cho vật riêng, dùng **ID đầy đủ trong `NpcIds.cs`** vì có hai NPC tiền tố gần giống (Báo ở Ngày 1, Thiên Bảo ở Ngày 3) (BI10, Q11).

## 1.5 Cách tổ chức: sprite riêng hay vẽ liền `[CHỜ-QUYẾT]`

Greybox dùng **sprite con riêng** của NPC. Hai hướng:

| Hướng | Ưu | Nhược |
|---|---|---|
| **Sprite riêng gắn vào NPC** | Dễ dùng lại món chung, dễ chỉnh vị trí | NPC nhiều dáng (`Stand`, `Sit`, `Walk`), tay/chân đổi vị trí: mỗi dáng phải đặt lại chi tiết (cần code hoặc nhiều việc) |
| **Vẽ liền trong PNG nhân vật theo từng dáng** | Luôn đúng chỗ ở từng dáng; không cần code | Khó đổi, mỗi dáng phải vẽ lại chi tiết |

**Đề xuất mặc định (Q1):** **vẽ liền trong PNG nhân vật theo từng dáng**, mỗi chi tiết là một `data-part` riêng `inv_<tên>` trong SVG nhân vật (để xuất tách lớp được về sau), lấy hình từ **file nguồn chung** (§1.4). Khi đã có art liền, **tắt các sprite greybox con** để tránh nhân đôi ở Focus View (cần duyệt sửa scene, BI8).

## 1.6 Phóng to và độ rõ

NPC trong Focus View chiếm ~80% chiều cao cửa sổ (PROPOSED, `InvestigateConfig`), nên chi tiết được nhìn **to hơn** nhiều so với trong toa.

**Công thức hệ số phóng so với PNG gốc:**

`hệ số = (chiều cao cửa sổ Focus View tính bằng px × 0.8) ÷ (chiều cao NPC tính bằng unit × 370)`

- Hệ số ≤ 1: hình được thu nhỏ so với PNG, nên nét. Hệ số > 1: phóng quá gốc, bị mềm.
- Với NPC cao 2.47 unit, PNG cao ≈ 914 px. Hệ số vượt 1 chỉ khi cửa sổ Focus View cao hơn ≈ 1143 px, tức **không xảy ra ở 1080p**; có thể xảy ra ở 1440p hoặc 4K (`INVESTIGATE_LOG.md` §2).
- **Đề xuất (Q5):** @2x (PPU 370) đủ cho 1080p; **đo chiều cao cửa sổ thật** (`UiConfig.asset`/`FocusView.prefab`) để xác nhận; chỉ xét @3x/@4x nếu nhắm 4K.
- **Blur nhóm** (`feGaussianBlur .45`, `CHARACTER_STYLE.md` §1.1) có thể làm mờ chi tiết nhỏ khi phóng to: kiểm ở IK3 (IE19).
- **Trong toa:** chi tiết không bắt buộc đọc được ở kích thước toa, nhưng **không được biến mất** (Q8).

## 1.7 Vùng điều tra (`region`) và art `[CHỜ-QUYẾT]`

Mỗi điểm là một hình chữ nhật `region` trong **toạ độ cục bộ NPC** (gốc ở chân NPC, `x` từ trục giữa, `y` hướng lên, đơn vị unit), **do JSON định nghĩa theo khối greybox**, không theo art thật. UI vẽ **ô sáng** lên đúng vùng. Code **chỉ đọc vùng**, không đọc hình.

Hệ quả: khi nhân vật thật có hình dáng và chiều cao khác greybox, vùng có thể **lệch vật** (ô sáng không trùm đúng chi tiết). `INVESTIGATE_LOG.md` §3 cho thấy nhiều vùng có đỉnh cao hơn mốc người lớn 2.47 unit.

**Đề xuất mặc định (Q3):**
1. Frontend **không sửa JSON** (`FRONTEND_GUIDE` §1, §5).
2. Vẽ chi tiết **nằm trong vùng** hiện có, trong giới hạn hợp lý của dáng/tỉ lệ nhân vật.
3. Lập **bảng đối chiếu vùng** cho mỗi NPC (id, vùng JSON, vị trí chi tiết trong art, độ lệch, ô sáng có trùm vật không). Chi tiết lệch nhiều: báo user, **đề xuất** vùng mới; user quyết ai sửa JSON.
4. Chiều cao mỗi NPC lấy từ brief nhân vật (`SKILL.md` §2.2); vùng tính theo chiều cao đó (Q9).

## 1.8 Ánh sáng `[CHỜ-ÁNH-SÁNG]`

Kế thừa `CHARACTER_STYLE.md` §1.5: **không nướng ánh sáng.** Điểm riêng:
- Kim loại bóng (đồng hồ, huy hiệu, móc khoá): **không vẽ vệt phản chiếu cứng**; ánh sáng do engine.
- Cửa sổ Focus View render NPC bằng **camera riêng**: 2D Light của cảnh tàu có áp lên bản sao hay không còn mở (Q10, thuộc `fe-lighting-fx`).

## 1.9 Biến thể

| Yếu tố | Cần xét | Hướng điều chỉnh |
|---|---|---|
| **Nhóm** | đồ đeo · vật cầm · giấy tờ · trang phục · dấu vết (§1.2) | Mỗi nhóm một mức vẽ phù hợp, nhưng cùng độ nổi (§1.3) |
| **Dáng** | `Stand`, `Sit`, `Walk` | Chi tiết phải đúng chỗ và **không bị che** ở từng dáng (IE17); dáng `Sit`/`Walk` còn TBD |
| **Bên trái/phải** | tay trái/phải, túi bên nào | Là của **nhân vật**, không phải của màn hình; xác nhận bên nào hiện ra ở dáng đó (IE3) |
| **Ngày** | Ngày 1 (7 NPC) · Ngày 3 (PLACEHOLDER) | Ngày 1 trước; Ngày 3 chưa làm khi chưa chốt (Q4) |
| **Trạng thái điều tra** | chưa · đang giữ · đã điều tra | **Không** đổi art theo trạng thái: UI vẽ ô màu |
| **Chiều cao NPC** | người lớn · trẻ em · khác | Vùng tính lại theo chiều cao (Q9) |

## 1.10 Liền mạch và hợp lý (tránh lỗi)

Kế thừa `CHARACTER_STYLE.md` §1.6 (năm nguyên tắc nền, F1–F30, T1–T6): điểm bám, chồng mép, vật lơ lửng, tay/phụ kiện. Dưới đây là phần riêng của chi tiết điều tra.
Mã **IE1–IE20**. Báo cáo cuối ghi đã dò IE nào, IE nào không áp dụng.

**Gắn kết và vị trí**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| IE1 | Vật lơ lửng không gắn cơ thể: đồng hồ không ở cổ tay, huy hiệu không trên áo, kẹp tóc không trên tóc, móc khoá không trên túi, ví lòi ra mà không gắn túi | Mỗi vật ghi **điểm bám** ở kiểm kê; chồng mép; `CHARACTER_STYLE.md` F23, F24 |
| IE2 | Vật xuyên cơ thể hoặc sai lớp (điện thoại xuyên tay, ví xuyên túi) | Theo thứ tự lớp (`CHARACTER_STYLE.md` §1.7); vật lòi ra nằm trên mép túi, một phần trong túi |
| IE3 | Sai bên trái/phải so với câu `thought` (ví dụ băng gạc ở tay trái, than đau tay phải), hoặc bên cần thấy bị che ở dáng nghiêng | Bên là của **nhân vật**; kiểm tay nào hiện ở dáng đó; nếu cần thấy cả hai bên thì hướng nhìn/dáng phải cho thấy cả hai (hỏi nếu không được) |
| IE4 | Tỉ lệ vật sai so với người (đồng hồ quá to/nhỏ so với cổ tay) | So với nhân vật; trong vùng điều tra |
| IE5 | Chi tiết nhỏ hơn ngưỡng đọc ở độ phóng to thật (móc khoá gấu) | Công thức §1.6; IK3; E24 |
| IE6 | Không đọc ra là vật gì khi phóng to (đồng hồ nhìn như vòng tay) | Hình đặc trưng đúng **loại**; kiểm kê ghi tên loại cụ thể (B2) |

**Cùng độ nổi và dùng chung**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| IE7 | Manh mối nổi hơn hẳn (to hơn, tương phản hơn, nhiều chi tiết hơn, màu nhấn) | §1.3; IK1 |
| IE8 | Chi tiết không-manh-mối bị bỏ trống chi tiết | Cùng mức chi tiết (§1.3) |
| IE9 | Cặp vật cùng loại vẽ khác nhau khi cốt truyện nói cùng (hai đồng hồ hồng) | Một thiết kế (§1.4) |
| IE10 | Chi tiết dùng chung không khớp (kẹp tóc trên tóc cô khác kẹp trong ảnh ở túi Quân) | Một file nguồn (§1.4) |

**Nội dung**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| IE11 | Bịa chi tiết ngoài câu `info`/`thought` (logo cụ thể, ảnh thẻ có mặt rõ…) | Chỉ vẽ theo JSON/GDD; hỏi nếu thiếu |
| IE12 | Chữ đọc được trong ảnh (mã `LC-07`, chữ trên logo) | Ký hiệu không chữ (§1.1, Q7) |
| IE13 | Coi chi tiết PLACEHOLDER (Ngày 3) là nội dung cuối | Đánh dấu PLACEHOLDER; chưa làm khi chưa chốt |
| IE14 | Hình mâu thuẫn với câu `info`/`thought` của chính điểm đó | Đối chiếu câu thoại từng chi tiết ở kiểm kê |

**Gameplay và kỹ thuật**

| # | Lỗi | Cách tránh / cách kiểm |
|---|---|---|
| IE15 | Chi tiết ngoài vùng hoặc lệch vùng nên ô sáng không trùm vật | IK2; bảng đối chiếu (§1.7); không tự sửa JSON |
| IE16 | Nhân đôi hình ở Focus View: art liền cộng sprite greybox con vẫn bật | Tắt greybox khi có art (cần duyệt) |
| IE17 | Chi tiết bị che hoặc cắt khi đổi dáng (dáng `Sit` che túi/đồng hồ) | Kiểm từng dáng |
| IE18 | Nướng ánh sáng vào vật (highlight kim loại, bóng đổ) | `CHARACTER_STYLE.md` §1.5 |
| IE19 | Chi tiết bị mờ khi phóng to vì blur nhóm hoặc PNG thấp | IK3; hỏi nếu cần ngoại lệ blur |
| IE20 | Nhầm tên/NPC: Báo vs Thiên Bảo, hai đồng hồ | Dùng ID đầy đủ; §1.4 |

### 1.10.1 Bài test riêng của chi tiết điều tra

Dùng T1–T6 của `CHARACTER_STYLE.md` §1.6.3 và thêm 3 bài:

| # | Test | Cách làm | Bắt được |
|---|---|---|---|
| IK1 | **Cùng độ nổi** | Mở Focus View (hoặc ảnh thu phóng đúng) của một NPC với mọi điểm; làm mờ/xám: không điểm nào nổi hẳn; so cỡ, tương phản, mức chi tiết theo bảng | IE7, IE8, IE9 |
| IK2 | **Vùng và ô sáng** | Chồng `region` từ JSON lên art ở độ phóng to thật (chạy `BaoInvestigate_Test` hoặc tương đương): ô trùm đủ vật, không trùm vật khác; ghi độ lệch | IE15, IE3 |
| IK3 | **Phóng to thật** | Xem ở độ phóng thật (công thức §1.6) và ở kích thước toa: chi tiết nhỏ đọc được ở phóng to, không biến mất ở toa; bản sao không lỗi/nhân đôi | IE5, IE16, IE19 |

Chưa có script: làm thủ công hoặc đề xuất thêm vào công cụ (`CHARACTER_STYLE.md` §2.2, hỏi Art Lead).

## 1.11 Thứ tự lớp

Chi tiết nằm trong thứ tự lớp của nhân vật (`CHARACTER_STYLE.md` §1.7: phụ kiện, tay, tay áo, dây đeo, vật cầm trước bàn tay…). Sorting Layer của NPC là `Characters`. Nếu dùng sprite con (phương án khác Q1): cùng Sorting Layer và `Order in Layer` cao hơn thân; `InvestigateStage` sao chép layer, thứ tự và màu của nguồn.

## 1.12 Quy ước `data-part`

Quy ước chung: `CHARACTER_STYLE.md` §1.8. Chi tiết điều tra: `data-part="inv_<tên>"` (ví dụ `inv_watch`, `inv_hairclip`, `inv_tattoo`); cùng tên dùng nhiều lần được. Phần tử ánh sáng chờ chốt: `data-light="baked"`.

---

# PHẦN 2. LÀM VIỆC VỚI DỮ LIỆU VÀ VỚI XƯƠNG CỦA GAME

*(Tầng B. Dùng cho mọi chi tiết.)*

**Khác các thành phần trước:** nguồn của hình là **JSON và GDD**, gần như không có ảnh REF. Quy trình theo `CHARACTER_STYLE.md` §2.4 (không có REF): brief → phác → kiểm kê → vẽ → cổng thay thế. Nếu Art Lead đưa **ảnh tham chiếu cho một món**, thêm các bước đo hình/màu của `CHARACTER_STYLE.md` §2.1.

## 2.1 Hiện trạng game và ràng buộc (BASELINE FOR TESTING)

**Đọc lại `Data/Investigate/*.json`, `InvestigateStage.cs`, `FocusView.cs`, `InvestigateConfig.asset`, scene `BaoInvestigate_Test` trước mỗi lần làm.**

**Cách hệ thống hoạt động (ảnh hưởng art):**
1. Người chơi chọn điều tra NPC → cửa sổ giữa màn hình (DL-486, CONFIRMED): chỉ NPC được phóng to, cảnh tàu phía sau mờ và tối.
2. `InvestigateStage` **sao chép mọi `SpriteRenderer` đang bật** của NPC (kể cả sprite con) lên sân khấu riêng; camera riêng chụp. Bản sao giữ layer, thứ tự, màu.
3. NPC chiếm ~80% chiều cao cửa sổ, đứng lệch trái (PROPOSED).
4. Mỗi điểm là `region` trong toạ độ cục bộ NPC (§1.7); UI vẽ ô sáng; code không đọc hình.
5. Giữ chuột trái trên điểm để điều tra; xong hiện dòng `info` (nếu có) rồi `thought`; một điểm không điều tra lại được.
6. Số lượt điều tra mỗi ngày dùng chung cho mọi NPC (`InvestigateConfig.asset`; `DEV_NOTES.md` ghi 5/ngày).
7. **Giao diện không biết điểm nào là manh mối** (code ghi rõ): căn cứ của quy tắc cùng độ nổi.

| Điều | Hiện trạng |
|---|---|
| Art InvestigateSpots thật | **Chưa có.** Thư mục `Frontend/WorldArt/InvestigateSpots/` chưa có file |
| Greybox của chi tiết | Sprite con của NPC (ví dụ `NPC_BAO/Watch (greybox)` ở (0.45, 1.42) cỡ 0.18 × 0.14; `NPC_BAO/FaceTape (greybox)` ở (0, 2.9) cỡ 0.22 × 0.10), nằm **bên trong** vùng điều tra (vùng lớn hơn ~1.7 lần) |
| Thân NPC (greybox) | Khối `Body` + `HoverOutline` + `Label`; Báo 0.8 × 3.3 unit, Khánh 0.8 × 2.45 unit. **Vùng JSON đặt theo các khối greybox này** |
| Hiển thị Focus View | UI vẽ ô chữ nhật nửa trong suốt (xanh nhạt; xám khi khoá; xanh lá đã điều tra; vàng đang giữ) lên `region`: **UI, không phải art** |
| Thông tin sau khi điều tra | Chỉ **chữ** (`info`, `thought`); không có ảnh cận cảnh món đồ |
| Cỡ cửa sổ Focus View | **Chưa đọc** (`UiConfig.asset`/`FocusView.prefab`); cần để tính hệ số phóng (§1.6) |

**Ràng buộc:**
1. **Thay áo, giữ xương:** chỉ đổi hình. Không đổi collider, ID, marker, anchor, `region` trong JSON, code `InvestigateStage`/`FocusView`.
2. Cần sửa JSON, code, hoặc scene (ví dụ tắt greybox con) → **hỏi user trước**.
3. Chữ và nội dung do JSON/GDD, không do art.

## 2.2 Quy trình (không có ảnh REF; nguồn là JSON)

Tóm tắt: **Lấy nguồn → Hồ sơ NPC → Kiểm kê chi tiết → Phác món then chốt → Vẽ → Cổng → Sổ bẫy.**

### Bước 0. Lấy nguồn
- Đọc `Data/Investigate/<NPC>.json` và `NpcIds.cs`; liệt kê mọi điểm: `id`, `region`, `clue`, `info`, `thought`; đánh dấu **PLACEHOLDER**.
- Kiểm tra `INVESTIGATE_LOG.md` §1 làm điểm xuất phát (phải đối chiếu lại JSON).

### Bước 1. Hồ sơ NPC
- Lấy **chiều cao, dáng, hướng nhìn** từ brief/kiểm kê của nhân vật (`CHARACTER_STYLE.md` §2.1 bước 0, §2.4).
- Lập **bảng đối chiếu vùng** (§1.7): vùng JSON ↔ vị trí dự kiến trên art; ghi điểm có đỉnh vùng cao hơn thân thật.

### Bước 2. Kiểm kê chi tiết
Mỗi dòng: `id` · **tên loại cụ thể** · nguồn (câu `info`/`thought`) · manh mối hay không (**chỉ để biết, không ảnh hưởng độ nổi**) · điểm bám · bên trái/phải · dáng cần thấy · kích thước (unit) · vùng · dùng chung? · `[x]` sau khi vẽ. Ví dụ đúng: "đồng hồ đeo tay, mặt tròn, dây da, ở cổ tay phải"; sai: "đồng hồ".

### Bước 3. Phác món then chốt
- Với món dùng chung hoặc món manh mối chính (đồng hồ hồng, kẹp tóc hồng): **phác 2–3 hướng** → user chọn trước khi vẽ nhiều *(đề xuất, chờ Art Lead chốt)*.

### Bước 4. Vẽ
- Theo `CHARACTER_STYLE.md` Phần 1 + §1.3 (cùng độ nổi) + §1.4 (dùng chung). Chi tiết là `data-part="inv_<tên>"`.
- Tuân §1.8 (không nướng ánh sáng) và §1.10 (liền mạch).

### Bước 5. Cổng kiểm tra
- Chạy các cổng ở §2.4, lặp lại bước 4 tới khi qua hết.

### Bước 6. Sổ bẫy và bàn giao
- Dò **Sổ bẫy** (Phụ lục) và danh mục IE1–IE20 (§1.10), ghi kết quả vào báo cáo.
- Xuất PNG nhân vật, gắn Unity theo `SKILL.md` §8.

## 2.3 Công cụ đo

Dùng chung: `CHARACTER_STYLE.md` §2.2 (`gridcrop.ps1`, `pickset.ps1`, `export.ps1`, …). Chưa có công cụ cho IK1–IK3 (chồng `region`, so độ nổi, phóng to thật): làm thủ công qua `BaoInvestigate_Test` hoặc đề xuất thêm (hỏi Art Lead).

## 2.4 Cổng kiểm tra (phải qua HẾT)

Không có mask REF nên không có cổng IoU/ΔE; thay bằng cổng thay thế (`CHARACTER_STYLE.md` §2.4).

| Cổng | Cách đo | Ngưỡng (BASELINE) |
|---|---|---|
| Đúng nguồn | Đối chiếu từng chi tiết với câu `info`/`thought` | Không mâu thuẫn, không bịa, không chữ đọc được |
| Cùng độ nổi | IK1 | Không điểm nào nổi hẳn; cỡ, tương phản, chi tiết tương đương |
| Vùng điều tra | IK2 + bảng đối chiếu | Ô sáng trùm đủ vật; lệch nhiều thì đã báo user, không tự sửa JSON |
| Phóng to thật | IK3 | Đọc được ở phóng to; không biến mất ở toa; không nhân đôi |
| Dùng chung | So các chỗ dùng cùng món | Cùng một nguồn, nhận ra là cùng một món |
| Khớp xương | Scene/JSON | Không đổi `region`, ID, code; greybox con xử lý đúng (đã duyệt) |
| Không nướng ánh sáng `[CHỜ-ÁNH-SÁNG]` | Xem nền tối/sáng; soát `data-light` | Không highlight/bóng đổ; kim loại không vệt phản chiếu cứng |
| **Liền mạch và hợp lý** | T1–T6 (Characters) + IK1–IK3 + danh mục IE1–IE20 và F1–F30 | 0 vật lơ lửng, mọi dòng đã dò và ghi kết quả |
| Ảnh cạnh nhau | Chi tiết cạnh nhân vật đã duyệt, ×2–4 | Cùng ngôn ngữ vẽ |
| Checklist | Sổ bẫy BI1–BI11 + kiểm kê đủ `[x]` | Ghi kết quả vào báo cáo |

**Điểm đạt mà ảnh hoặc checklist còn lệch → chưa xong.**

---

# PHẦN 3. CHƯA CHỐT: ÁNH SÁNG, ANIMATION, ĐỀ XUẤT CHỜ ART LEAD

Quy tắc chung về ánh sáng và animation (ràng buộc tạm, định nghĩa thẻ): `SKILL.md` §1.5.

**Ràng buộc tạm thời (áp dụng ngay)**
1. Sprite không mang sẵn ánh sáng (§1.8).
2. Không sửa JSON, code, scene khi chưa được duyệt.
3. Không bịa chi tiết; không làm Ngày 3 khi còn PLACEHOLDER.
4. Giữ SVG chia `data-part` (`inv_*`).

**Các chỗ cần sửa khi chốt**

| Chủ đề | Chỗ gắn thẻ | Câu hỏi cần chốt |
|---|---|---|
| Ánh sáng | §1.8, §2.4 | Bản sao NPC ở Focus View có chịu 2D Light của cảnh tàu không (`fe-lighting-fx`)? |
| Animation | §1.9 (dáng) | Chi tiết theo cơ thể khi nhân vật có animation cut-out; dáng `Sit`/`Walk` |

**Đề xuất chờ Art Lead duyệt `[CHỜ-QUYẾT]`** (mỗi câu có đề xuất mặc định; skill tạm theo mặc định)

| # | Câu hỏi | Đề xuất mặc định | Chỗ ảnh hưởng |
|---|---|---|---|
| Q1 | Chi tiết là sprite con riêng hay vẽ liền trong PNG nhân vật? | **Vẽ liền theo từng dáng**, `data-part` riêng `inv_*`, nguồn chung; tắt greybox con khi có art (cần duyệt) | §1.5 |
| Q2 | Ảnh cận cảnh từng món (`FRONTEND_GUIDE` §2, `UI/FocusView`): có làm không? | **Không** trong bản đầu (chưa có trong code, cần sửa code); `info`/`thought` chữ là đủ. Nếu làm: thư mục `UI/FocusView`, cần duyệt sửa code | §1.2 |
| Q3 | Ai sửa `region` trong JSON khi art thật khác greybox? | **Frontend không sửa**; vẽ trong vùng, lập bảng đối chiếu, user quyết | §1.7 |
| Q4 | Phạm vi: Ngày 1 hay cả Ngày 3? Vẽ 5 manh mối hay cả 19 điểm? | **Ngày 1 trước**, **vẽ cả 19 điểm** (vì cùng độ nổi); Ngày 3 chờ hết PLACEHOLDER; bắt đầu với Báo (có `BaoInvestigate_Test`) | §1.9 |
| Q5 | Độ phân giải: có xuất @3x/@4x cho NPC có điều tra không? | **@2x đủ ở 1080p**; đo cửa sổ Focus View để xác nhận; chỉ xét khi nhắm 4K | §1.6 |
| Q6 | Chi tiết dùng chung (đồng hồ hồng, kẹp tóc hồng, mặt trời, hình xăm): một nguồn? Ảnh trong túi Quân vẽ rõ không? | **Một nguồn** cho mọi chỗ; ảnh trong túi hoãn tới khi quyết Q2 | §1.4 |
| Q7 | Chữ trên vật (mã `LC-07`, thẻ sinh viên): vẽ chữ hay để `info` mang chữ? | **Không chữ đọc được**; ký hiệu/khối; `info` mang chữ | §1.1 |
| Q8 | Chi tiết có cần đọc ở kích thước toa? | **Chỉ cần ở phóng to**; ở toa không được biến mất | §1.6 |
| Q9 | Chiều cao NPC: ai lập danh sách để tính lại vùng? | Art Lead cung cấp chiều cao theo brief nhân vật; Claude Code lập bảng đối chiếu vùng | §1.7 |
| Q10 | Ánh sáng 2D có áp lên bản sao NPC trong Focus View? | Chờ `fe-lighting-fx` | §1.8 |
| Q11 | Tên file: theo món hay `INV_<NPC>_<Món>`? | `INV_<Món>` cho vật chung; `INV_<NPC_ID>_<Món>` cho vật riêng, ID đầy đủ | §1.4 |

Giới hạn kích thước PNG: theo `TRAIN_STYLE.md` (Phần 3, Q9) nếu có file PNG riêng. Nếu vẽ liền (Q1), thư mục `Frontend/WorldArt/InvestigateSpots/` có thể chỉ chứa `.gitkeep`, còn file nguồn chung nằm ở `ArtSource/`.

---

# PHỤ LỤC. SỔ BẪY (INVESTIGATESPOTS)

*(Bắt buộc dò trước khi báo xong. Áp dụng cho cả Phần 1 và Phần 2.)*

Quy định: mỗi lần user/Art Lead chỉ ra một lỗi mới → thêm một dòng (triệu chứng → nguyên nhân → cách chặn), ghi ví dụ và ngày.
Lỗi hình dáng/vật lý cụ thể nằm ở danh mục IE (§1.10) và F1–F30 (`CHARACTER_STYLE.md`); Sổ bẫy này giữ lỗi ở mức quy trình.
Chưa thử vẽ InvestigateSpots nên **mọi dòng dưới đây là dự phòng**.

| # | Triệu chứng | Nguyên nhân | Cách chặn | Ví dụ |
|---|---|---|---|---|
| BI1 | Người chơi đoán ra manh mối vì chi tiết đó nổi hơn | vẽ manh mối kỹ hơn/to hơn/tương phản hơn | Nguyên tắc nền 3; §1.3; IK1; IE7 | Dự phòng |
| BI2 | Tự sửa JSON `region` hoặc code `InvestigateStage`/`FocusView` cho vừa art | "sửa cho vừa" | Nguyên tắc nền 4; §1.7; §2.1 ràng buộc; hỏi user | Dự phòng |
| BI3 | Bịa chi tiết/chữ ngoài JSON; coi PLACEHOLDER Ngày 3 là final | thiếu nguồn, làm trước | Nguyên tắc nền 1, 5; §2.2 bước 0; IE11, IE13 | Dự phòng |
| BI4 | Vật lơ lửng hoặc sai bên trái/phải so với câu thoại | không ghi điểm bám và bên ở kiểm kê | §2.2 bước 2; IE1, IE3 | Dự phòng |
| BI5 | Hai bản vẽ khác nhau cho món cần trùng (hai đồng hồ hồng; kẹp tóc trên tóc và trong ảnh) | không có nguồn chung | §1.4; IE9, IE10 | Dự phòng |
| BI6 | Chi tiết mờ khi phóng to, hoặc chữ đọc được trong ảnh | không tính hệ số phóng; vẽ chữ | §1.6; §1.1; IK3; IE5, IE12 | Dự phòng |
| BI7 | Nướng highlight/phản chiếu vào kim loại | chép ánh sáng của ảnh/vật thật | §1.8; IE18 | Dự phòng |
| BI8 | Nhân đôi hình ở Focus View: art liền cộng sprite greybox con còn bật | `InvestigateStage` sao chép mọi `SpriteRenderer` đang bật | §1.5; IK3; IE16 | Dự phòng |
| BI9 | Chỉ kiểm ở kích thước toa, không kiểm Focus View | bỏ qua cơ chế phóng to | IK1–IK3; §2.4 | Dự phòng |
| BI10 | Nhầm Báo (Ngày 1) với Thiên Bảo (Ngày 3), hoặc đặt tên/vùng sai NPC | tiền tố ID gần giống | §1.4 (ID đầy đủ); IE20 | Dự phòng |
| BI11 | Quy tắc hoặc số liệu của một NPC bị áp cứng cho mọi NPC (tên, vùng, câu thoại, chiều cao greybox 3.3 của Báo) | dùng một ca làm khuôn; chép số từ LOG vào quy tắc | Nguyên tắc nền 1; tầng C; số liệu ở `INVESTIGATE_LOG.md` | Dự phòng |
