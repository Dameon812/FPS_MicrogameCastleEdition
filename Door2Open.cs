using UnityEngine;

public class Door2Open : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator doorAnimator;
    public GameObject theDoor;

    private void OnTriggerEnter(Collider other)
    {


        theDoor.GetComponent<Animator>().Play("Dooranim2");

    }
}
