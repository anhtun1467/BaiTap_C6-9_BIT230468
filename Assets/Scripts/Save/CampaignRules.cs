public static class CampaignRules {
 public static bool IsCompleted(int mask,int n,int total)=>n>=1&&n<=total&&(mask&(1<<(n-1)))!=0;
 public static bool CanPlay(int mask,int n,int total){
  if(n<1||n>total)return false;
  for(int i=1;i<n;i++)if(!IsCompleted(mask,i,total))return false;
  return true;
 }
 public static int FirstUnfinished(int mask,int total){for(int i=1;i<=total;i++)if(!IsCompleted(mask,i,total))return i;return 0;}
 public static int GemGoal(int total)=>(total*3+3)/4;
 public static int CalculateStars(bool completed,int collected,int total,int hp,int maxHp){
  if(!completed)return 0;
  return 1+(total>0&&collected>=GemGoal(total)?1:0)+(hp>=maxHp?1:0);
 }
}
