using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    Rigidbody rb;
    public LayerMask groundLayer;
    bool isMoving = false;
    private Vector3 targetPos = new Vector3();

    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // 1. Detect Left Mouse Click (0 = Left Click, 1 = Right Click)
        if (Mouse.current.leftButton.wasPressedThisFrame && Mouse.current != null)
        {
            setTargetPosition();
        }

        // 2. Move the player if they haven't reached the destination yet
        if (isMoving)
        {
            Move(targetPos);
        }
    }

    private void Move(Vector3 target)
    {
        rb.MovePosition(Vector3.MoveTowards(this.transform.position, target, 5f * Time.deltaTime));

    }


    private void setTargetPosition()
    {
        // Shoot an invisible laser from the camera through the mouse cursor into the 3D world
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        // Check if the laser hits something on the Ground Layer
        if (Physics.Raycast(ray, out hit, 100f, groundLayer))
        {
            // Keep the player's current Y height so they don't sink into the floor
            targetPos = new Vector3(hit.point.x, transform.position.y, hit.point.z);
            isMoving = true;
        }
    }
}
