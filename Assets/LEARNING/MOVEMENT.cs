using UnityEngine;

public class MOVEMENT : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 5f;
    void Start()
    {
        Debug.Log("My first game!");
    }

    
    void Update()
    {
        transform.Translate(
            
            Vector3.forward * moveSpeed * Time.deltaTime);
    }
}
