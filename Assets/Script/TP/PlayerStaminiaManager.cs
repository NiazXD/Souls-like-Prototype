using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStaminiaManager : MonoBehaviour
{
    public Image staminiaBar;
    public float baseStaminia = 50;
    public float currentStaminia = 50;
    public float staminiaRegen = 10;
    public float staminiaRegenDelay = 1.5f;
    public bool regen;

    void Update()
    {
        if (regen)
        {
            currentStaminia += staminiaRegen*Time.deltaTime;
            if (currentStaminia >= baseStaminia)
            {
                currentStaminia=baseStaminia;
                regen = false;
            }
            
        }

        staminiaBar.fillAmount = currentStaminia / baseStaminia;
    }


    public void StaminaiaCost(float cost, float delay)
    {
        currentStaminia -= cost;
        currentStaminia = Mathf.Clamp(currentStaminia, 0f, baseStaminia);
        regen = false;
        staminiaRegenDelay = delay;
        CancelInvoke(nameof(StaminiaRegen));
        Invoke(nameof(StaminiaRegen), staminiaRegenDelay);
    }

    void StaminiaRegen()
    {
        if(currentStaminia<baseStaminia)
        {
            regen = true;
        }
    }
}
