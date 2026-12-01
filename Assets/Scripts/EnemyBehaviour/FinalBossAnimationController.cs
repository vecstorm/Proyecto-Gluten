using UnityEngine;

public class FinalBossAnimationController : MonoBehaviour
{
    [SerializeField] private FinalBossEnemyAI bossAI;

    [SerializeField] private string idleTriggerName = "Idle";
    [SerializeField] private string introTriggerName = "Intro";
    [SerializeField] private string introIdleTriggerName = "Intro Idle";
    [SerializeField] private string openTriggerName = "Open";
    [SerializeField] private string stunTriggerName = "Stun";
    [SerializeField] private string closeTriggerName = "Close";
    [SerializeField] private string hurtTriggerName = "Hurt";
    [SerializeField] private string deathPrepareTriggerName = "Death Prepare";
    [SerializeField] private string deathTriggerName = "Death";

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        bossAI.IdleAnimation += IdleTrigger;
        bossAI.IntroAnimation += IntroTrigger;
        bossAI.IntroIdleAnimation += IntroIdleTrigger;
        bossAI.OpenAnimation += OpenTrigger;
        bossAI.StunAnimation += StunTrigger;
        bossAI.CloseAnimation += CloseTrigger;
        bossAI.HurtAnimation += HurtTrigger;
        bossAI.DeathPrepareAnimation += DeathPrepareTrigger;
        bossAI.DeathAnimation += DeathTrigger;
    }

    private void OnDisable()
    {
        bossAI.IdleAnimation -= IdleTrigger;
        bossAI.IntroAnimation -= IntroTrigger;
        bossAI.IntroIdleAnimation -= IntroIdleTrigger;
        bossAI.OpenAnimation -= OpenTrigger;
        bossAI.StunAnimation -= StunTrigger;
        bossAI.CloseAnimation -= CloseTrigger;
        bossAI.HurtAnimation -= HurtTrigger;
        bossAI.DeathPrepareAnimation -= DeathPrepareTrigger;
        bossAI.DeathAnimation += DeathTrigger;
    }

    private void IdleTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(idleTriggerName);
    }

    private void IntroIdleTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(introIdleTriggerName);
    }

    private void IntroTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(introTriggerName);
    }

    private void OpenTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(openTriggerName);
    }

    private void StunTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(stunTriggerName);
    }

    private void CloseTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(closeTriggerName);
    }

    private void HurtTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(hurtTriggerName);
    }

    private void DeathPrepareTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(deathPrepareTriggerName);
    }

    private void DeathTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(deathTriggerName);
    }

    private void ResetAllTriggers()
    {
        if (HasTrigger(idleTriggerName)) animator.ResetTrigger(idleTriggerName);
        if (HasTrigger(introTriggerName)) animator.ResetTrigger(introTriggerName);
        if (HasTrigger(introIdleTriggerName)) animator.ResetTrigger(introIdleTriggerName);
        if (HasTrigger(openTriggerName)) animator.ResetTrigger(openTriggerName);
        if (HasTrigger(stunTriggerName)) animator.ResetTrigger(stunTriggerName);
        if (HasTrigger(closeTriggerName)) animator.ResetTrigger(closeTriggerName);
        if (HasTrigger(hurtTriggerName)) animator.ResetTrigger(hurtTriggerName);
        if (HasTrigger(deathPrepareTriggerName)) animator.ResetTrigger(deathPrepareTriggerName);
        if (HasTrigger(deathTriggerName)) animator.ResetTrigger(deathTriggerName);
    }

    private bool HasTrigger(string triggerName)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger && parameter.name == triggerName)
            {
                return true;
            }
        }

        return false;
    }

    public void PlayIntroSound()
    {
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.Intro, transform);
    }

    public void PlayOpenSound()
    {
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.ChestOpen, transform);
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.HelmetOpen, transform);
    }

    public void PlayCloseSound()
    {
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.ChestClose, transform);
        AudioController.Instance.PlayFinalBoss(FinalBossSFX.HelmetClose, transform);
    }
}
