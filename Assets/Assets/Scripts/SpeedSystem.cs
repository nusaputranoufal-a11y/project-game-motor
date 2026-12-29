using UnityEngine;

public class SpeedSystem : MonoBehaviour
{
    public float maxSpeedKmh = 160f;
    Rigidbody rb;
    public float SpeedKmh { get; private set; }
    public int Gear => SpeedKmh < 1f ? 0 : Mathf.Min(6, 1 + (int)(SpeedKmh / 28f));

    void Awake() { rb = GetComponent<Rigidbody>(); }

    void FixedUpdate()
    {
#if UNITY_6000_0_OR_NEWER
        SpeedKmh = rb.linearVelocity.magnitude * 3.6f;
#else
        SpeedKmh = rb.velocity.magnitude * 3.6f;
#endif
    }
}
