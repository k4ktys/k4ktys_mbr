using Mirror;
using UnityEngine;
using UnityEngine.EventSystems;

public class PickHero : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private int _heroId;

    private PlayerNetwork _playerNetwork;

    private void Start()
    {
        _playerNetwork = NetworkClient.localPlayer.GetComponent<PlayerNetwork>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _playerNetwork.PlayerPickedHero(_heroId);
    }
}
