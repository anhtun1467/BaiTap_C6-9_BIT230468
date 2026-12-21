using UnityEngine;
using System;
public static partial class LumenArt {
 public static Sprite Fern(int seed){var c=new Canvas(32,32);var r=new System.Random(seed);var dark=Hex("1E5656");var mid=Hex("429B76");var light=Hex("91D5A0");c.Line(16,0,16,24,1,dark);for(int j=0;j<6;j++){int y=4+j*4;int w=10-j;for(int side=-1;side<=1;side+=2){int x=16+side*w;c.Line(16,y,x,y+5,1,mid);c.E(x,y+5,3,2,mid);c.P(x,y+6,light);}}c.E(16,26,3,3,light);return c.End();}
 public static Sprite Bloom(int seed){var c=new Canvas(32,32);var r=new System.Random(seed);var stem=Hex("357A70");var leaf=Hex("69C3A4");var bloom=Hex("BFEBC2");c.Line(16,0,16,17,1,stem);c.Line(16,6,8,12,1,stem);c.E(7,12,4,2,leaf);c.Line(16,10,23,15,1,stem);c.E(24,15,4,2,leaf);c.E(16,20,5,4,Hex("BD81B5"));c.E(12,22,3,3,Hex("CFA5D5"));c.E(20,22,3,3,Hex("CFA5D5"));c.E(16,25,3,3,Hex("D7BCDC"));c.E(16,22,2,2,bloom);return c.End();}
 public static Sprite Glow(){var c=new Canvas(24,24);for(int y=0;y<24;y++)for(int x=0;x<24;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(11.5f,11.5f));if(d<11)c.P(x,y,new Color32(102,237,188,(byte)(Mathf.Pow(1-d/11f,2)*145)));}return c.End(32);}
}
