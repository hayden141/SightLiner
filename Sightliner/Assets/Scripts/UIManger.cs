using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Background & End-Screen Music")]
    public AudioSource musicSource;
    public AudioClip gameplayMusic;
    public AudioClip winMusic;
    public AudioClip loseMusic;

    [Header("Script References")]
    public WeaponManager weaponManager;
    public GameManager gameManager;

    [Header("In-Game HUD Elements")]
    public TextMeshProUGUI clipAmmoText;
    public TextMeshProUGUI roundText;
    public GameObject reloadingIndicator;

    [Header("Explosive Ammo Iconography (3 Slots)")]
    public Image[] explosiveIcons;
    public Color activeExplosiveColor = Color.red;
    public Color emptyExplosiveColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

    [Header("Mobile HUD Buttons")]
    public Button reloadButton;
    public Button explosiveToggleButton;
    public Button pauseButton;
    public Image explosiveButtonHighlight;

    [Header("Menu & End Game Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;

    [Header("Pause Menu Buttons")]
    public Button resumeButton;
    public Button pauseRestartButton;
    public Button pauseMainMenuButton;

    [Header("Win Menu Buttons")]
    public Button winRestartButton;
    public Button winMainMenuButton;

    [Header("Game Over Menu Buttons")]
    public Button gameOverRestartButton;
    public Button gameOverMainMenuButton;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            if (gameplayMusic != null)
            {
                PlayLoopingSong(gameplayMusic);
            }
        }

        if (weaponManager == null) weaponManager = FindObjectOfType<WeaponManager>();
        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();

        if (weaponManager != null)
        {
            weaponManager.OnAmmoChanged += UpdateClipHUD;
            weaponManager.OnExplosiveAmmoChanged += UpdateExplosiveHUD;

            UpdateClipHUD(weaponManager.currentClipAmmo, weaponManager.maxClipSize);
            UpdateExplosiveHUD(weaponManager.currentExplosiveAmmo);
        }

        if (reloadButton != null && weaponManager != null)
            reloadButton.onClick.AddListener(() => weaponManager.StartReload());

        if (explosiveToggleButton != null && weaponManager != null)
            explosiveToggleButton.onClick.AddListener(OnExplosiveButtonClicked);

        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePause);

        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(RestartGame);
        if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.AddListener(ReturnToMainMenu);

        if (winRestartButton != null) winRestartButton.onClick.AddListener(RestartGame);
        if (winMainMenuButton != null) winMainMenuButton.onClick.AddListener(ReturnToMainMenu);

        if (gameOverRestartButton != null) gameOverRestartButton.onClick.AddListener(RestartGame);
        if (gameOverMainMenuButton != null) gameOverMainMenuButton.onClick.AddListener(ReturnToMainMenu);

        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (roundText != null && gameManager != null)
        {
            roundText.text = $"ROUND {Mathf.Min(gameManager.currentRound, gameManager.maxRounds)} / {gameManager.maxRounds}";
        }

        if (reloadingIndicator != null && weaponManager != null)
        {
            reloadingIndicator.SetActive(weaponManager.isReloading);
        }
    }

    void UpdateClipHUD(int current, int max)
    {
        if (clipAmmoText != null)
        {
            clipAmmoText.text = $"{current} / {max} (∞)";
        }
    }

    void UpdateExplosiveHUD(int remaining)
    {
        for (int i = 0; i < explosiveIcons.Length; i++)
        {
            if (explosiveIcons[i] != null)
            {
                explosiveIcons[i].color = (i < remaining) ? activeExplosiveColor : emptyExplosiveColor;
            }
        }
        UpdateExplosiveButtonVisual();
    }

    void OnExplosiveButtonClicked()
    {
        if (weaponManager == null) return;
        weaponManager.ToggleAmmoType(!weaponManager.usingExplosiveAmmo);
        UpdateExplosiveButtonVisual();
    }

    void UpdateExplosiveButtonVisual()
    {
        if (explosiveButtonHighlight != null && weaponManager != null)
        {
            explosiveButtonHighlight.color = weaponManager.usingExplosiveAmmo ? Color.yellow : Color.white;
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void ShowWinScreen()
    {
        SaveGameStats(true);
        if (winPanel != null) winPanel.SetActive(true);
        PlayLoopingSong(winMusic);
    }

    public void ShowGameOverScreen()
    {
        SaveGameStats(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        PlayLoopingSong(loseMusic);
    }

    void SaveGameStats(bool won)
    {
        int currentRoundReached = gameManager != null ? Mathf.Min(gameManager.currentRound, gameManager.maxRounds) : 1;
        int bestRound = PlayerPrefs.GetInt("HighestRound", 0);

        if (currentRoundReached > bestRound)
        {
            PlayerPrefs.SetInt("HighestRound", currentRoundReached);
        }

        if (won)
        {
            int wins = PlayerPrefs.GetInt("TotalWins", 0);
            PlayerPrefs.SetInt("TotalWins", wins + 1);
        }

        PlayerPrefs.Save();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        StopMusic();
        SceneManager.LoadScene("Main_Menu");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        StopMusic();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void PlayLoopingSong(AudioClip song)
    {
        if (musicSource == null || song == null) return;

        musicSource.Stop();
        musicSource.clip = null;
        musicSource.clip = song;
        musicSource.loop = true;
        musicSource.Play();
    }

    void StopMusic()
    {
        if (musicSource == null) return;
        musicSource.Stop();
        musicSource.clip = null;
    }
}