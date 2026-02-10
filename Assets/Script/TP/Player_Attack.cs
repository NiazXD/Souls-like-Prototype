using UnityEngine;

public class Player_Attack : MonoBehaviour
{
    public float attackDuration = 0.8f;
    public Player_Movement playerScript;
    public Collider weaponHitbox;
    public HitBox_Sword swordHitbox;
    public PlayerStaminiaManager staminiaManager;
    public float staminiaCost = 10;

    public bool canAttack=true;

    public bool isAttacking;
    float attackTimer;

    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        weaponHitbox.enabled = false;
        swordHitbox = weaponHitbox.gameObject.GetComponent<HitBox_Sword>();
        staminiaManager=GetComponent<PlayerStaminiaManager>();
    }

    
    void Update()
    {
        if (!canAttack)
        {
            return;
        }

        if (isAttacking)
        {
            UpdateAttack();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Mouse0) && staminiaManager.currentStaminia>=5)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        Debug.Log("Attack");
        playerScript.canMove = false;
        isAttacking = true;
        attackTimer = attackDuration;
        swordHitbox.ResetHits();
        staminiaManager.StaminaiaCost(staminiaCost, 2f);
        animator.SetTrigger("Attack");
        animator.SetBool("IsAttacking", true);
    }

    void UpdateAttack()
    {
        attackTimer -= Time.deltaTime;
        if(attackTimer <= 0f)
        {
            EndAttack();
        }
    }

    void EndAttack()
    {
        playerScript.canMove = true;
        isAttacking = false;
        animator.SetBool("IsAttacking", false);
        weaponHitbox.enabled = false;
    }

    public void EnableHitbox()
    {
        weaponHitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        weaponHitbox.enabled = false;
    }
}
