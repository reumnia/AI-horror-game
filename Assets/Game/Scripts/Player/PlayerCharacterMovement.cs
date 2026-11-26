using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField] InputManager input;

    [Header("Movement")]
    [SerializeField] float walkSpeed = 4f;
    [SerializeField] float sprintSpeed = 7f;
    [SerializeField] float gravity = -20f;

    [Header("Stamina")]
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float drainRate = 20f;
    [SerializeField] float regenRate = 15f;

    CharacterController _controller;
    float _stamina;
    float _fallSpeed;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _stamina = maxStamina;
    }
    void Update()
    {
        bool isMoving = input.Move != Vector2.zero;
        bool isSprinting = input.SprintHeld && isMoving && _stamina > 0f;

        if (isSprinting)
        {
            _stamina -= drainRate * Time.deltaTime;
        }
        else
        {
            _stamina += regenRate * Time.deltaTime;
        }
        _stamina = Mathf.Clamp(_stamina, 0f, maxStamina);

        Vector3 direction = transform.right * input.Move.x + transform.forward * input.Move.y;
        direction = Vector3.ClampMagnitude(direction, 1f);
        float speed = isSprinting?sprintSpeed : walkSpeed;

        if (_controller.isGrounded)
        {
            _fallSpeed = -2f; 
        }
        else
        {
            _fallSpeed += gravity * Time.deltaTime;
        }

        Vector3 velocity = direction * speed + Vector3.up * _fallSpeed;
        _controller.Move(velocity * Time.deltaTime);
    }
}
