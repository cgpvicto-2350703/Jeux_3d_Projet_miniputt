using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
public class Balle : MonoBehaviour
{
    #region declaration varaiables
    [SerializeField, Tooltip("Rigidbody")]
    Rigidbody rb;
    [SerializeField,Tooltip("Multiplicateur de gravité. pour permetre ala balle de plus coller au sol sans la rendre plus dur a deplacer")]
    private float multiplicateurGravite;
    [SerializeField, Tooltip("Force")]
    private float force;
    [SerializeField, Tooltip("Le PlayerInput qui gère les actions de la personne qui joue")]
    private PlayerInput controles;
    private Vector3 positionDeDepart;
    #endregion


    private void Start()
    {
        positionDeDepart = transform.position;
        rb = GetComponent<Rigidbody>();
        InputAction actionFrapper = controles.actions.FindAction("Balle/Frapper");
        actionFrapper.performed += Frapper;
    }
    private void Update()
    {
        
    }
    private void OnDestroy()
    {
        if (controles == null || controles.actions == null) { return; }
        InputAction actionFrapper = controles.actions.FindAction("Balle/Frapper");
        actionFrapper.performed -= Frapper;
    }

        private void Frapper(InputAction.CallbackContext contexte)
        {
            rb.AddForce(force, 0, 0, ForceMode.Impulse);
        }

    public void ResetBalle()
    {
        transform.position = positionDeDepart;
    }
}