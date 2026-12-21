using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 readonly Dictionary<string,Transform> groups=new Dictionary<string,Transform>();
 void CreateGroups(){
  groups.Clear();
  foreach(string name in new[]{"Background","Terrain","Ladders","Moving Platforms","Hazards","Enemies","Collectibles","Checkpoints","Decorations","Effects","Player","Exit"}){
   var group=new GameObject(name);group.transform.SetParent(level.transform,false);groups.Add(name,group.transform);
  }
 }
 Transform GroupFor(string name){
  if(name.StartsWith("Parallax"))return groups["Background"];
  if(name.StartsWith("Ladder"))return groups["Ladders"];
  if(name.StartsWith("Moving platform"))return groups["Moving Platforms"];
  if(name=="Spike")return groups["Hazards"];
  if(name=="Cave creature")return groups["Enemies"];
  if(name=="Crystal")return groups["Collectibles"];
  if(name=="Checkpoint")return groups["Checkpoints"];
  if(name=="Cavern vegetation")return groups["Decorations"];
  if(name=="Luminous spore")return groups["Effects"];
  if(name=="Player")return groups["Player"];
  if(name=="Exit portal")return groups["Exit"];
  return level.transform;
 }
}
