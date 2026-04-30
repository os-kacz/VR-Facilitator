using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class S_LaserPoint : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private InputSystem_Actions inputActions;
    [SerializeField] private GameObject laserHit;
    [SerializeField] private Image laserReticle;
    
    private void OnEnable()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
        
        lineRenderer.enabled = true;
        
        inputActions ??= new InputSystem_Actions();
        
        inputActions.Player.Enable();

        inputActions.Player.Attack.performed += OnInteractPressed;
        
        inputActions.Player.Attack.canceled += OnInteractReleased;
        
        lineRenderer.enabled = false;
        
        Debug.Log("Input set up");
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        
        inputActions.Player.Attack.performed -= OnInteractPressed;
        
        inputActions.Player.Attack.canceled -= OnInteractReleased;

        Debug.Log("Input disabled");
    }

    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        lineRenderer.enabled = true;
        Debug.Log("Shooting laser");
        lineRenderer.SetPosition(0, Vector3.forward * 0.01f);
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit))
        {
            lineRenderer.SetPosition(1, Vector3.forward * hit.distance);
            Instantiate(laserHit, hit.point, hit.transform.rotation);
        }
        else
        {
            lineRenderer.SetPosition(1, Vector3.forward * 100f);
        }
        laserReticle.color = Color.red;
    }

    private void OnInteractReleased(InputAction.CallbackContext context)
    {
        lineRenderer.enabled = false;
        Debug.Log("Laser released");
        laserReticle.color = Color.white;
    }
}
