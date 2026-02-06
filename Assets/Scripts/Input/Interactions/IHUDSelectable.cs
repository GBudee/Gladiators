using UnityEngine;

namespace UI
{
    public interface IHUDSelectable
    {
        public enum State { Normal, Highlighted, Pressed, Selected, Disabled }
        IHUDSelectable.State CurrentState { get; }
        
        void SetListener(System.Action action);
    }
}