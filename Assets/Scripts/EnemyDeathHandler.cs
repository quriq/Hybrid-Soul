using UnityEngine;
using System.Collections;

public class EnemyDeathHandler : MonoBehaviour
{
    void Start()
    {
        Health health = GetComponent<Health>();
        health.OnDeath += HandleDeath;
    }

    void HandleDeath()
    {
        Debug.Log("Получен сигнал о смерти!");
        GetComponent<Collider>().enabled = false;
        GetComponent<Rigidbody>().isKinematic = true;
        StartCoroutine(Death());
    }

    void OnDestroy()
    {
        Health health = GetComponent<Health>();
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
        }
    }

    IEnumerator Death()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }


    void Update()
    {
        
    }
}
