using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scrapfall.Gameplay
{
    // Loads a scene by name. Load() is called from Button OnClick.
    // The scene must be in the build scene list.
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string sceneName = "Lobby";

        public void Load()
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
