using System.Collections;
using Mirror;
using Telepathy;
using UnityEngine;

public class LobbyNetwork : NetworkBehaviour
{
    [SerializeField] private InterfaceController _interfaceController;

    [Server]
    private IEnumerator StartGameCountdown()
    {
        WaitForSeconds wait = new WaitForSeconds(1f);
        int countdown = 30;

        while (countdown > 0)
        {
            RpcUpdateStartCountdown(countdown);
            yield return wait;
            countdown--;
        }

        RpcStartDraftMenu();
        CustomNetworkManager.Instance.StartGame();
    }

    [ClientRpc]
    private void RpcUpdateStartCountdown(int seconds)
    {
        _interfaceController.UpdateWaitingForPlayersCountdown(seconds);
    }

    [ClientRpc]
    private void RpcUpdatePlayerCount(int count)
    {
        _interfaceController.UpdatePlayerCount(count);
    }

    [ClientRpc]
    private void RpcStartDraftMenu()
    {
        _interfaceController.ShowDraftMenu();
    }

    [ClientRpc]
    public void RpcStartWinMenu(HeroColor color)
    {
        _interfaceController.ShowWinMenu(color);
    }

    [ClientRpc]
    public void RpcInitEvent(string text, Color color)
    {
        _interfaceController.InitEvent(text, color);
    }

    [ClientRpc]
    public void RpcPlayerDieInfo(string text, Color color)
    {
        _interfaceController.InitEvent(text, color);
    }

    [ClientRpc]
    public void RpcPlayerLevelUpInfo(HeroColor heroColor)
    {
        switch (heroColor)
        {
            case HeroColor.Red:
                _interfaceController.InitEvent($"Red player increased his level", Color.red);
                break;
            case HeroColor.Blue:
                _interfaceController.InitEvent($"Blue player increased his level", Color.blue);
                break;
            case HeroColor.Green:
                _interfaceController.InitEvent($"Green player increased his level", Color.green);
                break;
            case HeroColor.Yellow:
                _interfaceController.InitEvent($"Yellow player increased his level", Color.yellow);
                break;
        }
    }

    [TargetRpc]
    public void TargetShowGameMenu(NetworkConnectionToClient target)
    {
        _interfaceController.ShowGameMenu();
    }

    [Server]
    public void UpdatePlayerCount(int count)
    {
        RpcUpdatePlayerCount(count);
        if (count < 2)
        {
            StopAllCoroutines();
        }
    }

    [Server]
    public void StartGameDelay()
    {
        StopAllCoroutines();
        StartCoroutine(StartGameCountdown());
    }
}
