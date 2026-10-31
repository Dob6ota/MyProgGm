using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _enemyAI.StartChasing();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _enemyAI.StopChasing();
        }
    }
}