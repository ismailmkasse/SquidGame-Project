using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject endPanel;
    public TMP_Text endText;
    public Button restartButton;
    public Button nextLevelButton;

    void Start()
    {
        // EndPanel OFF au début
        if (endPanel != null) endPanel.SetActive(false);

        // NextLevel au début = Level 1 et pas cliquable
        if (nextLevelButton != null)
        {
            nextLevelButton.interactable = false;

            TMP_Text btnText = nextLevelButton.GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = "Level 1";
        }
    }

    public void ShowLose()
    {
        if (endPanel != null) endPanel.SetActive(true);
        if (endText != null) endText.text = "YOU LOSE";
    }

    public void ShowWin()
    {
        if (endPanel != null) endPanel.SetActive(true);
        if (endText != null) endText.text = "YOU WIN";

        // Active le bouton Level 2
        if (nextLevelButton != null)
        {
            nextLevelButton.interactable = true;

            TMP_Text btnText = nextLevelButton.GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = "Level 2";
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }
}
