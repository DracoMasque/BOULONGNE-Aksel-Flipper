using UnityEngine;

public class ObstacleTeleport : MonoBehaviour
{
    [SerializeField] private GameObject targetPoint;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            other.transform.position = targetPoint.transform.position;
        }
    }
}
