using UnityEngine;

public enum GameState { Menu, Settings, Playing, Paused, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public MotorController motor;
    public Checkpoint checkpoint;
    public GameState State { get; private set; }
    public int Score { get; private set; }
    public float Health { get; private set; }
    public float TimeLeft { get; private set; }

    void Awake() { I = this; }
    void Start() { ResetGame(); SetState(GameState.Menu); }

    void ResetGame()
    {
        Score = 0; Health = 100f; TimeLeft = 40f;
        motor.ResetBike(new Vector3(3, 0.1f, 0));
        checkpoint.ResetPosition();
    }

    public void SetState(GameState s)
    {
        State = s;
        Time.timeScale = s == GameState.Playing ? 1f : 0f;
        AudioListener.pause = s != GameState.Playing;
    }

    public void StartGame() { ResetGame(); SetState(GameState.Playing); }

    public void Damage(float amount)
    {
        if (State != GameState.Playing) return;
        Health = Mathf.Max(0, Health - amount);
        if (Health <= 0) SetState(GameState.GameOver);
    }

    public void ReachCheckpoint() { Score += 100; TimeLeft += 8f; }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (State == GameState.Playing) SetState(GameState.Paused);
            else if (State == GameState.Paused) SetState(GameState.Playing);
        }
        if (State != GameState.Playing) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0) { TimeLeft = 0; SetState(GameState.GameOver); }
    }
}
