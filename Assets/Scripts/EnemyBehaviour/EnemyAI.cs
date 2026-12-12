using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent (typeof (CharacterStats))]
public abstract class EnemyAI : MonoBehaviour
{
    [Header("Debug:")]
    [SerializeField] protected bool showGizmos = true;
    [SerializeField] protected bool canRespawn = true;
    [SerializeField] protected bool isAerial = false;
    [SerializeField] protected float flashTimer = 0.2f;
    [SerializeField] protected GameObject stunnedIcon;
    [SerializeField] protected LayerMask playerDetectionLayer;
    [SerializeField] protected Transform targetTransform;

    protected Vector3 spawnPosition;
    protected Vector3 spawnRotation;
    protected bool invertedDirection = false;
    protected bool isDead = false;
    protected Color rendererColor;
    protected bool tryiedFlipAirborne = false;
    protected bool colorFlashing = false;

    protected Vector3 localMovement;
    protected Vector3 externalMovement;

    protected Rigidbody2D rb;
    protected CharacterStats characterStats;
    protected readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

    public event Action EnemyDied;

    protected Material material;

    private bool isInCombat = false;
    protected List<Material> secondaryMaterials = new List<Material>();

    protected virtual void InitializeBasicComponents()
    {
        EnemyManager.EnemiesOnMap.Add(this);

        rendererColor = GetComponent<SpriteRenderer>().color;
        invertedDirection = transform.rotation == Quaternion.Euler(0, 180, 0);
        rb = GetComponent<Rigidbody2D>();
        characterStats = GetComponent<CharacterStats>();
    }

    protected void EnterCombat()
    {
        if (isInCombat || isDead)
            return;

        isInCombat = true;

        if (CombatMusicController.Instance != null)
            CombatMusicController.Instance.SetEnemyCombat(this, true);
    }

    protected void ExitCombat()
    {
        if (!isInCombat)
            return;

        isInCombat = false;

        if (CombatMusicController.Instance != null)
            CombatMusicController.Instance.SetEnemyCombat(this, false);
    }

    protected virtual void Flip()
    { 
        invertedDirection = !invertedDirection;

        transform.Rotate(0, 180, 0);
    }

    protected void FlashColor(float whiteIntensity = 1f)
    {
        StartCoroutine(FlashSequence(whiteIntensity));
    }

    private IEnumerator FlashSequence(float whiteIntensity)
    {
        colorFlashing = true;

        if (material != null)
        {
            material.SetFloat("_WhiteAmount", whiteIntensity);

            foreach (Material secondaryMaterial in secondaryMaterials)
            {
                secondaryMaterial.SetFloat("_WhiteAmount", whiteIntensity);
            }

            yield return new WaitForSeconds(flashTimer);

            material.SetFloat("_WhiteAmount", 0);

            foreach (Material secondaryMaterial in secondaryMaterials)
            {
                secondaryMaterial.SetFloat("_WhiteAmount", 0);
            }
        }

        colorFlashing = false;
    }

    protected void ResetColor()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.color = rendererColor;
        }
    }

    protected void ResetMaterialColor()
    {
        material.SetFloat("_WhiteAmount", 0);
    }

    protected void ChangeColor(Color newColor)
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.color = newColor;
        }
    }

    // Devuelve si el jugador esta detras del enemigo o no
    protected bool TargetBehind(Vector3 targetPosition)
    {
        float deltaX = targetPosition.x - transform.position.x;

        return (deltaX < 0) != invertedDirection;
    }

    // Devuelve si el jugador esta detras del enemigo o no
    protected bool TargetBehind(Vector3 targetPosition, Vector3 positionToCompare)
    {
        float deltaX = targetPosition.x - positionToCompare.x;

        return (deltaX < 0) != invertedDirection;
    }

    public void SetTargetTransform(Transform newTargetTransform)
    {
        targetTransform = newTargetTransform;
    }

    protected void InvokeEnemyDeath()
    {
        EnemyDied?.Invoke();
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void SetIsDead(bool value)
    {
        isDead = value;
    }

    public abstract void ResetEnemy();
}
