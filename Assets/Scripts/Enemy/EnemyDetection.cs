using System;
using UnityEngine;

public enum DetectionState { OnPatrol, OnPatrolLocation,OnCaution, OnAlert, Checking, Disabled }
public class EnemyDetection : MonoBehaviour {
    [Header("Time Settings")]
    [SerializeField] private float _patrolTime  = 4f;
    [SerializeField] private float _cautionTime = 6f;
    [SerializeField] private float _checkTime   = 6f;
    [SerializeField] private float _alertTime   = 6f;
    [SerializeField] private float _disableTime = 20f;
    [SerializeField] private float _visionTime  = 0.2f;
    
    [Header("Debug")]
    [SerializeField] private DetectionState _state = DetectionState.OnPatrol;

    public static event Action OnPlayerDetected;
    public static event Action OnEnemyDisabled;

    public DetectionState State { 
        get { return _state; } 
        set { 
            _state = value;
            switch (_state) {
                case DetectionState.OnAlert:    OnPlayerDetected?.Invoke();     break;
                case DetectionState.Disabled:   OnEnemyDisabled?.Invoke();      break;
                default: break;
            }
        } 
    }
    public float PatrolTime     { get => _patrolTime;   set => _patrolTime  = value; }
    public float CautionTime    { get => _cautionTime;  set => _cautionTime = value; } 
    public float CheckTime      { get => _checkTime;    set => _checkTime   = value; } 
    public float AlertTime      { get => _alertTime;    set => _alertTime   = value; } 
    public float DisableTime    { get =>_disableTime;   set => _disableTime = value; } 
    public float VisionTime     { get => _visionTime;   set => _visionTime  = value; } 
}
