using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public Transform cam; // Assign main camera
    private Vector3 lastCamPos;

    void Start()
    {
        if (cam == null)
            cam = Camera.main.transform;

        lastCamPos = cam.position;
    }

    void LateUpdate()
    {
        // Move background object exactly with camera
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(delta.x, delta.y, 0);
        lastCamPos = cam.position;
    }
}
