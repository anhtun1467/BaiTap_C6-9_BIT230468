using UnityEngine;
public partial class LumenGame {
 float masterVolume=1,musicVolume=.55f,sfxVolume=.8f;int visualQuality=2,fpsLimit=60;bool fullscreen;
 void LoadSettings(){masterVolume=PlayerPrefs.GetFloat("Lumen.Master",1);musicVolume=PlayerPrefs.GetFloat("Lumen.Music",.55f);sfxVolume=PlayerPrefs.GetFloat("Lumen.Sfx",.8f);visualQuality=Mathf.Clamp(PlayerPrefs.GetInt("Lumen.Quality",2),0,2);fpsLimit=PlayerPrefs.GetInt("Lumen.FPS",60);fullscreen=Screen.fullScreen;LoadControlSettings();ApplySettings();}
 void ApplySettings(){AudioListener.volume=masterVolume;Application.targetFrameRate=fpsLimit;QualitySettings.vSyncCount=0;QualitySettings.antiAliasing=visualQuality==2?4:0;ApplyAudioVolumes();ApplyGraphics();}
 void ApplyGraphics(){for(int i=0;i<motes.Count;i++)if(motes[i])motes[i].gameObject.SetActive(visualQuality==2||(visualQuality==1&&i%3==0));for(int i=0;i<layerRenderers.Count;i++)if(layerRenderers[i])layerRenderers[i].enabled=visualQuality>0||i/ViewportRules.TileCount==0;}
 void StoreSettings(){PlayerPrefs.SetFloat("Lumen.Master",masterVolume);PlayerPrefs.SetFloat("Lumen.Music",musicVolume);PlayerPrefs.SetFloat("Lumen.Sfx",sfxVolume);PlayerPrefs.SetInt("Lumen.Quality",visualQuality);PlayerPrefs.SetInt("Lumen.FPS",fpsLimit);StoreControlSettings();PlayerPrefs.Save();ApplySettings();}
}

