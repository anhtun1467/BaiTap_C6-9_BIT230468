using UnityEngine;
using UnityEditor;
using System.IO;
public static class LumenAssetLibrary {
 const string Root="Assets/Resources/Lumen";
 [MenuItem("DreamJumb/Generate Sprite and Prefab Library")]
 public static void Generate(){
  for(int n=1;n<=2;n++)for(int l=0;l<3;l++)Save("Backgrounds/Sector"+n+"_Layer"+l,LumenArt.Background(l,53+l*9+n));
  for(int i=0;i<8;i++)Save("Terrain/Stone_"+i,LumenArt.Ground(100+i,i>=6));
  for(int i=0;i<4;i++)Save("Characters/Hero_Run_"+i,LumenArt.Hero(i,false));
  Save("Characters/Hero_Jump",LumenArt.Hero(0,true));
  for(int i=0;i<2;i++){Save("Enemies/Slime_"+i,LumenArt.Slime(i));Save("Collectibles/Crystal_"+i,LumenArt.Gem(i));}
  Save("World/Spike",LumenArt.Spike());Save("World/Checkpoint_Inactive",LumenArt.Sign(false));Save("World/Checkpoint_Active",LumenArt.Sign(true));Save("World/Portal",LumenArt.Portal());
  Save("Decorations/Fern",LumenArt.Fern(10));Save("Decorations/Bloom",LumenArt.Bloom(20));Save("Effects/Glow",LumenArt.Glow());
  Prefab("Player/Explorer","Characters/Hero_Run_0",10,false,new Vector2(.57f,1.12f),"");
  Prefab("Enemies/CaveCreature","Enemies/Slime_0",5,true,new Vector2(.75f,.5f),"Enemy");
  Prefab("Collectibles/Crystal","Collectibles/Crystal_0",5,true,new Vector2(.42f,.6f),"Gem");
  Prefab("World/Spike","World/Spike",5,true,new Vector2(.86f,.36f),"Hazard");
  Prefab("World/Checkpoint","World/Checkpoint_Inactive",6,true,new Vector2(.8f,1.4f),"Checkpoint");
  Prefab("World/Portal","World/Portal",4,true,new Vector2(1.2f,2.3f),"Exit");
  Prefab("Terrain/MossStone","Terrain/Stone_0",1,false,Vector2.one,"");
  Prefab("Terrain/MovingPlatform","Terrain/Stone_6",3,false,Vector2.one,"");
  AssetDatabase.SaveAssets();AssetDatabase.Refresh();
  Debug.Log("Lumen: exported original sprite library and reusable prefab templates.");
 }
 static void Save(string relative,Sprite sprite){
  string path=Root+"/"+relative+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));
  if(File.Exists(path)){Object.DestroyImmediate(sprite);return;}
  float ppu=sprite.pixelsPerUnit;File.WriteAllBytes(path,sprite.texture.EncodeToPNG());AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=ppu;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.SaveAndReimport();Object.DestroyImmediate(sprite);
 }
 static void Prefab(string relative,string spritePath,int order,bool trigger,Vector2 size,string marker){
  string path="Assets/Prefabs/"+relative+".prefab";if(File.Exists(path))return;Directory.CreateDirectory(Path.GetDirectoryName(path));
  var go=new GameObject(Path.GetFileName(relative));var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/"+spritePath+".png");sr.sortingOrder=order;
  if(relative.StartsWith("Player")){var rb=go.AddComponent<Rigidbody2D>();rb.gravityScale=3;rb.freezeRotation=true;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;go.AddComponent<CapsuleCollider2D>().size=size;}
  else{var box=go.AddComponent<BoxCollider2D>();box.size=size;box.isTrigger=trigger;if(relative.StartsWith("Terrain"))go.layer=8;if(relative.Contains("MovingPlatform")||relative.StartsWith("Enemies"))go.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;}
  if(marker.Length>0)go.AddComponent<LumenMarker>().kind=marker;
  PrefabUtility.SaveAsPrefabAsset(go,path);Object.DestroyImmediate(go);
 }
}

