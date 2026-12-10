using System.Linq;
using CongQuaExpress.Core;
using CongQuaExpress.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>
    /// P1-21 – P1-23 foundations that can be checked without Play Mode: toast timing, the UI configuration section, the Vietnamese
    /// font asset and the prefab wiring.
    /// </summary>
    public sealed class UiFoundationTests
    {
        private const string FontPath = "Assets/_Project/UI/Fonts/LiberationSans-Vietnamese SDF.asset";

        // UI skin font (DL-555): Nunito SemiBold, with ExtraBold / MediumItalic picked through its weight table.
        private const string NunitoPath = "Assets/_Project/Frontend/Typography/FontAssets/FNT_NunitoSemiBold_SDF.asset";
        private const string NunitoBoldPath = "Assets/_Project/Frontend/Typography/FontAssets/FNT_NunitoExtraBold_SDF.asset";
        private const string NunitoItalicPath = "Assets/_Project/Frontend/Typography/FontAssets/FNT_NunitoMediumItalic_SDF.asset";
        private const string TuningPath = "Assets/_Project/Data/TuningConfig.asset";
        private const string PrefabDir = "Assets/_Project/Prefabs/UI/";

        private const string VietnameseLower =
            "aàáảãạăằắẳẵặâầấẩẫậeèéẻẽẹêềếểễệiìíỉĩịoòóỏõọôồốổỗộơờớởỡợuùúủũụưừứửữựyỳýỷỹỵđ";

        // ---------- Toast timing ----------

        [Test]
        public void Toast_IsVisibleForTheDuration_ThenHides()
        {
            var toast = new ToastState();
            toast.Show(1.2f);

            Assert.That(toast.IsVisible, Is.True);
            Assert.That(toast.Tick(1.0f), Is.False);
            Assert.That(toast.IsVisible, Is.True);
            Assert.That(toast.Tick(0.25f), Is.True, "Hides once the duration has passed.");
            Assert.That(toast.IsVisible, Is.False);
            Assert.That(toast.Tick(1f), Is.False);
        }

        [Test]
        public void Toast_NewMessageRestartsTheDuration()
        {
            var toast = new ToastState();
            toast.Show(1f);
            toast.Tick(0.9f);

            toast.Show(1f);
            toast.Tick(0.9f);

            Assert.That(toast.IsVisible, Is.True);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Toast_NonPositiveDuration_IsNotShown(float duration)
        {
            var toast = new ToastState();
            toast.Show(duration);

            Assert.That(toast.IsVisible, Is.False);
        }

        [Test]
        public void TooFarMessage_IsExactlyTheSourceText()
        {
            Assert.That(UiMessages.TooFar, Is.EqualTo("Nhân vật đang ở quá xa."));
        }

        // ---------- Shared configuration (P1-04 UI section) ----------

        [Test]
        public void TuningConfig_HasTheUiSection_WithAProposedToastDuration()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(TuningPath);

            Assert.That(tuning.Ui, Is.Not.Null);
            Assert.That(tuning.Ui.ToastDurationSeconds, Is.GreaterThan(0f));
            Assert.That(tuning.Ui.ToastDurationStatus, Is.EqualTo(ConfigValueStatus.Proposed), "1.2 s is PROPOSED in P1-21.");
            Assert.That(tuning.Merit, Is.Not.Null, "The Merit section is unchanged.");
        }

        // ---------- Vietnamese font ----------

        [TestCase(FontPath)]
        [TestCase(NunitoPath)]
        [TestCase(NunitoBoldPath)]
        [TestCase(NunitoItalicPath)]
        public void VietnameseFont_ContainsEveryVietnameseLetterAndTheGddPunctuation(string fontPath)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
            Assert.That(font, Is.Not.Null);

            string required = VietnameseLower + VietnameseLower.ToUpperInvariant() + "…“”‘’—–«»" + "Nhân vật đang ở quá xa.";
            bool hasAll = font.HasCharacters(required, out uint[] missing, false, false);

            Assert.That(hasAll, Is.True, "Missing: " + string.Join(" ", (missing ?? new uint[0]).Select(c => ((char)c).ToString())));
            Assert.That(font.atlasPopulationMode, Is.EqualTo(TMPro.AtlasPopulationMode.Static), "Static atlas: no glyphs are added at runtime.");
        }

        // ---------- Prefabs ----------

        [Test]
        public void UiRoot_ScalesFrom1920x1080()
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "UiRoot.prefab");
            var scaler = root.GetComponent<CanvasScaler>();

            Assert.That(root.GetComponent<Canvas>().renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize));
            Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(1920, 1080)));
            Assert.That(root.GetComponent<GraphicRaycaster>(), Is.Not.Null);
        }

        [TestCase("DialogueBox", NunitoPath)]
        [TestCase("Toast", NunitoPath)]
        [TestCase("ThoughtPanel", NunitoPath)]
        [TestCase("ConfirmPrompt", NunitoPath)]
        [TestCase("FocusView", NunitoPath)]
        public void ViewPrefabs_UseTheVietnameseFont_AndShowTextLiterally(string prefab, string fontPath)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + prefab + ".prefab");
            TMP_Text[] labels = go.GetComponentsInChildren<TMP_Text>(true);

            Assert.That(labels, Is.Not.Empty);
            foreach (TMP_Text label in labels)
            {
                Assert.That(AssetDatabase.GetAssetPath(label.font), Is.EqualTo(fontPath), label.name);
                Assert.That(label.richText, Is.False, label.name + ": rich text would alter approved text.");
            }
        }

        [Test]
        public void ViewPrefabs_AreFullyWired()
        {
            foreach (string prefab in new[] { "DialogueBox", "Toast", "ThoughtPanel" })
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + prefab + ".prefab");
                MonoBehaviour view = go.GetComponents<MonoBehaviour>().Single(b => b.GetType().Namespace == "CongQuaExpress.UI");
                var serialized = new SerializedObject(view);
                SerializedProperty property = serialized.GetIterator();
                property.NextVisible(true);
                while (property.NextVisible(false))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference)
                    {
                        Assert.That(property.objectReferenceValue, Is.Not.Null, $"{prefab}.{property.name} is not assigned.");
                    }
                }
            }
        }

        [Test]
        public void Toast_DoesNotBlockClicks()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Toast.prefab");

            Assert.That(go.GetComponent<CanvasGroup>().blocksRaycasts, Is.False);
            Assert.That(go.GetComponentsInChildren<Graphic>(true).All(g => !g.raycastTarget), Is.True);
        }
    }
}
