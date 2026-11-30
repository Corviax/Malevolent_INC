using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    waiting,
    Walking,
    Attacking
}

public class DientesBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform Player;
    [SerializeField] private Transform[] WaitPoints;

    [Header("Settings")]
    [SerializeField] private float WaitingWaitTime = 1f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 180f;
    [SerializeField] private float losePlayerTime = 3f;
    [SerializeField] private float attackRange = 1.5f;

    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.waiting;
    private int _currentWaitIndex;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    private bool _isBiting;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }
    private void Start()
    {
        GoToNextWaitLocation();
    }
    private void Update()
    {
        var distanceToPlayer = Vector3.Distance(Player.position, transform.position);

        switch (_state)
        {
            case EnemyState.waiting:
                Waiting();
                if (distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    _state = EnemyState.Walking;
                }
                break;


            case EnemyState.Walking:
                FollowPlayer();
                
                if(distanceToPlayer <= attackRange)
                {
                    _state = EnemyState.Attacking;
                    StartAttack();
                }
                
                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if(_timeSinceLostPlayer >= losePlayerTime)
                    {
                        _state = EnemyState.waiting;
                        GotoClosestWaitingPoint();
                    }
                }

                else
                {
                    _timeSinceLostPlayer = 0f;
                }

                break;

                
            case EnemyState.Attacking:
                Attack();
                if(!_isBiting && distanceToPlayer > attackRange)
                {
                    _state = EnemyState.Walking;
                    _agent.isStopped = false;
                }
                break;
                
        }
        UpdateAnimations();
    }

    private void Attack()
    {
        _agent.isStopped = true;
        var dirToPlayer = (Player.position - transform.position).normalized;
        dirToPlayer.y = 0f;
        if (dirToPlayer != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(dirToPlayer);
        }
    }

    //Para controles de Animacion en linea de tiempo
    private void OnBiteAnimationEnd()
    {
        _isBiting = false;
    }

    private void StartAttack()
    {
        _agent.isStopped = true;
        _isBiting = true;
        _animator.SetTrigger(name:"Bite");
    }
    private void FollowPlayer()
    {
        _agent.SetDestination(Player.position);
    }

    private void Waiting()
    {
        if (_isWaiting) return;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(routine: WaitAtWaitingLocation());
        }
    }

    private IEnumerator WaitAtWaitingLocation()
    {
        _isWaiting = true;
        _agent.isStopped = true;


        yield return new WaitForSeconds(WaitingWaitTime);

        _agent.isStopped = false;
        GoToNextWaitLocation();
        _isWaiting = false;
     }

    private void GotoClosestWaitingPoint()
    {
    }
    private void GoToNextWaitLocation()
    {
        if (WaitPoints.Length == 0) return;

        _agent.SetDestination(WaitPoints[_currentWaitIndex].position);
        _currentWaitIndex = (_currentWaitIndex + 1) % WaitPoints.Length;
    }

    private void UpdateAnimations()
    {
        var isWalking = _agent.velocity.sqrMagnitude > 0.01f;
        _animator.SetBool(name: "IsWalking", true);
    }

    private bool CanSeePlayer()
    {
        return IsFacingPlayer() && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (Player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = (Player.position - transform.position);
        if(Physics.Raycast(transform.position,dirToPlayer.normalized,out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == Player;
        }

        return true;
    }
}
