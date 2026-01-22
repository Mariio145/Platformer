using UnityEngine;

public class LifeSystem : MonoBehaviour
{
    [SerializeField] int lifePoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GetDamage(int damage)
    {
        lifePoints -= damage;
        if (lifePoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
