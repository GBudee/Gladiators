using LiteNetLib;
using LiteNetLib.Utils;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using State;
using UnityEngine;
using UnityEngine.Android;

namespace Netcode
{
    public interface IGameplayPacketListener
    {
        void ReceivePacket(PacketType packetType, NetDataReader reader);
        void OpponentConnected();
        void OpponentDisconnected();
    }

    public class NetworkController : MonoBehaviour, IGameplayPacketListener
    {
        private bool ActiveNetManager => _netManager?.IsRunning ?? false;
        public bool IsHost => _isHost;
        
        public event System.Action<bool> OnNetworkConnectionComplete;

        private bool _isHost;
        private INetManager _netManager;
        private NetworkLogicTimer _logicTimer;

        private Dictionary<PacketType, List<System.Action<NetDataReader>>> _onReceivedPacket = new();

        void Awake()
        {
            _logicTimer = new NetworkLogicTimer(OnLogicUpdate);

            if (!Permission.HasUserAuthorizedPermission("android.permission.NEARBY_WIFI_DEVICES"))
            {
                Permission.RequestUserPermission("android.permission.NEARBY_WIFI_DEVICES");
            }
        }

        public string GetIP() => NetUtils.GetLocalIp(LocalAddrType.IPv4);

        public void StartHostingUDP()
        {
            if (ActiveNetManager)
                return;

            if (_netManager == null || !(_netManager is UDPNetManager)) _netManager = new UDPNetManager(this);

            _isHost = true;
            ((UDPNetManager)_netManager).StartHostingUDP();
            
            _logicTimer.Start();
        }
        
        public void ConnectAsUDPGuest(string ip)
        {
            if (ActiveNetManager)
                return;

            if (_netManager == null || !(_netManager is UDPNetManager)) _netManager = new UDPNetManager(this);

            _isHost = false;
            ((UDPNetManager)_netManager).ConnectAsUDPGuest(ip);
            _logicTimer.Start();
        }

        private void OnDestroy()
        {
            _netManager?.Stop();
            _logicTimer?.Stop();
        }

        private void Update()
        {
            _netManager?.PollEvents();
            //_playerManager.UpdateAfterNetworkEvents(); <-- Only used in the case that we have messages we want sent every tick

            _logicTimer?.Update();
        }

        private void OnLogicUpdate()
        {
            //Tick = (ushort)((Tick + 1) % NetworkUtils.MaxServerTick);
            
            //_netManager?.SendGameplayPacket <-- Only used in the case that we have messages we want sent every tick
            //(
            //    PacketType.PlayerTick
            //    , ref _playerManager.ClientPlayer.GetPlayerTickState(Tick)
            //    , DeliveryMethod.Unreliable
            //);
        }
        
        void IGameplayPacketListener.OpponentConnected()
        {
            OnNetworkConnectionComplete?.Invoke(_isHost);
        }

        void IGameplayPacketListener.OpponentDisconnected()
        {
            // TODO: Handle disconnection
        }

        public void RegisterForPacket(PacketType packetType, System.Action<NetDataReader> callback)
        {
            if (!_onReceivedPacket.TryGetValue(packetType, out var callbacks))
            {
                callbacks = new List<System.Action<NetDataReader>>();
                _onReceivedPacket.Add(packetType, callbacks);
            }
            callbacks.Add(callback);
        }

        public void SendPacket<T>(PacketType type, T packet, DeliveryMethod deliveryMethod = DeliveryMethod.ReliableOrdered) where T : INetSerializable
        {
            _netManager?.SendGameplayPacket(type, ref packet, deliveryMethod);
        }
        
        void IGameplayPacketListener.ReceivePacket(PacketType packetType, NetDataReader reader)
        {
            if (_onReceivedPacket.TryGetValue(packetType, out var callbacks))
            {
                foreach (var callback in callbacks)
                {
                    callback(reader);
                }
            }
            else
            {
                Debug.Log("Unhandled packet: " + packetType);
            }
        }
    }
}
