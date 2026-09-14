using UnityEngine;

public class BouncePad : MonoBehaviour
{
    [SerializeField, Tooltip("Force en y")]
    private float forceY;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            Rigidbody balle = other.GetComponent<Rigidbody>();
            balle.AddForce(0, forceY, 0, ForceMode.Impulse);

        }
    }
}
