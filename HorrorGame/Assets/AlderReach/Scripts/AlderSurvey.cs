using UnityEngine;
using UnityEngine.InputSystem;

namespace Alder
{
    [RequireComponent(typeof(Camera), typeof(AlderWeather))]
    public sealed class AlderSurvey : MonoBehaviour
    {
        public Transform[] views;
        [SerializeField, Min(0f)]
        private float moveSpeed = 4f;
        [SerializeField, Min(1f)]
        private float sprintMultiplier = 4f;
        [SerializeField, Min(0f)]
        private float lookSensitivity = 0.12f;
        private Camera surveyCamera;
        private int currentIndex;
        private float yaw;
        private float pitch;
        private float roll;
        private bool looking;
        private CursorLockMode previousLockMode;
        private bool previousCursorVisible;
        private static readonly Key[] BookmarkKeys =
        {
            Key.Digit1,
            Key.Digit2,
            Key.Digit3,
            Key.Digit4,
            Key.Digit5,
            Key.Digit6,
            Key.Digit7,
            Key.Digit8,
            Key.Digit9,
            Key.Digit0
        };
        private void Awake()
        {
            surveyCamera = GetComponent<Camera>();
            SyncRotation();
        }

        private void Start()
        {
            Go(currentIndex);
        }

        public void Go(int index)
        {
            if (views == null || index < 0 || index >= views.Length)
                return;
            Transform view = views[index];
            if (view == null)
                return;
            if (surveyCamera == null)
                surveyCamera = GetComponent<Camera>();
            currentIndex = index;
            transform.SetPositionAndRotation(view.position, view.rotation);
            surveyCamera.fieldOfView = view.localScale.x;
            SyncRotation();
            GetComponent<AlderWeather>().Apply(index);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (keyboard != null)
            {
                for (int i = 0; i < BookmarkKeys.Length; i++)
                {
                    if (keyboard[BookmarkKeys[i]].wasPressedThisFrame)
                    {
                        Go(i);
                        return;
                    }
                }

                if (keyboard.rKey.wasPressedThisFrame)
                {
                    Go(currentIndex);
                    return;
                }
            }

            UpdateLook(mouse);
            if (keyboard != null)
                UpdateMovement(keyboard);
        }

        private void UpdateLook(Mouse mouse)
        {
            if (mouse == null || !mouse.rightButton.isPressed || !Application.isFocused)
            {
                ReleaseCursor();
                return;
            }

            if (!looking)
            {
                previousLockMode = Cursor.lockState;
                previousCursorVisible = Cursor.visible;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                looking = true;
                return;
            }

            Vector2 delta = mouse.delta.ReadValue();
            if (delta.sqrMagnitude <= 0f)
                return;
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -89.9f, 89.9f);
            transform.rotation = Quaternion.Euler(pitch, yaw, roll);
        }

        private void UpdateMovement(Keyboard keyboard)
        {
            float horizontal = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float forward = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            float vertical = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);
            Vector3 direction = transform.right * horizontal + transform.forward * forward + Vector3.up * vertical;
            bool sprinting = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            float speed = moveSpeed * (sprinting ? sprintMultiplier : 1f);
            transform.position += Vector3.ClampMagnitude(direction, 1f) * speed * Time.unscaledDeltaTime;
        }

        private void SyncRotation()
        {
            Vector3 angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = Mathf.DeltaAngle(0f, angles.x);
            roll = angles.z;
        }

        private void ReleaseCursor()
        {
            if (!looking)
                return;
            Cursor.lockState = previousLockMode;
            Cursor.visible = previousCursorVisible;
            looking = false;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ReleaseCursor();
        }

        private void OnDisable()
        {
            ReleaseCursor();
        }
    }
}
