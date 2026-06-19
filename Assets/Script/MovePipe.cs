using UnityEngine;

public class MovePipe : MonoBehaviour
{
    public float speed = 0.65f;


    
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}
