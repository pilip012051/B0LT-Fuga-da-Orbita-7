using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Tela final com o resumo da partida.</summary>
public class EndScreen : MonoBehaviour
{
    int index;

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.PlayMusic("music_menu");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            index = 1 - index;
        if (Controls.ConfirmDown) Select(index);
    }

    void Select(int i)
    {
        AudioManager.Play("sfx_ui", 0.8f, 0f);
        if (i == 0) { GameState.NewGame(); SceneManager.LoadScene(GameState.SceneForLevel(1)); }
        else SceneManager.LoadScene("MainMenu");
    }

    void OnGUI()
    {
        UIKit.Begin();
        float W = UIKit.VW, H = UIKit.VH;
        UIKit.Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.35f));
        UIKit.Text(new Rect(0, 70, W, 70), "MISSÃO CUMPRIDA!", 58, TextAnchor.MiddleCenter, UIKit.Cyan);
        UIKit.Text(new Rect(W * 0.15f, 150, W * 0.7f, 90),
            "B0LT reiniciou o núcleo. As luzes da ÓRBITA-7 voltam a acender\ne a tripulação começa a despertar do criossono.",
            21, TextAnchor.MiddleCenter, Color.white, false);

        var panel = new Rect(W / 2 - 300, 270, 600, 250);
        UIKit.Fill(panel, UIKit.Panel); UIKit.Frame(panel, UIKit.Cyan);
        string stats =
            "PONTUAÇÃO FINAL ....... <color=#FF9B3D>" + GameState.Score.ToString("000000") + "</color>\n" +
            "CÉLULAS ............... " + GameState.CellsCollected + "/" + GameState.CellsTotal + "\n" +
            "INIMIGOS DESTRUÍDOS ... " + GameState.EnemiesDefeated + "\n" +
            "QUEDAS ................ " + GameState.Deaths + "\n" +
            "TEMPO TOTAL ........... " + HUD.FormatTime(GameState.PlayTime);
        UIKit.Text(new Rect(panel.x + 50, panel.y + 30, panel.width - 100, 200), stats, 24, TextAnchor.UpperLeft, Color.white);

        if (UIKit.Button(new Rect(W / 2 - 260, 560, 240, 56), "JOGAR DE NOVO", index == 0, 22)) Select(0);
        if (UIKit.Button(new Rect(W / 2 + 20, 560, 240, 56), "MENU", index == 1, 22)) Select(1);
    }
}
