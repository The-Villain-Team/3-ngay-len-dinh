using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CongQuaExpress.EditorTools
{
    /// <summary>
    /// Editor tool (menu Tools/Áp ánh sáng cho nhân vật): gives every character in the open scene the lighting set-up used by the
    /// carriage look, so a new NPC needs one click instead of by-hand settings. Safe to run again (it only adds what is missing).
    /// A "character" is any GameObject with a child SpriteRenderer called "Body" that is not a seat (no "SeatAnchor" child).
    /// For each it: switches Body to Sprite-Lit-Default, adds a ShadowCaster2D (casts onto Environment + Default only, so
    /// people never shade each other) shaped like the figure (see <see cref="ShadowOutline"/>), and adds a "ContactShadow"
    /// ellipse under the feet. Run it again after swapping a character's sprite so the outline follows the new art.
    /// New scenes still need <c>Prefabs/Train/LightingRig</c> and Post Processing enabled on the Main Camera.
    /// </summary>
    public static class ApplyCharacterLighting
    {
        private const string LightDir = "Assets/_Project/Frontend/LightingFX/Lights/";
        private const string LitMaterial = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";
        private const string UnlitMaterial = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        [MenuItem("Tools/Áp ánh sáng cho nhân vật")]
        public static void Apply()
        {
            var lit = AssetDatabase.LoadAssetAtPath<Material>(LitMaterial);
            var unlit = AssetDatabase.LoadAssetAtPath<Material>(UnlitMaterial);
            var contact = AssetDatabase.LoadAssetAtPath<Sprite>(LightDir + "LGT_ContactShadow.png");
            if (lit == null || unlit == null || contact == null)
            {
                Debug.LogError("[ApplyCharacterLighting] Missing material or LGT_ContactShadow sprite.");
                return;
            }

            int changed = 0, total = 0;
            foreach (var body in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include))
            {
                Transform character = body.transform.parent;
                if (body.name != "Body" || character == null || character.Find("SeatAnchor") != null) continue;
                if (!body.gameObject.scene.IsValid() || EditorUtility.IsPersistent(body)) continue;
                total++;
                if (Process(body, character, lit, unlit, contact)) changed++;
            }

            if (changed > 0) EditorSceneManager.MarkAllScenesDirty();
            Debug.Log($"[ApplyCharacterLighting] {total} character(s) found, {changed} updated. Save the scene (Ctrl+S) and check it in Play Mode.");
        }

        private static bool Process(SpriteRenderer body, Transform character, Material lit, Material unlit, Sprite contact)
        {
            bool changed = false;
            Undo.RegisterFullObjectHierarchyUndo(character.gameObject, "Apply character lighting");

            if (body.sharedMaterial != lit)
            {
                body.sharedMaterial = lit;
                changed = true;
            }

            var caster = body.GetComponent<ShadowCaster2D>();
            if (caster == null)
            {
                caster = body.gameObject.AddComponent<ShadowCaster2D>();
                changed = true;
            }

            caster.castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
            caster.alphaCutoff = 0.3f;
            var so = new SerializedObject(caster);
            Vector2[] outline = ShadowOutline(body.sprite);
            changed |= SetShape(so, outline);

            var layers = so.FindProperty("m_ApplyToSortingLayers");
            layers.arraySize = 2;
            layers.GetArrayElementAtIndex(0).intValue = SortingLayer.NameToID("Environment");
            layers.GetArrayElementAtIndex(1).intValue = SortingLayer.NameToID("Default");
            so.ApplyModifiedPropertiesWithoutUndo();

            if (character.Find("ContactShadow") == null)
            {
                var go = new GameObject("ContactShadow");
                go.transform.SetParent(character, false);
                Bounds b = body.bounds;
                float sx = b.size.x * 0.54f;
                go.transform.position = new Vector3(b.center.x, b.min.y + 0.03f, character.position.z);
                go.transform.localScale = new Vector3(sx, sx * 0.667f, 1f);
                var r = go.AddComponent<SpriteRenderer>();
                r.sprite = contact;
                r.sharedMaterial = unlit;
                r.color = new Color(0.16f, 0.15f, 0.36f, 0.5f);
                r.sortingLayerID = body.sortingLayerID;
                r.sortingOrder = body.sortingOrder - 1;
                changed = true;
            }

            return changed;
        }

        /// <summary>
        /// The silhouette to cast a shadow with, in the sprite's local units, or null to let the caster read the sprite itself.
        /// With a FullRect sprite mesh the caster's sprite source (ShapeProvider) gives the whole RECTANGLE of the image, so a
        /// FullRect sprite (every *_Stand, kept FullRect for Investigate sizing) gets a fixed outline from its physics shape
        /// (Unity traces it from the alpha). A Tight sprite (Player, whose sprite changes per walk frame) returns null: the
        /// provider then follows whichever frame is shown.
        /// </summary>
        private static Vector2[] ShadowOutline(Sprite sprite)
        {
            if (sprite == null) return null;
            var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sprite)) as TextureImporter;
            if (importer != null)
            {
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (settings.spriteMeshType == SpriteMeshType.Tight) return null;
            }

            Vector2[] best = null;
            float bestArea = 0f;
            var points = new System.Collections.Generic.List<Vector2>();
            for (int i = 0; i < sprite.GetPhysicsShapeCount(); i++)
            {
                points.Clear();
                sprite.GetPhysicsShape(i, points);
                float area = Mathf.Abs(SignedArea(points));
                if (area > bestArea)
                {
                    bestArea = area;
                    best = points.ToArray();
                }
            }

            return best != null && best.Length >= 3 ? best : null;
        }

        /// <returns>True when the caster's source or outline changed.</returns>
        private static bool SetShape(SerializedObject so, Vector2[] outline)
        {
            var source = so.FindProperty("m_ShadowCastingSource");
            string wanted = outline == null ? "ShapeProvider" : "ShapeEditor";
            int index = System.Array.IndexOf(source.enumNames, wanted);
            bool changed = index >= 0 && source.enumValueIndex != index;
            if (index >= 0) source.enumValueIndex = index;
            if (outline == null) return changed;

            var path = so.FindProperty("m_ShapePath");
            int hash = 17;
            bool same = path.arraySize == outline.Length;
            path.arraySize = outline.Length;
            for (int i = 0; i < outline.Length; i++)
            {
                var p = new Vector3(outline[i].x, outline[i].y, 0f);
                var element = path.GetArrayElementAtIndex(i);
                same &= element.vector3Value == p;
                element.vector3Value = p;
                hash = hash * 31 + p.GetHashCode();
            }

            so.FindProperty("m_ShapePathHash").intValue = hash; // a new hash makes the caster rebuild its shadow mesh
            return changed || !same;
        }

        private static float SignedArea(System.Collections.Generic.List<Vector2> points)
        {
            float area = 0f;
            for (int i = 0, j = points.Count - 1; i < points.Count; j = i++)
            {
                area += (points[j].x + points[i].x) * (points[j].y - points[i].y);
            }

            return area * 0.5f;
        }
    }
}
