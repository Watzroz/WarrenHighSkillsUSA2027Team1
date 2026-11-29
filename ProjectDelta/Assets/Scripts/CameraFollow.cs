using UnityEngine;


// This script is used to make the camera follow the player smoothly. It uses the SmoothDamp function
// to interpolate the camera's position towards the target's position over time, creating a smooth following effect.
// The smoothTime variable controls how quickly the camera catches up to the target, and can be adjusted in the Unity Inspector for different effects.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.25f;

    private float velocity;
    private float cameraX;
    protected float cameraY;
    private float cameraZ;

    void Start()
    {
        cameraY = this.transform.position.y;
    }

    void Update()
    {

        // Smoothly interpolate the camera's X and Z positions towards the target's position (gives it super smooth movements and bit of delay)
        /*
         * cameraX = Mathf.SmoothDamp(cameraX, target.position.x, ref velocity, smoothTime);
        cameraZ = Mathf.SmoothDamp(cameraZ, target.position.z, ref velocity, smoothTime); */

        // Uses linear interpolation to move the camera towards the target's position (gives it a more direct movement and avoids jankiness of SmoothDamp)
        cameraX = Mathf.Lerp(this.transform.position.x, target.position.x, smoothTime * Time.deltaTime);
        cameraZ = Mathf.Lerp(this.transform.position.z, target.position.z, smoothTime * Time.deltaTime);

        this.transform.position = new Vector3(cameraX, cameraY, cameraZ);
    }
}
