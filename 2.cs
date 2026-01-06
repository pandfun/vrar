using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    [Header("Keyboard Controls (for testing)")]
    public KeyCode playPauseKey = KeyCode.Space;
    public KeyCode stopKey = KeyCode.S;

    void Start()
    {
        if (videoPlayer != null)
        {
            // Make sure it doesn't auto-play
            videoPlayer.playOnAwake = false;
            videoPlayer.Stop();
        }
    }

    void Update()
    {
        if (videoPlayer == null) return;

        // Play / Pause toggle with Space
        if (Input.GetKeyDown(playPauseKey))
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
            }
            else
            {
                // If you want it to always restart from beginning when pressing Space:
                // videoPlayer.time = 0;
                videoPlayer.Play();
            }
        }

        // Stop with S
        if (Input.GetKeyDown(stopKey))
        {
            StopVideo();
        }
    }

    public void PlayVideo()
    {
        if (videoPlayer == null) return;

        // Uncomment if you want it to always restart from beginning:
        // videoPlayer.time = 0;

        videoPlayer.Play();
    }

    public void PauseVideo()
    {
        if (videoPlayer == null) return;

        videoPlayer.Pause();
    }

    public void StopVideo()
    {
        if (videoPlayer == null) return;

        videoPlayer.Stop();
        // Optional: ensure it resets to start
        videoPlayer.time = 0;
    }
}


/*

Steps:

1. Downloading the packages:
Window > Package Manager > Unity Registry

- XR Interaction Toolkit (Import Starter Asset Sample)
- XR Plug-in Management
- OpenXR Plugin

2. Delete the main camera

3. File > Build Settings > Player Settings > XR Interaction Toolkit
Click on the checkbox "Use XR Device Simulator"

4. In project window, search for these 2 and drag to heirarchy window:
    - "XR Interaction Setup"
    - "XR Device Simulator (Prefab Asset)"

5. Create Floor Plane, Screen Plane, 2 Buttons, Video Controller Game Objects.
set color, material, etc

** V.Imp for buttons to display : Click on "Canvas" and set "Render Mode" to "World Space" !!

6. Add the script to the "Video Controller" Game Object.
Then click on "Video Controller" Game Object :
    - Set "Video Player" to the screen plane.

7. Add play pause functionality to the buttons.

*/
