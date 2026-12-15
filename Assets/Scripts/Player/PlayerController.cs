using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controle do B0LT: andar, correr, pular (com coyote time e buffer), escalar escadas,
/// atravessar plataformas, receber dano e animar de acordo com o estado.
/// A física roda no FixedUpdate; a leitura de entrada e as animações, no Update.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5f;
    public float runSpeed = 8.5f;
    public float groundAccel = 70f;
    public float airAccel = 45f;

    [Header("Pulo")]
    public float jumpVelocity = 16.8f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;
    public float fallGravityMultiplier = 1.5f;
    public float lowJumpGravityMultiplier = 2.2f;
    public float maxFallSpeed = 20f;

    [Header("Escada")]
    public float climbSpeed = 4.5f;

    [Header("Dano")]
    public float invulnerableTime = 1.6f;

    Rigidbody2D rb;
    BoxCollider2D col;
    SpriteRenderer sr;
    Animator anim;

    float baseGravity;
    float coyote;
    float jumpBuffer;
    float invulnerable;
    float dropThroughTimer;
    bool grounded;
    bool climbing;
    bool dead;
    bool frozen;
    bool ignoringPlatforms;
    int facing = 1;
    Collider2D groundCollider;
    string currentAnim;

    // entrada lida no Update e consumida no FixedUpdate
    float inputX, inputY;
    bool runHeld, jumpHeld;

    public bool IsDead => dead;
    public bool IsClimbing => climbing;
    public bool IsGrounded => grounded;
    public int Facing => facing;
    public Vector2 Velocity => Phys.GetVel(rb);
    public float Bottom => rb.position.y + col.offset.y - col.size.y * 0.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        baseGravity = rb.gravityScale;
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (invulnerable > 0f)
        {
            invulnerable -= Time.deltaTime;
            if (sr) sr.enabled = dead || invulnerable <= 0f || Mathf.Repeat(invulnerable, 0.16f) > 0.08f;
        }

        // queda no vazio
        var lc = LevelController.Instance;
        if (!dead && lc != null && rb.position.y < lc.killY)
            Hurt(true);

        if (dead || frozen)
        {
            inputX = 0; inputY = 0; runHeld = false; jumpHeld = false;
            UpdateAnimation();
            return;
        }

        inputX = Controls.Horizontal;
        inputY = Controls.Vertical;
        runHeld = Controls.Run;
        jumpHeld = Controls.JumpHeld;

        if (Controls.JumpDown)
        {
            // descer pela plataforma atravessável: baixo + pulo
            if (grounded && inputY < -0.5f && groundCollider != null && groundCollider.GetComponent<OneWayPlatform>() != null)
            {
                dropThroughTimer = 0.3f;
                SetIgnorePlatforms(true);
            }
            else
            {
                jumpBuffer = jumpBufferTime;
            }
        }

        if (dropThroughTimer > 0f)
        {
            dropThroughTimer -= Time.deltaTime;
            if (dropThroughTimer <= 0f && !climbing) SetIgnorePlatforms(false);
        }

        HandleLadder();

        if (inputX > 0.1f) facing = 1;
        else if (inputX < -0.1f) facing = -1;
        if (sr && !climbing) sr.flipX = facing < 0;

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        CheckGround();
        float dt = Time.fixedDeltaTime;
        Vector2 v = Phys.GetVel(rb);

        if (dead)
        {
            rb.gravityScale = baseGravity;
            return;
        }

        if (climbing)
        {
            rb.gravityScale = 0f;
            v = new Vector2(inputX * climbSpeed * 0.5f, inputY * climbSpeed);
            Phys.SetVel(rb, v);
            return;
        }

        // horizontal com aceleração (controle responsivo, mas sem "travar")
        float target = inputX * (runHeld ? runSpeed : walkSpeed);
        float accel = grounded ? groundAccel : airAccel;
        v.x = Mathf.MoveTowards(v.x, target, accel * dt);

        // coyote time: ainda dá para pular logo depois de sair da borda
        if (grounded) coyote = coyoteTime;
        else coyote -= dt;
        if (jumpBuffer > 0f) jumpBuffer -= dt;

        if (jumpBuffer > 0f && coyote > 0f)
        {
            v.y = jumpVelocity;
            jumpBuffer = 0f;
            coyote = 0f;
            grounded = false;
            AudioManager.Play("sfx_jump", 0.8f);
            FX.Burst(new Vector2(rb.position.x, Bottom), new Color(0.8f, 0.9f, 1f), 5, 2f);
        }

        // gravidade variável: cai mais rápido e o pulo é curto se soltar o botão
        if (v.y < 0f) rb.gravityScale = baseGravity * fallGravityMultiplier;
        else if (v.y > 0f && !jumpHeld) rb.gravityScale = baseGravity * lowJumpGravityMultiplier;
        else rb.gravityScale = baseGravity;

        if (v.y < -maxFallSpeed) v.y = -maxFallSpeed;
        Phys.SetVel(rb, v);

        // carregar o jogador junto com plataformas móveis
        if (grounded && groundCollider != null)
        {
            var mp = groundCollider.GetComponent<MovingPlatform>();
            if (mp != null)
            {
                Vector2 d = mp.LastDelta;
                if (d.y > 0f) d.y = 0f; // subindo, a própria colisão empurra
                rb.position += d;
            }
        }
    }

    void CheckGround()
    {
        grounded = false;
        groundCollider = null;
        if (climbing) return;

        Vector2 v = Phys.GetVel(rb);
        Vector2 feet = new Vector2(rb.position.x + col.offset.x, Bottom);
        var hits = Physics2D.OverlapBoxAll(feet + Vector2.down * 0.05f, new Vector2(col.size.x * 0.9f, 0.1f), 0f);
        foreach (var h in hits)
        {
            if (!Phys.IsSolid(h)) continue;
            bool oneWay = h.GetComponent<OneWayPlatform>() != null;
            if (oneWay && (ignoringPlatforms || v.y > 0.1f)) continue;
            // o colisor composto cobre a fase inteira; para os demais, só conta o que está abaixo dos pés
            if (!(h is CompositeCollider2D) && h.bounds.max.y > feet.y + 0.12f) continue;
            grounded = true;
            groundCollider = h;
            break;
        }
    }

    // ---------------------------------------------------------------- escadas
    Ladder FindLadder()
    {
        Vector2 center = rb.position + col.offset;
        Vector2 belowFeet = new Vector2(center.x, Bottom - 0.08f);
        foreach (var p in new[] { center, belowFeet })
        {
            foreach (var c in Physics2D.OverlapPointAll(p))
            {
                var l = c.GetComponent<Ladder>();
                if (l != null) return l;
            }
        }
        return null;
    }

    void HandleLadder()
    {
        var ladder = FindLadder();
        if (!climbing)
        {
            if (ladder == null) return;
            bool wantsUp = inputY > 0.5f;
            bool wantsDown = inputY < -0.5f && (!grounded || groundCollider.GetComponent<OneWayPlatform>() != null);
            if (wantsUp || wantsDown) StartClimb(ladder);
        }
        else
        {
            if (ladder == null) { StopClimb(); return; }
            if (jumpBuffer > 0f)
            {
                StopClimb();
                Phys.SetVel(rb, new Vector2(inputX * walkSpeed, jumpVelocity * 0.75f));
                jumpBuffer = 0f;
                AudioManager.Play("sfx_jump", 0.7f);
                return;
            }
            // chegou ao chão descendo e quer sair andando
            if (inputY <= 0f && Mathf.Abs(inputX) > 0.5f && TouchingSolidBelow()) StopClimb();
        }
    }

    bool TouchingSolidBelow()
    {
        Vector2 feet = new Vector2(rb.position.x, Bottom);
        foreach (var h in Physics2D.OverlapBoxAll(feet + Vector2.down * 0.05f, new Vector2(col.size.x * 0.8f, 0.1f), 0f))
            if (Phys.IsSolid(h) && h.GetComponent<OneWayPlatform>() == null) return true;
        return false;
    }

    void StartClimb(Ladder ladder)
    {
        climbing = true;
        jumpBuffer = 0f;
        rb.position = new Vector2(ladder.transform.position.x, rb.position.y);
        Phys.SetVel(rb, Vector2.zero);
        SetIgnorePlatforms(true);
    }

    void StopClimb()
    {
        climbing = false;
        rb.gravityScale = baseGravity;
        if (dropThroughTimer <= 0f) SetIgnorePlatforms(false);
        var v = Phys.GetVel(rb);
        if (v.y > 0f) Phys.SetVel(rb, new Vector2(v.x, 2.5f)); // pequeno impulso ao sair por cima
    }

    void SetIgnorePlatforms(bool ignore)
    {
        if (ignoringPlatforms == ignore) return;
        ignoringPlatforms = ignore;
        foreach (var p in OneWayPlatform.All)
            if (p != null && p.Collider != null) Physics2D.IgnoreCollision(col, p.Collider, ignore);
    }

    // ---------------------------------------------------------------- dano / vida
    /// <summary>Chamado por espinhos, lasers, inimigos e pela queda no vazio.</summary>
    public void Hurt(bool ignoreInvulnerability = false)
    {
        if (dead || frozen) return;
        if (LevelController.Instance != null && !LevelController.Instance.IsPlaying) return;
        if (!ignoreInvulnerability && invulnerable > 0f) return;
        dead = true;
        if (climbing) { climbing = false; }
        SetIgnorePlatforms(false);
        rb.gravityScale = baseGravity;
        Phys.SetVel(rb, new Vector2(-facing * 3f, 9f));
        col.enabled = false; // atravessa tudo durante a animação de dano
        AudioManager.Play("sfx_hurt");
        FX.Burst(rb.position, new Color(1f, 0.3f, 0.35f), 14, 5f);
        CameraFollow.Shake(0.35f, 0.3f);
        if (LevelController.Instance != null) LevelController.Instance.OnPlayerHit(this);
    }

    public void Respawn(Vector2 position)
    {
        dead = false;
        climbing = false;
        frozen = false;
        col.enabled = true;
        rb.gravityScale = baseGravity;
        rb.position = position;
        transform.position = position;
        Phys.SetVel(rb, Vector2.zero);
        invulnerable = invulnerableTime;
        facing = 1;
        if (sr) { sr.enabled = true; sr.flipX = false; }
    }

    /// <summary>Quica depois de pisar num inimigo (pula mais alto segurando o botão).</summary>
    public void Bounce()
    {
        var v = Phys.GetVel(rb);
        Phys.SetVel(rb, new Vector2(v.x, jumpHeld ? jumpVelocity * 0.95f : jumpVelocity * 0.6f));
        coyote = 0f;
    }

    public void Freeze(bool value)
    {
        frozen = value;
        if (value)
        {
            Phys.SetVel(rb, new Vector2(0f, Mathf.Min(0f, Phys.GetVel(rb).y)));
            if (climbing) StopClimb();
        }
    }

    // ---------------------------------------------------------------- animação
    void UpdateAnimation()
    {
        if (anim == null) return;
        string next;
        Vector2 v = Phys.GetVel(rb);
        if (dead) next = "Hurt";
        else if (climbing) next = "Climb";
        else if (!grounded) next = v.y > 0.1f ? "Jump" : "Fall";
        else if (Mathf.Abs(v.x) > 0.3f && Mathf.Abs(inputX) > 0.1f) next = runHeld ? "Run" : "Walk";
        else next = "Idle";

        anim.speed = (climbing && Mathf.Abs(inputY) < 0.1f && Mathf.Abs(inputX) < 0.1f) ? 0f : 1f;
        if (next != currentAnim)
        {
            currentAnim = next;
            anim.Play(next, 0, 0f);
        }
    }
}
