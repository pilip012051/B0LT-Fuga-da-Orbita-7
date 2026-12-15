using UnityEngine;

/// <summary>
/// Pequena camada de compatibilidade: a Unity 6 renomeou Rigidbody2D.velocity para linearVelocity.
/// </summary>
public static class Phys
{
    public static Vector2 GetVel(Rigidbody2D rb)
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }

    public static void SetVel(Rigidbody2D rb, Vector2 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }

    /// <summary>Um colisor conta como "chão/parede" se não for gatilho e não for do próprio jogador.</summary>
    public static bool IsSolid(Collider2D c)
    {
        return c != null && !c.isTrigger && c.GetComponentInParent<PlayerController>() == null;
    }
}
