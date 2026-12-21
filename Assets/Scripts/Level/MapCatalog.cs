using UnityEngine;
public sealed class MapDefinition{
 public readonly string Name,Zone,Description;public readonly float Width,Checkpoint;
 public readonly Rect[] Floors,Ledges;public readonly Vector2[] Platforms,Ladders,Enemies,Gems;public readonly float[] Spikes;public readonly Color Color;
 public MapDefinition(string name,string zone,string desc,float width,float cp,Rect[] floor,Rect[] ledge,Vector2[] moving,Vector2[] ladders,Vector2[] enemies,Vector2[] gems,float[] spikes,Color color){Name=name;Zone=zone;Description=desc;Width=width;Checkpoint=cp;Floors=floor;Ledges=ledge;Platforms=moving;Ladders=ladders;Enemies=enemies;Gems=gems;Spikes=spikes;Color=color;}
}
public static class MapCatalog{
 static Rect R(float x,float w,float y=0,float h=1)=>new Rect(x,y,w,h);
 static Vector2 P(float x,float y)=>new Vector2(x,y);
 public const int StagesPerRegion=3; public const int RegionCount=3; public static readonly int[] ArtIndices={1,2,7,3,4,8,5,6,9}; public static readonly MapDefinition[] BaseMaps={
 new MapDefinition("Lối đi rừng rêu","01 / HANG XANH","Đường đi dễ, làm quen cầu di động.",49,27,
  new[]{R(0,9),R(10.4f,6),R(17.6f,7.4f),R(26,8),R(35.4f,13.6f)},
  new[]{R(4,3,2.5f,.7f),R(12,3,3,.7f),R(18.4f,3,2.2f,.7f),R(28,4,3.1f,.6f),R(40.4f,4,3.2f,.7f)},
  new[]{P(9.7f,2.1f),P(25.4f,2.3f),P(34.7f,2.1f)},new[]{P(13,2.7f),P(29,2.8f),P(42,3f)},new[]{P(7,1.4f),P(19.5f,1.4f),P(31,1.4f),P(45,1.4f)},new[]{P(5.2f,3.5f),P(13.4f,4.1f),P(19.6f,3.2f),P(30,4.1f),P(42,4.4f)},new float[]{14.8f,37.8f},new Color(.92f,1,.92f)),
 new MapDefinition("Hầm mỏ hổ phách","02 / HẦM VÀNG","Leo thang, vượt bục và tránh gai trong mỏ.",53,29,
  new[]{R(0,7),R(8.4f,8),R(18,8),R(27.6f,8),R(37.3f,6),R(45,8)},
  new[]{R(3,3,2.2f,.6f),R(10,4,2.8f,.65f),R(20,3,3.3f,.6f),R(29,5,2.4f,.5f),R(39,3,3,.7f),R(47,4,2.6f,.5f)},
  new[]{P(7.7f,1.8f),P(26.8f,2.5f),P(44.2f,2.2f)},new[]{P(11,2.45f),P(21,3f),P(40,2.8f)},new[]{P(5,1.4f),P(12,1.4f),P(23,1.4f),P(33,1.4f),P(48,1.4f)},new[]{P(4,3.2f),P(12,3.8f),P(21,4.25f),P(31,3.2f),P(49,3.5f)},new float[]{10,24,34,41,50},new Color(1,.82f,.49f)),
 new MapDefinition("Hang ngọc lục bảo","03 / RỪNG SÂU","Cầu nâng và lối đi trên cao.",58,31,
  new[]{R(0,8),R(9.7f,7),R(18.5f,7),R(27.2f,8),R(37,9),R(47.8f,10.2f)},
  new[]{R(3,3.4f,2.5f,.6f),R(12,3.2f,3.1f,.6f),R(20,3,2.7f,.55f),R(29,4.1f,3.3f,.5f),R(39,4,2.7f,.6f),R(50,3.5f,3.1f,.65f)},
  new[]{P(8.8f,2.2f),P(17.6f,2.3f),P(26.4f,2.4f),P(36.2f,2.1f),P(46.8f,2.8f)},new[]{P(4,2.6f),P(13,2.7f),P(21,2.2f),P(30,3f),P(40,2.3f),P(51,2.8f)},new[]{P(6,1.4f),P(14,1.4f),P(22,1.4f),P(32,1.4f),P(43,1.4f),P(54,1.4f)},new[]{P(4.5f,3.7f),P(13,4.1f),P(21,3.8f),P(31,4.2f),P(41,3.8f),P(51,4.2f)},new float[]{7,15,24,34,44,56},new Color(.64f,1,.74f)),
 new MapDefinition("Khe núi băng","04 / VỰC BĂNG","Vượt vực rộng và các bậc băng lơ lửng.",57,30,
  new[]{R(0,8),R(9.8f,5),R(16.7f,6),R(24.6f,10),R(36.5f,6),R(44.3f,5),R(51.3f,5.7f)},
  new[]{R(4,2.5f,2.8f,.5f),R(11,3,2.4f,.6f),R(18,3.5f,3.3f,.5f),R(27,4,2.9f,.6f),R(38,3,3.2f,.5f),R(46,3,2.5f,.7f)},
  new[]{P(8.8f,1.9f),P(15.7f,2.4f),P(35.5f,1.9f),P(50.3f,2.4f)},new[]{P(12,2.1f),P(19,2.9f),P(28,2.5f),P(39,2.7f)},new[]{P(5,1.4f),P(12,1.4f),P(20,1.4f),P(32,1.4f),P(40,1.4f),P(54,1.4f)},new[]{P(5,3.8f),P(12,3.5f),P(19,4.1f),P(29,4),P(39,4),P(47,3.5f)},new float[]{13,21,33,47},new Color(.66f,.87f,1)),
 new MapDefinition("Tàn tích dung nham","05 / TÀN TÍCH LỬA","Cầu lửa, cạm bẫy và quái tuần tra.",60,32,
  new[]{R(0,7),R(8.8f,6),R(16.7f,7),R(25.5f,9),R(36.3f,8),R(46,6),R(53.7f,6.3f)},
  new[]{R(3,3,2.6f,.55f),R(11,2.7f,3.1f,.6f),R(19,3.5f,2.5f,.6f),R(28,4,3.5f,.6f),R(39,4,2.7f,.6f),R(48,3,3.1f,.6f),R(56,3,2.3f,.6f)},
  new[]{P(7.9f,2.2f),P(15.8f,1.8f),P(24.7f,2.5f),P(35.4f,2.2f),P(45.1f,2.1f),P(52.8f,2.3f)},new[]{P(12,2.7f),P(30,3.1f),P(40,2.3f),P(49,2.7f)},new[]{P(5,1.4f),P(12,1.4f),P(20,1.4f),P(29,1.4f),P(41,1.4f),P(49,1.4f),P(56,1.4f)},new[]{P(4,3.7f),P(12,4.1f),P(21,3.5f),P(30,4.5f),P(41,3.8f),P(49,4.1f)},new float[]{6,13.8f,22,27,34,38,43,50,58},new Color(1,.58f,.50f)),
 new MapDefinition("Lò rèn băng lửa","06 / VỰC NÓNG LẠNH","Vượt các bậc cao, cầu di động và gai.",65,35,
  new[]{R(0,8),R(9.9f,6),R(17.8f,8),R(27.7f,8),R(37.6f,7),R(46.5f,8),R(56.4f,8.6f)},
  new[]{R(4,3,2.7f,.6f),R(11,3.8f,3.3f,.6f),R(19,4.3f,2.7f,.6f),R(29,4,3.4f,.6f),R(39,4,3.1f,.55f),R(49,3.4f,3.5f,.5f),R(59,4,2.6f,.6f)},
  new[]{P(8.9f,2.1f),P(16.8f,2.5f),P(26.7f,2.1f),P(36.7f,2.6f),P(45.6f,2.2f),P(55.4f,2.4f)},new[]{P(5,2.5f),P(12,2.9f),P(20,2.4f),P(30,3f),P(40,2.6f),P(50,3f),P(60,2.2f)},new[]{P(5,1.4f),P(13,1.4f),P(22,1.4f),P(31,1.4f),P(41,1.4f),P(50,1.4f),P(61,1.4f)},new[]{P(5,3.8f),P(12,4.4f),P(20,3.8f),P(30,4.5f),P(40,4.1f),P(50,4.5f),P(60,3.7f)},new float[]{7,14,24,32,34,43,52,63},new Color(.95f,.65f,.62f)),
 new MapDefinition("Khu rừng ánh trăng","07 / VƯỜN TÍM","Các tầng cao và tinh thể trên cành cây.",63,34,
  new[]{R(0,10),R(11.6f,6),R(19.3f,7),R(28,10),R(39.7f,6),R(47.5f,7),R(56.3f,6.7f)},
  new[]{R(4,4,2.4f,.5f),R(12,3,3.3f,.6f),R(19.8f,4,2.5f,.6f),R(29,3.5f,3.4f,.6f),R(34,3.5f,4.5f,.5f),R(41,3,3.1f,.6f),R(49,4,2.3f,.7f),R(58,3,3.4f,.6f)},
  new[]{P(10.8f,2.5f),P(27.2f,2.2f),P(38.9f,2.6f),P(46.6f,2.2f),P(55.4f,2.6f)},new[]{P(13,3f),P(21,2.1f),P(30,3f),P(35,4.2f),P(42,2.8f),P(59,3f)},new[]{P(7,1.4f),P(15,1.4f),P(23,1.4f),P(32,1.4f),P(43,1.4f),P(51,1.4f),P(60,1.4f)},new[]{P(6,3.4f),P(13,4.2f),P(21,3.4f),P(30,4.3f),P(35,5.4f),P(42,4),P(50,3.4f),P(59,4.3f)},new float[]{9,16,25,29,37,44,53,61},new Color(.83f,.66f,1)),
 new MapDefinition("Thành trì hắc diện","08 / THÀNH TRÌ","Thử thách cuối cùng, đòi hỏi nhảy chính xác.",66,36,
  new[]{R(0,7),R(8.8f,6),R(16.7f,6),R(24.6f,7),R(33.5f,9),R(44.2f,5),R(51,6),R(58.9f,7.1f)},
  new[]{R(3,3,3,.5f),R(10,3,2.4f,.55f),R(18,3.6f,3.1f,.6f),R(26,4,2.6f,.6f),R(34,3.4f,3.4f,.6f),R(39,3,4.2f,.6f),R(46,2.6f,3.3f,.6f),R(52,4,2.7f,.5f),R(60,4,3.1f,.6f)},
  new[]{P(7.9f,2.2f),P(15.8f,2.5f),P(23.6f,2.3f),P(32.6f,2.3f),P(43.4f,2.5f),P(50.1f,2.3f),P(58,2.4f)},new[]{P(4,2.7f),P(19,2.8f),P(27,2.2f),P(35,3f),P(40,4f),P(47,3f),P(62,2.8f)},new[]{P(5,1.4f),P(12,1.4f),P(20,1.4f),P(28,1.4f),P(39,1.4f),P(47,1.4f),P(54,1.4f),P(62,1.4f)},new[]{P(4,4),P(11,3.4f),P(19,4.1f),P(28,3.5f),P(35,4.4f),P(40,5.2f),P(47,4.2f),P(54,3.7f),P(62,4.1f)},new float[]{6,10,14,21,30,34,41,48,55,60,64},new Color(.65f,.72f,.82f)),
 new MapDefinition("Thánh điện tinh tú","09 / ĐỈNH VỰC","Màn cuối với nhiều tầng và cầu di động.",72,38,
  new[]{R(0,9),R(10.9f,7),R(19.8f,8.2f),R(29.9f,10),R(41.8f,8.2f),R(51.9f,8.1f),R(61.9f,10.1f)},
  new[]{R(4,4,2.6f,.5f),R(12,4,3.2f,.6f),R(22,4,2.9f,.6f),R(32,4.5f,3.5f,.5f),R(36.9f,2.6f,4.5f,.5f),R(44,4,3.2f,.6f),R(54,4,3.6f,.5f),R(64,5,3,.65f)},
  new[]{P(9.9f,2.3f),P(18.8f,2.6f),P(28.9f,2.5f),P(40.8f,2.2f),P(50.9f,2.7f),P(60.9f,2.3f)},new[]{P(5,2.2f),P(13,2.8f),P(23,2.5f),P(33,3.1f),P(38,4f),P(45,2.8f),P(55,3f),P(65,2.7f)},new[]{P(6,1.4f),P(14,1.4f),P(24,1.4f),P(34,1.4f),P(46,1.4f),P(56,1.4f),P(67,1.4f)},new[]{P(6,3.6f),P(14,4.3f),P(24,4.1f),P(34,4.5f),P(38,5.45f),P(46,4.3f),P(56,4.7f),P(66,4.15f)},new float[]{8,16,26,31,39,43,48,53,58,63,70},new Color(.73f,.83f,1))
 };
 public static readonly MapDefinition[] All=ExpandCampaign();
 static MapDefinition[] ExpandCampaign(){
  var maps=new MapDefinition[BaseMaps.Length];
  for(int i=0;i<maps.Length;i++)maps[i]=Extend(BaseMaps[i],i);
  return maps;
 }
 static MapDefinition Extend(MapDefinition map,int index){
  var floors=new System.Collections.Generic.List<Rect>(map.Floors);
  var ledges=new System.Collections.Generic.List<Rect>(map.Ledges);
  var moving=new System.Collections.Generic.List<Vector2>(map.Platforms);
  var ladders=new System.Collections.Generic.List<Vector2>(map.Ladders);
  var enemies=new System.Collections.Generic.List<Vector2>(map.Enemies);
  var gems=new System.Collections.Generic.List<Vector2>(map.Gems);
  var spikes=new System.Collections.Generic.List<float>(map.Spikes);
  float x=map.Width,checkpoint=map.Width+3;
  // Three distinct sections: safe landing, vertical exploration, and final gauntlet.
  for(int section=0;section<3;section++){
   float landing=9+((index+section)%3),gap=1.35f+.12f*(index/3);
   floors.Add(R(x,landing));
   float height=2.25f+.25f*((index+section)%4);
   ledges.Add(R(x+3,3.8f,height,.6f));ladders.Add(P(x+4,height-.3f));gems.Add(P(x+5,height+1.02f));
   if(section>0){enemies.Add(P(x+1.8f,1.4f));spikes.Add(x+landing-2);}
   x+=landing;moving.Add(P(x+gap*.5f,1.85f+.15f*(section%2)));x+=gap;
   float span=8+((index*2+section)%4);
   floors.Add(R(x,span));enemies.Add(P(x+3,1.4f));
   float upper=2.45f+.2f*((index+section+1)%4);
   ledges.Add(R(x+2,3.5f,upper,.6f));ladders.Add(P(x+3.5f,upper-.2f));gems.Add(P(x+4,upper+1.02f));
   if(index>1||section>0)spikes.Add(x+span-2);
   x+=span;
   if(section<2){moving.Add(P(x+gap*.5f,2.05f));x+=gap;}
  }
  floors.Add(R(x,6));x+=6;
  return new MapDefinition(map.Name,map.Zone,map.Description,x,checkpoint,floors.ToArray(),ledges.ToArray(),moving.ToArray(),ladders.ToArray(),enemies.ToArray(),gems.ToArray(),spikes.ToArray(),map.Color);
 }}




