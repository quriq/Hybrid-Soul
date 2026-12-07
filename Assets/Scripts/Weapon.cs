using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    [Header("Settings")]
    public int damage = 10;
    public float windupTime = 0.3f;
    public float attackCooldown = 0.5f;

    [Header("Attack Range")]
    public float attackRange = 1.5f;
    public Transform attackPoint;
    public LayerMask enemyLayers;

    private float lastAttackTime = -10f;
    private bool canAttack = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && canAttack)
        {
            canAttack = false;
            lastAttackTime = Time.time;
            StartCoroutine(AttackSequence());
        }

        if (!canAttack && Time.time >= lastAttackTime + attackCooldown)
        {
            canAttack = true;
        }
    }

    IEnumerator AttackSequence()
    {
        yield return new WaitForSeconds(windupTime);
        DealDamage();
    }

    void DealDamage()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider enemy in hitEnemies)
        {
            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                Debug.Log("⚔️ Попадание по: " + enemy.gameObject.name + " | Урон: " + damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}