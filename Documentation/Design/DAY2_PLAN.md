# Ngày 2: kế hoạch chỉnh sửa

> Cập nhật: 2026-12-13 · Nhánh `design/day2-flow-review` · **Đã làm §3.1, §3.3, §3.4, §3.5 (DL-601); §3.2 Cô Hạnh để sau** (user cần duyệt kỹ). Bản đánh giá ban đầu: `DAY2_FLOW_REVIEW.md`.
> Quyết định của user ghi **CONFIRMED**; lời thoại / con số Claude viết ghi **PROPOSED** (user duyệt sau).
> Quyết định: DECISION_LOG DL-601; câu hỏi còn mở: OPEN_QUESTIONS ST-31.

## 1. Vì sao chỉnh

Tàu 4 toa: toa 1 (người chơi ngồi T1-04, các lượt xin ghế), toa 2 (Khang + Hoa Mai, x ≈ 52), toa 3 (Ánh Dương x ≈ 89,
Anh Hưng x ≈ 105), toa 4 (Chú Trần x ≈ 134). Xin ghế theo chuỗi: Cô Hạnh (ga 1) → Nguyên → Chú Bảy → Cô Lan, mỗi lượt cách
20 s, chỉ khi người chơi đang ngồi trong toa đã kín chỗ. Ngày có 9 ga (Thảo Điền → Bến xe Suối Tiên).

1. Nguyên (từ thiện giả theo DL-510) chưa có phần lừa / vạch mặt; nhường ghế còn được +1.
2. Vạch mặt Khang quá dễ (soi thẻ + mã LC từ ngày 1 là đủ +2), không có phần "nói đúng lời".
3. Không có mở đầu ngày 2 nối với kết quả ngày 1.
4. Từ chối Cô Hạnh chỉ bị −1, không thấy hậu quả.
5. Mini game của Anh Hưng không có phần thưởng có ích (chỉ đồng hồ + thành tựu).

User: **không thêm câu chuyện mới**, **không cần "mồi" âm thanh** kéo người chơi sang toa khác (CONFIRMED).

## 2. Flow ngày 2 sau khi chỉnh

Vị trí NPC giữ nguyên. Thứ tự xin ghế: Hạnh → Nguyên → Lan (Chú Bảy đã bỏ, DL-603).

| Nhịp | Chuyện gì xảy ra |
|---|---|
| Ga 0 | **Hệ thống mở đầu** theo Merit ngày 1 (§3.1) |
| Ga 1 | **Cô Hạnh** xin ghế. Từ chối → ga sau túi cơm đổ, mini game dọn dẹp (§3.2) |
| Lượt 2 | **Nguyên** xin ghế, than nghèo; 2 câu vạch mặt (§3.3) |
| Lượt 3 | **Cô Lan** (giữ nguyên) → khách mới lấp ghế trống (đã có, DL-569) |
| Bất cứ lúc nào | **Khang / Hoa Mai** ở toa 2: đấu khẩu 3 lượt (§3.5) |
| Bất cứ lúc nào | **Anh Hưng** ở toa 3: thắng mini game được +1 ga (§3.4) |
| Bất cứ lúc nào | **Chú Trần** ở toa 4, **Ánh Dương** ở toa 3 (giữ nguyên) |
| Ga cuối | Tổng kết Merit → Ngày 3 |

## 3. Kế hoạch từng phần

### 3.1 Hệ thống mở đầu ngày 2 — CONFIRMED (câu của user)

Dùng lại cửa sổ "Hệ thống Tích Đức" (DL-530, `OpeningSystemFlow`), chỉ ở **ngày 2**, chọn câu theo **Merit của ngày 1**:

| Merit ngày 1 | Câu |
|---|---|
| ≥ 7 | "Chúc mừng ký chủ đã tìm được người yêu nhé. Hãy tiếp tục giữ phong độ nào." |
| 1 – 6 | "Chia buồn vì cô gái tối qua nhé ký chủ... Mà chúc ký chủ suôn sẻ hơn vào hôm nay." |
| ≤ 0 | "Cảnh báo! Cảnh báo! Điểm công đức hôm qua đang âm." → "Đây là hệ thống tích đức không phải hệ thống phản diện, đề nghị ký chủ cố gắng hơn." |

PROPOSED: 7 thuộc mức trên, 0 thuộc mức dưới (user viết "> 7" và "< 0"); sửa lỗi gõ "kỳ chú" → "ký chủ". Ngày 3: chưa có câu.

### 3.2 Cô Hạnh: đổ đồ + mini game — **ĐÃ LÀM (DL-609)**, thay bản DL-608

> DL-609 (user 2026-12-13): từ chối → cô đi sang chỗ trống ngoài màn hình và đứng đó; khoảng 3 s sau có tiếng đổ đồ, nhân vật chính nghĩ
> "Bên kia có tiếng động gì vậy nhỉ?" / "Thôi kệ, khi nào rảnh mình qua xem thử". Không chờ sang ga sau (tránh đè lượt Nguyên). Bấm vào cô:
> "Để cháu giúp cô" → **game hứng đồ rớt** (20 s, hứng ≥ 11/14 đồ của cô, rác / dép / chuột (chuột phóng ngang bất ngờ) thì không được hứng, 3 tim, tàu giật liên tục không báo trước), mỗi lần tốn 1 ga, thắng +1.
> Cô trong camera → thấy luôn (câu nghĩ khác); ngoài camera trong 24 u → nghe tiếng từ phía cô; xa hơn → không có gì, vẫn có thể bắt gặp cô.
> Nội dung gốc bên dưới (bản 3 pha cũ) giữ để đối chiếu, không còn dùng.

- Từ chối nhường ghế (−1 như cũ) → cô ra đứng; **tới ga sau** tàu phanh, túi cơm đổ ra sàn.
- Bấm vào cô: **"Để cháu dọn giúp cô"** → mini game. **Mỗi lần chơi tốn 1 ga** (kể cả lần đầu, như Quỳnh Anh). Thua: chơi
  lại bằng cách bấm vào cô ("Để cháu dọn lại"), lại tốn 1 ga.
- Luật (30 s, chỉ chuột):
  - 3 hộp cơm lăn theo độ nghiêng của tàu (phanh / tăng tốc đổi hướng); tàu giật lúc đang kéo → hộp tuột.
  - Canh loang rộng dần; giữ chuột và chà để lau.
  - Giây 15 tàu mở cửa, 2 khách đi ngang giẫm vào vết bẩn → thêm dấu chân.
  - Thắng: 3 hộp trong túi **và** sàn sạch ≥ 95 %.
- Thắng: **+1** (một lần), cô cảm ơn và kể trong túi là cơm nhà.
- Nguyên chỉ đến sau khi chuyện đổ túi đã xong (dọn hoặc bỏ qua).

### 3.3 Nguyên: than nghèo, 2 câu vạch mặt — CONFIRMED

- Lúc xin ghế Nguyên than nghèo (PROPOSED): "Anh cũng nghèo lắm em, đi bộ từ sáng xin cho mấy đứa nhỏ vùng cao có cái áo ấm. Em
  cho anh ngồi nhờ chút nha."
- Investigate (2 điểm, đều là manh mối):
  - **Đồng hồ**: đồng hồ hiệu, đắt tiền.
  - **Nhãn hộp**: dán đè lên nhãn khác, bên dưới ghi "Quỹ xây trường…", không có dấu đỏ.
- Mỗi manh mối mở **một lựa chọn riêng** trong khung xin ghế:
  - **"Nghèo mà đeo đồng hồ xịn..."** — nếu đã sửa đồng hồ cho Anh Hưng (`D2_HUNG_CLOCK_FIXED`) thì nói thêm "Loại này cả
    trăm triệu đó anh."
  - **"Nhãn hộp bị dán đè..."** — "Quỹ áo ấm mà nhãn dán đè lên tên quỹ xây trường là sao anh?"
- Mới nói **1 trong 2**: Nguyên chống chế ("Đồng hồ người ta cho" / "Quỹ mới đổi tên thôi") + "Chừng đó chưa đủ bằng chứng nói
  lên gì đâu nhé." → quay lại khung xin ghế; lựa chọn đã nói biến mất.
- Nói **đủ 2**: Nguyên cứng họng, xuống ở ga sau.
- Merit: vạch mặt **+2**; nhường ghế **−1** (Nguyên ngồi xuống mời cả dãy ghế bỏ tiền, nhân vật chính có một suy nghĩ);
  từ chối **0**. Không có hậu quả liên quan Cô Lan.

### 3.4 Anh Hưng: thưởng +1 ga — CONFIRMED (ý), PROPOSED (cách làm theo Metro số 1 thật)

Tuyến thật: Bến Thành, Nhà hát TP, Ba Son, Văn Thánh, Tân Cảng, Thảo Điền … Bến xe Suối Tiên (ga cuối tuyến, không thêm ga sau).
- **Ngày 2** (thưởng có giữa ngày): lần tàu sắp sang ga mới kế tiếp → "Tàu dừng chờ tín hiệu", đứng yên thêm 1 lượt, hiện "+1 ga".
- **Ngày 3**: ngày có 10 ga, người chơi lên tàu từ **Tân Cảng**.
- Giữ đồng hồ + thành tựu như cũ.

### 3.5 Khang: đấu khẩu 3 lượt — CONFIRMED

Lựa chọn **"Có gì đó sai sai..."** xuất hiện sau đoạn nói chuyện về trà sữa. Chọn sai ở bất kỳ lượt nào: Khang gạt đi, Hoa
Mai phải nộp phạt, không nói chuyện với Khang được nữa trong ngày. Hoa Mai xen vào giữa các lượt.

| Lượt | Khang nói | Đúng | Sai |
|---|---|---|---|
| 1 | "Luật là không được đem đồ ăn lên tàu." | "Nội quy chỉ cấm ăn uống thôi mà..." | "Trà sữa là đồ uống mà..." → "Cậu đang cãi cùn đấy à? Tôi không nói với cậu nữa." · "Anh tha cho cô ấy đi..." → "Luật là luật." |
| 2 | "Nộp 500 nghìn tiền mặt là xong." | "Phạt thì phải có biên lai chứ..." | "Phạt vậy nhiều tiền quá..." → "Nhiều hay ít là chuyện của tôi, cậu đừng cãi cùn nữa." · "Để em trả giúp cô ấy..." → Khang cầm tiền rồi đi |
| 3 | "Cậu là ai mà hỏi lắm thế? Tôi là nhân viên!" | "Mã nhân viên ở đây là LC mà..." (cần `D2_KHANG_BADGE_FOUND` **và** `D1_CHUONG_LC_KNOWLEDGE`) | "Dạ, em xin lỗi anh..." |

- Qua 3 lượt: Khang bỏ chạy, **+2**.
- Qua 2 lượt nhưng không có câu "Mã nhân viên...": Khang tha cho Hoa Mai, vẫn ở trên tàu, **+1**.
- Câu "Chắc mình nên hỏi thử ai đó xem" giữ nguyên.
- Lựa chọn vạch mặt cũ (đi thẳng từ menu) được thay bằng chuỗi này.

## 4. Các bước thực hiện

Thứ tự: Khang → Nguyên → Cô Hạnh → Anh Hưng → Hệ thống mở đầu. Mỗi bước: test riêng; cuối cùng chạy toàn bộ EditMode + PlayMode.

| Bước | Việc chính | File dự kiến |
|---|---|---|
| 1. Khang | Chuỗi 3 lượt, cờ thua / thắng một phần, Hoa Mai nộp phạt | `D2_KHANG.json`, `D2_MILK_TEA_GIRL.json`, `KhangScamFlow`, `StoryFlags`, `MeritConfig.asset` (+1 mới), `Day2StoryTests` |
| 2. Nguyên | Thoại than nghèo, 2 lựa chọn, Investigate 2 điểm, rời tàu | `D2_NGUYEN_*.json`, `Investigate/NGUYEN.json` (mới), `Day2SeatRequestFlow`, `StoryFlags`, `MeritConfig.asset` (−1, +2), scene `_spotFiles` |
| 3. Cô Hạnh | Đổ túi ở ga sau, mini game dọn dẹp (mới), tốn ga, +1 | flow + view mới theo mẫu `PhotoMinigameFlow`, `D2_CO_HANH*.json`, `MeritConfig.asset`, test mới |
| 4. Anh Hưng | "+1 ga" ngày 2 (dừng chờ tín hiệu), ngày 3 bắt đầu từ Tân Cảng | `TrainJourney`, `StorySystemsHost`, `DayEndFlow` / `LateBoardingFlow` (kiểm tra chỉ số ga), test |
| 5. Mở đầu | Câu Hệ thống theo Merit ngày 1 | `OpeningSystemFlow`, `DayCarryOver`, test |

Việc trong Unity Editor (qua Unity MCP hoặc user): `MeritConfig.asset`, `BaoEvent_Test.unity` (điểm Investigate Nguyên, view mini
game), chạy Test Runner, kiểm tra Play Mode.

## 5. Rủi ro / cần kiểm tra khi làm

1. **Ngân sách Investigate 5 điểm/ngày** (tính theo từng điểm soi xong, `InvestigateBudget`). Manh mối bắt buộc: Khang 1 +
   Nguyên 2 = 3; Hạnh "túi" 1 nữa = 4. Điểm không phải manh mối (bụng Khang, khẩu trang / áo của Hạnh) có thể làm hết lượt.
   Đề xuất: Nguyên chỉ có 2 điểm (đều là manh mối).
2. **Ghế trống ngày 2**: sau khi nhường ghế, người chơi phải ngồi được ở một toa kín chỗ để lượt sau đến (`SeatSetup_Day2`).
3. **Ngày 3 có 10 ga**: kiểm tra mọi chỗ dùng chỉ số ga cố định (ga xin ghế, khách lên muộn, Day End, dev panel).
4. **Nhịp ga**: mini game dọn dẹp, mini game Anh Hưng (mỗi lần 1 ga) đều tốn ga; người tiêu nhiều sẽ bỏ lỡ nhánh khác (chấp nhận, giống ngày 1).

## 6. Còn mở

- Độ khó mini game dọn dẹp (3 hộp, 95 %, cửa mở giây 15, 30 s) — PROPOSED, chỉnh sau khi chơi thử.
- Suy nghĩ ở Ánh Dương sau khi nói chuyện với Chú Trần — chưa quyết, chưa làm.
- Câu mở đầu cho ngày 3 — chưa có.
- Toàn bộ lời thoại Claude viết — user duyệt sau.
