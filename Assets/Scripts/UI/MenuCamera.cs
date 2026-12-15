using UnityEngine;

/// <summary>Câmera do menu: desliza sem parar para dar vida ao fundo (volta ao início sem emenda visível).</summary>
public class MenuCamera : MonoBehaviour
{
    public float speed = 4f;
    public float wrapAt = 320f;
    Vector3 start;

    void Start() { start = transform.position; }

    void Update()
    {
        var p = transform.position;
        p.x += speed * Time.deltaTime;
        if (p.x - start.x >= wrapAt) p.x -= wrapAt;
        transform.position = p;
    }
}
