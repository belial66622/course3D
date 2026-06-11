using System.Collections;
using UnityEngine;

public class SpikeBrain : MonoBehaviour
{
    SpikeGroup[] spikeGroups;

    [SerializeField] private brainAnimationEnum animationType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spikeGroups = GetComponentsInChildren<SpikeGroup>();
        StartAnimation();
    }

    public void StartAnimation()
    {
        StartCoroutine(StartAnimationCour());
    }

    IEnumerator StartAnimationCour()
    {
        if (animationType == brainAnimationEnum.DelayedPerTwo)
        {
            for (int i = 0; i < spikeGroups.Length; i++)
            {
                spikeGroups[i].ActivateAnimation();
                if (i % 2 == 1)
                {
                    yield return new WaitForSeconds(.5f);
                }
            }
        }
        else if (animationType == brainAnimationEnum.OneByOne)
        {
            for (int i = 0; i < spikeGroups.Length; i++)
            {
                spikeGroups[i].ActivateAnimation();
                yield return new WaitForSeconds(.1f);
            }
        }
        else
        {
            for (int i = 0; i < spikeGroups.Length; i++)
            {
                spikeGroups[i].ActivateAnimation();
                if (i % 2 == 1)
                {
                    yield return new WaitForSeconds(animationType == brainAnimationEnum.DelayedByOne ?1f: 2f);
                }
            }
        }
    }

}
enum brainAnimationEnum
{
    DelayedPerTwo,
    DelayedByTwo,
    DelayedByOne,
    OneByOne
}