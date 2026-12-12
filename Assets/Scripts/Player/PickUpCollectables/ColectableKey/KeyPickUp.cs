using UnityEngine;

public class KeyPickUp : MonoBehaviour
{
    [SerializeField] KeyData key;

    private void Start()
    {
        if (key == null || GameSave.data == null || !GameSave.data.hasSave) return;

        if (InteractablesManager.CheckIfKeyRegistered(this))
        {
            gameObject.SetActive(false);
        }

        if (GameSave.data.keyIds.Contains(key.Id)) // Cambia key.id por el nombre del campo int de tu KeyData
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision != CompareTag("Player")) return;

        KeyDoorManager keyManager = collision.GetComponent<KeyDoorManager>();

        if (keyManager == null ) return;

        AudioController.Instance.PlayPlayerInteraction(PlayerInteractionSFX.CollectKey);

        keyManager.SaveKey(key);

        ParticleManager.SpawnParticles("PickKey", transform.position, Quaternion.identity);
        InteractablesManager.RegisterKey(this);
        Destroy(gameObject);
    }

    public KeyData GetKeyData()
    {
        return key;
    }
}
