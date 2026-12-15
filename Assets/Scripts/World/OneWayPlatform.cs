using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plataforma atravessável por baixo (PlatformEffector2D). Mantém uma lista global para que
/// o jogador possa ignorá-las ao escalar ou ao descer (baixo + pulo).
/// </summary>
public class OneWayPlatform : MonoBehaviour
{
    public static readonly List<OneWayPlatform> All = new List<OneWayPlatform>();
    public Collider2D Collider { get; private set; }

    void Awake() { Collider = GetComponent<Collider2D>(); }
    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }
}
