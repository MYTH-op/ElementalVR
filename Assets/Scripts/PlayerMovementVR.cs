using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementVR : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform xrCamera;                    // Drag Main Camera here
    public InputActionProperty moveAction;        // Left joystick movement (XRI LeftHand Move)

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // Movement direction based on camera forward
        Vector3 forward = new Vector3(xrCamera.forward.x, 0, xrCamera.forward.z).normalized;
        Vector3 right = new Vector3(xrCamera.right.x, 0, xrCamera.right.z).normalized;

        Vector3 move = (forward * input.y + right * input.x) * moveSpeed * Time.deltaTime;
        controller.Move(move);
    }
}
