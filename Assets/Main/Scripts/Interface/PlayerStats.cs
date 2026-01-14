using TMPro;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] TMP_Text _moveCharges;
    [SerializeField] TMP_Text _moveCooldown;

    [SerializeField] TMP_Text _shootCharges;
    [SerializeField] TMP_Text _shootCooldown;

    [SerializeField] TMP_Text _damageText;
    [SerializeField] TMP_Text _critText;

    [SerializeField] TMP_Text _healthText;
    [SerializeField] TMP_Text _regenText;

    [SerializeField] TMP_Text _moneyText;
    [SerializeField] TMP_Text _incomeText;
    [SerializeField] TMP_Text _levelUpCostText;

    public void UpdateLevelUpCost(int value)
    {
        _levelUpCostText.text = $"{value}G";
    }

    public void UpdateMoveCharges(int value)
    {
        _moveCharges.text = $"{value}";
    }

    public void UpdateMoveCooldown(float value)
    {
        _moveCooldown.text = $"{value}s";
    }

    public void UpdateShootCharges(int value)
    {
        _shootCharges.text = $"{value}";
    }

    public void UpdateShootCooldown(float value)
    {
        _shootCooldown.text = $"{value}s";
    }

    public void UpdateDamage(int damage)
    {
        _damageText.text = $"{damage}";
    }

    public void UpdateCrit(int crit)
    {
        _critText.text = $"{crit}%";
    }

    public void UpdateHealth(int health)
    {
        _healthText.text = $"{health}";
    }

    public void UpdateRegen(float regen)
    {
        _regenText.text = $"+{regen}s";
    }

    public void UpdateMoney(int money)
    {
        _moneyText.text = $"{money}";
    }

    public void UpdateIncome(int income)
    {
        _incomeText.text = $"+{income}";
    }
}
