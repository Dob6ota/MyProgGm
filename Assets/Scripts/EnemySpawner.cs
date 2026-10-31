using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _spawnPoint;

    private int _maxEnemies = 3;

    private void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            int currentEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;

            while (currentEnemies < _maxEnemies)
            {
                Instantiate(_enemyPrefab, _spawnPoint.position, _spawnPoint.rotation);
                currentEnemies++;
            }

            yield return new WaitForSeconds(1f);
        }
    }
}