using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalBossEnemyAI : BossAI
{
    private enum BOSS_STATE { INTRO, IDLE, STUNNED, SLAMMING, RAINING, SHOOTING, PUNCHING };

    [Header("States:")]
    [SerializeField] private BOSS_STATE state;
    [SerializeField] private BOSS_STATE defaultState;
    [SerializeField] private BOSS_STATE lastAttackState;
    [SerializeField] private bool slamAfterIntro = false;
    [SerializeField] private bool rainAfterIntro = false;
    [SerializeField] private bool shootAfterIntro = false;
    [SerializeField] private bool punchAfterIntro = false;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Armour:")]
    [SerializeField] private int maxArmourHealth = 30;
    [SerializeField] private int currentArmourHealth;

    [Header("Pieces:")]
    [SerializeField] private FinalBossHand leftArm;
    [SerializeField] private FinalBossHand rightArm;
    [SerializeField] private float armSafeTime = 0.3f;
    [SerializeField] private GameObject hookPoints;
    [SerializeField] private GameObject chest;
    [SerializeField] private GameObject neck;
    [SerializeField] private GameObject head;

    [Header("Movement:")]
    [SerializeField] private float movementSpeed = 7f;
    [SerializeField] private float minDistanceToWall = 8f;
    [SerializeField] private float backHandOffset = 2f;
    [SerializeField] private float frontHandOffset = 0.5f;

    [Header("Intro / Idle:")]
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private float introTime = 3f;
    [SerializeField] private float introAnimationTime = 1f;

    [Header("Stunned:")]
    [SerializeField] private int timesStunned = 0;
    [SerializeField] private float stunnedTime = 4f;
    [SerializeField] private float stunnedUnharmedTime = 15f;

    [Header("Slam Attack:")]
    [SerializeField] private int slamDamage = 20;
    [SerializeField] private float handFollowingSpeed = 15f;
    [SerializeField] private float slamHandBeneathDistance = 7f;
    [SerializeField] private float slamFollowDelay = 3f;
    [SerializeField] private float anticipationDistance = 2f;
    [SerializeField] private float slamDelay = 0.6f;
    [SerializeField] private float slammingSpeed = 25f;
    [SerializeField] private float slamRecoveryDelay = 1.5f;
    [SerializeField] private int minSlamProjectiles = 2;
    [SerializeField] private int maxSlamProjectiles = 4;
    [SerializeField] private float minSlamProjectileDistance = 5f;
    [SerializeField] private int knocksToAddDebris = 2;

    [Header("Raining Attack:")]
    [SerializeField] private GameObject fallingDebrisPrefab;
    [SerializeField] private int debrisDamage = 10;
    [SerializeField] private int minDebris = 15;
    [SerializeField] private int maxDebris = 20;
    [SerializeField] private float rainDelay = 1f;
    [SerializeField] private float rainWaitDelay = 1f;
    [SerializeField] private float debrisDelay = 0.4f;
    [SerializeField] private float debrisHorizontalArea = 15f;
    [SerializeField] private float debrisVerticalPosition = 10f;
    [SerializeField] private float minDebrisDistance = 3f;
    [SerializeField] private float rainRecoveryDelay = 2f;

    [Header("Shooting Attack:")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int projectileDamage = 10;
    [SerializeField] private Transform leftArenaCorner;
    [SerializeField] private Transform rightArenaCorner;
    [SerializeField] private float shootingPreparationDelay = 2f;
    [SerializeField] private float projectileSpeed = 7f;
    [SerializeField] private int minShots = 5;
    [SerializeField] private int maxShots = 8;
    [SerializeField] private float shotsDelay = 1f;

    [Header("Punch Attack:")]
    [SerializeField] private int punchDamage = 10;
    [SerializeField] private GameObject punchWarning;
    [SerializeField] private int maxConsecutivePunches = 4;
    [SerializeField] private float punchingSpeed = 30f;
    [SerializeField] private float punchDelay = 1f;
    [SerializeField] private float punchHandBeneathDistance = 10f;
    [SerializeField] private float warningDelay = 0.4f;
    [SerializeField] private float hitboxLifetime = 0.1f;
    [SerializeField] private float punchRecoveryDelay = 1f;

    [Header("Death:")]
    [SerializeField] GameObject pilotPrefab;

    private float anticipation = 0f;

    private bool alreadySlamming = false;
    private bool alreadyRaining = false;
    private bool alreadyShooting = false;
    private bool alreadyPunching = false;
    private bool isFollowing;
    private bool movementEnabled = true;
    private bool damagedWhileStunned = false;

    private int consecutivePunches = 0;

    private bool lastProjectileShot = false;
    private bool startedIntro = false;

    private float timer = 1f;

    private Vector3 spawnChestPosition;
    private Vector3 spawnNeckRotation;
    private Vector3 lastTargetPosition;
    private Vector3 chosenCornerPosition;

    private FinalBossHand primaryBossHand;
    private FinalBossHand secondaryBossHand;

    private FinalBossHand lastHandUsed;

    private List<GameObject> spawneables = new List<GameObject>();

    private Collider2D chestCollider;
    private Rigidbody2D chestRigidBody;

    public event Action IdleAnimation;
    public event Action IntroAnimation;
    public event Action IntroIdleAnimation;
    public event Action OpenAnimation;
    public event Action StunAnimation;
    public event Action CloseAnimation;
    public event Action HurtAnimation;
    public event Action DeathPrepareAnimation;
    public event Action DeathAnimation;

    #region MAIN LOOP

    private void Awake()
    {
        InitializeBasicComponents();

        defaultState = state;
        currentArmourHealth = maxArmourHealth;

        chestCollider = chest.GetComponent<Collider2D>();
        chestRigidBody = chest.GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        characterStats.OnDeath += ToDead;
        characterStats.OnDamageTaken += DamageReaction;
        characterStats.OnDamageBlocked += DamageArmour;
    }

    private void OnDisable()
    {
        ExitCombat();

        characterStats.OnDeath -= ToDead;
        characterStats.OnDamageTaken -= DamageReaction;
        characterStats.OnDamageBlocked -= DamageArmour;
    }

    private void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation.eulerAngles;

        spawnChestPosition = chest.transform.position;
        spawnNeckRotation = neck.transform.rotation.eulerAngles;

        leftArm.SetOwnerBoss(this);
        leftArm.SetSafeTime(armSafeTime);
        rightArm.SetOwnerBoss(this);
        rightArm.SetSafeTime(armSafeTime);

        material = spriteRenderer.material;

        secondaryMaterials.Add(leftArm.GetComponent<SpriteRenderer>().material);
        secondaryMaterials.Add(rightArm.GetComponent<SpriteRenderer>().material);

        timer = introTime;
    }

    private void FixedUpdate()
    {
        if (!bossActive || isDead)
        {
            return;
        }

        switch (state)
        {
            case BOSS_STATE.INTRO:
                OnIntro();
                break;

            case BOSS_STATE.IDLE:
                break;

            case BOSS_STATE.STUNNED:
                OnStunned();
                break;

            case BOSS_STATE.SLAMMING:
                OnSlamming();
                break;

            case BOSS_STATE.RAINING:
                OnRaining();
                break;

            case BOSS_STATE.SHOOTING:
                OnShooting();
                break;

            case BOSS_STATE.PUNCHING:
                OnPunching();
                break;
        }

        if (TargetBehind(targetTransform.position, chest.transform.position))
        {
            FlipObject(neck);
        }
    }

    #endregion

    #region STATE BEHAVIOUR

    // ========================================================= FUNCIONES DE COMPORTAMIENTO DE ESTADO ========================================================= //

    // Comportamiento en estado INTRO
    private void OnIntro()
    {
        timer -= Time.fixedDeltaTime;

        if (timer <= introAnimationTime)
        {
            if (!startedIntro)
            {
                startedIntro = true;

                IntroAnimation?.Invoke();
            }
        }

        if (timer <= 0)
        {
            EnterCombat();
            if (slamAfterIntro)
            {
                ToSlamming();
                return;
            }

            if (rainAfterIntro)
            {
                ToRaining();
                return;
            }

            if (shootAfterIntro)
            {
                ToShooting();
                return;
            }

            if (punchAfterIntro)
            {
                ToPunching();
                return;
            }
        }
    }

    // Comportamiento en estado STUNNED
    private void OnStunned()
    {
        timer -= Time.fixedDeltaTime;

        if (timer <= 0)
        {
            ResetArmour();
            DisarmBoss(false);
            rightArm.SetColliderActive(true);
            leftArm.SetColliderActive(true);
            ToRaining();
            CloseAnimation?.Invoke();
            damagedWhileStunned = false;
        }
    }

    // Comportamiento en estado SLAMMING
    private void OnSlamming()
    {
        if (isFollowing)
        {
            Vector3 targetFollowPosition = new Vector3(targetTransform.position.x, transform.position.y + (slamHandBeneathDistance + anticipation), targetTransform.position.z);

            primaryBossHand.MoveToPosition(targetFollowPosition, handFollowingSpeed);

            lastTargetPosition = targetTransform.position;
        }

        BodyMovement();
    }

    // Comportamiento en estado RAINING
    private void OnRaining()
    {
        if (isFollowing)
        {
            rightArm.MoveToPosition(new Vector3(rightArm.transform.position.x, transform.position.y + 2f, 0), handFollowingSpeed);
            leftArm.MoveToPosition(new Vector3(leftArm.transform.position.x, transform.position.y + 2f, 0), handFollowingSpeed);
            return;
        }

        BodyMovement();
    }

    // Comportamiento en estado SHOOTING
    private void OnShooting()
    {
        if (isFollowing)
        {
            secondaryBossHand.MoveToPosition(chosenCornerPosition, handFollowingSpeed);
            return;
        }

        BodyMovement();
    }

    // Comportamiento en estado PUNCHING
    private void OnPunching()
    {
        if (isFollowing)
        {
            Vector3 targetFollowPosition = new Vector3(targetTransform.position.x, targetTransform.position.y + punchHandBeneathDistance, targetTransform.position.z);

            primaryBossHand.MoveToPosition(targetFollowPosition, slammingSpeed);

            lastTargetPosition = targetTransform.position;
        }

        BodyMovement();
    }

    #endregion

    #region STATE TRANSITION

    // ========================================================= FUNCIONES DE TRANSICI�N DE ESTADO ========================================================= //

    // Comportamiento de transici�n a STUNNED
    private void ToStunned()
    {
        timesStunned++;

        timer = stunnedUnharmedTime;

        DestroyWarnings();

        ResetArmsOffset();

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.Stun, transform);
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.ArmourBreak, transform);
        lastHandUsed = null;

        rightArm.ResetHand();
        rightArm.SetColliderActive(false);
        leftArm.ResetHand();
        leftArm.SetColliderActive(false);

        rightArm.InvokeAnimation("Retract");
        rightArm.InvokeAnimation("Glove");

        leftArm.InvokeAnimation("Retract");
        leftArm.InvokeAnimation("Glove");

        OpenAnimation?.Invoke();

        DisarmBoss(true);
        state = BOSS_STATE.STUNNED;
    }

    // Comportamiento de transici�n a SLAMMING
    private void ToSlamming()
    {
        if (!alreadySlamming)
        {
            alreadySlamming = true;

            primaryBossHand = ClosestHandToTarget(targetTransform.position);
            primaryBossHand.InvokeAnimation("Retract");
            primaryBossHand.InvokeAnimation("Cutter");

            StartCoroutine(SlamProcess());

            state = BOSS_STATE.SLAMMING;
            lastAttackState = state;
        }
    }

    // Comportamiento de transici�n a RAINING
    private void ToRaining()
    {
        if (!alreadyRaining)
        {
            alreadyRaining = true;

            StartCoroutine(RainingProcess());

            state = BOSS_STATE.RAINING;
            lastAttackState = state;
        }
    }

    // Comportamiento de transici�n a SHOOTING
    private void ToShooting()
    {
        if (!alreadyShooting)
        {
            alreadyShooting = true;

            chosenCornerPosition = FarthestArenaCornerToTarget(targetTransform.position);
            secondaryBossHand = FarthestHandToTarget(targetTransform.position);
            secondaryBossHand.InvokeAnimation("Retract");
            secondaryBossHand.InvokeAnimation("Cannon");

            StartCoroutine(ShootingProcess());

            state = BOSS_STATE.SHOOTING;
            lastAttackState = state;
        }
    }

    // Comportamiento de transici�n a PUNCHING
    private void ToPunching()
    {
        if (!alreadyPunching)
        {
            alreadyPunching = true;

            primaryBossHand = ClosestHandToTarget(targetTransform.position);
            
            if (primaryBossHand != lastHandUsed)
            {
                primaryBossHand.InvokeAnimation("Retract");
                primaryBossHand.InvokeAnimation("Spoon");

                if (lastHandUsed != null)
                {
                    lastHandUsed.InvokeAnimation("Retract");
                    lastHandUsed.InvokeAnimation("Glove");
                }

                lastHandUsed = primaryBossHand;
            }

            StartCoroutine(PunchingProcess());

            state = BOSS_STATE.PUNCHING;
            lastAttackState = state;
        }
    }

    #endregion

    #region STATE CONDITION

    // ========================================================= FUNCIONES DE CONDICI�N DE ESTADO ========================================================= //

    // Seq�encia de ataque slam del enemigo
    private IEnumerator SlamProcess()
    {
        isFollowing = true;

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.MoveArm, transform);

        primaryBossHand.transform.Rotate(new Vector3(primaryBossHand == leftArm ? 180 : 0, 0, 90));
        primaryBossHand.BeginSafeTime();

        yield return new WaitForSeconds(slamFollowDelay);

        Vector3 targetSlamDirection = (lastTargetPosition - primaryBossHand.transform.position).normalized;

        anticipation = anticipationDistance;

        yield return new WaitForSeconds(slamDelay);

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.SlamSwing, transform);

        anticipation = 0;

        isFollowing = false;

        primaryBossHand.MoveTillCollision(targetSlamDirection, slammingSpeed);

        yield return new WaitUntil(() => primaryBossHand.ArmCollided);

        ParticleManager.SpawnParticlesOnSurface("BossSlamDust", primaryBossHand.transform.position, Vector3.down, groundLayer);
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.SlamImpact, transform);

        if (timesStunned >= knocksToAddDebris)
        {
            StartCoroutine(DebrisGeneration(minSlamProjectiles, maxSlamProjectiles, minSlamProjectileDistance));
        }
        
        yield return new WaitForSeconds(slamRecoveryDelay);

        primaryBossHand.ResetHand();
        primaryBossHand.InvokeAnimation("Retract");
        primaryBossHand.InvokeAnimation("Glove");
        alreadySlamming = false;

        ProbabilityToAct(100f, ToPunching);
    }

    // Seq�encia de ataque raining del enemigo
    private IEnumerator RainingProcess()
    {
        movementEnabled = false;

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.MoveArm, transform);
        rightArm.InvokeAnimation("Retract");
        rightArm.InvokeAnimation("Glove");

        leftArm.InvokeAnimation("Retract");
        leftArm.InvokeAnimation("Glove");

        yield return new WaitUntil(() => BothArmsOnPosition());

        isFollowing = true;
        movementEnabled = true;

        rightArm.transform.Rotate(new Vector3(0, -180, -200f));
        leftArm.transform.Rotate(new Vector3(0, 180, 200f));

        yield return new WaitForSeconds(rainDelay);

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.CannonPrepare, transform);

        yield return new WaitForSeconds(rainWaitDelay);

        StartCoroutine(DebrisGeneration(minDebris, maxDebris, minDebrisDistance));

        yield return new WaitForSeconds(rainRecoveryDelay);

        isFollowing = false;

        leftArm.ResetHand();
        rightArm.ResetHand();

        alreadyRaining = false;

        ProbabilityToAct(60f, ToShooting, ToPunching);
    }

    // Seq�encia de ataque shooting del enemigo
    private IEnumerator ShootingProcess()
    {
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.MoveArm, transform);

        isFollowing = true;

        bool targetOnLeft = (targetTransform.position.x - chosenCornerPosition.x) < 0;

        secondaryBossHand.transform.Rotate(new Vector3(0, 0, targetOnLeft ? -90 : 90));
        secondaryBossHand.BeginSafeTime();

        yield return new WaitForSeconds(shootingPreparationDelay);

        StartCoroutine(ProjectileGeneration(targetOnLeft ? -Vector3.right : Vector3.right));

        yield return new WaitUntil(() => lastProjectileShot);

        isFollowing = false;
        lastProjectileShot = false;

        secondaryBossHand.ResetHand();
        secondaryBossHand.InvokeAnimation("Retract");
        secondaryBossHand.InvokeAnimation("Glove");

        alreadyShooting = false;

        ProbabilityToAct(100, ToSlamming);
    }

    // Genera un numero de proyectiles que se mueven en una direccion especifica
    private IEnumerator ProjectileGeneration(Vector3 projectileDirection)
    {
        int projectileQuantity = UnityEngine.Random.Range(minShots, maxShots);

        for (int i = 0; i < projectileQuantity; i++)
        {
            GameObject newProjectile = Instantiate(projectilePrefab, secondaryBossHand.ProjectileSpawn.position, Quaternion.identity);
            newProjectile.transform.localScale = new Vector3(1, 1, 1);
            spawneables.Add(newProjectile);

            ParticleManager.SpawnParticles("BossShootingImpact", secondaryBossHand.ProjectileSpawn.position, secondaryBossHand.transform.rotation);
            AudioController.Instance.PlayFinalBoss(FinalBossSFX.CannonShoot, transform);

            EnemyProjectileController projectileController = newProjectile.GetComponent<EnemyProjectileController>();
            projectileController.SetLinearDirection(projectileSpeed, projectileDirection);
            projectileController.SetContactDamage(projectileDamage);

            yield return new WaitForSeconds(shotsDelay);
            AudioController.Instance.PlayFinalBoss(FinalBossSFX.CannonLoad, transform);

            lastProjectileShot = i == projectileQuantity - 1;
        }
    }

    // Genera un numero de escombros que caen del techo con cierto delay
    private IEnumerator DebrisGeneration(int minDebris, int maxDebris, float minDebrisDistance)
    {
        List<float> usedPositions = new List<float>();

        int debrisQuantity = UnityEngine.Random.Range(minDebris, maxDebris);

        for (int i = 0; i < debrisQuantity; i++)
        {
            float horizontalPosition = 0;
            bool validPosition = false;
            int placingAttempts = 0;

            while (!validPosition && placingAttempts < 20)
            {
                placingAttempts++;

                horizontalPosition = UnityEngine.Random.Range(targetTransform.position.x - debrisHorizontalArea, targetTransform.position.x + debrisHorizontalArea);

                validPosition = true;

                foreach (float position in usedPositions)
                {
                    if (Mathf.Abs(horizontalPosition - position) < minDebrisDistance)
                    {
                        validPosition = false;
                    }
                }
            }

            if (!validPosition)
            {
                continue;
            }

            usedPositions.Add(horizontalPosition);

            GameObject newProjectile = Instantiate(fallingDebrisPrefab, new Vector3(horizontalPosition, transform.position.y + debrisVerticalPosition, 0), Quaternion.identity);
            spawneables.Add(newProjectile);

            AudioController.Instance.PlayFinalBoss(FinalBossSFX.DebrisSpawn, transform);

            EnemyProjectileController projectileController = newProjectile.GetComponent<EnemyProjectileController>();
            projectileController.SetContactDamage(debrisDamage);

            yield return new WaitForSeconds(debrisDelay);
        }
    }

    // Seq�encia de ataque punching del enemigo
    private IEnumerator PunchingProcess()
    {
        isFollowing = true;

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.MoveArm, transform);

        primaryBossHand.BeginSafeTime();

        yield return new WaitForSeconds(punchDelay);

        isFollowing = false;

        Vector3 targetSlamDirection = (lastTargetPosition - primaryBossHand.transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(lastTargetPosition, Vector3.down, 20f, groundLayer);

        GameObject warning = null;
        HitboxWithWarning hitbox = null;

        if (hit.collider != null)
        {
            warning = Instantiate(punchWarning, hit.point, Quaternion.identity);
            spawneables.Add(warning);
            hitbox = warning.GetComponent<HitboxWithWarning>();
        }

        yield return new WaitForSeconds(warningDelay);

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.PunchSwing, transform);

        primaryBossHand.MoveTillCollision(targetSlamDirection, punchingSpeed);

        yield return new WaitUntil(() => primaryBossHand.ArmCollided);

        ParticleManager.SpawnParticlesOnSurface("BossPunchDust", primaryBossHand.transform.position, Vector3.down, groundLayer, 8f);
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.PunchImpact, transform);

        if (hitbox != null)
        {
            hitbox.SetContactDamage(punchDamage);
            hitbox.SetHitboxActive(true);
        }

        yield return new WaitForSeconds(hitboxLifetime);

        if (warning != null)
        {
            spawneables.Remove(warning);
            Destroy(warning);
        }

        yield return new WaitForSeconds(punchRecoveryDelay);

        primaryBossHand.ReturnToOrigin();

        consecutivePunches++;

        alreadyPunching = false;

        if (consecutivePunches <= maxConsecutivePunches)
        {
            ToPunching();
        }
        else
        {
            consecutivePunches = 0;

            lastHandUsed = null;

            if (lastAttackState == BOSS_STATE.RAINING)
            {
                ToShooting();
            }
            else
            {
                ProbabilityToAct(70f, ToRaining, ToSlamming);
            }
        }
    }

    // Devuelve el brazo del jefe que esta mas cerca del target
    private FinalBossHand ClosestHandToTarget(Vector3 targetPosition)
    {
        float leftArmDistance = (leftArm.transform.position - targetPosition).sqrMagnitude;
        float rightArmDistance = (rightArm.transform.position - targetPosition).sqrMagnitude;

        return leftArmDistance <= rightArmDistance ? leftArm : rightArm;
    }

    // Devuelve el brazo del jefe que esta mas lejos del target
    private FinalBossHand FarthestHandToTarget(Vector3 targetPosition)
    {
        float leftArmDistance = (leftArm.transform.position - targetPosition).sqrMagnitude;
        float rightArmDistance = (rightArm.transform.position - targetPosition).sqrMagnitude;

        return leftArmDistance >= rightArmDistance ? leftArm : rightArm;
    }

    // Devuelve la esquina del area del jefe que esta mas cerca del target
    private Vector3 FarthestArenaCornerToTarget(Vector3 targetPosition)
    {
        float leftCornerDistance = (leftArenaCorner.transform.position - targetPosition).sqrMagnitude;
        float rightCornerDistance = (rightArenaCorner.transform.position - targetPosition).sqrMagnitude;

        return leftCornerDistance >= rightCornerDistance ? leftArenaCorner.position : rightArenaCorner.position;
    }

    // Devuelve si los dos brazos estan en posicion
    private bool BothArmsOnPosition()
    {
        return leftArm.OnOrigin && rightArm.OnOrigin;
    }

    #endregion

    #region UTILITIES

    // ========================================================= FUNCIONES DE UTILIDAD ========================================================= //

    // Logica de armar o desarmar al enemigo
    private void DisarmBoss(bool value)
    {
        characterStats.SetCanTakeDamage(value);
        head.SetActive(value);
        hookPoints.SetActive(value);
    }

    // Movimiento del cuerpo principal del enemigo y el offset del seguimiento de los brazos
    private void BodyMovement()
    {
        Vector3 targetPosition = new Vector3(targetTransform.position.x, chest.transform.position.y, chest.transform.position.z);

        Vector3 movementDirection = (targetPosition - chest.transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(chest.transform.position, movementDirection, minDistanceToWall, groundLayer);
        Debug.DrawRay(chest.transform.position, movementDirection * minDistanceToWall, Color.red);

        float targetDistance = targetTransform.position.x - chest.transform.position.x;

        if (hit.collider != null)
        {
            ResetArmsOffset();
            return;
        }

        if (movementEnabled)
        {
            chest.transform.position = Vector3.MoveTowards(chest.transform.position, targetPosition, movementSpeed * Time.fixedDeltaTime);

            if (Mathf.Abs(targetDistance) < 0.5f)
            {
                ResetArmsOffset();
            }
            else if (targetDistance > 0f)
            {
                leftArm.SetMovementOffset(-backHandOffset);
                rightArm.SetMovementOffset(frontHandOffset);
            }
            else if (targetDistance < 0f)
            {
                leftArm.SetMovementOffset(-frontHandOffset);
                rightArm.SetMovementOffset(backHandOffset);
            }
        }
        else
        {
            ResetArmsOffset();
        }
    }

    // Logica de da�ado y rotura de la armadura
    private void DamageArmour(CombatDamage damage)
    {
        currentArmourHealth -= (int)damage.Amount;

        if (targetTransform == null) return;

        Vector3 damageDirection = ((Vector3)damage.HitPoint - targetTransform.position).normalized;

        ParticleManager.SpawnParticles("ArmourImpact", damage.HitPoint, new Vector3(damageDirection.x, 0, 0));
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.ArmHurt, transform);

        if (currentArmourHealth <= 0)
        {
            currentArmourHealth = 0;

            StopAllCoroutines();

            isFollowing = false;
            alreadySlamming = false;
            alreadyPunching = false;
            alreadyRaining = false;
            alreadyShooting = false;

            ToStunned();
        }

        FlashColor(0.1f);

        Debug.Log("Boss blocked damage | Remaining armour: " + currentArmourHealth);
    }

    // Reseteo del offset del seguimiento de los brazos
    private void ResetArmsOffset()
    {
        leftArm.SetMovementOffset(0f);
        rightArm.SetMovementOffset(0f);
    }

    // Reseteo de la vida de la armadura
    private void ResetArmour()
    {
        currentArmourHealth = maxArmourHealth;
    }

    // Gira en direccion contraria un objeto concreto
    private void FlipObject(GameObject objectToFlip)
    {
        invertedDirection = !invertedDirection;

        objectToFlip.transform.Rotate(0, 180, 0);
    }

    // Logica de si alguno de los brazos del enemigo ha golpeado al jugador
    public void ArmHitPlayer(Transform armTransform, Collider2D collision)
    {
        int damageQuantity = 0;

        switch (state)
        {
            case BOSS_STATE.SLAMMING:
                damageQuantity = slamDamage;
                break;

            case BOSS_STATE.PUNCHING:
                damageQuantity = punchDamage;
                break;

            default:
                damageQuantity = contactDamage;
                break;
        }

        hitTargets.Clear();
        CombatDamage damage = new CombatDamage(damageQuantity, characterStats.Team, armTransform, armTransform.position, CombatAttackType.Melee, false);
        CombatManager.MakeDamage(armTransform, collision, hitTargets, damage, characterStats.Team);
    }

    // Reaccion del enemigo a la recepcion de da�o
    private void DamageReaction()
    {
        FlashColor();

        Vector3 damageDirection = (head.transform.position - characterStats.LastDamagePosition).normalized;

        ParticleManager.SpawnParticles("AttackImpact", head.transform.position, new Vector3(damageDirection.x, 0, 0));
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.HeadHurt, transform);
        HurtAnimation?.Invoke();

        if (state == BOSS_STATE.STUNNED)
        {
            if (damagedWhileStunned) return;

            damagedWhileStunned = true;

            if (timer > stunnedTime)
            {
                timer = stunnedTime;
            }
        }
    }

    // Inicia el proceso de muerte del enemigo
    private void ToDead()
    {
        ExitCombat();

        AudioController.Instance.PlayFinalBoss(FinalBossSFX.Death, transform);

        isDead = true;

        StopAllCoroutines();
        FlashColor();
        StartCoroutine(DeathSequence());

        DeathPrepareAnimation?.Invoke();

        bossArea.DisableDoors();
        hookPoints.SetActive(false);
        head.SetActive(false);
    }

    private IEnumerator DeathSequence()
    {
        DestroyWarnings();

        ResetArmsOffset();

        rightArm.ResetHand();
        rightArm.SetColliderActive(false);
        leftArm.ResetHand();
        leftArm.SetColliderActive(false);

        rightArm.InvokeAnimation("Retract");
        rightArm.InvokeAnimation("Glove");

        leftArm.InvokeAnimation("Retract");
        leftArm.InvokeAnimation("Glove");

        yield return new WaitForSeconds(1f);

        ParticleManager.SpawnParticles("BossDeathPreparation", head.transform.position, Quaternion.identity);

        yield return new WaitForSeconds(3f);

        for (int i = 0; i < 2; i++)
        {
            Vector3 position = UnityEngine.Random.insideUnitCircle * 3;

            ParticleManager.SpawnParticles("BossDeathExplosionEffect", leftArm.transform.position + new Vector3(position.x, position.y, 0), Quaternion.identity);

            yield return new WaitForSeconds(0.3f);
        }

        leftArm.InvokeAnimation("Death");
        leftArm.DisableHand(chest.transform.position, -1f);

        for (int i = 0; i < 3; i++)
        {
            Vector3 position = UnityEngine.Random.insideUnitCircle * 3;

            ParticleManager.SpawnParticles("BossDeathExplosionEffect", rightArm.transform.position + new Vector3(position.x, position.y, 0), Quaternion.identity);

            yield return new WaitForSeconds(0.3f);
        }

        rightArm.InvokeAnimation("Death");
        rightArm.DisableHand(chest.transform.position, 1f);

        yield return new WaitForSeconds(1.5f);

        ParticleManager.SpawnParticles("BossDeathFinalExplosionEffect", head.transform.position, Quaternion.identity);

        chestRigidBody.bodyType = RigidbodyType2D.Dynamic;
        chestCollider.enabled = true;

        Instantiate(pilotPrefab, head.transform.position, Quaternion.identity);

        DeathAnimation?.Invoke();

        yield return new WaitForSeconds(10f);

        ChangeSceneManager.Instance.ChangeSceneByName("SceneMenus");
    }

    // Destruye todos los objetos activos que ha spawneado el enemigo
    private void DestroySpawneables()
    {
        foreach (GameObject spawneable in spawneables)
        {
            if (spawneable != null)
            {
                Destroy(spawneable);
            }
        }

        spawneables.Clear();
    }

    // Destruye todos los objetos de spawneables que sean advertencias de hitbox
    private void DestroyWarnings()
    {
        for (int i = 0; i < spawneables.Count; i++)
        {
            if (spawneables[i] != null && spawneables[i].GetComponent<HitboxWithWarning>() != null)
            {
                Destroy(spawneables[i]);
            }
        }
    }

    public override void Kill()
    {
        InstantDeath();
    }

    private void InstantDeath()
    {
        ExitCombat();
        isDead = true;

        bossArea.DisableDoors();
        hookPoints.SetActive(false);
        head.SetActive(false);

        rightArm.SetColliderActive(false);
        leftArm.SetColliderActive(false);

        leftArm.InvokeAnimation("Death");
        leftArm.DisableHand(chest.transform.position, -1f);

        rightArm.InvokeAnimation("Death");
        rightArm.DisableHand(chest.transform.position, 1f);

        chestRigidBody.bodyType = RigidbodyType2D.Dynamic;
        chestCollider.enabled = true;

        Instantiate(pilotPrefab, head.transform.position, Quaternion.identity);

        DeathAnimation?.Invoke();
    }

    // Logica de reseteo del enemigo
    public override void ResetEnemy()
    {
        ExitCombat();

        if (isDead) return;

        Debug.Log("FINAL BOSS RESETED");

        bossArea.DisableDoors();

        gameObject.SetActive(true);

        timer = introTime;
        consecutivePunches = 0;

        isFollowing = false;
        alreadySlamming = false;
        alreadyPunching = false;
        alreadyRaining = false;
        alreadyShooting = false;
        startedIntro = false;

        StopAllCoroutines();
        DestroySpawneables();

        state = defaultState;
        targetTransform = null;

        lastHandUsed = null;

        IntroIdleAnimation?.Invoke();

        rightArm.InvokeAnimation("Retract");
        rightArm.InvokeAnimation("Glove");

        leftArm.InvokeAnimation("Retract");
        leftArm.InvokeAnimation("Glove");

        ResetColor();
        localMovement = Vector3.zero;
        externalMovement = Vector3.zero;
        isDead = false;
        bossActive = false;
        characterStats.FullHeal();

        chest.transform.position = spawnChestPosition;
        neck.transform.rotation = Quaternion.Euler(spawnNeckRotation);

        ResetArmour();
        DisarmBoss(false);
        rightArm.SetColliderActive(true);
        leftArm.SetColliderActive(true);
        leftArm.ResetHand();
        rightArm.ResetHand();

        transform.position = spawnPosition;
        transform.rotation = Quaternion.Euler(spawnRotation);
        invertedDirection = neck.transform.rotation == Quaternion.Euler(0, 180, 0);
    }

    #endregion
}
