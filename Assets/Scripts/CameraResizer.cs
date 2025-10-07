using UnityEngine;

public class CameraResizer : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private float boardWidth = 13f;
    [SerializeField] private float boardHeight = 8f;

    private void Start()
    {
        ResizeCamera();
    }

    private void ResizeCamera()
    {
        var screenAspect = Screen.width / (float)Screen.height;
        var targetAspect = boardWidth / boardHeight;

        if (screenAspect >= targetAspect)
        {
            // Screen too wide - set fixed height
            mainCam.orthographicSize = boardHeight / 2f;
        }
        else
        {
            // Screen too tall - set fixed width
            var fitHeight = boardWidth / screenAspect;
            mainCam.orthographicSize = fitHeight / 2f;
        }
    }
}