using UnityEngine;

#nullable enable

namespace ObstacleCourse3D
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(PlayerInput))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody rb;
        [SerializeField] private CapsuleCollider capsuleCollider;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private Transform cameraTransform;

        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float runSpeed = 10f;
        [SerializeField] private float rotationSpeed = 15f;

        [Header("Jump & Gravity")]
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer; 
        [SerializeField] private bool onGround;

        [Header("Camera Settings")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private float cameraDistance = 4f;
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 1.5f, 0f);
        [SerializeField] private LayerMask cameraObstacleLayers;

        [Header("Camera Status")]
        [SerializeField] private float targetPitch;
        [SerializeField] private float targetYaw;

        private bool CanControl = true;

        private void Awake()
        {
            rb ??= GetComponent<Rigidbody>();
            capsuleCollider ??= GetComponent<CapsuleCollider>();
            playerInput ??= GetComponent<PlayerInput>();
            
            if (rb != null)
            {
                rb.freezeRotation = true;
                rb.useGravity = true;
            }
            
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Start()
        {
            // Lock cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Camera initiation
            if (cameraTransform != null)
            {
                Vector3 currentRotation = cameraTransform.eulerAngles;
                targetYaw = currentRotation.y;
                targetPitch = currentRotation.x;
            }
        }

        private void Update()
        {
            if (!CanControl) return;
            HandleGroundCheck();
            HandleMovement();
            HandleGravityAndJump();
        }

        private void LateUpdate()
        {
            HandleCameraRotation();
        }

        private void HandleGroundCheck()
        {
            // check on ground sebagai kondisi untuk bisa lompat
            Vector3 checkPosition;
            if (groundCheckPoint != null)
            {
                checkPosition = groundCheckPoint.position;
            }
            else
            {
                // jika point tidak ada cek dari posisi capsule collider radius;
                float radius = capsuleCollider != null ? capsuleCollider.radius : 0.5f;
                checkPosition = transform.position + Vector3.up * (radius - 0.05f);
            }

            // physic check lingkaran dari point yang didapat
            onGround = Physics.CheckSphere(checkPosition, groundCheckRadius, groundLayer);
        }

        private void HandleMovement()
        {
            Vector2 moveInput = playerInput.MoveInput;
            float speed = playerInput.IsRunning ? runSpeed : walkSpeed;

            Vector3 targetVelocity = Vector3.zero;

            // Don't calculate move direction if there is no input
            if (moveInput.magnitude > 0.01f && cameraTransform != null)
            {
                // Calculate move direction relative to camera facing direction
                Vector3 cameraForward = cameraTransform.forward;
                Vector3 cameraRight = cameraTransform.right;

                // Flatten horizontal plane
                cameraForward.y = 0f;
                cameraRight.y = 0f;
                cameraForward.Normalize();
                cameraRight.Normalize();

                Vector3 moveDir = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;

                // Rotate player towards the movement direction
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

                targetVelocity = moveDir * speed;
            }

            if (rb != null)
            {
                rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
            }
        }

        private void HandleGravityAndJump()
        {
            // Check for jump input
            if (playerInput.JumpPressed && onGround && rb != null)
            {
                // Calculate jump velocity: v = sqrt(2 * g * h)
                float jumpVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpVelocity, rb.linearVelocity.z);
            }
        }

        private void HandleCameraRotation()
        {
            if (cameraTransform == null) return;

            // Update camera angles based on mouse input from PlayerInput
            targetYaw += playerInput.CameraInput.x * mouseSensitivity;
            targetPitch -= playerInput.CameraInput.y * mouseSensitivity;
            targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

            // Compute camera rotation
            Quaternion cameraRotation = Quaternion.Euler(targetPitch, targetYaw, 0f);

            // Target position is the player's position offset by cameraOffset
            Vector3 targetPos = transform.position + cameraOffset;

            // Initial desired camera position (without collision adjustment)
            Vector3 desiredCamPos = targetPos - (cameraRotation * Vector3.forward * cameraDistance);

            // Collision check: prevent camera from clipping into geometry
            float currentDistance = cameraDistance;
            Vector3 rayDirection = (desiredCamPos - targetPos).normalized;

            // We perform a raycast from targetPos to desiredCamPos.
            // Exclude player layer from collision to avoid camera zooming in when ray hitting player.
            // Make sure the raycast does not hit the player by checking layers.
            RaycastHit hit;
            if (Physics.Raycast(targetPos, rayDirection, out hit, cameraDistance, cameraObstacleLayers))
            {
                // Set distance to the hit point, offset slightly to prevent clipping
                currentDistance = Mathf.Clamp(hit.distance - 0.2f, 0.5f, cameraDistance);
            }

            // Apply final camera position and rotation
            Vector3 finalCamPos = targetPos + rayDirection * currentDistance;
            cameraTransform.position = finalCamPos;
            cameraTransform.rotation = cameraRotation;
        }

        public void ChangeControl(bool condition)
        { 
            CanControl = condition;
        }

        // Draw Gizmos to visualize ground check sphere and camera pivot in Scene View
        private void OnDrawGizmosSelected()
        {
            // Draw ground check sphere
            Gizmos.color = onGround ? Color.green : Color.red;
            Vector3 checkPosition;
            if (groundCheckPoint != null)
            {
                checkPosition = groundCheckPoint.position;
            }
            else if (capsuleCollider != null)
            {
                checkPosition = transform.position + Vector3.up * (capsuleCollider.radius - 0.05f);
            }
            else
            {
                checkPosition = transform.position;
            }
            Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);

            // Draw camera follow target point
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position + cameraOffset, 0.15f);
        }
    }
}
