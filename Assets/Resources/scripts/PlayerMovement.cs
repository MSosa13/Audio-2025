using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] int moveSpeed;
    [SerializeField] int running;
    [SerializeField] float jumpForce;
    Rigidbody rb;
    Animator anim;
    [SerializeField] AudioSource audioSource;
    float speed;
    float playerSpeed;
    bool isRunning = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetButton(("Run"))) isRunning = true; else isRunning = false;

        if (isRunning) playerSpeed = running; else playerSpeed = moveSpeed;

    }
    private void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
     
        Vector3 moveDir = transform.forward * vertical + transform.right * horizontal;
        moveDir.Normalize();
       
        rb.linearVelocity = new Vector3(moveDir.x * playerSpeed, rb.linearVelocity.y, moveDir.z * playerSpeed);

        speed = rb.linearVelocity.magnitude;
        anim.SetFloat("Speed", speed);

    }

    void Footsteps()
    {
        audioSource.Play();
    }

}
