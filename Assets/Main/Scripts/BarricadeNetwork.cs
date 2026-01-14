using DG.Tweening;
using Mirror;
using TMPro;
using UnityEngine;

public class BarricadeNetwork : NetworkBehaviour
{
    [SerializeField] private GameObject _barricadeInfoPrefab;
    private BarricadeInfo _info;
    private GameObject _infoGameObject;

    [SerializeField] private MeshRenderer _cubeMesh;
    [SerializeField] private Material _colorRed;
    [SerializeField] private Material _colorBlue;
    [SerializeField] private Material _colorGreen;
    [SerializeField] private Material _colorYellow;

    [SyncVar(hook = nameof(InitColor))] private HeroColor _color = HeroColor.None;
    [SyncVar(hook = nameof(OnHealthChanged))] private int _health = -999;

    [SerializeField] private Vector3 _yOffset = new Vector3(0, 1f, 0.75f);

    private Vector2Int _logicPosition;

    private Tween _tween;

    private void Awake()
    {
        _infoGameObject = Instantiate(_barricadeInfoPrefab);
        _info = _infoGameObject.GetComponent<BarricadeInfo>();
    }

    private void Start()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.25f);
    }

    private void Update()
    {
        _infoGameObject.transform.position = transform.position + _yOffset;

        var rotation = Quaternion.LookRotation(_infoGameObject.transform.position - Camera.main.transform.position);
        rotation.y = 0;
        rotation.z = 0;
        _infoGameObject.transform.rotation = rotation;
    }

    public void InitColor(HeroColor oldValue, HeroColor newValue)
    {
        var materials = _cubeMesh.materials;

        switch (newValue)
        {
            case HeroColor.Red:
                materials[0] = _colorRed;
                _cubeMesh.materials = materials;
                break;
            case HeroColor.Blue:
                materials[0] = _colorBlue;
                _cubeMesh.materials = materials;
                break;
            case HeroColor.Green:
                materials[0] = _colorGreen;
                _cubeMesh.materials = materials;
                break;
            case HeroColor.Yellow:
                materials[0] = _colorYellow;
                _cubeMesh.materials = materials;
                break;
        }
    }

    public void InitLogicPos(Vector2Int pos)
    {
        _logicPosition = pos;
    }

    [Server]
    public void SetColor(HeroColor color)
    {
        _color = color;
    }

    [Server]
    public void InitHealth(int health)
    {
        _health = health;
    }

    [Server]
    public void ApplyDamage(int damage)
    {
        _health -= damage;

        RpcApplyDamage();

        if (_health <= 0)
        {
            NetworkServer.Destroy(gameObject);
            ServerNetwork.Instance.UnblockTile(_logicPosition);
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

    public void OnHealthChanged(int oldValue, int newValue)
    {
        _info.UpdateHealth(newValue);
    }

    private void OnDestroy()
    {
        Destroy(_infoGameObject);
    }
}
