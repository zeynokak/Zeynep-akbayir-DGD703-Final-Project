using DG.Tweening;
using UnityEngine;

// slow drifting sweets in the menu background
public class FloatingDecor : MonoBehaviour
{
    [SerializeField] float floatDistance = 30f;
    [SerializeField] float spinAngle = 12f;
    [SerializeField] Vector2 durationRange = new Vector2(2.2f, 3.6f);

    void Start()
    {
        var rect = (RectTransform)transform;
        float duration = Random.Range(durationRange.x, durationRange.y);
        float delay = Random.Range(0f, 1.2f);

        rect.DOAnchorPosY(rect.anchoredPosition.y + floatDistance, duration)
            .SetDelay(delay)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);

        rect.localRotation = Quaternion.Euler(0f, 0f, -spinAngle);
        rect.DOLocalRotate(new Vector3(0f, 0f, spinAngle), duration * 1.3f)
            .SetDelay(delay)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}
