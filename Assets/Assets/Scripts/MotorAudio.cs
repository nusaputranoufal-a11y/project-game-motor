using UnityEngine;

// Suara dibuat lewat kode, tidak perlu file audio
public class MotorAudio : MonoBehaviour
{
    MotorController motor;
    SpeedSystem speed;
    AudioSource engine, brake;

    void Start()
    {
        motor = GetComponent<MotorController>();
        speed = GetComponent<SpeedSystem>();
        var e = new float[44100];
        var b = new float[44100];
        var rnd = new System.Random(1);
        for (int i = 0; i < e.Length; i++)
        {
            float t = i / 44100f;
            e[i] = (Mathf.Repeat(t * 60f, 1f) - 0.5f) * 0.5f + Mathf.Sin(t * 2f * Mathf.PI * 120f) * 0.2f;
            b[i] = ((float)rnd.NextDouble() - 0.5f) * 0.3f + Mathf.Sin(t * 2f * Mathf.PI * 1800f) * 0.08f;
        }
        engine = Make("Mesin", e);
        brake = Make("Rem", b);
    }

    AudioSource Make(string n, float[] data)
    {
        var clip = AudioClip.Create(n, data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        var src = gameObject.AddComponent<AudioSource>();
        src.clip = clip; src.loop = true; src.volume = 0f; src.Play();
        return src;
    }

    void Update()
    {
        float rpm = speed.Gear == 0 ? 0f : (speed.SpeedKmh % 28f) / 28f;
        engine.pitch = 0.8f + rpm * 0.9f + speed.Gear * 0.12f + motor.Throttle * 0.2f;
        engine.volume = 0.25f + motor.Throttle * 0.25f;
        brake.volume = motor.Braking ? Mathf.Clamp01(speed.SpeedKmh / 60f) * 0.6f : 0f;
    }
}
