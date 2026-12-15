using System.Collections.Generic;
using UnityEngine;

/// <summary>Farol de checkpoint: ao tocar, vira o novo ponto de renascimento.</summary>
public class Checkpoint : MonoBehaviour
{
    public Sprite offSprite;
    public Sprite onSprite;
    bool active;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (active) return;
        var p = other.GetComponent<PlayerController>();
        if (p == null || p.IsDead) return;
        active = true;
        GetComponent<SpriteRenderer>().sprite = onSprite;
        Vector2 spawn = new Vector2(transform.position.x, transform.position.y - 0.5f);
        if (LevelController.Instance != null) LevelController.Instance.SetCheckpoint(spawn);
        AudioManager.Play("sfx_checkpoint");
        FX.Burst(transform.position + Vector3.up * 0.5f, new Color(0.3f, 1f, 1f), 12, 3f);
        HUD.Popup(transform.position + Vector3.up, "CHECKPOINT", new Color(0.4f, 1f, 1f));
    }
}
