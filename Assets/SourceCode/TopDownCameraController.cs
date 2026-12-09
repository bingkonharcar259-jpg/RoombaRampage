using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TopDownCameraController : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float zoomSpeed = 8f;
    [SerializeField, Min(0.1f)] private float minZoom = 25f;
    [SerializeField, Min(0.1f)] private float maxZoom = 80f;
    [SerializeField, Min(0.1f)] private float minOrthographicSize = 3f;
    [SerializeField, Min(0.1f)] private float maxOrthographicSize = 25f;

    private Camera controlledCamera;
    private Transform focusTarget;
    private Vector3 initialOffset;
    private Vector3 previousMousePosition;
    private bool isPanning;

    private void Awake()
    {
        controlledCamera = GetComponent<Camera>();
    }

    public void SetFocusTarget(Transform target)
    {
        focusTarget = target;
        if (focusTarget != null)
            initialOffset = transform.position - focusTarget.position;
    }

    private void LateUpdate()
    {
        if (controlledCamera == null || focusTarget == null)
            return;

        HandlePanInput();
        HandleZoomInput();

        if (Input.GetKeyDown(KeyCode.F))
            transform.position = focusTarget.position + initialOffset;
    }

    private void HandlePanInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isPanning = true;
            previousMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
            isPanning = false;

        if (!isPanning)
            return;

        Vector3 currentMousePosition = Input.mousePosition;
        if (TryGetGroundPoint(previousMousePosition, out Vector3 previousGroundPoint) &&
            TryGetGroundPoint(currentMousePosition, out Vector3 currentGroundPoint))
            transform.position += previousGroundPoint - currentGroundPoint;

        previousMousePosition = currentMousePosition;
    }

    private bool TryGetGroundPoint(Vector3 screenPosition, out Vector3 groundPoint)
    {
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, focusTarget.position.y, 0f));
        Ray ray = controlledCamera.ScreenPointToRay(screenPosition);
        if (groundPlane.Raycast(ray, out float distance))
        {
            groundPoint = ray.GetPoint(distance);
            return true;
        }

        groundPoint = Vector3.zero;
        return false;
    }

    private void HandleZoomInput()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Approximately(scroll, 0f))
            return;

        if (controlledCamera.orthographic)
        {
            controlledCamera.orthographicSize = Mathf.Clamp(
                controlledCamera.orthographicSize - scroll * zoomSpeed,
                minOrthographicSize,
                maxOrthographicSize);
            return;
        }

        controlledCamera.fieldOfView = Mathf.Clamp(
            controlledCamera.fieldOfView - scroll * zoomSpeed,
            minZoom,
            maxZoom);
    }
}
