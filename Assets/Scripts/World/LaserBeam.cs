using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Feixe de laser cíclico: desligado → aviso piscando → ligado (causa dano).
/// O deslocamento de fase (offset) faz vários lasers formarem um padrão.
/// </summary>
public class LaserBeam : MonoBehaviour
{
    public float onTime = 1.4f;
    public float offTime = 1.6f;
    public float warnTime = 0.6f;
    public float offset = 0f;
    public Sprite onSprite;
    public Sprite warnSprite;

    SpriteRenderer sr;
    Collider2D col;
    bool wasOn;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        float cycle = onTime + offTime;
        float t = Mathf.Repeat(Time.timeSinceLevelLoad + offset, cycle);
        bool on = t < onTime;
        bool warn = !on && t > cycle - warnTime;

        col.enabled = on;
        if (on)
        {
            sr.enabled = true;
            sr.sprite = onSprite;
            float flicker = 0.85f + 0.15f * Mathf.Sin(Time.time * 60f);
            sr.color = new Color(1f, 1f, 1f, flicker);
        }
        else if (warn)
        {
            sr.sprite = warnSprite;
            sr.enabled = Mathf.Repeat(t * 8f, 1f) > 0.4f;
            sr.color = Color.white;
        }
        else
        {
            sr.enabled = false;
        }

        if (on && !wasOn && IsVisible()) AudioManager.Play("sfx_laser", 0.6f, 0.1f);
        wasOn = on;
    }

    bool IsVisible()
    {
        var cam = Camera.main;
        if (cam == null) return false;
        Vector3 vp = cam.WorldToViewportPoint(transform.position);
        return vp.x > -0.1f && vp.x < 1.1f;
    }
}
