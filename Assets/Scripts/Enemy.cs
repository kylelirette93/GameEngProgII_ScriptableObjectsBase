using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string name;
    public int health;
    public int attackPower;
    public void Initialize(EnemyData enemyData)
    {
        name = enemyData.name;
        health = enemyData.startingHealth;
        attackPower = enemyData.startingAttackPower;
    }
}
