using UnityEngine;
using System;
public static partial class LumenArt {
 public static Sprite Background(int layer,int seed){
  int id=seed-53-layer*9;var r=new System.Random(seed*31+49);var c=new Canvas(480,270);
  string[][] pal={
   new[]{"182A31","46674D","9CB985","526C45","304D3F","193B33","607D50","B4CE87"},
   new[]{"241C29","76513D","DFA86C","8A6540","553A31","32272C","BD9254","F2CB88"},
   new[]{"132339","395C7A","9BD1E4","52788C","314957","18313E","77A6B4","CCEDF4"},
   new[]{"2D192C","783E3C","E58E60","8F4B38","523136","2F2430","B76E46","FAC37C"},
   new[]{"25213E","655480","C9A5D9","6F6488","423957","25243D","8379AB","E2BFE6"},
   new[]{"152333","4D6478","B6CBD6","566877","354553","202C3B","708A9B","D8E6DB"},
   new[]{"153028","447C58","B3D49A","517B56","285942","153B35","70A065","DBF0AC"},
   new[]{"28323B","6C6662","E3AD80","896861","4D4753","2B303B","BC947D","F5D4B3"},
   new[]{"1B2343","4C5E80","CED9E6","627596","374460","202B48","8FABC5","E7F4DC"}
  };
  var p=pal[Math.Max(0,Math.Min(8,id-1))];Color32 deep=Hex(p[0]),mist=Hex(p[1]),sun=Hex(p[2]),distant=Hex(p[3]),mid=Hex(p[4]),near=Hex(p[5]),leaf=Hex(p[6]),rim=Hex(p[7]);
  if(layer==0){
   for(int y=0;y<270;y++)for(int x=0;x<480;x++){float gx=(x-245)/240f,gy=(y-170)/190f;float light=Mathf.Clamp01(1-(gx*gx+gy*gy));float noise=Mathf.PerlinNoise(x*.036f,y*.035f)*.06f;var color=Color32.Lerp(deep,mist,Mathf.Clamp01(y/310f+light*.42f));color=Color32.Lerp(color,sun,light*.50f+noise);c.P(x,y,color);}
   // Soft shafts of light, painted into the opaque far layer.
   for(int beam=0;beam<5;beam++){int start=70+beam*78+r.Next(-20,20);for(int y=26;y<270;y++){int xx=start+(270-y)/4;int width=4+(270-y)/15;for(int x=xx-width;x<=xx+width;x++)if(x>=0&&x<480){float v=(1-Math.Abs(x-xx)/(float)(width+1))*.10f*(y/270f);c.P(x,y,Color32.Lerp(c.pixels[x+y*480],rim,v));}}}
   for(int i=0;i<13;i++){int x=i*42-20+r.Next(-16,16),top=r.Next(110,241),w=r.Next(6,18);for(int y=0;y<top;y++){int xx=x+(int)(Math.Sin(y*.018+i)*9);int rw=Math.Max(2,w-y*w/(top+20));c.R(xx-rw,y,rw*2,1,distant);if(y%3==0)c.P(xx-rw+1,y,Color32.Lerp(distant,mist,.35f));}
    for(int j=0;j<4;j++){int yy=top-j*19;int side=j%2==0?-1:1;int end=x+side*r.Next(18,45);c.Line(x,yy-20,end,yy+9,3,distant);c.E(end,yy+9,r.Next(13,29),r.Next(5,13),distant);}
   }
   for(int x=0;x<480;x++){int floor=17+(int)(17*Mathf.PerlinNoise(x*.022f,seed));c.R(x,0,1,floor,distant);}
  }else{
   Color32 bark=layer==1?mid:near,highlight=Color32.Lerp(bark,leaf,layer==1?.29f:.22f),shade=Color32.Lerp(bark,deep,.55f);
   int count=layer==1?9:5;
   for(int i=0;i<count;i++){int x=i*480/count+r.Next(-20,21),height=r.Next(154,265),w=r.Next(8,layer==1?17:25),bend=r.Next(-39,40);
    for(int y=0;y<height;y++){float f=y/(float)height;int xx=x+(int)(Math.Sin(f*2.4)*bend),ww=Math.Max(3,(int)(w*(1-f*.75f)));c.R(xx-ww,y,ww*2+1,1,bark);c.R(xx-ww,y,2,1,highlight);c.P(xx+ww,y,shade);if(y%3==0&&ww>5){c.P(xx-ww+4,y,highlight);c.P(xx+ww-3,y,shade);}}
    for(int root=0;root<3;root++)c.Line(x,24,x+(root-1)*r.Next(15,32),0,Math.Max(3,w/3),bark);
    for(int b=0;b<6;b++){int y=height*2/5+b*height/11;int xx=x+(int)(Math.Sin(y/(float)height*2.4)*bend);int side=b%2==0?-1:1,ex=xx+side*r.Next(28,61),ey=y+r.Next(13,39);c.Line(xx,y,ex,ey,Math.Max(2,w/3),bark);c.Line(xx,y+1,ex,ey+1,1,highlight);c.Line(ex,ey,ex+side*r.Next(8,25),ey+r.Next(8,25),2,bark);
     for(int k=0;k<19;k++){int lx=ex+r.Next(-29,30),ly=ey+r.Next(-14,21),rx=r.Next(6,16),ry=r.Next(3,8);c.E(lx,ly,rx,ry,k%4==0?highlight:bark);if(k%3==0)c.Line(lx-rx/2,ly+2,lx+rx/2,ly+2,1,Color32.Lerp(highlight,leaf,.24f));}
     if(layer==2&&b%2==0){int v=ex,vy=ey-3;for(int j=0;j<r.Next(14,43);j++){int vx=v+(int)(Math.Sin(j*.18)*3);c.P(vx,vy-j,highlight);if(j%6==0)c.E(vx+(j%2==0?2:-2),vy-j,2,1,bark);}}
    }
   }
   for(int x=0;x<480;x++){int y=8+(int)(16*Mathf.PerlinNoise(x*.04f,seed));c.R(x,0,1,y,bark);}
   if(layer==2)for(int i=0;i<30;i++){int x=r.Next(480),h=r.Next(7,31);for(int y=0;y<h;y++){int w=(h-y)/4+1;c.R(x-w,269-y,w*2,1,near);}}
  }
  return c.End(32);
 }
}
