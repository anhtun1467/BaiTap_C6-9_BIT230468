using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 SpriteRenderer SpriteObj(string name,Sprite s,Vector2 pos,int order,Transform parent=null){var go=new GameObject(name);go.transform.SetParent(parent?parent:GroupFor(name));go.transform.position=pos;var sr=go.AddComponent<SpriteRenderer>();sr.sprite=s;sr.sortingOrder=order;return sr;}
 AssignmentSpawner assignmentSpawner;
 AssignmentRules assignmentRules;
 void Build(int n,bool resetScore){
  ResetLadderState();ResetMovement();ResetVfx();ResetAmbient();if(level){level.SetActive(false);Destroy(level);}level=new GameObject("Level "+n);CreateGroups();movers.Clear();enemies.Clear();items.Clear();ladders.Clear();layers.Clear();layerRenderers.Clear();motes.Clear();moteOrigins.Clear();stage=Mathf.Clamp(n,1,MapCatalog.All.Length);hp=SelectedHero.Health;ResetSkill();LoadHeroSprites();if(resetScore)score=0;checkpointSet=false;advancePending=false;clock=iframes=jumpBuffer=coyote=0;lost=won=false;spawn=new Vector2(1.5f,1.7f);
  for(int i=0;i<3;i++){Sprite s=LumenSpriteLibrary.Get("Backgrounds/Sector"+MapCatalog.ArtIndices[stage-1]+"_Layer"+i,()=>LumenArt.Background(i,53+i*9+MapCatalog.ArtIndices[stage-1]));for(int j=0;j<ViewportRules.TileCount;j++){var sr=SpriteObj("Parallax "+i,s,new Vector2(j*15-15,3.1f),-30+i*5);sr.color=Color.white;layers.Add(sr.transform);layerRenderers.Add(sr);}}
  var spawnerPrefab=Resources.Load<AssignmentSpawner>("Lumen/Assignment/StageSpawner");
  assignmentSpawner=Instantiate(spawnerPrefab,level.transform);
  if(!assignmentRules)assignmentRules=Resources.Load<AssignmentRules>("Lumen/Assignment/Rules");
  BuildLayout(n);DecorateRealm();
  var fern=LumenSpriteLibrary.Get("Decorations/Fern",()=>LumenArt.Fern(10));var bloom=LumenSpriteLibrary.Get("Decorations/Bloom",()=>LumenArt.Bloom(20));var glow=LumenSpriteLibrary.Get("Effects/Glow",()=>LumenArt.Glow());for(int i=0;i<CurrentMap.Width;i++){float x=i+.25f;bool floor=false;foreach(var r in CurrentMap.Floors)if(x>r.xMin&&x<r.xMax)floor=true;if(!floor)continue;var plant=SpriteObj("Cavern vegetation",i%4==0?bloom:fern,new Vector2(x,1.34f),2);plant.transform.localScale=Vector3.one*(.65f+.15f*Mathf.Sin(i*3.4f));swayingPlants.Add(plant.transform);}for(int i=0;i<Mathf.CeilToInt(CurrentMap.Width*1.3f);i++){Vector2 pos=new Vector2(i*.8f,1.2f+Mathf.Abs(Mathf.Sin(i*6.3f))*5);var mote=SpriteObj("Luminous spore",glow,pos,7);mote.transform.localScale=Vector3.one*.4f;motes.Add(mote.transform);moteOrigins.Add(pos);} checkpoint=SpriteObj("Checkpoint",LumenSpriteLibrary.Get("World/Checkpoint_Inactive",()=>LumenArt.Sign(false)),new Vector2(CurrentMap.Checkpoint,1.75f),6);
  Trigger(checkpoint.gameObject,new Vector2(.8f,1.4f),"Checkpoint");
  var exit=SpriteObj("Exit portal",LumenSpriteLibrary.Get("World/Portal",()=>LumenArt.Portal()),new Vector2(CurrentMap.Width-1.5f,2.5f),4);Trigger(exit.gameObject,new Vector2(1.2f,2.3f),"Exit"); AddPortalAura(exit.transform.position);
  hero=new GameObject("Player");hero.transform.SetParent(GroupFor("Player"),false);hero.transform.position=spawn;hero.transform.localScale=new Vector3(.95f,.95f,1);SetUpHeroAnimator();
  body=hero.AddComponent<Rigidbody2D>(); body.mass=1;body.gravityScale=3.0f;body.freezeRotation=true;body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;body.interpolation=RigidbodyInterpolation2D.Interpolate;
  capsule=hero.AddComponent<CapsuleCollider2D>();capsule.size=new Vector2(.57f,1.12f);capsule.offset=new Vector2(0,-.03f);
  var pm=new PhysicsMaterial2D("No friction");pm.friction=0;pm.bounciness=0;capsule.sharedMaterial=pm;var contact=hero.AddComponent<LumenContact>();contact.game=this;
  body.simulated=started&&!paused&&!IsTransitioning;CreateHeroVfx();ApplyGraphics();SnapCamera();
 }

}







