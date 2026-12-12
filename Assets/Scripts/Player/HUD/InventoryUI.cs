using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private SkillUnlockManager skillManager;
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private KeyDoorManager keyDoorManager;

    [Header("Ability Icons")]

    [SerializeField] private GameObject dashIcon;
    [SerializeField] private GameObject doubleJumpIcon;
    [SerializeField] private GameObject hookIcon;
    [SerializeField] private GameObject wallSkillIcon;

    [Header("Collectables")]

    [SerializeField] private GameObject keysIcon;
    [SerializeField] private TextMeshProUGUI numberOfKeysText;
    [SerializeField] private GameObject upgradesIcon;
    [SerializeField] private TextMeshProUGUI numberOfUpgradesText;

    private bool firstUpgradeUnlocked = false;
    private bool firstKeyUnlocked = false;

    private void Awake()
    {
        skillManager = FindAnyObjectByType<SkillUnlockManager>();
        characterStats = FindAnyObjectByType<CharacterStats>();
        keyDoorManager = FindAnyObjectByType<KeyDoorManager>();
    }

    private void Start()
    {
        characterStats.OnUpgradeChanged += UpdateNumberOfUpgradesText;
        keyDoorManager.OnKeyChanged += UpdateNumberOfKeys;
    }

    private void LateUpdate()
    {
        UpdateDash();
        UpdateDoubleJump();
        UpdateHook();
        UpdateWallSkill();
    }

    private void OnDestroy()
    {
        characterStats.OnUpgradeChanged -= UpdateNumberOfUpgradesText;
        keyDoorManager.OnKeyChanged -= UpdateNumberOfKeys;
    }

    private void UpdateDash()
    {
        bool unlocked = skillManager.IsSkillUnlocked("DASH");

        dashIcon.SetActive(unlocked);
    }

    private void UpdateDoubleJump()
    {
        bool unlocked = skillManager.IsSkillUnlocked("DOUBLE_JUMP");

        doubleJumpIcon.SetActive(unlocked);
    }

    private void UpdateHook()
    {
        bool unlocked = skillManager.IsSkillUnlocked("GANCHO");

        hookIcon.SetActive(unlocked);
    }

    private void UpdateWallSkill()
    {
        bool unlocked = skillManager.IsSkillUnlocked("WALL_SKILL");

        wallSkillIcon.SetActive(unlocked);
    }

    public void UpdateNumberOfUpgradesText()
    {
        if (!firstUpgradeUnlocked)
        {
            firstUpgradeUnlocked = true;
            upgradesIcon.SetActive(true);
        }

        numberOfUpgradesText.text = characterStats.HealthUpgradeTokens.ToString();
    }

    public void UpdateNumberOfKeys()
    {
        if (!firstKeyUnlocked)
        {
            firstKeyUnlocked = true;
            keysIcon.SetActive(true);
        }

        numberOfKeysText.text = keyDoorManager.Keys.Count.ToString();
    }
}