using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

public class ServerNetwork : NetworkBehaviour
{
    public static ServerNetwork Instance;

    [SerializeField] private GameObject _gameLevelContainer;
    [SerializeField] private GameObject _tilePrefab0;
    [SerializeField] private GameObject _tilePrefab1;

    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _treePrefab;

    [SerializeField] private GameObject _barricadePrefab;
    [SerializeField] private GameObject _moneyMakerPrefab;

    private LobbyNetwork _lobbyNetwork;

    private int _mapWidth = 25;
    private int _mapHeight = 25;

    private int _playerCount = 0;
    private int _playersReady = 0;

    private bool _gameInitialized = false;

    private GameTileNetwork[,] _gameTiles;

    private Dictionary<NetworkConnectionToClient, GamePlayerNetwork> _playersConn = new();

    private float _treeSpawnCooldown = 30;
    private float _treeSpawnElapsed = 30;

    private float _gameTime = 0;

    private int _deadZone = 0;
    private int _maxDeadZone = 10;

    private float _deadZoneCooldown = 120;
    private float _deadZoneInfoCooldown = 110;
    private float _currentDeadZone = 0;
    private bool _deadZoneInfoShowed = false;

    private List<Vector2Int> _spawnPoints = new()
    {
        new Vector2Int(2, 2),
        new Vector2Int(22, 22),
        new Vector2Int(2, 22),
        new Vector2Int(22, 2)
    };

    private List<HeroColor> _availableHeroColors = new()
    {
        HeroColor.Red,
        HeroColor.Blue,
        HeroColor.Green,
        HeroColor.Yellow
    };

    private void Start()
    {
        _lobbyNetwork = FindAnyObjectByType<LobbyNetwork>();
    }

    private void Update()
    {
        if (_gameInitialized)
        {
            if (_treeSpawnElapsed >= _treeSpawnCooldown && _deadZone <= 4)
            {
                _treeSpawnElapsed = 0;
                for (int i = 0; i < 3; i++)
                {
                    SpawnTreeRandom();
                }
            }

            if (_currentDeadZone >= _deadZoneInfoCooldown && !_deadZoneInfoShowed)
            {
                _deadZoneInfoShowed = true;
                _lobbyNetwork.RpcInitEvent("Ground will burn soon...", Color.red);
                PlayEventSound();
            }

            if (_currentDeadZone >= _deadZoneCooldown)
            {
                _deadZoneInfoShowed = false;
                _currentDeadZone = 0;
                IncreaseDeadZone();
            }

            _currentDeadZone += Time.deltaTime;
            _treeSpawnElapsed += Time.deltaTime;
            _gameTime += Time.deltaTime;
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Instance = this;
    }

    public void AddPlayer(NetworkConnectionToClient conn)
    {
        var p = Instantiate(_playerPrefab, new Vector3(-2000, -2000, -2000), Quaternion.identity);
        NetworkServer.Spawn(p, conn);
        _playersConn.Add(conn, p.GetComponent<GamePlayerNetwork>());
        _playerCount += 1;
    }

    public void RemovePlayer(NetworkConnectionToClient conn)
    {
        if (_playersConn.ContainsKey(conn))
        {
            _playersConn.Remove(conn);
            _playerCount -= 1;
        }
    }

    public void PlayerLevelUped(HeroColor color)
    {
        _lobbyNetwork.RpcPlayerLevelUpInfo(color);
    }

    public void PlayerPickedHero(int heroId, NetworkConnectionToClient conn)
    {
        if (_playersConn[conn].IsInitialized())
        {
            return;
        }

        Vector2Int spawnPosition = _spawnPoints[Random.Range(0, _spawnPoints.Count)];
        HeroColor heroColor = _availableHeroColors[Random.Range(0, _availableHeroColors.Count)];

        _availableHeroColors.Remove(heroColor);
        _spawnPoints.Remove(spawnPosition);

        _playersConn[conn].Initialize(spawnPosition, heroId, heroColor, conn);
        _playersReady += 1;

        _lobbyNetwork.TargetShowGameMenu(conn);

        if (_playersReady >= _playerCount)
        {
            InitializeGameLevel();
        }
    }

    public bool PlayerCanMove(Vector2Int moveDirection, NetworkConnectionToClient playerConn)
    {
        if (_gameInitialized == false)
        {
            return false;
        }

        var playerPosition = _playersConn[playerConn].GetPositionOnMap();
        var positionToMove = playerPosition + moveDirection;

        if (positionToMove.x >= 0 && positionToMove.x < _mapWidth && positionToMove.y >= 0 && positionToMove.y < _mapHeight)
        {
            if (_gameTiles[positionToMove.x, positionToMove.y].IsBlocked() == false)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public void MovePlayer(Vector2Int moveDirection, NetworkConnectionToClient playerConn)
    {
        if (_gameInitialized == false)
        {
            return;
        }

        var player = _playersConn[playerConn];
        var playerPosition = player.GetPositionOnMap();
        _gameTiles[playerPosition.x, playerPosition.y].Unblock();

        var newPosition = playerPosition + moveDirection;
        player.UpdatePositionOnMap(newPosition);
        _gameTiles[newPosition.x, newPosition.y].Block();
    }

    public bool SpawnBarricade(HeroColor color, Vector2Int pos, int health)
    {
        if (_gameTiles[pos.x, pos.y].IsBlocked() || _gameTiles[pos.x, pos.y].IsBonus())
        {
            return false;
        }

        _gameTiles[pos.x, pos.y].Block();
        var barricade = Instantiate(_barricadePrefab, new Vector3(pos.x, 1, pos.y), Quaternion.identity);
        NetworkServer.Spawn(barricade);
        barricade.GetComponent<BarricadeNetwork>().SetColor(color);
        barricade.GetComponent<BarricadeNetwork>().InitHealth(health);
        barricade.GetComponent<BarricadeNetwork>().InitLogicPos(pos);
        return true;
    }

    public bool SpawnMoneyMaker(HeroColor color, Vector2Int pos, int health, GamePlayerNetwork owner)
    {
        if (_gameTiles[pos.x, pos.y].IsBlocked() || _gameTiles[pos.x, pos.y].IsBonus())
        {
            return false;
        }

        _gameTiles[pos.x, pos.y].Block();
        var moneyMaker = Instantiate(_moneyMakerPrefab, new Vector3(pos.x, 1, pos.y), Quaternion.identity);
        NetworkServer.Spawn(moneyMaker);
        moneyMaker.GetComponent<MoneyMakerNetwork>().SetColor(color);
        moneyMaker.GetComponent<MoneyMakerNetwork>().InitHealth(health);
        moneyMaker.GetComponent<MoneyMakerNetwork>().InitLogicPos(pos);
        moneyMaker.GetComponent<MoneyMakerNetwork>().InitOwner(owner);
        return true;
    }

    public void PlayEventSound()
    {
        foreach (var p in _playersConn)
        {
            p.Value.RpcPlayEventSound();
        }
    }

    public void PlayerDie(GamePlayerNetwork player)
    {
        foreach (var p in _playersConn)
        {
            if (p.Value == player)
            {
                _playersConn.Remove(p.Key);
                break;
            }
        }

        switch (player.GetHeroColor())
        {
            case HeroColor.Red:
                _lobbyNetwork.RpcPlayerDieInfo("Red player has died!!!", Color.red);
                break;
            case HeroColor.Blue:
                _lobbyNetwork.RpcPlayerDieInfo("Blue player has died!!!", Color.blue);
                break;
            case HeroColor.Green:
                _lobbyNetwork.RpcPlayerDieInfo("Green player has died!!!", Color.green);
                break;
            case HeroColor.Yellow:
                _lobbyNetwork.RpcPlayerDieInfo("Yellow player has died!!!", Color.yellow);
                break;
        }

        GamePlayerNetwork winPlayer = null;
        foreach (var p in _playersConn)
        {
            winPlayer = p.Value;
        }

        if (_playersConn.Count <= 1)
        {
            if (winPlayer != null)
            {
                _lobbyNetwork.RpcStartWinMenu(winPlayer.GetHeroColor());
            }
        }
    }

    public void UnblockTile(Vector2Int position)
    {
        _gameTiles[position.x, position.y].Unblock();
    }

    private void InitializeGameLevel()
    {
        _gameTiles = new GameTileNetwork[_mapWidth, _mapHeight];

        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                GameObject p;
                if ((x + y) % 2 > 0)
                {
                    p = Instantiate(_tilePrefab0, _gameLevelContainer.transform);
                }
                else
                {
                    p = Instantiate(_tilePrefab1, _gameLevelContainer.transform);
                }

                p.transform.position = new Vector3(x, 0, y);
                NetworkServer.Spawn(p);

                _gameTiles[x, y] = p.GetComponent<GameTileNetwork>();
            }
        }

        foreach (var player in _playersConn)
        {
            Vector2Int playerPosition = player.Value.GetPositionOnMap();
            _gameTiles[playerPosition.x, playerPosition.y].Block();

            player.Value.TargetInitInterface(player.Key);
        }

        for (int i = 0; i < 10; i++)
        {
            SpawnTree(2, 10);
        }

        _gameInitialized = true;
    }

    public void IncreasePlayerMoney(NetworkConnectionToClient player, int money)
    {
        _playersConn[player].IncreaseMoney(money);
    }

    public bool IsGameInitialized()
    {
        return _gameInitialized;
    }

    private void SpawnTreeRandom()
    {
        bool spawned = false;
        int counter = 0;

        while (spawned == false)
        {
            counter += 1;

            if (counter >= 20)
            {
                return;
            }

            int randX = Random.Range(0, _mapWidth);
            int randY = Random.Range(0, _mapHeight);

            if (_gameTiles[randX, randY].IsBlocked() == false && _gameTiles[randX, randY].IsBurning() == false && _gameTiles[randX, randY].IsBonus() == false)
            {
                var p = Instantiate(_treePrefab, new Vector3(randX, 1, randY), Quaternion.identity);
                NetworkServer.Spawn(p);
                _gameTiles[randX, randY].Block();
                p.GetComponent<GameTreeNetwork>().InitLogicPos(new Vector2Int(randX, randY));

                spawned = true;
            }
        }
    }

    private void SpawnTree(int minDistance, int maxDistance)
    {
        LinkedList<int[,]> dists = new();
        List<int[,]> distsList = new();

        foreach (var player in _playersConn)
        {
            var pos = player.Value.GetPositionOnMap();
            var dist = BuildDistanceMap(pos.x, pos.y);
            dists.AddFirst(dist);
            distsList.Add(dist);
        }

        var firstDist = dists.First.Value;
        dists.RemoveFirst();

        Dictionary<int, int> intersections = new();
        foreach (var value in firstDist)
        {
            if (value <= maxDistance && value > 0 && value >= minDistance)
            {
                intersections[value] = 0;
            }
        }

        int count = dists.Count;
        int i = 1;
        while (dists.Count > 0)
        {
            var currentDist = dists.First();
            dists.RemoveFirst();

            foreach (var value in currentDist)
            {
                if (intersections.ContainsKey(value))
                {
                    if (intersections[value] == i - 1)
                    {
                        intersections[value] = i;
                    }
                }
            }

            i++;
        }

        List<int> commonIntersections = new();

        foreach (var value in intersections)
        {
            if (value.Value == count)
            {
                commonIntersections.Add(value.Key);
            }
        }

        int randomDistance = -1;

        try
        {
            randomDistance = commonIntersections[Random.Range(0, commonIntersections.Count)];
        }
        catch (System.Exception e)
        {
            Debug.Log($"Tree can't be spawned: {e.Message}");
        }

        foreach (var d in distsList)
        {
            List<(int, int)> randomPositions = new();

            for (int x = 0; x < _mapWidth; x++)
            {
                for (int y = 0; y < _mapHeight; y++)
                {
                    if (d[x, y] == randomDistance)
                    {
                        randomPositions.Add((x, y));
                    }
                }
            }

            var (sx, sy) = randomPositions[Random.Range(0, randomPositions.Count)];
            var p = Instantiate(_treePrefab, new Vector3(sx, 1, sy), Quaternion.identity);
            p.GetComponent<GameTreeNetwork>().InitLogicPos(new Vector2Int(sx, sy));
            NetworkServer.Spawn(p);
            _gameTiles[sx, sy].Block();
        }
    }

    private void IncreaseDeadZone()
    {
        if (_deadZone > _maxDeadZone)
        {
            return;
        }

        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                if (x == _deadZone || y == _deadZone || x == _mapWidth - 1 - _deadZone || y == _mapHeight - 1 - _deadZone)
                {
                    _gameTiles[x, y].BurnGround();
                }
            }
        }


        _deadZone += 1;
    }

    private int[,] BuildDistanceMap(int startX, int startY)
    {
        int[,] dist = new int[_mapWidth, _mapHeight];
        for (int i = 0; i < _mapWidth; i++)
        {
            for (int j = 0; j < _mapHeight; j++)
            {
                if (_gameTiles[i, j].IsBlocked() || _gameTiles[i, j].IsBonus() || _gameTiles[i, j].IsBurning())
                {
                    dist[i, j] = -2;
                }
                else
                {
                    dist[i, j] = -1;
                }
            }
        }

        Queue<(int, int)> queue = new();
        queue.Enqueue((startX, startY));
        dist[startX, startY] = 0;

        int[] dx = new int[4] { 0, 0, -1, 1 };
        int[] dy = new int[4] { 1, -1, 0, 0 };

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            for (int i = 0; i < 4; i++)
            {
                int nx = cx + dx[i];
                int ny = cy + dy[i];

                if (nx >= 0 && nx < _mapWidth && ny >= 0 && ny < _mapHeight)
                {
                    if (dist[nx, ny] == -1)
                    {
                        dist[nx, ny] = dist[cx, cy] + 1;
                        queue.Enqueue((nx, ny));
                    }
                }
            }
        }

        return dist;
    }
}

public enum HeroColor
{
    Red,
    Blue,
    Green,
    Yellow,
    None
}