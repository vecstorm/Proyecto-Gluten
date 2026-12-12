using UnityEngine;

public class SkillPickup : MonoBehaviour
{
    [SerializeField] private SkillData skillToUnlock;
    [SerializeField] private bool collected = false;

    private void Start()
    {
        if (skillToUnlock == null || string.IsNullOrEmpty(skillToUnlock.skillId))
        {
            Debug.LogWarning($"SkillPickup en '{gameObject.name}' no tiene skillToUnlock o skillId asignado.");
            return;
        }

        if (GameSave.data == null)
        {
            GameSave.LoadFromDisk();
        }

        bool alreadyUnlockedInSave =
            GameSave.data != null &&
            GameSave.data.hasSave &&
            GameSave.data.unlockedSkillIds != null &&
            GameSave.data.unlockedSkillIds.Contains(skillToUnlock.skillId);

        SkillUnlockManager manager = FindAnyObjectByType<SkillUnlockManager>();
        bool alreadyUnlockedInManager = manager != null && manager.IsSkillUnlocked(skillToUnlock.skillId);

        Debug.Log($"SkillPickup Start ({gameObject.name}): skillName='{skillToUnlock.skillName}', skillId='{skillToUnlock.skillId}', enSave={alreadyUnlockedInSave}, enManager={alreadyUnlockedInManager}");

        if (!manager.LoadFromSave) return;

        if (alreadyUnlockedInSave || alreadyUnlockedInManager)
        {
            Debug.Log("Habilidad ya desbloqueada, destruyendo pickup: " + skillToUnlock.skillName);
            collected = true;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
        {
            return;
        }

        if (skillToUnlock == null || string.IsNullOrEmpty(skillToUnlock.skillId))
        {
            Debug.LogWarning($"SkillPickup en '{gameObject.name}' no tiene skillToUnlock válido.");
            return;
        }

        SkillUnlockManager manager = FindAnyObjectByType<SkillUnlockManager>();

        if (manager == null)
        {
            Debug.LogWarning("No se ha encontrado un SkillUnlockManager en la escena.");
            return;
        }

        if (manager.UnlockSkill(skillToUnlock))
        {
            if (AudioController.Instance != null)
            {
                AudioController.Instance.PlayPlayerInteraction(PlayerInteractionSFX.UnlockAbility);
            }

            collected = true;
            Debug.Log("Habilidad desbloqueada: " + skillToUnlock.skillName);
            DestroyPickeable();
        }
    }

    public void DestroyPickeable()
    {
        ParticleManager.SpawnParticles(skillToUnlock.particleName, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}