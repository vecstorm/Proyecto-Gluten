using System;
using System.Collections;
using UnityEngine;

public class MiniBossEnemyAI : BossAI
{
    private enum BOSS_STATE { INTRO, IDLE, ATTACK, HEAVY_ATTACK, PREPARING_JUMP, JUMP_ATTACK };

    [Header("States:")]
    [SerializeField] private BOSS_STATE state;
    [SerializeField] private BOSS_STATE defaultState;

    [Header("Intro / Idle:")]
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float introTime = 2f;
    [SerializeField] private float minIdleTime = 1f;
    [SerializeField] private float maxIdleTime = 1.7f;
    [SerializeField] private Transform deathSmokeSpawn;
    [SerializeField] private float introAnimationTime = 1f;

    [Header("Attack:")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackRadius = 3f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDuration = 0.3f;
    [SerializeField] private float attackMovementSpeed = 30f;
    [SerializeField] private float attackMovementDuration = 0.2f;
    [SerializeField] private float attackRecoverDuration = 0.6f;
    [SerializeField] private float attackDelay = 1f;
    [SerializeField] private float attackAnticipationForce = 3f;

    [Header("Heavy Attack:")]
    [SerializeField] private int heavyAttackDamage = 10;
    [SerializeField] private float heavyAttackRadius = 6f;
    [SerializeField] private float heavyAttackDelay = 1f;
    [SerializeField] private float heavyAttackRecoverDuration = 1f;
    [SerializeField] private GameObject spikePrefab;
    [SerializeField] private int spikeDamage = 10;
    [SerializeField] private int spikeAmount = 8;
    [SerializeField] private float spikeRange = 6f;
    [SerializeField] private float spikeLifeTime = 3f;
    [SerializeField] private float spikeSizeMultiplier = 0.3f;

    [Header("Jump Attack:")]
    [SerializeField] private int jumpAttackDamage = 20;
    [SerializeField] private float targetMinDistanceToJump = 10f;
    [SerializeField] private float jumpPreparationTime = 1f;
    [SerializeField] private float jumpHeight = 7f;
    [SerializeField] private float jumpDuration = 3f;
    [SerializeField] private AnimationCurve jumpCurve;
    
    [Header("Patterns:")]
    [SerializeField][Range(0f, 100f)] private float baseAttackProbability = 60f;
    [SerializeField][Range(0f, 100f)] private float multiAttackProbability = 70f;
    [SerializeField] private int maxMultiAttackChain = 3;
    [SerializeField][Range(0f, 100f)] private float heavyAfterJumpProbability = 30f;
    [SerializeField] private float multiJumpHealthTrigger = 20f;
    [SerializeField] private int maxMultiJumpChain = 6;

    [Header("Difficulty:")]
    [SerializeField] private int difficultyLevel = 0;
    [SerializeField, Min(2)] private int healthToDivideDifficulty = 2;
    [SerializeField][Range(-1f, 0f)] private float delayMultiplier = -0.3f;
    [SerializeField][Range(-1f, 0f)] private float recoverDurationMultiplier = -0.4f;
    [SerializeField][Range(0f, 1f)] private float attackMovementDurationMultiplier = 0.2f;
    [SerializeField][Range(-1f, 0f)] private float jumpDurationMultiplier = -0.4f;

    public event Action IdleAnimation;
    public event Action IntroAnimation;
    public event Action AttackPrepareAnimation;
    public event Action AttackAnimation;
    public event Action AttackRecoverAnimation;
    public event Action HeavyAttackPrepareAnimation;
    public event Action HeavyAttackAnimation;
    public event Action HeavyAttackRecoverAnimation;
    public event Action JumpPrepareAnimation;
    public event Action JumpAnimation;
    public event Action JumpLandingAnimation;
    public event Action DeathPrepareAnimation;
    public event Action DeathAnimation;

    private BOSS_STATE lastAttackState;

    private int multiAttackCount = 0;
    private int multiJumpCount = 0;

    private Vector3 jumpStartPosition;
    private Vector3 jumpLandingPosition;
    private Vector3 lastJumpVerticalPosition;

    private bool alreadyAttacking = false;
    private bool attackHitboxActive = false;

    private bool alreadyHeavyAttacking = false;
    private bool heavyAttackHitboxActive = false;

    private bool alreadyJumpAttacking = false;
    private bool alreadyMultiJumpAttacking = false;

    private bool startedIntro = false;

    private bool waitingToAct = false;

    private bool alreadyChangedPhase = false;

    private float healthModule = 0;
    private float timer;
    private Vector3 originalScale;

    #region MAIN LOOP

    private void Awake()
    {
        InitializeBasicComponents();

        defaultState = state;
    }

    private void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation.eulerAngles;

        originalScale = transform.localScale;

        healthModule = characterStats.MaxHealth / (float)healthToDivideDifficulty;

        material = GetComponent<SpriteRenderer>().material;
    }

    private void OnEnable()
    {
        characterStats.OnDeath += ToDead;
        characterStats.OnDamageTaken += CheckHealthLeft;
        characterStats.OnDamageTaken += DamageReaction;
    }

    private void OnDisable()
    {
        ExitCombat();

        characterStats.OnDeath -= ToDead;
        characterStats.OnDamageTaken -= CheckHealthLeft;
        characterStats.OnDamageTaken -= DamageReaction;
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (!bossActive)
        {
            state = defaultState;
            rb.linearVelocity = Vector3.zero;
            transform.position = new Vector3(spawnPosition.x, transform.position.y);
            return;
        }

        switch (state)
        {
            case BOSS_STATE.INTRO:
                OnIntro();
                break;

            case BOSS_STATE.IDLE:
                OnIdle();
                break;

            case BOSS_STATE.ATTACK:
                OnAttack();
                break;

            case BOSS_STATE.HEAVY_ATTACK:
                OnHeavyAttack();
                break;

            case BOSS_STATE.PREPARING_JUMP:
                OnPreparingJump();
                break;

            case BOSS_STATE.JUMP_ATTACK:
                OnJumpAttack();
                break;
        }
    }

    private void OnDrawGizmos()
    {
        if (attackHitboxActive)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
            Gizmos.DrawSphere(transform.position + transform.right * attackRange, attackRadius);

            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position + transform.right * attackRange, attackRadius);
        }

        if (heavyAttackHitboxActive)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
            Gizmos.DrawSphere(transform.position, heavyAttackRadius);

            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(transform.position, heavyAttackRadius);
        }
    }

    #endregion

    #region STATE BEHAVIOUR

    // ========================================================= FUNCIONES DE COMPORTAMIENTO DE ESTADO ========================================================= //

    // Comportamiento en estado INTRO
    private void OnIntro()
    {
        timer += Time.fixedDeltaTime;

        if (timer >= introAnimationTime)
        {
            if (!startedIntro)
            {
                startedIntro = true;

                IntroAnimation?.Invoke();
            }
        }

        if (timer >= introTime)
        {
            EnterCombat();
            ProbabilityToAct(baseAttackProbability, ToAttack, ToPreparingJump);
            timer = 0;
        }
    }

    // Comportamiento en estado IDLE
    private void OnIdle()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        if (PlayerBehind() != invertedDirection) Flip();

        if (!waitingToAct)
        {
            StartCoroutine(WaitToAct());
        }
    }

    // Comportamiento en estado ATTACK
    private void OnAttack()
    {
        if (!alreadyAttacking)
        {
            StartCoroutine(AttackProcess());
        }

        if (attackHitboxActive)
        {
            Vector2 colliderPosition = transform.position + transform.right * attackRange;

            Collider2D[] hits = Physics2D.OverlapCircleAll(colliderPosition, attackRadius);

            CombatDamage damage = new CombatDamage(attackDamage, characterStats, colliderPosition, false);

            CombatManager.MakeDamage(transform, hits, hitTargets, damage);
        }
    }

    // Comportamiento en estado HEAVY_ATTACK
    private void OnHeavyAttack()
    {
        if (!alreadyHeavyAttacking)
        {
            StartCoroutine(HeavyAttackProcess());
        }

        /*if (heavyAttackHitboxActive)
        {
            Vector3 colliderPosition = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(colliderPosition, heavyAttackRadius);

            CombatDamage damage = new CombatDamage(heavyAttackDamage, characterStats, colliderPosition, false);

            CombatManager.MakeDamage(transform, hits, hitTargets, damage);
        }*/
    }

    // Comportamiento en estado PREPARING_JUMP
    private void OnPreparingJump()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        if (PlayerBehind() != invertedDirection) Flip();

        if (!alreadyJumpAttacking)
        {
            StartCoroutine(WaitToJump());
        }
    }

    // Comportamiento en estado JUMP_ATTACK
    private void OnJumpAttack()
    {
        timer += Time.fixedDeltaTime;

        float finalJumpDuration = StatWithMultiplier(jumpDuration, jumpDurationMultiplier);

        Vector3 jumpPosition = Vector3.Lerp(jumpStartPosition, jumpLandingPosition, timer / finalJumpDuration);

        jumpPosition.y += jumpCurve.Evaluate(timer / finalJumpDuration) * jumpHeight;

        rb.MovePosition(jumpPosition);

        if ((jumpPosition.y < lastJumpVerticalPosition.y && GroundBeneath()) || timer >= finalJumpDuration)
        {
            timer = 0f;
            alreadyJumpAttacking = false;

            ParticleManager.SpawnParticlesOnSurface("MiniBossJumpDust", transform.position, Vector3.down, groundLayer);
            AudioController.Instance.PlayMiniBoss(MiniBossSFX.JumpLand, transform);
            JumpLandingAnimation?.Invoke();

            if (alreadyMultiJumpAttacking)
            {
                ToConsecutiveJump();
            }
            else
            {
                ProbabilityToAct(heavyAfterJumpProbability, ToHeavyAttack, ToIdle);
            }
        }

        lastJumpVerticalPosition = jumpPosition;
    }

    #endregion

    #region STATE TRANSITION

    // ========================================================= FUNCIONES DE TRANSICI�N DE ESTADO ========================================================= //

    // Comportamiento de transici�n a IDLE
    private void ToIdle()
    {
        ResetMultiActionCount();
        state = BOSS_STATE.IDLE;
    }

    // Comportamiento de transici�n a ATTACK
    private void ToAttack()
    {
        if (PlayerBehind() != invertedDirection) Flip();
        state = BOSS_STATE.ATTACK;
        lastAttackState = state;
    }

    // Comportamiento de transici�n a PREPARING_JUMP
    private void ToPreparingJump()
    {
        JumpPrepareAnimation?.Invoke();
        state = BOSS_STATE.PREPARING_JUMP;
    }

    // Comportamiento de transici�n a JUMP_ATTACK
    private void ToJump()
    {
        ParticleManager.SpawnParticlesOnSurface("LandingSmoke", transform.position, Vector3.down, groundLayer, 5f);
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.JumpTakeoff, transform);
        JumpAnimation?.Invoke();

        jumpStartPosition = transform.position;
        jumpLandingPosition = new Vector3(targetTransform.position.x, transform.position.y, transform.position.z);

        state = BOSS_STATE.JUMP_ATTACK;
        lastAttackState = state;
    }

    // Comportamiento de transici�n a ATTACK consecutivamente
    private void ToConsecutiveAttack()
    {
        multiAttackCount++;

        if (multiAttackCount < maxMultiAttackChain)
        {
            ToAttack();
        }
        else 
        {
            ToIdle();
        }
    }

    // Comportamiento de transici�n a JUMP_ATTACK consecutivamente
    private void ToConsecutiveJump()
    {
        multiJumpCount++;

        Debug.Log(maxMultiJumpChain + " | " + multiJumpCount);

        if (multiJumpCount <= maxMultiJumpChain)
        {
            ToPreparingJump();
        }
        else
        {
            alreadyMultiJumpAttacking = false;
            ToIdle();
        }
    }

    // Comportamiento de transici�n a HEAVY_ATTACK
    private void ToHeavyAttack()
    {
        if (PlayerBehind() != invertedDirection) Flip();
        state = BOSS_STATE.HEAVY_ATTACK;
        lastAttackState = state;
    }

    #endregion

    #region STATE CONDITION

    // ========================================================= FUNCIONES DE CONDICI�N DE ESTADO ========================================================= //

    // Espera un tiempo definido para decidir que accion realizar
    private IEnumerator WaitToAct()
    {
        waitingToAct = true;

        yield return new WaitForSeconds(UnityEngine.Random.Range(minIdleTime, maxIdleTime));

        if (bossActive)
        {
            DecideAction();
        }

        waitingToAct = false;
    }

    // Decide a que estado cambiar dependiendo de cual ha sido su ultimo ataque realizado
    private void DecideAction()
    {
        switch (lastAttackState)
        {
            case BOSS_STATE.ATTACK:

                if (TargetDistanceExceeds(targetMinDistanceToJump))
                {
                    ToPreparingJump();
                }
                else
                {
                    ProbabilityToAct(baseAttackProbability, ToHeavyAttack, ToAttack);
                }

                break;

            case BOSS_STATE.HEAVY_ATTACK:

                if (TargetDistanceExceeds(targetMinDistanceToJump))
                {
                    ProbabilityToAct(baseAttackProbability, ToPreparingJump, ToAttack);
                }
                else
                {
                    ToAttack();
                }

                break;

            case BOSS_STATE.JUMP_ATTACK:

                if (TargetDistanceExceeds(targetMinDistanceToJump))
                {
                    ToPreparingJump();
                }
                else
                {
                    ProbabilityToAct(baseAttackProbability, ToAttack, ToHeavyAttack);
                }

                break;
        }
    }

    // Devuelve si el objetivo esta a mas distancia que un valor
    private bool TargetDistanceExceeds(float distance)
    {
        if (targetTransform == null) return false;

        return Vector3.Distance(transform.position, targetTransform.position) > distance;
    }

    // Seq�encia de ataque del enemigo
    private IEnumerator AttackProcess()
    {
        alreadyAttacking = true;
        rb.AddForce(-transform.right * attackAnticipationForce, ForceMode2D.Impulse);
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.AttackPrepare, transform);
        AttackPrepareAnimation?.Invoke();

        yield return new WaitForSeconds(StatWithMultiplier(attackDelay, delayMultiplier));

        AttackAnimation?.Invoke();

        attackHitboxActive = true;

        ParticleManager.SpawnParticles("MiniBossSlashEffect", transform, invertedDirection ? 1 : -1);

        rb.linearVelocity = transform.right * attackMovementSpeed;

        AudioController.Instance.PlayMiniBoss(MiniBossSFX.AttackSwing, transform);

        // Limpia los objetivos del ataque anterior
        hitTargets.Clear();

        yield return new WaitForSeconds(StatWithMultiplier(attackMovementDuration, attackMovementDurationMultiplier));

        AttackRecoverAnimation?.Invoke();

        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        yield return new WaitForSeconds(StatWithMultiplier(attackRecoverDuration, recoverDurationMultiplier));

        //Debug.Log("ATTACK PROCESS ENDED");

        attackHitboxActive = false;
        alreadyAttacking = false;

        ProbabilityToAct(multiAttackProbability, ToConsecutiveAttack, ToIdle);
    }

    // Seq�encia de ataque pesado del enemigo
    private IEnumerator HeavyAttackProcess()
    {
        alreadyHeavyAttacking = true;
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.HeavyAttackPrepare, transform);
        HeavyAttackPrepareAnimation?.Invoke();

        yield return new WaitForSeconds(StatWithMultiplier(heavyAttackDelay, delayMultiplier));

        HeavyAttackAnimation?.Invoke();
        heavyAttackHitboxActive = true;

        // Limpia los objetivos del ataque anterior
        hitTargets.Clear();

        StartCoroutine(SpawnSpikes());

        ParticleManager.SpawnParticlesOnSurface("MiniBossHeavyDust", transform.position, Vector3.down, groundLayer, 5f);
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.HeavyAttackImpact, transform);

        yield return new WaitForSeconds(StatWithMultiplier(heavyAttackRecoverDuration, recoverDurationMultiplier));

        HeavyAttackRecoverAnimation?.Invoke();

        //Debug.Log("HEAVY ATTACK PROCESS ENDED");

        heavyAttackHitboxActive = false;
        alreadyHeavyAttacking = false;

        state = BOSS_STATE.IDLE;
    }

    // Tiempo de espera para pasar al estado JUMP_ATTACK
    private IEnumerator WaitToJump()
    {
        alreadyJumpAttacking = true;

        AudioController.Instance.PlayMiniBoss(MiniBossSFX.JumpPrepare, transform);

        yield return new WaitForSeconds(StatWithMultiplier(jumpPreparationTime, delayMultiplier));

        ToJump();
    }

    // Crea dos hileras de pinchos alrededor del enemigo
    private IEnumerator SpawnSpikes()
    {
        float spacing = spikeRange / (spikeAmount / 2);

        for (int i = 0; i < spikeAmount / 2; i++)
        {
            float spikeScale = 1 + (i * spikeSizeMultiplier);

            SpawnSpikeAtOffset((i + 1) * spacing, spikeScale);
            SpawnSpikeAtOffset((-i - 1) * spacing, spikeScale);

            yield return new WaitForSeconds(0.2f);
        }
    }

    // Crea un pincho en el suelo a partir de un raycast
    private void SpawnSpikeAtOffset(float offset, float scaleMultiplier)
    {
        Vector3 rayPoint = new Vector3(transform.position.x + offset, transform.position.y);

        RaycastHit2D hit = Physics2D.Raycast(rayPoint, -Vector3.up, 8f, groundLayer);

        if (hit.collider != null)
        {
            Vector3 spikeSpawnPoint = new Vector3(hit.point.x, hit.point.y, transform.position.z);

            GameObject spike = Instantiate(spikePrefab, spikeSpawnPoint, Quaternion.identity);
            spike.transform.localScale = new Vector3(scaleMultiplier, scaleMultiplier, scaleMultiplier);

            ParticleManager.SpawnParticlesOnSurface("SpikeSpawn", hit.point, Vector3.down, groundLayer);
            AudioController.Instance.PlayMiniBoss(MiniBossSFX.SpikeSpawn, transform);

            spike.GetComponent<AutoDestroy>().SetLifeTime(spikeLifeTime);
            spike.GetComponent<SpikeController>().SetContactDamage(spikeDamage);
        }
    }

    // Devuelve si el jugador esta detras del enemigo o no
    private bool PlayerBehind()
    {
        if (targetTransform == null) return false;

        float deltaX = targetTransform.position.x - transform.position.x;

        return deltaX < 0;
    }

    #endregion

    #region UTILITIES

    // ========================================================= FUNCIONES DE UTILIDAD ========================================================= //

    // Si colisiona con el player, le inflinge da�o
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            hitTargets.Clear();
            CombatDamage damage = new CombatDamage(state != BOSS_STATE.JUMP_ATTACK ? contactDamage : jumpAttackDamage, characterStats, false);
            CombatManager.MakeDamage(transform, collision, hitTargets, damage, characterStats.Team);
        }
    }

    // Reinicia a 0 los contadores de ataques consecutivos
    private void ResetMultiActionCount()
    {
        multiAttackCount = 0;
        multiJumpCount = 0;
    }

    // Calcula el valor de un valor aplicandole un multiplicador que escala con el nivel de dificultad
    private float StatWithMultiplier(float baseStat, float statMultiplier)
    {
        return baseStat + (difficultyLevel * statMultiplier);
    }

    // Comprueba la vida que le queda al enemigo y, si llega a x cantidad, inicia el proceso de a�adir dificultad
    private void CheckHealthLeft()
    {
        if (!HealthCheck()) return;

        alreadyChangedPhase = true;

        StopAllCoroutines();

        alreadyAttacking = false;
        alreadyHeavyAttacking = false;
        alreadyJumpAttacking = false;
        waitingToAct = false;

        alreadyMultiJumpAttacking = true;
        difficultyLevel++;

        ToConsecutiveJump();
    }

    // Devuelve la vida restante del enemigo
    private bool HealthCheck()
    {
        if (alreadyChangedPhase) return false;

        float currenthealth = characterStats.CurrentHealth;

        return currenthealth <= healthToDivideDifficulty;
    }

    // Inicia el proceso de muerte del enemigo
    private void ToDead()
    {
        ExitCombat();

        isDead = true;
        StopAllCoroutines();
        FlashColor();
        StartCoroutine(DeathSequence());
        GetComponent<Collider2D>().enabled = false;
        bossArea.DisableDoors();
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.Death, transform);
        DeathPrepareAnimation?.Invoke();
    }

    // Seq�encia de muerte del mini boss
    private IEnumerator DeathSequence()
    {
        if (!GroundBeneath())
        {
            Debug.Log("MINI BOSS: Esperando contacto con el suelo...");

            yield return new WaitUntil(() => GroundBeneath());

            Debug.Log("MINI BOSS: Contacto con el suelo detectado!");
        }

        yield return new WaitForSeconds(1f);

        ParticleManager.SpawnParticles("MiniBossDeathPreparation", transform.position, Quaternion.identity);

        yield return new WaitForSeconds(3f);

        yield return new WaitForSeconds(1f);

        InvokeEnemyDeath();

        ParticleManager.SpawnParticles("MiniBossDeathExplosion", transform.position, Quaternion.identity);

        DeathAnimation?.Invoke();
    }

    // Instancia las particulas de despues de la muerte del mini boss
    private void SpawnDeathSmoke()
    {
        ParticleManager.SpawnParticles("MiniBossDeathSmoke", deathSmokeSpawn.position, Quaternion.identity);
    }

    // Como reacciona el enemigo al recibir da�o
    private void DamageReaction()
    {
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.Hurt, transform);

        Vector3 damageDirection = (transform.position - characterStats.LastDamagePosition).normalized;
        ParticleManager.SpawnParticles("AttackImpact", transform.position, new Vector3(damageDirection.x, 0, 0));

        FlashColor();
    }

    public override void Kill()
    {
        InstantDeath();
    }

    private void InstantDeath()
    {
        ExitCombat();
        isDead = true;
        GetComponent<Collider2D>().enabled = false;
        bossArea.DisableDoors();
        DeathAnimation?.Invoke();
    }

    // Logica de reseteo del enemigo
    public override void ResetEnemy()
    {
        ExitCombat();

        if (isDead) return;

        if (bossArea != null) 
            bossArea.DisableDoors();

        gameObject.SetActive(true);

        Debug.Log("Boss has been reseted");

        timer = 0;

        targetTransform = null;

        difficultyLevel = 0;
        multiAttackCount = 0;
        multiJumpCount = 0;

        alreadyChangedPhase = false;
        alreadyAttacking = false;
        attackHitboxActive = false;
        alreadyHeavyAttacking = false;
        heavyAttackHitboxActive = false;
        alreadyJumpAttacking = false;
        alreadyMultiJumpAttacking = false;
        waitingToAct = false;
        startedIntro = false;

        IdleAnimation?.Invoke();

        ResetColor();
        localMovement = Vector3.zero;
        externalMovement = Vector3.zero;
        isDead = false;
        bossActive = false;
        state = defaultState;
        characterStats.FullHeal();
        transform.position = spawnPosition;
        transform.rotation = Quaternion.Euler(spawnRotation);
        invertedDirection = transform.rotation == Quaternion.Euler(0, 180, 0);
    }

    #endregion
}
