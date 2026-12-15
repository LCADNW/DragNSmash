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
    public string romanceSceneName = "RomanceScene";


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
        SceneManager.LoadScene("TransitionScreen");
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
        SceneManager.LoadScene("TransitionScreen");
      
    }

   public void CompleteLevel()
    {
        SceneManager.LoadScene(resetSceneName);


        nextSceneName = romanceSceneName;
        SceneManager.LoadScene("TransitionScreen");
    }

    public void Advance()
    {
        SceneManager.LoadScene(resetSceneName);


        nextSceneName = gameplaySceneName;
        SceneManager.LoadScene("TransitionScreen");
    }
}

