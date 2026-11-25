# Plan: Ngày 3 (skeleton + 2 stories)

> **Status: PROPOSED** (Claude Opus, 2026-11-25). Branch `feature/day3` (from `main` `7e979b0`, includes Day 2 / DL-506).
> Executor: a fresh Claude Code session (Sonnet). **One phase per session**; report after each phase, wait for the user, `/clear`.
> Follow `CLAUDE.md` (binding rules, Unity open/closed, no commits). Before coding read only `DEV_NOTES.md` § Story flow recipe,
> Dialogue, NPC clicks, Investigate, Story state/Merit, Adding content, Tests, Tooling. Do not read the big docs in full.
> **Token rule:** copy patterns from the files named below; don't explore the codebase widely; don't re-read this plan's facts.

## Facts already checked (don't re-derive)

- Day system exists (DL-506): `StorySystemsHost.CurrentDay` / `SetDay` / `BeginNewDay`; day-only NPCs go under a parent with
  `NPC/DayVisibility` (see `Day2NPCs` in `Scenes/Test/BaoEvent_Test.unity`). Dev Panel F1 has "Set day 1/2/3".
- Day 2 = template for NPC skeletons: `NPC/NpcIds.cs` (Day 2 block), `Data/Dialogue/D2_*.json`, `Tests/EditMode/Day2SkeletonTests`.
- Dialogue choice `condition` = **one** story flag only. Investigate spot `effects` can `SetFlag` / `AwardMerit`. Template for an
  NPC with menu + Investigate + topics: `Data/Dialogue/D1_CHUONG.json` + `Data/Investigate/CHUONG.json`.
- `NpcIds.Tan` = `NPC_TAN` exists (Day 1). Flags persist across days.
- **`MeritLedger.DailyMerit` is NOT reset by `BeginNewDay()`** (it is a run total). "Công đức ngày 3" needs a per-day value → decision D4.
- No Day 3 GDD in the repo; the only source is the user's text below. **Never invent names, story beats or flags beyond it.**

## Input from the user (2026-11-25, verbatim content; user decision)

| # | NPC | Role | Content |
|---|---|---|---|
| 15 | Gia Huy | Asks for seat | Kẻ móc túi, mặc quần áo tối màu, tay trái băng gạc, tay phải có hình xăm. Nói đau tay phải nhưng lại băng tay trái. Xuất hiện từ toa khác đi sang để tiếp cận hành khách. |
| 16 | Thiên Bảo | Side, interaction | Đồng bọn Gia Huy, có hình xăm giống hắn, mặc áo khoác, túi lòi ra chiếc ví Gia Huy vừa móc được. |
| 17 | Thiên Ân | Side, interaction | Người bị móc túi, hiền lành, buồn khi xuất hiện và vui hơn nếu được giúp đỡ. Là Developer. Nếu được giúp và đủ Công đức ngày 3, anh kết bạn và giới thiệu cơ hội ứng tuyển tại công ty. |
| 18 | Chị Xuân | Asks for seat | Mẹ của bé Bi, đưa con đi Suối Tiên. Kể rằng ba Bi thường xuyên vắng mặt vì công việc. |
| 19 | Bé Bi | Asks for seat | 5 tuổi, đã biết đi, ngồi cạnh mẹ và cầm bức tranh gia đình ba người. Trên áo ba trong tranh có hình mặt trời. |
| 20 | Anh Dũng | Cameo, interaction | Người đàn ông trung niên, trông mệt mỏi và buồn bã, trên áo có huy hiệu mặt trời. Thực ra là ba của Bi, thường xuyên bận công việc nên ít có thời gian đi chơi với gia đình. |

**Xuân – Bi – Dũng:** (1) Bi cầm tranh ba, mẹ, mình; áo ba có hình mặt trời. (2) Chỉ hỏi Bi về hình mặt trời **sau khi Investigate**
chi tiết này; Bi tiết lộ đó là huy hiệu mình tặng ba. (3) Dũng ở vị trí khác trên tàu; phải Investigate Dũng mới thấy huy hiệu và
nhận ra liên hệ với Bi. (4) Sau khi xác định anh là ba của Bi, người chơi có thể nói hai mẹ con cũng trên tàu và khuyên anh.
(5) Nếu thành công, Dũng lập tức xin nghỉ việc để đi Suối Tiên cùng hai mẹ con.

**Móc túi:** Gia Huy và Thiên Bảo phối hợp móc túi. Hình xăm giống nhau = dấu hiệu liên kết. Ví trong túi Thiên Bảo là của Thiên Ân.
Người chơi có thể điều tra, bảo vệ Thiên Ân và tố cáo hai tên trộm. Tân đứng ra làm chứng, củng cố lời tố cáo.

User answers: scope = skeleton + both stories; dialogue text `[PLACEHOLDER]` (user rewrites later); Tân's role, Thiên Ân's
threshold and Merit values = Sonnet proposes as **PROPOSED, configurable**, recorded in OPEN_QUESTIONS.

## Phase A: Day 3 skeleton (low risk; copy DL-506)

1. `NpcIds` Day 3 block: `NPC_GIA_HUY`, `NPC_THIEN_BAO`, `NPC_THIEN_AN`, `NPC_CHI_XUAN`, `NPC_BE_BI`, `NPC_ANH_DUNG` (PROPOSED).
2. `Data/Dialogue/D3_<NPC>.json`: one `[PLACEHOLDER]` `NVC (nghĩ)` line each, from the table only.
3. Scene (Editor via MCP, Unity open): `Day3NPCs` parent + `DayVisibility` (day 3) + 6 `NpcActor` children (x like Day 2; Xuân and
   Bi next to each other, Dũng far away per beat 3); register dialogues where Day 2 did. Save scene, check Git diff.
4. Tests: `Day3SkeletonTests` (copy `Day2SkeletonTests`). Run it + full EditMode. Report; ask the Phase B decisions below.

## Phase B: decisions to present BEFORE coding (one question round, with these recommendations)

| # | Decision | Recommendation (PROPOSED) |
|---|---|---|
| D1 | Clue → unlock mechanism | Investigate spot `effects: SetFlag`; dialogue choices use that flag as `condition` (no new code) |
| D2 | Clues that need 2+ flags (accusation = tattoo on both + wallet) | Small `Day3StoryRules` class (plain C#, built by host) listening to `StoryState.FlagChanged`, sets a derived flag (e.g. `D3_THIEVES_LINKED`) when all clues are set |
| D3 | Tân's role | Tân not shown on day 3; after a successful accusation one `[PLACEHOLDER]` testimony line from Tân inside the accusation dialogue (no movement/scene work). Alt: Tân visible on day 3 as a normal NPC |
| D4 | "Công đức ngày 3" | Add `MeritLedger` day-start snapshot: `DayMerit = DailyMerit − meritAtDayStart`, snapshot in `BeginNewDay()`/`SetDay()`. Touches `IMeritLedger` → check SHARED_INTERFACES; if frozen, compute in host instead |
| D5 | Thiên Ân referral threshold | `EventConfig`/`MeritConfig` field, value **3** (BASELINE FOR TESTING); checked by D2 rules → flag `D3_THIEN_AN_REFERRAL_OK` used as choice condition |
| D6 | Merit values | Correct accusation +2, wrong/early accusation 0 (no proof needed), helping Thiên Ân +1, Dũng convinced +2 (all in `MeritConfig.asset`) |
| D7 | Seat requests (Gia Huy, Xuân, Bi) | Reuse `SeatRequestRule.PlayerCarIsFull` + existing request flow pattern; Xuân & Bi = one request (mother + child). Gia Huy's request = trap (giving the seat lets him near passengers?) → **ask the user**, don't guess |
| D8 | Day 3 seat layout | Keep current layout (no `SeatSetup_Day3`) until the user gives one |

## Phase C: Story "Xuân – Bi – Dũng" (after D1–D8 approved)

Flags (add to `StoryFlags` + catalog test): `D3_SUN_ON_DRAWING` (Investigate Bi's drawing), `D3_BI_BADGE_GIFT` (asked Bi),
`D3_DUNG_BADGE_SEEN` (Investigate Dũng), `D3_DUNG_IS_BI_FATHER` (derived: gift + badge seen, D2), `D3_DUNG_CONVINCED`.
- `Data/Investigate/BE_BI.json` (spot: tranh / mặt trời), `ANH_DUNG.json` (spot: huy hiệu mặt trời).
- `D3_BE_BI.json`: menu + "Hình mặt trời này là gì?" (condition `D3_SUN_ON_DRAWING`) → sets `D3_BI_BADGE_GIFT`. `D3_CHI_XUAN.json`:
  talk about Bi's father often away. `D3_ANH_DUNG.json`: topic "Vợ con anh cũng đang trên tàu" (condition `D3_DUNG_IS_BI_FATHER`)
  → advice choice → `D3_DUNG_CONVINCED` + Merit; ending line: Dũng xin nghỉ việc, đi Suối Tiên với hai mẹ con. Every menu: Investigate + "Mà thôi."
- Optional visual (ask first): Dũng walks to Xuân/Bi after convinced via `INpcMover.MoveTo`.
- Tests: dialogue load + flag gating (EditMode, like Day 2 / Chương tests); derived-flag rule test.

## Phase D: Story "Móc túi" (separate session)

Flags: `D3_HUY_BANDAGE_MISMATCH` (Investigate Gia Huy: băng tay trái + lời nói đau tay phải), `D3_HUY_TATTOO`, `D3_BAO_TATTOO`,
`D3_BAO_WALLET` (Investigate Thiên Bảo: ví lòi ra), `D3_WALLET_IS_AN` (talk to Thiên Ân: lost wallet), `D3_THIEVES_LINKED` (derived),
`D3_THIEVES_ACCUSED`, `D3_AN_HELPED`, `D3_THIEN_AN_REFERRAL_OK` (derived, D5).
- Investigate JSON for Gia Huy, Thiên Bảo; dialogues: Thiên Ân sad → after help happier; accusation choice on Thiên Bảo/Gia Huy
  (condition `D3_THIEVES_LINKED`) → Tân testimony line (D3) → `D3_THIEVES_ACCUSED`, `D3_AN_HELPED`, Merit; Thiên Ân: referral
  topic (condition `D3_THIEN_AN_REFERRAL_OK`) = kết bạn + giới thiệu ứng tuyển. Use `openings` (DL-503) for sad vs happy Thiên Ân.
- Gia Huy "comes from another car": PROPOSED = placed at the car edge, `MoveTo` toward passengers at a station; confirm with the user.
- Tests: same as Phase C + D4/D5 threshold test. Full EditMode + PlayMode suite at the end (PlayMode flaky note in DEV_NOTES).

## After each phase (docs, per CLAUDE_WORKFLOW)

DECISION_LOG (one DL row per approved phase), OPEN_QUESTIONS (new ST row for Day 3 follow-ups: final text, Tân, threshold, Merit,
seat layout), DEV_NOTES (one line only if a new pattern, e.g. D2 rules / D4), PROJECT_STATUS snapshot. Manual test steps:
open `Scenes/Test/BaoEvent_Test.unity` → Play → F1 → "Set day 3" → click the NPCs.
