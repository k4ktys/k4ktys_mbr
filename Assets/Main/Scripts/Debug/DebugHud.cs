using Mirror;
using UnityEngine;

public class DebugHud : MonoBehaviour
{
    [SerializeField] private NetworkManagerHUD _networkHud;
    [SerializeField] private NetworkPingDisplay _networkPing;
    [SerializeField] private NetworkStatistics _networkStats;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2))
        {
            _networkHud.enabled = !_networkHud.enabled;
            _networkPing.enabled = !_networkPing.enabled;
            _networkStats.enabled = !_networkStats.enabled;
        }
    }
}
