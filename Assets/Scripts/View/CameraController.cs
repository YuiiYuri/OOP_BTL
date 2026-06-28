using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoom = 3f;
    [SerializeField] private float maxZoom = 15f;

    [Header("Limit")]
    [SerializeField] private float minX = -5f;
    [SerializeField] private float maxX = 35f;
    [SerializeField] private float minY = -5f;
    [SerializeField] private float maxY = 25f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        MoveCameraByKeyboard();
        ZoomCameraByMouseWheel();
        ClampCameraPosition();
    }

    private void MoveCameraByKeyboard()
    {
        Vector3 direction = Vector3.zero;

        if (UnityEngine.InputSystem.Keyboard.current.wKey.isPressed ||
            UnityEngine.InputSystem.Keyboard.current.upArrowKey.isPressed)
        {
            direction.y += 1;
        }

        if (UnityEngine.InputSystem.Keyboard.current.sKey.isPressed ||
            UnityEngine.InputSystem.Keyboard.current.downArrowKey.isPressed)
        {
            direction.y -= 1;
        }

        if (UnityEngine.InputSystem.Keyboard.current.aKey.isPressed ||
            UnityEngine.InputSystem.Keyboard.current.leftArrowKey.isPressed)
        {
            direction.x -= 1;
        }

        if (UnityEngine.InputSystem.Keyboard.current.dKey.isPressed ||
            UnityEngine.InputSystem.Keyboard.current.rightArrowKey.isPressed)
        {
            direction.x += 1;
        }

        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    private void ZoomCameraByMouseWheel()
    {
        Vector2 scrollValue = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue();

        if (Mathf.Abs(scrollValue.y) > 0.01f)
        {
            cam.orthographicSize -= scrollValue.y * zoomSpeed * Time.deltaTime;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void ClampCameraPosition()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;
    }
}