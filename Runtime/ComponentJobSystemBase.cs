using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.ObjectPool
{
    public abstract class SingletonJobSystemBase<T> : JobSystemBase where T : SingletonJobSystemBase<T>
    {
        public static T Instance { get { return _instance; } }
        private static T _instance;

        public override void OnCreate()
        {
            if (_instance != null)
            {
                Debug.LogError("There is multiple instance");
            }

            _instance = (T)this;
            base.OnCreate();
        }

        public override void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
            base.OnDestroy();
        }
    }

    public abstract class ComponentJobSystemBase<T, U> : SingletonJobSystemBase<T>
        where T : ComponentJobSystemBase<T, U>
    {
        protected Dictionary<int, U> _all = new Dictionary<int, U>();

        public void AddComponent(int key, U data)
        {
            _all.Add(key, data);
        }

        public void RemoveComponent(int key)
        {
            _all.Remove(key);
        }
    }
}
