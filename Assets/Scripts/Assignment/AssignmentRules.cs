using UnityEngine;

public sealed class AssignmentRules : ScriptableObject
{
    [SerializeField, Min(1)] int crystalPoints = 10;
    [SerializeField, Min(1)] int enemyPoints = 15;

    public int CrystalPoints => crystalPoints;
    public int EnemyPoints => enemyPoints;
}
