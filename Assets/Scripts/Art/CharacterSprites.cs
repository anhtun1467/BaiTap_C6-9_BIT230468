using UnityEngine;
using System;
public static partial class LumenArt{
 public static Sprite HeroPose(int character,int frame,int pose){
  var c=new Canvas(32,40);Color32 ink=Hex("172337"),cloth=Hex(character==0?"B76B35":character==1?"5475A0":character==2?"744C9A":"347B5E"),light=Hex(character==0?"F2B75D":character==1?"A0C6EA":character==2?"C7A3ED":"82D7A4"),shade=Hex(character==0?"774830":character==1?"374968":character==2?"48365E":"245948"),skin=Hex("EAC49D"),white=Hex("F2F0C3"),boot=Hex("4D414A");
  int phase=frame%4,bob=(pose==1||pose==0)?phase%2:0;int l=pose==1?new[]{0,3,0,-3}[phase]:pose==4?phase%2*4:0;int r=-l;
  if(pose==2){l=3;r=1;}if(pose==3){l=0;r=4;}if(pose==5){l=1;r=3;}if(pose==6){l=2;r=2;}
  // Cape, scarf or pack behind the body.
  if(character==2){c.Line(10,25+bob,5,12,4,ink);c.Line(10,23+bob,5,14,3,cloth);c.P(5,15,light);}
  if(character==3){c.Line(12,26+bob,3,24+phase%3,2,ink);c.Line(12,26+bob,4,24+phase%3,1,light);}
  c.R(9,5+Math.Max(0,l),6,12,ink);c.R(17,5+Math.Max(0,r),6,12,ink);
  c.R(10,8+Math.Max(0,l),4,8,shade);c.R(18,8+Math.Max(0,r),4,8,shade);
  c.R(8,3+Math.Max(0,l),8,5,ink);c.R(16,3+Math.Max(0,r),8,5,ink);
  c.R(9,4+Math.Max(0,l),6,3,boot);c.R(17,4+Math.Max(0,r),6,3,boot);c.P(14,6+Math.Max(0,l),white);c.P(22,6+Math.Max(0,r),white);
  c.E(16,21+bob,9,9,ink);c.R(9,13+bob,14,15,cloth);c.R(11,15+bob,10,9,light);c.R(9,14+bob,14,3,shade);c.R(15,14+bob,4,3,ink);c.R(16,15+bob,2,1,white);
  if(character==1){c.E(8,23+bob,5,5,ink);c.E(8,23+bob,4,4,cloth);c.E(8,24+bob,2,2,light);c.R(19,17+bob,6,10,shade);}
  else{c.R(5,15+bob,5,11,ink);c.R(6,16+bob,3,9,shade);}
  int armY=pose==4?25:pose==6?23:pose==3?27:19;c.Line(22,23+bob,26,armY,3,ink);c.Line(22,23+bob,26,armY,2,cloth);c.E(26,armY,2,2,skin);
  if(character==1){c.E(25,18,6,8,ink);c.E(25,18,5,7,cloth);c.E(25,18,2,3,light);c.P(25,23,white);}
  if(character==2){c.Line(27,8,27,32,1,ink);c.Line(27,10,27,31,1,shade);c.E(27,34,3,4,light);c.P(27,36,white);}
  c.E(16,32+bob,10,7,ink);c.E(15,32+bob,9,6,cloth);c.E(14,34+bob,7,4,light);
  if(character==2){c.E(14,34+bob,8,5,light);c.R(9,28+bob,13,7,shade);c.R(15,29+bob,10,6,ink);c.R(17,30+bob,7,4,skin);c.R(20,32+bob,2,2,ink);}
  else{c.R(13,27+bob,13,8,ink);c.R(14,28+bob,11,6,Hex("24576C"));c.R(15,32+bob,8,1,Hex("9FE8E3"));c.R(22,29+bob,2,2,Hex("C6FFF3"));c.P(14,36+bob,white);}
  if(character==1){c.R(7,32+bob,3,6,shade);c.R(23,34+bob,4,3,light);}
  if(character==3){c.R(8,28+bob,7,3,shade);c.R(9,28+bob,6,1,light);}
  if(pose==5){c.R(2,17,5,1,light);c.R(0,22,8,1,Color32.Lerp(light,white,.5f));}
  return c.End(32);
 }
 public static Sprite Hero(int frame,bool air)=>HeroPose(0,frame,air?2:1);
}

