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

    public Transform fearSource;

    public void OnMove(InputAction.CallbackContext context)
    {
      // This returns Vector2.zero when context.canceled
      // is true, so no need to handle these separately.
      Vector2 capturedInput = _currentMove;
      _currentMove = context.ReadValue<Vector2>();
      //smoothedInput = Vector2.Lerp(capturedInput, _currentMove, Time.deltaTime * 5);
    }

    // Vector2 smoothedInput = Vector2.zero;
    // Vector2 velocity = Vector2.zero;
    private Vector3 moveThisFrame;
    private float deltaAngle = 0;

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
      if (fearSource != null)
      {
        Vector3 fearDir = transform.position - fearSource.position;
        _currentMove = new Vector2(fearDir.x, fearDir.z);
        if (fearDir.magnitude >= 10) {
          fearSource = null;
        }
      }


      Vector3 moveVelocity = _moveSpeed * (
          _currentMove.x * Vector3.right +
          _currentMove.y * Vector3.forward
        );
      
      moveThisFrame = Time.deltaTime * moveVelocity;
      
      cc.Move(moveThisFrame + Vector3.down * 9.88f * Time.deltaTime);
      if (!TryGetComponent<Animator>(out Animator anim)) return;
      anim.SetFloat("velX", (transform.worldToLocalMatrix * cc.velocity).x);
      anim.SetFloat("velY", (transform.worldToLocalMatrix * cc.velocity).z);
     
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
      if (hit.gameObject.TryGetComponent(out Rigidbody rb))
      {
        rb.AddForce(cc.velocity);
      }
    }
    void OnTriggerEnter(Collider other)
    {
        
      if (other.gameObject.CompareTag("Water")) {
        fearSource = other.transform;
        Debug.Log(name + " feared by " + other.gameObject.name);
      }
    }

    void LateUpdate()
    {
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
      float newdeltaAngle = Vector2.Angle(resultDir, targetDir) / spineTurnBones.Length;
      newdeltaAngle = Vector3.Dot(transform.right, moveThisFrame) > 0 ? newdeltaAngle : -newdeltaAngle;
      newdeltaAngle = Mathf.Clamp(newdeltaAngle, -90, 90);
      deltaAngle = Mathf.Lerp(deltaAngle, newdeltaAngle, Time.deltaTime * 10 );
 
      Debug.DrawRay(transform.position, transform.right.normalized * 5, Color.red);
      Debug.DrawRay(transform.position, moveThisFrame.normalized * 5, Color.green);
      for (int i = 0; i < spineTurnBones.Length; i++)
      {
          Transform segment = spineTurnBones[i];
          segment.Rotate(Vector3.back, deltaAngle * i/spineTurnBones.Length, Space.Self);
      }
    }
  }
