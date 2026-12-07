using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;

    [Header("Attack Settings")]
    public int damage = 5;         
    public float attackCooldown = 1f; 

    private float lastAttackTime = -10f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;

            transform.position = Vector3.MoveTowards(
                transform.position,
                transform.position + direction,
                moveSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            if (Time.time > lastAttackTime + attackCooldown)
            {
                Health playerHealth = player.GetComponent<Health>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log("<color=red>Враг ударил игрока на " + damage + " урона!");
                }

                lastAttackTime = Time.time;
            }
        }
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
        player = playerObject.transform;
        }
    }
}