using UnityEngine;

public class BossDoor : MonoBehaviour
{
    public Animator doorAnimator;

    private bool opened = false;

    void Update()
    {
        if (opened)
            return;
        
        PlayerInventory[] players =
            FindObjectsByType<PlayerInventory>(
                FindObjectsSortMode.None
            );

        foreach (PlayerInventory player in players)
        {
            if (player.hasBossKey)
            {
                opened = true;

                if (doorAnimator != null)
                {
                    doorAnimator.SetTrigger("Open");
                }

                Debug.Log("Boss Room Unlocked!");

                break;
            }
        }
    }
}