using UnityEngine;

public class BossKeySpawner : MonoBehaviour
{
    public GameObject bossKeyPrefab;
    public Transform[] spawnLocations;

    [Header("Sounds")]
    public AudioClip spawnSound;
    public AudioClip searchingSound;

    private bool hasSpawned = false;

    public void SpawnBossKey()
    {
        if (hasSpawned)
            return;

        if (bossKeyPrefab == null || spawnLocations.Length == 0)
        {
            Debug.LogError("Boss Key setup is incomplete!");
            return;
        }

        int randomIndex = Random.Range(0, spawnLocations.Length);

        Transform spawn = spawnLocations[randomIndex];

        GameObject key = Instantiate(
            bossKeyPrefab,
            spawn.position,
            spawn.rotation
        );

        // Play spawn sound directly in player's ears
        if (spawnSound != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(spawnSound,Camera.main.transform.position,7f);
        }

        // Play searching sound from the key's location
        if (searchingSound != null)
        {
            AudioSource audio = key.AddComponent<AudioSource>();
            audio.clip = searchingSound;
            audio.loop = true;
            audio.spatialBlend = 1f;
            audio.volume = 3f;
            audio.maxDistance = 30f;
            audio.Play();
        }

        hasSpawned = true;

        Debug.Log("Boss Key spawned!");
    }
}