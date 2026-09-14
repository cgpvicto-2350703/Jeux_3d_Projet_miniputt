using UnityEngine;

public class TRoue : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            Balle balle = other.GetComponent<Balle>();
            if (balle != null)
            {
                balle.ResetBalle();
            }
        }
    }
}
