using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InterfaceController : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _lobbyMenu;
    [SerializeField] private GameObject _draftMenu;
    [SerializeField] private GameObject _disconnectMenu;
    [SerializeField] private GameObject _gameMenu;
    [SerializeField] private GameObject _winMenu;

    [SerializeField] private GameObject _errorMenuContainer;
    [SerializeField] private GameObject _errorMenu;

    [SerializeField] private TMP_Text _playerCountText;
    [SerializeField] private TMP_Text _waitingForPlayersText;
    [SerializeField] private TMP_Text _winLabel;
    [SerializeField] private Color _colorRed;
    [SerializeField] private Color _colorBlue;
    [SerializeField] private Color _colorGreen;
    [SerializeField] private Color _colorYellow;

    [SerializeField] private GameObject _eventsContainer;
    [SerializeField] private GameObject _eventPrefab;

    private void Start()
    {
        StartCoroutine(WaitingForPlayersAnimation());
    }

    private IEnumerator WaitingForPlayersAnimation()
    {
        WaitForSeconds wait = new WaitForSeconds(0.25f);

        while (true)
        {
            _waitingForPlayersText.text = "Waiting for players";
            yield return wait;
            _waitingForPlayersText.text = "Waiting for players.";
            yield return wait;
            _waitingForPlayersText.text = "Waiting for players..";
            yield return wait;
            _waitingForPlayersText.text = "Waiting for players...";
            yield return wait;
        }
    }

    public void InitEvent(string text, Color color)
    {
        var e = Instantiate(_eventPrefab, _eventsContainer.transform);
        e.GetComponent<TMP_Text>().text = text;
        e.GetComponent<TMP_Text>().color = color;
    }

    public void ShowMainMenu()
    {
        SceneManager.LoadScene(0);
        _mainMenu.SetActive(true);
        _lobbyMenu.SetActive(false);
        _draftMenu.SetActive(false);
        _gameMenu.SetActive(false);
    }

    public void ShowLobbyMenu()
    {
        _mainMenu.SetActive(false);
        _lobbyMenu.SetActive(true);
        _draftMenu.SetActive(false);
        _gameMenu.SetActive(false);
    }

    public void ShowDraftMenu()
    {
        _mainMenu.SetActive(false);
        _lobbyMenu.SetActive(false);
        _draftMenu.SetActive(true);
        _gameMenu.SetActive(false);
    }

    public void ShowDisconnectMenu()
    {
        _disconnectMenu.SetActive(true);
    }

    public void ShowGameMenu()
    {
        _mainMenu.SetActive(false);
        _lobbyMenu.SetActive(false);
        _draftMenu.SetActive(false);
        _gameMenu.SetActive(true);
    }

    public void ShowWinMenu(HeroColor color)
    {
        _mainMenu.SetActive(false);
        _lobbyMenu.SetActive(false);
        _draftMenu.SetActive(false);
        _gameMenu.SetActive(false);

        switch (color)
        {
            case HeroColor.Red:
                _winLabel.text = "Red player fucked in ear everyone !!!";
                _winLabel.color = _colorRed;
                break;
            case HeroColor.Yellow:
                _winLabel.text = "Yellow player fucked in ear everyone !!!";
                _winLabel.color = _colorYellow;
                break;
            case HeroColor.Blue:
                _winLabel.text = "Blue player fucked in ear everyone !!!";
                _winLabel.color = _colorBlue;
                break;
            case HeroColor.Green:
                _winLabel.text = "Green player fucked in ear everyone !!!";
                _winLabel.color = _colorGreen;
                break;
        }

        _winMenu.SetActive(true);
        _winMenu.GetComponent<WinInterface>().Show();
    }

    public void ShowError(string errorInfo)
    {
        var menu = Instantiate(_errorMenu, _errorMenuContainer.transform);
        menu.GetComponentInChildren<ErrorMenu>().gameObject.GetComponent<TMP_Text>().text = errorInfo;
    }

    public void UpdatePlayerCount(int count)
    {
        _playerCountText.text = $"Players: {count}";

        if (count < 2)
        {
            StopAllCoroutines();
            StartCoroutine(WaitingForPlayersAnimation());
        }
    }

    public void UpdateWaitingForPlayersCountdown(int seconds)
    {
        StopAllCoroutines();
        _waitingForPlayersText.text = $"Game starting in {seconds} seconds";
    }
}
