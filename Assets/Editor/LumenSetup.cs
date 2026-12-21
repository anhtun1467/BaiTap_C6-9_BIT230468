using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LumenSetup {
 [MenuItem("DreamJumb/Open Home Scene")]
 public static void OpenHome() {
  if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
   EditorSceneManager.OpenScene(LumenGame.PageScenePath(0));
 }

 [MenuItem("DreamJumb/Register Game Scenes")]
 public static void RegisterScenes() {
  var scenes = new List<EditorBuildSettingsScene>();
  for (int i = 0; i < LumenGame.PageSceneCount; i++)
   scenes.Add(new EditorBuildSettingsScene(LumenGame.PageScenePath(i), true));
  for (int i = 1; i <= MapCatalog.All.Length; i++)
   scenes.Add(new EditorBuildSettingsScene(LumenGame.StageScenePath(i), true));
  EditorBuildSettings.scenes = scenes.ToArray();
 }
}
