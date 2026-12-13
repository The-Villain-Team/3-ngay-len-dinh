# NPC toa 4 ngày 1: T4-01/02, T4-05, T4-06, T4-07/08 (DL-604)

- **Nguồn:** user tự có sẵn các khung ngồi (không qua prompt của Claude), để trong `fe-experiment\work\`:
  `char_backpackMan_duo\Ảnh hai thằng tây balo\`, `char_BaLaoDanLen\Bà lão đan len\`, `char_football_kid\Ảnh cu con ôm bóng\`, `char_oldCouple\Hai ông bà vỗ lưng nhau\`.
  Claude chép sang `src\F1..F4.png` (tên không dấu) để xử lý. Ông bà: thứ tự theo giờ lưu file (802e → 7df6 → c96c → 3f55). Cậu bé: khung 03 trùng hệt khung 01 nên chỉ dùng 01.
- **Bản gốc lưu ở đây:** `NPC_BACKPACK_DUO_Sit_{PointL,PointR,Look,Laugh}`, `NPC_KNIT_GRANDMA_Sit_{Hold,Insert,Loop,Transfer}`, `NPC_FOOTBALL_KID_Sit_{Sit,KickR,KickL}`, `NPC_OLD_COUPLE_Sit_{Base,Lift,Pat,Smile}`.
- **Hậu kỳ** (scratchpad `bp_post.py`, `kn_post.py`, `fk_post.py`, `oc_post.py` + `oc_fix.py`, cách `id_post.py`): làm sạch alpha, căn theo chân, khung sau = khung 1 + vùng đổi (ba lô y < 680; ông bà y < 700, rồi `oc_fix.py` lấy nguyên áo, tay phải và chân của ông từ khung Base cho mọi khung vì user báo áo ông lệch giữa các khung: chỉ lấy từ khung mới phần x < 345 hoặc y < 262 trong ảnh đã cắt (bà, tay ông sau lưng bà, đầu ông); bà đan len và cậu bé lấy cả khung), chỉnh màu từng mảng.
- **Chỉnh nét cho hai anh Tây** (`bp_style.py`, chạy sau `bp_post.py`): user báo cách tô màu không đồng bộ với các NPC khác. Bản gốc có viền đen dày (~6 px); các NPC khác viền mảnh (~3 px) màu đậm của mảng bên cạnh. Script đổi màu viền thành màu mảng kế bên × 0.55 (viền ngoài × 0.38), làm mảnh viền từ hai phía, giữ nguyên mắt và mảng tối lớn (điện thoại).
- **Sửa đồng bộ lần 2** (user báo mũ và áo anh đội mũ lệch giữa các khung, da ông bà vàng quá): `bp_fix.py` (chạy giữa `bp_post.py` và `bp_style.py`) lấy thân áo, tay anh đội mũ từ khung PointL cho khung Look và Laugh (x ≥ 590, y ≥ 380), và tô phẳng mũ bằng màu mũ khung PointL ở cả 4 khung (khung PointR giữ áo riêng vì tay đang giơ chỉ). `oc_skin.py` (chạy sau `oc_fix.py`) đổi da ông bà từ #FDB57A sang #F8BA91, giữ nguyên độ sáng tối, cho cùng tông da các NPC khác.
- **PNG game / Unity** (`BaoEvent_Test` → `Train/Carriage_T4/`, chỉ ngày 1, `DayProp` che hành khách nền):

| Object | Ghế (x) | PPU | Pivot | Vòng |
|---|---|---|---|---|
| `BackpackDuo` | 01/02 (2.0) | 370 | (0.4904, 0.0082) | PointL×2, PointR×2, Look, Laugh×2, Look; 0.6–1.2 s |
| `KnitGrandma` | 05 (13.55) | 550 | (0.3993, 0.0065) đế giày, cuộn len lệch phải | Hold, Insert, Loop, Transfer; 0.25–0.45 s |
| `FootballKid` | 06 (14.55) | 575 | (0.4814, 0.0089) | Sit, KickR, Sit, KickL, Sit×2; 0.25–0.6 s |
| `OldCouple` | 07/08 (23.35) | 355 | (0.5057, 0.0074) | Base×2, Lift, Pat, Lift, Pat, Base, Smile×2; 0.5–1.1 s |
