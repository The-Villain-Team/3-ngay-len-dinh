using CongQuaExpress.Interaction;
using CongQuaExpress.Systems;
using UnityEngine;

namespace CongQuaExpress.UI
{
    /// <summary>
    /// Greybox of Ánh Dương's sketchbook on the floor (DL-620): a small brown rectangle made in code, on the "Interactable" layer with a
    /// <see cref="DialogueProp"/> that opens <see cref="Day3NotebookFlow.Dialogue"/>. Replace with real art later (size / colour PROPOSED).
    /// </summary>
    public sealed class NotebookPropView : INotebookProp
    {
        public static readonly Vector2 Size = new Vector2(0.55f, 0.18f);
        public static readonly Color Colour = new Color(0.55f, 0.36f, 0.2f);

        private readonly Transform _parent;
        private readonly SpriteRenderer _sortLike;
        private GameObject _notebook;

        /// <param name="sortLike">Its sorting layer / order is used (Ánh Dương's renderer); null = defaults.</param>
        public NotebookPropView(Transform parent, SpriteRenderer sortLike)
        {
            _parent = parent;
            _sortLike = sortLike;
        }

        public GameObject Notebook => _notebook;

        public void Show(Vector2 position)
        {
            if (_notebook == null)
            {
                _notebook = Build();
            }

            _notebook.transform.position = new Vector3(position.x + 0.3f, position.y + Size.y * 0.5f, 0f);
            _notebook.SetActive(true);
        }

        public void Hide()
        {
            if (_notebook != null)
            {
                _notebook.SetActive(false);
            }
        }

        private GameObject Build()
        {
            var go = new GameObject("AnhDuongNotebook (greybox)");
            go.transform.SetParent(_parent, false);
            int layer = LayerMask.NameToLayer("Interactable");
            if (layer >= 0)
            {
                go.layer = layer;
            }

            var texture = new Texture2D(1, 1) { filterMode = FilterMode.Point };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            renderer.color = Colour;
            go.transform.localScale = new Vector3(Size.x, Size.y, 1f);
            if (_sortLike != null)
            {
                renderer.sortingLayerID = _sortLike.sortingLayerID;
                renderer.sortingOrder = _sortLike.sortingOrder + 1;
            }

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.6f, 3f); // a little bigger than the drawing (scaled), easier to click
            go.AddComponent<DialogueProp>().Configure(Day3NotebookFlow.Dialogue.Value);
            return go;
        }
    }
}
