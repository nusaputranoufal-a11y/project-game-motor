using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    float dir = 1f;

    public void ResetPosition() { dir = 1f; transform.position = new Vector3(0, 2, 60); }

    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponentInParent<MotorController>()) return;
        GameManager.I.ReachCheckpoint();
        float z = transform.position.z + 100f * dir;
        if (Mathf.Abs(z) > 400f) { dir = -dir; z = transform.position.z + 100f * dir; }
        transform.position = new Vector3(0, 2, z);
    }
}
