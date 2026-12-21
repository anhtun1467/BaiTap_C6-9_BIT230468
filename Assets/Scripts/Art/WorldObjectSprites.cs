using UnityEngine;
using System;
public static partial class LumenArt {
 public static Sprite Spike(){var c=new Canvas(32,16);for(int k=0;k<3;k++)for(int y=0;y<15;y++){int w=(15-y)/3;c.R(5+k*10-w,y,w*2+1,1,Hex("B85C63"));c.P(5+k*10-w,y,Hex("F4A38D"));}return c.End(32);}
 public static Sprite Sign(bool active){var c=new Canvas(32,48);c.R(7,0,4,46,Hex("6C5B50"));c.R(8,0,1,46,Hex("C7AC78"));c.R(11,27,17,16,Hex(active?"378C77":"6B6079"));c.R(11,42,17,1,Hex(active?"A6F4B3":"A39CB4"));c.R(14,31,11,3,Hex("D4DFCA"));return c.End(32);}
 public static Sprite Portal(){var c=new Canvas(64,96);for(int y=0;y<96;y++)for(int x=0;x<64;x++){float nx=(x-31.5f)/30,ny=(y-47f)/46,d=nx*nx+ny*ny;if(d<=1){var col=d>.82?Hex("263850"):d>.67?Hex("49A4A1"):d>.5?Hex("A7E8D0"):Color32.Lerp(Hex("1C4358"),Hex("358F9B"),Mathf.PerlinNoise(x*.12f,y*.09f));c.P(x,y,col);}}return c.End(32);}

}
