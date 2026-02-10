using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthManager : MonoBehaviour
{
    public Image healthBar;
    public float health;
    public float baseHealth = 100;
    public

    bool regen;
    void Start()
    {
        health = baseHealth;
    }

    void Update()
    {
        healthBar.fillAmount = health / baseHealth;
    }

   

    public void PlayerDamage(float damage)
    {
        Debug.Log(health);
        health -= damage;
    }

    public void HealthRegen(int heal)
    {
        health += heal;
        health = Mathf.Clamp(health, 0, baseHealth);
    }
}
