using UnityEngine;

public class MiniBossAnimationController : MonoBehaviour
{
    [SerializeField] private string idleTriggerName = "Idle";
    [SerializeField] private string introTriggerName = "Intro";
    [SerializeField] private string attackPrepareTriggerName = "Prepare Attack";
    [SerializeField] private string attackTriggerName = "Attack";
    [SerializeField] private string attackRecoverTriggerName = "Recover Attack";
    [SerializeField] private string heavyAttackPrepareTriggerName = "Heavy Attack Prepare";
    [SerializeField] private string heavyAttackTriggerName = "Heavy Attack";
    [SerializeField] private string heavyAttackRecoverTriggerName = "Heavy Attack Recover";
    [SerializeField] private string jumpPrepareTriggerName = "Jump Prepare";
    [SerializeField] private string jumpTriggerName = "Jump";
    [SerializeField] private string jumpLandingTriggerName = "Jump Landing";
    [SerializeField] private string deathPrepareTriggerName = "Death Prepare";
    [SerializeField] private string deathTriggerName = "Death";

    private Animator animator;
    private MiniBossEnemyAI miniBossAI;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        miniBossAI = GetComponent<MiniBossEnemyAI>();
    }

    private void OnEnable()
    {
        miniBossAI.IdleAnimation += IdleTrigger;
        miniBossAI.IntroAnimation += IntroTrigger;
        miniBossAI.AttackPrepareAnimation += PrepareAttackTrigger;
        miniBossAI.AttackAnimation += AttackTrigger;
        miniBossAI.AttackRecoverAnimation += RecoverAttackTrigger;
        miniBossAI.HeavyAttackPrepareAnimation += HeavyAttackPrepareTrigger;
        miniBossAI.HeavyAttackAnimation += HeavyAttackTrigger;
        miniBossAI.HeavyAttackRecoverAnimation += HeavyAttackRecoverTrigger;
        miniBossAI.JumpPrepareAnimation += PrepareJumpTrigger;
        miniBossAI.JumpAnimation += JumpTrigger;
        miniBossAI.JumpLandingAnimation += LandingJumpTrigger;
        miniBossAI.DeathPrepareAnimation += DeathPrepareTrigger;
        miniBossAI.DeathAnimation += DeathTrigger;
    }

    private void OnDisable()
    {
        miniBossAI.IdleAnimation -= IdleTrigger;
        miniBossAI.IntroAnimation -= IntroTrigger;
        miniBossAI.AttackPrepareAnimation -= PrepareAttackTrigger;
        miniBossAI.AttackAnimation -= AttackTrigger;
        miniBossAI.AttackRecoverAnimation -= RecoverAttackTrigger;
        miniBossAI.HeavyAttackPrepareAnimation -= HeavyAttackPrepareTrigger;
        miniBossAI.HeavyAttackAnimation -= HeavyAttackTrigger;
        miniBossAI.HeavyAttackRecoverAnimation -= HeavyAttackRecoverTrigger;
        miniBossAI.JumpPrepareAnimation -= PrepareJumpTrigger;
        miniBossAI.JumpAnimation -= JumpTrigger;
        miniBossAI.JumpLandingAnimation -= LandingJumpTrigger;
        miniBossAI.DeathPrepareAnimation -= DeathPrepareTrigger;
        miniBossAI.DeathAnimation -= DeathTrigger;
    }

    private void IdleTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(idleTriggerName);
    }

    private void IntroTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(introTriggerName);
    }

    private void PrepareAttackTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(attackPrepareTriggerName);
    }

    private void AttackTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(attackTriggerName);
    }

    private void RecoverAttackTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(attackRecoverTriggerName);
    }

    private void HeavyAttackPrepareTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(heavyAttackPrepareTriggerName);
    }

    private void HeavyAttackTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(heavyAttackTriggerName);
    }

    private void HeavyAttackRecoverTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(heavyAttackRecoverTriggerName);
    }

    private void PrepareJumpTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(jumpPrepareTriggerName);
    }

    private void JumpTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(jumpTriggerName);
    }

    private void LandingJumpTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(jumpLandingTriggerName);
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
        if (HasTrigger(attackPrepareTriggerName)) animator.ResetTrigger(attackPrepareTriggerName);
        if (HasTrigger(attackTriggerName)) animator.ResetTrigger(attackTriggerName);
        if (HasTrigger(attackRecoverTriggerName)) animator.ResetTrigger(attackRecoverTriggerName);
        if (HasTrigger(heavyAttackPrepareTriggerName)) animator.ResetTrigger(heavyAttackPrepareTriggerName);
        if (HasTrigger(heavyAttackTriggerName)) animator.ResetTrigger(heavyAttackTriggerName);
        if (HasTrigger(heavyAttackRecoverTriggerName)) animator.ResetTrigger(heavyAttackRecoverTriggerName);
        if (HasTrigger(jumpPrepareTriggerName)) animator.ResetTrigger(jumpPrepareTriggerName);
        if (HasTrigger(jumpTriggerName)) animator.ResetTrigger(jumpTriggerName);
        if (HasTrigger(jumpLandingTriggerName)) animator.ResetTrigger(jumpLandingTriggerName);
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
        AudioController.Instance.PlayMiniBoss(MiniBossSFX.Intro, transform);
    }
}
