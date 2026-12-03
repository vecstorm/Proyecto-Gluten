using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Gestiona la interfaz del menú de desarrollador.
/// Conecta los elementos visuales con DeveloperController.
/// </summary>
public class DeveloperMenuUI : MonoBehaviour
{
    #region References

    [Header("Controller")]

    [SerializeField] private DeveloperController developerController;

    [Header("Toggles")]

    [SerializeField] private Toggle godModeToggle;
    [SerializeField] private Toggle flyModeToggle;
    [SerializeField] private Toggle noClipModeToggle;

    [Header("Sliders")]

    [SerializeField] private Slider flySpeedSlider;
    [SerializeField] private Slider damageSlider;

    [Header("Slider Values")]

    [SerializeField] private TMP_Text flySpeedValue;
    [SerializeField] private TMP_Text damageValue;

    [Header("Scene Teleport")]

    [SerializeField] private TMP_Dropdown sceneDropdown;
    [SerializeField] private Button teleportButton;

    [Header("Buttons")]

    [SerializeField] private Button resetButton;
    [SerializeField] private Button closeButton;

    [Header("Skills")]

    [SerializeField] private Toggle doubleJumpToggle;
    [SerializeField] private Toggle dashToggle;
    [SerializeField] private Toggle hookToggle;
    [SerializeField] private Toggle wallSkillToggle;

    [SerializeField] private Button unlockAllSkillsButton;
    [SerializeField] private Button lockAllSkillsButton;

    #endregion

    #region State

    /// <summary>
    /// Lista de escenas disponibles para el teletransporte.
    /// </summary>
    private List<string> availableScenes = new List<string>();

    #endregion

    #region Unity Callbacks

    private void OnEnable()
    {
        RegisterListeners();

        RefreshInterface();
        RefreshSceneDropdown();
    }

    private void OnDisable()
    {
        UnregisterListeners();
    }

    #endregion

    #region UI Listeners

    /// <summary>
    /// Conecta los eventos de la interfaz.
    /// </summary>
    private void RegisterListeners()
    {
        godModeToggle.onValueChanged.AddListener(OnGodModeChanged);
        flyModeToggle.onValueChanged.AddListener(OnFlyModeChanged);
        noClipModeToggle.onValueChanged.AddListener(OnNoClipModeChanged);

        flySpeedSlider.onValueChanged.AddListener(OnFlySpeedChanged);
        damageSlider.onValueChanged.AddListener(OnDamageChanged);

        teleportButton.onClick.AddListener(TeleportToSelectedScene);
        resetButton.onClick.AddListener(ResetModifiers);
        closeButton.onClick.AddListener(CloseMenu);

        doubleJumpToggle.onValueChanged.AddListener(OnDoubleJumpChanged);
        dashToggle.onValueChanged.AddListener(OnDashChanged);
        hookToggle.onValueChanged.AddListener(OnHookChanged);
        wallSkillToggle.onValueChanged.AddListener(OnWallSkillChanged);

        unlockAllSkillsButton.onClick.AddListener(UnlockAllSkills);
        lockAllSkillsButton.onClick.AddListener(LockAllSkills);
    }

    /// <summary>
    /// Elimina los eventos al cerrar el menú para evitar duplicados.
    /// </summary>
    private void UnregisterListeners()
    {
        godModeToggle.onValueChanged.RemoveListener(OnGodModeChanged);
        flyModeToggle.onValueChanged.RemoveListener(OnFlyModeChanged);
        noClipModeToggle.onValueChanged.RemoveListener(OnNoClipModeChanged);

        flySpeedSlider.onValueChanged.RemoveListener(OnFlySpeedChanged);
        damageSlider.onValueChanged.RemoveListener(OnDamageChanged);

        teleportButton.onClick.RemoveListener(TeleportToSelectedScene);
        resetButton.onClick.RemoveListener(ResetModifiers);
        closeButton.onClick.RemoveListener(CloseMenu);

        doubleJumpToggle.onValueChanged.RemoveListener(OnDoubleJumpChanged);
        dashToggle.onValueChanged.RemoveListener(OnDashChanged);
        hookToggle.onValueChanged.RemoveListener(OnHookChanged);
        wallSkillToggle.onValueChanged.RemoveListener(OnWallSkillChanged);

        unlockAllSkillsButton.onClick.RemoveListener(UnlockAllSkills);
        lockAllSkillsButton.onClick.RemoveListener(LockAllSkills);
    }

    #endregion

    #region Player Modifiers

    private void OnGodModeChanged(bool value)
    {
        developerController.SetGodMode(value);
    }

    private void OnFlyModeChanged(bool value)
    {
        developerController.SetFlyMode(value);
    }

    private void OnNoClipModeChanged(bool value)
    {
        developerController.SetNoClipMode(value);
    }

    private void OnFlySpeedChanged(float value)
    {
        int multiplier = Mathf.RoundToInt(value);

        developerController.SetFlySpeedMultiplier(multiplier);

        flySpeedSlider.SetValueWithoutNotify(multiplier);

        UpdateSliderValues();
    }

    private void OnDamageChanged(float value)
    {
        int multiplier = Mathf.RoundToInt(value);

        developerController.SetDamageMultiplier(multiplier);

        damageSlider.SetValueWithoutNotify(multiplier);

        UpdateSliderValues();
    }

    /// <summary>
    /// Actualiza los textos de los multiplicadores.
    /// </summary>
    private void UpdateSliderValues()
    {
        flySpeedValue.text =
            $"x{DeveloperController.FlySpeedMultiplier:0}";

        damageValue.text =
            $"x{DeveloperController.DamageMultiplier:0}";
    }

    /// <summary>
    /// Restablece todos los modificadores.
    /// </summary>
    private void ResetModifiers()
    {
        developerController.ResetModifiers();

        RefreshInterface();
    }

    #endregion

    #region Scene Teleport

    /// <summary>
    /// Rellena el desplegable con las escenas disponibles.
    /// </summary>
    private void RefreshSceneDropdown()
    {
        availableScenes = developerController.GetAvailableScenes();

        sceneDropdown.ClearOptions();

        if (availableScenes.Count == 0)
        {
            sceneDropdown.AddOptions(
                new List<string> { "No scenes available" }
            );

            sceneDropdown.interactable = false;
            teleportButton.interactable = false;

            return;
        }

        sceneDropdown.AddOptions(availableScenes);

        // Obtenemos el nombre de la escena actual.
        string currentScene = SceneManager.GetActiveScene().name;

        // Buscamos su posición en la lista de escenas.
        int currentSceneIndex = availableScenes.IndexOf(currentScene);

        // Seleccionamos la escena actual si está registrada.
        sceneDropdown.SetValueWithoutNotify(
            currentSceneIndex >= 0 ? currentSceneIndex : 0
        );

        sceneDropdown.RefreshShownValue();

        sceneDropdown.interactable = true;
        teleportButton.interactable = true;
    }

    /// <summary>
    /// Teletransporta al jugador a la escena seleccionada.
    /// </summary>
    private void TeleportToSelectedScene()
    {
        int selectedIndex = sceneDropdown.value;

        if (selectedIndex < 0 ||
            selectedIndex >= availableScenes.Count)
        {
            return;
        }

        string sceneName = availableScenes[selectedIndex];

        developerController.TeleportToScene(sceneName);
    }

    #endregion

    #region Interface

    /// <summary>
    /// Sincroniza la interfaz con los modificadores actuales.
    /// </summary>
    private void RefreshInterface()
    {
        godModeToggle.SetIsOnWithoutNotify(
            DeveloperController.GodMode
        );

        flyModeToggle.SetIsOnWithoutNotify(
            DeveloperController.FlyMode
        );

        noClipModeToggle.SetIsOnWithoutNotify(
            DeveloperController.NoClipMode
        );

        flySpeedSlider.SetValueWithoutNotify(
            DeveloperController.FlySpeedMultiplier
        );

        damageSlider.SetValueWithoutNotify(
            DeveloperController.DamageMultiplier
        );

        UpdateSliderValues();
        RefreshSkills();
    }

    /// <summary>
    /// Cierra el menú de desarrollador.
    /// </summary>
    private void CloseMenu()
    {
        if (developerController.IsMenuOpen)
            developerController.ToggleMenu();
    }

    #endregion

    #region Skills

    private void OnDoubleJumpChanged(bool value)
    {
        developerController.SetSkillUnlocked("DOUBLE_JUMP", value);
        RefreshSkills();
    }

    private void OnDashChanged(bool value)
    {
        developerController.SetSkillUnlocked("DASH", value);
        RefreshSkills();
    }

    private void OnHookChanged(bool value)
    {
        developerController.SetSkillUnlocked("GANCHO", value);
        RefreshSkills();
    }

    private void OnWallSkillChanged(bool value)
    {
        developerController.SetSkillUnlocked("WALL_SKILL", value);
        RefreshSkills();
    }

    private void UnlockAllSkills()
    {
        developerController.UnlockAllSkills();

        RefreshSkills();
    }

    private void LockAllSkills()
    {
        developerController.LockAllSkills();

        RefreshSkills();
    }

    /// <summary>
    /// Sincroniza los toggles con las habilidades reales del jugador.
    /// </summary>
    private void RefreshSkills()
    {
        doubleJumpToggle.SetIsOnWithoutNotify(
            developerController.IsSkillUnlocked("DOUBLE_JUMP")
        );

        dashToggle.SetIsOnWithoutNotify(
            developerController.IsSkillUnlocked("DASH")
        );

        hookToggle.SetIsOnWithoutNotify(
            developerController.IsSkillUnlocked("GANCHO")
        );

        wallSkillToggle.SetIsOnWithoutNotify(
            developerController.IsSkillUnlocked("WALL_SKILL")
        );
    }

    #endregion
}