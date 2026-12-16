using UnityEngine;

namespace G91
{
    public class Door : MonoBehaviour
    {
        public int keyIndex = 0;
        public string label = "红门";

        SpriteRenderer sr;
        BoxCollider2D col;
        bool opened;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            col = GetComponent<BoxCollider2D>();
        }

        void Update()
        {
            if (opened) return;
            var gm = GameManager.Instance;
            if (gm != null && gm.HasKey(keyIndex)) Open();
        }

        public void Open()
        {
            opened = true;
            if (col != null) col.enabled = false;
            if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.15f);
        }
    }
}
