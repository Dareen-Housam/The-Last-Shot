using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class StoryVideoPage : MonoBehaviour
{
    [Header("Components")]
    public VideoPlayer videoPlayer;
    public GameObject nextButton; // Drag your Next/Continue button here

    [Header("Settings")]
    public bool autoNextWhenFinished = false; // Check this if you want it to skip automatically
    public StoryController storyController; // Only needed if autoNext is true

    void OnEnable() // Runs every time this page turns on
    {
        // 1. Reset the video
        videoPlayer.frame = 0;

        // 2. Hide the Next button so they must watch
        if (nextButton != null) nextButton.SetActive(false);

        // 3. Prepare event for when video ends
        videoPlayer.loopPointReached += OnVideoEnd;

        // 4. Play!
        videoPlayer.Play();
    }

    void OnDisable()
    {
        // Clean up event to prevent errors
        videoPlayer.loopPointReached -= OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video Finished!");

        if (autoNextWhenFinished && storyController != null)
        {
            storyController.NextPage();
        }
        else if (nextButton != null)
        {
            // Just reveal the button so they can click it
            nextButton.SetActive(true);
        }
    }
}