using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class LumenGame {
 static LumenGame instance;
 static readonly string[] PageScenes = {
  "Home", "Maps", "Stages", "Characters", "Settings", "Controls", "Pause", "Result"
 };
 Scene presentationScene;
 Scene gameplayScene;
 bool loadingPresentation;
 string requestedPresentation;
 int pendingStage;
 Action initializeStage;

 void QueueStage(int number, Action initialize) {
  pendingStage = number;
  initializeStage = initialize;
 }

 public static string PageScenePath(int page) => "Assets/Scenes/UI/" + PageScenes[page] + ".unity";
 public static string StageScenePath(int number) => $"Assets/Scenes/Stages/Stage_{number:00}.unity";
 public static int PageSceneCount => PageScenes.Length;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
 static void ResetSceneBootstrap() => instance = null;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void BootstrapScene() {
  if (!instance) new GameObject("DreamJumb Session").AddComponent<LumenGame>();
 }

 int ConfigureSceneEntry(Scene scene) {
  for (int i = 0; i < PageScenes.Length; i++) {
   if (scene.path != PageScenePath(i)) continue;
   menuPage = (MenuPage)i;
   paused = menuPage == MenuPage.Pause;
   started = paused;
   return 1;
  }
  for (int i = 1; i <= MapCatalog.All.Length; i++) {
   if (scene.path != StageScenePath(i)) continue;
   started = true;
   return i;
  }
  return 1;
 }

 string DesiredScenePath() {
  if (pendingStage != 0) return StageScenePath(pendingStage);
  return started && !paused && !lost && !won ? StageScenePath(stage) : PageScenePath((int)menuPage);
 }

 void SyncPresentation() {
  string path = DesiredScenePath();
  if (loadingPresentation || (requestedPresentation == path && initializeStage == null)) return;
  requestedPresentation = path;
  loadingPresentation = true;
  StartCoroutine(LoadPresentationSafely(path));
 }

 IEnumerator LoadPresentationSafely(string path) {
  // Leave the fade-out frame before asking Unity to integrate a scene.
  yield return null;
  using var steps = LoadPresentation(path);
  while (true) {
   object next;
   try {
    if (!steps.MoveNext()) break;
    next = steps.Current;
   } catch (System.Exception error) {
    RecoverPresentation(error);
    yield break;
   }
   yield return next;
  }
  loadingPresentation = false;
 }

 void RecoverPresentation(System.Exception error) {
  Debug.LogException(error);
  loadingPresentation = false;
  sceneAction = null;
  pendingStage = 0;
  initializeStage = null;
  navigationMessage = "Không mở được màn chơi. Bạn có thể thử lại.";
  navigationMessageUntil = Time.unscaledTime + 6f;
  var home = SceneManager.GetSceneByPath(PageScenePath((int)MenuPage.Home));
  if (home.isLoaded) {
   started = paused = won = lost = false;
   menuPage = MenuPage.Home;
   presentationScene = home;
   SceneManager.SetActiveScene(home);
  } else {
   started = paused = won = lost = false;
   ConfigureSceneEntry(SceneManager.GetActiveScene());
  }
  requestedPresentation = SceneManager.GetActiveScene().path;
 }
 System.Collections.Generic.IEnumerator<object> LoadPresentation(string path) {
  // Keep the paused world resident while the pause, settings or result scene is active.
  string worldPath = pendingStage != 0 ? StageScenePath(pendingStage) : started ? StageScenePath(stage) : null;
  if (worldPath != null && worldPath != path) {
   var world = SceneManager.GetSceneByPath(worldPath);
   int worldIndex = SceneUtility.GetBuildIndexByScenePath(worldPath);
   if (!world.isLoaded && worldIndex >= 0)
    yield return SceneManager.LoadSceneAsync(worldPath, LoadSceneMode.Additive);
  }
  var next = SceneManager.GetSceneByPath(path);
  int sceneIndex = SceneUtility.GetBuildIndexByScenePath(path);
  if (!next.isLoaded && sceneIndex >= 0) {
   yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
   next = SceneManager.GetSceneByPath(path);
  }
  if (!next.isLoaded) {
   throw new System.InvalidOperationException($"DreamJumb scene could not be loaded: {path}");
  }

  var previousPresentation = presentationScene;
  var previousWorld = gameplayScene;
  gameplayScene = worldPath == null ? default : SceneManager.GetSceneByPath(worldPath);
  presentationScene = next;
  if (SceneManager.GetActiveScene() != next && !SceneManager.SetActiveScene(next))
   throw new System.InvalidOperationException($"Cannot activate {path}");

  if (initializeStage != null) {
   // Build the level after the stage is active so Unity creates its objects in the owning scene.
   var initialize = initializeStage;
   initializeStage = null;
   pendingStage = 0;
   initialize();
  }

  // The previous world can stay resident while a pause or result screen is active.
  var owner = gameplayScene.isLoaded ? gameplayScene : next;
  if (level && level.scene != owner) SceneManager.MoveGameObjectToScene(level, owner);

  if (previousPresentation.isLoaded && previousPresentation != next && previousPresentation != gameplayScene)
   yield return SceneManager.UnloadSceneAsync(previousPresentation);
  if (previousWorld != previousPresentation && previousWorld.isLoaded && previousWorld != next && previousWorld != gameplayScene)
   yield return SceneManager.UnloadSceneAsync(previousWorld);
  loadingPresentation = false;
 }
}
