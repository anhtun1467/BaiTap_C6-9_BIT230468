using UnityEngine;
public partial class LumenGame{
 Texture2D controlDisc,controlKnob;GUIStyle controlLabel,controlArrow,controlSub;
 void InitControlArt(){
  if(controlDisc)return;
  controlDisc=MakeDisc(false);controlKnob=MakeDisc(true);
  controlLabel=new GUIStyle(label){alignment=TextAnchor.MiddleCenter,fontSize=20,fontStyle=FontStyle.Bold};controlArrow=new GUIStyle(controlLabel){fontSize=43};controlSub=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontSize=15};
 }
 Texture2D MakeDisc(bool knob){int size=128;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);var pixels=new Color[size*size];for(int y=0;y<size;y++)for(int x=0;x<size;x++){
  float d=Vector2.Distance(new Vector2(x,y),new Vector2(63.5f,63.5f))/63.5f;float alpha=Mathf.Clamp01((1-d)*32);
  Color c=d>.89f?new Color(.64f,.91f,.89f,.94f):Color.Lerp(new Color(.045f,.105f,.16f,knob?.97f:.82f),new Color(.22f,.39f,.45f,.9f),y/127f);
  c.a*=alpha;pixels[x+y*size]=c;
 }t.SetPixels(pixels);t.Apply();t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;return t;}
 void DrawControlButton(Rect r,string text,string caption,bool pressed,bool arrow=false,Color? tint=null,bool ready=true){
  Color color=tint??Color.white;float opacity=mobileControlOpacity*(ready?1:.58f);
  var shadow=new Rect(r.x+3,r.y+6,r.width,r.height);GUI.color=new Color(0,0,0,opacity*.65f);GUI.DrawTexture(shadow,controlDisc);
  Rect shape=pressed?new Rect(r.x+r.width*.035f,r.y+r.height*.035f,r.width*.93f,r.height*.93f):r;
  GUI.color=new Color(color.r,color.g,color.b,opacity);GUI.DrawTexture(shape,controlDisc);
  if(pressed){GUI.color=new Color(.45f,1,.85f,.55f);GUI.DrawTexture(shape,controlKnob);}
  GUI.color=new Color(1,1,1,ready?1:.73f);GUIStyle st=arrow?controlArrow:controlLabel;
  st.fontSize=Mathf.RoundToInt((arrow?43:20)*mobileControlScale);var labelRect=string.IsNullOrEmpty(caption)?shape:new Rect(shape.x,shape.y+4,shape.width,shape.height*.7f);GUI.Label(labelRect,text,st);
  if(!string.IsNullOrEmpty(caption))GUI.Label(new Rect(shape.x,shape.y+shape.height*.66f,shape.width,shape.height*.28f),caption,controlSub);GUI.color=Color.white;
 }
 void DrawMobileControls(bool preview=false){
  if(!preview&&!ControlsVisible)return;InitControlArt();var l=ControlLayout();
  if(mobileControlMode==0){DrawControlButton(l.Left,"◀","",!preview&&touchLeft,true);DrawControlButton(l.Right,"▶","",!preview&&touchRight,true);DrawControlButton(l.Up,"▲","LEO",!preview&&touchUp,true);DrawControlButton(l.Down,"▼","XUỐNG",!preview&&touchDown,true);}
  else{GUI.color=new Color(1,1,1,mobileControlOpacity*.88f);GUI.DrawTexture(l.Stick,controlDisc);GUI.color=Color.white;var offset=(preview?Vector2.zero:stickValue)*l.Stick.width*.30f;float knobSize=l.Stick.width*.48f;Rect knob=new Rect(l.Stick.center.x+offset.x-knobSize*.5f,l.Stick.center.y+offset.y-knobSize*.5f,knobSize,knobSize);GUI.color=new Color(.66f,1,.87f,mobileControlOpacity);GUI.DrawTexture(knob,controlKnob);GUI.color=Color.white;GUI.Label(new Rect(l.Stick.x,l.Stick.y-28,l.Stick.width,28),"DI CHUYỂN / LEO",controlSub);}

  float cd=preview?0:skillCooldown;DrawControlButton(l.Skill,cd>0?cd.ToString("0.0")+"s":"KỸ NĂNG","",!preview&&previousTouchSkill,false,SelectedHero.Accent,cd<=0);
  DrawControlButton(l.Jump,"NHẢY","",!preview&&previousTouchJump,false,new Color(.5f,1,.83f));
  if(cd>0){float w=l.Skill.width*.68f;var r=new Rect(l.Skill.center.x-w*.5f,l.Skill.yMax-18,w,5);Fill(r,new Color(.04f,.1f,.13f,.9f));Fill(new Rect(r.x,r.y,w*(1-Mathf.Clamp01(cd/SelectedHero.Cooldown)),r.height),SelectedHero.Accent);}
 }
 void DrawControlsSettings(){
  Header("TÙY CHỈNH / ĐIỀU KHIỂN","Điều khiển","Chọn kiểu nút, kích thước và độ trong suốt. Xem trước phía dưới.");
  Fill(new Rect(64,190,1152,220),panel);GUI.Label(new Rect(90,211,260,32),"KIỂU ĐIỀU KHIỂN",label);
  if(Btn(new Rect(90,250,210,45),"NÚT MŨI TÊN",mobileControlMode==0)){mobileControlMode=0;StoreControlSettings();}
  if(Btn(new Rect(311,250,210,45),"JOYSTICK",mobileControlMode==1)){mobileControlMode=1;StoreControlSettings();}
  GUI.Label(new Rect(570,211,600,30),"Kích thước: "+Mathf.RoundToInt(mobileControlScale*100)+"%",label);
  float sz=GUI.HorizontalSlider(new Rect(570,249,600,25),mobileControlScale,.8f,1.2f);if(!Mathf.Approximately(sz,mobileControlScale)){mobileControlScale=sz;StoreControlSettings();}
  GUI.Label(new Rect(570,291,600,30),"Độ hiện rõ: "+Mathf.RoundToInt(mobileControlOpacity*100)+"%",label);
  float alpha=GUI.HorizontalSlider(new Rect(570,329,600,25),mobileControlOpacity,.35f,1);if(!Mathf.Approximately(alpha,mobileControlOpacity)){mobileControlOpacity=alpha;StoreControlSettings();}
  bool show=GUI.Toggle(new Rect(90,326,450,40),showDesktopControls,"  Hiện nút khi chơi trên máy tính",new GUIStyle(GUI.skin.toggle){font=label.font,fontSize=18});if(show!=showDesktopControls){showDesktopControls=show;StoreControlSettings();}
  if(Btn(new Rect(90,368,265,31),"KHÔI PHỤC MẶC ĐỊNH")){mobileControlMode=0;mobileControlScale=1;mobileControlOpacity=.76f;showDesktopControls=true;StoreControlSettings();}
  DrawMobileControls(true);if(Btn(new Rect(517,630,246,55),"QUAY LẠI",true)){StoreControlSettings();menuPage=MenuPage.Settings;}
 }
}
