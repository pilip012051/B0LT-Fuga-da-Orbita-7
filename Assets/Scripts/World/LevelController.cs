using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla o ciclo de uma fase (o "game loop" de alto nível):
/// jogando → pausado / morrendo → renascer no checkpoint → game over ou fase concluída.
/// </summary>
public class LevelController : MonoBehaviour
{
    public enum State { Playing, Paused, Dying, GameOver, Complete }

    public static LevelController Instance { get; private set; }

    [Header("Configurado pelo construtor de fases")]
    public int levelIndex = 1;
    public int totalCells;
    public Vector2 spawnPoint;
    public float width = 100f;
    public float height = 16f;
    public float killY = -3f;
    public string musicName = "music_game";

    public State CurrentState { get; private set; } = State.Playing;
    public bool IsPlaying => CurrentState == State.Playing;
    public int CellsCollected { get; private set; }
    public float LevelTime { get; private set; }
    public float IntroTimer { get; private set; } = 4f;
    public int CompletionBonus { get; private set; }

    PlayerController player;
    Vector2 checkpoint;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        checkpoint = spawnPoint;
        GameState.CurrentLevel = levelIndex;
        GameState.LevelStartScore = GameState.Score;
        AudioManager.PlayMusic(musicName);
    }

    void Update()
    {
        if (Controls.MuteDown) AudioManager.ToggleMute();
        if (IntroTimer > 0f) IntroTimer -= Time.unscaledDeltaTime;

        switch (CurrentState)
        {
            case State.Playing:
                LevelTime += Time.deltaTime;
                GameState.PlayTime += Time.deltaTime;
                if (Controls.PauseDown) Pause();
                break;
            case State.Paused:
                if (Controls.PauseDown) Resume();
                break;
            case State.GameOver:
                if (Controls.ConfirmDown || Input.GetKeyDown(KeyCode.R)) Retry();
                break;
        }
    }

    public void OnCellCollected() { CellsCollected++; }

    public void SetCheckpoint(Vector2 position) { checkpoint = position; }

    public void OnPlayerHit(PlayerController p)
    {
        if (CurrentState != State.Playing) return;
        GameState.Lives--;
        GameState.Deaths++;
        CurrentState = State.Dying;
        StartCoroutine(HitRoutine(p));
    }

    IEnumerator HitRoutine(PlayerController p)
    {
        yield return new WaitForSeconds(0.9f);
        if (GameState.Lives > 0)
        {
            p.Respawn(checkpoint);
            CurrentState = State.Playing;
        }
        else
        {
            CurrentState = State.GameOver;
            AudioManager.StopMusic();
            AudioManager.Play("sfx_gameover", 1f, 0f);
        }
    }

    public void CompleteLevel(PlayerController p)
    {
        if (CurrentState != State.Playing) return;
        CurrentState = State.Complete;
        p.Freeze(true);
        AudioManager.StopMusic();
        AudioManager.Play("sfx_exit", 1f, 0f);

        CompletionBonus = 500 + (CellsCollected == totalCells ? 1000 : 0);
        GameState.Score += CompletionBonus;
        GameState.CellsCollected += CellsCollected;
        GameState.CellsTotal += totalCells;
        StartCoroutine(NextLevelRoutine());
    }

    IEnumerator NextLevelRoutine()
    {
        yield return new WaitForSecondsRealtime(3.2f);
        if (levelIndex < GameState.LevelCount) SceneManager.LoadScene(GameState.SceneForLevel(levelIndex + 1));
        else SceneManager.LoadScene("End");
    }

    public void Pause()
    {
        if (CurrentState != State.Playing) return;
        CurrentState = State.Paused;
        Time.timeScale = 0f;
        AudioManager.Play("sfx_ui", 0.7f, 0f);
    }

    public void Resume()
    {
        if (CurrentState != State.Paused) return;
        CurrentState = State.Playing;
        Time.timeScale = 1f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        GameState.Lives = GameState.StartLives;
        GameState.Score = GameState.LevelStartScore;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
