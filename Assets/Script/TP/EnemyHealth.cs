using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth;
    public float health;
    public float deathTime;
    float deathTimer;
    public bool dying;
    Collider coll;
    Animator animator;
    EnemyAI enemyAi;

    void Start()
    {
        health = maxHealth;
        animator = GetComponent<Animator>();
        coll= GetComponent<Collider>();
        enemyAi = GetComponent<EnemyAI>();
    }

    void Update()
    {
        if (!dying)
            return;

        if (Time.time >= deathTime + deathTimer)
        {
            Destroy(gameObject);
        }
    }

    public float HealthPercent
    {
        get { return health / maxHealth; }
    }

    public void DoDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            dying = true;
            enemyAi.BroIsDead();
            coll.enabled = false;
            animator.enabled = false;
            animator.enabled = true;
            animator.Play("Dead", 0, 0f);
            deathTimer = Time.time;
        }
    }
}
