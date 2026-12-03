using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gestiona la representación visual de las habilidades
/// del jugador y sus tiempos de recuperación.
/// </summary>
public class PlayerAbilitiesUI : MonoBehaviour
{
    #region References

    [Header("Player References")]

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerHook playerHook;
    [SerializeField] private SkillUnlockManager skillManager;
    [SerializeField] private PlayerCombat playerCombat;

    [Header("Ability Images")]

    [SerializeField] private Image rangedAttackFill;
    [SerializeField] private Image dashFill;
    [SerializeField] private Image doubleJumpFill;
    [SerializeField] private Image hookFill;
    [SerializeField] private Image wallSkillFill;

    [Header("Ability Containers")]

    [SerializeField] private GameObject dashIcon;
    [SerializeField] private GameObject doubleJumpIcon;
    [SerializeField] private GameObject hookIcon;
    [SerializeField] private GameObject wallSkillIcon;

    #endregion

    #region Configuration

    [Header("Visual Recovery")]

    [Tooltip("Duración visual de la recuperación del doble salto")]
    [SerializeField, Min(0f)]
    private float doubleJumpRecoveryDuration = 0.15f;

    [Tooltip("Duración visual de la recuperación del dash")]
    [SerializeField, Min(0f)]
    private float dashRecoveryDuration = 0.15f;

    #endregion

    #region State

    private float doubleJumpProgress;

    private bool dashWaitingForRecovery;
    private float dashRecoveryProgress = 1f;

    #endregion

    #region Unity Callbacks

    private void OnEnable()
    {
        if (playerMovement != null && skillManager != null)
        {
            doubleJumpProgress =
                skillManager.IsSkillUnlocked("DOUBLE_JUMP") &&
                playerMovement.CanDoubleJump ? 1f : 0f;
        }
    }

    private void LateUpdate()
    {
        if (playerMovement == null ||
            playerHook == null ||
            skillManager == null)
        {
            return;
        }

        if (playerCombat != null && rangedAttackFill != null)
            UpdateRangedAttack();

        UpdateDash();
        UpdateDoubleJump();
        UpdateHook();
        UpdateWallSkill();
    }

    #endregion

    #region Abilities

    /// <summary>
    /// Actualiza el relleno radial del ataque a distancia
    /// según el progreso de su cooldown.
    /// </summary>
    private void UpdateRangedAttack()
    {
        rangedAttackFill.fillAmount = playerCombat.CanRangedAttack
            ? 1f
            : playerCombat.RangedAttackCooldownProgress;
    }

    /// <summary>
    /// Actualiza el relleno radial del Dash.
    /// </summary>
    /// <summary>
    /// Actualiza el relleno radial del Dash.
    /// Gestiona tanto el cooldown real como la recuperación visual.
    /// </summary>
    private void UpdateDash()
    {
        bool unlocked = skillManager.IsSkillUnlocked("DASH");

        dashIcon.SetActive(unlocked);

        if (!unlocked)
        {
            dashWaitingForRecovery = false;
            dashRecoveryProgress = 1f;
            dashFill.fillAmount = 0f;
            return;
        }

        // El Dash está disponible.
        if (playerMovement.CanDash)
        {
            // Si estaba esperando recuperar su uso,
            // iniciamos la recuperación visual.
            if (dashWaitingForRecovery)
            {
                dashWaitingForRecovery = false;
                dashRecoveryProgress = 0f;
            }

            // Animación de recuperación visual.
            if (dashRecoveryDuration <= 0f)
            {
                dashRecoveryProgress = 1f;
            }
            else
            {
                dashRecoveryProgress = Mathf.MoveTowards(
                    dashRecoveryProgress,
                    1f,
                    Time.deltaTime / dashRecoveryDuration
                );
            }

            dashFill.fillAmount = dashRecoveryProgress;
            return;
        }

        float progress = playerMovement.DashCooldownProgress;

        // Reiniciamos la recuperación visual anterior.
        dashRecoveryProgress = 1f;

        // El cooldown ha terminado, pero todavía
        // no hemos recuperado el uso del Dash.
        if (progress >= 1f && !playerMovement.HasDashCharge)
        {
            dashWaitingForRecovery = true;
            dashFill.fillAmount = 0f;
            return;
        }

        // El cooldown real todavía está activo.
        dashWaitingForRecovery = false;
        dashFill.fillAmount = progress;
    }

    /// <summary>
    /// Actualiza la recuperación visual del doble salto.
    /// </summary>
    private void UpdateDoubleJump()
    {
        bool unlocked = skillManager.IsSkillUnlocked("DOUBLE_JUMP");

        doubleJumpIcon.SetActive(unlocked);

        if (!unlocked)
        {
            doubleJumpProgress = 0f;
            return;
        }

        if (!playerMovement.CanDoubleJump)
        {
            doubleJumpProgress = 0f;
        }
        else if (doubleJumpRecoveryDuration <= 0f)
        {
            doubleJumpProgress = 1f;
        }
        else
        {
            doubleJumpProgress = Mathf.MoveTowards(
                doubleJumpProgress,
                1f,
                Time.deltaTime / doubleJumpRecoveryDuration
            );
        }

        doubleJumpFill.fillAmount = doubleJumpProgress;
    }

    /// <summary>
    /// Actualiza el relleno radial del gancho.
    /// </summary>
    private void UpdateHook()
    {
        bool unlocked = skillManager.IsSkillUnlocked("GANCHO");

        hookIcon.SetActive(unlocked);

        if (!unlocked)
            return;

        hookFill.fillAmount = playerHook.CanFire
            ? 1f
            : playerHook.HookCooldownProgress;
    }

    /// <summary>
    /// Actualiza la disponibilidad de las habilidades de pared.
    /// </summary>
    private void UpdateWallSkill()
    {
        bool unlocked = skillManager.IsSkillUnlocked("WALL_SKILL");

        wallSkillIcon.SetActive(unlocked);

        if (!unlocked)
            return;

        wallSkillFill.fillAmount = 1f;
    }

    #endregion
}