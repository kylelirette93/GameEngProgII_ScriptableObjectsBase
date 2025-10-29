using UnityEngine;

[CreateAssetMenu(fileName = "Enemies", menuName = "Enemy", order = 1)]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;
    public Vector3 startingPosition;
    public int startingHealth;
    public int startingAttackPower;
}
