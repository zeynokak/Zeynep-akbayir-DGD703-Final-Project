using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Sweet : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] float radiusFactor = 0.38f;

    RectTransform rect;
    RectTransform playArea;
    PlayerController player;
    SweetSpawner spawner;

    float fallSpeed;
    float spinSpeed;
    float wobbleSeed;
    float baseX;
    bool finished;
    bool isCoin;

    public bool IsCoin => isCoin;

    public void Launch(SweetSpawner owner, RectTransform area, PlayerController target, Sprite sprite, float speed, float size, float x, bool coin = false)
    {
        isCoin = coin;
        spawner = owner;
        playArea = area;
        player = target;
        fallSpeed = speed;
        spinSpeed = Random.Range(-120f, 120f);
        wobbleSeed = Random.Range(0f, 10f);

        rect = (RectTransform)transform;
        image.sprite = sprite;
        rect.sizeDelta = new Vector2(size, size);
        baseX = x;
        rect.anchoredPosition = new Vector2(x, playArea.rect.height * 0.5f + size);
        rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        rect.localScale = Vector3.zero;
        rect.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    void Update()
    {
        if (finished) return;
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        float y = rect.anchoredPosition.y - fallSpeed * Time.deltaTime;
        float x = baseX + Mathf.Sin((Time.time + wobbleSeed) * 3f) * 12f;
        rect.anchoredPosition = new Vector2(x, y);
        if (isCoin)
        {
            // coins flip around instead of spinning
            rect.localRotation = Quaternion.identity;
            rect.localScale = new Vector3(Mathf.Cos((Time.time + wobbleSeed) * 5f), 1f, 1f);

            if (Touches(player))
            {
                Collect();
                gm.CollectCoin();
                return;
            }
        }
        else
        {
            rect.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }

        if (!isCoin && !player.IsInvincible && Touches(player))
        {
            Burst();
            gm.PlayerHit();
            return;
        }

        if (y < -playArea.rect.height * 0.5f - rect.rect.height)
        {
            finished = true;
            if (!isCoin) gm.AddScore(1);
            spawner.Remove(this);
            Destroy(gameObject);
        }
    }

    bool Touches(PlayerController p)
    {
        float radius = rect.rect.width * radiusFactor + p.HitRadius;
        return (rect.anchoredPosition - p.Position).sqrMagnitude < radius * radius;
    }

    void Collect()
    {
        finished = true;
        spawner.Remove(this);

        rect.DOKill();
        rect.localScale = Vector3.one;
        DOTween.Sequence()
            .Append(rect.DOAnchorPos(player.Position + new Vector2(0f, 120f), 0.2f).SetEase(Ease.OutQuad))
            .Join(rect.DOScale(1.6f, 0.2f).SetEase(Ease.OutBack))
            .Append(rect.DOScale(0f, 0.15f).SetEase(Ease.InBack))
            .Join(image.DOFade(0f, 0.15f))
            .SetLink(gameObject)
            .OnComplete(() => Destroy(gameObject));
    }

    public void Burst()
    {
        if (finished) return;
        finished = true;
        spawner.Remove(this);

        rect.DOKill();
        DOTween.Sequence()
            .Append(rect.DOScale(1.5f, 0.15f).SetEase(Ease.OutQuad))
            .Join(image.DOFade(0f, 0.2f))
            .SetLink(gameObject)
            .OnComplete(() => Destroy(gameObject));
    }
}
