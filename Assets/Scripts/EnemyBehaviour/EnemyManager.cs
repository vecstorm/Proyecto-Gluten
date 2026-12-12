using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EnemyManager
{
    private static List<EnemyAI> enemiesOnMap = new List<EnemyAI>();

    private static Dictionary<int, List<EnemyData>> registeredEnemies = new Dictionary<int, List<EnemyData>>();

    public static List<EnemyAI> EnemiesOnMap => enemiesOnMap;

    public static void RegisterEnemiesToScene()
    {
        List<EnemyData> enemyDataList = new List<EnemyData>();

        foreach (EnemyAI enemy in enemiesOnMap)
        {
            enemyDataList.Add(new EnemyData(enemy.gameObject.name, enemy.IsDead()));
            Debug.Log("Se ha registrado enemigo con nombre " + enemy.gameObject.name + " en la escena con index " + SceneManager.GetActiveScene().buildIndex);
        }

        if (!registeredEnemies.ContainsKey(SceneManager.GetActiveScene().buildIndex))
        {
            registeredEnemies.Add(SceneManager.GetActiveScene().buildIndex, enemyDataList);
        }
        else
        {
            registeredEnemies[SceneManager.GetActiveScene().buildIndex] = enemyDataList;
        }

        enemiesOnMap.Clear();
    }

    public static void LoadEnemies()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        Debug.Log("ENEMY MANAGER: Se ha iniciado la funcion Load Enemies");

        if (!registeredEnemies.ContainsKey(currentSceneIndex)) return;

        Debug.Log("ENEMY MANAGER: Registered enemies tiene el indice de la escena actual");

        foreach (EnemyData enemyData in registeredEnemies[currentSceneIndex])
        {
            GameObject enemyObject = GameObject.Find(enemyData.GetId());

            if (enemyObject != null)
            {
                EnemyAI enemyAi = enemyObject.GetComponent<EnemyAI>();

                Debug.Log("SE HA ENCONTRADO EL ENEMIGO REGISTRADO " + enemyData.GetId() + " EN LA ESCENA " + currentSceneIndex);

                if (enemyData.IsDead())
                {
                    enemyObject.SetActive(false);
                    enemyAi.SetIsDead(enemyData.IsDead());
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
}
