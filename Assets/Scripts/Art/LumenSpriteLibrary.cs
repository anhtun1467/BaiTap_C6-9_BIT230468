using UnityEngine;
using System;
public static class LumenSpriteLibrary {
 public static Sprite Get(string path,Func<Sprite> fallback){
  var asset=Resources.Load<Sprite>("Lumen/"+path);
  return asset?asset:fallback();
 }
}
