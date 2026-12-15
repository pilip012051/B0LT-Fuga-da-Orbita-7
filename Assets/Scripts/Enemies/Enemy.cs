using UnityEngine;

/// <summary>
/// Base dos inimigos: se o jogador cai por cima, o inimigo é destruído (stomp);
/// qualquer outro contato machuca o jogador.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public abstract class Enemy : MonoBehaviour
{
    public int points = 200;
    protected Rigidbody2D rb;
    protected SpriteRenderer sr;
    protected bool dead;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other) { Contact(other); }
    void OnTriggerStay2D(Collider2D other) { Contact(other); }

    void Contact(Collider2D other)
    {
        if (dead) return;
        var p = other.GetComponent<PlayerController>();
        if (p == null || p.IsDead) return;

        bool falling = p.Velocity.y <= 0.5f;
        bool above = p.Bottom > transform.position.y - 0.1f;
        if (falling && above && !p.IsClimbing)
        {
            Die();
            p.Bounce();
        }
        else
        {
            p.Hurt();
        }
    }

    public void Die()
    {
        dead = true;
        GameState.Score += points;
        GameState.EnemiesDefeated++;
        AudioManager.Play("sfx_stomp");
        FX.Explosion(transform.position);
        FX.Burst(transform.position, new Color(1f, 0.6f, 0.2f), 12, 4f);
        HUD.Popup(transform.position, "+" + points, new Color(1f, 0.8f, 0.4f));
        CameraFollow.Shake(0.12f, 0.12f);
        Destroy(gameObject);
    }
}
