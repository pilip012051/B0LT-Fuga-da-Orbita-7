using UnityEngine;

/// <summary>Drone voador: patrulha na horizontal com um leve balanço vertical.</summary>
public class EnemyFlyer : Enemy
{
    public float range = 2.5f;
    public float speed = 1.6f;
    public float bobAmplitude = 0.35f;
    Vector2 origin;
    float t;

    protected override void Awake()
    {
        base.Awake();
        origin = rb.position;
        t = origin.x; // fases diferentes para cada drone
    }

    void FixedUpdate()
    {
        if (dead) return;
        t += Time.fixedDeltaTime;
        float x = Mathf.Sin(t * speed / range) * range;
        float y = Mathf.Sin(t * 3f) * bobAmplitude;
        Vector2 next = origin + new Vector2(x, y);
        if (sr) sr.flipX = next.x < rb.position.x;
        rb.MovePosition(next);
    }
}
