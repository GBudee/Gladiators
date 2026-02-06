using LiteNetLib;
using LiteNetLib.Utils;
using System.Collections;
using System.Collections.Generic;
using State;
using UnityEngine;

namespace Netcode
{
    public interface INetManager
    {
        bool IsRunning { get; }

        void PollEvents();
        void SendGameplayPacket<T>(PacketType type, ref T packet, DeliveryMethod deliveryMethod) where T : INetSerializable;
        
        void Stop();
    }
}