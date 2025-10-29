using UnityEngine;

[CreateAssetMenu(fileName = "Enemies", menuName = "EnemyDataBase", order = 1)]
public class EnemyDataBase : ScriptableObject
{
    public EnemyData[] enemies;
}
