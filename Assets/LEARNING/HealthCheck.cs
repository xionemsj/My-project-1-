using UnityEngine;

public class HealthCheck : MonoBehaviour
{
    public int health = 100;
    void Start()
    {
        if (health > 0)
            Debug.Log("Player is alive");
        else
            Debug.Log("Game Over!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
