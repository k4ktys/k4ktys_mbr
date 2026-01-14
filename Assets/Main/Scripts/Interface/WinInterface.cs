using DG.Tweening;
using UnityEngine;

public class WinInterface : MonoBehaviour
{
    private RectTransform _transform;

    private void Awake()
    {
        _transform = GetComponent<RectTransform>();
    }

    public void Show()
    {
        _transform.localScale = new Vector3(0.1f, 1f, 1f);
        _transform.DOScaleX(1, 0.5f);
    }
}
