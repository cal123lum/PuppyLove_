using PlasticPipe.PlasticProtocol.Client.Proxies;
using UnityEngine;
using UnityEngine.InputSystem;

    public enum PlayerIndex {Player1, Player2}

  public class PlayerMover : MonoBehaviour
  {
    public PlayerIndex player;
    [SerializeField] private float _moveSpeed = 10;
    private Vector2 _currentMove;

    private CharacterController cc;

    public Transform[] spineTurnBones = new Transform[0];

    public void OnMove(InputAction.CallbackContext context)
    {
      // This returns Vector2.zero when context.canceled
      // is true, so no need to handle these separately.
      _currentMove = context.ReadValue<Vector2>();
    }

    Vector2 smoothDeltaPosition = Vector2.zero;
    Vector2 velocity = Vector2.zero;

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
      if (!TryGetComponent<Animator>(out Animator anim)) return;
      anim.SetFloat("velX", (transform.worldToLocalMatrix * cc.velocity).x);
      anim.SetFloat("velY", (transform.worldToLocalMatrix * cc.velocity).z);
      
      if (Mathf.Approximately(moveThisFrame.magnitude, 0))
      {
        return;
      }

      moveThisFrame.Normalize();
      Vector2 targetDir = new Vector2(moveThisFrame.x, moveThisFrame.z);
      Vector2 currentDir = new Vector2(transform.forward.x, transform.forward.z);
      Vector2 resultDir = Vector2.Lerp(currentDir, targetDir, 10 * Time.deltaTime);

      Vector3 resultdir3 = new Vector3(resultDir.x, 0, resultDir.y);
      Quaternion resultRot = Quaternion.LookRotation(resultdir3);

      transform.rotation = resultRot;
      if (spineTurnBones.Length == 0) return;
      float deltaAngle = Vector2.Angle(currentDir, targetDir) / spineTurnBones.Length;

      for (int i = 0; i < spineTurnBones.Length; i++)
      {
          Quaternion segmentcurrot = spineTurnBones[i].rotation;
          Quaternion segmentresultrot = Quaternion.Slerp(Quaternion.identity, resultRot, i/spineTurnBones.Length);
          spineTurnBones[i].rotation = segmentresultrot;
      }
    }
  }
