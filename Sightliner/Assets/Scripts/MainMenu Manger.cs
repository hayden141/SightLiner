using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Data Display")]
    public TextMeshProUGUI statsDisplayText;

    [Header("Scene Settings")]
    public string gameplaySceneName = "GamePlay";

    void Start()
    {
        RefreshDataDisplay();
    }

    public void RefreshDataDisplay()
    {
        int highestRound = PlayerPrefs.GetInt("HighestRound", 0);
        int totalWins = PlayerPrefs.GetInt("TotalWins", 0);

        if (statsDisplayText != null)
        {
            statsDisplayText.text = $"BEST ROUND: {highestRound} / 5\nTOTAL WINS: {totalWins}";
        }
    }

    public void OnPlayButtonPressed()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnResetDataButtonPressed()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        RefreshDataDisplay();
    }
}