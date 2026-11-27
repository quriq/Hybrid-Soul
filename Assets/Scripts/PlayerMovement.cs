using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dodgeDuration = 0.3f;
    public float dodgeCooldown = 0.8f;

    private Rigidbody2D rb;
    private Vector2 direction;
    private bool isInvulnerable = false;
    private float lastDodgeTime = -10f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.freezeRotation = true;
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction = mousePos - transform.position;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time > lastDodgeTime + dodgeCooldown)
        {
            lastDodgeTime = Time.time;
            StartCoroutine(DodgeRoll());
        }
    }

    void FixedUpdate()
    {
        if (isInvulnerable) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector2 moveInput = new Vector2(horizontal, vertical).normalized;
        rb.linearVelocity = moveInput * moveSpeed;
    }

    IEnumerator DodgeRoll()
    {
        isInvulnerable = true;

        rb.linearVelocity = direction.normalized * dashSpeed;

        yield return new WaitForSeconds(dodgeDuration);

        isInvulnerable = false;
        rb.linearVelocity = Vector2.zero;
    }
}
