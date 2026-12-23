using UnityEngine;

public class MOVEMENT : MonoBehaviour
{
   
    void Start()
    {
        Debug.Log("My first game!");
    }

    
    void Update()
    {
        transform.Translate(0, 0, 3 * Time.deltaTime);
    }
}
