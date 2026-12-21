using UnityEngine;

public partial class LumenGame
{
    void UpdateEnemyPatrols()
    {
        foreach (var enemy in enemies)
        {
            if (!enemy.body.gameObject.activeSelf) continue;
            Vector2 next = enemy.origin + Vector2.right * Mathf.Sin(clock * enemy.speed + enemy.phase) * .9f;
            enemy.sr.flipX = next.x < enemy.body.position.x;
            enemy.body.MovePosition(next);
        }
    }
}
