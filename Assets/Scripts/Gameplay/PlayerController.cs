using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Chubby jelly cube. Starts fat, gets slimmer with every dodged sweet,
// gets fatter again when it eats (gets hit by) one.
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

    [Header("Chubbiness")]
    [SerializeField] float maxWidthScale = 2.3f;
    [SerializeField] float maxHeightScale = 1.2f;
    [SerializeField] int dodgesToSlim = 32;
    [SerializeField] float fatPerHit = 0.25f;

    [Header("Colours (changes on every coin)")]
    [SerializeField] Color[] jellyColors =
    {
        new Color32(0xDC, 0x90, 0xB7, 0xFF), // pink
        new Color32(0x9E, 0xCD, 0xBB, 0xFF), // mint
        new Color32(0xAD, 0xC4, 0xDB, 0xFF), // blue
        new Color32(0xC9, 0xB6, 0xE4, 0xFF), // lavender
        new Color32(0xF7, 0xD5, 0x8B, 0xFF), // lemon
        new Color32(0xF4, 0xB1, 0x83, 0xFF), // peach
    };

    [Header("Jelly")]
    [SerializeField] float jellyAlpha = 0.82f;
    [SerializeField] float stiffness = 170f;
    [SerializeField] float damping = 7f;

    RectTransform rect;
    Image bodyImage;
    Vector2 baseSize;
    Vector2 faceRest;

    float velocity;
    float lastVelocity;
    float invincibleTimer;
    bool pointerDragging;

    int colorIndex;
    float fat = 1f;
    float shownFat = 1f;

    // squash spring: + = wider/flatter, - = taller/thinner
    float squash, squashVel, squashRest;
    float lean, leanVel;
    bool ended;

    public bool IsInvincible => invincibleTimer > 0f;
    public float HitRadius => hitRadius * Mathf.Lerp(1f, maxWidthScale * 0.9f, shownFat);
    public Vector2 Position => rect.anchoredPosition;

    void Awake()
    {
        rect = (RectTransform)transform;
        bodyImage = body.GetComponent<Image>();
        baseSize = body.sizeDelta;
        faceRest = face.anchoredPosition;

        bodyImage.color = WithAlpha(jellyColors[0]);

        ApplySize();
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (invincibleTimer > 0f) invincibleTimer -= dt;

        var gm = GameManager.Instance;
        bool canMove = gm != null && gm.IsPlaying;

        float halfWidth = playArea.rect.width * 0.5f - rect.rect.width * 0.5f - 20f;
        float target = canMove ? ReadInput() : 0f;
        velocity = Mathf.MoveTowards(velocity, target * maxSpeed, acceleration * dt);

        float x = Mathf.Clamp(rect.anchoredPosition.x + velocity * dt, -halfWidth, halfWidth);
        if (Mathf.Abs(x) >= halfWidth) velocity = 0f;
        rect.anchoredPosition = new Vector2(x, -playArea.rect.height * 0.5f + groundOffset);

        if (dt <= 0f) return;

        // starting / stopping makes the jelly wobble, fatter = wobblier
        float wobble = 1f + shownFat * 0.6f;
        squashVel += Mathf.Abs(velocity - lastVelocity) / maxSpeed * 2.2f * wobble;
        lastVelocity = velocity;

        Spring(ref squash, ref squashVel, squashRest, dt);
        Spring(ref lean, ref leanVel, -velocity / maxSpeed * 14f, dt);

        shownFat = Mathf.MoveTowards(shownFat, fat, dt * 1.5f);
        ApplySize();

        float breathe = ended ? 0f : Mathf.Sin(Time.time * 3.2f) * 0.025f * wobble;
        float s = Mathf.Clamp(squash + breathe, -0.45f, 0.6f);
        body.localScale = new Vector3(1f + s, 1f - s * 0.8f, 1f);
        body.localRotation = Quaternion.Euler(0f, 0f, lean);

        face.anchoredPosition = Vector2.Lerp(face.anchoredPosition, faceRest + new Vector2(velocity / maxSpeed * 10f, 0f), 12f * dt);
    }

    void Spring(ref float value, ref float vel, float rest, float dt)
    {
        float accel = -stiffness * (value - rest) - damping * vel;
        vel += accel * dt;
        value += vel * dt;
    }

    void ApplySize()
    {
        var size = new Vector2(baseSize.x * Mathf.Lerp(1f, maxWidthScale, shownFat),
                               baseSize.y * Mathf.Lerp(1f, maxHeightScale, shownFat));
        body.sizeDelta = size;
        rect.sizeDelta = new Vector2(size.x, rect.sizeDelta.y);
    }

    // returns -1..1
    float ReadInput()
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

    public void OnSweetDodged()
    {
        fat = Mathf.Max(0f, fat - 1f / dodgesToSlim);
        squashVel -= 1.2f; // little "slimming" stretch
    }

    public void OnCoinCollected()
    {
        colorIndex = (colorIndex + 1) % jellyColors.Length;
        bodyImage.DOKill();
        bodyImage.DOColor(WithAlpha(jellyColors[colorIndex]), 0.35f).SetLink(gameObject);
        squashVel -= 3f; // happy little stretch
        lean += Random.value < 0.5f ? -10f : 10f;
    }

    Color WithAlpha(Color c)
    {
        c.a = jellyAlpha;
        return c;
    }

    public void OnHit()
    {
        invincibleTimer = invincibleTime;
        fat = Mathf.Min(1f, fat + fatPerHit);
        squashVel += 6f;

        bodyGroup.DOKill();
        bodyGroup.alpha = 1f;
        bodyGroup.DOFade(0.3f, 0.1f).SetLoops(Mathf.RoundToInt(invincibleTime / 0.1f), LoopType.Yoyo)
            .SetLink(gameObject)
            .OnComplete(() => bodyGroup.alpha = 1f);
    }

    public void OnGameEnded(bool won)
    {
        ended = true;
        velocity = 0f;
        bodyGroup.DOKill();
        bodyGroup.alpha = 1f;

        if (won)
        {
            squashVel -= 4f;
            body.DOJumpAnchorPos(body.anchoredPosition, 70f, 3, 1.2f).SetLink(gameObject);
        }
        else
        {
            squashRest = 0.35f; // melts into a puddle
            squashVel += 5f;
        }
    }
}
