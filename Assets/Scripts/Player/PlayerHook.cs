using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Estados posibles del sistema de gancho.
/// Controlan todo el ciclo de vida del gancho desde que se dispara hasta que vuelve a estar disponible.
/// </summary>
public enum HookState { Ready, Preparing, Shooting, Retracting, Pulling }

/// <summary>
/// Gestiona todo el control del gancho del jugador.
/// </summary>
public class PlayerHook : MonoBehaviour
{
    #region Variables

    #region References

    [Header("References")]

    [Tooltip("RigidBody del jugador que será desplazado por el gancho")]
    [SerializeField] private Rigidbody2D playerRb;

    [Tooltip("Punto desde el cual se dispara el gancho")]
    [SerializeField] private Transform hookOrigin;

    [Tooltip("Representación visual del gancho")]
    [SerializeField] private Transform hookVisual;

    [Header("Hook Visuals")]

    [SerializeField] private SpriteRenderer hookRenderer;
    [SerializeField] private SpriteRenderer ropeRenderer;

    [SerializeField] private Sprite hookLaunchSprite;
    [SerializeField] private Sprite hookAttachedSprite;

    [SerializeField] private Transform ropeVisual;

    private Vector2 pendingHookDirection;

    private HookPoint pendingHookTarget;

    public Vector2 PendingHookDirection => pendingHookDirection;

    private FMOD.Studio.EventInstance hookPullInstance;

    #endregion

    #region Hook Settings

    [Header("Hook Settings")]

    [Tooltip("Velocidad a la que viaja el gancho")]
    [SerializeField] private float hookSpeed = 20f;

    [Tooltip("Distancia máxima que puede recorrer el gancho")]
    [SerializeField] private float maxDistance = 10f;

    [Tooltip("Velocidad a la que el jugador es atraído hacia el punto de enganche")]
    [SerializeField] private float pullSpeed = 20f;

    [Tooltip("Tiempo de reutilización del gancho")]
    [SerializeField] private float cooldown = 1f;

    [Tooltip("Tiempo máximo que el gancho puede permanecer activo antes de volver")]
    [SerializeField] private float maxHookTravelTime = 2f;

    #endregion

    #region Homing

    [Header("Homing")]

    [Tooltip("Radio dentro del cual se buscarán automáticamente puntos de enganche")]
    [SerializeField] private float homingRadius = 6f;

    #endregion

    #region Layers

    [Header("Layers")]

    [Tooltip("Capas con las que el gancho puede colisionar")]
    [SerializeField] private LayerMask collisionLayer;

    [Tooltip("Capas válidas para engancharse")]
    [SerializeField] private LayerMask hookLayer;

    #endregion

    #region Runtime

    [SerializeField] private HookState currentState = HookState.Ready;

    private Vector2 hookDirection;
    private Vector2 hookPosition;
    private Vector2 targetPosition;

    private float travelledDistance;
    private float cooldownTimer;
    private float hookTravelTimer;

    private Transform hookOriginalParent;

    // Transformación original de la cuerda.
    private Transform ropeOriginalParent;
    private Vector3 ropeOriginalLocalPosition;
    private Quaternion ropeOriginalLocalRotation;
    private Vector3 ropeOriginalLocalScale;

    public Vector2 HookDirection => hookDirection;

    #endregion

    #region Hook Point Tracking

    private readonly HashSet<HookPoint> highlightedPoints = new HashSet<HookPoint>();
    private readonly HashSet<HookPoint> detectedPoints = new HashSet<HookPoint>();

    #endregion

    #region Properties

    public bool IsPulling => currentState == HookState.Pulling;

    public bool IsBusy => currentState != HookState.Ready;

    public bool CanFire => !IsBusy && cooldownTimer <= 0f;

    public bool WasPullingThisStep { get; private set; }

    public HookState CurrentState => currentState;

    /// <summary>
    /// Progreso de recuperación del cooldown del gancho.
    /// </summary>
    public float HookCooldownProgress => IsBusy ? 0f : cooldown > 0f ? 1f - Mathf.Clamp01(cooldownTimer / cooldown) : 1f;

    #endregion

    #endregion

    #region Unity Callbacks

    private void Awake()    
    {
        hookOriginalParent = hookVisual.parent;

        // Guardamos la transformación original de la cuerda.
        if (ropeVisual != null)
        {
            ropeOriginalParent = ropeVisual.parent;
            ropeOriginalLocalPosition = ropeVisual.localPosition;
            ropeOriginalLocalRotation = ropeVisual.localRotation;
            ropeOriginalLocalScale = ropeVisual.localScale;
        }

        hookRenderer.sprite = hookLaunchSprite;

        hookRenderer.enabled = false;
        ropeRenderer.enabled = false;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Dispara el gancho en una dirección determinada.
    /// </summary>
    public bool FireHook(Vector2 direction)
    {
        if (!CanFire)
            return false;

        if (direction.sqrMagnitude < 0.01f)
            return false;

        hookPosition = hookOrigin.position;
        travelledDistance = 0f;

        // Buscamos el punto de enganche más cercano.
        pendingHookTarget = FindNearestHookPoint();

        if (pendingHookTarget != null)
        {
            pendingHookDirection =
                ((Vector2)pendingHookTarget.transform.position - hookPosition).normalized;
        }
        else
        {
            pendingHookDirection = direction.normalized;
        }

        currentState = HookState.Preparing;

        AudioController.Instance.PlayPlayerMovement(PlayerMovementSFX.HookLaunch);

        return true;
    }

    /// <summary>
    /// Inicia el desplazamiento del gancho cuando termina la animación de lanzamiento.
    /// Se llama mediante un Animation Event.
    /// </summary>
    public void LaunchHookFromAnimationEvent()
    {
        if (currentState != HookState.Preparing)
            return;

        hookPosition = hookOrigin.position;

        if (pendingHookTarget != null)
        {
            pendingHookDirection =
                ((Vector2)pendingHookTarget.transform.position - hookPosition).normalized;
        }

        hookDirection = pendingHookDirection;

        travelledDistance = 0f;
        hookTravelTimer = 0f;

        currentState = HookState.Shooting;

        hookRenderer.sprite = hookLaunchSprite;
        hookRenderer.enabled = true;
        ropeRenderer.enabled = true;

        // Separamos el gancho del jugador para evitar que herede su escala.
        hookVisual.SetParent(null, true);

        // Separamos también la cuerda del jugador.
        // Usamos false para no conservar una posible escala negativa heredada.
        if (ropeVisual != null)
        {
            ropeVisual.SetParent(null, false);
            ropeVisual.localScale = Vector3.one;
        }

        UpdateHookVisual();
        UpdateHookRope();
    }

    /// <summary>
    /// Actualiza la lógica del gancho durante FixedUpdate.
    /// </summary>
    public void TickFixed()
    {
        UpdateHookPointHighlights();

        WasPullingThisStep = currentState == HookState.Pulling;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.fixedDeltaTime;

        switch (currentState)
        {
            case HookState.Shooting:
                Shoot();
                break;

            case HookState.Retracting:
                Retract();
                break;

            case HookState.Pulling:
                PullPlayer();
                break;
        }
    }

    /// <summary>
    /// Corta el gancho manualmente.
    /// </summary>
    public void CancelHook()
    {
        if (currentState == HookState.Pulling)
            StopPullingSound();

        if (currentState == HookState.Ready)
            return;

        FinishHook();
    }

    #endregion

    #region Hook Logic

    /// <summary>
    /// Gestiona el viaje del gancho.
    /// </summary>
    private void Shoot()
    {
        hookTravelTimer += Time.fixedDeltaTime;

        if (hookTravelTimer >= maxHookTravelTime)
        {
            StartRetracting();
            return;
        }

        float distance = hookSpeed * Time.fixedDeltaTime;

        distance = Mathf.Min(distance, maxDistance - travelledDistance);

        RaycastHit2D hit = Physics2D.Raycast(
            hookPosition,
            hookDirection,
            distance,
            collisionLayer
        );

        if (hit.collider != null)
        {
            hookPosition = hit.point;
            travelledDistance += hit.distance;

            HookPoint point = hit.collider.GetComponentInParent<HookPoint>();

            bool validHook = point != null &&
                (hookLayer.value & (1 << hit.collider.gameObject.layer)) != 0;

            if (validHook)
            {
                targetPosition = point.transform.position;

                hookRenderer.sprite = hookAttachedSprite;

                AudioController.Instance.PlayPlayerMovement(PlayerMovementSFX.HookAttach);

                hookPullInstance = AudioController.Instance.StartPlayerMovementLoop(
                    PlayerMovementSFX.HookPull
                );

                currentState = HookState.Pulling;

                ParticleManager.SpawnParticles(
                    "HookContact",
                    targetPosition,
                    Quaternion.identity
                );
            }
            else
            {
                StartRetracting();
            }

            UpdateHookVisual();
            UpdateHookRope();

            return;
        }

        hookPosition += hookDirection * distance;
        travelledDistance += distance;

        UpdateHookVisual();
        UpdateHookRope();

        if (travelledDistance >= maxDistance)
            StartRetracting();
    }

    /// <summary>
    /// Hace volver al gancho.
    /// </summary>
    private void Retract()
    {
        hookPosition = Vector2.MoveTowards(
            hookPosition,
            hookOrigin.position,
            hookSpeed * Time.fixedDeltaTime
        );

        UpdateHookVisual();
        UpdateHookRope();

        if (Vector2.Distance(hookPosition, hookOrigin.position) < 0.05f)
            FinishHook();
    }

    /// <summary>
    /// Desplaza al jugador hacia el punto de enganche.
    /// </summary>
    private void PullPlayer()
    {
        hookTravelTimer += Time.fixedDeltaTime;

        if (hookTravelTimer >= maxHookTravelTime)
        {
            StopPullingSound();
            StartRetracting();
            return;
        }

        Vector2 playerPosition = playerRb.position;
        Vector2 direction = (targetPosition - playerPosition).normalized;

        float distance = Vector2.Distance(playerPosition, targetPosition);
        float movement = pullSpeed * Time.fixedDeltaTime;

        playerRb.linearVelocity = direction * pullSpeed;

        UpdateHookRope();

        if (distance <= movement)
        {
            playerRb.linearVelocity = direction * pullSpeed;

            StopPullingSound();
            FinishHook();

            return;
        }
    }

    /// <summary>
    /// Hace un reset al gancho.
    /// </summary>
    private void FinishHook()
    {
        currentState = HookState.Ready;
        cooldownTimer = cooldown;

        hookPosition = hookOrigin.position;

        hookRenderer.enabled = false;
        ropeRenderer.enabled = false;

        hookRenderer.sprite = hookLaunchSprite;

        pendingHookTarget = null;

        // Restauramos el gancho a su padre original.
        if (hookVisual != null)
        {
            hookVisual.SetParent(hookOriginalParent, true);
            hookVisual.localPosition = Vector3.zero;
            hookVisual.localRotation = Quaternion.identity;
        }

        // Restauramos la cuerda a su padre y transformación originales.
        if (ropeVisual != null)
        {
            ropeVisual.SetParent(ropeOriginalParent, false);

            ropeVisual.localPosition = ropeOriginalLocalPosition;
            ropeVisual.localRotation = ropeOriginalLocalRotation;
            ropeVisual.localScale = ropeOriginalLocalScale;
        }

        UpdateHookVisual();
    }

    private void StartRetracting()
    {
        if (currentState == HookState.Retracting)
            return;

        currentState = HookState.Retracting;

        hookRenderer.sprite = hookLaunchSprite;

        AudioController.Instance.PlayPlayerMovement(
            PlayerMovementSFX.HookRetract
        );
    }

    private void StopPullingSound()
    {
        if (!hookPullInstance.isValid())
            return;

        AudioController.Instance.StopSFX(ref hookPullInstance);

        AudioController.Instance.PlayPlayerMovement(
            PlayerMovementSFX.HookRelease
        );
    }

    #endregion

    #region Hook Point Search

    /// <summary>
    /// Busca el punto de enganche más cercano dentro del radio de homing.
    /// </summary>
    private HookPoint FindNearestHookPoint()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            hookOrigin.position,
            homingRadius,
            hookLayer
        );

        HookPoint closestPoint = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D collider in colliders)
        {
            HookPoint point = collider.GetComponentInParent<HookPoint>();

            if (point == null)
                continue;

            float distance = Vector2.Distance(
                hookOrigin.position,
                point.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPoint = point;
            }
        }

        return closestPoint;
    }

    /// <summary>
    /// Controla el resaltado de los puntos de enganche.
    /// </summary>
    private void UpdateHookPointHighlights()
    {
        detectedPoints.Clear();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            hookOrigin.position,
            homingRadius,
            hookLayer
        );

        foreach (Collider2D collider in colliders)
        {
            HookPoint point = collider.GetComponentInParent<HookPoint>();

            if (point != null)
                detectedPoints.Add(point);
        }

        foreach (HookPoint point in highlightedPoints)
        {
            if (point != null && !detectedPoints.Contains(point))
                point.SetInRange(false);
        }

        foreach (HookPoint point in detectedPoints)
        {
            if (point != null && !highlightedPoints.Contains(point))
                point.SetInRange(true);
        }

        highlightedPoints.Clear();

        foreach (HookPoint point in detectedPoints)
            highlightedPoints.Add(point);
    }

    #endregion

    #region Visuals

    /// <summary>
    /// Actualiza la posición visual del gancho.
    /// </summary>
    private void UpdateHookVisual()
    {
        if (hookVisual == null)
            return;

        hookVisual.position = hookPosition;

        float angle = Mathf.Atan2(
            hookDirection.y,
            hookDirection.x
        ) * Mathf.Rad2Deg;

        float offset = hookDirection.x < 0f ? -135f : -45f;

        hookVisual.rotation = Quaternion.Euler(0f, 0f, angle + offset);
    }

    /// <summary>
    /// Coloca y escala la cuerda entre el origen y el gancho.
    /// </summary>
    private void UpdateHookRope()
    {
        if (ropeVisual == null || ropeRenderer == null || ropeRenderer.sprite == null)
            return;

        Vector2 start = hookPosition;
        Vector2 end = hookOrigin.position;

        Vector2 direction = end - start;
        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return;

        // Calculamos la dirección desde el gancho hacia el jugador.
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        // El sprite se orienta directamente hacia el jugador.
        ropeVisual.rotation = Quaternion.Euler(0f, 0f, angle);

        // Escalamos la cuerda manteniendo una escala positiva.
        float spriteWidth = ropeRenderer.sprite.bounds.size.x;

        Vector3 scale = ropeVisual.localScale;
        scale.x = distance / spriteWidth;
        ropeVisual.localScale = scale;

        // El pivote izquierdo permanece en la posición del gancho.
        ropeVisual.position = start;
    }

    #endregion
}