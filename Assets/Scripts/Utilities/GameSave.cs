using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class SaveData
{
    public bool hasSave;
    public string sceneName;
    public Vector3 playerPosition;

    public float currentHealth;
    public float maxHealth;
    public int experience;
    public int bonusHealthPoints;
    public int healthUpgradeCost;
    public int bonusAttackPoints;
    public int attackUpgradeCost;
    public float basicAttackDamage;
    public bool[] unlockedMapZones;

    public List<int> keyIds = new List<int>();
    public List<string> unlockedIds = new List<string>();
    public List<string> unlockedSkillIds = new List<string>();
    public List<int> upgradesIds = new List<int>();
    public int availableUpgrades;
    public int pendingAttackUpgrades;
    public int pendingHealthUpgrades;

    public List<EnemyDictionarySaveData> bossesData = new List<EnemyDictionarySaveData>();
}

public static class GameSave
{
    public static SaveData data = new SaveData();
    public static bool isLoadingSave = false;
    public static bool isLoaded = false;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    public static void Save()
    {
        if (data == null)
            data = new SaveData();

        data.hasSave = true;
        data.sceneName = SceneManager.GetActiveScene().name;

        // 1. Volcar habilidades desbloqueadas
        SkillUnlockManager skillManager = UnityEngine.Object.FindFirstObjectByType<SkillUnlockManager>();
        if (skillManager != null)
        {
            skillManager.DumpSkillsToSave(data);
            Debug.Log("Guardando skills (" + (data.unlockedSkillIds != null ? data.unlockedSkillIds.Count : 0) + "): " +
                      (data.unlockedSkillIds != null ? string.Join(", ", data.unlockedSkillIds) : "null"));
        }

        // 2. Volcar zonas desbloqueadas del mapa
        if (MapManager.Instance != null)
        {
            MapManager.Instance.DumpMapToSave(data);
        }

        // 3. Guardar posici�n y estad�sticas actuales del Player si est� en escena
        PlayerController player = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            data.playerPosition = player.transform.position;

            CharacterStats stats = player.GetComponent<CharacterStats>();
            if (stats != null)
            {
                stats.SaveStats();
            }
        }

        List<EnemyDictionarySaveData> newBossesData = new List<EnemyDictionarySaveData>();

        foreach (KeyValuePair<int, List<EnemyData>> value in EnemyManager.RegisteredBosses)
        {
            newBossesData.Add(new EnemyDictionarySaveData(value.Key, value.Value));
        }

        data.unlockedIds = InteractablesManager.DoorList;
        data.upgradesIds = InteractablesManager.UpgradesList;

        data.bossesData = newBossesData;

        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        Debug.Log("Partida guardada en: " + SavePath);
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }

        data = new SaveData();
        data.hasSave = false;
        isLoaded = false;
    }

    public static void LoadFromDisk()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        else
        {
            data = new SaveData();
        }

        isLoaded = true;

        // Aplicar zonas del mapa si ya existe el MapManager y hay partida guardada
        if (MapManager.Instance != null && data != null && data.hasSave)
        {
            MapManager.Instance.LoadMapFromSave(data);
        }

        Dictionary<int, List<EnemyData>> loadedBossesData = new Dictionary<int, List<EnemyData>>();

        foreach (EnemyDictionarySaveData enemyData in data.bossesData)
        {
            loadedBossesData.Add(enemyData.GetSceneId(), enemyData.GetEnemyData());
        }

        EnemyManager.LoadRegisteredBosses(loadedBossesData);
        InteractablesManager.LoadRegisteredInteractables(data.unlockedIds, data.upgradesIds);
    }

    public static void MarkUnlocked(string id)
    {
        if (!string.IsNullOrEmpty(id) && !data.unlockedIds.Contains(id))
            if (string.IsNullOrEmpty(id))
                return;

        if (data == null)
            data = new SaveData();

        if (data.unlockedIds == null)
            data.unlockedIds = new List<string>();

        if (!data.unlockedIds.Contains(id)) {
            data.unlockedIds.Add(id);
            Debug.Log("SE HA A�ADIDO LA PUERTA AL SAVE");
        }
    }

    public static bool IsUnlocked(string id) => data != null && data.unlockedIds != null && data.unlockedIds.Contains(id);
}