using CongQuaExpress.Dialogue;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using UnityEngine;

namespace CongQuaExpress.NPC
{
    public sealed class ThuPhonePose : MonoBehaviour
    {
        private DialogueRunner _runner;
        private IStoryState _story;
        private SpriteRenderer _body;
        private Sprite _phoneUp;
        private Sprite _phoneDown;
        private AudioSource _audio;
        private string _lastWinNode;

        public void Bind(DialogueRunner runner, IStoryState story, Sprite phoneDown)
        {
            _runner = runner;
            _story = story;
            _body = transform.Find("Body")?.GetComponent<SpriteRenderer>();
            _phoneUp = _body != null ? _body.sprite : null;
            _phoneDown = phoneDown;
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.volume = 0.6f;
        }

        private void LateUpdate()
        {
            if (_runner == null)
            {
                return;
            }

            string node = _runner.CurrentDialogueId == ThuShipperFlow.Win ? _runner.CurrentNode?.Id : null;
            if (_body != null && _phoneDown != null)
            {
                bool lowered = node == "win_1" || node == "win_thanks" || node == "win_intro" || node == "win_9" || node == "win_tease_reply"
                    || _story.Get(StoryFlags.ThuShipperCompleted);
                _body.sprite = lowered ? _phoneDown : _phoneUp;
            }

            if (node == "win_4" && _lastWinNode != node)
            {
                _audio.PlayOneShot(SystemSounds.Clip(SystemSound.ThuDelivery));
            }
            else if (_lastWinNode == "win_4" && node != _lastWinNode)
            {
                _audio.Stop();
            }

            _lastWinNode = node;
        }
    }
}
