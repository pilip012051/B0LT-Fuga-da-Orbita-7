using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// HUD da fase: vidas, células, pontuação, tempo, banner de introdução, textos flutuantes
/// de feedback (+100) e as telas de pausa, game over e fase concluída.
/// </summary>
public class HUD : MonoBehaviour
{
    class Floater { public Vector3 world; public string text; public Color color; public float age; }
    static readonly List<Floater> floaters = new List<Floater>();

    Texture2D heart, cell;
    LevelController lc;
    int pauseIndex;
    int displayedScore;

    void Awake()
    {
        floaters.Clear();
        heart = Resources.Load<Texture2D>("UI/icon_heart");
        cell = Resources.Load<Texture2D>("UI/icon_cell");
        if (heart) heart.filterMode = FilterMode.Point;
        if (cell) cell.filterMode = FilterMode.Point;
    }

    void Start()
    {
        lc = LevelController.Instance;
        displayedScore = GameState.Score;
    }

    public static void Popup(Vector3 worldPos, string text, Color color)
    {
        floaters.Add(new Floater { world = worldPos + Vector3.up * 0.6f, text = text, color = color });
    }

    void Update()
    {
        for (int i = floaters.Count - 1; i >= 0; i--)
        {
            floaters[i].age += Time.unscaledDeltaTime;
            floaters[i].world += Vector3.up * Time.unscaledDeltaTime * 1.2f;
            if (floaters[i].age > 0.9f) floaters.RemoveAt(i);
        }
        // pontuação "rolando" até o valor real
        displayedScore = (int)Mathf.MoveTowards(displayedScore, GameState.Score, Mathf.Max(20, Time.unscaledDeltaTime * 2500f));

        if (lc != null && lc.CurrentState == LevelController.State.Paused)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) pauseIndex = (pauseIndex + 2) % 3;
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) pauseIndex = (pauseIndex + 1) % 3;
            if (Controls.ConfirmDown) PauseAction(pauseIndex);
        }
    }

    void PauseAction(int i)
    {
        AudioManager.Play("sfx_ui", 0.7f, 0f);
        if (i == 0) lc.Resume();
        else if (i == 1) lc.Retry();
        else lc.GoToMenu();
    }

    void OnGUI()
    {
        if (lc == null) return;
        UIKit.Begin();
        float W = UIKit.VW, H = UIKit.VH;

        DrawFloaters();

        // ---------- barra superior
        UIKit.Fill(new Rect(0, 0, W, 64), new Color(0.03f, 0.04f, 0.1f, 0.65f));
        UIKit.Fill(new Rect(0, 64, W, 2), new Color(0.24f, 0.9f, 1f, 0.5f));

        // vidas
        for (int i = 0; i < GameState.MaxLives; i++)
        {
            var r = new Rect(20 + i * 38, 14, 36, 36);
            var old = GUI.color;
            GUI.color = i < GameState.Lives ? Color.white : new Color(1, 1, 1, 0.15f);
            if (heart) GUI.DrawTexture(r, heart);
            GUI.color = old;
        }

        // células
        if (cell) GUI.DrawTexture(new Rect(230, 12, 40, 40), cell);
        UIKit.Text(new Rect(274, 12, 160, 40), lc.CellsCollected + "/" + lc.totalCells, 26, TextAnchor.MiddleLeft, UIKit.Cyan);

        // fase e tempo
        UIKit.Text(new Rect(W / 2 - 300, 6, 600, 30), "SETOR " + lc.levelIndex + "/" + GameState.LevelCount, 18, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.7f));
        UIKit.Text(new Rect(W / 2 - 300, 30, 600, 30), FormatTime(lc.LevelTime), 22, TextAnchor.MiddleCenter, Color.white);

        // pontos
        UIKit.Text(new Rect(W - 330, 6, 310, 26), "PONTOS", 16, TextAnchor.MiddleRight, new Color(1, 1, 1, 0.7f));
        UIKit.Text(new Rect(W - 330, 26, 310, 34), displayedScore.ToString("000000"), 30, TextAnchor.MiddleRight, UIKit.Orange);

        UIKit.Text(new Rect(W - 520, H - 34, 500, 28), "ESC pausa   ·   M som" + (AudioManager.Muted ? " (mudo)" : ""), 15, TextAnchor.MiddleRight, new Color(1, 1, 1, 0.45f), false);

        // ---------- introdução da fase
        if (lc.IntroTimer > 0f && lc.CurrentState == LevelController.State.Playing)
        {
            float a = Mathf.Clamp01(lc.IntroTimer / 0.6f) * Mathf.Clamp01((4f - lc.IntroTimer) / 0.4f);
            UIKit.Fill(new Rect(0, H * 0.3f, W, 150), new Color(0.03f, 0.05f, 0.12f, 0.8f * a));
            UIKit.Fill(new Rect(0, H * 0.3f, W, 3), new Color(0.24f, 0.9f, 1f, a));
            UIKit.Fill(new Rect(0, H * 0.3f + 147, W, 3), new Color(0.24f, 0.9f, 1f, a));
            UIKit.Text(new Rect(0, H * 0.3f + 18, W, 60), GameState.LevelNames[lc.levelIndex], 40, TextAnchor.MiddleCenter, new Color(UIKit.Cyan.r, UIKit.Cyan.g, UIKit.Cyan.b, a));
            UIKit.Text(new Rect(W * 0.15f, H * 0.3f + 80, W * 0.7f, 56), GameState.LevelHints[lc.levelIndex], 20, TextAnchor.MiddleCenter, new Color(1, 1, 1, a), false);
        }

        switch (lc.CurrentState)
        {
            case LevelController.State.Paused: DrawPause(W, H); break;
            case LevelController.State.GameOver: DrawGameOver(W, H); break;
            case LevelController.State.Complete: DrawComplete(W, H); break;
        }
    }

    void DrawFloaters()
    {
        var cam = Camera.main;
        if (cam == null) return;
        foreach (var f in floaters)
        {
            Vector3 sp = cam.WorldToScreenPoint(f.world);
            float x = sp.x / UIKit.Scale, y = (Screen.height - sp.y) / UIKit.Scale;
            var c = f.color; c.a = 1f - f.age / 0.9f;
            UIKit.Text(new Rect(x - 120, y - 16, 240, 32), f.text, 22, TextAnchor.MiddleCenter, c);
        }
    }

    void DrawPause(float W, float H)
    {
        UIKit.Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.6f));
        var panel = new Rect(W / 2 - 220, H / 2 - 170, 440, 340);
        UIKit.Fill(panel, UIKit.Panel); UIKit.Frame(panel, UIKit.Cyan);
        UIKit.Text(new Rect(panel.x, panel.y + 20, panel.width, 50), "PAUSADO", 38, TextAnchor.MiddleCenter, UIKit.Cyan);
        string[] items = { "CONTINUAR", "REINICIAR FASE", "MENU PRINCIPAL" };
        for (int i = 0; i < items.Length; i++)
            if (UIKit.Button(new Rect(panel.x + 60, panel.y + 100 + i * 72, panel.width - 120, 56), items[i], i == pauseIndex))
                PauseAction(i);
    }

    void DrawGameOver(float W, float H)
    {
        UIKit.Fill(new Rect(0, 0, W, H), new Color(0.15f, 0, 0.03f, 0.75f));
        UIKit.Text(new Rect(0, H * 0.28f, W, 70), "SISTEMA DESLIGADO", 54, TextAnchor.MiddleCenter, new Color(1f, 0.3f, 0.38f));
        UIKit.Text(new Rect(0, H * 0.28f + 76, W, 40), "B0LT ficou sem energia. A estação continua nas mãos do NÚCLEO.", 20, TextAnchor.MiddleCenter, Color.white, false);
        if (UIKit.Button(new Rect(W / 2 - 230, H * 0.55f, 220, 56), "TENTAR (R)", true)) lc.Retry();
        if (UIKit.Button(new Rect(W / 2 + 10, H * 0.55f, 220, 56), "MENU", false)) lc.GoToMenu();
    }

    void DrawComplete(float W, float H)
    {
        UIKit.Fill(new Rect(0, H * 0.25f, W, 260), new Color(0.02f, 0.08f, 0.12f, 0.88f));
        UIKit.Fill(new Rect(0, H * 0.25f, W, 3), UIKit.Cyan);
        UIKit.Fill(new Rect(0, H * 0.25f + 257, W, 3), UIKit.Cyan);
        UIKit.Text(new Rect(0, H * 0.25f + 20, W, 64), "SETOR CONCLUÍDO!", 50, TextAnchor.MiddleCenter, UIKit.Cyan);
        string all = lc.CellsCollected == lc.totalCells ? "   <color=#FFD65A>TODAS! +1000</color>" : "";
        UIKit.Text(new Rect(0, H * 0.25f + 100, W, 36), "Células: " + lc.CellsCollected + "/" + lc.totalCells + all, 24, TextAnchor.MiddleCenter, Color.white);
        UIKit.Text(new Rect(0, H * 0.25f + 140, W, 36), "Tempo: " + FormatTime(lc.LevelTime) + "     Bônus: +" + lc.CompletionBonus, 24, TextAnchor.MiddleCenter, Color.white);
        string next = lc.levelIndex < GameState.LevelCount ? "Indo para o " + GameState.LevelNames[lc.levelIndex + 1].Split('—')[0].Trim() + "..." : "Reiniciando o núcleo...";
        UIKit.Text(new Rect(0, H * 0.25f + 195, W, 36), next, 20, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.7f), false);
    }

    public static string FormatTime(float t)
    {
        int m = (int)(t / 60f), s = (int)(t % 60f), c = (int)((t * 100f) % 100f);
        return m.ToString("00") + ":" + s.ToString("00") + "." + c.ToString("00");
    }
}
