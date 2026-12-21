using UnityEngine;
using UnityEngine.SceneManagement;

// This component owns the presentation of its scene. Only the active scene draws.
[DisallowMultipleComponent]
public sealed class DreamJumbSceneView : MonoBehaviour {
 [SerializeField] Color accent = new Color(.44f, .96f, .81f, 1f);
 public Color Accent => accent;

 void OnGUI() {
  if (gameObject.scene == SceneManager.GetActiveScene())
   LumenGame.DrawActiveView(this);
 }
}
