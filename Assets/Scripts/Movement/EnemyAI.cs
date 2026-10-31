using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform[] _points;
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _base;
    [SerializeField] private SwordAttack _swordAttack;

    private NavMeshAgent _agent;
    private int _currentPoint = 0;
    private bool _chasingPlayer = false;
    private bool _attackingBase = false;

    private void Start()
    {
        GameObject waypoints = GameObject.Find("EnemyWaypoints");

        if (waypoints == null || waypoints.transform.childCount == 0)
        {
            Debug.LogError("Не найдены точки EnemyWaypoints!", gameObject);
            enabled = false;
            return;
        }

        _points = new Transform[waypoints.transform.childCount];

        for (int i = 0; i < _points.Length; i++)
            _points[i] = waypoints.transform.GetChild(i);

        if (_player == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                _player = player.transform;
        }

        if (_base == null)
        {
            GameObject baseObject = GameObject.FindGameObjectWithTag("Base");
            if (baseObject != null)
                _base = baseObject.transform;
        }

        if (_base == null)
        {
            Debug.LogError("Не найдена база с тегом Base!", gameObject);
            enabled = false;
            return;
        }

        _agent = GetComponent<NavMeshAgent>();
        _agent.SetDestination(_points[0].position);
    }

    private void Update()
    {
        if (_agent == null || !_agent.isOnNavMesh)
            return;

        if (_chasingPlayer)
        {
            _agent.SetDestination(_player.position);

            if (Vector3.Distance(transform.position, _player.position) < 1.7f)
            {
                _agent.ResetPath();
                _swordAttack.Attack();
            }

            return;
        }

        if (_attackingBase)
        {
            if (Vector3.Distance(transform.position, _base.position) < 2f)
            {
                _agent.ResetPath();
                _swordAttack.Attack();
            }

            return;
        }

        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
        {
            _currentPoint++;

            if (_currentPoint >= _points.Length)
            {
                _attackingBase = true;
                _agent.SetDestination(_base.position);
                return;
            }

            _agent.SetDestination(_points[_currentPoint].position);
        }
    }

    public void StartChasing()
    {
        _chasingPlayer = true;
    }

    public void StopChasing()
    {
        _chasingPlayer = false;

        if (_attackingBase)
        {
            _agent.SetDestination(_base.position);

            if (Vector3.Distance(transform.position, _base.position) < 2.5f)
            {
                _swordAttack.Attack();
            }

            return;
        }
    }
}