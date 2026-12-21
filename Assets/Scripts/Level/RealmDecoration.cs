using UnityEngine;
public partial class LumenGame {
 void DecorateRealm(){
  int region=(stage-1)/MapCatalog.StagesPerRegion;var mushroom=LumenSpriteLibrary.Get("Decorations/Mushroom",()=>LumenArt.Mushroom());var crystal=LumenSpriteLibrary.Get("Decorations/CrystalCluster",()=>LumenArt.CrystalCluster());var ruin=LumenSpriteLibrary.Get("Decorations/Ruin",()=>LumenArt.Ruin());var glow=LumenSpriteLibrary.Get("Effects/Glow",()=>LumenArt.Glow());
  int n=0;foreach(var floor in CurrentMap.Floors){for(float x=floor.xMin+1.5f;x<floor.xMax-.8f;x+=4.8f){Sprite s=region==0?(n%3==0?crystal:mushroom):region==1?(n%3==0?ruin:crystal):(n%3==0?mushroom:ruin);
    float size=.65f+.32f*Mathf.Abs(Mathf.Sin(x*2.7f));var sr=SpriteObj("Realm detail",s,new Vector2(x,1+s.bounds.size.y*size*.5f),-1,groups["Decorations"]);sr.transform.localScale=Vector3.one*size;sr.color=Color.Lerp(Color.white,CurrentMap.Color,.4f);
    if(s==crystal){var light=SpriteObj("Crystal ambient glow",glow,new Vector2(x,1.65f),-2,groups["Decorations"]);light.transform.localScale=Vector3.one*2.7f;Color tint=CavernPalette; tint.a=.42f;light.color=tint;RegisterGlow(light,x*.47f);}
    n++;
  }}
 }
}
