using Assets.Script;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    [SerializeField]private SpawnObject SpawnPoint;
    public void SpawnToCheckPoint()
    { 
        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = SpawnPoint.transform.position;
        }

        transform.position = SpawnPoint.transform.position;

        if (controller != null)
        {
            controller.enabled = true;
        }
        Debug.Log($"transform : {transform.position}, spawn pos : {SpawnPoint.transform.position}]");
    }

    private void RegisterSpawnPoint(SpawnObject point)
    { 
        SpawnPoint = point;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out SpawnObject obj))
        {
            obj.ActivateSpawnPoint(true);
            if (SpawnPoint != null)
            {
                SpawnPoint.ActivateSpawnPoint(false);
            }
            RegisterSpawnPoint(obj);
        }
        else if (other.TryGetComponent(out EndGame end))
        {
            end.End();
        }

    }
}
