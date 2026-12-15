using System.Collections.Generic;
using UnityEngine;

/// <summary>Qualquer gatilho que machuca o jogador ao tocar (espinhos, feixe de laser).</summary>
public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) { Touch(other); }
    void OnTriggerStay2D(Collider2D other) { Touch(other); }

    void Touch(Collider2D other)
    {
        var p = other.GetComponent<PlayerController>();
        if (p != null) p.Hurt();
    }
}
