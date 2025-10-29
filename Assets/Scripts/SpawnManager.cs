using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public EnemyDataBase enemyDataBase;

    private void Start()
    {
       for (int i = 0; i < enemyDataBase.enemies.Length; i++)
        {
            SpawnEnemy(enemyDataBase.enemies[i]);
        }
    }
    public void SpawnEnemy(EnemyData enemyData)
    {
        GameObject enemy = Instantiate(enemyData.enemyPrefab, enemyData.startingPosition, Quaternion.identity);
        Debug.Log("Spawned enemy: " + enemyData.enemyName + " at" + " " + enemyData.startingPosition);
    }
}
