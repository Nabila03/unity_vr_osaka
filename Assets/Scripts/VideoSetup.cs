using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class VideoSetup : MonoBehaviour
{
    [Header("UI")]
    public Slider progressBar;
    public TMP_Text infoText;
    public TMP_Text progressText;

    [Header("Video Settings")]
    public string[] videoFiles = {
        "AngkorWat.mp4",
        "CatEye.mp4",
        "DenaiKeladi.mp4",
        "Golf.mp4",
        "Menara118.mp4",
        "MountainBike.mp4"
    };

    private void Start()
    {
        StartCoroutine(CopyAllVideos());
        infoText.text = "Please wait... Checking files...";
    }

    private IEnumerator CopyAllVideos()
    {
        string targetPath = Application.persistentDataPath + "/Videos/";

        if (!Directory.Exists(targetPath))
            Directory.CreateDirectory(targetPath);

        int copied = 0;

        foreach (string fileName in videoFiles)
        {
            string srcPath = Path.Combine(Application.streamingAssetsPath, "Videos/" + fileName);
            string dstPath = Path.Combine(targetPath, fileName);

            // Kalau sudah ada file, skip copy
            if (!File.Exists(dstPath))
            {
                progressText.text = $"Copying {fileName}...";
                UnityWebRequest www = UnityWebRequest.Get(srcPath);
                www.downloadHandler = new DownloadHandlerFile(dstPath);
                www.SendWebRequest();

                while (!www.isDone)
                {
                    float fileProgress = www.downloadProgress; // 0..1
                    float totalProgress = (copied + fileProgress) / videoFiles.Length;
                    progressBar.value = totalProgress;
                    infoText.text = Mathf.RoundToInt(totalProgress * 100f) + "%";
                    yield return null;
                }

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError("Failed to copy " + fileName + " : " + www.error);
                    progressText.text = "Failed to copy " + fileName + " : " + www.error;
                }
            }

            copied++;
            float progress = (float)copied / videoFiles.Length;
            progressBar.value = progress;
            infoText.text = Mathf.RoundToInt(progress * 100f) + "%";
        }

        Debug.Log("All videos copied to: " + targetPath);
        progressText.text = "All videos copied to: " + targetPath;
        infoText.text = "Done!";
    }
}
