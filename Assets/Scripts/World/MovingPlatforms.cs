using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 class Mover {public Rigidbody2D body;public Vector2 origin;public float phase;public Vector2 last;}
 void Moving(Vector2 origin){var sr=SpriteObj("Moving platform",ground[6],origin,3);var go=sr.gameObject;go.layer=GroundLayer;sr.transform.localScale=new Vector3(2,.35f,1);var c=go.AddComponent<BoxCollider2D>();c.size=Vector2.one;var rb=go.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Kinematic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;movers.Add(new Mover{body=rb,origin=origin,phase=movers.Count*1.7f,last=origin});}

 void UpdateMovingPlatforms(RaycastHit2D cast){
  foreach(var m in movers){Vector2 next=m.origin+new Vector2(Mathf.Sin(clock*1.45f+m.phase)*1.1f,Mathf.Sin(clock*.8f+m.phase)*.28f);Vector2 delta=next-m.last;if(grounded&&cast.rigidbody==m.body)body.position+=delta;m.body.MovePosition(next);m.last=next;}
 }
}

