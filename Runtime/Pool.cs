using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.ObjectPool
{
    public class Pool
    {
        public Poolable Original { get; private set; }
        public Transform Root { get; private set; }
        private int _count;
        private Stack<Poolable> _poolStack = new Stack<Poolable>();

        public void Init(Poolable original, int count)
        {
            Original = original;
            Root = new GameObject().transform;
            Root.name = $"{original.name}_Root";
            _count = count;

            for (int i = 0; i < _count; i++)
                Push(Create());
        }

        public void Init(Poolable original, int count, string poolName)
        {
            Original = original;
            Root = new GameObject().transform;
            Root.name = $"{poolName}_Root";
            _count = count;

            for (int i = 0; i < _count; i++)
                Push(Create());
        }

        public void ResetPool(Poolable original)
        {
            Original = original;
            while (_poolStack.Count > 0)
            {
                var poolable = _poolStack.Pop();
                if (poolable != null && poolable.gameObject != null)
                    Object.Destroy(poolable.gameObject);
            }
            _poolStack.Clear();

            for (int i = 0; i < _count; i++)
                Push(Create());
        }

        public void Push(Poolable poolable)
        {
            if (poolable == null)
                return;

            poolable.transform.SetParent(Root);
            poolable.IsUsing = false;
            poolable.OnPush();
            _poolStack.Push(poolable);
        }

        public Poolable Pop()
        {
            Poolable poolable = null;

            // Skip destroyed objects in the stack
            while (_poolStack.Count > 0)
            {
                poolable = _poolStack.Pop();
                if (poolable != null)
                    break;
                poolable = null;
            }

            if (poolable == null)
                poolable = Create();

            poolable.pool = this;
            poolable.IsUsing = true;
            poolable.OnPop();

            return poolable;
        }

        private Poolable Create()
        {
            Poolable go = Object.Instantiate<Poolable>(Original, Root);
            go.name = Original.name;
            return go;
        }
    }
}
