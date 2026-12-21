using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 class Enemy {public Rigidbody2D body;public Vector2 origin;public float phase;public SpriteRenderer sr;}
 void EnemyAt(Vector2 p){var sr=SpriteObj("Cave creature",slimes[0],p,5);var rb=sr.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;Trigger(sr.gameObject,new Vector2(.75f,.5f),"Enemy");enemies.Add(new Enemy{body=rb,origin=p,phase=enemies.Count*2f,sr=sr});}

}
