using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 void Hazard(float x){var sr=SpriteObj("Spike",LumenSpriteLibrary.Get("World/Spike",()=>LumenArt.Spike()),new Vector2(x,1.22f),5);Trigger(sr.gameObject,new Vector2(.86f,.36f),"Hazard");}

}

