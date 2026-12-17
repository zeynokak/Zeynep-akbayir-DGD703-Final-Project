using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] RectTransform playArea;
    [SerializeField] RectTransform body;
    [SerializeField] CanvasGroup bodyGroup;
    [SerializeField] RectTransform face;

    [Header("Movement")]
    [SerializeField] float maxSpeed = 1500f;
    [SerializeField] float acceleration = 9000f;
    [SerializeField] float groundOffset = 150f;
    [SerializeField] float hitRadius = 52f;

    [SerializeField] float invincibleTime = 1.2f;

    RectTransform rect;
    float velocity;
    float invincibleTimer;
    bool pointerDragging;
    Vector2 faceRest;

    public bool IsInvincible => invincibleTimer > 0f;
    public float HitRadius => hitRadius;
    public Vector2 Position => rect.anchoredPosition;

    void Awake()
    {
        rect = (RectTransform)transform;
        faceRest = face.anchoredPosition;
    }

    void Start()
    {
        // little idle bounce so it doesn't look dead during the countdown
        body.DOScaleY(0.94f, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    void Update()
    {
        float bottom = -playArea.rect.height * 0.5f + groundOffset;
        float halfWidth = playArea.rect.width * 0.5f - rect.rect.width * 0.5f - 20f;

        if (invincibleTimer > 0f) invincibleTimer -= Time.deltaTime;

        var gm = GameManager.Instance;
        bool canMove = gm != null && gm.IsPlaying;

        float target = canMove ? ReadInput(halfWidth) : 0f;
        velocity = Mathf.MoveTowards(velocity, target * maxSpeed, acceleration * Time.deltaTime);

        float x = Mathf.Clamp(rect.anchoredPosition.x + velocity * Time.deltaTime, -halfWidth, halfWidth);
        if (Mathf.Abs(x) >= halfWidth) velocity = 0f;
        rect.anchoredPosition = new Vector2(x, bottom);

        // lean into the movement, eyes look where we go
        float lean = -velocity / maxSpeed * 12f;
        body.localRotation = Quaternion.Lerp(body.localRotation, Quaternion.Euler(0f, 0f, lean), 12f * Time.deltaTime);
        face.anchoredPosition = Vector2.Lerp(face.anchoredPosition, faceRest + new Vector2(velocity / maxSpeed * 10f, 0f), 12f * Time.deltaTime);
    }

    // returns -1..1
    float ReadInput(float halfWidth)
    {
        float dir = 0f;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) dir -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) dir += 1f;
        }
        if (dir != 0f) return dir;

        var pointer = Pointer.current;
        if (pointer == null) return 0f;

        if (pointer.press.wasPressedThisFrame)
            pointerDragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        if (!pointer.press.isPressed)
            pointerDragging = false;
        if (!pointerDragging) return 0f;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(playArea, pointer.position.ReadValue(), null, out Vector2 local);
        float diff = local.x - rect.anchoredPosition.x;
        return Mathf.Clamp(diff / 120f, -1f, 1f);
    }

    public void OnHit()
    {
        invincibleTimer = invincibleTime;

        body.DOKill(true);
        body.localScale = Vector3.one;
        body.DOPunchScale(new Vector3(0.35f, -0.3f, 0f), 0.4f, 8).SetLink(gameObject)
            .OnComplete(() => body.DOScaleY(0.94f, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));

        bodyGroup.DOKill();
        bodyGroup.alpha = 1f;
        bodyGroup.DOFade(0.25f, 0.1f).SetLoops(Mathf.RoundToInt(invincibleTime / 0.1f), LoopType.Yoyo)
            .SetLink(gameObject)
            .OnComplete(() => bodyGroup.alpha = 1f);
    }

    public void OnGameEnded(bool won)
    {
        velocity = 0f;
        bodyGroup.DOKill();
        bodyGroup.alpha = 1f;
        body.DOKill();
        body.localScale = Vector3.one;

        if (won)
            body.DOJumpAnchorPos(body.anchoredPosition, 70f, 3, 1.2f).SetLink(gameObject);
        else
            body.DOScale(new Vector3(1.3f, 0.6f, 1f), 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
