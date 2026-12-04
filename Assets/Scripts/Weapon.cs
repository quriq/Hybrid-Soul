using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Settings")]
    public int damage = 10;
    // public float attackSpeed = 3f;
    public float activeTime = 0.3f;
    public float windupTime = 0.5f;
    public float attackCooldown = 0.5f;

    private float lastAttackTime = -10f;
    bool isAttacking = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time > lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            StartCoroutine(AttackRoll());
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAttacking)
        {
            Health enemyHealth = collision.collider.GetComponent<Health>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                isAttacking = false;
            }
        }
    }

    IEnumerator AttackRoll()
    {
        yield return new WaitForSeconds(windupTime);
        isAttacking = true;
        yield return new WaitForSeconds(activeTime);
        isAttacking = false;
    }


}
