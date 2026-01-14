using Mirror;
using UnityEngine;

public class GameTileNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _decors;
    [SerializeField] private GameObject _burnObject;
    [SerializeField] private GameObject[] _decorObjects;

    private bool _isBlocked = false;
    [SyncVar(hook = nameof(BurnChanged))] private bool _isBurn = false;
    private bool _isBonus = false;

    [SyncVar(hook = nameof(DecorIdChanged))] private int _decorId;

    private void Start()
    {
        if (isServer)
        {
            int randomDecorId = Random.Range(0, _decorObjects.Length);
            _decorId = randomDecorId;
        }
    }

    [Server]
    public void Block()
    {
        _isBlocked = true;
    }

    [Server]
    public void Unblock()
    {
        _isBlocked = false;
    }

    public bool IsBlocked()
    {
        return _isBlocked;
    }

    public bool IsBurning()
    {
        return _isBurn;
    }

    public bool IsBonus()
    {
        return _isBonus;
    }

    public void SetBonus(bool flag)
    {
        _isBonus = flag;
    }

    public void DecorIdChanged(int oldValue, int newValue)
    {
        _decorObjects[newValue].SetActive(true);
        _decorObjects[newValue].transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
    }

    public void BurnGround()
    {
        _isBurn = true;
    }

    private void BurnChanged(bool oldValue, bool newValue)
    {
        _burnObject.SetActive(newValue);
    }
}
