using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerControllerMobile : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3.5f;
    private float gravity = -9.81f;
    private Vector3 velocity;
    
    [Header("Camera Look")]
    public Transform playerCamera;
    public float lookSensitivity = 15f; 
    public float editorLookSensitivity = 2f; // Separate sensitivity for PC mouse
    private float xRotation = 0f;

    [Header("Touch Input References")]
    public FloatingJoystick leftJoystick;
    public SwipeZone rightSwipeZone; 

    private CharacterController controller;
    private IInteractable currentTarget; // Tracks what we are currently looking at

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Safety check: Only allow movement/looking if we are in the Exploring state.
        // (Assuming you have a GameManager. If not, you can temporarily comment this line out!)
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.AppState.Exploring) 
            return;

        HandleMovement();
        HandleLook();
        HandleGaze();
        HandleTouchTap();
    }

    private void HandleMovement()
    {
        Vector2 input = Vector2.zero;

#if UNITY_EDITOR
        // --- PC EDITOR MOVEMENT (WASD or Arrow Keys) ---
        input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
#else
        // --- MOBILE TOUCH MOVEMENT ---
        if (leftJoystick != null) input = leftJoystick.InputVector;
#endif

        if (input.sqrMagnitude > 1f) input.Normalize();

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
            
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleLook()
    {
        float lookX = 0f;
        float lookY = 0f;

#if UNITY_EDITOR
        // --- PC EDITOR LOOK (Hold Right-Click to pan camera) ---
        if (Input.GetMouseButton(1)) 
        {
            lookX = Input.GetAxis("Mouse X") * editorLookSensitivity;
            lookY = Input.GetAxis("Mouse Y") * editorLookSensitivity;
        }
#else
        // --- MOBILE TOUCH SWIPE LOOK ---
        if (rightSwipeZone != null)
        {
            lookX = rightSwipeZone.swipeDelta.x * lookSensitivity * Time.deltaTime;
            lookY = rightSwipeZone.swipeDelta.y * lookSensitivity * Time.deltaTime;
            rightSwipeZone.swipeDelta = Vector2.zero; // Reset delta
        }
#endif

        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * lookX);
    }

    private void HandleGaze()
    {
        // Shoot a ray directly forward from the center of the camera lens
        Ray gazeRay = new Ray(playerCamera.position, playerCamera.forward);
        
        if (Physics.Raycast(gazeRay, out RaycastHit hit, 20f))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            // If we look at a NEW interactable object
            if (interactable != currentTarget)
            {
                if (currentTarget != null) currentTarget.OnLoseFocus();
                currentTarget = interactable;
                if (currentTarget != null) currentTarget.OnFocus();
            }
        }
        else
        {
            // If we look at nothing (e.g., an empty wall)
            if (currentTarget != null)
            {
                currentTarget.OnLoseFocus();
                currentTarget = null;
            }
        }
    }

    private void HandleTouchTap()
    {
#if UNITY_EDITOR
        // --- PC EDITOR INTERACTION (Left Mouse Click) ---
        if (Input.GetMouseButtonDown(0))
        {
            ShootInteractRay(Input.mousePosition);
        }
#else
        // --- MOBILE INTERACTION (Screen Tap) ---
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began)
                {
                    ShootInteractRay(touch.position);
                }
            }
        }
#endif
    }

    private void ShootInteractRay(Vector2 screenPosition)
    {
        Ray ray = playerCamera.GetComponent<Camera>().ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 20f))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}