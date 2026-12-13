using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartingCutscene : MonoBehaviour
{
    [SerializeField] private Image cutsceneImage;
    [SerializeField] private Sprite[] cutsceneImages;
    [SerializeField] private float imageDuration = 3f;

    void Start()
    {
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        for (int i = 0; i < cutsceneImages.Length; i++)
        {
            cutsceneImage.sprite = cutsceneImages[i];

            yield return new WaitForSeconds(imageDuration);
        }

        GameManager.Instance.nextSceneName = GameManager.Instance.gameplaySceneName;

        SceneManager.LoadScene(GameManager.Instance.resetSceneName);
    }
}