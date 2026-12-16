using UnityEngine;

namespace G91
{
    /// 运行时造精灵，不依赖任何美术资源。
    public static class Factory
    {
        static Sprite _square;

        public static Sprite Square()
        {
            if (_square == null)
            {
                _square = Resources.Load<Sprite>("square");
            }
            if (_square == null)
            {
                var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
                var px = new Color[64];
                for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                tex.SetPixels(px);
                tex.Apply();
                tex.filterMode = FilterMode.Point;
                _square = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
            }
            return _square;
        }

        /// 加载 Kenney 素材（16px 像素图，PPU=16）。
        public static Sprite Load(string name)
        {
            Sprite s = Resources.Load<Sprite>("Kenney/" + name);
            return s != null ? s : Square();
        }

        public static GameObject Box(string name, Vector3 pos, Vector2 size, Color color, string layerName, int order = 1)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Square();
            sr.color = color;
            sr.sortingOrder = order;
            if (!string.IsNullOrEmpty(layerName))
            {
                int l = LayerMask.NameToLayer(layerName);
                if (l >= 0) go.layer = l;
            }
            return go;
        }

        public static GameObject Wall(string name, Vector3 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.layer = LayerMask.NameToLayer("Wall");

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Load("wall");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = 1;

            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = size;
            return go;
        }

        public static GameObject Floor(string name, Vector3 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.position = pos;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Load("floor");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.color = color;
            sr.sortingOrder = -10;
            return go;
        }
    }
}
