using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Mirror;
using TMPro;
using UnityEngine;

public class GamePlayerNetwork : NetworkBehaviour
{
    [SerializeField] private AudioClip _moveSound;
    [SerializeField] private AudioClip _damageSound;
    [SerializeField] private AudioClip _shootSound;
    [SerializeField] private AudioClip _buildSound;
    [SerializeField] private AudioClip _moneySound;
    [SerializeField] private AudioClip _levelUpSound;
    [SerializeField] private AudioClip _interfaceSound;
    [SerializeField] private AudioClip _eventSound;
    [SerializeField] private AudioSource _audioSource;

    private LevelUpDamage _levelUpDamage;
    private LevelUpIncome _levelUpIncome;
    private LevelUpCrit _levelUpCrit;
    private LevelUpShootCooldown _levelUpShootCooldown;
    private LevelUpMoveCooldown _levelUpMoveCooldown;
    private LevelUpRegen _levelUpRegen;

    private LevelUpShootCharges _levelUpShootCharges;
    private LevelUpMoveCharges _levelUpMoveCharges;

    [SyncVar] private bool _isInitialized;

    [SyncVar(hook = nameof(HeroIdChanged))] private int _heroId = -1;
    [SyncVar(hook = nameof(HeroColorChanged))] private HeroColor _heroColor = HeroColor.None;

    [SyncVar(hook = nameof(MoveChargesChanged))] private int _moveCharges = -1;
    [SyncVar(hook = nameof(MoveCooldownChanged))] private float _moveCooldown = -1;
    [SyncVar(hook = nameof(CurrentMoveChargesChanged))] private int _currentMoveCharges = -1;
    [SyncVar(hook = (nameof(MoveChargesCooldownChanged)))] private float _currentMoveCooldown = -1;

    [SyncVar(hook = nameof(ShootChargesChanged))] private int _shootCharges = -1;
    [SyncVar(hook = nameof(ShootCooldownChanged))] private float _shootCooldown = -1;
    [SyncVar(hook = nameof(CurrentShootChargesChanged))] private int _currentShootCharges = -1;
    [SyncVar(hook = nameof(ShootChargesCooldownChanged))] private float _currentShootCooldown = -1;

    [SyncVar(hook = nameof(DamageChanged))] private int _damage;
    [SyncVar(hook = nameof(CritChanged))] private int _crit = -1;

    [SyncVar(hook = nameof(RegenChanged))] private float _healthRegen;
    [SyncVar(hook = nameof(HealthChanged))] private float _health;

    [SyncVar(hook = nameof(MoneyChanged))] private int _money;
    [SyncVar(hook = nameof(IncomeChanged))] private int _income;

    private int _wallCost = -1;
    private int _wallHealth = -1;
    private int _moneyMakerCost = -1;
    private int _moneyMakerHealth = -1;

    [SyncVar(hook = nameof(LevelUpCostChanged))] private int _levelUpCost = 75;

    [SyncVar(hook = nameof(LevelUpPointsChanged))] private int _levelUpPoints = 0;
    [SyncVar(hook = nameof(BigLevelUpPointsChanged))] private int _bigLevelUpPoints = 0;
    [SyncVar(hook = nameof(LevelChanged))] private int _playerLevel = 0;

    [SerializeField] private GameObject _playerInfoPrefab;
    [SerializeField] private GameObject _playerDamageInfoPrefab;
    [SerializeField] private GameObject _shootProjectilePrefab;

    [SerializeField] private MeshRenderer _avatarMesh;
    [SerializeField] private MeshRenderer _playerMesh;

    [SerializeField] private Color _colorGold;
    [SerializeField] private Color _heroColorBlue;
    [SerializeField] private Color _heroColorGreen;
    [SerializeField] private Color _heroColorYellow;

    [SerializeField] private List<Material> _heroAvatars = new();

    [SerializeField] private Material _colorRed;
    [SerializeField] private Material _colorBlue;
    [SerializeField] private Material _colorGreen;
    [SerializeField] private Material _colorYellow;

    [SerializeField] private Color _outlineColor;
    [SerializeField] private Color _enemyOutlineColor;

    [SerializeField] ParticleSystem _shootEffectForward;
    [SerializeField] ParticleSystem _shootEffectBackward;
    [SerializeField] ParticleSystem _shootEffectLeft;
    [SerializeField] ParticleSystem _shootEffectRight;

    private Tween _shootTween;

    private Outline _outline;

    private CameraController _cameraController;

    private PlayerStats _playerStats;

    private Camera _mainCamera;
    private PlayerInfo _playerInfo;
    private Vector3 _yOffset = new Vector3(0, 1f, 0.75f);

    private PlayerState _playerState = PlayerState.Move;

    private float _healthRegenElapsedTime = 0;

    [SyncVar(hook = nameof(JumpAnimation))] private Vector2Int _positionOnMap;

    private Tween _jumpTween;

    private PlayerStateController _playerStateController;

    private GameTime _gameTime;
    [SyncVar(hook = nameof(GameTimeUpdated))] private int _gameTimeSeconds = 0;
    [SyncVar] private int _gameTimeMinutes = 0;
    private float _currentGameTimeSeconds = 0;

    private void Start()
    {
        _cameraController = FindAnyObjectByType<CameraController>();
        _playerInfo = Instantiate(_playerInfoPrefab, transform).GetComponent<PlayerInfo>();
        _playerStats = FindAnyObjectByType<PlayerStats>();
        _mainCamera = Camera.main;

        if (isOwned)
        {
            _playerStateController = FindAnyObjectByType<PlayerStateController>();
            _playerStateController.ChangeState(_playerState);
            _gameTime = FindAnyObjectByType<GameTime>();

            _outline = gameObject.AddComponent<Outline>();

            _outline.OutlineMode = Outline.Mode.OutlineAndSilhouette;
            _outline.OutlineColor = Color.green;
            _outline.OutlineWidth = 10f;

            _cameraController.SetTarget(transform);

            _yOffset.z -= 0.20f;
        }
        else
        {
            _outline = gameObject.AddComponent<Outline>();

            _outline.OutlineMode = Outline.Mode.OutlineAndSilhouette;
            _outline.OutlineColor = _enemyOutlineColor;
            _outline.OutlineWidth = 10f;
        }
    }

    private void Update()
    {
        if (isOwned)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _playerState = PlayerState.Move;
                _playerStateController.ChangeState(_playerState);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _playerState = PlayerState.Shoot;
                _playerStateController.ChangeState(_playerState);
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _playerState = PlayerState.BuildWall;
                _playerStateController.ChangeState(_playerState);
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                _playerState = PlayerState.BuildMoney;
                _playerStateController.ChangeState(_playerState);
            }

            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                CommandLevelUp();
            }

            switch (_playerState)
            {
                case PlayerState.Move:
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        CommandMovePlayer(Vector2Int.up);
                    }

                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        CommandMovePlayer(Vector2Int.down);
                    }

                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        CommandMovePlayer(Vector2Int.left);
                    }

                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        CommandMovePlayer(Vector2Int.right);
                    }

                    break;
                case PlayerState.Shoot:
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        CommandShoot(ShootDirection.Forward);
                    }

                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        CommandShoot(ShootDirection.Backward);
                    }

                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        CommandShoot(ShootDirection.Left);
                    }

                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        CommandShoot(ShootDirection.Right);
                    }
                    break;
                case PlayerState.BuildWall:
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        CommandBuildWall(ShootDirection.Forward);
                    }

                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        CommandBuildWall(ShootDirection.Backward);
                    }

                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        CommandBuildWall(ShootDirection.Left);
                    }

                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        CommandBuildWall(ShootDirection.Right);
                    }
                    break;
                case PlayerState.BuildMoney:
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        CommandBuildMoneyMaker(ShootDirection.Forward);
                    }

                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        CommandBuildMoneyMaker(ShootDirection.Backward);
                    }

                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        CommandBuildMoneyMaker(ShootDirection.Left);
                    }

                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        CommandBuildMoneyMaker(ShootDirection.Right);
                    }
                    break;
            }
        }

        if (isServer)
        {
            if (ServerNetwork.Instance.IsGameInitialized())
            {
                if (_currentMoveCharges < _moveCharges)
                {
                    _currentMoveCooldown += Time.deltaTime;
                    if (_currentMoveCooldown >= _moveCooldown)
                    {
                        _currentMoveCooldown = 0;
                        _currentMoveCharges += 1;
                    }
                }

                if (_currentShootCharges < _shootCharges)
                {
                    _currentShootCooldown += Time.deltaTime;
                    if (_currentShootCooldown >= _shootCooldown)
                    {
                        _currentShootCooldown = 0;
                        _currentShootCharges += 1;
                    }
                }

                if (_healthRegenElapsedTime >= 1)
                {
                    _healthRegenElapsedTime = 0;
                    if (_health < 500)
                    {
                        _health += _healthRegen;
                    }
                }
                _healthRegenElapsedTime += Time.deltaTime;

                if (_currentGameTimeSeconds >= 1)
                {
                    _currentGameTimeSeconds = 0;
                    _gameTimeSeconds += 1;

                    _money += _income;

                    if (_gameTimeSeconds >= 60)
                    {
                        _gameTimeMinutes += 1;
                        _gameTimeSeconds = 0;
                    }
                }
                _currentGameTimeSeconds += Time.deltaTime;
            }
        }

        Vector3 movePosition = new Vector3(_positionOnMap.x, 1, _positionOnMap.y);
        transform.position = Vector3.Lerp(transform.position, movePosition, Time.deltaTime * 10f);
    }

    private void LateUpdate()
    {
        _playerInfo.gameObject.transform.position = transform.position + _yOffset;

        var rotation = Quaternion.LookRotation(_playerInfo.transform.position - _mainCamera.transform.position);
        rotation.y = 0;
        rotation.z = 0;
        _playerInfo.transform.rotation = rotation;

    }

    private void JumpAnimation(Vector2Int oldValue, Vector2Int newValue)
    {
        if (_jumpTween != null)
        {
            _jumpTween.Kill();
        }

        _jumpTween = transform.DOJump(new Vector3(newValue.x, 1, newValue.y), 0.5f, 1, 0.25f);
    }

    private void LevelUpPointsChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            if (newValue > 0)
            {
                _levelUpDamage.gameObject.SetActive(true);
                _levelUpIncome.gameObject.SetActive(true);

                if (_crit < 100)
                {
                    _levelUpCrit.gameObject.SetActive(true);
                }

                if (_shootCooldown > 1)
                {
                    _levelUpShootCooldown.gameObject.SetActive(true);
                }

                if (_moveCooldown > 1)
                {
                    _levelUpMoveCooldown.gameObject.SetActive(true);
                }

                _levelUpRegen.gameObject.SetActive(true);
            }
            else
            {
                _levelUpDamage.gameObject.SetActive(false);
                _levelUpIncome.gameObject.SetActive(false);
                _levelUpCrit.gameObject.SetActive(false);
                _levelUpShootCooldown.gameObject.SetActive(false);
                _levelUpMoveCooldown.gameObject.SetActive(false);
                _levelUpRegen.gameObject.SetActive(false);
            }
        }
    }

    private void BigLevelUpPointsChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            if (newValue > 0)
            {
                _levelUpShootCharges.gameObject.SetActive(true);
                _levelUpMoveCharges.gameObject.SetActive(true);
            }
            else
            {
                _levelUpShootCharges.gameObject.SetActive(false);
                _levelUpMoveCharges.gameObject.SetActive(false);
            }
        }
    }

    [TargetRpc]
    public void TargetInitInterface(NetworkConnectionToClient target)
    {
        _levelUpDamage = FindAnyObjectByType<LevelUpDamage>();
        _levelUpDamage.InitOwner(this);

        _levelUpIncome = FindAnyObjectByType<LevelUpIncome>();
        _levelUpIncome.InitOwner(this);

        _levelUpCrit = FindAnyObjectByType<LevelUpCrit>();
        _levelUpCrit.InitOwner(this);

        _levelUpShootCooldown = FindAnyObjectByType<LevelUpShootCooldown>();
        _levelUpShootCooldown.InitOwner(this);

        _levelUpMoveCooldown = FindAnyObjectByType<LevelUpMoveCooldown>();
        _levelUpMoveCooldown.InitOwner(this);

        _levelUpRegen = FindAnyObjectByType<LevelUpRegen>();
        _levelUpRegen.InitOwner(this);

        _levelUpShootCharges = FindAnyObjectByType<LevelUpShootCharges>();
        _levelUpShootCharges.InitOwner(this);

        _levelUpMoveCharges = FindAnyObjectByType<LevelUpMoveCharges>();
        _levelUpMoveCharges.InitOwner(this);
    }

    [Command]
    private void CommandLevelUp()
    {
        if (_money >= _levelUpCost && _playerLevel < 30)
        {
            _money -= _levelUpCost;
            TargetRpcPlayLevelUpSound(connectionToClient);
            _levelUpCost = (int)Math.Round(_levelUpCost * 1.08f);
            _levelUpPoints += 1;
            _playerLevel += 1;

            if (_playerLevel % 3 == 0)
            {
                _bigLevelUpPoints += 1;
                _damage += 1;
            }

            _wallHealth += 2;

            ServerNetwork.Instance.PlayerLevelUped(_heroColor);
        }
    }

    [TargetRpc]
    public void TargetRpcPlayLevelUpSound(NetworkConnectionToClient target)
    {
        _audioSource.PlayOneShot(_levelUpSound);
    }

    [TargetRpc]
    public void TargetRpcPlayBuildSound(NetworkConnectionToClient target)
    {
        _audioSource.PlayOneShot(_buildSound);
    }

    [TargetRpc]
    public void TargetRpcPlayShootSound(NetworkConnectionToClient target)
    {
        _audioSource.PlayOneShot(_shootSound);
    }

    [TargetRpc]
    public void TargetRpcPlayInterfaceSound(NetworkConnectionToClient target)
    {
        _audioSource.PlayOneShot(_interfaceSound);
    }

    public int GetCrit()
    {
        return _crit;
    }

    public void RpcPlayEventSound()
    {
        _audioSource.PlayOneShot(_eventSound);
    }

    [Command]
    public void CommandLevelUpDamage()
    {
        if (_levelUpPoints > 0)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _damage += 1;
        }
    }

    [Command]
    public void CommandLevelUpShootCharges()
    {
        if (_bigLevelUpPoints > 0)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _bigLevelUpPoints -= 1;
            _shootCharges += 1;
        }
    }

    [Command]
    public void CommandLevelUpMoveCharges()
    {
        if (_bigLevelUpPoints > 0)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _bigLevelUpPoints -= 1;
            _moveCharges += 1;
        }
    }

    [Command]
    public void CommandLevelUpRegen()
    {
        if (_levelUpPoints > 0)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _healthRegen += 0.25f;
        }
    }

    [Command]
    public void CommandLevelUpCrit()
    {
        if (_levelUpPoints > 0 && _crit < 100)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _crit += 15;
        }
    }

    [Command]
    public void CommandLevelUpShootCooldown()
    {
        if (_levelUpPoints > 0 && _shootCooldown > 1)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _shootCooldown -= 0.25f;
        }
    }

    [Command]
    public void CommandLevelUpMoveCooldown()
    {
        if (_levelUpPoints > 0 && _moveCooldown > 1)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _moveCooldown -= 0.25f;
        }
    }

    [Command]
    public void CommandLevelUpIncome()
    {
        if (_levelUpPoints > 0)
        {
            TargetRpcPlayInterfaceSound(connectionToClient);
            _levelUpPoints -= 1;
            _income += 1;
        }
    }

    [Command]
    public void CommandMovePlayer(Vector2Int moveDirection)
    {
        if (ServerNetwork.Instance.PlayerCanMove(moveDirection, connectionToClient) && _currentMoveCharges > 0)
        {
            _currentMoveCharges -= 1;
            ServerNetwork.Instance.MovePlayer(moveDirection, connectionToClient);
        }
    }

    [Command]
    public void CommandBuildWall(ShootDirection direction)
    {
        if (_money >= _wallCost)
        {
            bool result = false;
            switch (direction)
            {
                case ShootDirection.Left:
                    result = ServerNetwork.Instance.SpawnBarricade(_heroColor, _positionOnMap + Vector2Int.left, _wallHealth);
                    break;
                case ShootDirection.Right:
                    result = ServerNetwork.Instance.SpawnBarricade(_heroColor, _positionOnMap + Vector2Int.right, _wallHealth);
                    break;
                case ShootDirection.Forward:
                    result = ServerNetwork.Instance.SpawnBarricade(_heroColor, _positionOnMap + Vector2Int.up, _wallHealth);
                    break;
                case ShootDirection.Backward:
                    result = ServerNetwork.Instance.SpawnBarricade(_heroColor, _positionOnMap + Vector2Int.down, _wallHealth);
                    break;
            }

            if (result)
            {
                _money -= _wallCost;
                TargetRpcPlayBuildSound(connectionToClient);
            }
        }
    }

    [Command]
    public void CommandBuildMoneyMaker(ShootDirection direction)
    {
        if (_money >= _moneyMakerCost)
        {
            bool result = false;
            switch (direction)
            {
                case ShootDirection.Left:
                    result = ServerNetwork.Instance.SpawnMoneyMaker(_heroColor, _positionOnMap + Vector2Int.left, _moneyMakerHealth, this);
                    break;
                case ShootDirection.Right:
                    result = ServerNetwork.Instance.SpawnMoneyMaker(_heroColor, _positionOnMap + Vector2Int.right, _moneyMakerHealth, this);
                    break;
                case ShootDirection.Forward:
                    result = ServerNetwork.Instance.SpawnMoneyMaker(_heroColor, _positionOnMap + Vector2Int.up, _moneyMakerHealth, this);
                    break;
                case ShootDirection.Backward:
                    result = ServerNetwork.Instance.SpawnMoneyMaker(_heroColor, _positionOnMap + Vector2Int.down, _moneyMakerHealth, this);
                    break;
            }

            if (result)
            {
                _money -= _moneyMakerCost;
                TargetRpcPlayBuildSound(connectionToClient);
            }
        }
    }

    [Command]
    public void CommandShoot(ShootDirection direction)
    {
        if (_currentShootCharges > 0)
        {
            float shootRotation = 0;

            switch (direction)
            {
                case ShootDirection.Left:
                    shootRotation = 270;
                    break;

                case ShootDirection.Forward:
                    shootRotation = 0;
                    break;

                case ShootDirection.Right:
                    shootRotation = 90;
                    break;

                case ShootDirection.Backward:
                    shootRotation = 180;
                    break;
            }

            RpcShootEffect(direction);
            var projectile = Instantiate(_shootProjectilePrefab, transform.position, Quaternion.Euler(0, shootRotation, 0));
            projectile.GetComponent<ShootProjectile>().Initialize(_damage, connectionToClient, _crit);
            NetworkServer.Spawn(projectile);

            _currentShootCharges -= 1;
            TargetRpcPlayShootSound(connectionToClient);
        }
    }

    [Server]
    public void ApplyBurn()
    {
        float percentDamage = _health * 0.05f;
        int damage = 5 + Mathf.RoundToInt(percentDamage);

        ApplyDamage(damage);
    }

    [ClientRpc]
    private void RpcShootEffect(ShootDirection direction)
    {
        if (_shootTween != null)
        {
            _shootTween.Kill(true);
        }

        switch (direction)
        {
            case ShootDirection.Left:
                _shootEffectLeft.Play();
                _shootTween = transform.DOPunchPosition(-Vector3.left / 5, 0.25f, 1, 0.25f).SetUpdate(true);
                break;

            case ShootDirection.Right:
                _shootEffectRight.Play();
                _shootTween = transform.DOPunchPosition(-Vector3.right / 5, 0.25f, 1, 0.25f).SetUpdate(true);
                break;

            case ShootDirection.Forward:
                _shootEffectForward.Play();
                _shootTween = transform.DOPunchPosition(-Vector3.forward / 5, 0.25f, 1, 0.25f).SetUpdate(true);
                break;

            case ShootDirection.Backward:
                _shootEffectBackward.Play();
                _shootTween = transform.DOPunchPosition(-Vector3.back / 5, 0.25f, 1, 0.25f).SetUpdate(true);
                break;
        }
    }

    [Server]
    public void IncreaseMoney(int money)
    {
        _money += money;
        RpcIncreaseMoney(money);
    }

    [Server]
    public void Initialize(Vector2Int position, int heroId, HeroColor color, NetworkConnectionToClient conn)
    {
        _isInitialized = true;

        transform.position = new Vector3(position.x, 1, position.y);
        _heroId = heroId;
        _heroColor = color;
        _positionOnMap = new Vector2Int(position.x, position.y);

        _moveCharges = 1;
        _moveCooldown = 2;
        _currentMoveCharges = _moveCharges;
        _currentMoveCooldown = 0;

        _shootCharges = 1;
        _shootCooldown = 2;
        _currentShootCharges = _shootCharges;
        _currentShootCooldown = 0;

        _damage = 1;
        _health = 400;
        _crit = 0;
        _healthRegen = 0.1f;

        _money = 0;
        _income = 1;

        _wallCost = 150;
        _wallHealth = 1;

        _moneyMakerCost = 300;
        _moneyMakerHealth = 3;
    }

    [Server]
    public bool IsInitialized()
    {
        return _isInitialized;
    }

    public HeroColor GetHeroColor()
    {
        return _heroColor;
    }

    [Server]
    public Vector2Int GetPositionOnMap()
    {
        return _positionOnMap;
    }

    [Server]
    public void UpdatePositionOnMap(Vector2Int newPosition)
    {
        _positionOnMap = newPosition;

        _audioSource.PlayOneShot(_moveSound);
    }

    [Server]
    public void ApplyDamage(int damage)
    {
        _health -= damage;

        RpcApplyDamage(damage);

        if (_health <= 0)
        {
            ServerNetwork.Instance.UnblockTile(_positionOnMap);
            ServerNetwork.Instance.PlayerDie(this);
            Destroy(gameObject);
        }
    }

    [ClientRpc]
    private void RpcApplyDamage(int damage)
    {
        _audioSource.PlayOneShot(_damageSound);
        var info = Instantiate(_playerDamageInfoPrefab, transform);
        info.GetComponent<TMP_Text>().text = $"-{damage}";

        StartCoroutine(ApplyDamageAnimation());
    }

    [ClientRpc]
    private void RpcIncreaseMoney(int money)
    {
        _audioSource.PlayOneShot(_moneySound);
        var info = Instantiate(_playerDamageInfoPrefab, transform);
        info.GetComponent<TMP_Text>().text = $"+{money}";
        info.GetComponent<TMP_Text>().color = _colorGold;
        info.GetComponent<TMP_Text>().fontSize = 4;
    }


    private IEnumerator ApplyDamageAnimation()
    {
        var wait = new WaitForSeconds(0.1f);

        _playerMesh.material.SetFloat("_HitAmount", 1);
        yield return wait;
        _playerMesh.material.SetFloat("_HitAmount", 0);
    }

    private void GameTimeUpdated(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _gameTime.UpdateGameTime(newValue, _gameTimeMinutes);
        }
    }

    private void LevelUpCostChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateLevelUpCost(newValue);
        }
    }

    private void LevelChanged(int oldValue, int newValue)
    {
        _playerInfo.UpdateLevel(newValue);
    }

    private void DamageChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateDamage(newValue);
        }
    }

    private void CritChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateCrit(newValue);
        }
    }

    private void RegenChanged(float oldValue, float newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateRegen(newValue);
        }
    }

    private void HealthChanged(float oldValue, float newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateHealth((int)newValue);
        }
        _playerInfo.UpdateHealth((int)newValue);
    }

    private void MoneyChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateMoney(newValue);
        }
    }

    private void IncomeChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateIncome(newValue);
        }
    }

    private void MoveChargesChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateMoveCharges(newValue);
        }
    }

    private void MoveCooldownChanged(float oldValue, float newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateMoveCooldown(newValue);
        }
    }

    private void CurrentMoveChargesChanged(int oldValue, int newValue)
    {
        _playerInfo.UpdateMoveCharges(newValue);
    }

    private void MoveChargesCooldownChanged(float oldValue, float newValue)
    {
        _playerInfo.UpdateMoveCooldown(newValue, _moveCooldown);
    }

    private void ShootChargesChanged(int oldValue, int newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateShootCharges(newValue);
        }
    }

    private void ShootCooldownChanged(float oldValue, float newValue)
    {
        if (isOwned)
        {
            _playerStats.UpdateShootCooldown(newValue);
        }
    }

    private void CurrentShootChargesChanged(int oldValue, int newValue)
    {
        _playerInfo.UpdateShootCharges(newValue);
    }

    private void ShootChargesCooldownChanged(float oldValue, float newValue)
    {
        _playerInfo.UpdateShootCooldown(newValue, _shootCooldown);
    }

    private void HeroColorChanged(HeroColor oldValue, HeroColor newValue)
    {
        var materials = _playerMesh.materials;

        switch (newValue)
        {
            case HeroColor.Red:
                materials[0] = _colorRed;
                break;
            case HeroColor.Blue:
                materials[0] = _colorBlue;
                break;
            case HeroColor.Green:
                materials[0] = _colorGreen;
                break;
            case HeroColor.Yellow:
                materials[0] = _colorYellow;
                break;
        }

        _playerMesh.materials = materials;

        _playerInfo.InitializeColor(newValue);
    }

    private void HeroIdChanged(int oldValue, int newValue)
    {
        var materials = _avatarMesh.materials;
        materials[0] = _heroAvatars[newValue];
        _avatarMesh.materials = materials;
    }
}

public enum PlayerState
{
    Move,
    Shoot,
    None,
    BuildMoney,
    BuildWall
}

public enum ShootDirection
{
    Left,
    Right,
    Forward,
    Backward
}