using UnityEngine;
public partial class LumenGame {
 void LoadBest(){ best=PlayerPrefs.GetInt("LumenBest",0); }
 void RecordBest(){best=Mathf.Max(best,score);PlayerPrefs.SetInt("LumenBest",best);}
}
