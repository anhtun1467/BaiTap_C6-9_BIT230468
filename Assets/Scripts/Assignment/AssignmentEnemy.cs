using UnityEngine;

public sealed class AssignmentEnemy : MonoBehaviour
{
    [SerializeField, Min(0.1f)] float patrolSpeed = 1.65f;
    public float PatrolSpeed => patrolSpeed;
}
