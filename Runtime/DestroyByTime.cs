using UnityEngine;

namespace Tesseract.ObjectPool
{
    [RequireComponent(typeof(Poolable))]
    public class DestroyByTime : MonoBehaviour
    {
        public float time = 1.0f;
        public float InitTime { get; private set; }

        public float StartTime { get { return m_StartTime; } }
        private float m_StartTime;
        private int _instanceId;

        public void ResetTimer()
        {
            m_StartTime = Time.time;
        }

        private void Awake()
        {
            InitTime = time;
            _instanceId = ObjectController.GetNewKey();
        }

        private void OnEnable()
        {
            m_StartTime = Time.time;
            DestroyByTimeSystem.Instance.AddComponent(_instanceId, this);
        }

        private void OnDisable()
        {
            if (DestroyByTimeSystem.Instance != null)
            {
                DestroyByTimeSystem.Instance.RemoveComponent(_instanceId);
            }
        }
    }
}
