using UnityEngine;
using System;
public static partial class LumenArt {
 public static Sprite Ground(int seed,bool moving=false){
  var r=new System.Random(seed);var c=new Canvas(32,32);Color32 deep=Hex(moving?"322E42":"242A31"),earth=Hex(moving?"685346":"534839"),stone=Hex(moving?"9C7E58":"716455"),hi=Hex(moving?"DBB374":"9C8970"),moss=Hex(moving?"D4A053":"638957"),darkMoss=Hex(moving?"94643B":"365E43"),light=Hex(moving?"FFE2A0":"B6D18B");
  c.R(0,0,32,32,deep);
  for(int y=0;y<27;y+=7){int offset=(y/7%2)*5;for(int x=-offset;x<33;x+=r.Next(9,14)){int w=r.Next(9,15),h=r.Next(4,7);c.R(x+1,y+1,w-2,h,earth);c.R(x+2,y+2,w-4,h-2,stone);c.R(x+2,y+h,w-4,1,hi);c.R(x+w-2,y+1,1,h,deep);for(int j=0;j<8;j++)c.P(x+r.Next(2,w-1),y+r.Next(1,h+1),j%3==0?hi:earth);}}
  for(int i=0;i<60;i++){int x=r.Next(32),y=r.Next(0,26);c.P(x,y,i%5==0?hi:earth);}
  for(int x=0;x<32;x++){int d=3+(int)(5*Mathf.PerlinNoise(x*.23f,seed));c.R(x,32-d,1,d,darkMoss);c.R(x,32-d+2,1,d-2,moss);c.P(x,31,light);if(x%4==0)c.P(x,30,light);if(x%8==0&&!moving)c.R(x,25-r.Next(1,5),1,4,darkMoss);}
  if(moving){c.R(2,2,28,2,hi);c.R(4,4,24,1,deep);c.E(4,12,2,2,hi);c.E(27,12,2,2,hi);}
  return c.End();
 }
}
