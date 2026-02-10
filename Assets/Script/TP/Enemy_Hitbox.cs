using System.Collections.Generic;
using UnityEngine;

public class Enemy_Hitbox : MonoBehaviour
{
    float enemyDamage = 25f;
    HashSet<PlayerHealthManager> hitPlayers = new HashSet<PlayerHealthManager>();

    public void ResetHits()
    {
        hitPlayers.Clear();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerHealth = other.gameObject.GetComponent<PlayerHealthManager>();
            if(playerHealth != null )
            {

                if (hitPlayers.Contains(playerHealth))
                    return;
                hitPlayers.Add(playerHealth);
                playerHealth.PlayerDamage(enemyDamage);
            }
                
        }
    }
}
