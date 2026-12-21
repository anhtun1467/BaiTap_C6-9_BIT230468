using UnityEngine;
using System;
using System.Collections.Generic;
public static partial class LumenArt {
 static Color32 Hex(string h){ColorUtility.TryParseHtmlString("#"+h,out Color c);return c;}
 sealed class Canvas{
  public int w,h; public Texture2D t; public Color32[] pixels;
  public Canvas(int width,int height){w=width;h=height;t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Point;t.wrapMode=TextureWrapMode.Clamp;pixels=new Color32[w*h];}
  public void P(int x,int y,Color32 c){if(x>=0&&x<w&&y>=0&&y<h)pixels[x+y*w]=c;}
  public void R(int x,int y,int a,int b,Color32 c){for(int j=y;j<y+b;j++)for(int i=x;i<x+a;i++)P(i,j,c);}
  public void E(int x,int y,int rx,int ry,Color32 c){for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++)if(i*i/(float)(rx*rx)+j*j/(float)(ry*ry)<=1)P(x+i,y+j,c);}
  public void Line(int x,int y,int ex,int ey,int thick,Color32 c){int steps=Mathf.Max(Mathf.Abs(ex-x),Mathf.Abs(ey-y));for(int i=0;i<=steps;i++){float f=steps==0?0:i/(float)steps;E(Mathf.RoundToInt(Mathf.Lerp(x,ex,f)),Mathf.RoundToInt(Mathf.Lerp(y,ey,f)),thick,thick,c);}}
  public Sprite End(float ppu=32){t.SetPixels32(pixels);t.Apply();return Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),ppu,0,SpriteMeshType.FullRect);}
 }
}
