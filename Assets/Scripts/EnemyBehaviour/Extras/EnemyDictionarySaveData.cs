using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EnemyDictionarySaveData
{
    [SerializeField] private int sceneId;
    [SerializeField] private List<EnemyData> enemyData = new List<EnemyData>();

    public EnemyDictionarySaveData(int sceneId, List<EnemyData> enemyData)
    {
        this.sceneId = sceneId;
        this.enemyData = enemyData;
    }

    public int GetSceneId()
    {
        return sceneId;
    }

    public List<EnemyData> GetEnemyData()
    {
        return enemyData;
    }
}
