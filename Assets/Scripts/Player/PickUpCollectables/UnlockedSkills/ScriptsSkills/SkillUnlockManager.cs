using System.Collections.Generic;
using UnityEngine;

public class SkillUnlockManager : MonoBehaviour
{
    //hacemos una colección de las skills. 
    //Con HashSet no se duplican y no importa el orden
    public HashSet<string> unlockSkills = new HashSet<string>();

    [SerializeField] public SkillData[] allSkills;

    /// <summary>
    /// MEtodo para verificar si la colección contiene la habilidad
    /// </summary>
    /// <param name="skillID"></param>
    /// <returns></returns>
    public bool IsSkillUnlocked(string skillID)
    {
        return unlockSkills.Contains(skillID);
    }
    
    /// <summary>
    /// Metodo para desbloquear una habilidad
    /// </summary>
    /// <param name="skill"></param>
    /// <returns></returns>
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
        foreach (SkillData skill in allSkills)
        {
            if(skill !=null && skill.skillId == skillID){
                return UnlockSkill(skill);
            }
        }
        Debug.Log("No se esncuentra la habilidad con ID:" + skillID);
        return false;
    }

    public SkillData GetSkillByID(string skillID)
    {
        foreach(SkillData skill in allSkills)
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
        foreach(string skillID in unlockSkills) 
        {
            Debug.Log($"Unlocked skills: {skillID}");
        }
    }

    public void DumpSkillsToSave(SaveData data)
    {
        if (data == null) return;
        data.unlockedSkillIds = new List<string>(unlockSkills);
    }

    public void LoadSkillsFromSave(SaveData data)
    {
        unlockSkills.Clear();
        if (data == null || data.unlockedSkillIds == null) return;

        foreach (string id in data.unlockedSkillIds)
        {
            if (!string.IsNullOrEmpty(id))
            {
                unlockSkills.Add(id);
            }
        }
    }
    private void Awake()
    {
        //GameSave.LoadFromDisk();

        if (GameSave.data != null && GameSave.data.hasSave)
        {
            LoadSkillsFromSave(GameSave.data);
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
