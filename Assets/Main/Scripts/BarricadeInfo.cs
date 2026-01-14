using TMPro;
using UnityEngine;

public class BarricadeInfo : MonoBehaviour
{
    [SerializeField] private TMP_Text _healthLabel;
    [SerializeField] private TMP_Text _nameLabel;

    public void UpdateHealth(int health)
    {
        _healthLabel.text = $"{health}";
    }

    public void UpdateLabel(string text)
    {
        _nameLabel.text = text;
    }
}
