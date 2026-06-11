using System.Collections;
using Assets.Script.Interface;
using Assets.Script;
using ObstacleCourse3D;
using UnityEngine;

public class Health : MonoBehaviour, IDamage
{
    [SerializeField] private ParticleSystem impactEffect;
    [SerializeField] private GameObject PlayerVisual;
    [SerializeField] private ThirdPersonController Control;
    [SerializeField] private SpawnPlayer spawn;
    private bool canDamage = true;

    public void Damage()
    {
        if(!canDamage) return;
        DeathEffect();
    }


    private void DeathEffect()
    {
        impactEffect.transform.position = transform.position;
        impactEffect.Play();
        ChangeState(false);
        StartCoroutine(Utilities.Delay(2, () => ChangeState(true)));
    }

    public void ChangeState(bool condition)
    {
        canDamage = condition;
        if (condition == true)
        { spawn.SpawnToCheckPoint(); }
        PlayerVisual.SetActive(condition);
        Control.ChangeControl(condition);
    }
     
}
