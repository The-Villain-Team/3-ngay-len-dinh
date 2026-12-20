using System.Collections.Generic;
using UnityEngine;

namespace CongQuaExpress.Train
{
    /// <summary>Assemble each stop from the original platform architecture and passenger groups.</summary>
    internal sealed class PlatformDressing
    {
        internal const int LayoutCount = 5;
        private readonly SpriteRenderer _middle;
        private readonly SpriteRenderer _right;
        private readonly GameObject _platform;
        private readonly Transform _emptyLift, _rightEdge;
        private readonly Transform _phone, _seated, _student, _coffee, _tote, _bin;
        private readonly Transform _machine, _bench, _traveller, _umbrella;
        private readonly List<Sprite> _slices = new List<Sprite>();

        // Coordinates below use the 1536 x 660 middle painting, measured from the top left.
        private const float PixelsPerUnit = 280f;

        public PlatformDressing(SpriteRenderer left, SpriteRenderer middle, SpriteRenderer right, Texture2D details)
        {
            _middle = middle;
            _right = right;
            _platform = new GameObject("Platform details");
            _platform.transform.SetParent(middle.transform, false);

            Texture2D art = middle.sprite.texture;
            Add("Roof and signs", Slice(art, 0, 0, 1536, 190), 768, 190);
            Add("Platform edge", Slice(art, 0, 488, 1536, 172), 768, 660);

            // Only mirror the empty elevator above the tactile paving. Keep the original arrows.
            const float rightCenter = 1536 + 858 / 2f;
            _emptyLift = Add("Empty elevator", Slice(left.sprite.texture, 0, 0, 786, 490, 786, 660),
                rightCenter, 490, 858f / 786f);
            _emptyLift.GetComponent<SpriteRenderer>().flipX = true;
            _rightEdge = Add("Right edge", Slice(right.sprite.texture, 0, 488, 858, 172, 858, 660), rightCenter, 660);

            // The source passengers are painted into the middle band. Repeat an unoccupied
            // stretch of railing and put the four pillars back under their original capitals.
            Sprite rail = Slice(art, 734, 345, 180, 145);
            for (int i = 0; i < 8; i++)
                Add("Rail", rail, 96 + i * 192, 490, 193f / 180f, 1f);
            Sprite pillar = Slice(art, 917, 188, 80, 279);
            foreach (int x in new[] { 198, 957, 1334 })
                Add("Column", pillar, x, 467, order: 1);
            Add("Route map", Slice(art, 539, 188, 67, 279), 572.5f, 467, order: 1);

            // Keep the original floor shadows and rail height with each passenger.
            Transform Passenger(string name, int leftX, int rightX, float centerX)
                => Add(name, Slice(art, leftX, 220, rightX - leftX, 268), centerX, 488, order: 2);
            _phone = Passenger("Backpacker with phone", 43, 165, 104);
            _seated = Passenger("Grandmother on bench", 226, 539, 382.5f);
            // Keep the centre of the platform (x = 768) clear of the camera-followed player.
            _student = Passenger("Schoolgirl", 632, 735, 1090);
            _coffee = Passenger("Office worker", 1009, 1112, 1060.5f);
            _tote = Passenger("Woman with tote", 1380, 1505, 1445);
            _bin = Add("Bin", Slice(art, 1230, 350, 77, 120), 1268.5f, 470, order: 2);

            // The four isolated subjects on StationDetails share a 1254 square canvas.
            _machine = Add("Drinks", Slice(details, 160, 76, 322, 475), 0, 0, 0.62f, 0.62f, 2);
            _bench = Add("Bench", Slice(details, 15, 810, 590, 300), 0, 0, 0.56f, 0.56f, 2);
            _umbrella = Add("Umbrella", Slice(details, 800, 90, 235, 464), 0, 0, 0.54f, 0.54f, 3);
            _traveller = Add("Traveller", Slice(details, 790, 685, 270, 480), 0, 0, 0.55f, 0.55f, 3);
        }

        public void Arrange(int station, int day)
        {
            int layout = station < 0 ? 0 : station % LayoutCount;
            _middle.enabled = false;
            // The boy is painted into the right elevator. Only show him at the fourth stop.
            _right.enabled = layout == 3;
            _emptyLift.gameObject.SetActive(layout != 3);
            _rightEdge.gameObject.SetActive(layout != 3);

            _seated.gameObject.SetActive(layout == 0);
            _student.gameObject.SetActive(layout == 0);
            _bin.gameObject.SetActive(layout == 0);
            _phone.gameObject.SetActive(layout == 1);
            _tote.gameObject.SetActive(layout == 3);
            _coffee.gameObject.SetActive(layout == 4);

            _bench.gameObject.SetActive(layout != 0);
            Place(_bench, layout == 3 ? 1148 : 383, 477);
            Place(_machine, layout == 3 ? 380 : 1147, 465);
            _machine.gameObject.SetActive(layout == 1 || layout == 2 || layout == 3);
            _traveller.gameObject.SetActive(layout == 1);
            Place(_traveller, 1450, 484);
            _umbrella.gameObject.SetActive(day == 2 && (layout == 1 || layout == 4));
            Place(_umbrella, layout == 1 ? 456 : 104, 479);
        }

        private Sprite Slice(Texture2D texture, int x, int y, int width, int height,
            int sourceWidth = 1254, int sourceHeight = 1254)
        {
            // Unity may downsample textures for lower quality levels or round to compression blocks.
            float sx = texture.width / (texture == _middle.sprite.texture ? 1536f : sourceWidth);
            float sy = texture.height / (texture == _middle.sprite.texture ? 660f : sourceHeight);
            Rect rect = new Rect(x * sx, texture.height - (y + height) * sy, width * sx, height * sy);
            Sprite sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0f), PixelsPerUnit * sx, 0, SpriteMeshType.FullRect);
            _slices.Add(sprite);
            return sprite;
        }

        private Transform Add(string name, Sprite sprite, float x, float bottom, float sx = 1, float sy = 1, int order = 0)
        {
            var go = new GameObject(name);
            go.layer = _middle.gameObject.layer;
            go.transform.SetParent(_platform.transform, false);
            go.transform.localScale = new Vector3(sx, sy, 1f);
            Place(go.transform, x, bottom);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = _middle.sharedMaterial;
            renderer.sortingLayerID = _middle.sortingLayerID;
            renderer.sortingOrder = _middle.sortingOrder + order;
            return go.transform;
        }

        private static void Place(Transform item, float x, float bottom) =>
            item.localPosition = new Vector3(x - 768, 330 - bottom, 0) / PixelsPerUnit;

        public void Dispose()
        {
            foreach (Sprite sprite in _slices) Object.Destroy(sprite);
        }
    }
}
