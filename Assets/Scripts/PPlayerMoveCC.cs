using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMoveCC : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private float yVelocity;

    private Animator animator; // <-- NEW

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>(); // <-- NEW
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Déplacement horizontal
        Vector3 move = new Vector3(h, 0f, v);
        move = transform.TransformDirection(move);

        // Gravité
        if (controller.isGrounded && yVelocity < 0f)
            yVelocity = -2f;

        yVelocity += gravity * Time.deltaTime;
        move.y = yVelocity;

        controller.Move(move * speed * Time.deltaTime);

        // --- Animation Idle/Walk ---
        if (animator != null)
        {
            float moveAmount = new Vector2(h, v).magnitude; // 0..1
            animator.SetFloat("Speed", moveAmount);
        }
    }
}
