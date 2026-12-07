using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int gameScore = 0;

    [SerializeField] private int extinguishBonus = 100;

    private int burningCount = 0;

    private void Awake()
    {
        // Make sure only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(ScoreDrainRoutine());
    }

    private IEnumerator ScoreDrainRoutine()
    {
        var wait = new WaitForSeconds(1f);
        while (true)
        {
            yield return wait;
            // Lose 1 point per burning building, per second
            gameScore -= burningCount;
            Debug.Log($"Game score: {gameScore}");
        }
    }

    public void FireStarted()
    {
        burningCount++;
    }

    public void FireExtinguished()
    {
        burningCount = Mathf.Max(0, burningCount - 1);
        gameScore += extinguishBonus;
        Debug.Log($"Fire out! Score: {gameScore}");
    }

    public void BurningBuildingRemoved()
    {
        // Call if a burning building is destroyed, without awarding points
        burningCount = Mathf.Max(0, burningCount - 1);
    }
}