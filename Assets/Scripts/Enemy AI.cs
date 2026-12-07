using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;

    [Header("Attack Settings")]
    public int damage = 5;           // Урон врага
    public float attackCooldown = 1f; // Пауза между ударами врага

    private float lastAttackTime = -10f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 1. Если игрок далеко — идем к нему
        if (distance > attackRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; // Чтобы враг не пытался лететь вверх/вниз

            transform.position = Vector3.MoveTowards(
                transform.position,
                transform.position + direction,
                moveSpeed * Time.deltaTime
            );

            // Поворот в сторону игрока
            transform.rotation = Quaternion.LookRotation(direction);
        }
        // 2. Если игрок близко — атакуем
        else
        {
            // Проверяем кулдаун атаки
            if (Time.time > lastAttackTime + attackCooldown)
            {
                // Пытаемся найти здоровье на игроке
                Health playerHealth = player.GetComponent<Health>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log("<color=red>Враг ударил игрока на " + damage + " урона!");
                }

                // Запоминаем время последнего удара
                lastAttackTime = Time.time;
            }
        }
    }
}