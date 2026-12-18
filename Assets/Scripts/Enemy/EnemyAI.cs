using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private Transform[] _patrolPoints;
    private Transform _player;
    private Transform _base;

    [SerializeField] private SwordAttack _swordAttack;

    [SerializeField] private float _attackPlayerDistance = 1.7f;
    [SerializeField] private float _attackBaseDistance = 2f;
    [SerializeField] private float _pointReachedDistance = 0.5f;

    private NavMeshAgent _agent;
    private int _currentPoint = 0;
    private bool _chasingPlayer = false;
    private bool _attackingBase = false;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        if (_player != null && _base != null && _patrolPoints != null && _patrolPoints.Length > 0)
        {
            _agent.SetDestination(_patrolPoints[0].position);
        }
    }

    // Спавнер вызовет это сразу после Instantiate
    public void SetTargets(Transform player, Transform baseTransform, Transform[] patrolPoints)
    {
        _player = player;
        _base = baseTransform;
        _patrolPoints = patrolPoints;
    }

    private void Update()
    {
        if (_agent == null || !_agent.isOnNavMesh) return;
        if (_patrolPoints == null || _patrolPoints.Length == 0) return;
        if (_player == null || _base == null || _swordAttack == null) return;

        if (_chasingPlayer)
            ChasePlayer();
        else if (_attackingBase)
            AttackBase();
        else
            Patrol();
    }

    private void Patrol()
    {
        if (_agent.pathPending || _agent.remainingDistance >= _pointReachedDistance)
            return;

        _currentPoint++;

        if (_currentPoint >= _patrolPoints.Length)
        {
            _attackingBase = true;
            _agent.SetDestination(_base.position);
            return;
        }

        _agent.SetDestination(_patrolPoints[_currentPoint].position);
    }

    private void ChasePlayer()
    {
        _agent.SetDestination(_player.position);

        if (Vector3.Distance(transform.position, _player.position) < _attackPlayerDistance)
        {
            _agent.ResetPath();
            _swordAttack.Attack();
        }
    }

    private void AttackBase()
    {
        _agent.SetDestination(_base.position);

        if (Vector3.Distance(transform.position, _base.position) < _attackBaseDistance)
        {
            _agent.ResetPath();
            _swordAttack.Attack();
        }
    }

    public void StartChasing() => _chasingPlayer = true;

    public void StopChasing()
    {
        _chasingPlayer = false;

        if (_attackingBase)
            _agent.SetDestination(_base.position);
        else if (_patrolPoints != null && _patrolPoints.Length > 0)
            _agent.SetDestination(_patrolPoints[_currentPoint].position);
    }
}