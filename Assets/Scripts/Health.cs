using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [Header("Settings")]
    public int maxHealth;
    private int currentHealth;

    public event Action OnDeath;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Debug.Log("Объект умер!");
            OnDeath?.Invoke();  
        }
    }
}