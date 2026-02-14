using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.ObjectPool
{
    public class DestroyByTimeSystem : ComponentJobSystemBase<DestroyByTimeSystem, DestroyByTime>
    {
        // Reusable list to avoid GC allocation every frame
        private readonly List<DestroyByTime> _tempList = new List<DestroyByTime>();

        public override void OnUpdate()
        {
            float currentTime = Time.time;
            _tempList.Clear();
            _tempList.AddRange(_all.Values);

            for (int i = 0; i < _tempList.Count; i++)
            {
                var p = _tempList[i];
                if (p != null && currentTime - p.StartTime > p.time)
                {
                    Poolable.TryPool(p.gameObject);
                }
            }
        }
    }
}
