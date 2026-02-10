using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 6f;
    public float attackRange = 1.8f;
    public float moveSpeed = 2.5f;
    public float turnSpeed = 8f;

    Animator animator;

    public float attackCooldown = 1.2f;
    float lastAttackTime;

    public float postAttackRecovery = 0.2f;
    float recoverUntil;

    public Collider weaponHitbox;
    public Enemy_Hitbox hit;

    enum State
    {
        Idle, Chase, Attack, Dead
    }

    State currentState;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentState = State.Idle;
        hit=weaponHitbox.gameObject.gameObject.GetComponent<Enemy_Hitbox>();
    }

    void Update()
    {
        if (currentState == State.Dead)
            return;

        switch (currentState)
        {
            case State.Idle:
                CheckPlayer();
                break;

            case State.Chase:
                ChasePlayer();
                break;

            case State.Attack:
                break;
        }

    }

    public void BroIsDead()
    {
        currentState = State.Dead;
    }

    void CheckPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < chaseRange)
        {
            currentState = State.Chase;
            animator.SetBool("IsMoving", true);
        }
    }

    void ChasePlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        

        if (dist <= attackRange)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                StartAttack();
                return;
            }
        }
        if (Time.time < recoverUntil)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        animator.SetBool("IsMoving", true);

        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        dir.Normalize();

        Quaternion rot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);

        transform.position += dir * moveSpeed * Time.deltaTime;

    }

    void StartAttack()
    {
        Debug.Log("Enemy Attacks");
        if (Time.time < lastAttackTime + attackCooldown)
        {
            currentState = State.Chase;
            animator.SetBool("IsMoving", true);
            return;
        }

        Vector3 dir = player.position - transform.position;
        dir.y = 0;

        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }

        lastAttackTime = Time.time;
        recoverUntil = Time.time + postAttackRecovery;

        hit.ResetHits();
        currentState = State.Attack;
        animator.SetTrigger("Attack");
        animator.SetBool("IsMoving", false);
    }


    

    public void EnableHitbox()
    {
        weaponHitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        weaponHitbox.enabled = false;
    }

    public void EndAttack()
    {
        currentState = State.Chase;
    }



}
