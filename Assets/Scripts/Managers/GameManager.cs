using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime = 5f;
    float timeleft;
    bool gameOver = false;






    public bool GameOver => gameOver;

    void Start()
    {
        timeleft = startTime;
    }

    void Update()
    {
        DecreasingTime();
    }

    public bool ReturnGameOver()
    {
        return gameOver;
    }


    public void IncreaseTime(float amount)
    {
        timeleft += amount;
    }


     void DecreasingTime()
    {
        if (gameOver) return;
        timeleft -= Time.deltaTime;
        timeText.text = timeleft.ToString("F1");

        if (timeleft <= 0f)
        {
            PlayerGameOver();
        }
    }

    void PlayerGameOver()
    {
        gameOver = true;
        playerController.enabled = false;
        gameOverText.SetActive(true);
        Time.timeScale = 0.1f;
    }

    

}
