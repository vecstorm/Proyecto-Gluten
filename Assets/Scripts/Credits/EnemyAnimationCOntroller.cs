using UnityEngine;

public class EnemyAnimationCOntroller : MonoBehaviour
{
    [SerializeField] Animator animator;

    void Start()
    {
        animator.SetFloat("Speed", 8);
    }

    public void OnMeleeStep()
    {
        //AudioController.Instance.PlayPlayerMovement(PlayerMovementSFX.Footstep);
    }
}