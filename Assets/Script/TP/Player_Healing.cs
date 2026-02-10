using UnityEngine;
using UnityEngine.UI;

public class Player_Healing : MonoBehaviour
{
    public Image hpFlaskIndicator;
    public int totalFlask = 3;
    public int currentFlask;
    public int currentHeals = 30;

    Animator animator;
    Player_Movement playerMovement;
    Player_Attack attack;
    PlayerHealthManager healthManager;

    public GameObject sword;
    public GameObject shield;
    public GameObject bottle;

    public float healDuration = 0.7f;

    void Start()
    {
        bottle.SetActive(false);
        currentFlask = totalFlask;
        playerMovement=GetComponent<Player_Movement>();
        attack=GetComponent<Player_Attack>();
        healthManager = GetComponent<PlayerHealthManager>();
        animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if(playerMovement.isRolling || attack.isAttacking ||currentFlask==0)
            {
                return;
            }
            Debug.Log("Healing");
            StartHealing();
        }
        hpFlaskIndicator.fillAmount = (float)currentFlask / (float)totalFlask;
    }

    void StartHealing()
    {
        playerMovement.canMove = false;
        attack.canAttack = false;
        animator.SetTrigger("Heal");
        Debug.Log(currentFlask);
        currentFlask -= 1;
        sword.SetActive(false);
        shield.SetActive(false);
        bottle.SetActive(true);
        Invoke(nameof(ResetHeals), healDuration);
    }

    void ResetHeals()
    {
        healthManager.HealthRegen(currentHeals);
        playerMovement.canMove = true;
        attack.canAttack = true;
        bottle.SetActive(false);
        sword.SetActive(true);
        shield.SetActive(true);
    }
}
