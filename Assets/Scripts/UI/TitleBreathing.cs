using DG.Tweening;
using UnityEngine;

public class TitleBreathing : MonoBehaviour
{
    [SerializeField] float scaleAmount = 1.05f;
    [SerializeField] float breathDuration = 1.6f;
    [SerializeField] float tiltAngle = 2f;
    [SerializeField] float dropInDelay = 0.2f;

    void Start()
    {
        var rect = (RectTransform)transform;
        Vector2 endPos = rect.anchoredPosition;

        rect.anchoredPosition = endPos + new Vector2(0f, 260f);
        rect.localRotation = Quaternion.Euler(0f, 0f, -tiltAngle);

        rect.DOAnchorPos(endPos, 0.9f)
            .SetDelay(dropInDelay)
            .SetEase(Ease.OutBounce)
            .SetLink(gameObject)
            .OnComplete(StartBreathing);
    }

    void StartBreathing()
    {
        transform.DOScale(scaleAmount, breathDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);

        transform.DOLocalRotate(new Vector3(0f, 0f, tiltAngle), breathDuration * 1.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}
