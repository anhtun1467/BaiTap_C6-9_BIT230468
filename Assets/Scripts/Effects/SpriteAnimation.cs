using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 void AnimateFrame(){
  if(iframes>1.2f)heroSR.sprite=heroHurt;
  else if(onLadder)heroSR.sprite=heroClimb[climbInput==0?0:(int)(clock*10)%4];
  else if(skillTime>0)heroSR.sprite=heroSkill;
  else if(!grounded)heroSR.sprite=body.linearVelocity.y>.05f?heroAir:heroFall;
  else if(Mathf.Abs(body.linearVelocity.x)>.35f)heroSR.sprite=heroFrames[(int)(clock*(9+Mathf.Abs(body.linearVelocity.x)*.8f))%4];
  else heroSR.sprite=heroIdle[(int)(clock*2)%2];
  heroSR.flipX=facing<0;heroSR.enabled=iframes==0||(int)(clock*14)%2==0;
  foreach(var it in items)if(it.go.activeSelf){it.go.transform.position=it.origin+Vector2.up*Mathf.Sin(clock*3+it.origin.x)*.075f;it.sr.sprite=gems[(int)(clock*5)%2];}
  foreach(var e in enemies)if(e.body.gameObject.activeSelf)e.sr.sprite=slimes[(int)(clock*7)%2];

}
}


