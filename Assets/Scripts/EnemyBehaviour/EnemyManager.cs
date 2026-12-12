using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EnemyManager
{
    private static List<EnemyAI> enemiesOnMap = new List<EnemyAI>();

    private static Dictionary<int, List<EnemyData>> registeredEnemies = new Dictionary<int, List<EnemyData>>();

    private static Dictionary<int, List<EnemyData>> registeredBosses = new Dictionary<int, List<EnemyData>>();

    public static Dictionary<int, List<EnemyData>> RegisteredBosses => registeredBosses;

    public static List<EnemyAI> EnemiesOnMap => enemiesOnMap;

    private static bool alreadyLoadedBosses = false;

    public static void RegisterEnemiesToScene()
    {
        List<EnemyData> enemyDataList = new List<EnemyData>();
        List<EnemyData> bossDataList = new List<EnemyData>();

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        foreach (EnemyAI enemy in enemiesOnMap)
        {
            if (enemy is BossAI)
            {
                bossDataList.Add(new EnemyData(enemy.gameObject.name, enemy.IsDead()));
                continue;
            }

            enemyDataList.Add(new EnemyData(enemy.gameObject.name, enemy.IsDead()));
            Debug.Log("Se ha registrado enemigo con nombre " + enemy.gameObject.name + " en la escena con index " + currentSceneIndex);
        }

        AddToDictionary(registeredEnemies, currentSceneIndex, enemyDataList);
        AddToDictionary(registeredBosses, currentSceneIndex, bossDataList);

        enemiesOnMap.Clear();
    }

    private static void AddToDictionary(Dictionary<int, List<EnemyData>> dictionary, int sceneIndex, List<EnemyData> enemyDataList)
    {
        if (enemyDataList.Count <= 0) return;

        if (!dictionary.ContainsKey(sceneIndex))
        {
            dictionary.Add(sceneIndex, enemyDataList);
        }
        else
        {
            dictionary[sceneIndex] = enemyDataList;
        }
    }

    public static void LoadEnemies()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        DumpEnemyData(registeredEnemies, currentSceneIndex);
        DumpEnemyData(registeredBosses, currentSceneIndex);
    }

    private static void DumpEnemyData(Dictionary<int, List<EnemyData>> dictionary, int sceneIndex)
    {
        if (!dictionary.ContainsKey(sceneIndex)) return;

        foreach (EnemyData enemyData in dictionary[sceneIndex])
        {
            GameObject enemyObject = GameObject.Find(enemyData.GetId());

            if (enemyObject != null)
            {
                EnemyAI enemyAi = enemyObject.GetComponent<EnemyAI>();

                Debug.Log("SE HA ENCONTRADO EL ENEMIGO REGISTRADO " + enemyData.GetId() + " EN LA ESCENA " + sceneIndex);

                if (enemyData.IsDead())
                {
                    if (enemyAi is TroopAI)
                    {
                        enemyObject.SetActive(false);
                        enemyAi.SetIsDead(enemyData.IsDead());
                    }
                    else if (enemyAi is BossAI)
                    {
                        BossAI bossAi = (BossAI)enemyAi;
                        bossAi.Kill();
                    }
                }
            }
        }
    }

    public static void ResetEnemies()
    {
        registeredEnemies.Clear();

        Debug.Log($"Entered in ResetEnemies: {enemiesOnMap.Count} enemies on map.");

        int enemiesResetedCount = 0;

        foreach (EnemyAI enemy in enemiesOnMap)
        {
            enemiesResetedCount++;
            Debug.Log("Reseted " + enemiesResetedCount + " enemies.");

            enemy.ResetEnemy();
        }
    }

    public static void LoadRegisteredBosses(Dictionary<int, List<EnemyData>> newRegisteredBosses)
    {
        if (alreadyLoadedBosses) return;

        alreadyLoadedBosses = true;
        registeredBosses = newRegisteredBosses;
    }
}
