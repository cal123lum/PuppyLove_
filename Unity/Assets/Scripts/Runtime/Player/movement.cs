using UnityEngine;
using UnityEngine.InputSystem;

    public enum PlayerIndex {Player1, Player2}

  public class PlayerMover : MonoBehaviour
  {
    public PlayerIndex player;
    [SerializeField] private float _moveSpeed = 10;
    private Vector2 _currentMove;

    private CharacterController cc;

    public void OnMove(InputAction.CallbackContext context)
    {
      // This returns Vector2.zero when context.canceled
      // is true, so no need to handle these separately.
      _currentMove = context.ReadValue<Vector2>();
    }

    private void Start()
    {
        if (player == PlayerIndex.Player2) {
            GetComponent<PlayerInput>().SwitchCurrentControlScheme("ijkl", Keyboard.current);
        } else {
            GetComponent<PlayerInput>().SwitchCurrentControlScheme("Keyboard&Mouse", Keyboard.current);
        }

        if (!TryGetComponent<CharacterController>(out cc))
        {
          Debug.LogError("missing character controller on " + name);
        }
    }

    private void Update()
    {
      Vector3 moveVelocity = _moveSpeed * (
          _currentMove.x * Vector3.right +
          _currentMove.y * Vector3.forward
        );
      
      Vector3 moveThisFrame = Time.deltaTime * moveVelocity;
      cc.Move(moveThisFrame);
    }
  }
