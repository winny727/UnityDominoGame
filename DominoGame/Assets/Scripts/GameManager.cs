using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DominoLevelBuilder))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int RandomSeed = 0;
    public int LevelIndex = 0;
    public float LeftTime = 20f;

    private DominoLevelBuilder levelBuilder;

    private void Awake()
    {
        Instance = this;
        levelBuilder = GetComponent<DominoLevelBuilder>();
    }

    private void Start()
    {
        RandomSeed = RandomSeed == 0 ? (int)System.DateTime.Now.Ticks : RandomSeed;
        Random.InitState(RandomSeed);
        NextLevel();
    }

    private void Update()
    {
        
    }

    public void NextLevel()
    {
        ClearLevel();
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
}
