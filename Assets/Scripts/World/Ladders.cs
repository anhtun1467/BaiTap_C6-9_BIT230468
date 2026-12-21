using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 readonly List<BoxCollider2D> terrainColliders=new List<BoxCollider2D>();
 readonly List<Collider2D> ladderPassThrough=new List<Collider2D>();
 int activeLadder=-1;
 bool touchDown;
 float LadderFootOffset=>(capsule.size.y*.5f-capsule.offset.y)*hero.transform.lossyScale.y;
 void Ladder(float x,float y,float h){
  // Chiều cao thang lấy theo mặt trên của bục.
  float target=y+h;
  float nominal=y+h;float closest=float.MaxValue;foreach(var r in CurrentMap.Ledges)if(x>=r.xMin+.1f&&x<=r.xMax-.1f){float d=Mathf.Abs(r.yMax-nominal);if(d<closest){closest=d;target=r.yMax;}}
  h=target-y;ladders.Add(new Rect(x-.44f,y,.88f,h));
  for(int i=0;i<2;i++){var sr=SpriteObj("Ladder rail",ground[7],new Vector2(x+(i==0?-.28f:.28f),y+h/2),3);sr.transform.localScale=new Vector3(.09f,h,1);}
  for(float j=.18f;j<h;j+=.32f){var sr=SpriteObj("Ladder rung",ground[7],new Vector2(x,y+j),3);sr.transform.localScale=new Vector3(.56f,.09f,1);}
 }
 void RestoreLadderCollision(){
  if(capsule)foreach(var c in ladderPassThrough)if(c)Physics2D.IgnoreCollision(capsule,c,false);
  ladderPassThrough.Clear();activeLadder=-1;onLadder=false;
 }
 void ResetLadderState(){RestoreLadderCollision();terrainColliders.Clear();touchDown=touchUp=false;}
 void GripLadder(int index){
  activeLadder=index;onLadder=true;var r=ladders[index];
  // Chỉ tạm bỏ va chạm với bục nằm trên đường leo; nền vẫn có va chạm.
  foreach(var c in terrainColliders){if(!c)continue;Vector2 pos=c.transform.position;Vector2 half=c.size*.5f;
   if(pos.y-half.y>r.yMin+.05f&&pos.y+half.y<=r.yMax+.12f&&r.center.x>=pos.x-half.x&&r.center.x<=pos.x+half.x){
    Physics2D.IgnoreCollision(capsule,c,true);ladderPassThrough.Add(c);
   }
  }
 }
 bool MoveOnLadder(int direction){
  float foot=LadderFootOffset;
  if(activeLadder<0&&direction!=0){
   for(int i=0;i<ladders.Count;i++){var r=ladders[i];float bottom=body.position.y-foot;
    
    if(Mathf.Abs(body.position.x-r.center.x)<=.62f&&bottom>=r.yMin-.18f&&bottom<=r.yMax+.18f){GripLadder(i);break;}
   }
  }
  if(activeLadder<0)return false;
  var l=ladders[activeLadder];float bottomY=l.yMin+foot+.015f,topY=l.yMax+foot+.025f;
  body.gravityScale=0;body.position=new Vector2(l.center.x,Mathf.Clamp(body.position.y,bottomY,topY));body.linearVelocity=Vector2.zero;
  if(direction>0&&body.position.y>=topY-.07f){body.position=new Vector2(l.center.x,topY);RestoreLadderCollision();body.gravityScale=3;grounded=true;return true;}
  if(direction<0&&body.position.y<=bottomY+.07f){body.position=new Vector2(l.center.x,bottomY);RestoreLadderCollision();body.gravityScale=3;grounded=true;return true;}
  // Chỉ rời thang ở hai đầu để tránh kẹt giữa collider.
  if(direction==0&&(Mathf.Abs(inputX)>.1f||jumpBuffer>0)&&(body.position.y<=bottomY+.09f||body.position.y>=topY-.09f)){RestoreLadderCollision();body.gravityScale=3;return false;}
  float delta=direction*3.3f*Time.fixedDeltaTime;body.MovePosition(new Vector2(l.center.x,Mathf.Clamp(body.position.y+delta,bottomY,topY)));
  grounded=false;coyote=0;jumpBuffer=0;return true;
 }
}



