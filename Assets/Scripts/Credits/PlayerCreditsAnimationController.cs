using UnityEngine;

public class PlayerCreditsAnimationController : MonoBehaviour
{
    [SerializeField] Animator animator;

    void Start()
    {
        animator.SetFloat("Speed", 8);
    }

    public void OnStep()
    {
        //AudioController.Instance.PlayPlayerMovement(PlayerMovementSFX.Footstep);
    }
}
