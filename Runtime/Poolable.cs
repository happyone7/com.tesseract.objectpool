using Tesseract.Core;
using UnityEngine;

namespace Tesseract.ObjectPool
{
    public class Poolable : MonoBehaviour
    {
        public bool IsUsing { get; set; }

        public Pool pool;
        public bool shouldDestroy { get; set; }

        protected virtual void Repool()
        {
            if (shouldDestroy)
            {
                Object.Destroy(gameObject);
                return;
            }

            pool.Push(this);
        }

        public virtual void OnPush()
        {
            gameObject.SetActive(false);
        }

        public virtual void OnPop()
        {
            gameObject.SetActive(true);
        }

        public static void TryPool(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            Poolable poolable = go.GetComponentNoGarbage<Poolable>();
            if (poolable != null && poolable.pool != null)
            {
                poolable.Repool();
                return;
            }
            Object.Destroy(go);
        }

        public static GameObject TryGetPoolable(GameObject original, Transform parent = null, string poolName = null)
        {
            Poolable poolable = original.GetComponentNoGarbage<Poolable>();
            if (poolable != null)
            {
                if (!Singleton<PoolManager>.HasInstance)
                {
                    Debug.LogWarning("[Poolable] PoolManager not available. Falling back to Instantiate.");
                    GameObject fallback = Object.Instantiate(original, parent);
                    fallback.name = original.name;
                    return fallback;
                }

                var manager = PoolManager.Instance;

                if (poolName != null)
                {
                    if (parent == null)
                        return manager.Pop(poolable, poolName).gameObject;
                    else
                        return manager.Pop(poolable, parent, poolName).gameObject;
                }

                if (parent == null)
                    return manager.Pop(poolable).gameObject;
                else
                    return manager.Pop(poolable, parent).gameObject;
            }
            else
            {
                GameObject go = Object.Instantiate(original, parent);
                go.name = original.name;
                return go;
            }
        }

        public static void InitPoolabe(GameObject original, Transform parent = null)
        {
            TryPool(TryGetPoolable(original, parent));
        }
    }
}
