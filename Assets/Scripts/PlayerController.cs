using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float minX = -8.36f;
    [SerializeField] private float maxX = 8.36f;

    private InputAction moveAction;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        float direction = moveInput.x;
        Vector3 nextPosition = transform.position + new Vector3(direction * moveSpeed * Time.deltaTime, 0f, 0f);
        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        transform.position = nextPosition;
    }
}
