using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 void Trigger(GameObject go,Vector2 size,string type){var c=go.AddComponent<BoxCollider2D>();c.size=size;c.isTrigger=true;go.AddComponent<LumenMarker>().kind=type;}

}
