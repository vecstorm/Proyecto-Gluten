using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Gestiona las herramientas de desarrollo y los modificadores
/// utilizados durante las pruebas del juego.
/// </summary>
public class DeveloperController : MonoBehaviour
{
    #region Singleton

    public static DeveloperController Instance { get; private set; }

    #endregion

    #region Configuration

    [Header("Developer Menu")]

    [SerializeField] private GameObject developerPanel;
    [SerializeField] private Key menuKey = Key.F10;

    [Header("Player Modifiers")]

    [SerializeField] private bool godMode;
    [SerializeField] private bool flyMode;
    [SerializeField] private bool noClipMode;

    [SerializeField, Range(1, 5)]
    private int flySpeedMultiplier = 1;

    [SerializeField, Range(1, 10)]
    private int damageMultiplier = 1;

    #endregion

    #region Properties

    public static bool GodMode =>
        Instance != null && Instance.godMode;

    public static bool FlyMode =>
        Instance != null && Instance.flyMode;

    public static bool NoClipMode =>
    Instance != null && Instance.noClipMode;

    public static float FlySpeedMultiplier =>
        Instance != null ? Instance.flySpeedMultiplier : 1f;

    public static float DamageMultiplier =>
        Instance != null ? Instance.damageMultiplier : 1f;

    public bool IsMenuOpen =>
        developerPanel != null && developerPanel.activeSelf;

    #endregion

    #region Unity Callbacks

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (developerPanel != null)
            developerPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current[menuKey].wasPressedThisFrame)
        {
            ToggleMenu();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    #endregion

    #region Developer Menu

    public void ToggleMenu()
    {
        if (developerPanel == null)
            return;

        developerPanel.SetActive(!developerPanel.activeSelf);
    }

    #endregion

    #region Player Modifiers

    public void SetGodMode(bool value)
    {
        godMode = value;
    }

    public void SetFlyMode(bool value)
    {
        flyMode = value;
    }

    public void SetNoClipMode(bool value)
    {
        noClipMode = value;
    }

    public void SetFlySpeedMultiplier(int value)
    {
        flySpeedMultiplier = Mathf.Clamp(value, 1, 5);
    }

    public void SetDamageMultiplier(int value)
    {
        damageMultiplier = Mathf.Clamp(value, 1, 10);
    }

    public void ResetModifiers()
    {
        SetGodMode(false);
        SetFlyMode(false);
        SetNoClipMode(false);
        SetFlySpeedMultiplier(1);
        SetDamageMultiplier(1);
    }

    #endregion

    #region Scene Management

    /// <summary>
    /// Devuelve las escenas registradas en el gestor de escenas.
    /// </summary>
    public List<string> GetAvailableScenes()
    {
        if (ChangeSceneManager.Instance == null)
            return new List<string>();

        return new List<string>(
            ChangeSceneManager.Instance.GetSceneNames()
        );
    }

    /// <summary>
    /// Carga la escena seleccionada desde el menú de desarrollador.
    /// </summary>
    public void TeleportToScene(string sceneName)
    {
        if (ChangeSceneManager.Instance == null)
        {
            Debug.LogWarning("ChangeSceneManager no disponible.");
            return;
        }

        ChangeSceneManager.Instance.ChangeSceneFromDeveloper(sceneName);
    }

    #endregion

    #region Skill Management

    /// <summary>
    /// Obtiene el gestor de habilidades del jugador actual.
    /// </summary>
    private SkillUnlockManager GetSkillManager()
    {
        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        return player != null ? player.SkillManager : null;
    }

    /// <summary>
    /// Comprueba si una habilidad está desbloqueada.
    /// </summary>
    public bool IsSkillUnlocked(string skillID)
    {
        SkillUnlockManager skillManager = GetSkillManager();

        return skillManager != null &&
               skillManager.IsSkillUnlocked(skillID);
    }

    /// <summary>
    /// Bloquea o desbloquea una habilidad del jugador.
    /// </summary>
    public void SetSkillUnlocked(string skillID, bool unlocked)
    {
        SkillUnlockManager skillManager = GetSkillManager();

        if (skillManager == null)
            return;

        skillManager.SetSkillUnlocked(skillID, unlocked);
    }

    /// <summary>
    /// Desbloquea las cuatro habilidades del jugador.
    /// </summary>
    public void UnlockAllSkills()
    {
        SetSkillUnlocked("DOUBLE_JUMP", true);
        SetSkillUnlocked("DASH", true);
        SetSkillUnlocked("GANCHO", true);
        SetSkillUnlocked("WALL_SKILL", true);
    }

    /// <summary>
    /// Bloquea las cuatro habilidades del jugador.
    /// </summary>
    public void LockAllSkills()
    {
        SetSkillUnlocked("DOUBLE_JUMP", false);
        SetSkillUnlocked("DASH", false);
        SetSkillUnlocked("GANCHO", false);
        SetSkillUnlocked("WALL_SKILL", false);
    }

    #endregion
}