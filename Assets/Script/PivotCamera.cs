using UnityEngine;

public class PivotSuiviBalle : MonoBehaviour
{
    [SerializeField] private Transform cibleBalle;

    private void LateUpdate()
    {
        if (cibleBalle != null)
        {
            // Copie uniquement la position de la balle, PAS sa rotation
            transform.position = cibleBalle.position;
        }
    }
}
