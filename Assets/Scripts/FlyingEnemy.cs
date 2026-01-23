using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float patrolSpeed;
    [SerializeField] int damage;
    Animator anim;
    
    Vector3 actualTarget;
    int actualIndex;
    
    [SerializeField] LayerMask hittable;
    
    void Start()
    {
        actualTarget = waypoints[actualIndex].position;
        anim =  GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        LogicPatrol();
    }
    
    void LogicPatrol()
    {
        if (!Mathf.Approximately(transform.position.x, actualTarget.x))
        {
            transform.position = Vector3.MoveTowards(transform.position, actualTarget, patrolSpeed * Time.deltaTime);
        }
        else 
            actualTarget = GetNewTarget(); 
    }
    
    Vector3 GetNewTarget()
    {
        actualIndex = (actualIndex + 1) % waypoints.Length;
        transform.eulerAngles = waypoints[actualIndex].position.x > transform.position.x? Vector3.zero : new Vector3(0, 180, 0);
        
        return waypoints[actualIndex].position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
         if (other.CompareTag("PlayerHitbox"))
         {
             other.GetComponent<LifeSystem>().GetDamage(damage);
         }
    }
}
