using System;
using System.Collections;
using UnityEngine;

public class PatrolEnemy : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float patrolSpeed;
    [SerializeField] int damage;
    Animator anim;
    
    Vector3 actualTarget;
    int actualIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        actualTarget = waypoints[actualIndex].position;
        StartCoroutine(Patrol());
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    void GetNewTarget()
    {
        actualIndex = (actualIndex + 1) % waypoints.Length;
        actualTarget = waypoints[actualIndex].position;
        
        transform.eulerAngles = actualTarget.x > transform.position.x? Vector3.zero : new Vector3(0, 180, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerDetection"))
        {
           
        }
        else if (other.CompareTag("PlayerHitbox"))
        {
            other.GetComponent<LifeSystem>().GetDamage(damage);
        }
    }

    IEnumerator Patrol()
    {
        while (true)
        {
            Vector3 targetHorizontal = new Vector3(actualTarget.x, transform.position.y, actualTarget.z);
            while (!Mathf.Approximately(transform.position.x, actualTarget.x))
            {
                transform.position = Vector3.MoveTowards(transform.position,
                    targetHorizontal, patrolSpeed * Time.deltaTime);
                yield return null;
            }

            GetNewTarget();
        }
    }
}
