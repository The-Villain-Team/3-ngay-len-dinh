# Đánh giá flow Ngày 2 và đề xuất

> Ngày viết: 2026-12-13 · Nhánh `design/day2-flow-review` · Chỉ là **đánh giá + đề xuất**, chưa đổi code/scene.
> Mọi gợi ý dưới đây là **PROPOSED** cho tới khi user quyết. Nguồn: `Data/Dialogue/D2_*.json`, `Data/Investigate/*.json`,
> `Day2SeatRequestFlow.cs`, `DayRoster.cs`, `MeritConfig.asset`, `SeatSetup_Day2.asset`, `BaoEvent_Test.unity`, DECISION_LOG
> DL-510, DL-517, DL-518, DL-526, DL-569, DL-574, DL-580.

## 1. Flow ngày 2 hiện tại (theo code)

Tàu 4 toa (toa 1 ≈ x 0–37, toa 2 ≈ 40–77, toa 3 ≈ 80–117, toa 4 ≈ 120–157). Người chơi bắt đầu **ngồi ở toa 1 (T1-04)**.

| Lúc | Chuyện gì xảy ra | Ở đâu |
|---|---|---|
| Mở ngày | Màn "Ngày 2" → vào thẳng gameplay (không có lời dẫn / mục tiêu) | toa 1 |
| Ga 1 | **Cô Hạnh** xin ghế (Được +2 / Không −1 / "Túi đồ?" sau Investigate túi) | ghế người chơi |
| Sau Hạnh + 20 s | **Nguyên** xin ghế (Được **+1** / Không 0 / "Quyên góp gì?") | ghế người chơi (chỉ khi đang ngồi, toa đầy) |
| Sau Nguyên + 20 s | **Chú Bảy** không ngồi; "Để con xách giúp" +2, −1 ga | như trên |
| Sau Bảy + 20 s | **Cô Lan** xin ghế (Được +2 / Không −1 / "Trái cây?") → sau đó khách mới lấp ghế trống (DL-569) | như trên |
| Bất cứ lúc nào | **Khang + Hoa Mai** cãi nhau khi đi ngang; vạch mặt cần `D2_KHANG_BADGE_FOUND` **và** `D1_CHUONG_LC_KNOWLEDGE` (+2) | toa 2 (x 52–54) |
| Bất cứ lúc nào | **Ánh Dương** (chỉ thoại thường) | toa 3 (x 88.6) |
| Bất cứ lúc nào | **Anh Hưng** — mini game chỉnh kim đồng hồ 40 s → đồng hồ + thành tựu, **không Merit** | toa 3 (x 104.9) |
| Bất cứ lúc nào | **Chú Trần** — cuốn sổ tên "Ánh Dương", đặt cờ mở ngày 4 bí mật | toa 4 (x 133.6) |
| Ga cuối | Tổng kết Merit → Ngày 3 | |

Merit tối đa hiện tại: Hạnh 2 + Nguyên 1 + Bảy 2 + Lan 2 + Khang 2 = **9** (ngưỡng 7).

## 2. Ngày 1 làm tốt điều gì (dùng làm thước đo)

1. **Có mở đầu dẫn dắt** (hệ thống Tích Đức, mục tiêu, mở khóa Investigate qua Báo).
2. **Mỗi người xin ghế một "kiểu" khác nhau**: Báo nói dối (vạch mặt bằng Investigate), Quân là drama có người thứ ba (Nhi),
   anh công nhân là người thật sự cần. Người chơi không lặp lại cùng một quyết định.
3. **Các NPC nối với nhau**: Quân ↔ Nhi, Khánh ↔ bạn gái, Chương cho manh mối LC dùng cho ngày 2.
4. **Investigate luôn có việc để làm** và manh mối đổi được lựa chọn.
5. **Nhịp**: sự kiện bắt buộc xen với khoảng trống tự do để đi xem các toa khác.

## 3. Nhận xét ngày 2 (xếp theo mức quan trọng)

### Nặng — làm hỏng ý nghĩa hoặc trải nghiệm

1. **Nguyên (từ thiện giả) chưa được làm phần "giả".** DL-510 ghi rõ: đồng hồ đắt tiền, nhãn hộp dán cẩu thả, Investigate cả hai
   thì mở lựa chọn vạch mặt. Hiện tại không có Investigate, không có lựa chọn vạch mặt, và **nhường ghế cho kẻ lừa lại được +1 Merit**.
   Đây là chỗ lệch lớn nhất so với thiết kế gốc.
2. **Khang gợi ý một hướng không tồn tại.** Suy nghĩ sau cảnh cãi nhau: "Chắc mình nên hỏi thử ai đó xem" — nhưng ngày 2 **không
   có ai** để hỏi (Chương không lên tàu ngày 2). Người chơi bỏ qua Chương ở ngày 1 sẽ **không bao giờ** giải được vụ Khang, và
   không được báo vì sao.
3. **4 lượt xin ghế liên tiếp, cùng một khung "Được / Không / hỏi thêm".** Ngày 1 có 3 lượt với 3 kiểu khác nhau; ngày 2 có 4 lượt
   mà chỉ Chú Bảy khác khung. Nguyên và Cô Lan gần như giống nhau về cách chơi → dễ chán, nhất là khi cả 4 đều diễn ra ở toa 1.
4. **Không có mở đầu ngày 2.** Sau màn "Ngày 2" người chơi không biết hôm nay có gì đáng chú ý, không có nhắc lại kết quả hôm qua,
   cũng không có "chủ đề" của ngày.

### Vừa — thiếu chiều sâu

5. **Chủ đề ngày 2 rất rõ nhưng chưa được khai thác:** "nhìn bề ngoài không phải là hiểu" (DL-510, Cô Hạnh).
   Hạnh *trông đáng ngờ nhưng tốt*, Nguyên *trông tử tế nhưng lừa*, Khang *trông như nhân viên nhưng giả*, Chú Bảy *trông lấm lem
   nhưng tử tế*, Cô Lan *đúng như vẻ ngoài*. Đây là xương sống tốt, nhưng game không cho người chơi cảm nhận được sự đối lập đó
   (VD: từ chối Hạnh thì không bao giờ biết túi là cơm nhà).
6. **Investigate gần như không có việc:** chỉ Khang và Cô Hạnh có điểm Investigate (ngân sách 5 lần/ngày). Nguyên, Chú Bảy (tay
   băng), Chú Trần (cuốn sổ), Anh Hưng (đồng hồ) đều có chi tiết nhìn được nhưng chưa có điểm.
7. **Toa 3–4 không có lý do để đi tới.** Anh Hưng và Chú Trần là nội dung hay nhưng hoàn toàn tùy chọn, không có gì kéo người
   chơi đi xa khỏi toa 1–2. Ngày 1 có Quân/Nhi, Khánh, chụp ảnh rải khắp tàu.
8. **Anh Hưng không nối với ai.** Thưởng đồng hồ + thành tựu, không Merit, không ảnh hưởng gì khác trong ngày.
9. **Hoa Mai không có kết.** Nếu không vạch mặt Khang, cô khóc suốt ngày và chuyện dừng ở "Biết điều vậy là tốt." — việc làm
   ngơ không để lại dấu vết nào.

### Nhẹ

10. Chú Bảy: "Để con xách giúp" chỉ là hiệu ứng (−1 ga), không thấy cảnh xách xuống.
11. Cô Lan: là lượt cuối nhưng nhạt nhất, không có lý do tồn tại trong chủ đề ngày.
12. Không có gợi nhắc gì từ ngày 1 (Báo, Quân/Nhi, Khánh…) — cảm giác ngày 2 là một trò chơi khác.

## 4. Flow ngày 2 đề xuất (PROPOSED)

Ý tưởng chính: **giữ hệ thống hiện có** (chuỗi nhờ ghế, khoảng 20 s, khách mới lấp ghế, tổng kết), chỉ **sửa nội dung và nối các
NPC** theo chủ đề "bề ngoài ≠ bên trong". Không cần hệ thống mới.

| Nhịp | Nội dung | Mục đích |
|---|---|---|
| **Mở ngày** (ga 0) | Cửa sổ Hệ thống ngắn: nhắc Merit hôm qua + câu chủ đề (VD "Đừng nhìn mặt mà bắt hình dong") | cho người chơi "kính lúp" của ngày |
| **Ga 1 – Cô Hạnh** | Giữ nguyên. Thêm: nếu **từ chối**, lúc cô xuống tàu hiện một suy nghĩ thấy hộp cơm trong túi | bài học "trông đáng ngờ nhưng tốt" luôn đến được người chơi |
| Khoảng trống 1 | Người chơi vừa nhường ghế → đứng → tự nhiên đi sang toa 2 → **cảnh Khang / Hoa Mai** | đưa người chơi rời toa 1 sớm |
| **Nguyên** | Làm đúng DL-510: Investigate **đồng hồ đắt tiền** + **nhãn hộp dán lệch** → lựa chọn vạch mặt. Nhường ghế cho Nguyên **0 hoặc −1** thay vì +1 | đối xứng với Hạnh: "trông tử tế nhưng lừa" |
| **Chú Bảy** | Giữ nguyên (đã khác khung). Có thể thêm 1 câu thoại cảm ơn ở cửa khi xuống | nghỉ nhịp, việc tốt không cần ghế |
| **Cô Lan** | Giữ nhưng đổi vai: lượt "kiểm tra" sau khi bị lừa — một suy nghĩ ngắn "Cô này… chắc không lừa đâu nhỉ?" rồi để người chơi tự chọn | chủ đề: đừng vì một kẻ lừa mà nghi hết mọi người |
| Tự do toa 3–4 | **Mồi kéo đi**: tiếng cúc cu của đồng hồ Anh Hưng nghe được từ toa 2, hoặc Hoa Mai/một khách nhắc "ông thợ đồng hồ toa sau" | người chơi có lý do khám phá |
| Anh Hưng | Nối với Nguyên: sau mini game, Anh Hưng nhận ra đồng hồ của Nguyên là hàng đắt tiền (một manh mối thay thế cho Investigate) | mini game có giá trị trong câu chuyện |
| Chú Trần | Giữ nguyên. Sau khi nói chuyện, bấm Ánh Dương có một suy nghĩ để ý cái tên (không gặp nhau, chỉ gieo nghi vấn cho ngày 4) | nối 2 NPC đang cùng có mặt |
| Ga cuối | Khách mới lấp ghế (đã có), tổng kết Merit. Nếu Khang **chưa** bị vạch mặt: một suy nghĩ "Cô gái trà sữa chắc đã nộp phạt rồi…" | làm ngơ cũng có hậu quả (không trừ Merit) |

### Vụ Khang khi người chơi không gặp Chương ở ngày 1 — 3 cách

| Cách | Mô tả | Ghi chú |
|---|---|---|
| **A (khuyên dùng)** | Bảng **nội quy metro** (đã có ở mọi toa) thêm dòng "Nhân viên luôn đeo thẻ mã **LC-…**". Đọc bảng = có kiến thức LC | rẻ nhất, dùng hệ thống sẵn có; đổi điều kiện cờ |
| B | Chương xuất hiện ngắn ở toa 2 ngày 2 | thêm NPC, cần vị trí + thoại |
| C | Giữ là phần thưởng riêng cho ai gặp Chương, nhưng sửa suy nghĩ "hỏi thử ai đó" để không hứa hẹn sai | ít việc nhất, nhưng nhiều người chơi kẹt |

## 5. Cần user quyết (theo thứ tự nên làm)

1. **Nguyên**: làm phần vạch mặt theo DL-510? Merit cho nhường ghế / vạch mặt bao nhiêu? (đề xuất: nhường 0, vạch mặt +2)
2. **Khang**: chọn A / B / C ở trên (đề xuất A).
3. **Mở đầu ngày 2**: có cửa sổ Hệ thống ngắn không? Câu chủ đề do user viết hay Claude đề xuất?
4. **Nối NPC**: Anh Hưng ↔ Nguyên (đồng hồ), Chú Trần → suy nghĩ ở Ánh Dương — có làm không?
5. **Hậu quả nhẹ**: suy nghĩ khi từ chối Hạnh, khi bỏ mặc Hoa Mai — có làm không?
6. **Investigate thêm**: Nguyên (đồng hồ, nhãn hộp), Chú Bảy (tay băng), Chú Trần (cuốn sổ) — chọn cái nào?
7. **Cô Lan**: giữ 4 lượt xin ghế hay rút còn 3 (Lan thành khách lên muộn)?

Đề xuất thứ tự làm: (1) + (2) trước — sửa 2 lỗ hổng logic; rồi (3) + (5) — nhẹ, tăng cảm giác "một ngày"; cuối cùng (4) + (6) + (7).
