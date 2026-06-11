using UnityEngine;

public class Pulse : MonoBehaviour
{
    Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.05f;
        transform.localScale = baseScale * pulse;
    }
}
