# InvestigateSpots: nhật ký, kiểm kê điểm điều tra và số tính toán

> File phụ của `fe-world-art/SKILL.md`. **KHÔNG phải quy tắc.** Khi vẽ chỉ dùng làm nguồn kiểm kê (`INVESTIGATE_STYLE.md` §2.2 bước 0); **phải đọc lại `Data/Investigate/*.json`** vì dữ liệu có thể đã đổi.
>
> **Mục đích:** lưu bằng chứng dùng để xây skill InvestigateSpots (danh sách điểm đọc từ JSON, số tính phóng to, lệch greybox), để quy tắc chung không bị nhiễm dữ liệu của một NPC (bẫy BI11).
>
> **Độ tin cậy:** §1 lấy từ bản nháp `INVESTIGATE_SKILL_DRAFT.md` (đã đọc 11 bộ JSON). Cột "Gợi ý hình" lấy từ câu `thought`/`info`, **không bịa thêm**. Mọi chữ `[PLACEHOLDER]` là chưa chốt. §2 là **số suy ra bằng tính toán** (INFERRED: tính ra, không đo), không đo từ ảnh REF; chưa đo cửa sổ Focus View thật.
>
> **Cách dùng:** mở khi bắt đầu kiểm kê một NPC, hoặc khi hiệu chỉnh quy tắc, hoặc khi thêm kết quả thử mới (§5). Không chép số ở đây vào quy tắc chung.

## 1. Kiểm kê 25 điểm điều tra (11 NPC)

`region` = (x, y, rộng, cao) trong unit, tính từ **chân NPC** (`x` từ trục giữa, âm = trái, `y` hướng lên). Cột "Đỉnh vùng" = y + cao (tính thêm để so với chiều cao NPC).

### Ngày 1 (Prototype 1): 7 bộ, 19 điểm, 5 manh mối

| NPC | Điểm (ID) | Manh mối? | Vùng (x, y, w, h) | Đỉnh vùng | Gợi ý hình (từ JSON) |
|---|---|---|---|---|---|
| Báo (`BAO.json`) | `BAO_OUTFIT` | Không | −0.40, 1.20, 0.65, 1.30 | 2.50 | Quần áo "khá đẹp" |
| | `BAO_FACE_TAPE` | Không | −0.15, 2.75, 0.30, 0.30 | **3.05** | Băng keo trên mặt ("vừa bị thương") |
| | `BAO_WATCH` | **Có** | 0.30, 1.30, 0.30, 0.25 | 1.55 | Đồng hồ; info: "300m trong ngày hôm nay."; suy nghĩ: chưa tới 1/10 anh ta kể |
| Chương (`CHUONG.json`) | `CHUONG_UNIFORM` | Không | −0.40, 1.20, 0.65, 1.00 | 2.20 | Đồng phục nhân viên metro, "gọn gàng" |
| | `CHUONG_BADGE` | **Có** | 0.05, 2.00, 0.30, 0.30 | 2.30 | Logo metro, mã `LC-07` (info) |
| Khánh (`KHANH.json`) | `KHANH_BOUQUET` | Không | 0.10, 1.30, 0.60, 0.70 | 2.00 | Bó hồng đỏ to, gói cẩn thận |
| | `KHANH_PHONE` | Không | −0.60, 1.10, 0.30, 0.35 | 1.45 | Điện thoại (cứ xem giờ) |
| | `KHANH_SHIRT` | Không | −0.35, 1.90, 0.50, 0.60 | 2.50 | Áo sơ mi phẳng phiu, vừa ủi |
| Bạn gái Khánh (`KHANH_GIRLFRIEND.json`) | `GF_PHONE` | Không | −0.55, 1.10, 0.30, 0.35 | 1.45 | Điện thoại (khung chat mở rồi tắt) |
| | `GF_FACE` | Không | −0.20, 2.40, 0.40, 0.40 | **2.80** | Ánh mắt buồn |
| | `GF_BAG` | Không | 0.15, 1.00, 0.45, 0.50 | 1.50 | Túi xách có móc khoá hai con gấu nhỏ |
| Cô tóc hồng (`PINK_HAIR_GIRL.json`) | `GIRL_NECKLACE` | Không | −0.22, 1.80, 0.44, 0.28 | 2.08 | Vòng cổ tinh xảo |
| | `GIRL_PINK_WATCH` | Không | −0.64, 0.84, 0.38, 0.32 | 1.16 | Đồng hồ màu hồng |
| | `GIRL_HAIR_CLIP` | **Có** | 0.05, 2.15, 0.40, 0.35 | 2.50 | Kẹp tóc màu hồng, "giống hệt chi tiết trong mấy tấm ảnh" |
| Quân (`QUAN.json`) | `QUAN_STUDENT_ID` | Không | −0.38, 1.72, 0.38, 0.44 | 2.16 | Thẻ sinh viên, ảnh thẻ chụp đã lâu, không giống lắm |
| | `QUAN_PINK_WATCH` | Không | −0.66, 1.18, 0.38, 0.34 | 1.52 | Đồng hồ màu hồng |
| | `QUAN_SHIRT_POCKET` | **Có** | 0.02, 2.16, 0.38, 0.38 | 2.54 | Túi áo có nhiều ảnh của cùng một cô gái chụp trên metro, cô có kẹp tóc hồng (info) |
| Công nhân (`WORKER.json`) | `WORKER_CLOTHES` | Không | −0.40, 1.30, 0.65, 1.10 | 2.40 | Đồ lao động lấm lem bụi xi măng |
| | `WORKER_BANDAGE` | **Có** | −0.25, 0.20, 0.40, 0.45 | 0.65 | Băng gạc "bất thường" |

### Ngày 3 (chỉ là PLACEHOLDER trong JSON): 4 bộ, 6 điểm, tất cả là manh mối

| NPC | Điểm | Vùng (x, y, w, h) | Đỉnh vùng | Gợi ý hình (PLACEHOLDER) |
|---|---|---|---|---|
| Anh Dũng (`ANH_DUNG.json`) | `DUNG_BADGE` | −0.30, 1.50, 0.40, 0.40 | 1.90 | Huy hiệu hình mặt trời trên áo |
| Bé Bi (`BE_BI.json`) | `BI_DRAWING` | −0.30, 0.60, 0.60, 0.60 | 1.20 | Bức tranh gia đình ba người, áo người ba có hình mặt trời |
| Gia Huy (`GIA_HUY.json`) | `HUY_BANDAGE` | −0.55, 1.20, 0.40, 0.40 | 1.60 | Tay trái băng gạc (nhưng than đau tay phải) |
| | `HUY_TATTOO` | 0.15, 1.20, 0.40, 0.40 | 1.60 | Hình xăm ở tay phải |
| Thiên Bảo (`THIEN_BAO.json`) | `BAO_TATTOO` | 0.15, 1.20, 0.40, 0.40 | 1.60 | Hình xăm **giống hệt** của Gia Huy |
| | `BAO_WALLET` | −0.45, 0.80, 0.40, 0.40 | 1.20 | Chiếc ví lòi ra khỏi túi áo khoác |

**Lưu ý:** `BAO_` ở Ngày 3 (Thiên Bảo: `BAO_TATTOO`, `BAO_WALLET`) và Báo ở Ngày 1 (`BAO_OUTFIT`, `BAO_FACE_TAPE`, `BAO_WATCH`) là **hai NPC khác nhau** nhưng tiền tố ID gần giống: dễ nhầm khi đặt tên file `INV_`.

### Ngày 2 (chưa có JSON điều tra)

Theo DL-510, 7 NPC Ngày 2 đã có trong code nhưng **điều tra, đổi ghế, mini game nằm ngoài phạm vi** (ST-16), và bố cục ghế Ngày 2 chưa biết. Chi tiết trong cốt truyện (chưa là điểm điều tra, chỉ để biết trước): Nguyên (đồng hồ đắt tiền, nhãn trên hộp dán xấu); Khang (huy hiệu BL-10 "Bất Lương"); Chú Bảy (quần áo shipper, một tay bị thương); Cô Hạnh (khẩu trang, túi lớn đóng kín); Cô Lan (tóc bạc, túi trái cây); Chú Trần (sổ tay và bút); Anh Hưng (đồng hồ đang sửa). Khi Ngày 2 có JSON thì thêm vào §1; **không vẽ trước**.

### Chi tiết dùng chung giữa các nhân vật (phải vẽ cùng một thiết kế)

| Chi tiết | Xuất hiện ở | Yêu cầu |
|---|---|---|
| **Đồng hồ hồng** | `GIRL_PINK_WATCH` (cô tóc hồng) và `QUAN_PINK_WATCH` (Quân), cùng câu "Một cái đồng hồ màu hồng." | Một thiết kế, dùng lại ở cả hai |
| **Kẹp tóc hồng** | `GIRL_HAIR_CLIP` (kẹp thật trên tóc cô) và các ảnh trong túi áo Quân (`QUAN_SHIRT_POCKET`) | Phải **trùng khớp** để người chơi nhận ra (manh mối) |
| **Hình mặt trời** (Ngày 3) | `DUNG_BADGE` và áo người ba trong `BI_DRAWING` | Cùng một biểu tượng |
| **Hình xăm** (Ngày 3) | `HUY_TATTOO` và `BAO_TATTOO` (Thiên Bảo) | "Giống hệt" |

## 2. Số tính toán (DERIVED, không đo từ ảnh)

### 2.1 Hệ số phóng của chi tiết trong Focus View

Công thức (`INVESTIGATE_STYLE.md` §1.6): `hệ số = (chiều cao cửa sổ px × 0.8) ÷ (chiều cao NPC unit × 370)`.

| Thứ | Giá trị | Ghi chú |
|---|---|---|
| PNG người lớn cao 2.47 unit | 2.47 × 370 ≈ **914 px** | Mốc người lớn (`SKILL.md` §2.2) |
| Cửa sổ Focus View cần cao bao nhiêu để hệ số = 1 | **Công thức này đã được đính chính 2026-12-01** (xem `INVESTIGATE_STYLE.md` §1.6): dùng `NpcView` 1070 × 930 px × 0.85 và bounds sprite FullRect. Với Báo ở 1080p: hệ số ≈ 0.81 | Không bị phóng quá gốc; chi tiết chỉ to hơn trong toa ~1.6 lần |
| Màn 1080p | Cao 1080 px, nên cửa sổ ≤ 1080 px < 1143 px | Hệ số < 1 ở 1080p: không cần @3x/@4x |
| Màn 1440p / 4K | 1440 / 2160 px | Cửa sổ có thể vượt 1143 px nếu chiếm đủ lớn: có thể mềm |
| Ví dụ vùng đồng hồ `BAO_WATCH` (0.30 × 0.25 unit) | ≈ 111 × 93 px ở PNG @2x | Cỡ vùng, không phải cỡ đồng hồ |

**Chưa biết:** chiều cao thật của cửa sổ Focus View (`UiConfig.asset`/`FocusView.prefab` chưa đọc). Kết luận "@2x đủ ở 1080p" chỉ đúng nếu cửa sổ không cao quá màn hình.

### 2.2 Vùng có đỉnh cao hơn mốc người lớn (2.47 unit)

Từ cột "Đỉnh vùng" ở §1:

| Điểm | Đỉnh vùng | Mức vượt mốc 2.47 |
|---|---|---|
| `BAO_FACE_TAPE` | 3.05 | **+0.58** (Báo greybox cao 3.3 unit = người lớn theo Rev B, DL-204) |
| `GF_FACE` | 2.80 | **+0.33** |
| `QUAN_SHIRT_POCKET` | 2.54 | +0.07 |
| `BAO_OUTFIT` | 2.50 | +0.03 |
| `GIRL_HAIR_CLIP` | 2.50 | +0.03 |
| `KHANH_SHIRT` | 2.50 | +0.05 so với Khánh greybox 2.45 |

**Đính chính (đối chiếu `DECISION_LOG` DL-204):** 3.3 unit không phải sai sót của greybox Báo mà là **chiều cao người lớn theo Rev B** (BASELINE FOR TESTING; kèm trần 4.4, dải cửa sổ 2.0–3.8, lưng ghế 1.95, cửa rộng 3). Trong khi greybox Khánh và Ánh Dương cao 2.45 và REF1 cho ~2.47. Hai thang lệch nhau ≈ 0.75× và **chưa được chốt**. Hệ quả: vùng của NPC nào đo theo thang nào thì phải biết; nếu Báo thật vẽ ở ~2.47 unit thì vùng `BAO_FACE_TAPE` (đỉnh 3.05) nằm gần như **trên đầu** nhân vật. Cần chốt tỉ lệ thế giới (`SKILL.md` §10) và chiều cao NPC thật (Q9) trước khi vẽ chi tiết ở những điểm này.

## 3. Lệch giữa dữ liệu và art dự kiến

| Điều | Kết quả | Hệ quả |
|---|---|---|
| Vùng JSON đặt theo khối greybox (Báo 0.8 × 3.3, Khánh 0.8 × 2.45) | Nhân vật thật có tỉ lệ khác | Vùng có thể lệch vật (`INVESTIGATE_STYLE.md` §1.7); lập bảng đối chiếu |
| Greybox dùng sprite con cho chi tiết (ví dụ `Watch (greybox)`, `FaceTape (greybox)`) | Mặc định đề xuất vẽ liền trong PNG nhân vật | Phải tắt greybox con để không nhân đôi ở Focus View (cần duyệt; bẫy BI8) |
| Ánh Dương (nhân vật đầu tiên có art thật) | Không có bộ điều tra (`no interaction`) | Chưa có nhân vật nào để thử chi tiết điều tra bằng art thật |
| Gia Huy: băng gạc tay **trái**, than đau tay **phải**, hình xăm tay **phải** | Cần thấy cả hai tay ở dáng đó mới phát hiện mâu thuẫn | Ràng buộc về dáng/hướng nhìn (IE3) |

## 4. Hiện trạng game (tham khảo, đọc lại khi làm)

Ghi nhận lúc viết bản nháp (BASELINE FOR TESTING): chưa có art InvestigateSpots; greybox là sprite con của NPC (`NPC_BAO/Watch (greybox)` ở (0.45, 1.42) cỡ 0.18 × 0.14; `NPC_BAO/FaceTape (greybox)` ở (0, 2.9) cỡ 0.22 × 0.10), nằm trong vùng điều tra lớn hơn khoảng 1.7 lần; Focus View vẽ ô nửa trong suốt bằng UI; thông tin sau điều tra chỉ là chữ; ngân sách điều tra mỗi ngày dùng chung (DL-503: **5 lượt/ngày**, thay DL-495 = 3; dùng chung). Bảng đầy đủ: `INVESTIGATE_STYLE.md` §2.1.

## 5. Kết quả các lần thử

| Ngày | NPC / chi tiết | Bản | Kết quả | Ghi chú |
|---|---|---|---|---|
| 2026-12 (thử bằng Claude Desktop + ChatGPT) | Báo / `BAO_WATCH` (ảnh cận cảnh Focus View) | M2 | Đúng vibe REF bằng mắt; đồng hồ rõ, không chữ/số trên mặt, không nhấn "manh mối" | 1254×1254, tràn khung (nền là tay áo mờ). Cùng thiết kế đồng hồ với sheet Báo (ảnh 2). Chưa đặt vào Focus View; chưa thử tầng trên người NPC. Prompt: `fe-common/PROMPT_EXAMPLES.md` M2 |

Việc nên làm đầu tiên: chốt Q1 (sprite con hay liền), Q3 (ai sửa `region`), Q9 (chiều cao NPC), và đo cửa sổ Focus View; rồi vẽ thử **Báo** (3 điểm, có `BaoInvestigate_Test`) khi nhân vật Báo có art. Ghi kết quả vào bảng này.

## 6. Nhật ký thay đổi skill

| Ngày | Thay đổi |
|---|---|
| 2026-11-30 | Tạo `INVESTIGATE_STYLE.md` và `INVESTIGATE_LOG.md` từ bản nháp `INVESTIGATE_SKILL_DRAFT.md`; kế thừa `CHARACTER_STYLE.md` (không kế thừa `ENVIRONMENT_COMMON.md`). Tính thêm: hệ số phóng (cần cửa sổ > 1143 px mới phóng quá PNG gốc), và 6 vùng có đỉnh cao hơn mốc người lớn (trong đó `BAO_FACE_TAPE` và `GF_FACE` vượt nhiều) |
| 2026-12-03 | DL-539/521: ChatGPT vẽ. Thêm §2.0 quy trình ChatGPT, §1.13 tầng cận cảnh theo M2, quy tắc câu prompt đều nhau (§1.3), bẫy BI12–BI14 |
| 2026-12-03 | DL-541 (user duyệt): bỏ phần dự phòng SVG khỏi `INVESTIGATE_STYLE.md`: §1.12 (`data-part`/`data-light`), §2.3 (công cụ đo), §2.2 bước 3–5 (phác, vẽ SVG, cổng SVG), dòng blur nhóm ở §1.6, ghi chú "SVG cũ"/"(SVG, dự phòng)". Không đánh số lại. Bản cũ trong lịch sử Git. Số liệu và kiểm kê trong LOG giữ nguyên |
