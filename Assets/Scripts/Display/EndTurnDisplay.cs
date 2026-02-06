using System;
using GInput;
using State;
using UI;
using UnityEngine;

namespace Display
{
    public class EndTurnDisplay : MonoBehaviour
    {
        [SerializeField] private GameState _GameState;
        [SerializeField] private InputController _Input;
        [SerializeField] private HUDButton _Button;

        void Start()
        {
            _Input.RegisterEndTurn(_Button);
        }
        
        public void LateUpdate()
        {
            var localTurn = _GameState.ActivePlayer == _GameState.LocalPlayer;
            _Button.interactable = localTurn;
            _Button.Text.text = localTurn ? "End Turn" : "Enemy Turn";
        }
    }
}