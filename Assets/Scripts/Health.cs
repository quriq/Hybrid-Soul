using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Settings")]
    public int maxHealth;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Debug.Log("Объект умер!");
        }
    }
}
