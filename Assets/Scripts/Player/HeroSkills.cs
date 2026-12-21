using UnityEngine;
public partial class LumenGame {
 int heroIndex; float skillCooldown,skillTime;bool shielded;int facing=1;bool skillPressed;
 HeroDefinition SelectedHero=>HeroCatalog.All[Mathf.Clamp(heroIndex,0,HeroCatalog.All.Length-1)];
 Sprite[] heroIdle=new Sprite[2],heroClimb=new Sprite[4];Sprite heroFall,heroSkill,heroHurt;
 void LoadHeroSprites(){
  var id=SelectedHero.Id;int character=heroIndex;
  for(int i=0;i<4;i++){int f=i;heroFrames[i]=LumenSpriteLibrary.Get("Characters/"+id+"/Run_"+i,()=>LumenArt.HeroPose(character,f,1));heroClimb[i]=LumenSpriteLibrary.Get("Characters/"+id+"/Climb_"+i,()=>LumenArt.HeroPose(character,f,4));}
  for(int i=0;i<2;i++){int f=i;heroIdle[i]=LumenSpriteLibrary.Get("Characters/"+id+"/Idle_"+i,()=>LumenArt.HeroPose(character,f,0));}
  heroAir=LumenSpriteLibrary.Get("Characters/"+id+"/Jump",()=>LumenArt.HeroPose(character,0,2));
  heroFall=LumenSpriteLibrary.Get("Characters/"+id+"/Fall",()=>LumenArt.HeroPose(character,0,3));
  heroSkill=LumenSpriteLibrary.Get("Characters/"+id+"/Skill",()=>LumenArt.HeroPose(character,0,5));
  heroHurt=LumenSpriteLibrary.Get("Characters/"+id+"/Hurt",()=>LumenArt.HeroPose(character,0,6));
 }
 void ResetSkill(){skillCooldown=skillTime=0;shielded=false;skillPressed=false;facing=1;}
 void TickSkill(float dt){skillCooldown=Mathf.Max(0,skillCooldown-dt);skillTime=Mathf.Max(0,skillTime-dt);if(skillTime<=0)shielded=false;if(inputX!=0)facing=inputX>0?1:-1;if(Input.GetKeyDown(KeyCode.E)||skillPressed){skillPressed=false;ActivateSkill();}}
 void ActivateSkill(){if(skillCooldown>0||!body||onLadder)return;if((heroIndex==2||heroIndex==3)&&grounded)return;skillCooldown=SelectedHero.Cooldown;
  switch(heroIndex){case 0:skillTime=.24f;body.linearVelocity=new Vector2(facing*12.5f,0);break;case 1:skillTime=4;shielded=true;break;case 2:body.linearVelocity=new Vector2(body.linearVelocity.x,SelectedHero.Jump*1.04f);jumpLock=.13f;skillTime=.35f;break;case 3:skillTime=1.7f;break;}
  SpawnBurst(body.position,SelectedHero.Accent,12,.45f);PlayEffect("skill");
 }
}


