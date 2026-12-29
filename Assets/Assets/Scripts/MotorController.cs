using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SpeedSystem))]
public class MotorController : MonoBehaviour
{
    public WheelCollider front, rear;
    public Transform frontMesh, rearMesh, visual;
    public float motorTorque = 450f, brakeTorque = 700f, maxSteer = 30f;
    public bool Braking { get; private set; }
    public float Throttle { get; private set; }

    Rigidbody rb;
    SpeedSystem speed;
    float steer, lean, spin;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        speed = GetComponent<SpeedSystem>();
    }

    void FixedUpdate()
    {
        bool gas = Input.GetKey(KeyCode.W), brake = Input.GetKey(KeyCode.S), hand = Input.GetKey(KeyCode.Space);
        float input = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float forward = Vector3.Dot(Velocity, transform.forward);

        Throttle = gas ? 1f : 0f;
        float torque = gas && speed.SpeedKmh < speed.maxSpeedKmh ? motorTorque : 0f;
        float stop = gas ? 0f : 15f;
        if (brake)
        {
            if (forward > 1f) stop = brakeTorque;
            else { stop = 0f; torque = speed.SpeedKmh < 15f ? -150f : 0f; } // mundur pelan
        }
        Braking = (brake && forward > 1f) || (hand && speed.SpeedKmh > 3f);

        rear.motorTorque = hand ? 0f : torque;
        front.brakeTorque = brake ? stop * 0.7f : 0f;
        rear.brakeTorque = hand ? brakeTorque * 2f : stop;

        // Semakin cepat, sudut belok semakin kecil
        float limit = Mathf.Lerp(maxSteer, 5f, speed.SpeedKmh / 120f);
        steer = Mathf.MoveTowards(steer, input * limit, 80f * Time.fixedDeltaTime);
        front.steerAngle = steer;

        // Jaga motor tetap tegak (kemiringan hanya visual)
        Vector3 e = rb.rotation.eulerAngles;
        rb.MoveRotation(Quaternion.Euler(e.x, e.y, 0f));
        Vector3 av = transform.InverseTransformDirection(rb.angularVelocity);
        av.z = 0f;
        rb.angularVelocity = transform.TransformDirection(av);
    }

    void Update()
    {
        float target = -steer * Mathf.Clamp01(speed.SpeedKmh / 50f) * 2.5f;
        lean = Mathf.Lerp(lean, Mathf.Clamp(target, -35f, 35f), 6f * Time.deltaTime);
        visual.localRotation = Quaternion.Euler(0, 0, lean);

        spin += rear.rpm * 6f * Time.deltaTime;
        Sync(front, frontMesh, steer);
        Sync(rear, rearMesh, 0f);
    }

    // Suspensi: posisi roda visual mengikuti WheelCollider
    void Sync(WheelCollider wc, Transform mesh, float yaw)
    {
        wc.GetWorldPose(out Vector3 pos, out _);
        Vector3 p = mesh.localPosition;
        p.y = transform.InverseTransformPoint(pos).y;
        mesh.localPosition = p;
        mesh.localRotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(spin, 0, 0);
    }

    Vector3 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
#else
        get => rb.velocity;
        set => rb.velocity = value;
#endif
    }

    public void ResetBike(Vector3 pos)
    {
        Velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = transform.position = pos;
        rb.rotation = transform.rotation = Quaternion.identity;
        steer = lean = 0f;
    }

    void OnCollisionEnter(Collision c)
    {
        float hit = c.relativeVelocity.magnitude;
        if (hit > 5f && GameManager.I != null) GameManager.I.Damage(hit * 2f);
    }
}
