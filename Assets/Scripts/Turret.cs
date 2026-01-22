using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float shootCooldown;
    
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
        Instantiate(projectilePrefab, firePoint.position, transform.rotation);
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
