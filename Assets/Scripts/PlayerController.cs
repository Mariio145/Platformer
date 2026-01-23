using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    public bool[] Resources;
    
    Vector2 rawMove;
    Rigidbody2D rb;
    Animator anim;
    [SerializeField] GameObject SoundListener;
    [SerializeField] float velocity;
    float initialVelocity;
    [SerializeField] float jumpForce;
    [SerializeField] Transform FeetPosition1, FeetPosition2;
    public float distanceGround = 0.225f;
    public float distanceWalls = 0.13f;
    [SerializeField] float dashForce;
    [SerializeField] LayerMask groundLayer;
    float wallJumpTimer;
    float dashTimer;
    bool isAttacking;
    float dashCooldown;
    
    [Header("Combat")]
    [SerializeField] int damagePerHit = 10;
    [SerializeField] Transform attackHitbox;
    [SerializeField] LayerMask hittable;
    
    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference jump;
    [SerializeField] InputActionReference attack;
    [SerializeField] InputActionReference exit;
    [SerializeField] InputActionReference dash;
    public InputActionReference interact;



    void OnEnable()
    {
        move.action.Enable();
        jump.action.Enable();
        attack.action.Enable();
        exit.action.Enable();
        dash.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        jump.action.started += Jump;
        attack.action.started += LaunchAttack;
        dash.action.started += Dash;
        exit.action.started += ExitGame;
    }

    public void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        jump.action.started -= Jump;
        attack.action.started -= LaunchAttack;
        dash.action.started -= Dash;
        exit.action.started -= ExitGame;
        
        move.action.Disable();
        jump.action.Disable();
        attack.action.Disable();
        exit.action.Disable();
        dash.action.Disable();
    }
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        anim =  GetComponent<Animator>();

        initialVelocity = velocity;
        Resources = new bool[3];
        
        SoundManager.Instance.PlayMusic("Juego");
    }

    // Update is called once per frame
    void Update()
    {
        SoundListener.transform.position = transform.position;
        if (wallJumpTimer > 0)
        {
            wallJumpTimer -= Time.deltaTime;
        }
        else if (dashTimer > 0)
        {
            dashTimer -= Time.deltaTime;
        }
        else
        {
            rb.linearVelocity = new Vector2(rawMove.x * velocity, rb.linearVelocity.y);
        }

        if (dashCooldown > 0) dashCooldown -= Time.deltaTime;
    }

    void PlayStepsSound()
    {
        SoundManager.Instance.PlaySfx("FootStep");
    }

    public void LetInteract()
    {
        interact.action.Enable();
    }

    public void CancelInteract()
    {
        interact.action.Enable();
    }

    void ExitGame(InputAction.CallbackContext obj)
    {
        SceneManager.LoadScene("MainMenu");
    }

    void LaunchAttack(InputAction.CallbackContext obj)
    {
        if (!isAttacking)
        {
            anim.SetTrigger("StartAttack");
            velocity /= 2.5f;
        }


        isAttacking = true;
        anim.SetBool("Attack", true);
    }

    void PlaySwordSound()
    {
        SoundManager.Instance.PlaySfx("Slash");
    }

    void PlayShootSound()
    {
        SoundManager.Instance.PlaySfx("WeaponShoot");
    }

    void EndAttack()
    {
        anim.SetBool("Attack", false);
    }

    void StoppedAttacking()
    {
        velocity = initialVelocity;
        isAttacking = false;
    }

    void Attack()
    {
        foreach (var enemy in Physics2D.OverlapCircleAll(attackHitbox.position, 0.3f, hittable))
        {
            if (enemy.gameObject == gameObject || !enemy.TryGetComponent(out LifeSystem enemyLife)) continue;
            enemyLife.GetDamage(damagePerHit);
        }
    }
    
    void Jump(InputAction.CallbackContext obj)
    {
        if (isOnGround())
        {
            SoundManager.Instance.PlaySfx("Jump");
            rb.linearVelocity = new Vector2 (rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetBool("Jump", true);
            StartCoroutine(CheckGround());
        }
        else if (Physics2D.Raycast(transform.position, Vector2.right, distanceWalls, groundLayer))
        {
            SoundManager.Instance.PlaySfx("Jump");
            wallJumpTimer = 0.1f;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(-0.4f, 1f) * jumpForce, ForceMode2D.Impulse);
        }
        else if (Physics2D.Raycast(transform.position, Vector2.left, distanceWalls, groundLayer))
        {
            SoundManager.Instance.PlaySfx("Jump");
            wallJumpTimer = 0.1f;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(0.4f, 1f) * jumpForce, ForceMode2D.Impulse);
        }
    }

    void Dash(InputAction.CallbackContext obj)
    {
        if (dashTimer > 0 || dashCooldown > 0) return;
        rb.linearVelocity = Vector2.zero;
        dashTimer =  0.2f;
        dashCooldown = 1.5f;
        SoundManager.Instance.PlaySfx("Dash");
        if (transform.rotation.eulerAngles.y == 0)
        {
            rb.AddForce(new Vector2 (1, 0.2f) * dashForce, ForceMode2D.Impulse);
        }
        else
        {
            rb.AddForce(new Vector2 (-1, 0.2f) * dashForce, ForceMode2D.Impulse);
        }
    }
    
    bool isOnGround()
    {
        return Physics2D.Raycast(FeetPosition1.position, Vector2.down, distanceGround, groundLayer) || Physics2D.Raycast(FeetPosition2.position, Vector2.down, distanceGround, groundLayer);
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
        while (Physics2D.Raycast(transform.position, Vector2.right, 0.5f, groundLayer))
        {
            yield return null;
        }
        anim.SetBool("Jump", false);
    }
}
