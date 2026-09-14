using UnityEngine;

public class Drapeau : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balle"))
        { 
            gameObject.SetActive(false); 

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            gameObject.SetActive(true);
        }
    }
}
