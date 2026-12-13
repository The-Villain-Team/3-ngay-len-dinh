using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.Systems
{
    /// <summary>
    /// Two seated NPCs drawn as one picture (user 2026-12-13: Khánh and Minh Anh lean their heads together after the proposal).
    /// While both are seated (<see cref="NpcSeatPose.IsSitting"/>) and the main body shows its plain seated sprite, the main body shows
    /// the couple sprite (pivot on the main character's feet, so it stays on the main seat) and the partner's body is hidden. When either
    /// stands up the main body gets its own sprite back and the partner shows again. Visual only, changes no state.
    /// Runs after <see cref="NpcSeatPose"/> and before <see cref="IdleGestures"/> / <see cref="DialogueActing"/>, so the idle gestures of
    /// the seated sprites never start and a talk shows no single-person expression over the couple.
    /// </summary>
    [DefaultExecutionOrder(180)]
    public sealed class CoupleSeatPose : MonoBehaviour
    {
        private SpriteRenderer _main;
        private NpcSeatPose _mainPose;
        private Sprite _couple;
        private GameObject _partnerBody;
        private NpcSeatPose _partnerPose;

        public static CoupleSeatPose Create(GameObject host, SpriteRenderer main, NpcSeatPose mainPose, Sprite couple, GameObject partnerBody,
            NpcSeatPose partnerPose)
        {
            CoupleSeatPose pose = host.AddComponent<CoupleSeatPose>();
            pose._main = main;
            pose._mainPose = mainPose;
            pose._couple = couple;
            pose._partnerBody = partnerBody;
            pose._partnerPose = partnerPose;
            return pose;
        }

        private void LateUpdate()
        {
            if (_main == null || _mainPose == null || _partnerBody == null || _partnerPose == null || _couple == null)
            {
                return;
            }

            if (_mainPose.IsSitting && _partnerPose.IsSitting)
            {
                if (_main.sprite == _mainPose.SitSprite)
                {
                    _main.sprite = _couple;
                }

                if (_partnerBody.activeSelf)
                {
                    _partnerBody.SetActive(false);
                }

                return;
            }

            Show();
        }

        private void OnDisable() => Show();

        private void Show()
        {
            if (_main != null && _mainPose != null && _main.sprite == _couple)
            {
                _main.sprite = _mainPose.IsSitting ? _mainPose.SitSprite : _mainPose.StandSprite;
            }

            if (_partnerBody != null && !_partnerBody.activeSelf)
            {
                _partnerBody.SetActive(true);
            }
        }
    }
}
