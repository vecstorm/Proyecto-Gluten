using UnityEngine;

public class CreditsController : MonoBehaviour
{
    public Animator creditsAnimatior;

    public void StartCredits()
    {
        creditsAnimatior.Play("AnimationCredits", 0, 0f);
    }
}
