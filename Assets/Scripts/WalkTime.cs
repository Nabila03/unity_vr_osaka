using System;
using TMPro;
using UnityEngine;

public class WalkTime : MonoBehaviour
{
    [SerializeField] private TMP_Text stopwatchText;
    [SerializeField] private float startTime = 0f;
    private float elapsedTime = 0f;
    private bool isRunning = false;

    void Start()
    {
        elapsedTime = startTime;
        StartStopwatch(); 
    }

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;

            TimeSpan time = TimeSpan.FromSeconds(elapsedTime);
            string formattedTime = string.Format("{0:00}:{1:00}:{2:00}",
                                                 time.Hours,
                                                 time.Minutes,
                                                 time.Seconds);
            stopwatchText.text = formattedTime;
        }
    }

    public void StartStopwatch()
    {
        isRunning = true;
    }

    public void StopStopwatch()
    {
        isRunning = false;
    }

    public void ResetStopwatch()
    {
        isRunning = false;
        elapsedTime = startTime;
        stopwatchText.text = "00:00:00.00";
    }
}
