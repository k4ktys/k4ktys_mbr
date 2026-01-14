using DG.Tweening;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    private void Start()
    {
        transform.DOScale(new Vector3(0.85f, 1.05f, 0.85f), 2f).SetLoops(-1, LoopType.Yoyo);
    }
}
