using UnityEngine;

/// <summary>
/// Estado global da partida: vidas, pontuação, fase atual e estatísticas.
/// É estático para sobreviver às trocas de cena sem precisar de um objeto persistente.
/// </summary>
public static class GameState
{
    public const int StartLives = 3;
    public const int MaxLives = 5;
    public const int LevelCount = 4;

    public static int Lives = StartLives;
    public static int Score;
    public static int CurrentLevel = 1;
    public static int CellsCollected;
    public static int CellsTotal;
    public static int EnemiesDefeated;
    public static int Deaths;
    public static float PlayTime;

    // Valores no início da fase atual (para "tentar de novo" após Game Over)
    public static int LevelStartScore;

    public static readonly string[] LevelNames =
    {
        "",
        "SETOR 1 — HANGAR DE MANUTENÇÃO",
        "SETOR 2 — REATOR PRINCIPAL",
        "SETOR 3 — DUTOS DE VENTILAÇÃO",
        "SETOR 4 — NÚCLEO DA ESTAÇÃO",
    };

    public static readonly string[] LevelHints =
    {
        "",
        "Ande com A/D, pule com ESPAÇO e segure SHIFT para correr e vencer vãos largos.",
        "Suba e desça escadas com W/S. Use as plataformas móveis e pule em cima dos drones.",
        "Os lasers ligam e desligam. Observe o aviso piscando e passe no momento certo.",
        "Tudo o que você aprendeu, mais rápido. Alcance o núcleo e reinicie a estação!",
    };

    public static void NewGame()
    {
        Lives = StartLives;
        Score = 0;
        CurrentLevel = 1;
        CellsCollected = 0;
        CellsTotal = 0;
        EnemiesDefeated = 0;
        Deaths = 0;
        PlayTime = 0f;
        LevelStartScore = 0;
    }

    public static string SceneForLevel(int level) => "Level" + level;
}
