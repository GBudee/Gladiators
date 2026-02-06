using LiteNetLib.Utils;
using UnityEngine;

namespace Netcode
{
    public static class NetworkSerializationExtensions
    {      
        public static void Put(this NetDataWriter writer, Vector2 vector)
        {
            writer.Put(vector.x);
            writer.Put(vector.y);
        }

        public static Vector2 GetVector2(this NetDataReader reader)
        {
            Vector2 v;
            v.x = reader.GetFloat();
            v.y = reader.GetFloat();
            return v;
        }

        public static void Put(this NetDataWriter writer, Vector2Int vector)
        {
            writer.Put(vector.x);
            writer.Put(vector.y);
        }

        public static Vector2Int GetVector2Int(this NetDataReader reader)
        {
            int x = reader.GetInt();
            int y = reader.GetInt();
            return new Vector2Int(x, y);
        }
    }
}