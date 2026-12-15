using UnityEngine;

/// <summary>
/// Camada única de entrada (teclado + botões básicos de controle).
/// Centralizar a leitura facilita trocar o mapeamento sem mexer na lógica do jogador.
/// </summary>
public static class Controls
{
    public static float Horizontal
    {
        get
        {
            float h = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
            if (Mathf.Approximately(h, 0f))
            {
                float axis = SafeAxis("Horizontal");
                if (Mathf.Abs(axis) > 0.35f) h = Mathf.Sign(axis);
            }
            return h;
        }
    }

    public static float Vertical
    {
        get
        {
            float v = 0f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
            if (Mathf.Approximately(v, 0f))
            {
                float axis = SafeAxis("Vertical");
                if (Mathf.Abs(axis) > 0.5f) v = Mathf.Sign(axis);
            }
            return v;
        }
    }

    public static bool JumpDown =>
        Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.K) ||
        Input.GetKeyDown(KeyCode.JoystickButton0);

    public static bool JumpHeld =>
        Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.K) ||
        Input.GetKey(KeyCode.JoystickButton0);

    public static bool Run =>
        Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.X) ||
        Input.GetKey(KeyCode.JoystickButton2);

    public static bool PauseDown =>
        Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.JoystickButton7);

    public static bool ConfirmDown =>
        Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.JoystickButton0);

    public static bool MuteDown => Input.GetKeyDown(KeyCode.M);

    static float SafeAxis(string name)
    {
        try { return Input.GetAxisRaw(name); }
        catch { return 0f; }
    }
}
