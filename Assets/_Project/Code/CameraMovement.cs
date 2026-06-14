using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private FloatingJoystick joystick;

    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float cameraOffset = 2f;
    [SerializeField] private float offsetSmoothness = 3f;

    [SerializeField] private Transform playerTransform;
    private Vector3 currentOffset;

    private void LateUpdate()
    {
        Vector3 movementDirection = GetMovementDirection();

        Vector3 targetOffset = movementDirection * cameraOffset;

        currentOffset = Vector3.Lerp(currentOffset, targetOffset, offsetSmoothness * Time.deltaTime);

        Vector3 targetPosition = playerTransform.position + currentOffset;
        targetPosition.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

    }

    private Vector3 GetMovementDirection()
    {
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);

        if (input.magnitude > 0.1f)
        {
            return new Vector3(input.x, input.y, 0f).normalized;
        }

        return Vector3.zero;
    }
}