using System.Collections;
using UnityEngine;

public class LifeSystem : MonoBehaviour
{
    [SerializeField] GameObject DieEffectPrefab;
    [SerializeField] GameObject HitEffectPrefab;
    [SerializeField] protected int lifePoints;

    protected bool isDead;
    protected Animator anim, animDieEffect, animHitEffect;

    protected virtual void Start()
    {
        anim = GetComponent<Animator>();
        animHitEffect =  HitEffectPrefab.GetComponent<Animator>();
        animDieEffect = DieEffectPrefab.GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void GetDamage(int damage)
    {
        if (isDead) return;
        lifePoints -= damage;
        if (lifePoints <= 0)
        {
            Die();
            isDead = true;
        }
        else
        {
            animHitEffect.Play("HitAnim");
        }
    }

    protected virtual void Die()
    {
        anim.Play("Die");
        DieEffectPrefab.SetActive(true);
        StartCoroutine(WaitAnimation());
    }

    IEnumerator WaitAnimation()
    {
        animDieEffect.Play("EnemyDie");
        
        yield return new WaitForEndOfFrame();
        
        while (animDieEffect.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null; 
        }
        
        yield return new WaitForEndOfFrame();

        Destroy(gameObject);
    }
}
