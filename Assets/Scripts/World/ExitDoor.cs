using System.Collections.Generic;
using UnityEngine;

/// <summary>Porta de saída da fase.</summary>
public class ExitDoor : MonoBehaviour
{
    public Sprite openSprite;
    bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        var p = other.GetComponent<PlayerController>();
        if (p == null || p.IsDead) return;
        used = true;
        GetComponent<SpriteRenderer>().sprite = openSprite;
        FX.Burst(transform.position, new Color(0.3f, 1f, 1f), 20, 4f);
        if (LevelController.Instance != null) LevelController.Instance.CompleteLevel(p);
    }
}
