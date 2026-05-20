using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionManager : MonoBehaviour
{
    public static InspectionManager Instance { get; private set; }

    [Header("Inspection Setup")]
    public Transform inspectionPoint; 
    public GameObject solidSlateBackdrop; 
    public float startingScaleMultiplier = 1f;

    [Header("Swipe Settings")]
    public float swipeRotationSpeed = 0.2f;
    public float pcMouseRotationSpeed = 5f;

    [Header("Zoom Settings")]
    public float minZoom = 0.5f;
    public float maxZoom = 4f;
    public float pinchZoomSpeed = 0.005f;
    public float scrollZoomSpeed = 0.5f;

    // State Tracking
    private Transform currentObject;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    
    private Quaternion originalInspectionPointRotation;
    private Quaternion gyroInitialOffset;
    
    private float currentZoom;
    private bool isInspecting = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        
        if (solidSlateBackdrop != null) solidSlateBackdrop.SetActive(false);

        // --- THE HARDWARE HACK ---
        // Force the physical mobile OS to turn on the gyro chip using the old input system
        UnityEngine.Input.gyro.enabled = true;

        // Add the New Input System profile
        if (AttitudeSensor.current == null)
        {
            InputSystem.AddDevice<AttitudeSensor>();
        }
        
        // Turn it on immediately at launch so it is fully booted up by the time you tap an object
        if (AttitudeSensor.current != null)
        {
            InputSystem.EnableDevice(AttitudeSensor.current);
        }
    }

    private void Update()
    {
        if (!isInspecting || currentObject == null) return;

        HandleSwipeRotation();
        HandleGyroRotation();
        HandleZoom();
    }

    public void StartInspection(Transform targetObject, float customScale = 0f)
    {
        if (isInspecting) return;

        currentObject = targetObject;
        
        originalPosition = currentObject.position;
        originalRotation = currentObject.rotation;
        originalScale = currentObject.localScale; 
        
        originalInspectionPointRotation = inspectionPoint.localRotation;
        gyroInitialOffset = Quaternion.identity; 

        currentZoom = customScale > 0f ? customScale : startingScaleMultiplier;
        
        currentObject.position = inspectionPoint.position;
        currentObject.localScale = originalScale * currentZoom; 
        
        if (solidSlateBackdrop != null) solidSlateBackdrop.SetActive(true);
        isInspecting = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ChangeState(GameManager.AppState.ViewingInfo);
        }
    }

    public void StopInspection()
    {
        if (!isInspecting) return;

        currentObject.position = originalPosition;
        currentObject.rotation = originalRotation;
        currentObject.localScale = originalScale; 
        
        inspectionPoint.localRotation = originalInspectionPointRotation;
        
        currentObject = null;
        
        if (solidSlateBackdrop != null) solidSlateBackdrop.SetActive(false);
        isInspecting = false;
        
        // We DO NOT disable the AttitudeSensor here anymore. 
        // Let it run in the background so Android doesn't kill it.

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ChangeState(GameManager.AppState.Exploring);
        }
    }

    private void HandleSwipeRotation()
    {
        float rotX = 0f;
        float rotY = 0f;

#if UNITY_EDITOR
        if (Input.GetMouseButton(0))
        {
            rotX = Input.GetAxis("Mouse X") * pcMouseRotationSpeed;
            rotY = Input.GetAxis("Mouse Y") * pcMouseRotationSpeed;
        }
#else
        if (Input.touchCount > 0)
        {
            UnityEngine.Touch touch = Input.GetTouch(0);
            
            if (touch.phase == UnityEngine.TouchPhase.Moved)
            {
                rotX = touch.deltaPosition.x * swipeRotationSpeed;
                rotY = touch.deltaPosition.y * swipeRotationSpeed;
            }
        }
#endif

        if (Mathf.Abs(rotX) > 0.01f || Mathf.Abs(rotY) > 0.01f)
        {
            Transform cam = Camera.main.transform;
            currentObject.Rotate(cam.up, -rotX, Space.World);
            currentObject.Rotate(cam.right, rotY, Space.World);
        }
    }

    private void HandleGyroRotation()
    {
        if (AttitudeSensor.current != null && AttitudeSensor.current.enabled)
        {
            Quaternion deviceAttitude = AttitudeSensor.current.attitude.ReadValue();
            
            if (deviceAttitude.x == 0 && deviceAttitude.y == 0 && deviceAttitude.z == 0 && deviceAttitude.w == 0) return;

            Quaternion unityRotation = new Quaternion(deviceAttitude.x, deviceAttitude.y, -deviceAttitude.z, -deviceAttitude.w);
            
            if (gyroInitialOffset == Quaternion.identity)
            {
                gyroInitialOffset = Quaternion.Inverse(unityRotation) * originalInspectionPointRotation;
            }

            inspectionPoint.localRotation = unityRotation * gyroInitialOffset;
        }
    }

    private void HandleZoom()
    {
#if UNITY_EDITOR
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            currentZoom += scroll * scrollZoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            currentObject.localScale = originalScale * currentZoom;
        }
#else
        if (Input.touchCount == 2)
        {
            UnityEngine.Touch touchZero = Input.GetTouch(0);
            UnityEngine.Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            currentZoom -= deltaMagnitudeDiff * pinchZoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            
            currentObject.localScale = originalScale * currentZoom;
        }
#endif
    }
}