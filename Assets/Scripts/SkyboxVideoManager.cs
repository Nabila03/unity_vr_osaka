using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;

public class SkyboxVideoManager : MonoBehaviour
{
    [Header ("Video Player")]
    [SerializeField]
    private VideoPlayer videoPlayer;

    [Header("Exit Pop Up")]
    [SerializeField]
    private GameObject exitParent;
    [SerializeField]
    private GameObject exitPopUp, exitBtn;

    [Header ("Timer")]
    [SerializeField]
    private TMP_Text timerText;
    [SerializeField]
    private float startTimer = 10f;

    [Header ("Next Scene")]
    [SerializeField]
    private string nextSceneName;

    private float currentTime;
    private bool isEnd = false;
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    void Start()
    {
        currentTime = startTimer;
        SetPosition();

        if (exitPopUp != null || exitBtn != null)
        {
            exitPopUp.SetActive(false);
            exitBtn.SetActive(true);
        }

        if (videoPlayer != null)
            videoPlayer.loopPointReached += OnVideoFinished;

        
    }

    private void SetPosition()
    {
        Vector3 pos = mainCam.transform.position + mainCam.transform.forward * 1.5f;
        exitParent.transform.position = pos;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video selesai!");

        if (exitPopUp != null || exitBtn != null)
        {
            exitPopUp.SetActive(true);
            exitBtn.SetActive(false);
            SetPosition();
        }

        isEnd = true;
    }

    private void Update()
    {
        if (isEnd)
        {
            currentTime -= Time.deltaTime;
            timerText.text = $"Going to the next challenge ({nextSceneName}) in <b>{currentTime.ToString("0")}</b> seconds.";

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
            SceneManager.LoadScene(1); // Will be back to first 360 video scene
        }
    }
}
