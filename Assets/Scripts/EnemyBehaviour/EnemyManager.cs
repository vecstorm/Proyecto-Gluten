using System;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyManager
{
    private static List<EnemyAI> enemiesOnMap = new List<EnemyAI>();

    public static List<EnemyAI> EnemiesOnMap => enemiesOnMap;

    public static void ResetEnemies()
    {
        Debug.Log($"Entered in ResetEnemies: {enemiesOnMap.Count} enemies on map.");
        //enemiesOnMap.ForEach(enemy => Debug.Log($"Enemy: {enemy.name}"));

        // 1. Limpiamos de la lista todos los enemigos que fueron destruidos al cambiar de escena

        enemiesOnMap.RemoveAll(enemy => enemy == null);

        int enemiesResetedCount = 0;

        foreach (EnemyAI enemy in enemiesOnMap)
        {
            enemiesResetedCount++;
            Debug.Log("Reseted " + enemiesResetedCount + " enemies.");

            enemy.ResetEnemy();
        }
    }
}
