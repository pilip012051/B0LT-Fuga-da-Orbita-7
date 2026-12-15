using UnityEngine;

/// <summary>Camada de fundo que se move mais devagar que a câmera, criando profundidade.</summary>
public class Parallax : MonoBehaviour
{
    [Range(0f, 1f)] public float factorX = 0.9f;
    [Range(0f, 1f)] public float factorY = 0.95f;
    Transform cam;
    Vector3 start;

    void Start()
    {
        if (Camera.main != null) cam = Camera.main.transform;
        start = transform.position;
    }

    void LateUpdate()
    {
        if (cam == null) return;
        transform.position = new Vector3(start.x + cam.position.x * factorX, start.y + cam.position.y * factorY, start.z);
    }
}
