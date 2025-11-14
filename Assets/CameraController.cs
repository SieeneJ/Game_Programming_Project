using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public float cameraHeight = 10f; // Total vertical size of the camera view
    private float cameraWidth;       // Half width based on fixed 16:9 aspect ratio

    public Vector2 minBounds;
    public Vector2 maxBounds;

    private Camera cam;
    private readonly float targetAspect = 16f / 9f;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;

        // Set the orthographic size to half the camera height
        cam.orthographicSize = cameraHeight / 2f;

        // Calculate half-width based on fixed 16:9 ratio
        cameraWidth = cameraHeight * 16f / 9f / 2f;

        // Set camera background color to black for letterbox/pillarbox bars
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        // Set initial viewport rect to enforce 16:9 aspect ratio
        SetCameraViewport();
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        // Update camera viewport every frame to handle window resizing
        SetCameraViewport();

        Vector3 desiredPosition = new Vector3(player.position.x, player.position.y, transform.position.z);

        float halfHeight = cam.orthographicSize;
        float halfWidth = cameraWidth; // Fixed 16:9 half-width

        // Clamp camera position to tilemap bounds accounting for camera size
        float clampedX = Mathf.Clamp(desiredPosition.x, minBounds.x + halfWidth, maxBounds.x - halfWidth);
        float clampedY = Mathf.Clamp(desiredPosition.y, minBounds.y + halfHeight, maxBounds.y - halfHeight);

        transform.position = new Vector3(clampedX, clampedY, desiredPosition.z);
    }

    private void SetCameraViewport()
    {
        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            // Letterbox: black bars top and bottom
            Rect rect = cam.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;

            cam.rect = rect;
        }
        else
        {
            // Pillarbox: black bars left and right
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = cam.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;

            cam.rect = rect;
        }
    }
}