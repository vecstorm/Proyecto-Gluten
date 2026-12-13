using UnityEngine;

[CreateAssetMenu(fileName = "SkillData", menuName = "Scriptable Objects/SkillData")]
public class SkillData : ScriptableObject
{
    public string skillId;

    public string skillName;

    public string skillDescription;

    public string particleName;

    public GameObject prefab;
}
