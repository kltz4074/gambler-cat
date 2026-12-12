using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrankLever : MonoBehaviour
{
    public event Action<float> OnNewAngleAdded = null;
    
    [SerializeField] private Transform pivot = null;
    [SerializeField] private LayerMask handleMask = 0;
    
    [SerializeField] private InputActionAsset inputActionAsset = null;
    [SerializeField] private InputActionReference inputActionMouseClick = null;
    [SerializeField] private InputActionReference inputActionMousePosition = null;
    
    /// <summary>
    /// If the mouse is too close to the pivot the rotation becomes unstable
    /// </summary>
    [SerializeField] private float minPivotDistance = 0.025f;
    
    /// <summary>
    /// Any single-frame angle larger than this is considered a teleport.
    /// Meaning the cursor crossed the pivot and the player made an illegal move
    /// </summary>
    [SerializeField] private float maxAngleJump = 90f;

    /// <summary>
    /// If the cursor "teleported", it must come back within this angle of the handle to resume the rotation
    /// </summary>
    [SerializeField] private float resumeAngle = 45f;
    
    [SerializeField] private Vector3 localAxis = Vector3.up;
    
    [SerializeField] private AudioSource audioSourceCrank = null;
    [SerializeField] private AudioSource audioSourceOneShot = null;
    [SerializeField] private AudioClip crankLeverSound = null;
    [SerializeField] private AudioClip endCrankLeverSound = null;
    
    [SerializeField] private float audioStopDelay = 0.15f;  // seconds of idle before the sound stops
    
    private InputAction inputActionMouseClickBackup = null;
    private InputAction inputActionMousePositionBackup = null;
    
    private Camera cam = null;
    private bool isDragging = false;
    private Vector3 grabLocalPoint = Vector3.zero;
    private bool cursorLost = false;
    
    //Audio helper
    private float previousDelta = 0;
    private bool isRotating = false;
    private float lastRotationTime = float.NegativeInfinity;
    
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
        HandleIdle(previousDelta, false);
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
        cursorLost = false;
        previousDelta = 0f;
        grabLocalPoint = pivot.InverseTransformPoint(hit.point);
    }

    private void StopDragging()
    {
        if (!isDragging)
            return;

        isDragging = false;
        HandleIdle(previousDelta, false);
    }
    
    private void Drag()
    {
        if (!isDragging)
            return;

        Vector3 grabWorld = pivot.TransformPoint(grabLocalPoint);

        // Get the position of the cursor on the plane of the handle (grabbed point)
        if (!TryGetPlanePoint(GetCursorPos(), AxisWorld, grabWorld, out Vector3 cursorPoint))
        {
            HandleIdle(previousDelta);
            return;
        }

        // Handle direction and cursor direction projected onto the rotation plane
        Vector3 handleDir = Vector3.ProjectOnPlane(grabWorld - pivot.position, AxisWorld);
        Vector3 cursorDir = Vector3.ProjectOnPlane(cursorPoint - pivot.position, AxisWorld);

        if (handleDir.sqrMagnitude < minPivotDistance * minPivotDistance ||
            cursorDir.sqrMagnitude < minPivotDistance * minPivotDistance)
        {
            HandleIdle(previousDelta);
            return;
        }

        // Angle between the cursor and the handle
        float delta = Vector3.SignedAngle(handleDir, cursorDir, AxisWorld);
        float absDelta = Mathf.Abs(delta);

        if (cursorLost)
        {
            // Wait for cursor to come back within range wanted
            if (absDelta > resumeAngle)
            {
                HandleIdle(previousDelta);
                return;
            }
            cursorLost = false;
        }
        else if (absDelta > maxAngleJump)
        {
            // Cursor teleported
            cursorLost = true;
            HandleIdle(previousDelta);
            return;
        }

        // Ignore any rotation that is not clockwise or close to O
        if (delta <= 0.01f)
        {
            previousDelta = delta;
            HandleIdle(delta);
            return;
        }

        isRotating = true;
        previousDelta = delta;
        lastRotationTime = Time.time;
        
        pivot.Rotate(localAxis, delta, Space.Self);
        OnNewAngleAdded?.Invoke(delta);

        PlayAudio(crankLeverSound, true);
    }
    
    private bool TryGetPlanePoint(Vector2 cursorPos, Vector3 axis, Vector3 pointOnPlane, out Vector3 point)
    {
        Plane plane = new Plane(axis, pointOnPlane);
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
        if (audioSourceCrank.clip == clip && audioSourceCrank.isPlaying)
            return;
        
        audioSourceCrank.loop = loop;
        audioSourceCrank.clip = clip;
        audioSourceCrank.Play();
    }

    private void StopAudio()
    {
        isRotating = false;
        if (!audioSourceCrank.isPlaying)
            return;
        
        audioSourceCrank.Stop();
    }
    
    private void HandleIdle(float delta, bool useTime = true)
    {
        if (useTime && Time.time - lastRotationTime < audioStopDelay)
            return;
        
        if (isRotating)
        {
            isRotating = false;
            audioSourceOneShot.PlayOneShot(endCrankLeverSound);
        }
        StopAudio();
    }
}
