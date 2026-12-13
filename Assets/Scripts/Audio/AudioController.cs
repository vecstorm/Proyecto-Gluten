using UnityEngine;
using UnityEngine.SceneManagement;

#region SFX

#region Player

/// <summary>
/// Acciones de movimiento del jugador que producen sonido.
/// </summary>
public enum PlayerMovementSFX
{
    Jump,
    DoubleJump,
    Land,
    Dash,
    WallGrab,
    WallSlide,
    WallJump,
    HookLaunch,
    HookAttach,
    HookRetract,
    HookPull,
    HookRelease,
    Footstep
}

/// <summary>
/// Acciones de combate del jugador que producen sonido.
/// </summary>
public enum PlayerCombatSFX
{
    MeleeAttack,
    RangedAttack,
    ParryStart,
    ParrySuccess
}

/// <summary>
/// Eventos relacionados con el estado y la supervivencia del jugador.
/// </summary>
public enum PlayerStatusSFX
{
    Hurt,
    Death,
    Respawn
}

/// <summary>
/// Interacciones del jugador con objetos y elementos del mundo.
/// </summary>
public enum PlayerInteractionSFX
{
    CollectExperience,
    SitAtSavePoint,
    UpgradePoints,
    UnlockAbility,
    OpenDoor,
    CollectKey
}

#endregion

#region Enemies

public enum PatrolEnemySFX
{
    Footstep,
    Hurt,
    Death
}

public enum MeleeEnemySFX
{
    Footstep,
    Hurt,
    Death,
    Stun,
    AttackPrepare,
    Attack
}

public enum FlyingEnemySFX
{
    Flapping,
    Shoot,
    ProjectileMovement,
    ProjectileImpact,
    Transform,
    Charge,
    Explode,
    Hurt,
    Death
}

public enum RangedEnemySFX
{
    Footstep,
    Shoot,
    ProjectileMovement,
    ProjectileImpact,
    Hurt,
    Death
}

public enum MiniBossSFX
{
    Intro,
    AttackPrepare,
    AttackSwing,
    HeavyAttackPrepare,
    HeavyAttackImpact,
    SpikeSpawn,
    JumpPrepare,
    JumpTakeoff,
    JumpLand,
    Hurt,
    Death
}

public enum FinalBossSFX
{
    Intro,
    BodyMovement,
    MoveArm,
    PunchSwing,
    PunchImpact,
    SlamSwing,
    SlamImpact,
    DebrisSpawn,
    DebrisFalling,
    DebrisImpact,
    CannonPrepare,
    CannonLoad,
    CannonShoot,
    HelmetOpen,
    HelmetClose,
    ChestOpen,
    ChestClose,
    ArmourBreak,
    ArmHurt,
    HeadHurt,
    Stun,
    Death
}

#endregion

#region UI

/// <summary>
/// Interacciones con los elementos de la interfaz.
/// </summary>
public enum UISFX
{
    ButtonHover,
    ButtonClick,
    Play
}

#endregion

#endregion

public class AudioController : MonoBehaviour
{
    #region Singleton
    public static AudioController Instance { get; private set; }

    #endregion

    #region FMOD Events

    [Header("Music")]
    [SerializeField] private FMODUnity.EventReference level0Song;
    [SerializeField] private FMODUnity.EventReference level1Song;
    [SerializeField] private FMODUnity.EventReference level2Song;

    [Header("Player")]
    [SerializeField] private FMODUnity.EventReference playerMovementSFX;
    [SerializeField] private FMODUnity.EventReference playerCombatSFX;
    [SerializeField] private FMODUnity.EventReference playerStatusSFX;
    [SerializeField] private FMODUnity.EventReference playerInteractionSFX;

    [Header("Enemies")]
    [SerializeField] private FMODUnity.EventReference patrolEnemySFX;
    [SerializeField] private FMODUnity.EventReference meleeEnemySFX;
    [SerializeField] private FMODUnity.EventReference flyingEnemySFX;
    [SerializeField] private FMODUnity.EventReference rangedEnemySFX;

    [Header("Bosses")]
    [SerializeField] private FMODUnity.EventReference miniBossSFX;
    [SerializeField] private FMODUnity.EventReference finalBossSFX;

    [Header("UI")]
    [SerializeField] private FMODUnity.EventReference uiSFX;

    #endregion

    #region Music Instances

    private FMOD.Studio.EventInstance level0Instance;
    private FMOD.Studio.EventInstance level1Instance;
    private FMOD.Studio.EventInstance level2Instance;
    private FMOD.Studio.EventInstance creditsSongInstance;

    #endregion

    private int activeMusicLevel = -1;
    private bool musicInitialized = false;
    private int currentMusicState = 0;

    [Header("Music Scene Configuration")]

    [SerializeField] private string menuSceneName = "SceneMenus";

    [SerializeField] private string[] level0Scenes;
    [SerializeField] private string[] level1Scenes;
    [SerializeField] private string[] level2Scenes;

    #region Singleton

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CreateMusicInstances();
    }

    private void OnEnable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        StopAndRelease(ref level0Instance);
        StopAndRelease(ref level1Instance);
        StopAndRelease(ref level2Instance);
        StopAndRelease(ref creditsSongInstance);

        Instance = null;
    }

    #endregion

    #region Music

    private void Start()
    {
        musicInitialized = true;

        UpdateMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void CreateMusicInstances()
    {
        level0Instance = FMODUnity.RuntimeManager.CreateInstance(level0Song);
        level1Instance = FMODUnity.RuntimeManager.CreateInstance(level1Song);
        level2Instance = FMODUnity.RuntimeManager.CreateInstance(level2Song);
    }

    public void SetCurrentMusicState(int state)
    {
        currentMusicState = Mathf.Clamp(state, 0, 2);

        switch (activeMusicLevel)
        {
            case 0:
                SetLevel0MusicState(currentMusicState);
                break;

            case 1:
                SetLevel1MusicState(currentMusicState);
                break;

            case 2:
                SetLevel2MusicState(currentMusicState);
                break;
        }
    }

    public void PlayCurrentSong()
    {
        switch (activeMusicLevel)
        {
            case 0:
                PlayMusicLevel0();
                break;

            case 1:
                PlayMusicLevel1();
                break;

            case 2:
                PlayMusicLevel2();
                break;
        }
    }

    public void PlayMusicLevel0()
    {
        StopMusicInstances();

        activeMusicLevel = 0;

        level0Instance.setParameterByName(
            "TutorialMusicState",
            currentMusicState
        );

        level0Instance.start();
    }

    public void PlayMusicLevel1()
    {
        StopMusicInstances();

        activeMusicLevel = 1;

        level1Instance.setParameterByName(
            "Level1MusicState",
            currentMusicState
        );

        level1Instance.start();
    }

    public void PlayMusicLevel2()
    {
        StopMusicInstances();

        activeMusicLevel = 2;

        level2Instance.setParameterByName(
            "Level2MusicState",
            currentMusicState
        );

        level2Instance.start();
    }

    private void StopMusicInstances()
    {
        StopInstance(level0Instance);
        StopInstance(level1Instance);
        StopInstance(level2Instance);
    }

    /// <summary>
    /// Pausa o reanuda la música principal.
    /// </summary>
    public void PauseAndResumeMainSong()
    {
        if (level0Instance.getPaused(out bool paused0) == FMOD.RESULT.OK)
        {
            level0Instance.setPaused(!paused0);
        }

        if (level1Instance.getPaused(out bool paused1) == FMOD.RESULT.OK)
        {
            level1Instance.setPaused(!paused1);
        }

        if (level2Instance.getPaused(out bool paused2) == FMOD.RESULT.OK)
        {
            level2Instance.setPaused(!paused2);
        }
    }

    /// <summary>
    /// Cambia la sección musical mediante el parámetro MusicState de FMOD.
    /// 0 = Primera sección.
    /// 1 = Segunda sección.
    /// 2 = Tercera sección.
    /// </summary>
    public void SetLevel0MusicState(int state)
    {
        if (!level0Instance.isValid())
        {
            Debug.LogWarning("No existe una instancia válida de música.");
            return;
        }

        state = Mathf.Clamp(state, 0, 2);

        level0Instance.setParameterByName("TutorialMusicState", state);
    }

    public void SetLevel1MusicState(int state)
    {
        if (!level1Instance.isValid())
        {
            Debug.LogWarning("No existe una instancia válida de música.");
            return;
        }

        state = Mathf.Clamp(state, 0, 2);

        level1Instance.setParameterByName("Level1MusicState", state);
    }

    public void SetLevel2MusicState(int state)
    {
        if (!level2Instance.isValid())
        {
            Debug.LogWarning("No existe una instancia válida de música.");
            return;
        }

        state = Mathf.Clamp(state, 0, 2);

        level2Instance.setParameterByName("Level2MusicState", state);
    }

    /// <summary>
    /// Actualiza la música cuando se carga una nueva escena.
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // La primera escena se gestiona desde Start.
        if (!musicInitialized)
            return;

        UpdateMusicForScene(scene.name);
    }

    /// <summary>
    /// Gestiona la canción y el estado musical según la escena.
    /// </summary>
    private void UpdateMusicForScene(string sceneName)
    {
        // Menú principal: mantener la canción actual
        // y cambiar al estado musical de menú.
        if (sceneName == menuSceneName)
        {
            // Si acabamos de iniciar el juego.
            if (activeMusicLevel == -1)
            {
                currentMusicState = 0;

                // Música del tutorial por defecto.
                int targetMenuLevel = 0;

                // Obtener el nivel musical de la partida guardada.
                if (GameSave.data != null && GameSave.data.hasSave)
                {
                    int savedMusicLevel =
                        GetMusicLevelForScene(GameSave.data.sceneName);

                    if (savedMusicLevel != -1)
                        targetMenuLevel = savedMusicLevel;
                }

                Debug.Log(
                    $"[AudioController] Música inicial del menú: Nivel {targetMenuLevel}"
                );

                switch (targetMenuLevel)
                {
                    case 0:
                        PlayMusicLevel0();
                        break;

                    case 1:
                        PlayMusicLevel1();
                        break;

                    case 2:
                        PlayMusicLevel2();
                        break;
                }
            }
            else
            {
                // Si volvemos desde una partida,
                // mantener la canción actual.
                SetCurrentMusicState(0);
            }

            return;
        }

        int targetMusicLevel = GetMusicLevelForScene(sceneName);

        // Si la escena no está configurada,
        // mantener la música y el estado actuales.
        if (targetMusicLevel == -1)
        {
            Debug.LogWarning(
                $"[AudioController] Escena sin música asignada: {sceneName}"
            );

            return;
        }

        // Si pertenece al mismo nivel, mantener la canción
        // y establecer el estado musical de juego.
        if (targetMusicLevel == activeMusicLevel)
        {
            SetCurrentMusicState(1);
            return;
        }

        // Si cambia de nivel, reproducir la nueva canción
        // directamente en el estado musical de juego.
        currentMusicState = 1;

        switch (targetMusicLevel)
        {
            case 0:
                PlayMusicLevel0();
                break;

            case 1:
                PlayMusicLevel1();
                break;

            case 2:
                PlayMusicLevel2();
                break;
        }
    }

    /// <summary>
    /// Devuelve el nivel musical asociado a una escena.
    /// </summary>
    private int GetMusicLevelForScene(string sceneName)
    {
        if (level0Scenes != null &&
            System.Array.IndexOf(level0Scenes, sceneName) >= 0)
            return 0;

        if (level1Scenes != null &&
            System.Array.IndexOf(level1Scenes, sceneName) >= 0)
            return 1;

        if (level2Scenes != null &&
            System.Array.IndexOf(level2Scenes, sceneName) >= 0)
            return 2;

        return -1;
    }

    #endregion

    #region Generic SFX Methods

    /// <summary>
    /// Reproduce un sonido puntual y libera su instancia.
    /// </summary>
    private void PlayEvent(FMODUnity.EventReference eventReference, string parameterName, int action)
    {
        FMOD.Studio.EventInstance instance = FMODUnity.RuntimeManager.CreateInstance(eventReference);

        instance.setParameterByName(parameterName, action);
        instance.start();
        instance.release();
    }

    /// <summary>
    /// Inicia un sonido que necesita mantenerse activo.
    /// Devuelve la instancia para poder detenerla posteriormente.
    /// </summary>
    private FMOD.Studio.EventInstance StartLoopEvent(FMODUnity.EventReference eventReference, string parameterName, int action)
    {
        FMOD.Studio.EventInstance instance = FMODUnity.RuntimeManager.CreateInstance(eventReference);

        instance.setParameterByName(parameterName, action);
        instance.start();

        return instance;
    }

    private void PlayEvent3D(FMODUnity.EventReference eventReference, string parameterName, int action, Transform source)
    {
        if (source == null)
            return;

        FMOD.Studio.EventInstance instance =
            FMODUnity.RuntimeManager.CreateInstance(eventReference);

        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(source));

        instance.setParameterByName(parameterName, action);

        instance.start();
        instance.release();
    }

    /// <summary>
    /// Detiene y libera una instancia de sonido.
    /// </summary>
    public void StopSFX(ref FMOD.Studio.EventInstance instance)
    {
        if (!instance.isValid())
            return;

        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        instance.release();
        instance.clearHandle();
    }

    private void StopInstance(FMOD.Studio.EventInstance instance)
    {
        if (instance.isValid())
            instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    private void StopAndRelease(ref FMOD.Studio.EventInstance instance)
    {
        if (!instance.isValid())
            return;

        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        instance.release();
        instance.clearHandle();
    }

    #endregion

    #region Player

    public void PlayPlayerMovement(PlayerMovementSFX action)
    {
        PlayEvent(playerMovementSFX, "PlayerMovementActions", (int)action);
    }

    public FMOD.Studio.EventInstance StartPlayerMovementLoop(PlayerMovementSFX action)
    {
        return StartLoopEvent(playerMovementSFX, "PlayerMovementActions", (int)action);
    }

    public void PlayPlayerCombat(PlayerCombatSFX action)
    {
        PlayEvent(playerCombatSFX, "PlayerCombatActions", (int)action);
    }

    public FMOD.Studio.EventInstance PlayPlayerStatus(PlayerStatusSFX action)
    {
        FMOD.Studio.EventInstance instance =
            FMODUnity.RuntimeManager.CreateInstance(playerStatusSFX);

        instance.setParameterByName("PlayerStatusActions", (int)action);
        instance.start();

        return instance;
    }

    public void PlayPlayerInteraction(PlayerInteractionSFX action)
    {
        PlayEvent(playerInteractionSFX, "PlayerInteractionActions", (int)action);
    }

    #endregion

    #region Enemies

    public void PlayPatrolEnemy(PatrolEnemySFX action, Transform source)
    {
        PlayEvent3D(patrolEnemySFX, "PatrolEnemyActions", (int)action, source);
    }

    public void PlayMeleeEnemy(MeleeEnemySFX action, Transform source)
    {
        PlayEvent3D(meleeEnemySFX, "MeleeEnemyActions", (int)action, source);
    }

    public FMOD.Studio.EventInstance PlayFlyingEnemy(FlyingEnemySFX action, Transform source)
    {
        FMOD.Studio.EventInstance instance =
            FMODUnity.RuntimeManager.CreateInstance(flyingEnemySFX);

        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(source));

        instance.setParameterByName("FlyingEnemyActions", (int)action, source);
        instance.start();

        return instance;
    }

    public FMOD.Studio.EventInstance PlayRangedEnemy(RangedEnemySFX action, Transform source)
    {
        FMOD.Studio.EventInstance instance =
            FMODUnity.RuntimeManager.CreateInstance(rangedEnemySFX);

        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(source));

        instance.setParameterByName("RangedEnemyActions", (int)action, source);
        instance.start();

        return instance;
    }

    #endregion

    #region Bosses

    public void PlayMiniBoss(MiniBossSFX action, Transform source)
    {
        PlayEvent3D(miniBossSFX, "MiniBossActions", (int)action, source);
    }

    public FMOD.Studio.EventInstance PlayFinalBoss(FinalBossSFX action, Transform source)
    {
        FMOD.Studio.EventInstance instance =
            FMODUnity.RuntimeManager.CreateInstance(finalBossSFX);

        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(source));

        instance.setParameterByName("FinalBossActions", (int)action, source);
        instance.start();

        return instance;
    }

    #endregion

    #region UI

    public void PlayUI(UISFX action)
    {
        PlayEvent(uiSFX, "UIActions", (int)action);
    }

    #endregion
}