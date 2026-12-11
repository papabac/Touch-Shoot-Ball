
using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Stage Configuration")]
    [SerializeField] private StageData[] stages;

    [Header("Gameplay References")]
    [SerializeField] private BallLauncher ballLauncher;
    [SerializeField] private MovingObstacle goalkeeper;
    [SerializeField] private MovingObstacle defender;

    [Header("Gameplay UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text matchTimerText;
    [SerializeField] private TMP_Text ballTimerText;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private TMP_Text stageNameText;

    [Header("Result UI")]
    [SerializeField] private ResultMenu resultMenu;

    private int currentStageIndex = 0;

    private int score;
    private int totalScore;
    private int totalTargetGoals;
    private int targetGoals;

    private float matchTimeRemaining;
    private float ballTimeRemaining;
    private float ballDuration;
    private float nextBallDelay;

    private bool gameRunning;

    private GameObject currentBall;

    private void Start()
    {
        Time.timeScale = 1f;

        if (stages == null || stages.Length == 0)
        {
            Debug.LogError("No stages assigned!");
            return;
        }

        totalScore = 0;
        totalTargetGoals = 0;

        StartStage(0);
    }

    private void StartStage(int stageIndex)
    {
        StopAllCoroutines();
        RemoveCurrentBall();

        currentStageIndex = stageIndex;

        StageData stage = stages[currentStageIndex];

        // Reset stage score and timers
        score = 0;

        matchTimeRemaining = stage.matchDuration;
        ballDuration = stage.ballDuration;
        ballTimeRemaining = ballDuration;

        targetGoals = stage.targetGoals;
        nextBallDelay = stage.nextBallDelay;

        totalTargetGoals += targetGoals;

        // Configure ball launcher
        ballLauncher.ConfigureLauncher(
            stage.launchSpeed,
            stage.upwardSpeed,
            stage.useCenterLauncher,
            stage.useLeftLauncher,
            stage.useRightLauncher
        );

        // Configure goalkeeper
        if (goalkeeper != null)
        {
            goalkeeper.SetSpeed(stage.goalkeeperSpeed);

            goalkeeper.gameObject.SetActive(
                stage.enableGoalkeeper
            );
        }

        // Configure defender
        if (defender != null)
        {
            defender.SetSpeed(stage.defenderSpeed);

            defender.gameObject.SetActive(
                stage.enableDefender
            );
        }

        // Update stage UI
        stageText.text = "STAGE "
            + (currentStageIndex + 1)
            + " / " + stages.Length;

        stageNameText.text = stage.stageName;

        gameRunning = true;

        SpawnNextBall();
        UpdateUI();

        Debug.Log("Started Stage: " + stage.stageName);
    }

    private void Update()
    {
        if (!gameRunning)
            return;

        matchTimeRemaining -= Time.deltaTime;

        // Check whether stage has ended
        if (matchTimeRemaining <= 0f)
        {
            matchTimeRemaining = 0f;

            FinishStage();
            return;
        }

        // Update individual ball timer
        if (currentBall != null)
        {
            ballTimeRemaining -= Time.deltaTime;

            if (ballTimeRemaining <= 0f)
            {
                ballTimeRemaining = 0f;

                RemoveCurrentBall();

                StartCoroutine(NextBallRoutine());
            }
        }

        UpdateUI();
    }

    private void SpawnNextBall()
    {
        if (!gameRunning)
            return;

        currentBall = ballLauncher.LaunchBall();

        ballTimeRemaining = ballDuration;
    }

    private IEnumerator NextBallRoutine()
    {
        yield return new WaitForSeconds(nextBallDelay);

        if (gameRunning)
        {
            SpawnNextBall();
        }
    }

    public void RegisterGoal(GameObject ball)
    {
        if (!gameRunning)
            return;

        if (ball == null || ball != currentBall)
            return;

        if (matchTimeRemaining <= 0f ||
            ballTimeRemaining <= 0f)
            return;

        score++;
        totalScore++;

        Debug.Log("Goal! Stage Score: " + score);

        RemoveCurrentBall();

        UpdateUI();

        // Continue playing even if target is reached
        StartCoroutine(NextBallRoutine());
    }

    private void FinishStage()
    {
        gameRunning = false;

        StopAllCoroutines();
        RemoveCurrentBall();

        UpdateUI();

        // Player failed the current stage
        if (score < targetGoals)
        {
            EndGame(false);
            return;
        }

        // Player completed the final stage
        if (currentStageIndex >= stages.Length - 1)
        {
            EndGame(true);
            return;
        }

        // Advance to the next stage
        StartStage(currentStageIndex + 1);
    }

    private void RemoveCurrentBall()
    {
        if (currentBall != null)
        {
            Destroy(currentBall);
            currentBall = null;
        }
    }

    private void EndGame(bool won)
    {
        gameRunning = false;

        StopAllCoroutines();
        RemoveCurrentBall();

        UpdateUI();

        resultMenu.ShowResult(
            won,
            totalScore,
            totalTargetGoals
        );
    }

    private void UpdateUI()
    {
        scoreText.text =
            "Goals: " + score + " / " + targetGoals;

        int minutes = Mathf.FloorToInt(
            matchTimeRemaining / 60f
        );

        int seconds = Mathf.FloorToInt(
            matchTimeRemaining % 60f
        );

        matchTimerText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        ballTimerText.text =
            "Ball: " +
            Mathf.Max(0f, ballTimeRemaining)
                .ToString("F1") + "s";
    }
}
