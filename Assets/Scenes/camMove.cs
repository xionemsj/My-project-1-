using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Tooltip("Drag your ball GameObject here")]
    public Transform target;

    [Tooltip("Leave unchecked to automatically use the distance you set in the Scene view")]
    public bool useCustomOffset = false;
    public Vector3 customOffset = new Vector3(0f, 5f, -8f);

    private Vector3 _offset;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: No target assigned!");
            return;
        }

        // Calculate the initial distance between the camera and the ball
        _offset = useCustomOffset ? customOffset : transform.position - target.position;
    }

    // LateUpdate runs after physics and ball movement have finished for the frame
    void LateUpdate()
    {
        if (target == null) return;

        // Update position while keeping the camera's rotation completely constant
        transform.position = target.position + _offset;
    }
}
