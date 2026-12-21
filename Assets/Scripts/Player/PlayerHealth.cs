using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 void Damage(){if(iframes>0)return;if(shielded){shielded=false;skillTime=0;iframes=1;SpawnBurst(body.position,SelectedHero.Accent,12,.4f);PlayEffect("shield");return;}hp--;SpawnBurst(body.position,new Color(1,.39f,.34f),8,.3f);PlayEffect("hurt");iframes=1.6f;if(hp<=0){lost=true;body.simulated=false;menuPage=MenuPage.Result;return;}RestoreLadderCollision();skillTime=0;shielded=false;ResetMovement();jumpBuffer=coyote=0;body.gravityScale=3;body.position=spawn;body.linearVelocity=Vector2.zero;hero.transform.position=spawn;SnapCamera();SaveProgress();}

}





