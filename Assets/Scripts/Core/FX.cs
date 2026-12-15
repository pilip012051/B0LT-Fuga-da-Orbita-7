using UnityEngine;

/// <summary>
/// Feedback visual simples e barato: explosão animada (prefab com Animator) e
/// "estouro" de partículas feitas com sprites, sem depender do sistema de partículas.
/// </summary>
public static class FX
{
    static GameObject explosionPrefab;
    static Sprite sparkSprite;
    static bool loaded;

    static void Load()
    {
        if (loaded) return;
        loaded = true;
        explosionPrefab = Resources.Load<GameObject>("Prefabs/Explosion");
        var tex = Resources.Load<Texture2D>("UI/spark");
        if (tex != null)
        {
            tex.filterMode = FilterMode.Point;
            sparkSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 16f);
        }
    }

    public static void Explosion(Vector2 pos)
    {
        Load();
        if (explosionPrefab != null) Object.Instantiate(explosionPrefab, pos, Quaternion.identity);
    }

    public static void Burst(Vector2 pos, Color color, int count, float speed)
    {
        Load();
        if (sparkSprite == null) return;
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Spark");
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sparkSprite;
            sr.color = color;
            sr.sortingOrder = 30;
            var s = go.AddComponent<Spark>();
            float a = Random.Range(0f, Mathf.PI * 2f);
            s.velocity = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(speed * 0.4f, speed);
            s.life = Random.Range(0.25f, 0.5f);
        }
    }
}
