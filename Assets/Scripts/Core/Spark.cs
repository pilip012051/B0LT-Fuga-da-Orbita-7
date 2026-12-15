using UnityEngine;

public class Spark : MonoBehaviour
{
    public Vector2 velocity;
    public float life = 0.4f;
    float age;
    SpriteRenderer sr;

    void Start() { sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        age += Time.deltaTime;
        velocity += Vector2.down * 9f * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        float k = 1f - age / life;
        transform.localScale = Vector3.one * Mathf.Max(0.05f, k);
        if (sr) { var c = sr.color; c.a = k; sr.color = c; }
        if (age >= life) Destroy(gameObject);
    }
}
