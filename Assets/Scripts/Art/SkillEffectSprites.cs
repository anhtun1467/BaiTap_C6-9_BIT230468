using UnityEngine;
using System;
public static partial class LumenArt{
 public static Sprite SkillRing(){var c=new Canvas(64,64);for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f));if(d>=26&&d<=30)c.P(x,y,new Color32(185,245,255,(byte)(d>=28?190:90)));else if(d>=21&&d<26)c.P(x,y,new Color32(120,210,255,25));}return c.End(32);}
 public static Sprite Spark(){var c=new Canvas(12,12);Color32 dark=Hex("9AE9D2"),light=Hex("F5FFF1");c.R(5,1,2,10,dark);c.R(1,5,10,2,dark);c.R(4,4,4,4,light);return c.End(32);}
}
