using UnityEngine;
public partial class LumenGame {
 void UpdateEnemyPatrols(){
  foreach(var e in enemies)if(e.body.gameObject.activeSelf){var next=e.origin+Vector2.right*Mathf.Sin(clock*1.65f+e.phase)*.9f;e.sr.flipX=next.x<e.body.position.x;e.body.MovePosition(next);}

 }
}
