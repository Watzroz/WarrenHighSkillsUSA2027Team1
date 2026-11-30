using UnityEngine;
using UnityEngine.InputSystem;


// USE THIS SCRIPT FOR ANY OBJECT THAT YOU WANT TO BE A VALID TARGET
// FOR THE RETICLE TO APPEAR ON WHEN THE MOUSE IS HOVERING OVER IT.
// (ENEMIES, LOCATIONS, INTERACTIBLES)


public class ValidTarget : MonoBehaviour
{
    public GameObject hitbox; // the hitbox object that will be used to detect if the mouse is over the target

    [SerializeField] 
    private LayerMask targetLayer; // uses layers in the inspector to determine what is considered a valid target for the reticle to appear on.
    [SerializeField] 
    private GameObject reticle; // the reticle object that will be activated when the mouse is over a valid target
    private Camera mainCam;

    void Awake()
    {
        reticle = transform.Find("targetReticle").gameObject; // NOTE: NAME ALL RETICLES "targetReticle" IN THE PREFAB OR IT WILL NOT WORK.
        mainCam = Camera.main;
    }

    void Start()
    {
        reticle.SetActive(false); // Ensure the reticle is initially inactive
    }

    void Update()
    {
        CheckHit();
    }

    void CheckHit()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCam.ScreenPointToRay(mousePosition);

        // This code uses raycast to check if the mouse is hovering over a valid target, then activates its reticle.

        // Shoot a ray from the camera through the mouse cursor onto the target layer with infinite ray
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, targetLayer))
        {
            if (hit.transform == hitbox.transform) // checks if the hit object is the same as the hitbox object, if so, it activates the reticle and checks for a left-click
            {
                reticle.SetActive(true);

                // Check if the mouse exists and left-click was pressed this frame and indicates the target was clicked
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    print(this.transform.gameObject.name + " was clicked.");
                }
            }
            else
            {
                reticle.SetActive(false);
            }
        }
        else
        {
            reticle.SetActive(false);
        }
    }

    
}
