using System.Collections;
using UnityEngine;

/// Floating health bar above an enemy, drawn in the world (not on a screen canvas).
/// Put it on the enemy's root object, next to EnemyStats.
/// - Green fill on a dark track, sized to the enemy's hitbox and placed just above it.
/// - Follows the enemy as it hops, and always faces the camera.
/// - Each hit leaves a grey chip showing the health lost, which then fades away.
/// - On death the bar fades out. It comes back full when the enemy respawns.
public class EnemyHealthBar : MonoBehaviour
{
    [Header("Size & Placement")]
    [Tooltip("Gap between the top of the enemy's hitbox and the bottom of the bar, in metres.")]
    public float heightAboveHitbox = 0.3f;
    [Tooltip("Bar width as a multiple of the hitbox width.")]
    public float widthScale = 1f;
    [Tooltip("Above 0: use this width in metres instead of measuring the hitbox.")]
    public float widthOverride = 0f;
    [Tooltip("Bar height in metres.")]
    public float barHeight = 0.13f;
    [Tooltip("Dark border around the fill, in metres.")]
    public float padding = 0.018f;

    [Header("Colours")]
    public Color fillColor = new Color32(70, 215, 85, 255);
    [Tooltip("Same dark track as the player's health and shield bars.")]
    public Color trackColor = new Color(0f, 0f, 0f, 1f);
    public Color chipColor = new Color(1f, 0.12f, 0.12f, 1f);
    [Tooltip("Opacity of the whole bar.")]
    [Range(0f, 1f)] public float opacity = 0.7f;

    [Header("Damage Chip")]
    [Tooltip("Seconds the grey chip stays fully visible after a hit.")]
    public float chipHold = 0.3f;
    [Tooltip("Seconds the grey chip takes to fade away.")]
    public float chipFade = 0.45f;

    [Header("Death & Respawn")]
    [Tooltip("Seconds the bar takes to fade out when the enemy dies.")]
    public float deathFadeTime = 0.6f;
    [Tooltip("Seconds to fade back in after respawning.")]
    public float respawnFadeTime = 0.3f;

    const int TexSize = 34;
    const int Corner = 16;
    static Texture2D roundedTex;

    EnemyStats stats;
    Camera cam;
    Transform bar;
    SpriteRenderer track, chip, fill;
    Sprite trackSprite, innerSprite;
    Coroutine loop;
    float topOffset, width;
    float shown = 1f, chipTop, chipTimer = -1f, deathTimer = -1f, fadeInTimer = -1f;
    bool wasDead, initialized;

    void Start()
    {
        Measure();
        Build();
        loop = StartCoroutine(Loop());
    }

    void OnEnable()
    {
        if (bar == null) return;
        bar.gameObject.SetActive(true);
        if (loop != null) StopCoroutine(loop);
        loop = StartCoroutine(Loop());
    }

    void OnDisable()
    {
        if (gameObject.activeInHierarchy) return;
        loop = null;
        if (bar) bar.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (bar) Destroy(bar.gameObject);
        if (trackSprite) Destroy(trackSprite);
        if (innerSprite) Destroy(innerSprite);
    }

    IEnumerator Loop()
    {
        while (true)
        {
            Tick(Time.deltaTime);
            yield return null;
        }
    }

    void Tick(float dt)
    {
        if (!bar) return;
        if (!stats) stats = GetComponent<EnemyStats>();
        if (!cam) cam = Camera.main;

        float target = stats ? Mathf.Clamp01(stats.Health / Mathf.Max(0.001f, stats.MaxHealth)) : 1f;
        bool dead = stats && stats.IsDead;

        if (!initialized)
        {
            initialized = true;
            shown = target;
            wasDead = dead;
            if (dead) deathTimer = deathFadeTime;
        }

        if (dead && !wasDead)
        {
            deathTimer = 0f;
            chipTop = chipTimer >= 0f ? Mathf.Max(chipTop, shown) : shown;
            chipTimer = 0f;
            shown = 0f;
        }
        else if (!dead && wasDead)
        {
            deathTimer = -1f;
            chipTimer = -1f;
            shown = target;
            fadeInTimer = 0f;
        }
        else if (!dead)
        {
            if (target < shown - 0.0001f)
            {
                chipTop = chipTimer >= 0f ? Mathf.Max(chipTop, shown) : shown;
                chipTimer = 0f;
            }
            shown = target;
        }
        wasDead = dead;

        float alpha = opacity;
        if (deathTimer >= 0f)
        {
            deathTimer += dt;
            alpha = opacity * (1f - Mathf.Clamp01(deathTimer / Mathf.Max(0.01f, deathFadeTime)));
        }
        if (fadeInTimer >= 0f)
        {
            fadeInTimer += dt;
            float k = Mathf.Clamp01(fadeInTimer / Mathf.Max(0.01f, respawnFadeTime));
            alpha *= k;
            if (k >= 1f) fadeInTimer = -1f;
        }

        float chipAlpha = 0f;
        if (chipTimer >= 0f)
        {
            chipTimer += dt;
            chipAlpha = chipTimer < chipHold ? 1f : 1f - (chipTimer - chipHold) / Mathf.Max(0.01f, chipFade);
            if (chipAlpha <= 0f)
            {
                chipTimer = -1f;
                chipAlpha = 0f;
            }
        }

        if (alpha <= 0.001f)
        {
            track.enabled = chip.enabled = fill.enabled = false;
            return;
        }

        bar.position = transform.position + Vector3.up * (topOffset + heightAboveHitbox + barHeight * 0.5f);
        if (cam) bar.rotation = cam.transform.rotation;

        float innerW = Mathf.Max(0f, width - 2f * padding);
        float innerH = Mathf.Max(0.005f, barHeight - 2f * padding);
        float left = -innerW * 0.5f;

        track.enabled = true;
        track.size = new Vector2(width, barHeight);
        track.color = Fade(trackColor, alpha);

        float fillW = innerW * shown;
        fill.enabled = fillW > 0.002f;
        fill.size = new Vector2(fillW, innerH);
        fill.transform.localPosition = new Vector3(left, 0f, -0.002f);
        fill.color = Fade(fillColor, alpha);

        float chipW = innerW * Mathf.Max(0f, chipTop - shown);
        chip.enabled = chipAlpha > 0f && chipW > 0.002f;
        chip.size = new Vector2(chipW, innerH);
        chip.transform.localPosition = new Vector3(left + fillW, 0f, -0.001f);
        chip.color = Fade(chipColor, alpha * chipAlpha);
    }

    void Measure()
    {
        Bounds b = default;
        bool any = false;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider c in colliders)
            if (c.enabled && !c.isTrigger) Add(ref b, ref any, c.bounds);
        if (!any)
            foreach (Collider c in colliders)
                if (c.enabled) Add(ref b, ref any, c.bounds);
        if (!any)
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
                if (r.enabled && !(r is ParticleSystemRenderer) && !(r is TrailRenderer) && !(r is LineRenderer))
                    Add(ref b, ref any, r.bounds);
        if (!any) b = new Bounds(transform.position + Vector3.up * 0.25f, Vector3.one * 0.5f);

        topOffset = b.max.y - transform.position.y;
        width = widthOverride > 0f ? widthOverride : Mathf.Max(0.2f, Mathf.Max(b.size.x, b.size.z) * widthScale);
    }

    static void Add(ref Bounds b, ref bool any, Bounds more)
    {
        if (!any)
        {
            b = more;
            any = true;
        }
        else b.Encapsulate(more);
    }

    void Build()
    {
        if (!roundedTex) roundedTex = MakeRoundedTexture();
        float inner = Mathf.Max(0.005f, barHeight - 2f * padding);
        trackSprite = MakeSprite(new Vector2(0.5f, 0.5f), barHeight);
        innerSprite = MakeSprite(new Vector2(0f, 0.5f), inner);

        bar = new GameObject(name + "_HealthBar").transform;
        track = MakeLayer("Track", trackSprite, 0);
        chip = MakeLayer("Chip", innerSprite, 1);
        fill = MakeLayer("Fill", innerSprite, 2);
        track.enabled = chip.enabled = fill.enabled = false;
    }

    static Sprite MakeSprite(Vector2 pivot, float height)
    {
        return Sprite.Create(roundedTex, new Rect(0, 0, TexSize, TexSize), pivot, TexSize / height, 0,
            SpriteMeshType.FullRect, new Vector4(Corner, Corner, Corner, Corner));
    }

    SpriteRenderer MakeLayer(string layerName, Sprite sprite, int order)
    {
        var go = new GameObject(layerName);
        go.transform.SetParent(bar, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.sortingOrder = 100 + order;
        sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        sr.receiveShadows = false;
        return sr;
    }

    static Texture2D MakeRoundedTexture()
    {
        var tex = new Texture2D(TexSize, TexSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        var px = new Color32[TexSize * TexSize];
        for (int y = 0; y < TexSize; y++)
        {
            for (int x = 0; x < TexSize; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                Vector2 c = new Vector2(Mathf.Clamp(p.x, Corner, TexSize - Corner), Mathf.Clamp(p.y, Corner, TexSize - Corner));
                float a = Mathf.Clamp01(Corner - Vector2.Distance(p, c) + 0.5f);
                px[y * TexSize + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    static Color Fade(Color c, float a)
    {
        c.a *= a;
        return c;
    }
}
