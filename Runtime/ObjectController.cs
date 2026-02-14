using System.Collections.Generic;

namespace Tesseract.ObjectPool
{
    public class ObjectController
    {
        public static ObjectController Instance = new ObjectController();

        private static int _key = 1000;
        private Dictionary<int, object> _objs = new Dictionary<int, object>();

        public T GetObjectByKey<T>(int key) where T : class
        {
            _objs.TryGetValue(key, out object ret);
            return ret as T;
        }

        public void Clear()
        {
            _objs.Clear();
        }

        public void RegisterObject(object obj, out int key)
        {
            key = GetNewKey();
            _objs.Add(key, obj);
        }

        public void UnregisterObject(int key)
        {
            _objs.Remove(key);
        }

        public static int GetNewKey()
        {
            if (_key == int.MaxValue)
                _key = 1000;

            _key++;
            return _key;
        }
    }
}
