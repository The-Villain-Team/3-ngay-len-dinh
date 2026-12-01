# Frontend Guide (Art, UI, phần hiển thị)

> Nguồn tham chiếu chung cho cả team Frontend. Quyết định: **DL-514 – DL-517** (`DECISION_LOG.md` § 24).
> **Phong cách chuẩn: `Documentation/Design/ARTGUIDE.md`** (ảnh mẫu `REF1.png` = cảnh Ánh Dương đã duyệt), DL-517.
> Frontend làm **song song** với Backend; DL-104 (greybox) và DL-218 (UI chức năng) chỉ áp dụng cho phần Backend Prototype 1.
> Người chốt: user (Art Lead). Mục nào ghi PROPOSED / TBD là chưa chốt, cần hỏi Art Lead trước khi đổi.
> Skill đi kèm: `.claude/skills/fe-*` (đọc `fe-common` trước).

## Mục lục
1. [Phạm vi: 5 nhóm Frontend](#1-phạm-vi-5-nhóm-frontend) · 2. [Cấu trúc thư mục](#2-cấu-trúc-thư-mục) ·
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

## 2. Cấu trúc thư mục

CONFIRMED (user, 2026-11-26). Nguyên tắc: **5 nhóm → 5 thư mục chính**, mỗi loại FE → 1 thư mục con.
Có **hai cây giống hệt nhau**: một cây cho file dùng trong game, một cây cho file gốc.

```
3-ngay-len-dinh/                         (gốc repo)
├── ArtSource/                           ← FILE GỐC (.svg…), Unity KHÔNG đọc, chia sẻ qua Git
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
  **giữ nguyên chỗ**. Hai thư mục trống `Art/Characters`, `Art/Environments` đã xoá (DL-516). Nếu muốn dời vào `Frontend/` thì dời **trong Unity Editor** (không vỡ liên kết), một lần, có báo trước.
- Thư mục trống có file `.gitkeep` để Git giữ lại. Khi đã có file thật thì có thể để nguyên `.gitkeep`.
- Thêm loại FE mới: Art Lead báo → cập nhật tài liệu này + tạo thư mục ở **cả hai cây**.

## 3. Quy ước đặt tên

PROPOSED (đề xuất của Claude, chờ team dùng thử; Art Lead chốt cuối).

**Chung cho mọi thứ:**
- Chỉ dùng **chữ tiếng Anh không dấu, số, dấu gạch dưới `_`**. Không dấu tiếng Việt, không khoảng trắng, không dấu `-`.
- **Thư mục:** `PascalCase` (viết hoa chữ đầu mỗi từ): `InvestigateSpots`, `UIMotion`.
- **File:** `<TIỀN_TỐ>_<Tên>_<Biến thể>[_<Trạng thái>][_<Số khung>]`, mỗi phần viết `PascalCase`.
- **File gốc và file game cùng tên**, chỉ khác đuôi: `ArtSource/UI/Kit/UI_Kit_PanelMain.svg` → `Frontend/UI/Kit/UI_Kit_PanelMain.png`.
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

Định dạng CONFIRMED (DL-514): **vẽ gốc SVG → xuất PNG @2x → import vào Unity.** Không dùng package Vector Graphics.

Thông số riêng từng loại (kích thước khung vẽ, bảng màu, cách xuất SVG → PNG, checklist "asset xong") được **chốt khi thử nghiệm**
và ghi trong skill `fe-*` của loại đó (DL-517).

```
1. Vẽ / sửa file gốc trong ArtSource/<Nhóm>/<Loại>/  (đặt tên đúng quy ước)
2. Xuất PNG @2x, nền trong suốt, cùng tên → Frontend/<Nhóm>/<Loại>/
3. Unity: chỉnh Import Settings (bảng dưới)
4. Gắn ảnh vào prefab/scene có sẵn (đổi sprite, KHÔNG đổi collider/ID/vị trí marker)
5. Chạy test EditMode + PlayMode, chơi thử BaoEvent_Test, chụp Game view so với mockup
6. File → Save Project, xem Git diff, commit cả .png + .meta + file gốc .svg
```

**Import Settings cho PNG** (lấy từ `ART_PLAN_FLAT_VECTOR.md` §3, BASELINE FOR TESTING):

| Thiết lập | Giá trị |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Pixels Per Unit | **370** (mọi asset WorldArt dùng chung một số) |
| Filter Mode | Bilinear |
| Compression | High Quality (hoặc None nếu thấy mờ/nhòe màu) |
| Generate Mip Maps | Tắt |
| Pivot | Nhân vật: **Bottom Center** (chân chạm sàn); còn lại: Center trừ khi có lý do |
| UI khung/nút | Đặt viền **9-slice** trong Sprite Editor |

**Sorting Layer** (DL-411, có sẵn): `Background → Environment → DecorativeSeats → Characters → Foreground`.

### 4.1 Hình do code vẽ (không thay được chỉ bằng đổi ảnh)

Các chỗ dưới đây tạo hình/màu **bằng code**, không lấy từ prefab. Làm tới loại nào thì **xin user duyệt sửa code nhỏ**
(thêm ô gắn sprite / màu / font trên component) trước khi thay art. Danh sách kiểm tra ngày 2026-11-26 (DL-516).

| Loại FE | Script | Hiện tại |
|---|---|---|
| UI/Hud | `Scripts/UI/HudView.cs` | Khung + chữ Công đức dựng lúc `Awake`, màu viết cứng |
| UI/Dialogue | `Scripts/UI/DialogueBoxView.cs` | Icon kính lúp Investigate vẽ bằng code (`Sprite.Create`) |
| UI/PhotoMinigame | `Scripts/UI/PhotoMinigameView.cs` | Toàn bộ giao diện dựng bằng code |
| UI/WorldText | `Scripts/NPC/AmbientChatter.cs` | Chữ TextMeshPro tạo bằng code, màu viết cứng |
| WorldArt/Characters (đám đông) | `Scripts/Systems/StorySystemsHost.cs` | NPC đám đông tạo bằng code, màu xám viết cứng |

Không cần sửa: `Scripts/UI/InvestigateStage.cs` chỉ sao chép sprite của NPC nên tự đổi theo art mới.
Không thuộc Frontend: `Scripts/DevTools/DevPanel.cs` (công cụ test).

## 5. Quy định chung

1. **Thay áo, giữ xương:** chỉ đổi hình; không sửa logic, collider, ID, vị trí marker. Cần sửa code → hỏi trước.
2. **Unity:** tạo/dời/đổi tên/xoá asset **trong Editor**; luôn commit `.meta` cùng file; không tự xoá hay tạo lại `.meta`.
3. **Không chữ trong ảnh UI.** Chữ do TextMeshPro vẽ (để đổi lời thoại, đổi font không phải vẽ lại).
4. **Font** phải đủ dấu tiếng Việt. Không đặt outline/underlay TMP bằng code (sửa material dùng chung).
5. **Không thêm package / sửa Project Settings** khi chưa có team duyệt.
6. **Không bịa nội dung:** chi tiết nhân vật, đồ vật lấy từ GDD / spot Investigate có sẵn; thiếu thì hỏi.
7. **Nhãn trạng thái** như toàn dự án: CONFIRMED · PROVISIONAL · BASELINE FOR TESTING · PROPOSED · TBD.
8. Mọi quyết định mới về Frontend: ghi vào `DECISION_LOG.md` rồi cập nhật tài liệu này.

## 6. Làm song song trong team

CONFIRMED (user, 2026-11-26): **chưa có thứ tự làm chung**; mỗi người làm song song phần được Art Lead giao.
**Hiện tại Art Lead là người duy nhất làm Frontend** (DL-517); khi có phân công sẽ thêm bảng "ai giữ thư mục nào" vào mục này.

Để làm song song không đụng nhau (PROPOSED):
- Mỗi người **sở hữu thư mục con** được giao (ví dụ A: `WorldArt/Characters`, B: `UI/Kit`).
- **Một prefab / một scene chỉ một người sửa tại một thời điểm.** Unity scene/prefab gộp (merge) rất dễ hỏng; dự án không bật Smart Merge.
  Báo trong nhóm trước khi mở sửa `UiRoot.prefab`, `Carriage.prefab` hay scene.
- Mỗi người làm trên **branch riêng**, gộp vào qua Pull Request; Art Lead duyệt hình.
- `ArtSource/` và `Frontend/` thêm file mới thì gần như không xung đột; xung đột chủ yếu ở prefab/scene.

## 7. Chưa chốt

Theo dõi trong `OPEN_QUESTIONS.md` / note Art-UI. Chưa được coi là quy định:
- Đổi font Liberation Sans (DL-454) sang Nunito.
- Thành phần UI mới theo REF1 (khung "Nói chuyện", ô tên ga, ô lượt điều tra, gợi ý phím) – cần code.
- Dáng ngồi NPC – cần code nhỏ.
- Màn hình hệ thống (menu chính) – TBD; Pause, ba lô không có trong Prototype 1.
