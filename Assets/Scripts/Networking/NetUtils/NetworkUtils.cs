using System;
using State;

namespace Netcode
{ 
    public static class NetworkUtils
    {
        public const int ProtocolId = 1;
        public static readonly int PacketTypesCount = Enum.GetValues(typeof(PacketType)).Length;

        public const int MaxServerTick = 1024;
        public const int HalfMaxServerTick = MaxServerTick / 2;

        public static int TickDifference(int a, int b)
        {
            return Diff(a, b, HalfMaxServerTick);
        }

        private static int Diff(int a, int b, int halfMax)
        {
            return (a - b + halfMax*3) % (halfMax*2) - halfMax;
        }
    }
}