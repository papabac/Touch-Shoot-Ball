using UnityEngine;

[CreateAssetMenu(
    fileName = "NewStage",
    menuName = "Football/Stage Data"
)]
public class StageData : ScriptableObject
{
    [Header("Stage Information")]
    public string stageName;

    [TextArea]
    public string stageDescription;

    [Header("Gameplay")]
    public float matchDuration = 60f;
    public float ballDuration = 15f;
    public int targetGoals = 5;
    public float nextBallDelay = 0.5f;

    [Header("Ball Launcher")]
    public float launchSpeed = 12f;
    public float upwardSpeed = 2f;

    public bool useCenterLauncher = true;
    public bool useLeftLauncher;
    public bool useRightLauncher;

    [Header("Goalkeeper")]
    public bool enableGoalkeeper;
    public float goalkeeperSpeed = 2f;

    [Header("Defender")]
    public bool enableDefender;
    public float defenderSpeed = 3f;
}