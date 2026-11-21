using CongQuaExpress.Core;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// The enlarged NPC of the Investigate window (P1-31, DL-486): a stage placed far outside the train with its own camera, which renders
    /// into a texture that Focus View shows inside its centred window. On <see cref="Show"/> it copies only the visible sprites of the
    /// investigated NPC (a visual copy: no collider, no interaction, the real NPC stays in the train) onto the stage and frames them from
    /// their bounds, so any body shape fits. Only the NPC is in this camera's view. Framing values:
    /// <c>InvestigateConfig.StageNpcHeightFraction</c> and <c>StageNpcScreenX</c> (PROPOSED), relative to the NPC area of the window.
    /// The gameplay camera is not touched; the session's own camera override (P1-30) is restored by the session as before.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InvestigateStage : MonoBehaviour
    {
        [SerializeField] private TuningConfig _tuning;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _npcAnchor;

        private GameObject _copyRoot;
        private RenderTexture _texture;

        /// <summary>The stage camera; Focus View maps spot regions to the window with it (viewport coordinates).</summary>
        public Camera Camera => _camera;

        /// <summary>What the stage camera renders while showing (null when hidden).</summary>
        public RenderTexture Texture => _texture;

        public bool IsShowing => _copyRoot != null;

        /// <summary>World position of the copied NPC's root (its feet), the origin of the spot regions.</summary>
        public bool TryGetAnchor(out Vector2 anchor)
        {
            anchor = _npcAnchor != null ? (Vector2)_npcAnchor.position : (Vector2)transform.position;
            return IsShowing;
        }

        /// <summary>
        /// Copies the NPC's visible sprites onto the stage, frames them for a picture of <paramref name="pixelSize"/> and turns the stage
        /// camera on, rendering into <see cref="Texture"/>.
        /// </summary>
        /// <returns>False when no NPC actor with that ID exists in the scene (logged); the stage stays hidden.</returns>
        public bool Show(NpcId npc, Vector2Int pixelSize)
        {
            Hide();
            if (_camera != null)
            {
                _texture = new RenderTexture(Mathf.Max(64, pixelSize.x), Mathf.Max(64, pixelSize.y), 16) { name = "InvestigateStage" };
                _camera.targetTexture = _texture;
                _camera.aspect = (float)_texture.width / _texture.height;
            }

            NpcActor actor = FindActor(npc);
            if (actor == null)
            {
                Debug.LogWarning($"[InvestigateStage] No NPC actor '{npc}' in the scene; the Investigate screen shows no character.", this);
                return false;
            }

            Transform anchor = _npcAnchor != null ? _npcAnchor : transform;
            _copyRoot = new GameObject("Investigated " + npc);
            _copyRoot.transform.SetParent(anchor, false);
            Transform source = actor.transform;
            var bounds = new Bounds();
            bool hasBounds = false;
            foreach (SpriteRenderer renderer in actor.GetComponentsInChildren<SpriteRenderer>(false))
            {
                if (!renderer.enabled || renderer.sprite == null)
                {
                    continue;
                }

                var copy = new GameObject(renderer.name);
                copy.transform.SetParent(_copyRoot.transform, false);
                copy.transform.localPosition = source.InverseTransformPoint(renderer.transform.position);
                copy.transform.localRotation = Quaternion.Inverse(source.rotation) * renderer.transform.rotation;
                copy.transform.localScale = Divide(renderer.transform.lossyScale, source.lossyScale);
                SpriteRenderer target = copy.AddComponent<SpriteRenderer>();
                target.sprite = renderer.sprite;
                target.color = renderer.color;
                target.flipX = renderer.flipX;
                target.flipY = renderer.flipY;
                target.drawMode = renderer.drawMode;
                target.size = renderer.size;
                target.sortingLayerID = renderer.sortingLayerID;
                target.sortingOrder = renderer.sortingOrder;
                target.sharedMaterial = renderer.sharedMaterial;
                if (hasBounds)
                {
                    bounds.Encapsulate(target.bounds);
                }
                else
                {
                    bounds = target.bounds;
                    hasBounds = true;
                }
            }

            Frame(hasBounds ? bounds : new Bounds(anchor.position + Vector3.up, Vector3.one * 2f));
            if (_camera != null)
            {
                _camera.enabled = true;
            }

            return true;
        }

        public void Hide()
        {
            if (_camera != null)
            {
                _camera.enabled = false;
                _camera.targetTexture = null;
            }

            if (_texture != null)
            {
                _texture.Release();
                if (Application.isPlaying)
                {
                    Destroy(_texture);
                }
                else
                {
                    DestroyImmediate(_texture);
                }

                _texture = null;
            }

            if (_copyRoot == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(_copyRoot);
            }
            else
            {
                DestroyImmediate(_copyRoot); // EditMode tests
            }

            _copyRoot = null;
        }

        private void Awake()
        {
            if (_camera != null)
            {
                _camera.enabled = false;
            }
        }

        private void OnDisable()
        {
            Hide();
        }

        /// <summary>
        /// The NPC fills the configured share of the picture height and stands at the configured horizontal position of the picture.
        /// </summary>
        private void Frame(Bounds npc)
        {
            if (_camera == null)
            {
                return;
            }

            InvestigateConfig config = _tuning != null ? _tuning.Investigate : null;
            float heightFraction = config != null ? config.StageNpcHeightFraction.Value : 0.8f;
            float screenX = config != null ? config.StageNpcScreenX.Value : 0.3f;
            heightFraction = Mathf.Clamp(heightFraction, 0.1f, 1f);
            screenX = Mathf.Clamp01(screenX);

            float size = Mathf.Max(0.1f, npc.extents.y / heightFraction);
            float halfWidth = size * _camera.aspect;
            _camera.orthographic = true;
            _camera.orthographicSize = size;
            // Screen x in [0, 1] → offset of the NPC from the camera centre: (screenX - 0.5) * full width.
            float centerX = npc.center.x - (screenX - 0.5f) * 2f * halfWidth;
            _camera.transform.position = new Vector3(centerX, npc.center.y, _camera.transform.position.z);
        }

        private static NpcActor FindActor(NpcId npc)
        {
            foreach (NpcActor actor in FindObjectsByType<NpcActor>(FindObjectsInactive.Exclude))
            {
                if (actor.Npc == npc)
                {
                    return actor;
                }
            }

            return null;
        }

        private static Vector3 Divide(Vector3 a, Vector3 b) =>
            new Vector3(b.x != 0f ? a.x / b.x : a.x, b.y != 0f ? a.y / b.y : a.y, b.z != 0f ? a.z / b.z : a.z);
    }
}
