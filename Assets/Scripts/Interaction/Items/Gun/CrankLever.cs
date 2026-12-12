using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrankLever : MonoBehaviour
{
    public event Action<float> OnNewAngleAdded = null;
    
    [SerializeField] private Transform pivot = null;
    [SerializeField] private LayerMask handleMask = 0;
    
    /// <summary>
    /// The max angle per seconds the crank can rotate
    /// </summary>
    [SerializeField] private float maxRotationRate = 360f;
    
    [SerializeField] private InputActionAsset inputActionAsset = null;
    [SerializeField] private InputActionReference inputActionMouseClick = null;
    [SerializeField] private InputActionReference inputActionMousePosition = null;
    
    /// <summary>
    /// If the mouse is too close to the pivot, the rotation becomes unstable
    /// </summary>
    [SerializeField] private float minPivotDistance = 0.025f;

    [SerializeField] private Vector3 localAxis = Vector3.up;
    
    [SerializeField] private AudioSource audioSource = null;
    [SerializeField] private AudioClip crankLeverSound = null;
    
    private InputAction inputActionMouseClickBackup = null;
    private InputAction inputActionMousePositionBackup = null;
    
    private Camera cam = null;
    private bool isDragging = false;
    private Vector2 prevCursorPos = Vector2.zero;
    
    private Vector3 AxisWorld => pivot.TransformDirection(localAxis.normalized);
            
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
            inputActionMouseClick.action.started += OnInputActionStarted;
            inputActionMouseClick.action.canceled += OnInputActionCanceled;
        }
        else
        {
            inputActionMouseClickBackup.started += OnInputActionStarted;
            inputActionMouseClickBackup.canceled += OnInputActionCanceled;
        }

        isDragging = false;
    }

    private void OnDisable()
    {
        if (inputActionMouseClick != null)
        {
            inputActionMouseClick.action.started -= OnInputActionStarted;
            inputActionMouseClick.action.canceled -= OnInputActionCanceled;
        }
        else
        {
            inputActionMouseClickBackup.started -= OnInputActionStarted;
            inputActionMouseClickBackup.canceled -= OnInputActionCanceled;
        }
        
        isDragging = false;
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
        
        Physics.SyncTransforms();
        
        if (!Physics.Raycast(ray, out RaycastHit hit, 10000f, handleMask))
            return;

        isDragging = true;
        prevCursorPos = camPos;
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

        if (!TryGetPlanePoint(prevCursorPos, out Vector3 prevPoint) ||
            !TryGetPlanePoint(newCursorPos, out Vector3 newPoint))
        {
            prevCursorPos = newCursorPos;
            StopAudio();
            return;
        }

        Vector3 a = prevPoint - pivot.position;
        Vector3 b = newPoint - pivot.position;
        
        if (a.sqrMagnitude < minPivotDistance * minPivotDistance ||
            b.sqrMagnitude < minPivotDistance * minPivotDistance)
        {
            prevCursorPos = newCursorPos;
            StopAudio();
            return;
        }

        float cursorDelta = Vector3.SignedAngle(a, b, AxisWorld);
        prevCursorPos = newCursorPos;

        if (cursorDelta <= 0f)
            return;

        float step = Mathf.Min(cursorDelta, maxRotationRate * Time.deltaTime);
        pivot.Rotate(localAxis, step, Space.Self);
        OnNewAngleAdded?.Invoke(step);

        PlayAudio(crankLeverSound, true);
    }

    private bool TryGetPlanePoint(Vector2 cursorPos, out Vector3 point)
    {
        Plane plane = new Plane(AxisWorld, pivot.position);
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

    private void PlayAudio(AudioClip clip, bool loop = false)
    {
        if (audioSource.clip == clip && audioSource.isPlaying)
            return;
        
        audioSource.loop = loop;
        audioSource.clip = clip;
        audioSource.Play();
    }

    private void StopAudio()
    {
        if (!audioSource.isPlaying)
            return;
        
        audioSource.Stop();
    }
}
