using UnityEngine;

public class UIManager : MonoBehaviour
{
    public SpeedSystem speed;
    public Light sun;
    GUIStyle big, mid, button;

    void OnGUI()
    {
        var g = GameManager.I;
        if (g == null) return;
        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label) { fontSize = 56, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            mid = new GUIStyle(big) { fontSize = 22 };
            button = new GUIStyle(GUI.skin.button) { fontSize = 22 };
        }
        // Skala UI mengikuti tinggi layar 720
        float s = Screen.height / 720f, w = Screen.width / s;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));

        if (g.State == GameState.Playing)
        {
            GUI.Box(new Rect(w - 250, 545, 230, 155), "");
            GUI.Label(new Rect(w - 250, 550, 230, 70), speed.SpeedKmh.ToString("000"), big);
            GUI.Label(new Rect(w - 250, 615, 230, 30), "km/h   Gigi " + (speed.Gear == 0 ? "N" : speed.Gear.ToString()), mid);
            Bar(new Rect(w - 230, 665, 190, 12), speed.SpeedKmh / speed.maxSpeedKmh, Color.cyan);
            GUI.Box(new Rect(20, 20, 300, 110), "");
            GUI.Label(new Rect(20, 25, 300, 30), "Skor: " + g.Score, mid);
            GUI.Label(new Rect(20, 55, 300, 30), "Waktu: " + Mathf.CeilToInt(g.TimeLeft), mid);
            Bar(new Rect(40, 100, 260, 12), g.Health / 100f, Color.green);
            if (GUI.Button(new Rect(w - 250, 20, 110, 40), "Pause", button)) g.SetState(GameState.Paused);
            if (GUI.Button(new Rect(w - 130, 20, 110, 40), "Restart", button)) g.StartGame();
            return;
        }

        float x = w / 2 - 150;
        GUI.Box(new Rect(x - 50, 130, 400, 450), "");
        string title = g.State == GameState.GameOver ? "GAME OVER" : g.State == GameState.Paused ? "PAUSE"
            : g.State == GameState.Settings ? "SETTINGS" : "MOTO RACING 3D";
        GUI.Label(new Rect(x - 100, 150, 500, 80), title, new GUIStyle(big) { fontSize = 40 });

        if (g.State == GameState.Menu)
        {
            if (Btn(x, 260, "Start Game")) g.StartGame();
            if (Btn(x, 330, "Settings")) g.SetState(GameState.Settings);
            if (Btn(x, 400, "Keluar")) g.Quit();
        }
        else if (g.State == GameState.Settings)
        {
            GUI.Label(new Rect(x, 250, 300, 30), "Volume", mid);
            AudioListener.volume = GUI.HorizontalSlider(new Rect(x, 295, 300, 25), AudioListener.volume, 0, 1);
            bool on = sun.shadows != LightShadows.None;
            if (Btn(x, 340, "Bayangan: " + (on ? "ON" : "OFF"))) sun.shadows = on ? LightShadows.None : LightShadows.Soft;
            if (Btn(x, 420, "Kembali")) g.SetState(GameState.Menu);
        }
        else
        {
            GUI.Label(new Rect(x, 230, 300, 30), "Skor: " + g.Score, mid);
            if (g.State == GameState.Paused && Btn(x, 280, "Lanjutkan")) g.SetState(GameState.Playing);
            if (Btn(x, 350, "Restart")) g.StartGame();
            if (Btn(x, 420, "Menu Utama")) g.SetState(GameState.Menu);
            if (Btn(x, 490, "Keluar")) g.Quit();
        }
    }

    bool Btn(float x, float y, string t) => GUI.Button(new Rect(x, y, 300, 55), t, button);

    void Bar(Rect r, float v, Color c)
    {
        GUI.DrawTexture(r, Texture2D.grayTexture);
        r.width *= Mathf.Clamp01(v);
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
