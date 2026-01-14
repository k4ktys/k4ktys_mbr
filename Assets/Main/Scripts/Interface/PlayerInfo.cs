using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfo : MonoBehaviour
{
    [SerializeField] private TMP_Text _moveChargesText;
    [SerializeField] private TMP_Text _damageText;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private TMP_Text _levelText;

    [SerializeField] private GameObject _moveChargesTextWrapper;
    [SerializeField] private GameObject _shootChargesTextWrapper;
    [SerializeField] private GameObject _healthTextWrapper;

    [SerializeField] private Image _moveChargesIcon;
    [SerializeField] private Image _damageIcon;
    [SerializeField] private Image _healthIcon;

    [SerializeField] private Color _colorRed;
    [SerializeField] private Color _colorBlue;
    [SerializeField] private Color _colorGreen;
    [SerializeField] private Color _colorYellow;

    private float _moveCooldown = 0;
    private float _currentMoveCooldown = -1;

    private float _shootCooldown = 0;
    private float _currentShootCooldown = -1;

    private Tween _moveChargesTween;
    private Tween _shootChargesTween;
    private Tween _healthTween;

    private void Update()
    {
        _moveChargesIcon.fillAmount = Mathf.Lerp(_moveChargesIcon.fillAmount, 1f / (_currentMoveCooldown / _moveCooldown), Time.deltaTime * 25f);
        _damageIcon.fillAmount = Mathf.Lerp(_damageIcon.fillAmount, 1f / (_currentShootCooldown / _shootCooldown), Time.deltaTime * 25f);
    }

    public void InitializeColor(HeroColor color)
    {
        Color newColor = Color.white;

        switch (color)
        {
            case HeroColor.Red:
                newColor = _colorRed;
                break;
            case HeroColor.Green:
                newColor = _colorGreen;
                break;
            case HeroColor.Blue:
                newColor = _colorBlue;
                break;
            case HeroColor.Yellow:
                newColor = _colorYellow;
                break;
        }

        _moveChargesIcon.color = newColor;
        _moveChargesText.color = newColor;
        _damageIcon.color = newColor;
        _damageText.color = newColor;
        _healthIcon.color = newColor;
        _healthText.color = newColor;
        _levelText.color = newColor;
    }

    public void UpdateLevel(int level)
    {
        _levelText.text = $"Lvl: {level}";
    }

    public void UpdateMoveCooldown(float currentCooldown, float cooldown)
    {
        _moveCooldown = currentCooldown;
        _currentMoveCooldown = cooldown;
    }

    public void UpdateMoveCharges(int charges)
    {
        if (_moveChargesTween != null)
        {
            _moveChargesTween.Kill(true);
        }

        _moveChargesTween = _moveChargesTextWrapper.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.25f, 1, 0.25f);
        _moveChargesText.text = $"{charges}";
    }

    public void UpdateShootCooldown(float currentCooldown, float cooldown)
    {
        _shootCooldown = currentCooldown;
        _currentShootCooldown = cooldown;
    }

    public void UpdateShootCharges(int charges)
    {
        if (_shootChargesTween != null)
        {
            _shootChargesTween.Kill(true);
        }

        _shootChargesTween = _shootChargesTextWrapper.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.25f, 1, 0.25f);
        _damageText.text = $"{charges}";
    }

    public void UpdateHealth(int health)
    {
        if (_healthTween != null)
        {
            _healthTween.Kill(true);
        }

        _healthTween = _healthTextWrapper.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.25f, 1, 0.25f);
        _healthText.text = $"{health}";
    }
}
