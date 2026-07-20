using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Video;

public class VideoLoader : MonoBehaviour
{
    [SerializeField] private string videoFileName;
    [SerializeField] private TMP_Text infoText;
    private VideoPlayer videoPlayer;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Start()
    {
        LoadVideo();
    }

    private void LoadVideo()
    {
        string videoPath = Path.Combine(Application.persistentDataPath, "Videos/" + videoFileName);

        if (File.Exists(videoPath))
        {
            Debug.Log("Loading video from: " + videoPath);
            infoText.text = "Loading video from: " + videoPath;

            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = videoPath;
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
        else
        {
            Debug.LogError("Video not found: " + videoPath);
            infoText.text = "Video not found: " + videoPath;
        }
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared, playing...");
        infoText.text = "Video prepared, playing...";
        vp.Play();
    }
}
