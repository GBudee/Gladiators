using System.Collections.Generic;
using System.Linq;
using MEC;
using UnityEngine;
using State;
using State.Packet;
using UnityEngine.Serialization;

namespace Display
{
    public class PacketInterpreter : MonoBehaviour
    {
        [SerializeField] private GameState _GameState;
        [FormerlySerializedAs("_ActorManager")] [FormerlySerializedAs("_Display")] [SerializeField] private DisplayController _DisplayController;
        
        private CoroutineHandle _Interpreter;
        
        void LateUpdate()
        {
            if (!_Interpreter.IsRunning && _GameState.DisplayQueue.Count > 0)
            {
                var nextPacket = _GameState.DisplayQueue.Dequeue();
                _Interpreter = Timing.RunCoroutine(Interpret(nextPacket));
            }
            
            _DisplayController.UpdateDisplay(blockedByAnim: _Interpreter.IsRunning || _GameState.DisplayQueue.Count > 0);
        }
        
        public IEnumerator<float> Interpret(GameplayPacket packet, bool instant = false)
        {
            if (packet is Initialize or EndTurn) instant = true;
            else if (packet is Action {InstantWhenRemote: true} action && action.SourcePlayer != _GameState.LocalPlayer) instant = true;

            if (packet is GameOver gameOver)
            {
                _DisplayController.GameOver(gameOver.Winner);
            }
            
            // TODO: Actually interpret the packet
            if (packet is CreateEntity createEntity)
            {
                _DisplayController.CreateCard(createEntity);
            }

            if (packet is ChangeTag changeTag)
            {
                _DisplayController.ChangeTag(changeTag, instant);
            }
            
            if (packet is Attack attack)
            {
                yield return Timing.WaitUntilDone(_DisplayController.AttackAnim(attack));
            }
            
            if (packet is Anim anim)
            {
                yield return Timing.WaitUntilDone(_DisplayController.SpellAnim(anim));
            }
            
            foreach (var child in packet.Children)
            {
                var coroutine = Timing.RunCoroutine(Interpret(child, instant));
                if (!instant) yield return Timing.WaitUntilDone(coroutine);
            }
            
            if (packet is Move or Attack)
            {
                var coroutine = Timing.RunCoroutine(_DisplayController.UpdateZones(instant));
                if (!instant) yield return Timing.WaitUntilDone(coroutine);
            }
        }
    }
}