using UnityEngine;
using System;
public static partial class LumenArt{
 public static Sprite Mushroom(){var c=new Canvas(48,48);Color32 ink=Hex("27354A"),stem=Hex("A7BFA0"),cap=Hex("A36D9A"),light=Hex("D7ADF1"),dots=Hex("F5E9C9");c.E(24,10,6,11,ink);c.R(20,2,8,18,stem);c.E(24,25,19,11,ink);c.E(24,27,18,10,cap);c.E(21,30,14,7,light);c.R(9,24,30,3,ink);c.E(15,31,3,2,dots);c.E(28,34,3,2,dots);c.E(35,28,2,2,dots);return c.End(32);}
 public static Sprite CrystalCluster(){var c=new Canvas(48,52);Color32 dark=Hex("1F536C"),mid=Hex("429DAA"),light=Hex("AEE9E5"),white=Hex("EAFDF0");for(int j=0;j<3;j++){int x=10+j*12,h=j==1?46:28+j*4,start=5;int half=j==1?7:5;for(int y=start;y<h;y++){int w=y>h-9?Math.Max(1,(h-y)*half/9):half;for(int k=-w;k<=w;k++)c.P(x+k,y,k<0?mid:k==0?light:dark);c.P(x-w,y,light);if(y%5==0)c.P(x-w+1,y,white);} }c.E(24,4,21,4,dark);return c.End(32);}
 public static Sprite Ruin(){var c=new Canvas(48,64);Color32 shade=Hex("2D3747"),dim=Hex("43545E"),hi=Hex("718C8C");for(int y=0;y<54;y+=8){int w=y<9?31:25;c.R(24-w/2,y,w,7,shade);c.R(25-w/2,y+1,w-2,5,dim);c.R(25-w/2,y+6,w-2,1,hi);c.P(24+w/2-2,y+3,shade);}c.R(8,52,32,5,shade);c.R(9,55,30,2,hi);c.R(11,57,26,3,dim);for(int i=0;i<11;i++)c.P(15+i,15+i,hi);return c.End(32);}
}
