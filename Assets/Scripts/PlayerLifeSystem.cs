using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLifeSystem : LifeSystem
{
    bool canBeHit = true;
    [SerializeField] Image imagenBarra;
    
    
    protected override void Start()
    {
        anim = GetComponent<Animator>();
    }
    public override void GetDamage(int damage)
    {
        if (isDead || !canBeHit) return;
        lifePoints -= damage;
        imagenBarra.fillAmount = lifePoints <= 0 ? 0 : (float)lifePoints / 100;
        if (lifePoints <= 0)
        {
            Debug.Log("Muerto");
            Die();
            isDead = true;
        }
        else
        {
            Debug.Log("Golpea");
            canBeHit = false;
            anim.SetTrigger("Hit");
            StartCoroutine(HitCooldown());
        }
    }

    protected override void Die()
    {
        anim.SetTrigger("Death");
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    IEnumerator HitCooldown()
    {
        yield return new WaitForSeconds(1);

        canBeHit = true;
    }
}
