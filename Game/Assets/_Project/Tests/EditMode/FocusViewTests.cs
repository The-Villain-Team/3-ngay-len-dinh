using System.Collections.Generic;
using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.Dialogue;
using CongQuaExpress.Interaction;
using CongQuaExpress.NPC;
using CongQuaExpress.Systems;
using CongQuaExpress.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-31 Focus View (the separate, full-screen Investigate screen) with the real prefab (FocusView with its own Thought UI), the
    /// <see cref="InvestigateStage"/> (isolated NPC copy and stage camera), the real Investigate session and Báo's real spot data (P1-32):
    /// spot highlights from the data on the enlarged NPC, press-and-hold, cancel on release or leaving the spot, result info line and thought,
    /// holds ignored while a thought is open, ESC order (thought first, then leave), first-use tutorial, stage shown and cleaned up.
    /// Pointer input is fed through <see cref="FocusView.HandlePointer"/> / <see cref="FocusView.HandleCancel"/> (what <c>Update</c> calls).
    /// </summary>
    public sealed class FocusViewTests
    {
        private const string Watch = "BAO_WATCH";
        private const string Outfit = "BAO_OUTFIT";
        private static readonly NpcId Bao = new NpcId(NpcIds.Bao);
        private static readonly Vector3 StagePosition = new Vector3(0f, -1000f, 0f);

        private readonly List<Object> _created = new List<Object>();
        private TuningConfig _tuning;
        private GameState _gameState;
        private InvestigateSession _session;
        private InvestigateStage _stage;
        private Camera _stageCamera;
        private GameObject _actor;
        private FocusView _view;
        private ThoughtView _thought;
        private float _hold;
        private InvestigateVisual[] _prefabVisuals;

        [SetUp]
        public void SetUp()
        {
            _tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>("Assets/_Project/Data/TuningConfig.asset");
            _hold = _tuning.Investigate.SpotHoldSeconds.Value;
            InvestigateSet set = SpotSetLoader.CreateDefault().Load(
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Data/Investigate/BAO.json").text, "BAO", out IReadOnlyList<DialogueIssue> _);

            _actor = CreateActor();
            _stage = CreateStage();

            var canvasObject = new GameObject("Test Canvas", typeof(Canvas));
            _created.Add(canvasObject);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/FocusView.prefab");
            GameObject instance = Object.Instantiate(asset, canvasObject.transform);
            _created.Add(instance);
            _view = instance.GetComponent<FocusView>();

            // These tests cover the greybox window path: drop the prefab's graphic B videos (covered by the Video_ tests).
            _prefabVisuals = ReadVisuals(_view);
            SetVisuals(_view);
            var thoughtAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/ThoughtPanel.prefab");
            GameObject thoughtInstance = Object.Instantiate(thoughtAsset, canvasObject.transform);
            _created.Add(thoughtInstance);
            _thought = thoughtInstance.GetComponent<ThoughtView>();
            _thought.Hide();

            var mover = new NpcMover(() => 2f);
            mover.Register(Bao, _actor.transform.position, true);
            _gameState = new GameState(new InputLock());
            _session = new InvestigateSession(new[] { set }, _gameState, new StoryState(), new CameraOverrideStack(), mover, _tuning.Investigate);
            _view.Bind(_session, new[] { set }, _stage, _thought);
        }

        [TearDown]
        public void TearDown()
        {
            _session.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        // ---------- Inspection window (DL-486) ----------

        [Test]
        public void Start_ShowsTheWindow_WithOnlyACopyOfTheNpc_RenderedIntoItsPicture()
        {
            Assert.That(_stageCamera.enabled, Is.False);

            _session.Start(Bao);

            Assert.That(_view.IsShowing, Is.True);
            Assert.That(_stage.IsShowing, Is.True);
            Assert.That(_stageCamera.enabled, Is.True);
            Assert.That(_stage.Texture, Is.Not.Null);
            Assert.That(_stageCamera.targetTexture, Is.SameAs(_stage.Texture), "the stage renders into a picture, not over the screen");
            Assert.That(Find<RawImage>("NpcView").texture, Is.SameAs(_stage.Texture), "the picture is shown inside the window");
            SpriteRenderer[] copies = _stage.GetComponentsInChildren<SpriteRenderer>();
            Assert.That(copies.Length, Is.EqualTo(2), "body and watch marker copied; the hidden hover outline is not");
            Assert.That(_stage.GetComponentsInChildren<Collider2D>(), Is.Empty, "a visual copy only");
            Assert.That(_actor.transform.position, Is.EqualTo(new Vector3(13.6f, 0f, 0f)), "the real NPC stays in the train");
        }

        [Test]
        public void Window_IsCentred_OverADarkenedBackdrop_WithTheNpcPictureInsideIt()
        {
            _session.Start(Bao);

            var window = Find<RectTransform>("Window");
            Assert.That(window.anchorMin, Is.EqualTo(new Vector2(0.5f, 0.5f)));
            Assert.That(window.anchorMax, Is.EqualTo(new Vector2(0.5f, 0.5f)));
            Assert.That(window.anchoredPosition, Is.EqualTo(Vector2.zero), "centred on the screen");
            var picture = Find<RectTransform>("NpcView");
            Assert.That(picture.IsChildOf(window), Is.True);

            var backdrop = Find<RawImage>("Backdrop");
            var dim = Find<Image>("Dim");
            Assert.That(backdrop.transform.GetSiblingIndex(), Is.LessThan(window.GetSiblingIndex()), "the blurred train is behind the window");
            Assert.That(dim.color.a, Is.GreaterThan(0f), "the background is darkened");
            Assert.That(dim.raycastTarget || backdrop.raycastTarget, Is.False, "the backdrop does not block the spots");
            Assert.That(_view.HasBlurredBackdrop, Is.False, "the blurred snapshot is taken at the end of a Play Mode frame only");
        }

        [Test]
        public void Stage_FramesTheNpcLarge_InThePicture()
        {
            _session.Start(Bao);

            float fraction = _tuning.Investigate.StageNpcHeightFraction.Value;
            Assert.That(_stageCamera.orthographicSize, Is.EqualTo(3.3f / 2f / fraction).Within(1e-3f), "NPC height = configured share of the picture");
            // The stage frames the bounds of all copied sprites (body + watch marker, which sticks out on the right).
            SpriteRenderer[] copies = _stage.GetComponentsInChildren<SpriteRenderer>();
            Bounds bounds = copies[0].bounds;
            foreach (SpriteRenderer copy in copies)
            {
                bounds.Encapsulate(copy.bounds);
            }

            Vector3 npcCenter = _stageCamera.WorldToViewportPoint(bounds.center);
            Assert.That(npcCenter.x, Is.EqualTo(_tuning.Investigate.StageNpcScreenX.Value).Within(1e-3f));
            Assert.That(npcCenter.y, Is.EqualTo(0.5f).Within(1e-3f));
        }

        [Test]
        public void Exit_HidesTheStage_AndRemovesTheCopy()
        {
            _session.Start(Bao);
            _session.Exit();

            Assert.That(_stage.IsShowing, Is.False);
            Assert.That(_stageCamera.enabled, Is.False);
            Assert.That(_stage.Texture, Is.Null);
            Assert.That(_stageCamera.targetTexture, Is.Null);
            Assert.That(_stage.GetComponentsInChildren<SpriteRenderer>(), Is.Empty);
            Assert.That(_view.IsShowing, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
        }

        [Test]
        public void Start_ShowsOneHighlightPerSpot_TheTutorial_AndTheAttemptCounter()
        {
            _session.Start(Bao);

            Assert.That(_view.SpotWidgetCount, Is.EqualTo(3));
            Assert.That(_view.IsTutorialShowing, Is.True, "first Investigate session of the run (DL-477)");
            Assert.That(_view.AttemptsText, Is.EqualTo("Lượt điều tra còn lại hôm nay: 5"));
            Assert.That(_view.InfoText, Is.Empty);
        }

        [Test]
        public void Tutorial_IsShownOnlyInTheFirstSession()
        {
            _session.Start(Bao);
            _session.Exit();
            _session.Start(Bao);

            Assert.That(_view.IsTutorialShowing, Is.False);
        }

        [Test]
        public void SpotRects_FollowTheDataRegions_InsideTheNpcPicture()
        {
            _session.Start(Bao);
            Rect outfit = _view.GetSpotScreenRect(Outfit).Value;
            Rect watch = _view.GetSpotScreenRect(Watch).Value;
            Rect picture = _view.NpcViewScreenRect;

            Vector3 viewport = _stageCamera.WorldToViewportPoint(StagePosition + new Vector3(0.3f, 1.3f, 0f));
            Vector2 expected = picture.min + Vector2.Scale(viewport, picture.size);
            Assert.That(watch.xMin, Is.EqualTo(expected.x).Within(0.01f), "region x 0.3 from the NPC's feet, through the stage camera");
            Assert.That(watch.yMin, Is.EqualTo(expected.y).Within(0.01f));
            Assert.That(watch.xMin, Is.GreaterThan(outfit.xMax));
            foreach (Rect spot in new[] { outfit, watch, _view.GetSpotScreenRect("BAO_FACE_TAPE").Value })
            {
                Assert.That(picture.Contains(spot.min) && picture.Contains(spot.max), Is.True, "every spot lies on the NPC picture");
            }
        }

        // ---------- Hold ----------

        [Test]
        public void PressOnASpot_StartsItsHold_PressOutsideDoesNothing()
        {
            _session.Start(Bao);

            _view.HandlePointer(new Vector2(-1000f, -1000f), true, true);
            Assert.That(_session.HeldSpotId, Is.Null);

            _view.HandlePointer(Center(Watch), true, true);
            Assert.That(_session.HeldSpotId, Is.EqualTo(Watch));
        }

        [Test]
        public void PointerOverASpot_HighlightsIt_WithoutStartingAHold()
        {
            _session.Start(Bao);

            _view.HandlePointer(Center(Watch), false, false);
            Assert.That(_view.HoveredSpotId, Is.EqualTo(Watch));
            Assert.That(_session.HeldSpotId, Is.Null);

            _view.HandlePointer(new Vector2(-1000f, -1000f), false, false);
            Assert.That(_view.HoveredSpotId, Is.Null);
        }

        [Test]
        public void Release_OrLeavingTheSpot_CancelsTheHold()
        {
            _session.Start(Bao);
            _view.HandlePointer(Center(Watch), true, true);
            _view.HandlePointer(Center(Watch), false, false);
            Assert.That(_session.HeldSpotId, Is.Null, "release cancels");

            _view.HandlePointer(Center(Outfit), true, true);
            _session.Tick(_hold * 0.5f);
            _view.HandlePointer(Center(Watch), false, true);
            Assert.That(_session.HeldSpotId, Is.Null, "moving off the held spot cancels");
            Assert.That(_session.GetSpotState(Outfit), Is.EqualTo(SpotState.Available));
            Assert.That(_session.RemainingAttempts, Is.EqualTo(5), "INT-09: a cancelled hold uses no attempt");
        }

        [Test]
        public void LeftClickOutside_LeavesInvestigate_OnRelease()
        {
            _session.Start(Bao);
            Vector2 outside = new Vector2(-1000f, -1000f);

            _view.HandlePointer(outside, true, true);
            Assert.That(_session.IsActive, Is.True, "the press alone does not leave");

            _view.HandlePointer(outside, false, false);
            Assert.That(_session.IsActive, Is.False, "the release outside leaves Investigate");
        }

        [Test]
        public void PressOutside_ReleaseOnTheNpc_StaysInInvestigate()
        {
            _session.Start(Bao);
            _view.HandlePointer(new Vector2(-1000f, -1000f), true, true);
            _view.HandlePointer(Center(Watch), false, false);

            Assert.That(_session.IsActive, Is.True);
        }

        [Test]
        public void SecondPress_WhileHolding_DoesNotStartAnotherHold()
        {
            _session.Start(Bao);
            _view.HandlePointer(Center(Outfit), true, true);
            _view.HandlePointer(Center(Outfit), true, true);

            Assert.That(_session.HeldSpotId, Is.EqualTo(Outfit));
        }

        // ---------- Results ----------

        [Test]
        public void ClueResult_ShowsTheInfoLine_AndTheThought_AndUsesOneAttempt()
        {
            _session.Start(Bao);
            Hold(Watch);

            Assert.That(_view.InfoText, Is.EqualTo("300m trong ngày hôm nay."));
            Assert.That(_thought.IsShowing, Is.True);
            Assert.That(_thought.CurrentText, Is.EqualTo("Oh sh... Chưa được 1/10 những gì anh ta kể."));
            Assert.That(_view.AttemptsText, Is.EqualTo("Lượt điều tra còn lại hôm nay: 4"));
        }

        [Test]
        public void NeutralResult_ShowsItsThought_NoInfoLine_AndTheCounterDrops()
        {
            _session.Start(Bao);
            Hold(Outfit);

            Assert.That(_view.InfoText, Is.Empty);
            Assert.That(_thought.CurrentText, Is.EqualTo("Quần áo của anh ta khá đẹp đấy chứ."));
            Assert.That(_view.AttemptsText, Is.EqualTo("Lượt điều tra còn lại hôm nay: 4"));
        }

        [Test]
        public void DailyBudgetUsedUp_TheCounterSaysSo_AndEverySpotIsGreyedOut()
        {
            _session.Start(Bao);
            while (!_session.Budget.IsExhausted)
            {
                _session.Budget.TryConsume(); // the day's investigations were used on other NPCs (DL-495)
            }

            Assert.That(_view.AttemptsText, Is.EqualTo("Đã hết lượt điều tra hôm nay"));
            Assert.That(_session.SpotIds.Any(_session.CanInvestigate), Is.False);
            _view.HandlePointer(Center(Watch), true, true);
            Assert.That(_session.HeldSpotId, Is.Null, "a press on a spot does nothing");
        }

        [Test]
        public void NoSideColumn_TheNpcPictureFillsMostOfTheWindow_AndThoughtsUseTheNormalThoughtUi()
        {
            _session.Start(Bao);
            Hold(Watch);

            RectTransform window = Panel(_view.transform, "Window");
            RectTransform picture = Panel(_view.transform, "NpcView");
            Assert.That(picture.anchoredPosition.x, Is.EqualTo(0f), "centred: no right-hand column");
            Assert.That(picture.sizeDelta.x * picture.sizeDelta.y, Is.GreaterThan(0.75f * window.sizeDelta.x * window.sizeDelta.y),
                "the NPC picture takes most of the window");
            Assert.That(_view.GetComponentsInChildren<ThoughtView>(true), Is.Empty, "the Investigate window has no thought panel of its own");
            Assert.That(_thought.IsShowing, Is.True, "the normal Thought UI shows the result thought");
        }

        [Test]
        public void WhileAThoughtIsOpen_PressesAreIgnored()
        {
            _session.Start(Bao);
            Hold(Outfit);
            Assert.That(_thought.IsShowing, Is.True);

            _view.HandlePointer(Center(Watch), true, true);

            Assert.That(_session.HeldSpotId, Is.Null);
        }

        [Test]
        public void Escape_ClosesTheThoughtFirst_ThenLeavesInvestigate()
        {
            _session.Start(Bao);
            Hold(Watch);

            _view.HandleCancel();
            Assert.That(_thought.IsShowing, Is.False);
            Assert.That(_session.IsActive, Is.True, "ESC closed only the thought");
            Assert.That(_stage.IsShowing, Is.True);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.FocusView));

            _view.HandleCancel();
            Assert.That(_session.IsActive, Is.False);
            Assert.That(_view.IsShowing, Is.False);
            Assert.That(_stage.IsShowing, Is.False);
            Assert.That(_gameState.CurrentMode, Is.EqualTo(GameMode.Gameplay));
            Assert.That(_gameState.InputLock.IsLocked, Is.False);
        }

        [Test]
        public void InvestigatedSpot_CannotBeHeldAgain_FromTheView()
        {
            _session.Start(Bao);
            Hold(Watch);
            _view.HandleCancel();

            _view.HandlePointer(Center(Watch), true, true);

            Assert.That(_session.HeldSpotId, Is.Null);
            Assert.That(_session.GetSpotState(Watch), Is.EqualTo(SpotState.Investigated));
        }

        [Test]
        public void LeavingWhileTheViewsThoughtIsOpen_HidesIt()
        {
            _session.Start(Bao);
            Hold(Outfit);

            _session.Exit();

            Assert.That(_thought.IsShowing, Is.False);
            Assert.That(_view.IsShowing, Is.False);
        }

        // ---------- Helpers ----------

        private void Hold(string spot)
        {
            _view.HandlePointer(Center(spot), true, true);
            Assert.That(_session.HeldSpotId, Is.EqualTo(spot));
            _session.Tick(_hold);
        }

        private Vector2 Center(string spot) => _view.GetSpotScreenRect(spot).Value.center;

        private T Find<T>(string name) where T : Component
        {
            foreach (T component in _view.GetComponentsInChildren<T>(true))
            {
                if (component.name == name)
                {
                    return component;
                }
            }

            Assert.Fail("No " + name + " in the Focus View");
            return null;
        }

        private static RectTransform Panel(Transform root, string name)
        {
            foreach (RectTransform rect in root.GetComponentsInChildren<RectTransform>(true))
            {
                if (rect.name == name)
                {
                    return rect;
                }
            }

            Assert.Fail("No " + name + " under " + root.name);
            return null;
        }

        /// <summary>A greybox NPC like the scene's: root at the feet, body 0.8 × 3.3, a watch marker, a hidden hover outline, a collider.</summary>
        private GameObject CreateActor()
        {
            var texture = new Texture2D(1, 1);
            _created.Add(texture);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            _created.Add(sprite);

            var actor = new GameObject("NPC_BAO (test)");
            _created.Add(actor);
            actor.transform.position = new Vector3(13.6f, 0f, 0f);
            actor.AddComponent<BoxCollider2D>();
            var npc = actor.AddComponent<NpcActor>();
            var serialized = new SerializedObject(npc);
            serialized.FindProperty("_npcId").stringValue = NpcIds.Bao;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AddSprite(actor.transform, "Body", sprite, new Vector3(0f, 1.65f, 0f), new Vector3(0.8f, 3.3f, 1f), true);
            AddSprite(actor.transform, "Watch", sprite, new Vector3(0.45f, 1.42f, 0f), new Vector3(0.18f, 0.14f, 1f), true);
            AddSprite(actor.transform, "HoverOutline", sprite, new Vector3(0f, 1.65f, 0f), new Vector3(1f, 3.5f, 1f), false);
            return actor;
        }

        private InvestigateStage CreateStage()
        {
            var stageObject = new GameObject("InvestigateStage (test)");
            _created.Add(stageObject);
            stageObject.transform.position = StagePosition;
            var cameraObject = new GameObject("Stage Camera");
            cameraObject.transform.SetParent(stageObject.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 0f, -10f);
            _stageCamera = cameraObject.AddComponent<Camera>();
            var stage = stageObject.AddComponent<InvestigateStage>();
            var serialized = new SerializedObject(stage);
            serialized.FindProperty("_tuning").objectReferenceValue = _tuning;
            serialized.FindProperty("_camera").objectReferenceValue = _stageCamera;
            serialized.FindProperty("_npcAnchor").objectReferenceValue = stageObject.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _stageCamera.enabled = false;
            return stage;
        }

        private static InvestigateVisual[] ReadVisuals(FocusView view)
        {
            SerializedProperty list = new SerializedObject(view).FindProperty("_visuals");
            var visuals = new InvestigateVisual[list.arraySize];
            for (int i = 0; i < visuals.Length; i++)
            {
                visuals[i] = (InvestigateVisual)list.GetArrayElementAtIndex(i).objectReferenceValue;
            }

            return visuals;
        }

        private static void SetVisuals(FocusView view, params InvestigateVisual[] visuals)
        {
            var serialized = new SerializedObject(view);
            SerializedProperty list = serialized.FindProperty("_visuals");
            list.arraySize = visuals.Length;
            for (int i = 0; i < visuals.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = visuals[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- Graphic B video (investigate-video trial) ----------

        [Test]
        public void Video_ThePrefabHasBaosVisual_WithASpotRectForEveryDataSpot()
        {
            InvestigateVisual bao = _prefabVisuals.FirstOrDefault(v => v != null && v.Npc == Bao);
            Assert.That(bao, Is.Not.Null, "FocusView prefab lists Báo's graphic B visual");
            Assert.That(bao.Overview, Is.Not.Null);
            foreach (string spot in new[] { Outfit, Watch, "BAO_FACE_TAPE" })
            {
                Assert.That(bao.TryGetSpotRect(spot, out Rect rect), Is.True, spot);
                Assert.That(rect.xMin >= 0f && rect.yMin >= 0f && rect.xMax <= 1f && rect.yMax <= 1f, Is.True, spot + " inside the picture");
            }

            Assert.That(bao.GetDetail(Watch), Is.Not.Null, "the watch has its detail loop");
        }

        [Test]
        public void Video_WithAVisual_ReplacesTheWindow_AndPlacesSpotsOnThePicture()
        {
            // A copy of Báo's real asset (keeps its overview clip) with known spot rectangles.
            InvestigateVisual visual = Object.Instantiate(_prefabVisuals.First(v => v != null && v.Npc == Bao));
            _created.Add(visual);
            visual.Configure(NpcIds.Bao, 16f / 9f, new Rect(0f, 0.5f, 1f, 0.4f),
                new InvestigateVisual.SpotVisual(Outfit, Rect.MinMaxRect(0.4f, 0.3f, 0.6f, 0.8f)),
                new InvestigateVisual.SpotVisual(Watch, Rect.MinMaxRect(0.62f, 0.45f, 0.66f, 0.5f)),
                new InvestigateVisual.SpotVisual("BAO_FACE_TAPE", Rect.MinMaxRect(0.48f, 0.82f, 0.52f, 0.86f)));
            SetVisuals(_view, visual);

            _session.Start(Bao);

            Assert.That(_view.IsShowing, Is.True);
            Assert.That(_view.IsVideoShowing, Is.True);
            Assert.That(Find<RectTransform>("Window").gameObject.activeSelf, Is.False, "the greybox window is replaced by the video");
            Assert.That(_stageCamera.enabled, Is.False, "no NPC copy is rendered for a video NPC");
            Assert.That(_view.SpotWidgetCount, Is.EqualTo(3));

            Rect picture = Object.FindAnyObjectByType<InvestigateVideoView>().PictureScreenRect;
            Rect watch = _view.GetSpotScreenRect(Watch).Value;
            Rect expected = InvestigateVisual.MapToScreen(Rect.MinMaxRect(0.62f, 0.45f, 0.66f, 0.5f), picture);
            Assert.That(watch.xMin, Is.EqualTo(expected.xMin).Within(0.01f));
            Assert.That(watch.yMax, Is.EqualTo(expected.yMax).Within(0.01f));

            _session.Exit();

            Assert.That(_view.IsVideoShowing, Is.False);
            Assert.That(Find<RectTransform>("Window").gameObject.activeSelf, Is.True, "the window is back for greybox NPCs");
        }

        [Test]
        public void Video_MapToScreen_ScalesANormalizedRectIntoThePicture()
        {
            Rect mapped = InvestigateVisual.MapToScreen(Rect.MinMaxRect(0.25f, 0.5f, 0.75f, 1f), new Rect(100f, 50f, 400f, 200f));

            Assert.That(mapped.xMin, Is.EqualTo(200f).Within(1e-3f));
            Assert.That(mapped.xMax, Is.EqualTo(400f).Within(1e-3f));
            Assert.That(mapped.yMin, Is.EqualTo(150f).Within(1e-3f));
            Assert.That(mapped.yMax, Is.EqualTo(250f).Within(1e-3f));
        }

        private static void AddSprite(Transform parent, string name, Sprite sprite, Vector3 position, Vector3 scale, bool active)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            child.transform.localPosition = position;
            child.transform.localScale = scale;
            child.AddComponent<SpriteRenderer>().sprite = sprite;
            child.SetActive(active);
        }
    }
}
