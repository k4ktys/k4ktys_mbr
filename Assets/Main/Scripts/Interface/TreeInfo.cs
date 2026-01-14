using System.Collections.Generic;
using UnityEngine;

public class TreeInfo : MonoBehaviour
{
    [SerializeField] private List<GameObject> _healthIcons;

    public void UpdateHealth(int health)
    {
        foreach (var item in _healthIcons)
        {
            item.SetActive(false);
        }

        for (int i = 0; i < health; i++)
        {
            _healthIcons[i].SetActive(true);
        }
    }
}
