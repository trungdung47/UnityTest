using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;
    public float jumpHeight = 1.5f;
    public float gravity = -19.62f;

    [Header("Tham chiếu")]
    public Transform cameraTransform;
    public Animator animator; // Kéo component Animator của Char9 vào đây (hoặc tự tìm)

    [Header("UI & Hồi sinh khi chết")]
    public GameObject deathUI;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Vector3 checkpointPosition;
    private bool isDead = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        checkpointPosition = transform.position;
        
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (deathUI != null)
        {
            deathUI.SetActive(false);
        }
    }

    void Update()
    {
        if (isDead) return;

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;
        
        bool isMoving = inputDir.magnitude >= 0.1f;
        if (animator != null)
        {
            animator.SetBool("isRunning", isMoving);
            animator.SetBool("isGrounded", isGrounded);
        }

        if (isMoving)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg;
            if (cameraTransform != null)
            {
                targetAngle += cameraTransform.eulerAngles.y;
            }

            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
        }
        
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    public void PlayInteractAnimation()
    {
        if (animator != null && !isDead)
        {
            animator.SetTrigger("Interact");
        }
    }

    public void SetCheckpoint(Vector3 newPos)
    {
        checkpointPosition = newPos;
    }
    
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        velocity = Vector3.zero;

        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetBool("isDead", true);
        }

        if (deathUI != null)
        {
            deathUI.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void Respawn()
    {
        if (deathUI != null)
        {
            deathUI.SetActive(false);
        }

        controller.enabled = false;
        transform.position = checkpointPosition;
        velocity = Vector3.zero;
        controller.enabled = true;

        isDead = false;

        if (animator != null)
        {
            animator.SetBool("isDead", false);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Ground") || hit.gameObject.CompareTag("Trap"))
        {
            Die();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground") || other.CompareTag("Trap"))
        {
            Die();
        }
    }
}