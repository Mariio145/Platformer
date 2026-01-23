using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float shootCooldown;
    [SerializeField] float projectileSpeed;
    [SerializeField] int projectileDamage;
    
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(AttackRoutine());
    }
    
    void SoundClue()
    {
        SoundManager.Instance.PlaySfx("Laser", gameObject);
    }

    void ShootProjectile()
    {
        GameObject projectileSpawned = Instantiate(projectilePrefab, firePoint.position, transform.rotation);
        Projectile projectileScript = projectileSpawned.GetComponent<Projectile>();
        projectileScript.Damage = projectileDamage;
        projectileScript.Speed =  projectileSpeed;
    }

    IEnumerator AttackRoutine()
    {
        while (true)
        {
            anim.SetTrigger("Attack");
            yield return new WaitForSeconds(shootCooldown);
        }
    }
}
