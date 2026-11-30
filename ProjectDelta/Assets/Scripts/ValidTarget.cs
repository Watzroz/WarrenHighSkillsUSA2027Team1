using UnityEngine;
using UnityEngine.InputSystem;

public class ValidTarget : MonoBehaviour
{
    public GameObject hitbox;

    [SerializeField] 
    private LayerMask targetLayer;
    [SerializeField] 
    private GameObject reticle;
    private Camera mainCam;

    void Awake()
    {
        reticle = transform.Find("reticle").gameObject;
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

        // Shoot a ray from the camera through the mouse cursor onto the ground layer with infinite ray
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, targetLayer))
        {
            reticle.SetActive(true);
        }
        else
        {
            reticle.SetActive(false);
        }
    }
}
