using System.Collections.Generic;
using UnityEngine;

public class HitBox_Sword : MonoBehaviour
{
    public float damage;
    HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    public void ResetHits()
    {
        hitEnemies.Clear();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.gameObject.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                if (hitEnemies.Contains(enemy))
                    return;
                hitEnemies.Add(enemy);
                enemy.DoDamage(damage);
            }
        }
    }
}
