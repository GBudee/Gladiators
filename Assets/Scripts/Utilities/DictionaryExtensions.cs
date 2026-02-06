using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utilities
{
    public static class DictionaryExtensions
    {
        public static void AddOrReplace<K, V>(this Dictionary<K, V> target, K key, V value, Func<V, V, bool> condition = null)
        {
            if (target.TryGetValue(key, out var priorValue))
            {
                if (condition == null || condition(priorValue, value))
                    target[key] = value;
            }
            else
            {
                target.Add(key, value);
            }
        }
        
        public static void AddOrAdd<K>(this Dictionary<K, int> target, K key, int delta)
        {
            if (target.TryGetValue(key, out var priorValue))
            {
                target[key] = priorValue + delta;
            }
            else
            {
                target[key] = delta;
            }
        }
    }
}