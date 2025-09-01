using TMPro;
using UnityEngine;

public class Heartbeat : MonoBehaviour
{
    [SerializeField] private TMP_Text bpmText;   
    [SerializeField] private float minIncrease = .1f; 
    [SerializeField] private float maxIncrease = .5f;
    [SerializeField] private float startingBPM = 60f;
    private float updateInterval = 0.5f; 

    private float currentBPM = 0f; // starting BPM
    private float timer;

    private void Start()
    {
        currentBPM = startingBPM;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;

            // Random Increase
            float increase = Random.Range(minIncrease, maxIncrease + 1);
            currentBPM += increase;

            // Random Interval
            float randomInterval = Random.Range(.5f, 5);
            updateInterval = randomInterval;

            // HUD Text Update
            bpmText.text = currentBPM.ToString("0") + " BPM";
        }
    }
}
