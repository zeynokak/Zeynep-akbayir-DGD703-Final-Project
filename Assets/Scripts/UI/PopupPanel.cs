using System;
using DG.Tweening;
using UnityEngine;

// Shared open/close animation for Settings, Pause and Game Over.
// Opens with a pop + fade, closes a bit faster.
[RequireComponent(typeof(CanvasGroup))]
public class PopupPanel : MonoBehaviour
{
    [SerializeField] RectTransform window;
    [SerializeField] float openDuration = 0.35f;
    [SerializeField] float closeDuration = 0.18f;

    CanvasGroup group;
    Sequence current;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    public void Show(Action onShown = null)
    {
        if (group == null) group = GetComponent<CanvasGroup>();

        IsOpen = true;
        gameObject.SetActive(true);
        current?.Kill();

        group.alpha = 0f;
        group.interactable = true;
        group.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.8f;

        current = DOTween.Sequence()
            .Append(group.DOFade(1f, openDuration * 0.6f))
            .Join(window.DOScale(1f, openDuration).SetEase(Ease.OutBack))
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() => onShown?.Invoke());
    }

    public void Hide(Action onHidden = null)
    {
        if (!IsOpen) return;

        IsOpen = false;
        current?.Kill();
        group.interactable = false;

        current = DOTween.Sequence()
            .Append(window.DOScale(0.85f, closeDuration).SetEase(Ease.InBack))
            .Join(group.DOFade(0f, closeDuration))
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                group.blocksRaycasts = false;
                gameObject.SetActive(false);
                onHidden?.Invoke();
            });
    }
}
