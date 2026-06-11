using Assets.Script;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private Direction direction;
    [SerializeField]
    private LayerMask mask;
    [SerializeField]
    private float speed;

    private float speedDefault;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speedDefault = speed;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, direction == Direction.Right ? transform.right : transform.right * -1,speed*Time.deltaTime,mask))
        { 
            direction = direction == Direction.Right? Direction.Left : Direction.Right;
            speed = speedDefault + (Utilities.Randomizer() * speedDefault);
        }
        transform.position += Vector3.right * (direction == Direction.Right ? 1 : -1) * Time.deltaTime * speed;
    }
}

public enum Direction
{ 
    Right,
    Left,
}
