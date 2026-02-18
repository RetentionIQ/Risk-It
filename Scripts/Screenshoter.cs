using UnityEngine;
using System.IO;

public class ScreenshotTaker : MonoBehaviour
{
    public KeyCode screenshotKey = KeyCode.P; // Press 'P' to take a screenshot
    public string folderName = "Screenshots";
    public int superSize = 1; // Bigger values = higher resolution

    private void Update()
    {
        if (Input.GetKeyDown(screenshotKey))
        {
            TakeScreenshot();
        }
    }

    void TakeScreenshot()
    {
        // Create a folder if it doesn't exist
        string folderPath = Path.Combine(Application.dataPath, folderName);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Generate file name with timestamp
        string fileName = "Screenshot_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";
        string filePath = Path.Combine(folderPath, fileName);

        // Take the screenshot
        ScreenCapture.CaptureScreenshot(filePath, superSize);
        Debug.Log("Screenshot saved to: " + filePath);
    }
}
