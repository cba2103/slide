using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PS1HorrorPrototype
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera viewCamera;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float stickToGroundForce = -2f;

        [Header("Mouse Look")]
        [SerializeField] private float mouseSensitivity = 2.2f;
        [SerializeField] private float minPitch = -78f;
        [SerializeField] private float maxPitch = 78f;
        [SerializeField] private bool lockCursorOnStart = true;

        private CharacterController characterController;
        private float verticalVelocity;
        private float pitch;
        private bool inputEnabled = true;

        public Camera ViewCamera => viewCamera;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (viewCamera == null)
            {
                viewCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Start()
        {
            if (lockCursorOnStart)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            if (!inputEnabled)
            {
                return;
            }

            Look();
            Move();
        }

        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
        }

        public void ResetVerticalVelocity()
        {
            verticalVelocity = stickToGroundForce;
        }

        public void SetViewDirection(Vector3 worldDirection)
        {
            if (worldDirection.sqrMagnitude < 0.001f)
            {
                return;
            }

            Vector3 normalized = worldDirection.normalized;
            Vector3 flatDirection = new Vector3(normalized.x, 0f, normalized.z);
            if (flatDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
            }

            pitch = Mathf.Clamp(-Mathf.Asin(normalized.y) * Mathf.Rad2Deg, minPitch, maxPitch);
            if (viewCamera != null)
            {
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        private void Look()
        {
            Vector2 look = ReadLookInput();
            float mouseX = look.x * mouseSensitivity;
            float mouseY = look.y * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);

            pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);
            if (viewCamera != null)
            {
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        private void Move()
        {
            Vector2 moveInput = ReadMoveInput();
            Vector3 input = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f);
            Vector3 move = transform.TransformDirection(input) * walkSpeed;

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = stickToGroundForce;
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            move.y = verticalVelocity;
            characterController.Move(move * Time.deltaTime);
        }

        private Vector2 ReadMoveInput()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;
            if (keyboard.aKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed) y += 1f;
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
#else
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        }

        private Vector2 ReadLookInput()
        {
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return Vector2.zero;
            }

            return mouse.delta.ReadValue() * 0.05f;
#else
            return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
        }
    }
}
