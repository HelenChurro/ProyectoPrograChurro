using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entroo a la trampa" + other.name);

        IDanable enemy = other.GetComponentInParent<IDanable>();

        if (enemy != null)
        {
            Debug.Log("Sitocotrampa");

            enemy.TakeDamage(damage);
        }
        else
        {
            Debug.Log("nohayEnemiguito");
        }
    }
}
