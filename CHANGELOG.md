# Changelog

## [1.1.0] - 2026-02-14
### Fixed
- DestroyByTimeSystem: Eliminated per-frame ToArray() GC allocation with reusable list
- DestroyByTimeSystem: Added null check for destroyed components
- ObjectController: Added int.MaxValue overflow protection with key wrap-around
- Pool.Pop: Skip destroyed objects in stack instead of returning null reference
- Pool.ResetPool: Added null check before destroying pooled objects
- PoolManager: Fixed Awake() to properly call base.Awake() instead of hiding Singleton lifecycle
- PoolManager: Removed redundant DontDestroyOnLoad (handled by base Singleton)
- PoolManager: Replaced ContainsKey+indexer double-lookup with TryGetValue
- PoolManager.Clear: Now also clears _poolByName dictionary
- Poolable.TryGetPoolable: Added Singleton.HasInstance guard to prevent null reference during shutdown

### Removed
- Pool: Removed unused Create(string poolName) overload

## [1.0.0] - 2026-02-14
### Added
- Pool: Stack-based object pool with auto-expansion
- PoolManager: Singleton manager for named and prefab-keyed pools
- Poolable: Base MonoBehaviour for poolable objects with TryPool/TryGetPoolable
- ObjectController: Key-based object registry
- DestroyByTime / DestroyByTimeSystem: Automatic time-based re-pooling
- JobSystemBase / ComponentJobSystemBase: Lightweight update system for non-MonoBehaviour logic
