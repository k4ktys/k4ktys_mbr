using DG.Tweening;
using UnityEngine;

public class RotateAnimation : MonoBehaviour
{
    private Vector3 _rotationAxis = new Vector3(0, 360, 0);
    private float _rotationDuration = 3f;

    private float _floatHeight = 0.5f;
    private float _floatDuration = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

        // Бесконечное вращение
        transform
            .DORotate(_rotationAxis, _rotationDuration, RotateMode.FastBeyond360)
            .SetLoops(-1, LoopType.Restart)
            .SetEase(Ease.Linear);

        // Движение вверх-вниз
        transform
            .DOMoveY(startPosition.y + _floatHeight, _floatDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }
}
