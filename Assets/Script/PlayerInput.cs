using UnityEngine;

namespace ObstacleCourse3D
{
    public class PlayerInput : MonoBehaviour
    {
        [Header("Pengaturan Axis")]
        [SerializeField] private string horizontalAxis = "Horizontal";
        [SerializeField] private string verticalAxis = "Vertical";
        [SerializeField] private string mouseXAxis = "Mouse X";
        [SerializeField] private string mouseYAxis = "Mouse Y";

        [Header("Key Bindings")]
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode runKey = KeyCode.LeftShift;

        // Status field private yang diekspos ke Inspector
        [Header("Status Debug")]
        [SerializeField] private Vector2 moveInput;
        [SerializeField] private Vector2 cameraInput;
        [SerializeField] private bool jumpPressed;
        [SerializeField] private bool isRunning;

        // Properti publik untuk mengakses nilai input
        public Vector2 MoveInput => moveInput;
        public Vector2 CameraInput => cameraInput;
        public bool JumpPressed => jumpPressed;
        public bool IsRunning => isRunning;

        private void Update()
        {
            // Membaca input pergerakan
            float h = Input.GetAxisRaw(horizontalAxis);
            float v = Input.GetAxisRaw(verticalAxis);
            moveInput = new Vector2(h, v).normalized;

            // Membaca input mouse untuk rotasi kamera
            float mouseX = Input.GetAxis(mouseXAxis);
            float mouseY = Input.GetAxis(mouseYAxis);
            cameraInput = new Vector2(mouseX, mouseY);

            // Membaca input lompat
            jumpPressed = Input.GetKeyDown(jumpKey);

            // Membaca input lari
            isRunning = Input.GetKey(runKey);
        }
    }
}
