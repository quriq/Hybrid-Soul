using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Settings")]
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 10, -8);
    public Transform player;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 targetPosition = player.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, 0.2f);
    }
}
