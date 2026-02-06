using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Netcode;
using LiteNetLib;

public enum PlayerIndex { One=0, Two=1 }

[System.Serializable]
public class PerPlayerCollection<T>
{
    [SerializeField] private T[] _contents = new T[2];

    public PerPlayerCollection()
    {
        var constructor = typeof(T).GetConstructor(System.Type.EmptyTypes);
        if (constructor != null && !(typeof(T).IsSubclassOf(typeof(MonoBehaviour))))
        {
            
            _contents[0] = (T)constructor.Invoke(null);
            _contents[1] = (T)constructor.Invoke(null);
        }
    }

    public T this[PlayerIndex key]
    {
        get => _contents[(int)key];
        set => _contents[(int)key] = value;
    }

    public void Clear()
    {
        var constructor = typeof(T).GetConstructor(System.Type.EmptyTypes);
        if (constructor != null)
        {

            _contents[0] = (T)constructor.Invoke(null);
            _contents[1] = (T)constructor.Invoke(null);
        }
        else
        {
            _contents[0] = default;
            _contents[1] = default;
        }
    }
}

public static class PlayerIndexExtensions
{
    public static PlayerIndex Converse(this PlayerIndex player)
    {
        if (player == PlayerIndex.One)
        {
            return PlayerIndex.Two;
        }
        else
        {
            return PlayerIndex.One;
        }
    }

    public static string AsChar(this PlayerIndex player)
    {
        return player == PlayerIndex.One ? "1" : "2";
    }
}