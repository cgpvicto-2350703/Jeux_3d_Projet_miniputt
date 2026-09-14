using UnityEngine;

public class BoostPad : MonoBehaviour
{
    [SerializeField, Tooltip("Force en X")]
    private float forceX;
    [SerializeField, Tooltip("Force en Z")]
    private float forceZ;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balle"))
        {
            Rigidbody balle = other.GetComponent<Rigidbody>();
            balle.AddForce(forceX, 0, forceZ,  ForceMode.Impulse);
        }
    }
}
