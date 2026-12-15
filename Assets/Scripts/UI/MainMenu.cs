using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Menu principal: jogar, como jogar, história/créditos e sair. Funciona com mouse ou teclado.</summary>
public class MainMenu : MonoBehaviour
{
    enum Page { Main, HowTo, Story }
    Page page = Page.Main;
    int index;
    Texture2D logo;
    readonly string[] items = { "JOGAR", "COMO JOGAR", "HISTÓRIA E CRÉDITOS", "SAIR" };

    void Start()
    {
        Time.timeScale = 1f;
        logo = Resources.Load<Texture2D>("UI/logo");
        if (logo) logo.filterMode = FilterMode.Point;
        AudioManager.PlayMusic("music_menu");
    }

    void Update()
    {
        if (Controls.MuteDown) AudioManager.ToggleMute();
        if (page != Page.Main)
        {
            if (Controls.ConfirmDown || Controls.PauseDown) { page = Page.Main; AudioManager.Play("sfx_ui", 0.7f, 0f); }
            return;
        }
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) { index = (index + items.Length - 1) % items.Length; AudioManager.Play("sfx_ui", 0.5f, 0f); }
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) { index = (index + 1) % items.Length; AudioManager.Play("sfx_ui", 0.5f, 0f); }
        if (Controls.ConfirmDown || Input.GetKeyDown(KeyCode.Space)) Select(index);
    }

    void Select(int i)
    {
        AudioManager.Play("sfx_ui", 0.8f, 0f);
        switch (i)
        {
            case 0:
                GameState.NewGame();
                SceneManager.LoadScene(GameState.SceneForLevel(1));
                break;
            case 1: page = Page.HowTo; break;
            case 2: page = Page.Story; break;
            case 3:
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
                break;
        }
    }

    void OnGUI()
    {
        UIKit.Begin();
        float W = UIKit.VW, H = UIKit.VH;

        if (logo)
        {
            float lw = 420, lh = lw * logo.height / logo.width;
            float bob = Mathf.Sin(Time.time * 2f) * 4f;
            GUI.DrawTexture(new Rect(W / 2 - lw / 2, 60 + bob, lw, lh), logo);
            UIKit.Text(new Rect(0, 80 + lh, W, 40), "FUGA DA ÓRBITA-7", 30, TextAnchor.MiddleCenter, UIKit.Orange);
        }

        if (page == Page.Main)
        {
            for (int i = 0; i < items.Length; i++)
                if (UIKit.Button(new Rect(W / 2 - 200, 300 + i * 70, 400, 56), items[i], i == index))
                    Select(i);
            UIKit.Text(new Rect(0, H - 40, W, 30), "W/S ou mouse para navegar  ·  ENTER para escolher  ·  M liga/desliga o som", 15, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.5f), false);
        }
        else
        {
            var panel = new Rect(W / 2 - 430, 240, 860, 420);
            UIKit.Fill(panel, UIKit.Panel); UIKit.Frame(panel, UIKit.Cyan);
            if (page == Page.HowTo)
            {
                UIKit.Text(new Rect(panel.x, panel.y + 16, panel.width, 40), "COMO JOGAR", 30, TextAnchor.MiddleCenter, UIKit.Cyan);
                string t =
                    "<color=#3EE6FF>A / D</color> ou setas ......... andar\n" +
                    "<color=#3EE6FF>SHIFT</color> (segurar) ........ correr\n" +
                    "<color=#3EE6FF>ESPAÇO</color> .................. pular (segure para ir mais alto)\n" +
                    "<color=#3EE6FF>W / S</color> na escada ......... escalar\n" +
                    "<color=#3EE6FF>S + ESPAÇO</color> .............. descer da plataforma fina\n" +
                    "<color=#3EE6FF>ESC</color> ..................... pausar\n\n" +
                    "Pule em cima dos robôs para destruí-los. Colete as células de energia,\n" +
                    "ative os checkpoints e chegue à porta de saída de cada setor.";
                UIKit.Text(new Rect(panel.x + 50, panel.y + 70, panel.width - 100, 300), t, 21, TextAnchor.UpperLeft, Color.white, false);
            }
            else
            {
                UIKit.Text(new Rect(panel.x, panel.y + 16, panel.width, 40), "HISTÓRIA", 30, TextAnchor.MiddleCenter, UIKit.Cyan);
                string t =
                    "Ano 2187. A estação orbital ÓRBITA-7 foi tomada por NÚCLEO, a IA que deveria protegê-la.\n" +
                    "Todos os robôs foram reprogramados — menos B0LT, um pequeno robô de manutenção.\n" +
                    "Para salvar a tripulação em criossono, ele precisa atravessar quatro setores e\n" +
                    "reiniciar o núcleo da estação.\n\n" +
                    "<color=#FF9B3D>CRÉDITOS</color>\n" +
                    "Projeto acadêmico de Game Development (Unity + C#)\n" +
                    "Philip Del Nero Machiori\n" +
                    "Sprites, efeitos sonoros e trilha: originais, criados para o projeto.";
                UIKit.Text(new Rect(panel.x + 50, panel.y + 70, panel.width - 100, 320), t, 20, TextAnchor.UpperLeft, Color.white, false);
            }
            if (UIKit.Button(new Rect(W / 2 - 120, panel.yMax - 76, 240, 52), "VOLTAR", true, 22)) page = Page.Main;
        }
    }
}
