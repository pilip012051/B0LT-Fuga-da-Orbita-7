using UnityEngine;

/// <summary>Robô-esteira: patrulha o chão e vira ao encontrar parede ou borda.</summary>
public class EnemyWalker : Enemy
{
    public float speed = 2f;
    int dir = -1;

    void FixedUpdate()
    {
        if (dead) return;
        Vector2 pos = rb.position;
        bool wall = Probe(pos + Vector2.down * 0.2f, Vector2.right * dir, 0.55f);
        bool ground = Probe(pos + new Vector2(dir * 0.5f, 0f), Vector2.down, 0.75f);
        if (wall || !ground) dir = -dir;

        rb.MovePosition(pos + Vector2.right * dir * speed * Time.fixedDeltaTime);
        if (sr) sr.flipX = dir < 0;
    }

    static bool Probe(Vector2 origin, Vector2 direction, float dist)
    {
        foreach (var h in Physics2D.RaycastAll(origin, direction, dist))
            if (Phys.IsSolid(h.collider)) return true;
        return false;
    }
}
