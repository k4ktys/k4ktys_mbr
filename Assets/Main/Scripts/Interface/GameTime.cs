using TMPro;
using UnityEngine;

public class GameTime : MonoBehaviour
{
    [SerializeField] private TMP_Text _label;

    public void UpdateGameTime(int seconds, int minutes)
    {
        string s = "";
        string m = "";

        if (seconds <= 9)
        {
            s = $"0{seconds}";
        } else
        {
            s = $"{seconds}";
        }

        if (minutes <= 9)
        {
            m = $"0{minutes}";
        }
        else
        {
            m = $"{minutes}";
        }

        _label.text = $"{m}:{s}";
    }
}
