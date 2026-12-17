using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leftPaddleScoreText;
    [SerializeField] private TextMeshProUGUI rightPaddleScoreText;
    [SerializeField] private TextMeshProUGUI restartGameText;

    [SerializeField] private BallMovement ball;
    [SerializeField] private PaddleController leftPaddle;
    [SerializeField] private PaddleController rightPaddle;

    [SerializeField] private float startGameCoolDown = 1.5f;

    [SerializeField] private TextMeshProUGUI winnerText;

  
    private int leftPaddleScore;
    private int rightPaddleScore;
    private bool roundInProgress;

    
    [SerializeField] private int winScore = 5;

 

    void Start()
    {
        UpdateScoreText();
        StartCoroutine(RoundRoutine());
    }



    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && (leftPaddleScore==winScore || rightPaddleScore == winScore))
        {
            RestartGame();
        }
    }
    public void AddScoreToLeft()
    {
        if (roundInProgress) return;
        leftPaddleScore++;
        UpdateScoreText();
        if(leftPaddleScore == winScore)
        {
            GameOver("The Winner is Player 1");
        }
        else
        {
            StartCoroutine(RoundRoutine());

        }
    }

    public void AddScoreToRight()
    {
        if (roundInProgress) return;
        rightPaddleScore++;
        UpdateScoreText();
        if (rightPaddleScore == winScore)
        {
            GameOver("The Winner is Player 2");
        }
        else
        {
            StartCoroutine(RoundRoutine());

        }
    }

    private IEnumerator RoundRoutine()
    {
        roundInProgress = true;

        // 1. Hemen durdur ve başa al
        ball.StopAndCenter();
        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();
        leftPaddle.SetCanMove(false);
        rightPaddle.SetCanMove(false);

        // 2. Bekle
        yield return new WaitForSeconds(startGameCoolDown);

        // 3. Raketler serbest, top fırlar
        leftPaddle.SetCanMove(true);
        rightPaddle.SetCanMove(true);
        ball.LaunchBall();

        roundInProgress = false;
    }

    private void UpdateScoreText()
    {
        leftPaddleScoreText.text = leftPaddleScore.ToString();
        rightPaddleScoreText.text = rightPaddleScore.ToString();
    }


    private void GameOver(string winner)
    {
        winnerText.text = winner;
        winnerText.gameObject.SetActive(true);
        restartGameText.gameObject.SetActive(true);
        ball.StopAndCenter();
        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();
        leftPaddle.SetCanMove(false);
        rightPaddle.SetCanMove(false);
        roundInProgress = true;
   
    }


    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}