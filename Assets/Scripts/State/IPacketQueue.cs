namespace State
{
    public interface IPacketQueue
    {
        public void AddPacket(GameplayPacket gameplayPacket);
    }
}