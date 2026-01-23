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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(AttackRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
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
            //anim.SetTrigger("Attack");
            yield return new WaitForSeconds(shootCooldown);
        }
    }
}
