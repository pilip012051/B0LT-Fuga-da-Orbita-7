using System.Collections.Generic;
using UnityEngine;

/// <summary>Destrói o objeto depois de um tempo (efeitos visuais).</summary>
public class AutoDestroy : MonoBehaviour
{
    public float life = 0.4f;
    void Start() { Destroy(gameObject, life); }
}
