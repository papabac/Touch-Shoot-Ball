
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultMessage;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Player Scripts")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private PlayerKick playerKick;

    [Header("Other References")]
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private AudioSource backgroundMusic;

    private void Start()
    {
        resultPanel.SetActive(false);
    }

    public void ShowResult(bool won, int score, int targetGoals)
    {
        resultPanel.SetActive(true);

        if (won)
        {
            resultTitle.text = "VICTORY!";
            resultTitle.color = Color.green;
            resultMessage.text = "Challenge completed!";
        }
        else
        {
            resultTitle.text = "DEFEAT!";
            resultTitle.color = Color.red;
            resultMessage.text = "Time's up!";
        }

        finalScoreText.text =
            "Goals: " + score + " / " + targetGoals;

        // Stop gameplay
        Time.timeScale = 0f;

        // Disable player controls
        playerMovement.enabled = false;
        mouseLook.enabled = false;
        playerKick.enabled = false;

        // Prevent the player from opening Pause Menu
        pauseMenu.enabled = false;

        // Stop background music
        if (backgroundMusic != null)
            backgroundMusic.Stop();

        // Allow interaction with UI
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Main Menu");
    }
}
