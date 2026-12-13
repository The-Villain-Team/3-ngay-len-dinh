# NPC_SHY_GIRL: bạn nữ nhút nhát cạnh bạn gái Khánh, T4-11, 6 khung (DL-606)

- **Trạng thái:** làm 2026-12-13; user duyệt bảng thiết kế và các khung ngồi; user đã xem trong Play Mode, cả cảnh cầu hôn. Chỉ ngày 1.
- **Thiết kế:** phiếu `fe-experiment\work\char_shy_girl\INPUT.md`; bảng `NPC_SHY_GIRL_Sheet.png` (= `GPT_01.png`, prompt `PROMPT_01.md`; mẫu thân `NPC_FEVER_GIRL_Sheet.png`).
  Nữ sinh ~19, bob ngắn ngang cằm mái bằng nâu đen `#3A2E2C`, hoodie tím oải hương `#B9A7DA` rộng trùm nửa bàn tay, váy xếp ly navy `#3D4670`, tất trắng, giày búp bê nâu `#8A5A44`.
- **Khung (ảnh gốc ChatGPT, `fe-experiment\work\char_shy_girl_sit\`):** `_Base` (`GPT_01.png`, prompt `PROMPT_01_Base.txt`, mẫu ngồi `NPC_FEVER_GIRL_Sit_Rest.png`),
  `_Reach` (`GPT_02`), `_Retract` (`GPT_03`), `_Fluster` (`GPT_04`), `_Surprised` (`GPT_05`), `_Happy` (`GPT06`); prompt `PROMPT_02`–`06_*.txt` (sửa từ Base).
- **Hậu kỳ (Claude, script trong scratchpad):** Base: mắt dời 37 px về giữa mặt (user: liếc hơi lố); má hồng giữ lại vì ChatGPT vẽ má hồng ở mọi khung (user chọn giữ).
  Mọi khung: ChatGPT trả alpha không có điểm nào đục 100% + quầng sáng → alpha = (a − 170)/78, bỏ đốm rời. Các khung đã trùng sàn (≤ 1 px), cắt chung 702 × 1259. Màu tóc và da của 6 khung đưa về chung tóc (75, 57, 55), da (249, 201, 174) (user: tóc Base khác màu); ảnh ArtSource giữ bản gốc ChatGPT.
- **PNG game:** `NPC_SHY_GIRL_Sit_*.png`, **PPU 570** (giữa khớp mặt FeverGirl 596 và khớp chiều cao 544; cao 2.21 u, bạn gái Khánh 2.41 u), pivot Custom (0.3789, 0.0048) = giữa hai giày, đế.
- **Unity:** `BaoEvent_Test` → `Train/Carriage_T4/ShyGirl` (x 34.9 = Seat_11, bản sao `FeverGirl`): `DialogueProp` `D0_SHY_GIRL`, `DayProp` ngày 1 che `Seat_11/Passenger`, collider 0.95 × 2.2 (0, 1.1);
  vòng Base, Base, Reach, Retract, Fluster, Fluster, Base; giữ 0.8–1.5 s. `ProposalOnlooker` trên Body: Khánh đang đi tới → giữ Base; từ lúc cầu hôn trở đi → lặp Surprised, Happy (bất ngờ / vỗ tay), giữ 0.6–1.0 s.
