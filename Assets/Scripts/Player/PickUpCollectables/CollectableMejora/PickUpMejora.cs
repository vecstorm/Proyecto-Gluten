using UnityEngine;

public class PickUpMejora : MonoBehaviour
{
    [SerializeField] private int id = 0;

    public int Id => id;

    private void Start()
    {
        if (InteractablesManager.CheckIfUpgradeRegistered(this))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        CharacterStats stats = other.GetComponentInParent<CharacterStats>();

        if (stats == null)
            return;

        stats.AddHealthUpgradeToken();

        ParticleManager.SpawnParticles("PickUpgrade", transform.position, Quaternion.identity);
        InteractablesManager.RegisterUpgrade(this);
        Destroy(gameObject);
    }

}