using UnityEngine;

public partial class LumenGame
{
    class Enemy
    {
        public Rigidbody2D body;
        public Vector2 origin;
        public float phase;
        public float speed;
        public SpriteRenderer sr;
    }

    void EnemyAt(Vector2 position)
    {
        // The first patrol on every stage demonstrates the faster prefab variant.
        var enemy = assignmentSpawner.SpawnEnemy(position, GroupFor("Cave creature"), enemies.Count % 3 == 0);
        enemies.Add(new Enemy
        {
            body = enemy.GetComponent<Rigidbody2D>(),
            origin = position,
            phase = enemies.Count * 2f,
            speed = enemy.GetComponent<AssignmentEnemy>().PatrolSpeed,
            sr = enemy.GetComponent<SpriteRenderer>()
        });
    }
}
