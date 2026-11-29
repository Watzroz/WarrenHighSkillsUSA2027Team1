using UnityEngine;

public class ReticleController : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 100f; // Speed at which the reticle rotates

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.rotation = Quaternion.Euler(90f, 0f, 0f); // Set the reticle to face upwards initially
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }
}
