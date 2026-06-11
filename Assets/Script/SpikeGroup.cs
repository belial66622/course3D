using System.Collections;
using UnityEngine;

public class SpikeGroup : MonoBehaviour
{
    private SpikeAnimation[] groupAnimation;

    [SerializeField] private groupAnimationEnum animationType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        groupAnimation = GetComponentsInChildren<SpikeAnimation>();
    }

    public void ActivateAnimation()
    {
        StartCoroutine(ActivateAnimationCour());
    }

    IEnumerator ActivateAnimationCour()
    {
        if (animationType == groupAnimationEnum.All)
        {
            for (int i = 0; i < groupAnimation.Length; i++)
            {
                groupAnimation[i].StartAnimation();
            }
        }
        else if (animationType == groupAnimationEnum.Ascending)
        {
            for (int i = 0; i < groupAnimation.Length; i++)
            {
                groupAnimation[i].StartAnimation();
                yield return new WaitForSeconds(.1f);
            }
        }
        else
        {
            for (int i = groupAnimation.Length-1; i >= 0; i--)
            {
                groupAnimation[i].StartAnimation();
                yield return new WaitForSeconds(.1f);
            }
        }
    }
}


enum groupAnimationEnum
{ 
    All,
    Ascending,
    Descending,
}