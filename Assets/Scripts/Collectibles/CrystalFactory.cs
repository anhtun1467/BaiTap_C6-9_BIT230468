using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 class Item {public GameObject go;public Vector2 origin;public SpriteRenderer sr;}
 void Gem(Vector2 p){var sr=SpriteObj("Crystal",gems[0],p,5);Trigger(sr.gameObject,new Vector2(.42f,.6f),"Gem");items.Add(new Item{go=sr.gameObject,origin=p,sr=sr});}

}
