using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlayerDamageInfoAnimation : MonoBehaviour
{
    private TMP_Text _text;

    private void Start()
    {
        _text = GetComponent<TMP_Text>();
        Sequence seq = DOTween.Sequence();

        seq.Join(transform.DOMoveY(transform.position.y + 1f, 0.85f));
        seq.Join(_text.DOFade(0f, 0.85f));
        seq.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}
