# Frontend Guide (Art, UI, phần hiển thị)

> Nguồn tham chiếu chung cho cả team Frontend. Quyết định: **DL-535 – DL-538** (`DECISION_LOG.md` § 24) và **DL-539 – DL-541** (§ 25).
> **Phong cách chuẩn: `Documentation/Design/ARTGUIDE.md`** (ảnh mẫu `ArtSource/_Reference/REF.png`, tài liệu cũ gọi `REF1.png` = cảnh Ánh Dương đã duyệt), DL-538. Khi chữ và ảnh khác nhau ở cái nhìn thấy được, **REF thắng** (DL-540).
> Frontend làm **song song** với Backend; DL-104 (greybox) và DL-218 (UI chức năng) chỉ áp dụng cho phần Backend Prototype 1.
> Người chốt: user (Art Lead). Mục nào ghi PROPOSED / TBD là chưa chốt, cần hỏi Art Lead trước khi đổi.
> Skill đi kèm: `.claude/skills/fe-*` (đọc `fe-common` trước).
> **Từ 2026-12-03 (DL-539): ChatGPT là người vẽ chính, Claude Code soạn prompt, đánh giá, hậu kỳ và đưa vào game** (§1.1, §4).
> Các skill `fe-*` và file `.md` phụ trợ đã chuyển theo workflow này (2026-12-03); phần vẽ SVG dự phòng của WorldArt đã bỏ (DL-541). SVG chỉ còn cho loại Claude tự làm (**C**, **GPT→C**, ví dụ UI Kit, icon chức năng). Chỗ nào còn nói "Claude vẽ SVG" như cách chính thì §1.1 và §4 thắng.

## Mục lục
1. [Phạm vi: 5 nhóm Frontend](#1-phạm-vi-5-nhóm-frontend) (§1.1 ai làm loại nào) · 2. [Cấu trúc thư mục](#2-cấu-trúc-thư-mục) ·
3. [Quy ước đặt tên](#3-quy-ước-đặt-tên) · 4. [Quy trình đưa asset vào game](#4-quy-trình-đưa-asset-vào-game) ·
5. [Quy định chung](#5-quy-định-chung) · 6. [Làm song song trong team](#6-làm-song-song-trong-team) · 7. [Chưa chốt](#7-chưa-chốt)

---

## 1. Phạm vi: 5 nhóm Frontend

CONFIRMED (user, 2026-11-26). **Audio không thuộc Frontend.**

| Nhóm | Gồm (loại FE) | Unity vẽ bằng |
|---|---|---|
| **WorldArt** | Cảnh nền, toa tàu, ghế, nhân vật, tiền cảnh, điểm Investigate trong cảnh | `SpriteRenderer` + Sorting Layer |
| **UI** | UI kit dùng chung, HUD, hội thoại, suy nghĩ, toast, hộp xác nhận, cận cảnh Investigate, mini game chụp ảnh, chữ nói chuyện trên đầu NPC | Canvas (uGUI) + TextMeshPro |
| **Typography** | Font gốc + TMP Font Asset | TextMeshPro |
| **Animation** | Đổi tư thế nhân vật, chuyển động nhẹ, chuyển động UI, cuộn nền parallax | Animator / tween (code) |
| **LightingFX** | Ánh sáng 2D, post-processing, hiệu ứng tương tác (viền sáng khi rê chuột) | 2D Light, Volume, material |

Không thuộc Frontend: âm thanh; nội dung chữ (`Data/Dialogue/*.json`); logic (collider, ID, cờ cốt truyện).

### 1.1 Ai làm loại nào (ChatGPT hay Claude Code)

CONFIRMED (user, 2026-12-03, DL-539), có thể chỉnh khi làm thực tế. Dòng ghi **TBD** chưa chốt (§7).
**GPT** = ChatGPT vẽ, Claude hậu kỳ + gắn · **GPT→C** = ChatGPT vẽ mẫu/thiết kế, Claude dựng bản dùng trong game ·
**C** = Claude làm hết · Ảnh "chỉ tham chiếu" không gắn vào game.

| Nhóm | Loại FE | Ai | Lưu ý khi đưa vào Unity |
|---|---|---|---|
| WorldArt | Concept cảnh / key art (như REF) | GPT | Chỉ tham chiếu |
| WorldArt | Characters `Stand`, `Sit` | GPT | Claude scale theo chiều cao nhân vật (thang người lớn 3.3 hay ~2.47 unit: **TBD**, §7); góc 3/4 (PROVISIONAL, DL-541); nếu sau này lật ngang (`flipX`, chưa quyết) thì chi tiết lệch một bên sẽ đổi bên; `Sit` đính ảnh `Stand` đã duyệt làm tham chiếu; dáng ngồi cần sửa code nhỏ |
| WorldArt | Characters nhiều khung (đi, cử chỉ) | **TBD** (§7) | Hướng user nghiêng: frame-by-frame do ChatGPT vẽ |
| WorldArt | NPC đám đông | GPT | Đang tạo bằng code (§4.1) |
| WorldArt | Train: tường, cửa sổ, cửa, khớp nối (mô-đun) | GPT | Claude cắt, scale đúng prefab, khoét lỗ cửa sổ, ghép liền mép |
| WorldArt | Train: sàn, trần (dải lặp) | GPT→C | Claude làm dải lặp liền từ màu/vân của ảnh GPT |
| WorldArt | Seats | GPT | Claude ghép theo vị trí 12 ghế có sẵn |
| WorldArt | Foreground | GPT | Không che nhân vật/vùng click |
| WorldArt | Backgrounds (lớp parallax) | GPT | Ảnh GPT nhỏ hơn màn hình → ghép/phóng to; cuộn cần mép lặp liền |
| WorldArt | InvestigateSpots | GPT | Khớp `region` JSON (Claude đo, không sửa JSON); cùng độ nổi |
| WorldArt | **Investigate 1/3: Character** ở **đồ họa B** (ink graphic novel, semi-realistic; DL-543) | GPT | Ảnh riêng, không phải sprite A; cách hiển thị trong Focus View và ô `region` trên ảnh B cần sửa code/UI (**TBD**, §7) |
| WorldArt | **Investigate 2/3: Background** đồ họa B | GPT | **TBD** (§7): nền riêng từng nhân vật hay dùng chung, mức giống B: đang thử |
| WorldArt | **Investigate 3/3: Spot** (đặc điểm điều tra + cận cảnh) đồ họa B | GPT | **TBD** (§7): chưa có prompt cận cảnh B; dự kiến gộp InvestigateSpots cũ |
| UI | Mockup màn hình UI | GPT | Chỉ tham chiếu |
| UI | UI Kit 9-slice (panel, nút, khung, ô phím) | GPT→C | Claude vẽ SVG chính xác theo mockup (viền đều, nền trong suốt sạch) |
| UI | Icon minh họa (Công đức, kính lúp…) | GPT | Kiểm ở kích thước thật; icon kính lúp đang vẽ bằng code |
| UI | Icon chức năng đơn giản (mũi tên, đóng, gợi ý chuột/phím) | C | SVG → PNG |
| UI | Bố cục HUD, hội thoại, suy nghĩ, toast, xác nhận | C | Dựng prefab uGUI; HUD đang dựng bằng code |
| UI | FocusView: ảnh cận cảnh từng món | GPT | Khớp đồ vật trên nhân vật |
| UI | PhotoMinigame (khung ngắm, lớp phủ) | GPT→C | Đang dựng bằng code |
| UI | WorldText (nền bong bóng nếu có) | C | Đang tạo bằng code |
| UI | Menu chính / màn hệ thống | GPT (ảnh nền) + C (nút) | TBD, ngoài Prototype 1 |
| Typography | Font + TMP Font Asset | C | ChatGPT không tạo được file font; đổi font cần user chốt (DL-454) |
| Animation | Đổi tư thế, chuyển động nhẹ, chuyển động UI, cuộn parallax | C | Ảnh lấy từ WorldArt |
| LightingFX | 2D Light, Volume, hover outline, sprite hiệu ứng mềm | C | Cách làm ánh sáng TBD (§7); hover outline cần alpha sạch ở mọi sprite |
| LightingFX | Concept ánh sáng / giờ trong ngày | GPT | Chỉ tham chiếu |

## 2. Cấu trúc thư mục

CONFIRMED (user, 2026-11-26). Nguyên tắc: **5 nhóm → 5 thư mục chính**, mỗi loại FE → 1 thư mục con.
Có **hai cây giống hệt nhau**: một cây cho file dùng trong game, một cây cho file gốc.

```
3-ngay-len-dinh/                         (gốc repo)
├── ArtSource/                           ← FILE GỐC (.png ChatGPT + .prompt.md, .svg…), Unity KHÔNG đọc, chia sẻ qua Git
│   ├── _Reference/                      MỌI ảnh reference (DL-541): REF.png (khuôn phong cách) + thư mục con theo nhóm
│   │   └── WorldArt/ (Character_REF.png…), UI/… ảnh cắt từ REF / ảnh tham chiếu dùng trong prompt. Thêm reference mới: bỏ vào đây,
│   │                                    tên mô tả rõ (ngoại lệ, không theo quy tắc tên §3); ghi một dòng trong _Reference/README.md
│   └── (cùng cấu trúc với Frontend/ bên dưới)
└── Game/Assets/_Project/
    └── Frontend/                        ← FILE DÙNG TRONG GAME (.png, .ttf, asset Unity)
        ├── WorldArt/
        │   ├── Backgrounds/             cảnh ngoài cửa sổ (parallax), sân ga
        │   ├── Train/                   tường, cửa sổ, sàn, trần, đèn, cửa, khớp nối
        │   ├── Seats/                   ghế ngồi được, ghế trang trí
        │   ├── Characters/              nhân vật chính, NPC có tên, NPC đám đông
        │   ├── Foreground/              cột, tay vịn phía trước
        │   └── InvestigateSpots/        đồ vật điều tra được trên người NPC
        ├── UI/
        │   ├── Kit/                     panel, nút, ô phím, mũi tên, icon dùng chung (9-slice)
        │   ├── Hud/                     Công đức, popup Công đức
        │   ├── Dialogue/                hộp thoại, nút lựa chọn, icon Investigate
        │   ├── Thought/                 khung suy nghĩ
        │   ├── Toast/                   thông báo nhanh
        │   ├── Confirm/                 hộp xác nhận
        │   ├── FocusView/               màn cận cảnh + ảnh cận cảnh từng món
        │   ├── Minigame/                kit khung chung của mọi mini game (DL-622)
        │   ├── ClockMinigame/           đồng hồ Anh Hưng
        │   ├── HanhCatchMinigame/       túi + đồ rơi của cô Hạnh
        │   ├── PhoneGameMinigame/       điện thoại + game của nhóc
        │   ├── PhotoMinigame/           mini game chụp ảnh (DL-507)
        │   └── WorldText/               chữ nói chuyện nền trên đầu NPC
        ├── Typography/
        │   ├── Fonts/                   .ttf / .otf
        │   └── FontAssets/              TMP Font Asset + material
        ├── Animation/
        │   ├── CharacterPoses/          clip / controller đổi tư thế
        │   ├── Motion/                  cấu hình chuyển động nhẹ (nhún, rung)
        │   ├── UIMotion/                cấu hình chuyển động UI
        │   └── Parallax/                cấu hình cuộn nền
        └── LightingFX/
            ├── Lights/                  prefab đèn 2D, ảnh cookie
            ├── PostProcessing/          Volume Profile
            └── InteractionFX/           material / shader / sprite hiệu ứng
```

Quy định về cấu trúc:
- **Code (`.cs`) không nằm trong `Frontend/`**, vẫn ở `Scripts/`. **Prefab logic** vẫn ở `Prefabs/` (chỉ đổi ảnh bên trong).
- File cũ (`Art/Placeholder/WhiteSquare.png` = hình greybox, `UI/Fonts/LiberationSans-Vietnamese SDF.asset` = font đang dùng)
  **giữ nguyên chỗ**. Hai thư mục trống `Art/Characters`, `Art/Environments` đã xoá (DL-537). Nếu muốn dời vào `Frontend/` thì dời **trong Unity Editor** (không vỡ liên kết), một lần, có báo trước.
- Thư mục trống có file `.gitkeep` để Git giữ lại. Khi đã có file thật thì có thể để nguyên `.gitkeep`.
- Thêm loại FE mới: Art Lead báo → cập nhật tài liệu này + tạo thư mục ở **cả hai cây**.

## 3. Quy ước đặt tên

PROPOSED (đề xuất của Claude, chờ team dùng thử; Art Lead chốt cuối).

**Chung cho mọi thứ:**
- Chỉ dùng **chữ tiếng Anh không dấu, số, dấu gạch dưới `_`**. Không dấu tiếng Việt, không khoảng trắng, không dấu `-`.
- **Thư mục:** `PascalCase` (viết hoa chữ đầu mỗi từ): `InvestigateSpots`, `UIMotion`.
- **File:** `<TIỀN_TỐ>_<Tên>_<Biến thể>[_<Trạng thái>][_<Số khung>]`, mỗi phần viết `PascalCase`.
- **File gốc và file game cùng tên**, chỉ khác đuôi: `ArtSource/UI/Kit/UI_Kit_PanelMain.svg` → `Frontend/UI/Kit/UI_Kit_PanelMain.png`.
  Ảnh gốc ChatGPT cũng là `.png` nên trùng cả đuôi (khác thư mục); prompt đi kèm: `NPC_KHANH_Stand.prompt.md` (§4).
- **Không ghi `@2x`, `final`, `v2`, `new`** vào tên. Mọi PNG đều là @2x (quy định); lịch sử phiên bản do Git giữ.
- Số khung hình luôn **2 chữ số**: `_01`, `_02` … `_12`.

**Tiền tố theo loại:**

| Thư mục | Tiền tố | Ví dụ |
|---|---|---|
| WorldArt/Backgrounds | `BG_` | `BG_City_Far.png`, `BG_City_Near.png`, `BG_Station_AnPhu.png` |
| WorldArt/Train | `TRN_` | `TRN_Wall_Window.png`, `TRN_Door_Closed.png` |
| WorldArt/Seats | `SEAT_` | `SEAT_Bench_Long.png` |
| WorldArt/Characters | **ID trong code** | `NPC_KHANH_Stand.png`, `NPC_KHANH_Sit.png`, `NPC_KHANH_Walk_01.png` |
| WorldArt/Foreground | `FG_` | `FG_Pole.png`, `FG_Handrail.png` |
| WorldArt/InvestigateSpots | `INV_` | `INV_Watch.png`, `INV_PinkHairClip.png` |
| UI/(mọi thư mục con) | `UI_<Thư mục>_` | `UI_Kit_ButtonChoice.png`, `UI_Dialogue_Box.png`, `UI_Hud_MeritIcon.png` |
| Typography/Fonts | (giữ tên gốc của font) | `Nunito-Regular.ttf` |
| Typography/FontAssets | `FNT_` | `FNT_Main_SDF.asset` |
| Animation | `ANI_` (clip), `AC_` (Animator Controller) | `ANI_NPC_KHANH_SitDown.anim`, `AC_Npc.controller` |
| LightingFX/Lights | `LGT_` | `LGT_SunWindow.prefab` |
| LightingFX/PostProcessing | `PP_` | `PP_Day1.asset` |
| LightingFX/InteractionFX | `FX_` (sprite), `MAT_` (material), `SH_` (shader) | `MAT_HoverOutline.mat` |

**Nhân vật:** dùng **đúng ID trong `Scripts/NPC/NpcIds.cs`** (ví dụ `NPC_KHANH`, `NPC_PINK_HAIR_GIRL`) để file khớp code.
Tư thế: `Stand`, `Sit`, `Walk`, (thêm khi cần). Nhân vật chính: `PLAYER_` (TBD, kiểm tra ID trong code khi làm).
NPC đám đông: `CROWD_<Kiểu>_<Biến thể>` (TBD).

## 4. Quy trình đưa asset vào game

CONFIRMED (user, 2026-12-03, DL-539). Workflow tổng quát. **Khi làm từng loại FE / từng thành phần chắc chắn sẽ phát sinh điều cần tinh chỉnh** (DL-541):
chỉnh workflow/prompt cho loại đó, ghi điều mới vào skill hoặc file phụ của nó (và `PROMPT_EXAMPLES.md` nếu có prompt đạt mới), quyết định lớn thì hỏi user.

**Phân vai:**
- **ChatGPT:** thiết kế và vẽ ảnh PNG theo prompt Claude soạn (không biết gì về Unity).
- **Claude Code:** đọc dữ liệu game → soạn prompt → đánh giá → soạn prompt sửa → hậu kỳ → gắn vào Unity → kiểm tra.
  Tự làm các loại ghi **C** ở §1.1.
- **User (Art Lead):** **điền template đầu vào** (mô tả bằng cảm nhận, không kỹ thuật); chuyển prompt sang ChatGPT và tải ảnh về (Claude Code không gọi ChatGPT trực tiếp); **duyệt mắt**; quyết định; commit.

```
0. User    ĐẦU VÀO    Claude hỏi template của thứ cần làm → user điền (cảm nhận, không thông số) → fe-experiment\work\<asset>\INPUT.md
1. Claude  CHUẨN BỊ   đọc template + GDD / JSON / code / skill → asset cần gì (nội dung, kích thước, góc nhìn, chỗ gắn)
2. Claude  PROMPT     soạn "gói prompt" → lưu file, báo user
3. User    VẼ         dán prompt + ảnh tham chiếu vào ChatGPT → tải PNG về fe-experiment\work\<asset>\
4. Claude  ĐÁNH GIÁ   kiểm kỹ thuật + phong cách → ĐẠT / SỬA / LOẠI
             SỬA → Claude soạn prompt sửa (ưu tiên sửa trên ảnh cũ) → bước 3; quá 3 vòng → dừng, hỏi user đổi hướng
5. User    DUYỆT MẮT  OK / yêu cầu sửa (→ bước 4)
6. Claude  HẬU KỲ     tách nền xám → trong suốt sạch, cắt, scale theo thang game, pivot, đặt tên → xuất vào Frontend/<Nhóm>/<Loại>/
7. Claude  GẮN        gắn vào prefab/scene (Unity MCP), chạy test, chụp Game view so với REF/mockup
8. User    XEM + COMMIT  chơi thử; commit .png + .meta + ảnh gốc + prompt bằng GitHub Desktop
9. Claude  GHI NHẬN   lưu prompt đạt; bẫy mới vào file .md phụ trợ của skill tương ứng
```

**Template đầu vào (bước 0, DL-542):** mỗi loại / thành phần FE có một template ở `.claude/skills/fe-*/templates/` (mục lục + quy tắc: `fe-common/SKILL.md`
mục "Đầu vào từ user"). Template có thể thêm/sửa ô khi làm thật.

**Gói prompt (bước 2)** gồm: prompt chính tiếng Anh + tóm tắt tiếng Việt 2–3 dòng · bảng "Từ template → prompt" · danh sách ảnh tham chiếu cần đính kèm (tên file) · tiêu chí đạt.
Prompt viết theo **công thức rút từ 3 lần thử đạt** (DL-540): phong cách đi bằng **ảnh** (REF + ảnh cắt/asset đã duyệt cùng loại) + danh sách thuộc tính
nhìn thấy được, không dán chữ art bible; nội dung khoá bằng thẻ (màu tên + HEX, trái/phải); định dạng giao (vật lẻ: **nền xám nhạt phẳng**, Claude tách nền);
ánh sáng trung tính; cấm chữ. Chi tiết: `.claude/skills/fe-common/PROMPT_GUIDE.md`; prompt mẫu nguyên văn: `PROMPT_EXAMPLES.md` (M1 nhân vật, M2 cận cảnh, M3 cảnh ngoài).

**Đánh giá (bước 4):**
- *Kỹ thuật* (Claude đo bằng script): nền xám tách được sạch (hoặc tràn khung nếu là ảnh nền/cận cảnh) · không cắt mép · đúng góc nhìn/hướng mặt ·
  không chữ · đủ độ phân giải ở kích thước trong game · khớp `region` (đồ vật điều tra) · ghép liền (tường, sàn, nền cuộn).
- *Phong cách*: đúng art bible/REF, cùng kiểu vẽ với asset đã duyệt, không bịa chi tiết ngoài GDD. Claude chấm trước, **user quyết**.
- Prompt sửa nêu cụ thể chỗ sai và yêu cầu giữ nguyên phần còn lại.

**Lưu file** (DL-539):

| Thứ | Ở đâu |
|---|---|
| Ảnh nháp, các vòng sửa | ngoài repo: `fe-experiment\work\<asset>\` |
| Ảnh gốc ChatGPT **đã duyệt** + prompt đạt (`<cùng tên>.prompt.md`) | `ArtSource/<Nhóm>/<Loại>/` (Git) |
| File gốc SVG của loại Claude tự vẽ (**C**, **GPT→C**) | `ArtSource/<Nhóm>/<Loại>/` (DL-535 vẫn áp dụng cho các loại này) |
| PNG đã hậu kỳ dùng trong game | `Game/Assets/_Project/Frontend/<Nhóm>/<Loại>/` |

Ảnh gốc ChatGPT và PNG game cùng tên theo §3, khác thư mục: ảnh gốc là bản tải về (chưa hậu kỳ), PNG game là bản đã hậu kỳ.
Chỉ đưa ảnh **đã duyệt** vào Git (dự án không dùng LFS); nháp để ngoài repo.

**Giới hạn của ChatGPT cần nhớ** (hiểu biết hiện tại, xác nhận khi thử): không nhất quán tuyệt đối giữa các lần vẽ (luôn đính ảnh
đã duyệt làm tham chiếu) · ảnh ra tối đa ~1536×1024 / 1254×1254, thiếu cho cảnh nền rộng ở @2x · **ảnh ra RGB, không có alpha**
(đã thấy khi thử): luôn xin nền xám nhạt phẳng, Claude tách nền · không đo chính xác pixel/tỷ lệ/mép ghép · chữ trong ảnh hay sai dấu ·
hay tự vẽ ánh sáng vào ảnh · hay tự thêm nhãn, mũi tên, ô màu vào bảng thiết kế.

Thông số riêng từng loại (kích thước, prompt mẫu, cách hậu kỳ, checklist "asset xong") ghi trong skill `fe-*` của loại đó.

**Import Settings cho PNG** (lấy từ `Documentation/Archive/ART_PLAN_FLAT_VECTOR.md` §3, BASELINE FOR TESTING):

| Thiết lập | Giá trị |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Pixels Per Unit | **370** (mọi asset WorldArt dùng chung một số) |
| Filter Mode | Bilinear |
| Compression | High Quality (hoặc None nếu thấy mờ/nhòe màu) |
| Generate Mip Maps | Tắt |
| Pivot | Nhân vật: **Bottom Center** (chân chạm sàn; có thể đổi sang Custom chừa đáy, §7); còn lại: Center trừ khi có lý do |
| UI khung/nút | Đặt viền **9-slice** trong Sprite Editor |

**Sorting Layer** (DL-411, có sẵn): `Background → Environment → DecorativeSeats → Characters → Foreground`.

### 4.1 Hình do code vẽ (không thay được chỉ bằng đổi ảnh)

Các chỗ dưới đây tạo hình/màu **bằng code**, không lấy từ prefab. Làm tới loại nào thì **xin user duyệt sửa code nhỏ**
(thêm ô gắn sprite / màu / font trên component) trước khi thay art. Danh sách kiểm tra ngày 2026-11-26 (DL-537).

| Loại FE | Script | Hiện tại |
|---|---|---|
| UI/Hud | `Scripts/UI/HudView.cs` | Dựng lúc `Awake`; **DL-555:** sprite chip/icon + font là ô trên component (trong `UiRoot.prefab`) |
| UI/Dialogue | `Scripts/UI/DialogueBoxView.cs` | **DL-555:** kính lúp lấy sprite từ ô `_investigateGlyph` / `_investigateButton` (trống = hình vẽ bằng code) |
| UI/PhotoMinigame | `Scripts/UI/PhotoMinigameView.cs` | Toàn bộ giao diện dựng bằng code |
| UI/WorldText | `Scripts/NPC/AmbientChatter.cs` | Chữ TextMeshPro tạo bằng code, màu viết cứng |
| WorldArt/Characters (đám đông) | `Scripts/Systems/StorySystemsHost.cs` | NPC đám đông tạo bằng code, màu xám viết cứng |

Không cần sửa (với đồ họa A): `Scripts/UI/InvestigateStage.cs` chỉ sao chép sprite của NPC nên tự đổi theo art mới.
Nếu dùng **đồ họa B** ở màn investigate (DL-543), cách này không còn đủ: cần hiển thị ảnh B riêng và đặt ô `region` theo ảnh B (§7, cần duyệt sửa code).
Không thuộc Frontend: `Scripts/DevTools/DevPanel.cs` (công cụ test).

## 5. Quy định chung

1. **Thay áo, giữ xương:** chỉ đổi hình; không sửa logic, collider, ID, vị trí marker. Cần sửa code → hỏi trước.
2. **Unity:** tạo/dời/đổi tên/xoá asset **trong Editor**; luôn commit `.meta` cùng file; không tự xoá hay tạo lại `.meta`.
3. **Không chữ trong ảnh UI.** Chữ do TextMeshPro vẽ (để đổi lời thoại, đổi font không phải vẽ lại).
4. **Font** phải đủ dấu tiếng Việt. Không đặt outline/underlay TMP bằng code (sửa material dùng chung).
5. **Không thêm package / sửa Project Settings** khi chưa có team duyệt.
6. **Không bịa nội dung:** chi tiết nhân vật, đồ vật lấy từ GDD / spot Investigate có sẵn; thiếu thì hỏi.
7. **Nhãn trạng thái** như toàn dự án: CONFIRMED · PROVISIONAL · BASELINE FOR TESTING · PROPOSED · TBD · INFERRED.
8. Mọi quyết định mới về Frontend: ghi vào `DECISION_LOG.md` rồi cập nhật tài liệu này.

## 6. Làm song song trong team

CONFIRMED (user, 2026-11-26): **chưa có thứ tự làm chung**; mỗi người làm song song phần được Art Lead giao.
**Hiện tại Art Lead là người duy nhất làm Frontend** (DL-538); khi có phân công sẽ thêm bảng "ai giữ thư mục nào" vào mục này.

Để làm song song không đụng nhau (PROPOSED):
- Mỗi người **sở hữu thư mục con** được giao (ví dụ A: `WorldArt/Characters`, B: `UI/Kit`).
- **Một prefab / một scene chỉ một người sửa tại một thời điểm.** Unity scene/prefab gộp (merge) rất dễ hỏng; dự án không bật Smart Merge.
  Báo trong nhóm trước khi mở sửa `UiRoot.prefab`, `Carriage.prefab` hay scene.
- Mỗi người làm trên **branch riêng**, gộp vào qua Pull Request; Art Lead duyệt hình.
- `ArtSource/` và `Frontend/` thêm file mới thì gần như không xung đột; xung đột chủ yếu ở prefab/scene.

## 7. Chưa chốt

Danh sách chưa chốt của Frontend nằm **ở mục này** (chưa chép sang `OPEN_QUESTIONS.md`). Chưa được coi là quy định:
- **Thang nhân vật:** người lớn cao 3.3 unit (DL-204, Rev B) hay ~2.47 unit (REF1, greybox Ánh Dương/Khánh)? Chặn bước scale nhân vật (`fe-world-art` Phần 10). **Tạm theo REF ~2.47 (PROVISIONAL, DL-545)**, chốt sau khi ghép thử nhân vật + toa + ghế.
- **Pivot nhân vật:** Bottom Center (bảng Import Settings §4) hay Custom có chừa đáy cho bóng (`fe-world-art` §2.3) — chờ `fe-lighting-fx`.
- **Ánh sáng (PROVISIONAL, DL-549, 2026-12-08):** Claude làm bằng Unity (URP 2D Light, Shadow Caster 2D, Volume), không vẽ sẵn vào ảnh; pass 1 đã dựng, user duyệt tạm bằng mắt.
  Quy tắc: một hướng sáng, bóng chỉ ở chỗ nắng rơi vào, chuyển động ánh sáng nhỏ/chậm/mượt. Cách làm + bẫy: skill `fe-lighting-fx`, `fe-experiment/work/lighting/SESSION_NOTE.md`.
  Prompt ChatGPT vẫn dùng dòng ánh sáng trung tính (`PROMPT_GUIDE.md` §2.3) vì ánh sáng do Unity thêm. Còn mở: giờ khác trong ngày, vệt nắng tự bám cửa, bóng của animation frame-by-frame, pivot nhân vật chừa đáy cho bóng.
- **Độ phân giải cảnh ngoài** (1536 px ≈ thiếu 2.5 lần cho @2x): phóng to / chấp nhận mềm / ghép nhiều ảnh — quyết khi làm thật (DL-541).
- Tên file bảng thiết kế nhân vật: đề xuất `<NPC_ID>_Sheet.png` (PROPOSED).
- Đã trả lời (DL-541): kết quả thử ChatGPT chỉ là thử nghiệm · sprite nhân vật góc **3/4** như REF (PROVISIONAL) · ảnh cắt tham chiếu ở `ArtSource/_Reference/WorldArt/`.
- **Animation:** đi bộ đã có cách làm (DL-550): **frame-by-frame, ChatGPT vẽ toàn bộ khung**, 12 khung / 12 fps, trượt đều; Player duyệt 2026-12-08; quy trình nhanh (pose-to-pose) + bảng kiểm trong
  skill `fe-animation/WALK_CYCLE.md`. Còn mở: NPC đi bộ, ngồi xuống / đứng dậy, bóng của khung đi bộ,
  dùng chung kế hoạch khung cho nhân vật khác vóc dáng.
- **Investigate đồ họa B (DL-543):** (1) nền màn investigate: **đã chốt DL-544** (riêng từng nhân vật, style ảnh mốc `InvestigateBackground_REF.png`); còn mở: dáng ngồi, ngoài cửa sổ, tách lớp, đặt trên màn 16:9; (2) cận cảnh đồ họa B (chưa có prompt);
  (3) hiển thị ảnh B và ô `region` trên ảnh B trong Focus View (cần sửa code/UI); (4) pose, animation, juice, chuyển A ↔ B; (5) tên file (đề xuất `<NPC_ID>_Investigate.png`, PROPOSED).
  Chi tiết: `fe-world-art/INVESTIGATE_CHARACTER_STYLE.md` Phần 3.
- **UI skin v1 (DL-555, 2026-12-09):** hội thoại, lựa chọn, suy nghĩ, xác nhận, toast, HUD (ô ga + Công đức), bong bóng "Nói chuyện" đã thay áo theo REF,
  font Nunito cho các prefab đó. **DL-556:** thêm FocusView, viền hover theo dáng nhân vật, màn "Ngày N", chuyển động UI (fade, mũi tên nhún).
  **DL-622:** 4 mini game (chụp ảnh, đồng hồ, hứng đồ cô Hạnh, game điện thoại nhóc) đã có UI trên khung chung `MinigameFrame`; art từng game ở `Frontend/UI/{PhotoMinigame,ClockMinigame,HanhCatchMinigame,PhoneGameMinigame}`, kit chung `Frontend/UI/Minigame`.
  Còn mở: màu/cỡ/chữ/thời gian (PROPOSED); giấy so sánh của Nguyên; font mặc định TMP (Dev Panel vẫn Liberation Sans). Cách làm + thông số: skill `fe-ui`.
- Dáng ngồi NPC – cần code nhỏ.
- Màn hình hệ thống (menu chính) – TBD; Pause, ba lô không có trong Prototype 1.
