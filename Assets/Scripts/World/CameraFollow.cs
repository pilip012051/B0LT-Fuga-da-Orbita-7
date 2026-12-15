using UnityEngine;

/// <summary>
/// Câmera que segue o jogador com suavização, olha um pouco à frente na direção do movimento,
/// respeita os limites da fase e treme quando algo impactante acontece.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.15f;
    public float lookAhead = 1.6f;
    public float verticalOffset = 1.2f;
    public Vector2 minBounds = Vector2.zero;
    public Vector2 maxBounds = new Vector2(100f, 16f);

    static CameraFollow instance;
    Camera cam;
    PlayerController player;
    Vector3 basePos;
    Vector3 velocity;
    float look;
    float shakeAmount, shakeTime, shakeDuration;

    void Awake()
    {
        instance = this;
        cam = GetComponent<Camera>();
        basePos = transform.position;
    }

    void Start()
    {
        if (target == null)
        {
            var p = FindFirstObjectByType<PlayerController>();
            if (p != null) target = p.transform;
        }
        if (target != null)
        {
            player = target.GetComponent<PlayerController>();
            basePos = Clamp(new Vector3(target.position.x, target.position.y + verticalOffset, transform.position.z));
            transform.position = basePos;
        }
    }

    public static void Shake(float amount, float duration)
    {
        if (instance == null) return;
        instance.shakeAmount = amount;
        instance.shakeDuration = duration;
        instance.shakeTime = duration;
    }

    void LateUpdate()
    {
        if (target != null && (player == null || !player.IsDead))
        {
            float moving = player != null ? Mathf.Clamp(player.Velocity.x / 5f, -1f, 1f) : 0f;
            look = Mathf.Lerp(look, moving * lookAhead, Time.deltaTime * 2.5f);
            Vector3 desired = new Vector3(target.position.x + look, target.position.y + verticalOffset, transform.position.z);
            basePos = Vector3.SmoothDamp(basePos, Clamp(desired), ref velocity, smoothTime);
        }

        Vector3 offset = Vector3.zero;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            float k = shakeTime / Mathf.Max(0.01f, shakeDuration);
            offset = (Vector3)(Random.insideUnitCircle * shakeAmount * k);
        }
        transform.position = basePos + offset;
    }

    Vector3 Clamp(Vector3 p)
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        p.x = (maxBounds.x - minBounds.x < halfW * 2f) ? (minBounds.x + maxBounds.x) * 0.5f
            : Mathf.Clamp(p.x, minBounds.x + halfW, maxBounds.x - halfW);
        p.y = (maxBounds.y - minBounds.y < halfH * 2f) ? (minBounds.y + maxBounds.y) * 0.5f
            : Mathf.Clamp(p.y, minBounds.y + halfH, maxBounds.y - halfH);
        return p;
    }
}
