using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private InputAction moveAction;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        float direction = moveInput.x;
        transform.position += new Vector3(direction * moveSpeed * Time.deltaTime, 0f, 0f);
    }
}
