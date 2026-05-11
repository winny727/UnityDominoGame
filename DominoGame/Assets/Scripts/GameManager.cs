using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(DominoLevelBuilder))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int RandomSeed = 0;
    public int LevelIndex = 0;
    public float MaxTime = 20f;
    public float LeftTime = 20f;
    public bool IsClick = false;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI timeText;

    private DominoLevelBuilder levelBuilder;

    private void Awake()
    {
        Instance = this;
        levelBuilder = GetComponent<DominoLevelBuilder>();
    }

    private void Start()
    {
        Screen.SetResolution(800, 600, false);

        RandomSeed = RandomSeed == 0 ? (int)System.DateTime.Now.Ticks : RandomSeed;
        Random.InitState(RandomSeed);
        NextLevel();
    }

    private void Update()
    {
        if (!IsClick && LeftTime > 0f)
        {
            LeftTime -= Time.deltaTime;
        }
        if (LeftTime <= 0f || MaxTime <= 0f)
        {
            LeftTime = 0f;
            timeText.text = $"Game Over!";
        }
        else
        {
            timeText.text = $"Time: {LeftTime:F1}s/{MaxTime:F1}s";
        }
        levelText.text = $"Level: {LevelIndex}";
    }

    public void NextLevel()
    {
        ClearLevel();
        IsClick = false;
        LeftTime = MaxTime;
        LevelIndex++;
        InitLevel();
    }

    private void ClearLevel()
    {
        levelBuilder.ClearLevel();
    }

    private void InitLevel()
    {
        levelBuilder.BuildLevel(Camera.main, LevelIndex);
    }

    // Call buy "Restart" button in UI to restart the game
    public void Restart()
    {
        MaxTime = 20f;
        LevelIndex = 0;
        NextLevel();
    }
}
