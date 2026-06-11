using System.Collections;
using Assets.Script.Interface;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SpikeAnimation : MonoBehaviour
{
    [SerializeField]
    Transform SpikeVisual;

    [SerializeField]
    float spikeAnimationTime = 1f;

    [SerializeField]
    float yPosFinished =2;

    [SerializeField]
    float yPosStarted = -3;

    [SerializeField]
    float activateColl = 1;

    [SerializeField]
    float deactivateColl = 1;
 
    private BoxCollider coll;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coll = GetComponent<BoxCollider>();
    }

    public void StartAnimation()
    {
        StartCoroutine(SpikeActivate());
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IDamage damage))
        {
            damage.Damage();
        }
    }

    IEnumerator SpikeActivate()
    {
        Vector3 pos = SpikeVisual.localPosition;

        float halfDuration = spikeAnimationTime * 0.5f;

        // UP
        while (true)
        {
            float t = 0f;
            while (t < halfDuration)
            {
                t += Time.deltaTime;

                float lerp = Mathf.Clamp01(t / halfDuration);

                pos.y = Mathf.Lerp(yPosStarted, yPosFinished, lerp);
                SpikeVisual.localPosition = pos;
                
                yield return null;
                if (lerp >= activateColl)
                { 
                    coll.enabled = true;
                }
            }

            // Down
            t = 0f;
            while (t < halfDuration)
            {
                t += Time.deltaTime;

                float lerp = Mathf.Clamp01(t / halfDuration);

                pos.y = Mathf.Lerp(yPosFinished, yPosStarted, lerp);
                SpikeVisual.localPosition = pos;

                yield return null;
                if (lerp >= deactivateColl)
                {
                    coll.enabled = false;
                }
            }

            pos.y = yPosStarted;
            SpikeVisual.localPosition = pos;
            yield return null;
        }
    }
}
