
using System.Collections;
using UnityEngine;

public class TNTBomb : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float delaySeconds = 3f;
    public float radius = 5f;
    public float force = 30f;
    public float upwardsModifier = 0.6f;

    [Header("References")]
    public LayerMask buildingLayer;
    public GameObject visualEffect;

    private Camera mainCam;
    private Collider2D triggerCol;

    private bool isDragging = false;
    private bool isPlaced = false;

    private DemolitionManager manager;

    public void Initialize(DemolitionManager gameManager)
    {
        manager = gameManager;
    }

    void Awake()
    {
        mainCam = Camera.main;
        triggerCol = GetComponent<Collider2D>();

        if (triggerCol != null)
            triggerCol.isTrigger = true;

        Debug.Log("TNT READY!");
    }

    void OnMouseDown()
    {
        if (isPlaced) return;

        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging || isPlaced) return;

        Vector3 mousePosition = mainCam.ScreenToWorldPoint(
            new Vector3(
                Input.mousePosition.x,
                Input.mousePosition.y,
                Mathf.Abs(mainCam.transform.position.z)
            )
        );

        mousePosition.z = 0f;
        transform.position = mousePosition;
    }

    void OnMouseUp()
    {
        if (!isDragging || isPlaced) return;

        isDragging = false;
        isPlaced = true;

        Debug.Log("TNT PLACED!");

        if (triggerCol != null)
            triggerCol.enabled = false;

        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        Debug.Log("COUNTDOWN STARTED!");

        yield return new WaitForSeconds(delaySeconds);

        Debug.Log("BOOM!");

        ApplyRadialImpulse();
    }

    void ApplyRadialImpulse()
    {
        if (visualEffect != null)
        {
            Instantiate(visualEffect, transform.position, Quaternion.identity);
        }

        Debug.Log("EXPLOSION POSITION: " + transform.position);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            radius,
            buildingLayer
        );

        Debug.Log("BUILDING BLOCKS FOUND: " + hits.Length);

        foreach (Collider2D hit in hits)
        {
            Rigidbody2D rb = hit.attachedRigidbody;

            if (rb == null)
            {
                Debug.LogWarning("Building block has no Rigidbody2D!");
                continue;
            }

            if (rb.bodyType == RigidbodyType2D.Kinematic)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
            }

            Vector2 direction =
                rb.worldCenterOfMass - (Vector2)transform.position;

            float distance = direction.magnitude;

            if (distance > 0.01f)
            {
                float falloff = Mathf.Clamp01(1f - distance / radius);

                Vector2 impulseDirection =
                    (direction.normalized +
                    Vector2.up * upwardsModifier).normalized;

                rb.AddForce(
                    impulseDirection * force * falloff,
                    ForceMode2D.Impulse
                );

                Debug.Log("FORCE APPLIED TO: " + hit.name);
            }
        }

        if (manager != null)
        {
            manager.OnItemTriggered();
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
