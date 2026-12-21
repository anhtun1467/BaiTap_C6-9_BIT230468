using UnityEngine;
using System;
public static partial class LumenArt {
 public static Sprite Gem(int frame){var c=new Canvas(24,24);Color32 outline=Hex("1C6875"),a=Hex("46DECD"),b=Hex("B5FFDD"),d=Hex("249CBA");for(int y=1;y<23;y++){int v=10-Mathf.Abs(11-y);if(v>=0){c.R(12-v,y,v*2+1,1,outline);if(v>1)c.R(13-v,y,v*2-1,1,a);if(v>3)c.R(13-v,y,v-2,1,b);if(v>2)c.R(13,y,v-2,1,d);}}c.P(12,20,b);if(frame%2==0){c.R(2,19,5,1,b);c.R(4,17,1,5,b);}return c.End(32);}
 public static Sprite Slime(int frame){var c=new Canvas(30,24);var ink=Hex("28213F");c.E(15,9,13,8,ink);c.E(15,10,12,7,Hex("744DA6"));c.E(12,13,9,4,Hex("B58CE0"));c.E(10,16,4,2,Hex("DFC2EF"));c.R(8,9,4,5,ink);c.R(19,9,4,5,ink);c.P(9,12,Hex("FFFFFF"));c.P(20,12,Hex("FFFFFF"));c.R(13,6,5,1,ink);if(frame==1)c.R(3,2,24,2,Hex("744DA6"));return c.End(32);}

}
