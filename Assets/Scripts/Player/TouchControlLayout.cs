using UnityEngine;
public struct TouchControlLayout {
 public Rect Left,Right,Up,Down,Stick,Jump,Skill;
 public Rect MovementArea=>Rect.MinMaxRect(Left.xMin-8,Up.yMin-8,Right.xMax+8,Left.yMax+8);
 public static TouchControlLayout Build(Rect safe,float scale){
  float k=Mathf.Clamp(scale,.8f,1.2f),pad=18,bottom=safe.yMax-pad,left=safe.xMin+pad,right=safe.xMax-pad;
  float move=108*k,gap=12,climb=86*k,action=126*k,ability=108*k;
  TouchControlLayout l=new TouchControlLayout();
  l.Left=new Rect(left,bottom-move,move,move);l.Right=new Rect(left+move+gap,bottom-move,move,move);
  l.Up=new Rect(left+(move-climb)*.5f,bottom-move-gap-climb,climb,climb);l.Down=new Rect(left+move+gap+(move-climb)*.5f,bottom-move-gap-climb,climb,climb);
  float stick=192*k;l.Stick=new Rect(left,bottom-stick,stick,stick);
  l.Jump=new Rect(right-action,bottom-action,action,action);
  l.Skill=new Rect(l.Jump.xMin-gap-ability,bottom-ability,ability,ability);

  return l;
 }
 public static Vector2 StickValue(Vector2 position,Rect rect){var v=(position-rect.center)/(rect.width*.37f);v=Vector2.ClampMagnitude(v,1);float m=v.magnitude;if(m<.16f)return Vector2.zero;return v.normalized*((m-.16f)/.84f);}
}
public partial class LumenGame {
 int mobileControlMode;float mobileControlScale=1f,mobileControlOpacity=.76f;bool showDesktopControls=true;
 Rect GuiFrame()=>ViewportRules.SafeGuiFrame(Screen.width,Screen.height,Screen.safeArea);
 TouchControlLayout ControlLayout()=>TouchControlLayout.Build(new Rect(0,0,1280,720),mobileControlScale);
 Vector2 LogicalPoint(Vector2 screenPoint){Rect frame=GuiFrame();float k=frame.width/1280f;return(new Vector2(screenPoint.x,Screen.height-screenPoint.y)-frame.position)/k;}
 bool ControlsVisible=>Application.isMobilePlatform||showDesktopControls;
 void LoadControlSettings(){mobileControlMode=Mathf.Clamp(PlayerPrefs.GetInt("Lumen.ControlMode",0),0,1);mobileControlScale=Mathf.Clamp(PlayerPrefs.GetFloat("Lumen.ControlScale",1),.8f,1.2f);mobileControlOpacity=Mathf.Clamp(PlayerPrefs.GetFloat("Lumen.ControlOpacity",.76f),.35f,1);showDesktopControls=PlayerPrefs.GetInt("Lumen.DesktopControls",1)!=0;}
 void StoreControlSettings(){PlayerPrefs.SetInt("Lumen.ControlMode",mobileControlMode);PlayerPrefs.SetFloat("Lumen.ControlScale",mobileControlScale);PlayerPrefs.SetFloat("Lumen.ControlOpacity",mobileControlOpacity);PlayerPrefs.SetInt("Lumen.DesktopControls",showDesktopControls?1:0);PlayerPrefs.Save();}
}
