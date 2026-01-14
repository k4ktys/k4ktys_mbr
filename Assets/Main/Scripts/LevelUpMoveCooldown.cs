using UnityEngine;
using UnityEngine.EventSystems;

public class LevelUpMoveCooldown : MonoBehaviour, IPointerClickHandler
{
    private GamePlayerNetwork _owner;

    public void InitOwner(GamePlayerNetwork owner)
    {
        _owner = owner;
        gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_owner != null)
        {
            _owner.CommandLevelUpMoveCooldown();
        }
    }
}
