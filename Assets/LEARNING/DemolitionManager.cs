
using UnityEngine;

public class DemolitionManager : MonoBehaviour
{
    [Header("TNT Settings")]
    public GameObject tntPrefab;
    public Transform spawnPoint;

    [Header("Game Settings")]
    public int totalTNT = 3;

    private int remainingTNT;

    void Start()
    {
        remainingTNT = totalTNT;

        SpawnTNT();
    }

    void SpawnTNT()
    {
        if (remainingTNT <= 0)
        {
            Debug.Log("GAME OVER! No TNT remaining.");
            return;
        }

        GameObject newTNT = Instantiate(
            tntPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        TNTBomb bomb = newTNT.GetComponent<TNTBomb>();

        if (bomb != null)
        {
            bomb.Initialize(this);
        }

        Debug.Log("TNT spawned! Remaining: " + remainingTNT);
    }

    public void OnItemTriggered()
    {
        remainingTNT--;

        Debug.Log("TNT exploded! Remaining: " + remainingTNT);

        // Temporary: spawn the next TNT after each explosion.
        // We will add building destruction detection next.

        if (remainingTNT > 0)
        {
            SpawnTNT();
        }
        else
        {
            Debug.Log("GAME OVER! No TNT remaining.");
        }
    }
}
