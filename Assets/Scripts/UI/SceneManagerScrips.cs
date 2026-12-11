using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScrips : MonoBehaviour
{
    [SerializeField] private string targetSceneName;

    public void LoadTargetScene()
    {
        if (string.IsNullOrWhiteSpace(targetSceneName))
        {
            Debug.LogWarning("No hay scena :c");
            return;
        }

        SceneManager.LoadScene(targetSceneName);
    }
}
