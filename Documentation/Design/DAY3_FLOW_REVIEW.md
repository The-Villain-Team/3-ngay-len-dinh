# Ngày 3: đánh giá flow và đề xuất (so sánh với ngày 1, ngày 2)

## Cập nhật trên nhánh ngày 3

Bé Bi chạy từ cửa xa ở cùng toa, hỏi người chơi trước. Chị Xuân chạy tới sau khi câu của Bi kết thúc. Người chơi bắt đầu ở T1-04, cạnh ghế trống T1-03. Chọn mời chị Xuân ngồi thì người chơi vẫn giữ ghế, còn Bi đứng cạnh mẹ để mỗi người có vùng bấm riêng. Bức tranh nằm trong Investigate của Bi và mở chủ đề “Bức tranh” khi quay lại gặp bé. Chị Xuân giữ mục hỏi thăm, nhẫn và túi. Anh Dũng ngồi ở T3-04 và trả lại ghế cho toa khi đứng dậy đi tìm gia đình.

**Đề xuất cho lượt chỉnh tiếp theo**

- **Toa 2, vụ ví.** Giữ đường vào qua Thiên Ân. Thêm đường vào qua Tân khi người chơi đi qua chỗ nối toa 2–3. Tân kể một chi tiết anh tận mắt thấy rồi chỉ chỗ tìm Thiên Ân. Người chơi vẫn cần nghe Ân mô tả ví và tìm được ví ở Thiên Bảo trước khi đối chất. Hai đường chung một kết quả và một lượt thưởng. Bỏ điều kiện khóa do đã chọn “Chúc may mắn” để người chơi có thể quay lại điều tra.
- **Gia Huy.** Cho Huy có mặt trên tàu. Khi toa kín và người chơi đang ngồi, dùng cảnh xin ghế. Nếu người chơi đi bộ, cho bấm Huy ở gần cửa toa 2 và nghe cùng lời kể về vết thương. Hai cách dùng chung manh mối băng gạc và kết quả vạch mặt. Vụ ví chạy được kể cả khi người chơi bỏ qua Huy.
- **Toa 3, mạch gia đình.** Sau khi Bi giải thích huy hiệu, gợi người chơi sang toa 3 bằng một câu từ chị Xuân về người mặc áo xanh xám. Ở đó người chơi có thể nhận ra huy hiệu của Anh Dũng rồi quay lại nhìn kết quả gia đình. Cuốn sổ của Ánh Dương tạo thêm lý do trở lại toa 3 vào gần ga cuối.
- **Toa 4, một điểm đến rõ ràng.** Đưa cậu bé chơi game xuống toa 4. Để người chơi nghe cậu nhờ chơi hộ từ cửa nối, rồi dùng lời hẹn gặp chị cậu ở ga cuối làm phần kết nếu thắng. Có thể thử nhịp này trước khi thêm NPC hoặc mini game mới.

<details>
<summary>Prompt ImageGen cho sprite Anh Dũng ngồi</summary>

Ảnh đầu vào là `NPC_ANH_DUNG_Stand.png` và `NPC_BAO_Sit.png`. Sprite mới lưu tại `Game/Assets/_Project/Frontend/WorldArt/Characters/NPC_ANH_DUNG_Sit.png`.

> Create one game sprite, a seated pose of the adult man in reference image 1 (Anh Dung). Image 2 is pose and framing reference only, keep absolutely all the design and rendering of image 1. Show the whole adult facing front, sitting upright with shoulders dropped, thighs foreshortened and knees bent with both lower legs descending and both soles resting on the same floor line. Preserve his same head size relative to torso, black slightly tousled widow's peak hair, gray temples, two black oval eyes, no nose or mouth, skin tone, slate-blue rolled-sleeve button-down, tiny orange sun badge on viewer left with his right hand lightly near the badge, charcoal dress pants and scuffed dark shoes. His left hand holds the handle of the same dark worn briefcase on or beside his left knee. Match precisely the soft dark outline, flat illustration and shape vocabulary of reference image 1. Show isolated character sprite on true transparent canvas, full body and shoes visible with tight margin. No chair, floor, text, or shadows outside the silhouette. His hips must visibly read as sitting.

</details>

## Bản review ban đầu

> Ngày viết: 2026-12-13 · Trên `main` (`0bcce44`) · **Chỉ đánh giá + đề xuất, chưa đổi code/scene.**
> Mọi gợi ý là **PROPOSED** cho tới khi user quyết. Nguồn: `Data/Dialogue/D3_*.json`, `Data/Investigate/*.json`, `DayRoster.cs`,
> `Day2SeatRequestFlow.cs` (`SeatRequestSpec.Day3`), `Day3StoryRules`, `Day3ThiefFlow`, `Day3DungFindsFamily`, `Day3AnWander`,
> `GamerKidFlow`, `DaySummary.cs`, `DayRules.cs`, `MeritConfig.asset`, `BaoEvent_Test.unity`, `3_ngay_len_dinyh (1).drawio`.
>
> **Cách nhận xét:** ghi ý kiến vào các dòng `> 💬 Nhận xét:` ngay dưới từng mục (để trống nếu đồng ý).

---

## 1. Flow ngày 3 hiện tại (theo code)

Tàu 4 toa (toa 1 ≈ x 0–37, toa 2 ≈ 40–77, toa 3 ≈ 80–117, toa 4 ≈ 120–157). Người chơi bắt đầu **ngồi ở toa 1 (T1-04)**.

| Toa | Ai ở đó |
|---|---|
| Toa 1 | Người chơi; các lượt xin ghế đi tới chỗ người chơi |
| Toa 2 | Thiên Bảo (x ≈ 43), Tân (44), Thiên Ân đi qua lại quanh 46, Anh Dũng (52), cậu bé chơi game (76) |
| Toa 3 | Chỉ có Ánh Dương (89) |
| Toa 4 | Không có ai |

| Lúc | Chuyện gì xảy ra |
|---|---|
| Mở ngày | Màn "Ngày 3" → vào chơi luôn, **không có cửa sổ Hệ thống** |
| Ga 1 | **Gia Huy** xin ghế: nói dối bị thương; soi băng gạc → vạch mặt (+1); bẫy hình xăm: chọn câu kỳ thị → −1 |
| Lượt 2 | **Chị Xuân + bé Bi** xin ghế: nhường +2, làm ngơ −1. Sau khi nhường mới hỏi được bức tranh của Bi |
| Bất cứ lúc nào | **Vụ ví:** hỏi Thiên Ân → soi ví ở Thiên Bảo → đối chất, Tân lên tiếng → Chú Chương bắt (+2) → trả ví cho Thiên Ân (+2) |
| Bất cứ lúc nào | **Anh Dũng:** cần Bi kể về huy hiệu mặt trời **và** đã soi huy hiệu của anh → "Chị Xuân bé Bi..." → 6 kết thúc, chỉ "hòa giải" +2 |
| Bất cứ lúc nào | **Cậu bé chơi game:** đi ngang thì va phải → mini game điện thoại 20 s, không có Merit |
| Ga cuối | Tổng kết Merit → màn "Kết thúc hành trình" |

Merit tối đa: Huy 1 + Xuân 2 + Bảo 2 + Ân 2 + Dũng 2 = **9** (ngưỡng 7).

> 💬 Nhận xét:

---

## 2. So sánh 3 ngày

| Tiêu chí | Ngày 1 | Ngày 2 | Ngày 3 |
|---|---|---|---|
| **Mở đầu** | Hệ thống Tích Đức giới thiệu, mở khóa Investigate qua Báo | Hệ thống châm chọc / cổ vũ theo Merit hôm qua | ❌ Không có |
| **Chủ đề** | Làm quen với hệ thống | "Nhìn không phải là hiểu" | Ngầm là **gia đình / kết nối** (Xuân–Bi–Dũng, Trần–Ánh Dương) nhưng chưa nói ra |
| **Xin ghế** | 3 lượt, 3 kiểu (nói dối, drama, người cần thật) | 3 lượt (đáng ngờ mà tốt, lừa đảo, người tốt) | 2 lượt (nói dối, gia đình) |
| **Mini game** | Chụp ảnh Quỳnh Anh (+1, mở kết cuối ngày) | Đồng hồ (+1 ga), Hạnh hứng đồ, Thu chỉ đường | Game điện thoại, **không có phần thưởng thật** |
| **NPC nối nhau** | Quân ↔ Nhi, Khánh ↔ bạn gái, Chương → mã LC | Anh Hưng → Nguyên (đồng hồ), Chú Trần → ngày 4 | Xuân/Bi ↔ Dũng (tốt); ví: Ân ↔ Bảo ↔ Tân ↔ Chương |
| **Nhắc lại ngày trước** | – | Mã LC của Chương, kết quả ngày 1 | Chỉ có mã LC ("Chú LC-07!!") |
| **Kết quả cuối ngày** | Crush đồng ý / crush có người yêu / kết Quỳnh Anh | Điểm thi cao | ❌ **Không có**, dù là ngày cuối |
| **Bố trí theo toa** | Rải khắp 4 toa | Rải toa 1–4 | Dồn hết vào toa 2, toa 3–4 gần như trống |

> 💬 Nhận xét:

---

## 3. Nhận xét ngày 3 (xếp theo mức quan trọng)

### Nặng — hỏng logic hoặc làm hụt cái kết

**3.1 Ngày 4 bí mật không mở được.** Điều kiện cần cờ `D3_ANH_DUONG_NOTEBOOK_PICKED`, nhưng chưa có sự kiện nào đặt cờ này. Hệ quả:
câu chuyện Chú Trần ở ngày 2 không dẫn tới đâu; Ánh Dương suốt 3 ngày chỉ có một câu "(Một cô gái siêu xinh đẹp luôn.)".

> 💬 Nhận xét:

**3.2 Ngày cuối không có cao trào và không có cái kết.** Ngày 1 và ngày 2 đều có kết quả riêng cho nhân vật chính; ngày 3 thì không.
Hệ thống Tích Đức (đã hứa "phần thưởng / hình phạt") không tổng kết cả 3 ngày. Lời hứa của cậu bé chơi game ("xuống ga em giới thiệu
chị em") không bao giờ xảy ra.

> 💬 Nhận xét:

**3.3 Vụ cái ví có 3 lỗ hổng:**
- Chọn **"Chúc may mắn"** với Thiên Ân thì vụ ví bị **khóa vĩnh viễn** (cả 2 lựa chọn ở Thiên Bảo cần chưa chọn câu này). Một câu lịch sự
  lại âm thầm phạt người chơi.
- **Tân la "ĐÚNG RỒI!!"** từ đâu không biết: Tân không bấm được, trước đó không có gợi ý nào cho thấy Tân đã chứng kiến.
- **Hình xăm "trông quen quen"** của Thiên Bảo không dẫn tới đâu (luật nối với Gia Huy đã bỏ ở DL-528). Vậy mà nếu đã vạch mặt Gia Huy
  thì Huy vẫn bị dẫn đi cùng Bảo, người chơi không hiểu vì sao.

> 💬 Nhận xét:

**3.4 Câu chuyện Anh Dũng bị khóa sau một chuỗi rất dài mà không ai nói cho người chơi biết:** phải đang ngồi trong toa kín chỗ khi chị
Xuân tới → nhường ghế → soi bức tranh → hỏi "Mặt trời?" → soi huy hiệu của Dũng. Làm ngơ chị Xuân (−1) là mất luôn cả nhánh gia đình.
Lỗi nhỏ: suy nghĩ gọi "một chú lớn tuổi" nhưng thoại gọi "Anh Dũng".

> 💬 Nhận xét:

### Vừa

**3.5 Toa 2 quá đông, toa 3–4 trống.** 5 nhân vật trong khoảng x 42–52: dễ bấm nhầm, chồng hình. Người chơi không có lý do đi tới toa 3–4.

> 💬 Nhận xét:

**3.6 Không đủ lượt Investigate.** Manh mối bắt buộc (bức tranh, huy hiệu, ví, + băng gạc nếu muốn) đã chiếm 4/5 lượt mỗi ngày. Chị Xuân và
Anh Dũng mỗi người còn 2 điểm soi không phải manh mối (nhẫn, túi, đồng hồ). Soi nhầm 1–2 lần là kẹt.

> 💬 Nhận xét:

**3.7 Chủ đề lặp ngày 2.** Bẫy hình xăm của Gia Huy cũng là "nhìn bề ngoài mà đánh giá", trong khi phần lớn ngày 3 nói về gia đình.

> 💬 Nhận xét:

**3.8 Cậu bé chơi game và cậu bé đá bóng** chỉ để vui, không nối vào đâu.

> 💬 Nhận xét:

### Nhẹ

**3.9** Ngày 3 không có Hệ thống mở đầu (ngày 2 đã có).

**3.10** Không nhắc lại gì từ ngày 2 (Khang, Hoa Mai, Nguyên, Anh Hưng).

> 💬 Nhận xét:

---

## 4. Flow ngày 3 đề xuất (PROPOSED)

Ý chính: ngày 3 là **ngày cuối**, chủ đề **"kết nối / gia đình"**, khép các mạch đang mở và có một màn kết.

| Nhịp | Nội dung | Mục đích |
|---|---|---|
| **Ga 0** | Hệ thống mở đầu theo kết quả ngày 2 (điểm thi) + "Hôm nay là ngày cuối" | Đồng bộ với ngày 2, tạo cảm giác sắp kết thúc |
| **Ga 1** | Gia Huy (giữ nguyên) | Màn "vạch mặt" quen thuộc mở đầu ngày |
| Khoảng trống | Vụ ví ở toa 2: **sửa khóa "Chúc may mắn"**, **gieo trước cho Tân** (VD Tân bấm được, ấp úng "nãy tôi có thấy…") | Vụ ví hợp lý, không khóa oan |
| **Lượt 2** | Chị Xuân + bé Bi (giữ nguyên); thêm gợi ý khi Bi kể về ba, VD "Ba em đang ở toa sau đó!" | Người chơi biết nên đi tìm Dũng |
| Giữa ngày | **Dời Anh Dũng sang toa 3**, cậu bé chơi game sang toa 4 | Rải nhân vật, có lý do đi hết tàu |
| **Gần ga cuối** | **Sự kiện cuốn sổ của Ánh Dương** (đã có trong kế hoạch DL-517, chưa làm): cô làm rơi sổ, người chơi nhặt; nếu đã nói chuyện với Chú Trần ở ngày 2 thì nhận ra cái tên | Khép mạch Trần – Ánh Dương, mở ngày 4 |
| **Ga cuối** | **Màn kết hành trình:** Hệ thống tổng kết 3 ngày; nếu đã thắng cậu bé chơi game thì gặp chị của cậu ở ga | Ngày cuối có cao trào và cái kết riêng |

> 💬 Nhận xét:

---

## 5. Cần user quyết (theo thứ tự nên làm)

1. **Cuốn sổ của Ánh Dương / ngày 4:** làm sự kiện này không? Nội dung ra sao? (Chỗ hổng lớn nhất.)
   > 💬 Trả lời:
2. **Kết thúc ngày 3 / kết thúc game:** muốn kết quả gì? (VD tổng kết 3 ngày, gặp chị của cậu bé, kết quả theo tổng Merit…)
   > 💬 Trả lời:
3. **Vụ ví:** bỏ khóa "Chúc may mắn" + gieo trước cho Tân? Hình xăm của Bảo: nối với Gia Huy hay bỏ?
   > 💬 Trả lời:
4. **Anh Dũng:** dời sang toa 3 + gợi ý từ bé Bi?
   > 💬 Trả lời:
5. **Hệ thống mở đầu ngày 3:** user viết câu hay Claude đề xuất?
   > 💬 Trả lời:
6. **Investigate:** bớt điểm soi không phải manh mối ở Xuân / Dũng, hay tăng lượt soi ngày 3?
   > 💬 Trả lời:
