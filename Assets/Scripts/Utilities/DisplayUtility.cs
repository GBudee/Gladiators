using System.Collections.Generic;
using Lean.Pool;
using UnityEngine;

namespace Utilities
{
    public static class DisplayUtility
    {
        public static void MatchCollection<D, T>(List<T> spawnedElements, IEnumerable<D> data, System.Func<T> spawnAction, System.Action<D, T> updateAction = null) where T : Component
        {
            int i = 0;
            foreach (var d in data)
            {
                if (spawnedElements.Count == i) spawnedElements.Add(spawnAction());
                updateAction?.Invoke(d, spawnedElements[i]);
                i++;
            }
            
            spawnedElements.DespawnAndTrim(i);
        }
        
        public static void DespawnAndTrim<T>(this List<T> target, int maxCount) where T : Component
        {
            while (target.Count > maxCount)
            {
                LeanPool.Despawn(target[^1]);
                target.RemoveAt(target.Count - 1);
            }
        }

        public static void DespawnAndClear<T>(this List<T> target) where T : Component
        {
            foreach (var element in target) LeanPool.Despawn(element);
            target.Clear();
        }
        
        public static void MatchSpawnCount(int intendedCount, List<GameObject> spawnedElements, System.Func<int, GameObject> spawnAction)
        {
            for (int i = 0; i < intendedCount; i++)
                if (spawnedElements.Count == i)
                {
                    spawnedElements.Add(spawnAction(i));
                }
            
            for (int i = spawnedElements.Count - 1; i >= intendedCount; i--)
            {
                LeanPool.Despawn(spawnedElements[i]);
                spawnedElements.RemoveAt(i);
            }
        }
        
        public static void MatchSpawnCount<T>(int intendedCount, List<T> spawnedElements, System.Func<int, T> spawnAction) where T : Component
        {
            for (int i = 0; i < intendedCount; i++)
                if (spawnedElements.Count == i)
                {
                    spawnedElements.Add(spawnAction(i));
                }
            
            for (int i = spawnedElements.Count - 1; i >= intendedCount; i--)
            {
                LeanPool.Despawn(spawnedElements[i]);
                spawnedElements.RemoveAt(i);
            }
        }
    }
}