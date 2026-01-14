using UnityEngine;
using Mirror;

public class PlayerNetwork : NetworkBehaviour
{
    private InterfaceController _interfaceController;

    private void Awake()
    {
        _interfaceController = FindAnyObjectByType<InterfaceController>();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        _interfaceController.ShowLobbyMenu();
    }

    [Command]
    public void PlayerPickedHero(int heroId)
    {
        ServerNetwork.Instance.PlayerPickedHero(heroId, connectionToClient);
    }
}