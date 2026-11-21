
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string trainingSceneName = "PumpRoom";
    [SerializeField] private GameObject menuButtonsContainer;
    [SerializeField] private GameObject settingsPanel;

    public void StartTraining()
    {
        StartCoroutine(StartTrainingAfterSound());
    }

    private System.Collections.IEnumerator StartTrainingAfterSound()
    {
        yield return new WaitForSecondsRealtime(0.25f);
        SceneManager.LoadScene(trainingSceneName);
    }

    public void OpenSettings()
    {
        menuButtonsContainer.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        menuButtonsContainer.SetActive(true);
    }

    public void ExitApplication()
    {
        StartCoroutine(QuitAfterSound());
    }

    private System.Collections.IEnumerator QuitAfterSound()
    {
        yield return new WaitForSecondsRealtime(0.25f);
        Application.Quit();
    }
}
