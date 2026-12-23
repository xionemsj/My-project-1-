using UnityEngine;

public class AddForce : MonoBehaviour
{
    public Rigidbody rigidbody;
    public float force;
    public Vector2 direction; 
    
    void Start()
    {
        //add force to the ball
        Debug.Log("Start, adding force");
        rigidbody.AddForce(force * direction, ForceMode.Impulse);
    }
    
    void Update()
    {
        //move at a constant speed
        //rigidbody.linearVelocity = direction * 2;
    }
}
