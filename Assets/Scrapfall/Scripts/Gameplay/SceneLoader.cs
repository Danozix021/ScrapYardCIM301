using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scrapfall.Gameplay
{
    // Hook a Button's OnClick to Load(). The scene must be in the Build Profiles scene list.
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string sceneName = "Lobby";

        public void Load()
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
