using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame{
 class VfxEntry{public SpriteRenderer sr;public Vector2 velocity;public float remaining,lifetime,startScale;public Color color;public bool trail;}
 readonly List<VfxEntry> vfx=new List<VfxEntry>();SpriteRenderer shieldRing;Sprite sparkSprite;float trailTimer,dustTimer;
 void ResetVfx(){vfx.Clear();shieldRing=null;trailTimer=dustTimer=0;cameraVelocity=Vector3.zero;}
 void CreateHeroVfx(){sparkSprite=LumenSpriteLibrary.Get("Effects/Spark",()=>LumenArt.Spark());var ring=LumenSpriteLibrary.Get("Effects/SkillRing",()=>LumenArt.SkillRing());shieldRing=SpriteObj("Shield aura",ring,spawn,11,groups["Effects"]);shieldRing.enabled=false;}
 VfxEntry GetVfx(Sprite sprite,Vector2 pos,Color color,float life,float scale,bool trail=false){
  if(visualQuality==0||!level)return null;VfxEntry e=null;foreach(var v in vfx)if(v.remaining<=0){e=v;break;}if(e==null){if(vfx.Count>=84)return null;e=new VfxEntry{sr=SpriteObj("Skill particle",sprite,pos,trail?9:12,groups["Effects"])};vfx.Add(e);}
  e.remaining=e.lifetime=life;e.startScale=scale;e.color=color;e.trail=trail;e.sr.sprite=sprite;e.sr.sortingOrder=trail?9:12;e.sr.transform.position=pos;e.sr.transform.localScale=Vector3.one*scale;e.sr.color=color;e.sr.enabled=true;e.velocity=Vector2.zero;return e;
 }
 void SpawnBurst(Vector2 pos,Color color,int count,float duration){if(!sparkSprite)return;count=visualQuality==2?count:count/2;for(int i=0;i<count;i++){var e=GetVfx(sparkSprite,pos+Random.insideUnitCircle*.08f,color,duration,Random.Range(.55f,1.2f));if(e!=null)e.velocity=Random.insideUnitCircle*3.4f+Vector2.up*.65f;}}
 void TickVfx(float dt){
  foreach(var e in vfx){if(e.remaining<=0)continue;e.remaining-=dt;if(e.remaining<=0){e.sr.enabled=false;continue;}float ratio=e.remaining/e.lifetime;var col=e.color;col.a*=ratio;e.sr.color=col;if(!e.trail){e.sr.transform.position+=(Vector3)(e.velocity*dt);e.velocity*=Mathf.Pow(.25f,dt);e.sr.transform.localScale=Vector3.one*e.startScale*ratio;}}
  if(!hero)return;if(shieldRing){shieldRing.transform.position=body.position;shieldRing.enabled=shielded&&visualQuality>0;shieldRing.transform.localScale=Vector3.one*(.86f+.05f*Mathf.Sin(clock*9));shieldRing.color=new Color(.54f,.82f,1,.8f);}
  trailTimer-=dt;dustTimer-=dt;
  if(heroIndex==0&&skillTime>0&&trailTimer<=0){trailTimer=.035f;var e=GetVfx(heroSR.sprite,body.position,new Color(1,.75f,.35f,.48f),.22f,.95f,true);if(e!=null)e.sr.flipX=heroSR.flipX;}
  else if(skillTime>0&&heroIndex>=2&&trailTimer<=0){trailTimer=.075f;SpawnBurst(body.position-Vector2.up*.35f,SelectedHero.Accent,3,.36f);}
  if(grounded&&Mathf.Abs(body.linearVelocity.x)>2.5f&&dustTimer<=0){dustTimer=.095f;SpawnBurst(body.position-Vector2.up*.55f,new Color(.7f,.83f,.65f,.65f),2,.25f);}
 }
}
public partial class LumenGame {
 class AmbientLight{public SpriteRenderer Renderer;public Vector3 BaseScale;public Color Color;public float Phase;}
 readonly List<Transform> swayingPlants=new List<Transform>();
 readonly List<AmbientLight> ambientLights=new List<AmbientLight>();
 SpriteRenderer portalAura;
 void ResetAmbient(){ambientLights.Clear();swayingPlants.Clear();portalAura=null;}
 void RegisterGlow(SpriteRenderer sr,float phase){
  ambientLights.Add(new AmbientLight{Renderer=sr,BaseScale=sr.transform.localScale,Color=sr.color,Phase=phase});
 }
 void AddPortalAura(Vector2 position){
  var sprite=LumenSpriteLibrary.Get("Effects/SkillRing",()=>LumenArt.SkillRing());
  portalAura=SpriteObj("Portal aura",sprite,position,3,groups["Effects"]);
  portalAura.transform.localScale=new Vector3(1.5f,2.5f,1);
  Color portalColor=CavernPalette;portalColor.a=.68f;portalAura.color=portalColor;
  RegisterGlow(portalAura,0);
 }
 void TickAmbient(float t){
  if(!cam||!level)return;
  float left=cam.transform.position.x-cam.orthographicSize*cam.aspect-2,right=cam.transform.position.x+cam.orthographicSize*cam.aspect+2;
  for(int i=0;i<motes.Count;i++){
   var m=motes[i];if(!m||!m.gameObject.activeSelf)continue;var origin=moteOrigins[i];
   if(origin.x<left||origin.x>right)continue;
   float phase=i*1.79f;float pulse=.75f+.25f*Mathf.Sin(t*1.9f+phase);
   m.position=origin+new Vector2(Mathf.Sin(t*.57f+phase)*.36f,Mathf.Sin(t*.92f+phase)*.26f);
   m.localScale=Vector3.one*(.30f+.16f*pulse);
  }
  if (visualQuality > 0) foreach (var plant in swayingPlants) {
   if (!plant || plant.position.x < left || plant.position.x > right) continue;
   float sway = Mathf.Sin(t*1.6f+plant.position.x*.68f)*4f;
   plant.localRotation = Quaternion.Euler(0,0,sway);
  }
  foreach(var entry in ambientLights){
   var sr=entry.Renderer;if(!sr)continue;
   sr.enabled=visualQuality>0;if(!sr.enabled||sr.transform.position.x<left||sr.transform.position.x>right)continue;
   float pulse=.85f+.15f*Mathf.Sin(t*2.1f+entry.Phase);
   sr.transform.localScale=entry.BaseScale*pulse;var col=entry.Color;col.a*=pulse;sr.color=col;
  }
  if(portalAura&&portalAura.enabled)portalAura.transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(t*1.1f)*7f);
 }
}
