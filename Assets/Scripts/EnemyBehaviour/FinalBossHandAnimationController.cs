using UnityEngine;

public class FinalBossHandAnimationController : MonoBehaviour
{
    [SerializeField] private string retractNameTrigger = "Retract";
    [SerializeField] private string gloveTriggerName = "Glove";
    [SerializeField] private string spoonTriggerName = "Spoon";
    [SerializeField] private string cutterTriggerName = "Cutter";
    [SerializeField] private string cannonTriggerName = "Cannon";

    private FinalBossHand bossHand;
    private Animator animator;

    private void Awake()
    {
        bossHand = GetComponent<FinalBossHand>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        bossHand.RetractAnimation += RetractTrigger;
        bossHand.GloveAnimation += GloveTrigger;
        bossHand.SpoonAnimation += SpoonTrigger;
        bossHand.CannonAnimation += CannonTrigger;
        bossHand.CutterAnimation += CutterTrigger;
    }

    private void OnDisable()
    {
        bossHand.RetractAnimation -= RetractTrigger;
        bossHand.GloveAnimation -= GloveTrigger;
        bossHand.SpoonAnimation -= SpoonTrigger;
        bossHand.CannonAnimation -= CannonTrigger;
        bossHand.CutterAnimation -= CutterTrigger;
    }

    private void GloveTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(gloveTriggerName);
    }

    private void SpoonTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(spoonTriggerName);
    }

    private void CannonTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(cannonTriggerName);
    }

    private void CutterTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(cutterTriggerName);
    }

    private void RetractTrigger()
    {
        ResetAllTriggers();
        animator.SetTrigger(retractNameTrigger);
    }

    private void ResetAllTriggers()
    {
        if (HasTrigger(gloveTriggerName)) animator.ResetTrigger(gloveTriggerName);
        if (HasTrigger(spoonTriggerName)) animator.ResetTrigger(spoonTriggerName);
        if (HasTrigger(cutterTriggerName)) animator.ResetTrigger(cutterTriggerName);
        if (HasTrigger(cannonTriggerName)) animator.ResetTrigger(cannonTriggerName);
        if (HasTrigger(retractNameTrigger)) animator.ResetTrigger(retractNameTrigger);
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
}
