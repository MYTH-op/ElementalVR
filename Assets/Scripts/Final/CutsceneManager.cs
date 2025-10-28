using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;     // Reference to your Video Player
    public string nextSceneName;        // Name of the next scene

    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
        else
        {
            Debug.LogError("VideoPlayer not assigned in the Inspector!");
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        // Load next scene when video finishes
        SceneManager.LoadScene(nextSceneName);
    }
}
