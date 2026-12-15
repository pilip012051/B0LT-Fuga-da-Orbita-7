using UnityEngine;

/// <summary>Faz o B0LT do menu ficar na animação de corrida.</summary>
public class MenuRunner : MonoBehaviour
{
    void Start()
    {
        var a = GetComponent<Animator>();
        if (a != null) a.Play("Run", 0, 0f);
    }
}
