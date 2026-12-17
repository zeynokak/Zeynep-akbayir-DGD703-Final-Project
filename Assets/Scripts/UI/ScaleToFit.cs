using UnityEngine;

// Shrinks a fixed-size window when the screen gets too narrow (e.g. portrait in Free Aspect)
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class ScaleToFit : MonoBehaviour
{
    [SerializeField] float margin = 40f;

    RectTransform rect;
    RectTransform parent;

    void OnEnable()
    {
        rect = (RectTransform)transform;
        parent = rect.parent as RectTransform;
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        if (rect == null || parent == null) return;

        Vector2 available = parent.rect.size - Vector2.one * margin * 2f;
        Vector2 size = rect.rect.size;
        if (size.x <= 0f || size.y <= 0f) return;

        float scale = Mathf.Min(1f, available.x / size.x, available.y / size.y);
        rect.localScale = new Vector3(scale, scale, 1f);
    }
}
