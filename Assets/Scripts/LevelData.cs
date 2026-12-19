
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewLevel",
    menuName = "AnimalGo/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Information")]
    [Min(1)]
    public int levelNumber = 1;

    [Header("Objective Settings")]
    public ObjectiveType objectiveType;

    [Min(1)]
    public int targetAmount = 10;

    [TextArea]
    public string objectiveDescription;

    [Header("Level Rewards")]
    [Min(0)]
    public int rewardCoins = 100;

    [Min(0)]
    public int rewardDiamonds = 0;
}
