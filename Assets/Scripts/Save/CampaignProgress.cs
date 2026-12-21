using UnityEngine;
public partial class LumenGame {
 const string StarsKey="Lumen.Stars.";
 int resultStars;int resultCollected;int resultTotal;
 int CollectedGems(){int count=0;foreach(var item in items)if(!item.go.activeSelf)count++;return count;}
 int GemGoal=>CampaignRules.GemGoal(items.Count);
 bool IsCompleted(int n)=>CampaignRules.IsCompleted(completedMask,n,MapCatalog.All.Length);
 bool CanPlay(int n)=>CampaignRules.CanPlay(completedMask,n,MapCatalog.All.Length);
 int FirstUnfinished()=>CampaignRules.FirstUnfinished(completedMask,MapCatalog.All.Length);
 int BestStars(int n)=>Mathf.Clamp(PlayerPrefs.GetInt(StarsKey+n,IsCompleted(n)?1:0),0,3);
 string StarText(int n)=>new string('★',Mathf.Clamp(n,0,3))+new string('☆',3-Mathf.Clamp(n,0,3));
 int RegionStars(int region){int total=0;for(int j=1;j<=MapCatalog.StagesPerRegion;j++)total+=BestStars(region*MapCatalog.StagesPerRegion+j);return total;}
 void RecordStageResult(){
  resultCollected=CollectedGems();resultTotal=items.Count;
  resultStars=CampaignRules.CalculateStars(true,resultCollected,resultTotal,hp,SelectedHero.Health);
  int bestStars=Mathf.Max(resultStars,BestStars(stage));PlayerPrefs.SetInt(StarsKey+stage,bestStars);
 }
 void LoadCampaign(){
  // Giữ thành tích của sáu màn cũ khi chèn thêm ba màn mới.
  int oldMask=PlayerPrefs.GetInt("Lumen.Completed",0);
  if(PlayerPrefs.GetInt("Lumen.CampaignVersion",0)<2){
   int[] newIds={1,2,4,5,7,8};int migrated=0;
   for(int i=0;i<newIds.Length;i++)if((oldMask&(1<<i))!=0){migrated|=1<<(newIds[i]-1);PlayerPrefs.SetInt(StarsKey+newIds[i],1);}
   if(PlayerPrefs.GetInt(SavePrefix+"Exists",0)==1){int old=PlayerPrefs.GetInt(SavePrefix+"Map",1);if(old>=1&&old<=6)PlayerPrefs.SetInt(SavePrefix+"Map",newIds[old-1]);}
   PlayerPrefs.SetInt("Lumen.Completed",migrated);PlayerPrefs.SetInt("Lumen.CampaignVersion",2);PlayerPrefs.Save();oldMask=migrated;
  }
  completedMask=oldMask;
 }
}

