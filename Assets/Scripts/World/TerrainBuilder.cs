using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 void Terrain(float x,float y,float w,float h){var go=new GameObject("Solid terrain");go.transform.SetParent(groups["Terrain"]);go.transform.position=new Vector2(x+w/2,y+h/2);go.layer=GroundLayer;var coll=go.AddComponent<BoxCollider2D>();coll.size=new Vector2(w,h);terrainColliders.Add(coll);
  int count=Mathf.CeilToInt(w);for(int i=0;i<count;i++){float length=Mathf.Min(1,w-i);var sr=SpriteObj("Moss stone",ground[i%6],new Vector2(x+i+length/2,y+h/2),1,go.transform);sr.transform.localScale=new Vector3(length,h,1);sr.color=Color.Lerp(Color.white,CurrentMap.Color,.44f);}}

}



