using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UI;
using Netcode;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private HUDButton _HostGameButton;
    [SerializeField] private HUDButton _JoinGameButton;
    [SerializeField] private GameObject _ConnectionPanel;

    [SerializeField] private Canvas _MainMenuCanvas;
    [SerializeField] private Canvas _GameplayCanvas;

    [SerializeField] private InputField _IPField;
    
    [SerializeField] private NetworkController _NetworkController;
    
    private void Start()
    {
        _NetworkController.OnNetworkConnectionComplete += (isHost) =>
        {
            _MainMenuCanvas.gameObject.SetActive(false);
            _GameplayCanvas.gameObject.SetActive(true);
        };
        
        _IPField.text = _NetworkController.GetIP();
        _HostGameButton.SetListener(_NetworkController.StartHostingUDP);
        _JoinGameButton.SetListener(() => _NetworkController.ConnectAsUDPGuest(_IPField.text));
    }
}
