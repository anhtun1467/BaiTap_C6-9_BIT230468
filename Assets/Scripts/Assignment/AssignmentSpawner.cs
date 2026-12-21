using UnityEngine;

public sealed class AssignmentSpawner : MonoBehaviour
{
    [SerializeField] GameObject crystalPrefab;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject fastEnemyVariant;

    public GameObject SpawnCrystal(Vector2 position, Transform parent)
        => Instantiate(crystalPrefab, position, Quaternion.identity, parent);

    public GameObject SpawnEnemy(Vector2 position, Transform parent, bool fast)
    {
        GameObject prefab = fast ? fastEnemyVariant : enemyPrefab;
        return Instantiate(prefab, position, Quaternion.identity, parent);
    }
}
