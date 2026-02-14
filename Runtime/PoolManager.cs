using System.Collections.Generic;
using Tesseract.Core;
using UnityEngine;

namespace Tesseract.ObjectPool
{
    public class PoolManager : Singleton<PoolManager>
    {
        Dictionary<Poolable, Pool> _pool = new Dictionary<Poolable, Pool>();
        Dictionary<string, Pool> _poolByName = new Dictionary<string, Pool>();
        Transform _root;

        protected override void Awake()
        {
            base.Awake();
            _root = transform;
        }

        public void CreatePool(Poolable original, int count = 5)
        {
            Pool pool = new Pool();
            pool.Init(original, count);
            pool.Root.parent = _root;

            _pool.Add(original, pool);
        }

        public void CreatePool(Poolable original, string poolName, int count = 5)
        {
            Pool pool = new Pool();
            pool.Init(original, count, poolName);
            pool.Root.parent = _root;

            _poolByName.Add(poolName, pool);
        }

        public void CreatePool(Poolable original, Transform parent, int count = 5)
        {
            Pool pool = new Pool();
            pool.Init(original, count);
            pool.Root.parent = parent;

            _pool.Add(original, pool);
        }

        public void CreatePool(Poolable original, Transform parent, string poolName, int count = 5)
        {
            Pool pool = new Pool();
            pool.Init(original, count, poolName);
            pool.Root.parent = parent;

            _poolByName.Add(poolName, pool);
        }

        public void ResetPool(Poolable original, int count = 5)
        {
            if (!_pool.TryGetValue(original, out Pool pool))
                return;

            var root = pool.Root;
            var childs = root.GetComponentsInChildren<Poolable>();
            foreach (var p in childs)
            {
                p.shouldDestroy = true;
            }

            pool.ResetPool(original);
        }

        public Poolable Pop(Poolable original, string poolName = null)
        {
            Pool pool;

            if (poolName != null)
            {
                if (!_poolByName.TryGetValue(poolName, out pool))
                {
                    CreatePool(original, poolName);
                    pool = _poolByName[poolName];
                }
            }
            else
            {
                if (!_pool.TryGetValue(original, out pool))
                {
                    CreatePool(original);
                    pool = _pool[original];
                }
            }
            return pool.Pop();
        }

        public Poolable Pop(Poolable original, Transform parent, string poolName = null)
        {
            Pool pool;

            if (poolName != null)
            {
                if (!_poolByName.TryGetValue(poolName, out pool))
                {
                    if (parent == null)
                        CreatePool(original, poolName);
                    else
                        CreatePool(original, parent, poolName);

                    pool = _poolByName[poolName];
                }
            }
            else
            {
                if (!_pool.TryGetValue(original, out pool))
                {
                    if (parent == null)
                        CreatePool(original);
                    else
                        CreatePool(original, parent);

                    pool = _pool[original];
                }
            }

            return pool.Pop();
        }

        public void Clear()
        {
            foreach (Transform child in _root)
                GameObject.Destroy(child.gameObject);

            _pool.Clear();
            _poolByName.Clear();
        }
    }
}
