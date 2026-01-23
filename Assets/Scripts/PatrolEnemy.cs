using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class PatrolEnemy : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float patrolSpeed;
    [SerializeField] int damage;
    Animator anim;
    
    Vector3 actualTarget;
    int actualIndex;

    [SerializeField] Transform attackHitbox;
    [SerializeField] LayerMask hittable;
    
    public enum State
    {
        Patrol,
        Attack
    }
    
    public State actualState = State.Patrol;
    
    void Start()
    {
        actualTarget = waypoints[actualIndex].position;
        anim =  GetComponent<Animator>();
        StartCoroutine(SoundSteps());
    }

    // Update is called once per frame
    void Update()
    {
        switch (actualState)
        {
            case State.Patrol:
                LogicPatrol();
                break;

            case State.Attack:
                AttackLogic();
                break;
        }
    }

    void SwitchState(State newState)
    {
        actualState = newState;
    }
    
    void LogicPatrol()
    {
        if (!Mathf.Approximately(transform.position.x, actualTarget.x))
        {
            Vector3 targetHorizontal = new Vector3(actualTarget.x, transform.position.y, actualTarget.z);
            transform.position = Vector3.MoveTowards(transform.position, targetHorizontal, patrolSpeed * Time.deltaTime);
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

    void AttackLogic()
    {
        actualTarget = player.position;
        if (anim.GetBool("Attack1") || anim.GetBool("Attack2")) return;
        transform.eulerAngles = actualTarget.x > transform.position.x? Vector3.zero : new Vector3(0, 180, 0);
        Vector3 targetHorizontal = new Vector3(actualTarget.x, transform.position.y, transform.position.z);
        
        if (Vector3.Distance(transform.position, targetHorizontal) < 0.1f)
        {
            anim.SetBool(Random.Range(0, 2) == 0 ? "Attack1" : "Attack2", true);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetHorizontal, patrolSpeed * Time.deltaTime);
        }
    }
    
    void Attack()
    {
        Collider2D[] colliders;
        if (anim.GetBool("Attack1"))
            colliders = Physics2D.OverlapCircleAll(attackHitbox.position, 0.2f, hittable);
        else
            colliders = Physics2D.OverlapBoxAll(attackHitbox.position, new Vector2(0.12f, 0.56f), 0,hittable);
        foreach (var enemy in colliders) // Attack1
        {
            if (enemy.gameObject == gameObject && !enemy.CompareTag("PlayerHitbox")) continue;
            enemy.GetComponent<LifeSystem>().GetDamage(20);
        }
    }

    void SetAnimBoolsToFalse()
    {
        anim.SetBool("Attack1", false);
        anim.SetBool("Attack2", false);
    }

    Transform player;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerDetection"))
        {
            patrolSpeed += 1f; 
            player = other.transform;
            actualTarget = player.position;
            SwitchState(State.Attack);
        }
        else if (other.CompareTag("PlayerHitbox"))
        {
            other.GetComponent<LifeSystem>().GetDamage(damage);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlayerDetection"))
        { 
            actualTarget = GetNewTarget();
            patrolSpeed -= 1f; 
            SwitchState(State.Patrol);
        }
    }

    IEnumerator SoundSteps()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if (anim.GetBool("Attack1") || anim.GetBool("Attack2")) continue;
            SoundManager.Instance.PlaySfx("EnemySteps", gameObject);
        }
    }
}
