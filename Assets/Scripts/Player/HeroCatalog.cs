using UnityEngine;
public sealed class HeroDefinition {
 public readonly string Id,Name,Role,Skill,Description;
 public readonly int Health; public readonly float Speed,Jump,Cooldown; public readonly Color Accent;
 public HeroDefinition(string id,string name,string role,int hp,float speed,float jump,string skill,float cooldown,string desc,Color accent){Id=id;Name=name;Role=role;Health=hp;Speed=speed;Jump=jump;Skill=skill;Cooldown=cooldown;Description=desc;Accent=accent;}
}
public static class HeroCatalog {
 public static readonly HeroDefinition[] All={
  new HeroDefinition("Explorer","ATLAS","Thám hiểm",4,5.3f,12.6f,"Lướt nhanh",4,"Lướt ngang nhanh, kể cả trên không.",new Color(1,.72f,.29f)),
  new HeroDefinition("Guardian","BRAM","Hộ vệ",6,4.7f,12.7f,"Khiên bảo vệ",8,"Chặn một lần sát thương trong 4 giây.",new Color(.63f,.78f,1)),
  new HeroDefinition("Mystic","LYRA","Pháp sư",3,5.1f,13.5f,"Nhảy trên không",5,"Bật cao thêm khi đang ở trên không.",new Color(.8f,.53f,1)),
  new HeroDefinition("Scout","NOVA","Trinh sát",3,6.5f,12.8f,"Lượn",6,"Giảm trọng lực trong 1,7 giây.",new Color(.4f,1,.68f))
 };
}

