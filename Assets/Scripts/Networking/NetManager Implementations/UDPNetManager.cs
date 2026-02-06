using LiteNetLib;
using LiteNetLib.Utils;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using MEC;
using State;

namespace Netcode
{
    public class UDPNetManager : INetEventListener, INetManager
    {
        public static string NETWORK_KEY = "ProjectAres";
        public static ushort NETWORK_PORT = 10515;

        public bool IsRunning => _netManager?.IsRunning ?? false;
        
        private IGameplayPacketListener _gameplayPacketListener;
        private NetManager _netManager;
        private NetDataWriter _writer;
        private NetPacketProcessor _packetProcessor;

        private NetPeer _activePeer;

        public UDPNetManager(IGameplayPacketListener gameplayPacketListener)
        {
            _gameplayPacketListener = gameplayPacketListener;

            _netManager = new NetManager(this)
            {
                AutoRecycle = true,
                IPv6Enabled = IPv6Mode.Disabled
            };
            _writer = new NetDataWriter();

            _packetProcessor = new NetPacketProcessor();
            _packetProcessor.RegisterNestedType((w, v) => w.Put(v), r => r.GetVector2());
            _packetProcessor.RegisterNestedType((w, v) => w.Put(v), r => r.GetVector2Int());
            /*_packetProcessor.RegisterNestedType(() => new State.Packet.Action());
            _packetProcessor.RegisterNestedType(() => new State.Packet.ChangeTag());
            _packetProcessor.RegisterNestedType(() => new State.Packet.CreateEntity());*/
        }
        
        public void StartHostingUDP()
        {
            _netManager.Start(NETWORK_PORT);
            Debug.Log("[H] Begin listening on port: " + NETWORK_PORT);
        }

        public void ConnectAsUDPGuest(string ip)
        {
            _netManager.Start();
            _netManager.Connect(ip, NETWORK_PORT, NETWORK_KEY);
            Debug.Log("[G] Attempting to connect to IP Address " + ip + " at port " + NETWORK_PORT);
        }

        void INetEventListener.OnPeerConnected(NetPeer peer)
        {
            Debug.Log("Connected: " + peer.EndPoint);
            if (_activePeer != null && _activePeer != peer)
            {
                peer.Disconnect();
                return;
            }
            _activePeer = peer;
            _gameplayPacketListener.OpponentConnected();
        }

        void INetEventListener.OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            if (_activePeer == peer)
            {
                Debug.Log("Disconnected: " + peer.EndPoint);
                _activePeer = null;
                _gameplayPacketListener.OpponentDisconnected();
            }
        }

        public void Stop()
        {
            _netManager?.Stop();
        }

        void INetManager.PollEvents()
        {
            _netManager?.PollEvents();
        }

        void INetEventListener.OnNetworkError(IPEndPoint endPoint, SocketError socketError)
        {
            Debug.Log("NetworkError: " + socketError);
        }

        void INetEventListener.OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod)
        {
            byte packetType = reader.GetByte();
            if (packetType >= NetworkUtils.PacketTypesCount)
                return;
            PacketType pt = (PacketType)packetType;
            if (pt != PacketType.EmptyPacket) _gameplayPacketListener.ReceivePacket(pt, reader);
        }
        
        void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader,
            UnconnectedMessageType messageType)
        {

        }

        void INetEventListener.OnNetworkLatencyUpdate(NetPeer peer, int latency)
        {
            if (peer.Tag != null)
            {
                // Ping not currently stored
            }
        }

        void INetEventListener.OnConnectionRequest(ConnectionRequest request)
        {
            if (_activePeer == null)
            {
                request.AcceptIfKey(NETWORK_KEY);
            }
            else
            {
                request.Reject();
            }
        }

        void INetManager.SendGameplayPacket<T>(PacketType type, ref T packet, DeliveryMethod deliveryMethod)
        {
            if (_activePeer != null)
            {
                _activePeer.Send(WriteDataPacket(type, ref packet), deliveryMethod);
            }
        }
        
        private NetDataWriter WriteDataPacket<T>(PacketType type, ref T packet) where T : INetSerializable
        {
            _writer.Reset();
            _writer.Put((byte)type);
            packet.Serialize(_writer);
            return _writer;
        }
    }
}
