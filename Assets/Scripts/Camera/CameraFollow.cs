using UnityEngine;

// Geometry is independent of GameObjects so the viewport and tiling can be regression tested.
public static class ViewportRules {
 public const int TileCount=7;
 public static float CameraSize(float aspect)=>Mathf.Clamp(Mathf.Max(4.2f,5.4f/Mathf.Max(.1f,aspect)),4.2f,7.2f);
 public static float CameraX(float target,float halfWidth,float mapWidth){
  if(halfWidth*2>=mapWidth)return mapWidth*.5f;
  return Mathf.Clamp(target,halfWidth,mapWidth-halfWidth);
 }
 public static float TileScale(float spriteWidth,float spriteHeight,float halfWidth,float halfHeight,float verticalShift){
  return Mathf.Max(1f,Mathf.Max((2*halfHeight+2*Mathf.Abs(verticalShift)+.5f)/Mathf.Max(.01f,spriteHeight),(2*halfWidth+.5f)/(5*Mathf.Max(.01f,spriteWidth))));
 }
 public static int CenterTile(float cameraX,float offset,float width)=>Mathf.FloorToInt((cameraX-offset)/width+.5f);
 public static float TileX(int tile,float offset,float width)=>tile*width+offset;
 public static Rect SafeGuiFrame(float screenWidth,float screenHeight,Rect safe){
  float sw=Mathf.Max(1,screenWidth),sh=Mathf.Max(1,screenHeight);
  float l=Mathf.Clamp(safe.xMin,0,sw),r=Mathf.Clamp(safe.xMax,0,sw);
  float b=Mathf.Clamp(safe.yMin,0,sh),t=Mathf.Clamp(safe.yMax,0,sh);
  if(r-l<1||t-b<1){l=b=0;r=sw;t=sh;}
  float k=Mathf.Min((r-l)/1280f,(t-b)/720f);
  return new Rect(l+(r-l-1280*k)*.5f,sh-t+(t-b-720*k)*.5f,1280*k,720*k);
 }
}
public partial class LumenGame {
 Vector3 cameraVelocity;
 Vector3 CameraTarget(){
  float half=cam.orthographicSize*cam.aspect,lookAhead=started&&!paused&&body?Mathf.Clamp(body.linearVelocity.x*.20f,-1.35f,1.35f):0;
  float x=ViewportRules.CameraX(hero.transform.position.x+lookAhead,half,CurrentMap.Width);
  float y=Mathf.Clamp(hero.transform.position.y+1.45f,3.6f,5.8f);
  return new Vector3(x,y,-10);
 }
 void SnapCamera(){
  if(!hero||!cam)return;cam.orthographicSize=ViewportRules.CameraSize(cam.aspect);
  cameraVelocity=Vector3.zero;cam.transform.position=CameraTarget();LayoutBackground();
 }
 void LayoutBackground(){
  if(!cam)return;
  int count=ViewportRules.TileCount;Vector3 c=cam.transform.position;
  float halfH=cam.orthographicSize,halfW=halfH*cam.aspect;
  for(int layer=0;layer<3;layer++){
   int first=layer*count;if(first>=layerRenderers.Count||!layerRenderers[first])continue;
   var sprite=layerRenderers[first].sprite;if(!sprite)continue;
   float factor=layer==0?.90f:layer==1?.70f:.46f;
   float verticalShift=Mathf.Clamp((3.7f-c.y)*(1-factor),-.7f,.7f);
   float k=ViewportRules.TileScale(sprite.bounds.size.x,sprite.bounds.size.y,halfW,halfH,verticalShift);
   float width=sprite.bounds.size.x*k;float offset=c.x*factor;
   int middle=ViewportRules.CenterTile(c.x,offset,width);
   for(int j=0;j<count&&first+j<layerRenderers.Count;j++){
    int tile=middle+j-count/2;var sr=layerRenderers[first+j];if(!sr)continue;
    sr.transform.localScale=new Vector3(k,k,1);
    sr.transform.position=new Vector3(ViewportRules.TileX(tile,offset,width),c.y+verticalShift,0);
    // Alternate the world tile, not the pooled renderer, to keep seams stable during wrapping.
    sr.flipX=(tile&1)!=0;
   }
  }
 }
 void LateUpdate(){
  UpdateAssignmentCanvas();
  if(!hero||!cam)return;
  cam.orthographicSize=ViewportRules.CameraSize(cam.aspect);
  Vector3 target=CameraTarget();
  if(Mathf.Abs(cam.transform.position.x-target.x)>12f){cameraVelocity=Vector3.zero;cam.transform.position=target;}
  else cam.transform.position=Vector3.SmoothDamp(cam.transform.position,target,ref cameraVelocity,.20f,Mathf.Infinity,Time.unscaledDeltaTime);
  var pos=cam.transform.position;pos.x=ViewportRules.CameraX(pos.x,cam.orthographicSize*cam.aspect,CurrentMap.Width);cam.transform.position=pos;
  LayoutBackground();TickAmbient(Time.unscaledTime);
 }
}
