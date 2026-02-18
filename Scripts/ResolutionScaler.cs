using UnityEngine;

public class ResolutionScaler : MonoBehaviour
{
    public Vector2 referenceResolution = new Vector2(1920, 1080);
    private Camera cam;
    private float initialSize;

    private int lastWidth, lastHeight;

    void Start()
    {
        cam = Camera.main;
        initialSize = cam.orthographicSize;
        UpdateCameraSize();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateCameraSize();
        }
    }

    void UpdateCameraSize()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float targetAspect = referenceResolution.x / referenceResolution.y;
        float windowAspect = (float)Screen.width / (float)Screen.height;

        if (windowAspect < targetAspect)
        {
            cam.orthographicSize = initialSize * (targetAspect / windowAspect);
        }
        else
        {
            cam.orthographicSize = initialSize;
        }
    }
}
