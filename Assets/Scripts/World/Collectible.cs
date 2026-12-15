using System.Collections.Generic;
using UnityEngine;

/// <summary>Célula de energia (pontos) ou coração (vida extra).</summary>
public class Collectible : MonoBehaviour
{
    public enum Kind { Cell, Heart }
    public Kind kind = Kind.Cell;
    public int points = 100;

    Vector3 basePos;
    float phase;

    void Start()
    {
        basePos = transform.position;
        phase = basePos.x * 0.7f;
    }

    void Update()
    {
        // flutua suavemente para chamar a atenção
        transform.position = basePos + Vector3.up * Mathf.Sin(Time.time * 3f + phase) * 0.08f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController>();
        if (p == null || p.IsDead) return;

        var lc = LevelController.Instance;
        if (kind == Kind.Cell)
        {
            GameState.Score += points;
            if (lc != null) lc.OnCellCollected();
            AudioManager.Play("sfx_collect", 0.9f, 0.08f);
            FX.Burst(transform.position, new Color(0.25f, 0.9f, 1f), 8, 3f);
            HUD.Popup(transform.position, "+" + points, new Color(0.6f, 0.95f, 1f));
        }
        else
        {
            if (GameState.Lives < GameState.MaxLives) GameState.Lives++;
            else GameState.Score += 500;
            AudioManager.Play("sfx_heart");
            FX.Burst(transform.position, new Color(1f, 0.35f, 0.45f), 12, 3.5f);
            HUD.Popup(transform.position, "+1 VIDA", new Color(1f, 0.5f, 0.55f));
        }
        Destroy(gameObject);
    }
}
