using CongQuaExpress.Interaction;
using CongQuaExpress.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace CongQuaExpress.Tests.EditMode
{
    /// <summary>UI skin (DL-548): kit wiring in the prefabs, choice hover look, hover hint texts.</summary>
    public sealed class UiSkinTests
    {
        private const string PrefabDir = "Assets/_Project/Prefabs/UI/";

        [Test]
        public void ChoiceTemplate_HoverSwapsTheLook_AndExitRestoresIt()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "DialogueBox.prefab");
            GameObject go = Object.Instantiate(prefab);
            try
            {
                Transform template = go.transform.Find("Overlay/Choices/ChoiceTemplate");
                template.gameObject.SetActive(true);
                var skin = template.GetComponent<ChoiceButtonSkin>();
                var image = template.GetComponent<Image>();
                var label = template.GetComponentInChildren<TMP_Text>(true);
                GameObject marker = template.Find("HoverMarker").gameObject;
                Sprite normal = image.sprite;

                skin.OnPointerEnter(null);
                Assert.That(skin.IsHovered, Is.True);
                Assert.That(image.sprite, Is.Not.EqualTo(normal), "Hover background.");
                Assert.That(marker.activeSelf, Is.True);
                Assert.That(label.fontStyle, Is.EqualTo(FontStyles.Bold));

                skin.OnPointerExit(null);
                Assert.That(image.sprite, Is.EqualTo(normal));
                Assert.That(marker.activeSelf, Is.False);
                Assert.That(label.fontStyle, Is.EqualTo(FontStyles.Normal));
                Assert.That(template.localScale, Is.EqualTo(Vector3.one));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void DialogueBox_HasTheSpeakerTag_AndInvestigateArt()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "DialogueBox.prefab");
            var view = new SerializedObject(prefab.GetComponent<DialogueBoxView>());

            var tag = (GameObject)view.FindProperty("_speakerTag").objectReferenceValue;
            Assert.That(tag, Is.Not.Null);
            Assert.That(tag.GetComponentInChildren<TMP_Text>(true).name, Is.EqualTo("Speaker"), "The speaker label sits inside the tag.");
            Assert.That(view.FindProperty("_investigateGlyph").objectReferenceValue, Is.Not.Null);
            Assert.That(view.FindProperty("_investigateButton").objectReferenceValue, Is.Not.Null);
        }

        [Test]
        public void UiRoot_HasTheHoverHint_WiredAndNotBlockingClicks()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "UiRoot.prefab");
            var view = prefab.GetComponentInChildren<InteractPromptView>(true);
            Assert.That(view, Is.Not.Null);

            var so = new SerializedObject(view);
            Assert.That(so.FindProperty("_bubble").objectReferenceValue, Is.Not.Null);
            Assert.That(so.FindProperty("_label").objectReferenceValue, Is.Not.Null);
            foreach (Graphic graphic in view.GetComponentsInChildren<Graphic>(true))
            {
                Assert.That(graphic.raycastTarget, Is.False, graphic.name + " must not catch clicks meant for the world.");
            }
        }

        [Test]
        public void SpriteOutline_CopiesTheSourceSprite_BehindIt_AndHidesTheGreyboxRectangle()
        {
            var parent = new GameObject("npc");
            try
            {
                var body = new GameObject("Body").AddComponent<SpriteRenderer>();
                body.transform.SetParent(parent.transform, false);
                body.transform.localPosition = new Vector3(0f, -0.3f, 0f);
                var texture = new Texture2D(4, 4);
                body.sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0f));
                body.sortingOrder = 40;
                body.flipX = true;

                var outlineGo = new GameObject("HoverOutline");
                outlineGo.transform.SetParent(parent.transform, false);
                var greybox = outlineGo.AddComponent<SpriteRenderer>();
                outlineGo.SetActive(false);
                var outline = outlineGo.AddComponent<SpriteOutline>();
                var so = new SerializedObject(outline);
                so.FindProperty("_source").objectReferenceValue = body;
                so.ApplyModifiedPropertiesWithoutUndo();

                outlineGo.SetActive(true); // HoverHighlight.SetShown(true)
                // Edit Mode does not run OnEnable on plain MonoBehaviours: call it as Play Mode would.
                typeof(SpriteOutline).GetMethod("OnEnable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .Invoke(outline, null);

                Assert.That(greybox.enabled, Is.False);
                SpriteRenderer[] copies = outlineGo.GetComponentsInChildren<SpriteRenderer>();
                Assert.That(copies.Length, Is.EqualTo(9), "8 rim copies + the disabled greybox.");
                foreach (SpriteRenderer copy in copies)
                {
                    if (copy == greybox) continue;
                    Assert.That(copy.sprite, Is.EqualTo(body.sprite));
                    Assert.That(copy.flipX, Is.True);
                    Assert.That(copy.sortingOrder, Is.EqualTo(39), "Just behind the body.");
                }

                Assert.That(outlineGo.transform.localPosition, Is.EqualTo(body.transform.localPosition), "Follows the depth-lane offset.");
                Object.DestroyImmediate(texture);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void HoverHint_TextsPerKind_AreTheProposedOnes()
        {
            var go = new GameObject("prompt", typeof(RectTransform));
            try
            {
                var view = go.AddComponent<InteractPromptView>();
                Assert.That(view.TextFor(InteractableKind.Npc), Is.EqualTo("Nói chuyện"));
                Assert.That(view.TextFor(InteractableKind.Prop), Is.EqualTo("Xem"));
                Assert.That(view.TextFor(InteractableKind.Seat), Is.EqualTo("Ngồi xuống"));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
