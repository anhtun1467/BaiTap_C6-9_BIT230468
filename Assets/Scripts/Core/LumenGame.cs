using UnityEngine;
using System.Collections.Generic;
// Thành phần chính: các hệ thống được tách thành partial class.
public partial class LumenGame : MonoBehaviour {



 GameObject level,hero; Rigidbody2D body; CapsuleCollider2D capsule; SpriteRenderer heroSR; Camera cam;
 List<Mover> movers=new List<Mover>();List<Enemy> enemies=new List<Enemy>();List<Item> items=new List<Item>();List<Rect> ladders=new List<Rect>();List<Transform> motes=new List<Transform>();List<Vector2> moteOrigins=new List<Vector2>();List<Transform> layers=new List<Transform>();List<SpriteRenderer> layerRenderers=new List<SpriteRenderer>();
 Sprite[] ground,heroFrames,gems,slimes; Sprite heroAir; SpriteRenderer checkpoint;
 int hp,score,best,stage;float clock,iframes,coyote,jumpBuffer;Vector2 spawn;bool started,paused,won,lost,grounded,onLadder,touchLeft,touchRight,touchUp;float inputX;bool checkpointSet,advancePending;
 GUIStyle title,label,button;Texture2D white;const int GroundLayer=8;
 void Awake(){ if(instance&&instance!=this){Destroy(gameObject);return;} instance=this;presentationScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();DontDestroyOnLoad(gameObject);Application.targetFrameRate=60; Screen.orientation=ScreenOrientation.LandscapeLeft; LoadBest();LoadCampaign();LoadSettings();InitAudio(); white=new Texture2D(1,1);white.SetPixel(0,0,Color.white);white.Apply();ground=new Sprite[8];for(int i=0;i<8;i++)ground[i]=LumenSpriteLibrary.Get("Terrain/Stone_"+i,()=>LumenArt.Ground(100+i,i>=6));heroFrames=new Sprite[4];for(int i=0;i<4;i++)heroFrames[i]=LumenSpriteLibrary.Get("Characters/Hero_Run_"+i,()=>LumenArt.Hero(i,false));heroAir=LumenSpriteLibrary.Get("Characters/Hero_Jump",()=>LumenArt.Hero(0,true));gems=new[]{LumenSpriteLibrary.Get("Collectibles/Crystal_0",()=>LumenArt.Gem(0)),LumenSpriteLibrary.Get("Collectibles/Crystal_1",()=>LumenArt.Gem(1))};slimes=new[]{LumenSpriteLibrary.Get("Enemies/Slime_0",()=>LumenArt.Slime(0)),LumenSpriteLibrary.Get("Enemies/Slime_1",()=>LumenArt.Slime(1))};cam=Camera.main;if(!cam){var cg=new GameObject("Camera");cg.tag="MainCamera";cam=cg.AddComponent<Camera>();}cam.transform.SetParent(transform,true);if(!cam.GetComponent<AudioListener>())cam.gameObject.AddComponent<AudioListener>();cam.orthographic=true;cam.orthographicSize=4.2f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.05f,.13f,.2f);int entry=ConfigureSceneEntry(presentationScene);Build(entry,true);CreateAssignmentCanvas();SyncPresentation();}
 void Update(){ if(TickSceneTransition())return; if(loadingPresentation)return; if(requestedPresentation!=DesiredScenePath()){BeginSceneTransition(()=>{});return;} if(advancePending){advancePending=false;FinishMap();return;}
  if(Input.GetKeyDown(KeyCode.Escape)&&started&&!lost&&!won){paused=!paused;body.simulated=false;if(paused){ResetTouchControls();menuPage=MenuPage.Pause;SaveProgress();}}
  if(!started||paused||won||lost){ResetTouchControls();return;}  ReadFrameInput();TickSkill(Time.deltaTime);AnimateFrame();TickVfx(Time.deltaTime);
  if(body.position.y<-3f){iframes=0;shielded=false;Damage();}
 }

}







