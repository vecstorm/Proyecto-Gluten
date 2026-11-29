
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatMusicController : MonoBehaviour
{
    public static CombatMusicController Instance { get; private set; }

    [Header("Music Settings")]
    [SerializeField] private float combatExitDelay = 5f;

    private readonly HashSet<EnemyAI> enemiesInCombat = new();
    private readonly HashSet<EnemyAI> bossesInCombat = new();

    private Coroutine exitCombatCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetEnemyCombat(EnemyAI enemy, bool inCombat, bool isBoss = false)
    {
        if (enemy == null)
            return;

        if (inCombat)
        {
            enemiesInCombat.Add(enemy);

            if (isBoss)
                bossesInCombat.Add(enemy);

            if (exitCombatCoroutine != null)
            {
                StopCoroutine(exitCombatCoroutine);
                exitCombatCoroutine = null;
            }

            UpdateMusicState();
        }
        else
        {
            bool wasInCombat = enemiesInCombat.Remove(enemy);

            if (!wasInCombat)
                return;

            bossesInCombat.Remove(enemy);

            if (enemiesInCombat.Count == 0)
            {
                if (exitCombatCoroutine == null)
                    exitCombatCoroutine = StartCoroutine(WaitToExitCombat());
            }
            else
            {
                UpdateMusicState();
            }
        }
    }

    private IEnumerator WaitToExitCombat()
    {
        yield return new WaitForSeconds(combatExitDelay);

        if (enemiesInCombat.Count == 0)
            UpdateMusicState();

        exitCombatCoroutine = null;
    }

    private void UpdateMusicState()
    {
        int state = 1;

        if (enemiesInCombat.Count > 0)
            state = 2;

        if (bossesInCombat.Count > 0)
            state = 2;

        Debug.Log($"[CombatMusic] Enemies: {enemiesInCombat.Count} | Bosses: {bossesInCombat.Count} | State: {state}");

        if (AudioController.Instance != null)
            AudioController.Instance.SetCurrentMusicState(state);
    }
}
