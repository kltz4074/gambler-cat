using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrankLever : MonoBehaviour
{
    public event Action<float> OnNewAngleAdded = null;
    
    [SerializeField] private Transform pivot = null;
    [SerializeField] private Transform handle = null;
    [SerializeField] private LayerMask handleMask = 0;
    
    /// <summary>
    /// The max angle per seconds the crank can rotate
    /// </summary>
    [SerializeField] private float maxRotationRate = 10f;
    
    [SerializeField] private InputActionAsset inputActionAsset = null;
    [SerializeField] private InputActionReference inputActionMouseClick = null;
    [SerializeField] private InputActionReference inputActionMousePosition = null;
    private InputAction inputActionMouseClickBackup = null;
    private InputAction inputActionMousePositionBackup = null;
    
    /// <summary>
    /// If the mouse is too close to the pivot, the rotation becomes unstable
    /// </summary>
    [SerializeField] private float minPivotDistance = 30;
    
    private Camera cam = null;
    private bool isDragging = false;
    private Vector3 prevPlanePoint = Vector3.zero;    
    private void Awake()
    {
        cam = Camera.main;
        enabled = false;

        inputActionMouseClickBackup = inputActionAsset.FindAction("BackOS/MouseClick", throwIfNotFound: true);
        inputActionMousePositionBackup = inputActionAsset.FindAction("Gameplay/MouseClickPos", throwIfNotFound: true);
    }
    
    private void OnEnable()
    {
        if (inputActionMouseClick != null)
        {
            inputActionMouseClick.action.Enable();
            inputActionMouseClick.action.started += OnInputActionStarted;
            inputActionMouseClick.action.canceled += OnInputActionCanceled;
        }
        else
        {
            inputActionMouseClickBackup.Enable();
            inputActionMouseClickBackup.started += OnInputActionStarted;
            inputActionMouseClick.action.canceled += OnInputActionCanceled;
        }
    }

    private void OnDisable()
    {
        if (inputActionMouseClick != null)
        {
            inputActionMouseClick.action.started -= OnInputActionStarted;
            inputActionMouseClick.action.canceled -= OnInputActionCanceled;
            inputActionMouseClick.action.Disable();
        }
        else
        {
            inputActionMouseClickBackup.started -= OnInputActionStarted;
            inputActionMouseClickBackup.canceled -= OnInputActionCanceled;
            inputActionMouseClickBackup.Disable();
        }
    }

    private void OnInputActionStarted(InputAction.CallbackContext context) => TryGrabbing();
    private void OnInputActionCanceled(InputAction.CallbackContext context) => StopDragging();

    private void Update()
    {
        Drag();
    }

    private void TryGrabbing()
{
    if (isDragging)
        return;

    Vector2 camPos = GetCursorPos();
    Ray ray = cam.ScreenPointToRay(camPos);
    if (!Physics.Raycast(ray, out RaycastHit hit, 10000f, handleMask))
        return;

    // Need a valid point on the rotation plane to start from
    if (!TryGetPlanePoint(camPos, out Vector3 planePoint))
        return;

    isDragging = true;
    prevPlanePoint = planePoint;
}

private void StopDragging()
{
    if (!isDragging)
        return;

    isDragging = false;
}

private void Drag()
{
    if (!isDragging)
        return;

    Vector2 newCursorPos = GetCursorPos();

    if (!TryGetPlanePoint(newCursorPos, out Vector3 newPlanePoint))
        return;

    Vector3 axis = pivot.right;
    Vector3 a = prevPlanePoint - pivot.position;
    Vector3 b = newPlanePoint - pivot.position;
    
    if (a.sqrMagnitude < minPivotDistance * minPivotDistance ||
        b.sqrMagnitude < minPivotDistance * minPivotDistance)
    {
        prevPlanePoint = newPlanePoint;
        return;
    }

    float delta = Vector3.SignedAngle(a, b, axis);
    float maxStep = maxRotationRate * Time.deltaTime;
    delta = Mathf.Clamp(delta, -maxStep, maxStep);

    pivot.Rotate(Vector3.right, delta, Space.Self);
    prevPlanePoint = newPlanePoint;

    OnNewAngleAdded?.Invoke(delta);
}

private bool TryGetPlanePoint(Vector2 cursorPos, out Vector3 point)
{
    Plane plane = new Plane(pivot.right, pivot.position);
    Ray ray = cam.ScreenPointToRay(cursorPos);
    if (plane.Raycast(ray, out float enter))
    {
        point = ray.GetPoint(enter);
        return true;
    }
    point = default;
    return false;
}

private Vector2 GetCursorPos()
{
    Vector2 mousePos = inputActionMousePosition ?
        inputActionMousePosition.action.ReadValue<Vector2>() :
        inputActionMousePositionBackup.ReadValue<Vector2>();

    RenderTexture rt = cam.targetTexture;
    return new Vector2(
        mousePos.x / Screen.width  * rt.width,
        mousePos.y / Screen.height * rt.height);
}
}
