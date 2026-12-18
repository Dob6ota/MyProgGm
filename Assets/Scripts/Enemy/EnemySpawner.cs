using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private int _maxEnemies = 3;
    [SerializeField] private float _spawnInterval = 15f;

    [Header("—сылки со сцены")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _base;
    [SerializeField] private Transform[] _patrolPoints;

    private int _currentEnemies = 0;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnInterval);

            if (_currentEnemies < _maxEnemies)
                SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemy = Instantiate(_enemyPrefab, _spawnPoint.position, _spawnPoint.rotation);
        _currentEnemies++;

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
            ai.SetTargets(_player, _base, _patrolPoints);

        Health health = enemy.GetComponent<Health>();
        if (health != null)
            health.OnDeath += OnEnemyDied;
    }

    private void OnEnemyDied()
    {
        _currentEnemies--;
    }
}