using UnityEditor.Experimental;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Checks if player object has a NavMeshAgent component attached to it. If not, Unity will automatically add one.
// This script used NavMesh, which is better because it auto navigates around obstacles, rather than just moving in a straight line to the destination.
[RequireComponent(typeof(NavMeshAgent))]
public class MovePlayer : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCam;

    [SerializeField]
    private LayerMask groundLayer;
    public GameObject reticlePrefab;
    private float groundOffset = 0.1f; // Offset to prevent reticle from clipping into the ground
    protected GameObject activeReticle;
    private States state;

    public enum States
    {
        Idle,
        Moving,
        Interacting
    };



    void Awake() // Called before Start
    {
        agent = GetComponent<NavMeshAgent>();
        mainCam = Camera.main;
    }

    void Start()
    {
        state = States.Idle; // Set the initial state to Idle
    }

    void Update()
    {
        // Check if the mouse exists and left-click was pressed this frame
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && (state == States.Idle || state == States.Moving))
        {
            Move();
        }

        if (state == States.Moving && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            state = States.Idle; // Change the state to Idle when the player has reached the destination
        }

        // Constantly checks if the reticle should be visible or not, based on the agent's path and velocity
        HandleReticleVisibility();
    }

    private void Move()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCam.ScreenPointToRay(mousePosition);

        // Shoot a ray from the camera through the mouse cursor onto the ground layer with infinite ray
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
        {
            agent.SetDestination(hit.point); // sets the agent's destination to the point where the ray hit the ground layer
            state = States.Moving; // Change the state to Moving when the player is moving
            ReticleCreator(hit.point); // creates a reticle at the point where the ray hit the ground layer (indicator for where the player is moving to)
        }
    }

    private void ReticleCreator(Vector3 target)
    {
        if (reticlePrefab == null) return; // If reticlePrefab is empty, exit the function

        Vector3 spawnPos = target + Vector3.up * groundOffset; // Offset the reticle slightly above the ground to prevent clipping

        if (activeReticle == null)
        {
            activeReticle = Instantiate(reticlePrefab, spawnPos, Quaternion.identity); // create a new reticle at the target position if it doesn't already exist
        }
        else
        {
            activeReticle.transform.position = spawnPos; // use the existing reticle and move it to the new target position if it already exists
            activeReticle.SetActive(true);
        }
    }

    private void HandleReticleVisibility()
    {
        // Checks if the reticle is null or inactive, and if so, exits the function early
        if (activeReticle == null || !activeReticle.activeSelf) return;

        // Hide the reticle once the agent has finished calculating its path and reached the destination
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            // If it doesn't have a path or the agent's velocity is zero, hide the reticle
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
            {
                activeReticle.SetActive(false);
            }
        }
    }

    public void StateIdle()
    {
        state = States.Idle; // Change the state to Idle when the player is not moving or interacting with an object
    }

    public void StateInteract()
    {
        state = States.Interacting; // Change the state to Interacting when the player is interacting with an object
    }
}
