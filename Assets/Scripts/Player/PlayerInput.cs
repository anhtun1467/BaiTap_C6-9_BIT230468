using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 enum PointerRole{Movement,Stick,Jump,Skill}
 readonly Dictionary<int,PointerRole> activePointers=new Dictionary<int,PointerRole>();
 readonly HashSet<int> seenPointers=new HashSet<int>();readonly List<int> removedPointers=new List<int>();
 bool previousTouchJump,previousTouchSkill;
 float touchAxis;Vector2 stickValue;
 void ResetTouchControls(){activePointers.Clear();seenPointers.Clear();removedPointers.Clear();touchLeft=touchRight=touchUp=touchDown=false;previousTouchJump=previousTouchSkill=false;touchAxis=0;stickValue=Vector2.zero;}
 static bool ContainsExpanded(Rect rect,Vector2 point,float padding=6){return Rect.MinMaxRect(rect.xMin-padding,rect.yMin-padding,rect.xMax+padding,rect.yMax+padding).Contains(point);}
 bool TryRole(TouchControlLayout l,Vector2 p,out PointerRole role){
  if(ContainsExpanded(l.Jump,p,5)){role=PointerRole.Jump;return true;}
  if(ContainsExpanded(l.Skill,p,5)){role=PointerRole.Skill;return true;}

  if(mobileControlMode==1&&ContainsExpanded(l.Stick,p,10)){role=PointerRole.Stick;return true;}
  if(mobileControlMode==0&&l.MovementArea.Contains(p)){role=PointerRole.Movement;return true;}
  role=PointerRole.Movement;return false;
 }
 void ReadPointer(int id,Vector2 p,bool began,TouchControlLayout l,ref bool jump,ref bool skill){
  seenPointers.Add(id);
  if(!activePointers.TryGetValue(id,out var role)){if(!began||!TryRole(l,p,out role))return;activePointers[id]=role;}
  switch(role){
   case PointerRole.Movement:
    touchLeft|=ContainsExpanded(l.Left,p);touchRight|=ContainsExpanded(l.Right,p);touchUp|=ContainsExpanded(l.Up,p);touchDown|=ContainsExpanded(l.Down,p);break;
   case PointerRole.Stick:
    var v=TouchControlLayout.StickValue(p,l.Stick);if(v.sqrMagnitude>stickValue.sqrMagnitude)stickValue=v;break;
   case PointerRole.Jump:jump=true;break;
   case PointerRole.Skill:skill=true;break;

  }
 }
 void ReadTouchControls(){
  touchLeft=touchRight=touchUp=touchDown=false;touchAxis=0;stickValue=Vector2.zero;bool j=false,k=false;seenPointers.Clear();
  if(!ControlsVisible){ResetTouchControls();return;}
  var l=ControlLayout();
  foreach(var touch in Input.touches){if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled){activePointers.Remove(touch.fingerId);continue;}ReadPointer(touch.fingerId,LogicalPoint(touch.position),touch.phase==TouchPhase.Began,l,ref j,ref k);}
  if(Input.touchCount==0&&Input.GetMouseButton(0))ReadPointer(-999,LogicalPoint(Input.mousePosition),Input.GetMouseButtonDown(0),l,ref j,ref k);
  removedPointers.Clear();foreach(var id in activePointers.Keys)if(!seenPointers.Contains(id))removedPointers.Add(id);foreach(var id in removedPointers)activePointers.Remove(id);
  if(mobileControlMode==1){touchAxis=stickValue.x;touchLeft=touchAxis<-.12f;touchRight=touchAxis>.12f;touchUp=stickValue.y<-.4f;touchDown=stickValue.y>.4f;}
  else touchAxis=(touchRight?1:0)-(touchLeft?1:0);
  if(j&&!previousTouchJump)jumpBuffer=.16f;if(k&&!previousTouchSkill)skillPressed=true;previousTouchJump=j;previousTouchSkill=k;
 }
 void ReadFrameInput(){
  float dt=Time.deltaTime;clock+=dt;iframes=Mathf.Max(0,iframes-dt);jumpBuffer=Mathf.Max(0,jumpBuffer-dt);ReadTouchControls();
  float keys=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
  inputX=Mathf.Abs(keys)>.01f?keys:touchAxis;
  climbInput=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)||touchUp?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)||touchDown?1:0);
  if(Input.GetKeyDown(KeyCode.Space))jumpBuffer=.16f;jumpHeld=Input.GetKey(KeyCode.Space)||previousTouchJump;
 }
}
