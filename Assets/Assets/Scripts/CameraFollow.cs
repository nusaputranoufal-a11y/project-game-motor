using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.3f, -5f);

    void LateUpdate()
    {
        if (!target) return;
        Quaternion yaw = Quaternion.Euler(0, target.eulerAngles.y, 0);
        Vector3 wanted = target.position + yaw * offset;
        Vector3 pivot = target.position + Vector3.up * 1.2f;
        // Kamera maju bila terhalang gedung
        if (Physics.Linecast(pivot, wanted, out RaycastHit h, ~0, QueryTriggerInteraction.Ignore)
            && h.transform.root != target.root) wanted = h.point + (pivot - wanted).normalized * 0.3f;
        transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
        transform.LookAt(pivot);
    }
}
