using UnityEngine;

public class CompassController : MonoBehaviour
{
    public Transform playerTransform;

    public float smooth = 8f;

    public bool invertForNeedle = true;

    RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        if (playerTransform == null && Camera.main != null)
            playerTransform = Camera.main.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        float yaw = playerTransform.eulerAngles.y;

        float targetZ = invertForNeedle ? -yaw : yaw;

        if (smooth > 0f)
        {
            float curZ = rt.localEulerAngles.z; 
            float newZ = Mathf.LerpAngle(curZ, targetZ, Time.deltaTime * smooth);
            rt.localEulerAngles = new Vector3(0f, 0f, newZ);
        }
        else
        {
            rt.localEulerAngles = new Vector3(0f, 0f, targetZ);
        }
    }
}
