using UnityEngine;

namespace G91
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smooth = 8f;
        public Vector3 offset = new Vector3(0, 0, -10);

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 want = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, want, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        }
    }
}
