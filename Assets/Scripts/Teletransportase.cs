using UnityEngine;

public class Teletransportase : MonoBehaviour
{
    public Transform Destino;

    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            other.GetComponent<CharacterController>().enabled = false; 
            other.transform.position = Destino.position;

            other.GetComponent<CharacterController>().enabled = true;
        }
    }

}
