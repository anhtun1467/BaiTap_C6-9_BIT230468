using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 AudioSource musicSource,effectSource;Dictionary<string,AudioClip> soundBank=new Dictionary<string,AudioClip>();
 void InitAudio(){musicSource=gameObject.AddComponent<AudioSource>();effectSource=gameObject.AddComponent<AudioSource>();musicSource.loop=true;musicSource.playOnAwake=false;musicSource.spatialBlend=0;effectSource.spatialBlend=0;
 musicSource.clip=MakeMusic();musicSource.Play();soundBank["gem"]=Tone("gem",660,.16f,true);soundBank["jump"]=Tone("jump",260,.13f,true);soundBank["hurt"]=Tone("hurt",185,.23f,false);soundBank["skill"]=Tone("skill",410,.24f,true);soundBank["shield"]=Tone("shield",320,.17f,true);soundBank["checkpoint"]=Tone("checkpoint",520,.3f,true);soundBank["win"]=Tone("win",880,.38f,true);ApplyAudioVolumes();}
 AudioClip Tone(string name,float freq,float secs,bool rise){int rate=22050,len=(int)(rate*secs);float[] a=new float[len];for(int i=0;i<len;i++){float t=i/(float)rate,v=i/(float)len;float f=freq*(rise?1+v*.6f:1-v*.6f);a[i]=Mathf.Sin(2*Mathf.PI*f*t)*Mathf.Pow(1-v,2)*.28f;}var clip=AudioClip.Create(name,len,1,rate,false);clip.SetData(a,0);return clip;}
 AudioClip MakeMusic(){int rate=22050;float length=12;int len=(int)(rate*length);float[] a=new float[len];float[] notes={130.81f,164.81f,196f,261.63f,146.83f,174.61f,220f,293.66f,130.81f,164.81f,196f,261.63f,110f,130.81f,164.81f,220f};for(int i=0;i<len;i++){float t=i/(float)rate;int step=(int)(t/.75f)%notes.Length;float n=notes[step];float u=(t%.75f)/.75f;float env=Mathf.Sin(Mathf.PI*u);a[i]=(Mathf.Sin(2*Mathf.PI*n*t)*.055f+Mathf.Sin(2*Mathf.PI*n*2*t)*.018f)*env;}var c=AudioClip.Create("Lumen original ambient",len,1,rate,false);c.SetData(a,0);return c;}
 void ApplyAudioVolumes(){if(musicSource)musicSource.volume=musicVolume;if(effectSource)effectSource.volume=sfxVolume;}
 void PlayEffect(string key){if(effectSource&&soundBank.TryGetValue(key,out var clip))effectSource.PlayOneShot(clip);}
}
