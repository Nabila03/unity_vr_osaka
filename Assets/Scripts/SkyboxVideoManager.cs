using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;

public class SkyboxVideoManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject EndPopUp, exitBtn;
    public TMP_Text timerText;
    public float timer = 30f;

    private float currentTime;
    private bool isEnd = false;
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    void Start()
    {
        currentTime = timer;
        SetPosition();

        if (EndPopUp != null || exitBtn != null)
        {
            EndPopUp.SetActive(false);
            exitBtn.SetActive(true);
        }

        if (videoPlayer != null)
            videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void SetPosition()
    {
        Vector3 pos = mainCam.transform.position + mainCam.transform.forward * 5f;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video selesai!");

        if (EndPopUp != null || exitBtn != null)
        {
            EndPopUp.SetActive(true);
            exitBtn.SetActive(false);
        }

        isEnd = true;
    }

    private void Update()
    {
        if (isEnd)
        {
            currentTime -= Time.deltaTime;
            timerText.text = $"Going to the next challenge in <b>{currentTime.ToString("0")}</b> seconds.";

            if (currentTime < 0)
            {
                LoadNextScene();
            }
        }
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Last Scene Check
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(1); // Will be back to first forest scene
        }
    }
}
