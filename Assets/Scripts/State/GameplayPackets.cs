using System.Collections.Generic;
using LiteNetLib.Utils;
using UnityEngine;
using Netcode;
using State.Packet;

namespace State
{
    public abstract class GameplayPacket : INetSerializable
    {
        public abstract PacketType PacketType { get; }
        public PlayerIndex SourcePlayer;
        public List<GameplayPacket> Children = new();
        public GameplayPacket Parent; // Not serialized explicitly, just derived
        
        public virtual void Serialize(NetDataWriter writer)
        {
            writer.Put((int)SourcePlayer);
            writer.Put((ushort)Children.Count);
            for (int i = 0; i < Children.Count; i++)
            {
                writer.Put((byte)Children[i].PacketType);
                writer.Put(Children[i]);
            }
        }
        
        public virtual void Deserialize(NetDataReader reader)
        {
            SourcePlayer = (PlayerIndex) reader.GetInt();
            ushort count = reader.GetUShort();
            for (int i = 0; i < count; i++)
            {
                Children.Add(ReadPacket(reader));
                Children[i].Parent = this;
            }
        }
        
        public static GameplayPacket ReadPacket(NetDataReader reader, PacketType? packetType = null)
        {
            if (packetType == null) packetType = (PacketType) reader.GetByte();
            if (packetType == PacketType.Initialize) return reader.Get<Initialize>();
            if (packetType == PacketType.Action) return reader.Get<Action>();
            if (packetType == PacketType.EndTurn) return reader.Get<EndTurn>();
            if (packetType == PacketType.GameOver) return reader.Get<GameOver>();
            if (packetType == PacketType.CreateEntity) return reader.Get<CreateEntity>();
            if (packetType == PacketType.Anim) return reader.Get<Anim>();
            if (packetType == PacketType.Move) return reader.Get<Move>();
            if (packetType == PacketType.Attack) return reader.Get<Attack>();
            if (packetType == PacketType.ChangeTag) return reader.Get<ChangeTag>();
            return null;
        }
    }
    
    public enum PacketType : byte
    {
        EmptyPacket,
        Initialize,
        Action,
        EndTurn,
        GameOver,
        CreateEntity,
        Anim,
        Move,
        Attack,
        ChangeTag,
    }
    
    namespace Packet
    {
        public class Initialize : GameplayPacket
        {
            public override PacketType PacketType => PacketType.Initialize;
        }
        
        public class Action : GameplayPacket
        {
            public override PacketType PacketType => PacketType.Action;
            public bool InstantWhenRemote;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put(InstantWhenRemote);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                InstantWhenRemote = reader.GetBool();
                base.Deserialize(reader);
            }
        }
        
        public class EndTurn : GameplayPacket
        {
            public override PacketType PacketType => PacketType.EndTurn;
            public PlayerIndex NextTurn;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put((int) NextTurn);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                NextTurn = (PlayerIndex) reader.GetInt();
                base.Deserialize(reader);
            }
        }
        
        public class GameOver : GameplayPacket
        {
            public override PacketType PacketType => PacketType.GameOver;
            public PlayerIndex Winner;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put((int) Winner);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                Winner = (PlayerIndex) reader.GetInt();
                base.Deserialize(reader);
            }
        }
        
        public class CreateEntity : GameplayPacket
        {
            public override PacketType PacketType => PacketType.CreateEntity;
            public int EntityID;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put(EntityID);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                EntityID = reader.GetInt();
                base.Deserialize(reader);
            }
        }
        
        public class Anim : GameplayPacket
        {
            public override PacketType PacketType => PacketType.Anim;
            public bool Buff;
            public int Source;
            public int? EntityTarget;
            public (Zone zone, PlayerIndex side)? ZoneTarget;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put(Buff);
                writer.Put(Source);
                writer.Put(EntityTarget.HasValue);
                if (EntityTarget.HasValue) writer.Put(EntityTarget.Value);
                writer.Put(ZoneTarget.HasValue);
                if (ZoneTarget.HasValue)
                {
                    writer.Put((int)ZoneTarget.Value.zone);
                    writer.Put((int)ZoneTarget.Value.side);
                }
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                Buff = reader.GetBool();
                Source = reader.GetInt();
                EntityTarget = reader.GetBool() ? reader.GetInt() : null;
                ZoneTarget = reader.GetBool() ? ((Zone) reader.GetInt(), (PlayerIndex) reader.GetInt()) : null;
                base.Deserialize(reader);
            }
        }
        
        public class Move : GameplayPacket
        {
            public override PacketType PacketType => PacketType.Move;
        }
        
        public class Attack : GameplayPacket
        {
            public override PacketType PacketType => PacketType.Attack;
            public int SourceEntityID;
            public int TargetEntityID;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put(SourceEntityID);
                writer.Put(TargetEntityID);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                SourceEntityID = reader.GetInt();
                TargetEntityID = reader.GetInt();
                base.Deserialize(reader);
            }
        }
        
        public class ChangeTag : GameplayPacket
        {
            public override PacketType PacketType => PacketType.ChangeTag;
            public int EntityID;
            public Tag Tag;
            public int NewValue;
            
            public override void Serialize(NetDataWriter writer)
            {
                writer.Put(EntityID);
                writer.Put((int)Tag);
                writer.Put(NewValue);
                base.Serialize(writer);
            }
            
            public override void Deserialize(NetDataReader reader)
            {
                EntityID = reader.GetInt();
                Tag = (Tag) reader.GetInt();
                NewValue = reader.GetInt();
                base.Deserialize(reader);
            }
        }
    }
}