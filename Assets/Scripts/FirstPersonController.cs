using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    const float Speed = 2.5f;
    const float SprintMultiplier = 1.8f;
    const float MouseSensitivity = 0.08f;
    const float Gravity = -9.81f;
    const float FieldOfView = 70f;
    const float MaxRadius = 12.6f;

    public Transform cameraTransform;

    CharacterController controller;
    ArtworkPlacer placer;
    float pitch;
    float verticalVelocity;
    Vector3 currentMove;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        placer = FindFirstObjectByType<ArtworkPlacer>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        cameraTransform.localPosition = new Vector3(0f, 1.6f, 0f);
        var cam = cameraTransform.GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = FieldOfView;
        LockCursor(true);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        if (kb.escapeKey.wasPressedThisFrame) LockCursor(false);
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame) LockCursor(true);
            return;
        }

        Vector2 look = Vector2.ClampMagnitude(mouse.delta.ReadValue(), 40f) * MouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
        float z = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
        float s = kb.leftShiftKey.isPressed ? Speed * SprintMultiplier : Speed;
        Vector3 target = (transform.right * x + transform.forward * z).normalized * s;
        currentMove = Vector3.Lerp(currentMove, target, 1f - Mathf.Exp(-10f * Time.deltaTime));

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += Gravity * Time.deltaTime;

        Vector3 move = currentMove;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Stay in front of the paintings, except in the entrance gap
        Vector3 p = transform.position;
        Vector2 flat = new Vector2(p.x, p.z);
        float r = flat.magnitude;
        if (r > MaxRadius && r < 15.3f)
        {
            float entrance = placer != null ? placer.entranceAngle : 180f;
            float half = (placer != null ? placer.entranceWidth : 40f) / 2f + 10f;
            float angle = Mathf.Atan2(p.x, p.z) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(angle, entrance)) > half)
            {
                Vector2 t = flat.normalized * MaxRadius;
                controller.Move(new Vector3(t.x - p.x, 0f, t.y - p.z));
            }
        }
    }
}