using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float Speed = 5f;
    public int Damage = 20;
    
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(Lifespan());
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * (Speed * Time.deltaTime);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            other.GetComponent<LifeSystem>().GetDamage(Damage);
            StartDestroying();
        }
        else if (other.CompareTag("Collision"))
        {
            StartDestroying();
        }
    }

    void StartDestroying()
    {
        Speed = 0f;
        anim.Play("Hit");
    }

    void Die()
    {
        Destroy(gameObject);
    }

    IEnumerator Lifespan()
    {
        yield return new WaitForSeconds(5f);
        StartDestroying();
    }
}
