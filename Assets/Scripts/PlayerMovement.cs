using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dodgeDuration = 0.3f;
    public float dodgeCooldown = 0.8f;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 lookDirection;
    private bool isInvulnerable = false;
    private float lastDodgeTime = -10f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        moveDirection = new Vector3(horizontal, 0, vertical).normalized;

        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPos = ray.GetPoint(distance);
            lookDirection = mouseWorldPos - transform.position;
            lookDirection.y = 0;

            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && Time.time > lastDodgeTime + dodgeCooldown)
        {
            lastDodgeTime = Time.time;
            StartCoroutine(DodgeRoll());
        }
    }

    void FixedUpdate()
    {
        if (isInvulnerable) return;

        rb.linearVelocity = moveDirection * moveSpeed;
    }

    IEnumerator DodgeRoll()
    {
        isInvulnerable = true;

        rb.linearVelocity = lookDirection.normalized * dashSpeed;

        yield return new WaitForSeconds(dodgeDuration);

        isInvulnerable = false;
        rb.linearVelocity = Vector3.zero;
    }
}