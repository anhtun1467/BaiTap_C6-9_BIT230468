using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 public void Contact(Collider2D other){if(!started||paused||lost||won)return;var m=other.GetComponent<LumenMarker>();if(!m)return;switch(m.kind){case "Gem":if(other.gameObject.activeSelf){other.gameObject.SetActive(false);score+=assignmentRules.CrystalPoints;SpawnBurst(other.transform.position,new Color(.55f,1,.8f),9,.4f);RecordBest();PlayEffect("gem");SaveProgress();}break;case "Checkpoint":if(!checkpointSet){checkpointSet=true;spawn=new Vector2(CurrentMap.Checkpoint+.25f,1.7f);checkpoint.sprite=LumenSpriteLibrary.Get("World/Checkpoint_Active",()=>LumenArt.Sign(true));PlayEffect("checkpoint");SaveProgress();}break;case "Exit":advancePending=true;break;case "Enemy":if(body.linearVelocity.y<-.4f&&body.position.y>other.bounds.center.y+.32f){other.gameObject.SetActive(false);body.linearVelocity=new Vector2(body.linearVelocity.x,7.5f);score+=assignmentRules.EnemyPoints;SpawnBurst(other.transform.position,new Color(.8f,.5f,1),10,.4f);RecordBest();PlayEffect("gem");SaveProgress();}else Damage();break;case "Hazard":Damage();break;}}

}




