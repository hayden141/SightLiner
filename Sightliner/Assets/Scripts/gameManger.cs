using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Round Progression")]
    public int currentRound = 1;
    public int maxRounds = 5;

    [Header("Enemy Spawning")]
    public GameObject enemyPrefab;
    public List<EnemyData> availableEnemyTypes;
   

    private bool isTransitioningRound = false;
    private int sniperSpawnCount = 0; 

    void Start()
    {
        StartNewRound();
    }

    public void StartNewRound()
    {
        isTransitioningRound = false;
        sniperSpawnCount = 0; 

        if (currentRound > maxRounds)
        {
            Debug.Log("YOU WIN! All 5 rounds cleared successfully!");
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null) ui.ShowWinScreen();
            return;
        }
        Debug.Log($"=== STARTING ROUND {currentRound} of {maxRounds} ===");

        WeaponManager wm = GetComponent<WeaponManager>();
        if (wm != null)
        {
            wm.ResetRoundAmmo();
        }

        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        int enemiesToSpawn = 1 + (currentRound * 5);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (enemyPrefab != null && availableEnemyTypes.Count >= 4)
            {
                EnemyData chosenType = GetRoundRestrictedEnemy();

                Vector3 spawnPos = new Vector3(-600f, -600f, 700f);
                GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

                EnemyController ec = newEnemy.GetComponent<EnemyController>();
                if (ec != null)
                {
                    ec.data = chosenType;
                    ec.InitializeEnemy();
                }

                newEnemy.tag = "Enemy";
                newEnemy.layer = LayerMask.NameToLayer("Enemy");
            }

            
            yield return new WaitForSeconds(0.25f);
        }
    }

    EnemyData GetRoundRestrictedEnemy()
    {
        List<int> allowedIndices = new List<int>();


        switch (currentRound)
        {
            case 1:
                allowedIndices = new List<int> { 0, 1 }; 
                break;
            case 2:
                allowedIndices = new List<int> { 0, 2 }; 
                break;
            case 3:
                allowedIndices = new List<int> { 1, 2 }; 
                break;
            case 4:
                allowedIndices = new List<int> { 0, 1, 2 }; 
                break;
            case 5:
             
                if (sniperSpawnCount < 3)
                {
                    allowedIndices = new List<int> { 0, 1, 2, 3 };
                }
                else
                {
                    allowedIndices = new List<int> { 0, 1, 2 }; 
                }
                break;
            default:
                allowedIndices = new List<int> { 0, 1, 2, 3 };
                break;
        }

       
        int randomIndex = allowedIndices[Random.Range(0, allowedIndices.Count)];

     
        if (randomIndex == 3)
        {
            sniperSpawnCount++;
        }

        return availableEnemyTypes[randomIndex];
    }

    public void CheckRoundProgress()
    {
        if (isTransitioningRound) return;

        GameObject[] remainingEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (remainingEnemies.Length <= 1)
        {
            isTransitioningRound = true;
            Debug.Log($"Round {currentRound} Cleared! Next round starting in 2 seconds...");
            currentRound++;

            Invoke("StartNewRound", 2.0f);
        }
    }
}
