using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyIA : MonoBehaviour {
    [Header("Movement")]
    [SerializeField] private float _normalSpeed = 2f;
    [SerializeField] private float _maxSpeed = 4f;

    [Header("Rotation")]
    [SerializeField] private float _rotationSpeed = 7f;
    [SerializeField] private float _patrolRotationSpeed = 3f;
    [SerializeField] private float _alertRotationSpeed = 10f;

    [Header("Patrol")]
    [SerializeField] private List<Transform> _patrolLocations;
    
    [Header("Debug")]
    [SerializeField] private float _timeCounter = 0f;
    [SerializeField] private float _visionCounter = 0f;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private Transform _player;
    [SerializeField] private float _playerVisibility;
    [SerializeField] private Vector3 _targetPosition;
    [SerializeField] private Quaternion _patrolRotation;
    [SerializeField] private int _indexLocation = 0;

    private NavMeshAgent _agent;
    private EnemyHealth _health;
    private EnemyAttack _attack;
    private EnemyVision _vision;
    private EnemyDetection _detection;
    private EnemyStateMachine _stateMachine;
    private IconDisplay _iconDisplay;
    private SFXPlayer _sfxPlayer;

    public Vector3 PlayerPosition{ get { return _player.position; } }
    public DetectionState DetectionState { get { return _detection.State; } }

    void Awake() {
        _speed          = _normalSpeed;
        _rotationSpeed  = _patrolRotationSpeed;
    }

    private void OnEnable () => PlayerStateMachine.OnStateChangedToDead += BackToPatrol;
    

    private void OnDisable () => PlayerStateMachine.OnStateChangedToDead -= BackToPatrol;
    

    void Start() {
        _agent          = GetComponent<NavMeshAgent>();
        _health         = GetComponent<EnemyHealth>();
        _attack         = GetComponent<EnemyAttack>();
        _vision         = GetComponent<EnemyVision>();
        _detection      = GetComponent<EnemyDetection>();
        _stateMachine   = GetComponent<EnemyStateMachine>();
        _sfxPlayer      = GetComponent<SFXPlayer>();
        _iconDisplay    = GetComponentInChildren<IconDisplay>();

        foreach (Transform t in _patrolLocations) {
            if(t == null)   Debug.Log("EnemyMovement: Patrol location is empty.");
            else            _targetPosition = transform.position;
            
        }
        if(_health == null)         Debug.Log("EnemyMovement: Enemy health not found.");
        
        if(_attack == null)         Debug.Log("EnemyMovement: Enemy attack not found.");
        
        if(_vision == null)         Debug.Log("EnemyMovement: Enemy vision not found.");
        
        if(_detection == null)      Debug.Log("EnemyMovement: Enemy detection not found.");
        
        if(_iconDisplay == null)    Debug.Log("EnemyMovement: Icon Display not found.");
        
        if(_sfxPlayer == null)      Debug.Log("EnemyMovement: SFX Player not found.");
        
        if(_agent == null)          Debug.Log("EnemyMovement: NavMesh Agent not found.");
        else                        _agent.speed = _speed;
        
        _targetPosition = _patrolLocations[_indexLocation].position;
        _timeCounter    = _detection.PatrolTime;
    }

    void VisionCheck () {
        if(_visionCounter > 0f)     _visionCounter -= Time.deltaTime;
        else {
            _playerVisibility   = _vision.GetVisibility(out _player);
            _visionCounter      = _detection.VisionTime;
        }
    }

    void Update() {
        VisionCheck();
        switch (_detection.State) {
            case DetectionState.OnPatrol:           PatrolBehaviour();          break;
            case DetectionState.OnPatrolLocation:   PatrolLocationBehaviour();  break;
            case DetectionState.OnCaution:          CautionBehaviour();         break;
            case DetectionState.OnAlert:            AlertBehaviour();           break;
            case DetectionState.Disabled:           DisabledBehaviour();        break;
            case DetectionState.Checking:           CheckingBehaviour();        break;

            default: _detection.State = DetectionState.OnPatrol;                break;
        }
    }


    private void PatrolLocationBehaviour () {
        if (_player != null) {
            _targetPosition = _player.position;
            SetDetectionState(DetectionState.OnCaution);
            return;
        }

        if (_timeCounter < _detection.PatrolTime) {
            _timeCounter += Time.deltaTime;

            if (transform.rotation.y != _patrolRotation.eulerAngles.y) 
                RotateTo(_patrolRotation);
            

        } else {
            SetDetectionState(DetectionState.OnPatrol);
        }
    }

    private void PatrolBehaviour () {
        if (_stateMachine.State == EnemyActionState.WakeUp) return;

        if (_player != null) {
            _targetPosition = _player.position;
            SetDetectionState(DetectionState.OnCaution);
            return;
        }

        MoveToTarget();
        _stateMachine.State = EnemyActionState.Walking;
    }

    private void CautionBehaviour () {
        if (_player != null) {
            _targetPosition = _player.position;
            _timeCounter = 0f;

            float distanceToPlayer = Vector3.Distance(transform.position, _targetPosition);
            if (distanceToPlayer < _vision.Range * 0.5f) {
                SetDetectionState(DetectionState.OnAlert);
                return;
            }
        }

        if(Vector3.Distance(_targetPosition, transform.position) > 1f) {
            MoveToTarget();
            _stateMachine.State = EnemyActionState.Walking;
        } else {
            _timeCounter += Time.deltaTime;
            _stateMachine.State = EnemyActionState.Idle;
            SetDetectionState(DetectionState.Checking);
        }
        
        if(_timeCounter < _detection.CautionTime) {
            return;
        }
        
        TargetNextPatrolLocation();
        SetDetectionState(DetectionState.OnPatrol);
    }

    private void AlertBehaviour () {
        //PLAYER en rango de vision
        if (_player != null) {
            _targetPosition = _player.position;
            _timeCounter = 0f;
            RotateToTarget();

            float distanceToPlayer = Vector3.Distance(transform.position, _targetPosition);
            float halfVisionRange = _vision.Range * 0.5f;
            
            //Player en rango de vision pero muy lejos para disparar
            if ( distanceToPlayer > halfVisionRange && 
                _stateMachine.State != EnemyActionState.Shooting && 
                _stateMachine.State != EnemyActionState.MeleeHitting) {
                
                _speed = _maxSpeed;
                _stateMachine.State = EnemyActionState.Running;
                MoveToTarget();
                return;
            }

            //Player en rango de tiro
            //const float MELEE_ATTACK_DISTANCE = 1f;
            if( distanceToPlayer <= halfVisionRange &&
                distanceToPlayer > _attack.MeleeRange) {
                
                _stateMachine.State = EnemyActionState.Shooting;
                StopMovement();
                return;
            }

            //Player muy cerca para disparar
            _stateMachine.State = EnemyActionState.MeleeHitting;
            StopMovement();
            return;
        }

        const float DISTANCE_TO_STOP = 0.3f; 
        //PLAYER fuera de rango de vision
        if (Vector3.Distance(_targetPosition, transform.position) > DISTANCE_TO_STOP) {
            _speed = _maxSpeed;
            _stateMachine.State = EnemyActionState.Running;
            MoveToTarget();
        } else {
            _stateMachine.State =  EnemyActionState.Idle;
            SetDetectionState(DetectionState.Checking);
            return;
        }
        
    }

    private void CheckingBehaviour () {
        if (_player != null) {
            SetDetectionState(DetectionState.OnAlert);
            return;
        }

        if (_timeCounter < _detection.CheckTime) {
            _timeCounter += Time.deltaTime;
            return;
        }

        TargetNextPatrolLocation();
        SetDetectionState(DetectionState.OnPatrol);
    }

    private void DisabledBehaviour () {
        if (_timeCounter < _detection.DisableTime) {
            _timeCounter += Time.deltaTime;
            return;
        } 
        
        _health.RestoreHealth(_health.MaxHealth);
        _stateMachine.State = EnemyActionState.WakeUp;
        SetDetectionState(DetectionState.OnPatrol);
    }

    public void DisableEnemy () {
        _sfxPlayer.PlaySound(4, 1f);
        _stateMachine.State = EnemyActionState.Unconscious;
        SetDetectionState(DetectionState.Disabled);
    }

    private void MoveToTarget () {
        _agent.speed = _speed;
        _agent.isStopped = false;
        _agent.SetDestination(_targetPosition);
    }

    private void StopMovement () {
        _speed = 0f;
        _agent.speed = _speed;
        _agent.isStopped = true;
        _agent.SetDestination(transform.position);
    }

    private void RotateTo (Quaternion targetRotation) {
        transform.rotation = Quaternion.Slerp(
                                            transform.rotation,
                                            targetRotation,
                                            _rotationSpeed * Time.deltaTime);
    }

    private void RotateToTarget () => 
        transform.forward = _targetPosition - transform.position;
    

    private void TargetNextPatrolLocation () {
        if (++_indexLocation >= _patrolLocations.Count) 
            _indexLocation = 0;
        
        _targetPosition = _patrolLocations[_indexLocation].position;
    }

    private void SetDetectionState (DetectionState status) {
        _detection.State = status;

        switch (status) {
            case DetectionState.OnPatrol:
                _speed = _normalSpeed;
                _rotationSpeed = _patrolRotationSpeed;
                _iconDisplay.ChangeIcon(0, Color.green);
                break;
            
            case DetectionState.OnPatrolLocation:
                _stateMachine.State = EnemyActionState.Idle;
                _timeCounter = 0f;
                StopMovement();
                _rotationSpeed = _patrolRotationSpeed;
                _iconDisplay.ChangeIcon(0, Color.grey);
                break;
            
            case DetectionState.OnCaution:
                _timeCounter = 0f;
                _speed = _normalSpeed;
                _agent.speed = _speed;
                _agent.isStopped = false;
                _iconDisplay.ChangeIcon(1, Color.yellow);
                _sfxPlayer.PlaySound(1);
                break;

            case DetectionState.Checking:
                _timeCounter = 0f;
                StopMovement();
                _iconDisplay.ChangeIcon(1, Color.yellow);
                break;

            case DetectionState.OnAlert:
                _timeCounter = 0f;
                _speed = _maxSpeed;
                _agent.speed = _speed;
                _agent.isStopped = false;
                _rotationSpeed = _alertRotationSpeed;
                _iconDisplay.ChangeIcon(2, Color.red);
                _sfxPlayer.PlaySound(2);
                break;

            case DetectionState.Disabled:
                _timeCounter = 0f;
                StopMovement();
                _iconDisplay.ChangeIcon(3, Color.white);
                break;

            default:
                break;
        }
    }

    public void RespondToAlarm (Transform player) {
        if (player == null || 
            _detection.State == DetectionState.Disabled)    return;

        _player = player;
        SetDetectionState(DetectionState.OnAlert);
    }

    public void BackToPatrol () {
        _player = null;
        TargetNextPatrolLocation();
        
        SetDetectionState (DetectionState.OnPatrol);
        _stateMachine.State = EnemyActionState.Idle;
        
        _sfxPlayer.PlaySound(3);
    }

    public void HandleCollitionWithPlayer (Transform player) {
        if (_stateMachine.State == EnemyActionState.Idle) return;
        
        switch (_detection.State) {
            case DetectionState.OnPatrol:
                SetDetectionState(DetectionState.OnCaution);
                break;

            case DetectionState.OnCaution:
                SetDetectionState(DetectionState.OnAlert);
                break;

            default:
                break;
        }
        _player = player;
    }


    private void OnTriggerEnter (Collider other) {
        if ( other.CompareTag("PatrolLocation") && 
             _detection.State == DetectionState.OnPatrol) {

            PatrolLocation location = other.gameObject.GetComponent<PatrolLocation>();
            _detection.PatrolTime   = location.PatrolTime;
            _patrolRotation         = location.transform.rotation;

            TargetNextPatrolLocation();
            
            SetDetectionState(DetectionState.OnPatrolLocation);
        }
    }
    /*
    private void OnCollisionEnter (Collision collision) {
        if (collision.gameObject.CompareTag("Player")) {
            
        }
    }
    */
    private void OnDrawGizmosSelected () {
        if (_agent == null || !_agent.hasPath) return;
        Vector3[] corners = _agent.path.corners;
        Gizmos.color = Color.yellow;
        
        for(int i = 0; 0 < corners.Length -1; i++) {
            if (i + 1 >= corners.Length) break;
            Gizmos.DrawLine(corners[i], corners[i+1]);
        }
    }
}