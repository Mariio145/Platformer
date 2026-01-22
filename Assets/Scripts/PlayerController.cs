using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 rawMove;
    Rigidbody2D rb;
    Animator anim;
    [SerializeField] float velocity;
    [SerializeField] float jumpForce;
    
    [Header("Combat")]
    [SerializeField] int damagePerHit = 10;
    [SerializeField] Transform attackHitbox;
    [SerializeField] LayerMask hittable;
    
    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference jump;
    [SerializeField] InputActionReference attack;
    [SerializeField] InputActionReference exit;
    

    void OnEnable()
    {
        move.action.Enable();
        jump.action.Enable();
        attack.action.Enable();
        exit.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        jump.action.started += Jump;
        attack.action.started += LaunchAttack;
        exit.action.started += ExitGame;
    }
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        anim =  GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(rawMove.x * velocity, rb.linearVelocity.y) ;
    }

    void ExitGame(InputAction.CallbackContext obj)
    {
        //throw new System.NotImplementedException();
    }

    void LaunchAttack(InputAction.CallbackContext obj)
    {
        anim.SetTrigger("Attack");
    }

    void Attack()
    {
        foreach (var enemy in Physics2D.OverlapCircleAll(attackHitbox.position, 0.2f, hittable))
        {
            if (enemy.gameObject == gameObject) continue;
            enemy.GetComponent<LifeSystem>().GetDamage(20);
        }
    }

    void Jump(InputAction.CallbackContext obj)
    {
        if (!Physics2D.Raycast(transform.position, Vector2.down, 0.5f)) return;
        rb.AddForce(Vector2.up * jumpForce,  ForceMode2D.Impulse);
        anim.SetBool("Jump", true);
        StartCoroutine(CheckGround());
    }

    void OnMove(InputAction.CallbackContext obj)
    {
        rawMove = obj.ReadValue<Vector2>();

        if (rawMove.x != 0)
        {
            anim.SetBool("Run", true);
            transform.eulerAngles = rawMove.x > 0 ? Vector3.zero : new Vector3(0, 180, 0);
        }
        else
            anim.SetBool("Run", false);
    }
    
    IEnumerator CheckGround()
    {
        yield return new WaitForSeconds(0.5f);
        while (Physics2D.Raycast(transform.position, Vector2.down, 0.5f))
        {
            yield return null;
        }
        anim.SetBool("Jump", false);
    }
}
