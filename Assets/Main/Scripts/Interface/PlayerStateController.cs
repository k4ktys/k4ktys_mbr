using DG.Tweening;
using UnityEngine;

public class PlayerStateController : MonoBehaviour
{
    [SerializeField] private RectTransform _stateMove;
    [SerializeField] private RectTransform _stateShoot;
    [SerializeField] private RectTransform _stateBuildMoney;
    [SerializeField] private RectTransform _stateBuildWall;

    private RectTransform _previousState;
    private PlayerState _previousPlayerState = PlayerState.None;

    private Tween _currentTween;
    private Tween _currentTweenScale;

    public void ChangeState(PlayerState state)
    {
        if (_previousPlayerState == state)
        {
            return;
        }

        _previousPlayerState = state;
        _currentTween?.Kill(true);
        _currentTweenScale?.Kill(true);

        if (_previousState != null)
        {
            _previousState.DOAnchorPosY(_previousState.anchoredPosition.y - 20, 0.25f);
            _previousState.DOScale(new Vector3(1, 1, 1), 0.25f);
        }

        switch (state)
        {
            case PlayerState.Move:
                _currentTween = _stateMove.DOAnchorPosY(_stateMove.anchoredPosition.y + 20, 0.25f);
                _currentTweenScale = _stateMove.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.25f);
                _previousState = _stateMove;
                break;
            case PlayerState.Shoot:
                _currentTween = _stateShoot.DOAnchorPosY(_stateShoot.anchoredPosition.y + 20, 0.25f);
                _currentTweenScale = _stateShoot.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.25f);
                _previousState = _stateShoot;
                break;
            case PlayerState.BuildMoney:
                _currentTween = _stateBuildMoney.DOAnchorPosY(_stateBuildMoney.anchoredPosition.y + 20, 0.25f);
                _currentTweenScale = _stateBuildMoney.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.25f);
                _previousState = _stateBuildMoney;
                break;
            case PlayerState.BuildWall:
                _currentTween = _stateBuildWall.DOAnchorPosY(_stateBuildWall.anchoredPosition.y + 20, 0.25f);
                _currentTweenScale = _stateBuildWall.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.25f);
                _previousState = _stateBuildWall;
                break;
        }
    }
}
