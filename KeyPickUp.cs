using UnityEngine;

public class KeyPickUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Key Pickup Sound")]
    public AudioClip keyPickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerInventory inventory =
            other.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        if (!inventory.hasBossKey)
        {
            // Play pickup sound
            if (keyPickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    keyPickupSound,
                    transform.position,
                    4f
                );
            }

            inventory.CollectBossKey();

            Destroy(gameObject);
        }
    }
}
