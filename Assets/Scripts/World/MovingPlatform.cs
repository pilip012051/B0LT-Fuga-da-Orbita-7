using System.Collections.Generic;
using UnityEngine;

/// <summary>Plataforma que vai e volta entre a posição inicial e um deslocamento.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 travel = new Vector2(5f, 0f);
    public float speed = 2f;
    public float startDelay = 0f;

    Rigidbody2D rb;
    Vector2 start;
    float t;
    public Vector2 LastDelta { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        start = rb.position;
    }

    void FixedUpdate()
    {
        t += Time.fixedDeltaTime;
        float dist = travel.magnitude;
        if (dist < 0.01f) return;
        float time = Mathf.Max(0f, t - startDelay) * speed / dist;
        // movimento suave (ease in-out) entre as extremidades
        float k = Mathf.PingPong(time, 1f);
        k = k * k * (3f - 2f * k);
        Vector2 next = start + travel * k;
        LastDelta = next - rb.position;
        rb.MovePosition(next);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 a = Application.isPlaying ? (Vector3)start : transform.position;
        Gizmos.DrawLine(a, a + (Vector3)travel);
    }
}
