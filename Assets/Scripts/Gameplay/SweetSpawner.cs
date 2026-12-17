using System.Collections.Generic;
using UnityEngine;

public class SweetSpawner : MonoBehaviour
{
    [SerializeField] Sweet sweetPrefab;
    [SerializeField] Sprite[] sweetSprites;
    [SerializeField] Sprite coinSprite;
    [SerializeField] Vector2 coinInterval = new Vector2(2.5f, 4f);
    [SerializeField] RectTransform playArea;
    [SerializeField] PlayerController player;

    [Header("Difficulty (start -> end of round)")]
    [SerializeField] Vector2 spawnInterval = new Vector2(0.85f, 0.32f);
    [SerializeField] Vector2 fallSpeed = new Vector2(420f, 880f);
    [SerializeField] Vector2 sweetSize = new Vector2(110f, 140f);

    readonly List<Sweet> active = new List<Sweet>();
    bool running;
    float timer;
    float lastX;
    float coinTimer;

    public void Begin()
    {
        running = true;
        timer = 0.3f;
        coinTimer = Random.Range(coinInterval.x, coinInterval.y);
    }

    public void Stop()
    {
        running = false;
    }

    public void ClearAll()
    {
        for (int i = active.Count - 1; i >= 0; i--)
            active[i].Burst();
        active.Clear();
    }

    public void Remove(Sweet sweet)
    {
        active.Remove(sweet);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (!running || gm == null || !gm.IsPlaying) return;

        float t = gm.Progress;

        coinTimer -= Time.deltaTime;
        if (coinTimer <= 0f && coinSprite != null)
        {
            coinTimer = Random.Range(coinInterval.x, coinInterval.y);
            Spawn(t, true);
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Mathf.Lerp(spawnInterval.x, spawnInterval.y, t) * Random.Range(0.8f, 1.2f);

        Spawn(t);
        // later in the round sometimes two fall at once
        if (t > 0.5f && Random.value < 0.25f)
            Spawn(t);
    }

    void Spawn(float t, bool coin = false)
    {
        float size = coin ? 100f : Random.Range(sweetSize.x, sweetSize.y);
        float half = playArea.rect.width * 0.5f - size;

        // don't drop two sweets in almost the same spot
        float x = lastX;
        for (int i = 0; i < 5 && Mathf.Abs(x - lastX) < size; i++)
            x = Random.Range(-half, half);
        lastX = x;

        float speed = Mathf.Lerp(fallSpeed.x, fallSpeed.y, t) * Random.Range(0.85f, 1.15f);
        if (coin) speed *= 0.75f; // a bit slower so it is catchable
        Sprite sprite = coin ? coinSprite : sweetSprites[Random.Range(0, sweetSprites.Length)];

        Sweet sweet = Instantiate(sweetPrefab, playArea);
        sweet.transform.SetSiblingIndex(0);
        sweet.Launch(this, playArea, player, sprite, speed, size, x, coin);
        active.Add(sweet);
    }
}
