using System.Collections.Generic;

namespace Tesseract.ObjectPool
{
    public abstract class JobSystemBase
    {
        private static List<JobSystemBase> _jobSystems = new List<JobSystemBase>();

        public static void AddSystem(JobSystemBase system)
        {
            _jobSystems.Add(system);
            system.OnCreate();
        }

        public static void ClearSystems()
        {
            foreach (var s in _jobSystems)
            {
                s.OnDestroy();
            }
            _jobSystems.Clear();
        }

        public static void UpdateSystems()
        {
            foreach (var s in _jobSystems)
            {
                s.OnUpdate();
            }
        }

        public abstract void OnUpdate();
        public virtual void OnCreate() { }
        public virtual void OnDestroy() { }
    }
}
