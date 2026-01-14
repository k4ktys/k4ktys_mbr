using DG.Tweening;
using Mirror;
using TMPro;
using UnityEngine;

public class GameTreeNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _treeInfoPrefab;

    private GameObject _treeInfoObject;
    private TreeInfo _treeInfo;

    private Vector2Int _logicPosition;

    [SyncVar(hook = nameof(HealthChanged))] private int _health = -1;

    private Tween _tween;

    [SerializeField] private Vector3 _yOffset = new Vector3(0, 1f, 0.75f);

    private void Start()
    {
        _treeInfoObject = Instantiate(_treeInfoPrefab);
        _treeInfo = _treeInfoObject.GetComponent<TreeInfo>();

        _health = 3;
        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.35f);
    }

    private void Update()
    {
        _treeInfoObject.transform.position = transform.position + _yOffset;

        var rotation = Quaternion.LookRotation(_treeInfoObject.transform.position - Camera.main.transform.position);
        rotation.y = 0;
        rotation.z = 0;
        _treeInfoObject.transform.rotation = rotation;
    }

    private void HealthChanged(int oldValue, int newValue)
    {
        _treeInfo.UpdateHealth(newValue);
    }

    public void InitLogicPos(Vector2Int pos)
    {
        _logicPosition = pos;
    }

    [Server]
    public void ApplyDamage(NetworkConnectionToClient owner)
    {
        _health -= 1;

        RpcApplyDamage();

        if (_health <= 0)
        {
            ServerNetwork.Instance.UnblockTile(_logicPosition);
            ServerNetwork.Instance.IncreasePlayerMoney(owner, 50);
            NetworkServer.Destroy(gameObject);
        }
    }

    [ClientRpc]
    public void RpcApplyDamage()
    {
        if (_tween != null)
        {
            _tween.Kill(true);
        }
        _tween = transform.DOPunchScale(Vector3.one * 0.25f, 0.15f, 1, 0.75f);
    }

    private void OnDestroy()
    {
        Destroy(_treeInfoObject);
    }
}
