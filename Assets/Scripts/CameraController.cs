using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // The target the camera should follow
    public float smoothTime = 0.3f; // Smoothness of the camera movement
    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target)
        {
            Vector3 targetPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        }
    }
}
