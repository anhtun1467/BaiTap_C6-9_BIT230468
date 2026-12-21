using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 const string SavePrefix="Lumen.Session.";
 bool HasSave=>PlayerPrefs.GetInt(SavePrefix+"Exists",0)==1;
 int completedMask;
 void SaveProgress(){if(!started||lost||won)return;
  PlayerPrefs.SetInt(SavePrefix+"LayoutVersion",2);PlayerPrefs.SetInt(SavePrefix+"Exists",1);PlayerPrefs.SetInt(SavePrefix+"Hero",heroIndex);PlayerPrefs.SetInt(SavePrefix+"Map",stage);PlayerPrefs.SetInt(SavePrefix+"HP",Mathf.Max(1,hp));PlayerPrefs.SetInt(SavePrefix+"Score",score);PlayerPrefs.SetInt(SavePrefix+"Checkpoint",checkpointSet?1:0);
  var collected=new List<string>();for(int i=0;i<items.Count;i++)if(!items[i].go.activeSelf)collected.Add(i.ToString());PlayerPrefs.SetString(SavePrefix+"Gems",string.Join(",",collected));
  var defeated=new List<string>();for(int i=0;i<enemies.Count;i++)if(!enemies[i].body.gameObject.activeSelf)defeated.Add(i.ToString());PlayerPrefs.SetString(SavePrefix+"Enemies",string.Join(",",defeated));PlayerPrefs.Save();
 }
 void ContinueGame(){if(HasSave)BeginSceneTransition(ContinueGameNow);} void ContinueGameNow(){if(!HasSave)return;heroIndex=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"Hero",0),0,HeroCatalog.All.Length-1);int map=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"Map",1),1,MapCatalog.All.Length);
  if(!CanPlay(map)){int next=FirstUnfinished();StartMapNow(next>0?next:1);return;} if(PlayerPrefs.GetInt(SavePrefix+"LayoutVersion",0)!=2){StartMapNow(map);return;} started=true;paused=false;Build(map,true);hp=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"HP",SelectedHero.Health),1,SelectedHero.Health);score=PlayerPrefs.GetInt(SavePrefix+"Score",0);
  if(PlayerPrefs.GetInt(SavePrefix+"Checkpoint",0)==1){checkpointSet=true;spawn=new Vector2(CurrentMap.Checkpoint+.25f,1.7f);body.position=spawn;hero.transform.position=spawn;SnapCamera();checkpoint.sprite=LumenSpriteLibrary.Get("World/Checkpoint_Active",()=>LumenArt.Sign(true));}
  foreach(var v in PlayerPrefs.GetString(SavePrefix+"Gems","").Split(','))if(int.TryParse(v,out int i)&&i>=0&&i<items.Count)items[i].go.SetActive(false);
  foreach(var v in PlayerPrefs.GetString(SavePrefix+"Enemies","").Split(','))if(int.TryParse(v,out int i)&&i>=0&&i<enemies.Count)enemies[i].body.gameObject.SetActive(false);
 }
 void StartMap(int number){if(CanPlay(number))BeginSceneTransition(()=>StartMapNow(number));} void StartMapNow(int number){if(!CanPlay(number))return;started=true;paused=false;menuPage=MenuPage.Home;Build(number,true);SaveProgress();}
 void FinishMap(){won=true;body.simulated=false;menuPage=MenuPage.Result;RecordStageResult();completedMask|=1<<(stage-1);PlayerPrefs.SetInt("Lumen.Completed",completedMask);RecordBest();PlayEffect("win");
  int next=FirstUnfinished();if(next>0){PlayerPrefs.SetInt(SavePrefix+"LayoutVersion",2);PlayerPrefs.SetInt(SavePrefix+"Exists",1);PlayerPrefs.SetInt(SavePrefix+"Hero",heroIndex);PlayerPrefs.SetInt(SavePrefix+"Map",next);PlayerPrefs.SetInt(SavePrefix+"HP",SelectedHero.Health);PlayerPrefs.SetInt(SavePrefix+"Score",0);PlayerPrefs.SetInt(SavePrefix+"Checkpoint",0);PlayerPrefs.SetString(SavePrefix+"Gems","");PlayerPrefs.SetString(SavePrefix+"Enemies","");}
  else PlayerPrefs.SetInt(SavePrefix+"Exists",0);PlayerPrefs.Save();
 }
 void ReturnHome(){SaveProgress();started=false;paused=false;won=lost=false;menuPage=MenuPage.Home;if(body)body.simulated=false;}
 void OnApplicationPause(bool state){if(state){SaveProgress();StoreSettings();}}
 void OnApplicationQuit(){SaveProgress();StoreSettings();}
}

