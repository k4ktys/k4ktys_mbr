using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class InfoOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CanvasGroup _infoPanel;

    private IEnumerator ShowInfoPanel()
    {
        float time = 0f;
        _infoPanel.alpha = 0f;
        _infoPanel.gameObject.SetActive(true);

        while (time < 0.15f)
        {
            time += Time.deltaTime;
            _infoPanel.alpha = Mathf.Lerp(0f, 1f, time / 0.15f);
            yield return null;
        }

        _infoPanel.alpha = 1f;
    }

    private IEnumerator HideInfoPanel()
    {
        float time = 0f;
        _infoPanel.alpha = 1f;

        while (time < 0.15f)
        {
            time += Time.deltaTime;
            _infoPanel.alpha = Mathf.Lerp(1f, 0f, time / 0.15f);
            yield return null;
        }

        _infoPanel.alpha = 0f;
        _infoPanel.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartCoroutine(ShowInfoPanel());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartCoroutine(HideInfoPanel());
    }
}
