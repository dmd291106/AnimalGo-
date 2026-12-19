
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string homeScene = "Home";

    private void Start()
    {
        Application.targetFrameRate = 60;
        Time.timeScale = 1f;

        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.LoadScene(homeScene);
        }
        else
        {
            Debug.LogWarning(
                "[BootstrapManager] LoadingManager not found!"
            );

            SceneManager.LoadScene(homeScene);
        }
    }
}
