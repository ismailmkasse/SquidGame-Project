using UnityEngine;
using System.Collections;
using TMPro;

public class RedGreenManager : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public DollHeadController doll;
    public TextMeshProUGUI stateText;
    public GameUIManager ui;

    [Header("Timings")]
    public float greenTime = 3f;
    public float redTime = 2f;

    [Header("Lose Settings")]
    public float moveThreshold = 0.01f;

    private bool isRed = false;
    private Vector3 lastPos;
    private bool gameEnded = false;

    void Start()
    {
        lastPos = player.position;
        StartCoroutine(LightLoop());
    }

    void Update()
    {
        if (gameEnded) return;

        if (isRed)
        {
            doll.LookAtPlayer();

            if (Vector3.Distance(player.position, lastPos) > moveThreshold)
            {
                Lose();
            }
        }
        else
        {
            doll.LookForward();
        }

        lastPos = player.position;
    }

    IEnumerator LightLoop()
    {
        while (!gameEnded)
        {
            isRed = false;
            stateText.text = "GREEN";
            yield return new WaitForSeconds(greenTime);

            isRed = true;
            stateText.text = "RED";
            yield return new WaitForSeconds(redTime);
        }
    }

    public void Win()
    {
        if (gameEnded) return;

        gameEnded = true;
        stateText.text = "YOU WIN";
        ui.ShowWin();
    }

    void Lose()
    {
        if (gameEnded) return;

        gameEnded = true;
        stateText.text = "YOU LOSE";
        ui.ShowLose();
        Time.timeScale = 0f;
    }
}
