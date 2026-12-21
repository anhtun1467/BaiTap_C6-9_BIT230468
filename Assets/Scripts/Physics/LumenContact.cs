using UnityEngine;
public class LumenContact : MonoBehaviour {
 public LumenGame game;
 void OnTriggerEnter2D(Collider2D other){if(game)game.Contact(other);}
 void OnTriggerStay2D(Collider2D other){if(game)game.Contact(other);}
}
