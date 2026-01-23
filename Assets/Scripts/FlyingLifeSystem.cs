using System.Collections;
using UnityEngine;

public class FlyingLifeSystem : LifeSystem
{
    float deathForce = 1;
    
    protected override void Start()
    {
        anim = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void GetDamage(int damage)
    {
        if (isDead) return;
        lifePoints -= damage;
        if (lifePoints <= 0)
        {
            Die();
            isDead = true;
        }
    }
    
    protected override void Die()
    {
        anim.Play("Die");
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        Destroy(GetComponent<FlyingEnemy>());
        rb.AddForce(new Vector2 (-0.5f, 1) * deathForce, ForceMode2D.Impulse);
        StartCoroutine(DestroyGameObject());
    }

    IEnumerator DestroyGameObject()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
