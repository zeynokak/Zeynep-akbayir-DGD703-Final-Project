using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] float hoverScale = 1.06f;
    [SerializeField] float punchStrength = 0.18f;
    [SerializeField] float punchDuration = 0.35f;

    Button button;
    Vector3 baseScale = Vector3.one;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Punch);
    }

    void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
    }

    public void Punch()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(Vector3.one * punchStrength, punchDuration, 8, 0.6f)
            .SetUpdate(true)
            .SetLink(gameObject);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClick();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;
        transform.DOKill();
        transform.DOScale(baseScale * hoverScale, 0.15f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(baseScale, 0.15f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }
}
