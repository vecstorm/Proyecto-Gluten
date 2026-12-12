using System.Collections.Generic;
using UnityEngine;

public class SkillUnlockManager : MonoBehaviour
{
    // Con HashSet no se duplican IDs y no importa el orden
    public HashSet<string> unlockSkills = new HashSet<string>();

    [SerializeField] public SkillData[] allSkills;
    [SerializeField] private bool loadFromSave = true;

    public bool LoadFromSave => loadFromSave;

    private void Start()
    {
        if (!loadFromSave) return;

        Debug.Log($"[SkillUnlockManager] Start en '{gameObject.name}', active={gameObject.activeInHierarchy}, GameSave.data null={GameSave.data == null}, hasSave={GameSave.data?.hasSave}");

        if (!GameSave.isLoaded)
        {
            GameSave.LoadFromDisk();
        }

        if (GameSave.data != null && GameSave.data.hasSave)
        {
            LoadSkillsFromSave(GameSave.data);
        }
    }

    /// <summary>
    /// Verifica si la colección contiene la habilidad.
    /// </summary>
    public bool IsSkillUnlocked(string skillID)
    {
        if (string.IsNullOrEmpty(skillID))
            return false;

        return unlockSkills.Contains(skillID);
    }

    /// <summary>
    /// Desbloquea una habilidad a partir de su SkillData.
    /// </summary>
    public bool UnlockSkill(SkillData skill)
    {
        if (skill == null || string.IsNullOrEmpty(skill.skillId))
        {
            return false;
        }

        return unlockSkills.Add(skill.skillId);
    }

    public bool UnlockSkillById(string skillID)
    {
        if (string.IsNullOrEmpty(skillID) || allSkills == null)
            return false;

        foreach (SkillData skill in allSkills)
        {
            if (skill != null && skill.skillId == skillID)
            {
                return UnlockSkill(skill);
            }
        }

        Debug.LogWarning("No se encuentra la habilidad con ID: " + skillID);
        return false;
    }

    public SkillData GetSkillByID(string skillID)
    {
        if (string.IsNullOrEmpty(skillID) || allSkills == null)
            return null;

        foreach (SkillData skill in allSkills)
        {
            if (skill != null && skill.skillId == skillID)
            {
                return skill;
            }
        }

        return null;
    }

    public void LogUnlockedSkills()
    {
        foreach (string skillID in unlockSkills)
        {

            Debug.Log($"Unlocked skills: {skillID}");
        }
    }

    public void DumpSkillsToSave(SaveData data)
    {
        if (data == null) return;
        Debug.Log($"Dumping {unlockSkills.Count} skills to save data.");
        data.unlockedSkillIds = new List<string>(unlockSkills);
    }

    public void LoadSkillsFromSave(SaveData data)
    {
        if (!loadFromSave) return;

        unlockSkills.Clear();
        Debug.Log(data);
        if (data == null || data.unlockedSkillIds == null) return;

        foreach (string id in data.unlockedSkillIds)
        {
            Debug.Log($"Loading skill ID from save: {id}");
            if (!string.IsNullOrEmpty(id))
            {
                unlockSkills.Add(id);
                Debug.Log($"Skill ID {id} loaded and added to unlockSkills.");
            }
        }
    }

    public void ReloadFromCurrentSave()
    {
        if (!loadFromSave) return;

        if (GameSave.data != null && GameSave.data.hasSave)
        {
            LoadSkillsFromSave(GameSave.data);
        }
        else
        {
            unlockSkills.Clear();
        }
    }

    /// <summary>
    /// Bloquea una habilidad mediante su identificador.
    /// </summary>
    public bool LockSkillById(string skillID)
    {
        return unlockSkills.Remove(skillID);
    }

    /// <summary>
    /// Establece si una habilidad está bloqueada o desbloqueada.
    /// </summary>
    public void SetSkillUnlocked(string skillID, bool unlocked)
    {
        if (unlocked)
            UnlockSkillById(skillID);
        else
            LockSkillById(skillID);
    }
}