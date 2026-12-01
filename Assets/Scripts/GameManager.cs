using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public string nextSceneName;
    [SerializeField]
    private string
   mainMenuSceneName = "MainMenu";
    [SerializeField]
    private string
    resetSceneName = "TransitionScene";
    [SerializeField]
    private string
   gameplaySceneName = "Level1";
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadGame()
    {

        SceneManager.LoadScene(resetSceneName);
        nextSceneName = gameplaySceneName;
    }
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(resetSceneName);
        nextSceneName = mainMenuSceneName;

        // Reset totals before leaving gameplay
        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.ResetCollectibles()
            ;
        }
        SceneManager.LoadScene("ResetScene");
        nextSceneName = "MainMenu";

    }
}

