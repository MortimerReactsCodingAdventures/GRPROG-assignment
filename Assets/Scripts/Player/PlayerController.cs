using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("raycast Settings")]
    public LayerMask shootlayer;

    [Header("Movement Settings")]
    [SerializeField] GameObject spawnPoint;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpPressed;
    private PlayerStats stats;
    private Vector3 forceDirection = Vector3.zero;

    [Header("Object References")]
    public Camera Camera;
    public CinemachineInputAxisController Sensitivity;
    [SerializeField] private InputActionReference moveActionReference;
    public Slider moveSliderX;
    public Slider moveSliderY;

    

    float SensitivityX;
    float SensitivityY;

    public void ChangeSensitivityX()
    {
        var xController = Sensitivity.GetController("Look Orbit X");

        xController.Input.Gain = moveSliderX.value;
        SensitivityX = moveSliderX.value;

        PlayerPrefs.SetFloat("SensitivityX", SensitivityX);

        print("Changed SensX");
    }
    public void ChangeSensitivityY()
    {
        var yController = Sensitivity.GetController("Look Orbit Y");

        yController.Input.Gain = -moveSliderY.value;
        SensitivityY = moveSliderY.value;

        PlayerPrefs.SetFloat("SensitivityY", SensitivityX);

        print("Changed SensY");
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<PlayerStats>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        moveSliderX.value = PlayerPrefs.GetFloat("SensitivityX");
        moveSliderY.value = PlayerPrefs.GetFloat("SensitivityY");

        ChangeSensitivityX();
        ChangeSensitivityY();
    }


    private Vector3 GetCameraForward(Camera playerCamera)
    {
        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    Vector3 GetCameraRight(Camera playerCamera)
    {
        Vector3 right = playerCamera.transform.right;
        right.y=  0f;
        return right.normalized;
    }

    public void OnJump(InputValue value)
    {
        jumpPressed = value.isPressed;
    }

    private void Start()
    {
        Respawn();
        print(Sensitivity.GetController("Look Orbit X").Input.Gain);
    }

    private void Respawn()
    {
        gameObject.transform.position = spawnPoint.transform.position;
    }

    private void FixedUpdate()
    {
        forceDirection += moveActionReference.action.ReadValue<Vector2>().x * GetCameraRight(Camera);
        forceDirection += moveActionReference.action.ReadValue<Vector2>().y * GetCameraForward(Camera);

        rb.AddForce(forceDirection * stats.GetMoveSpeed(), ForceMode.Impulse);
        forceDirection = Vector3.zero;


        // Handle jump (simple check for groundedness)
        if (jumpPressed && IsGrounded())
        {
            rb.AddForce(Vector3.up * stats.GetJumpForce(), ForceMode.VelocityChange);
            jumpPressed = false; // consume jump
        }
        
    }

    private bool IsGrounded()
    {
        // Basic raycast down from the center of the player
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    public void OnAttack()
    {
        RaycastHit hit;
        if(Physics.Raycast(Camera.transform.position, Camera.transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, shootlayer))
        {
            Debug.DrawRay(Camera.transform.position, Camera.transform.TransformDirection(Vector3.forward) * hit.distance, Color.yellow);
            if (hit.transform.GetComponent<TargetScript>() != null)
            {
                Debug.Log("Target Present");
                hit.transform.GetComponent<TargetScript>().TargetHit();
            }
            else if (hit.transform.GetComponent<MultiplierScript>() != null)
            {
                Debug.Log("Target Present");
                hit.transform.GetComponent<MultiplierScript>().TargetHit();
            }
        }
        else
        {
            Debug.DrawRay(Camera.transform.position, Camera.transform.TransformDirection(Vector3.forward) * 1000, Color.white);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            Respawn();
        }
    }
}

