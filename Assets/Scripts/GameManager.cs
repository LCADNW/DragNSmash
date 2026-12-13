using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public string nextSceneName;
    public string mainMenuSceneName = "MainMenu";
    public string resetSceneName = "TransitionScreen";
    public string gameplaySceneName = "Level1";
    public string startCutsceneName = "Cutscene1";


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
        nextSceneName = startCutsceneName;
        SceneManager.LoadScene(resetSceneName);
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

    public void AttemptAgain()
    {
        //reset collectible, scene transtion into gameplay level
        SceneManager.LoadScene(resetSceneName);

        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.ResetCollectibles()
            ;
        }

        nextSceneName = gameplaySceneName;
        SceneManager.LoadScene("ResetScene");
      
    }



}

