using UnityEngine;
using Unity.Cinemachine;
using System;

public class CameraShakeManager : MonoBehaviour {
    private static CameraShakeManager _instance;
    public static CameraShakeManager Instance => _instance;

    [Header("Camera ref")]
    [SerializeField] private CinemachineImpulseListener _impulseListener;
    private float _defaultImpulseForce = 0.5f;

    private void Awake () {
        if(_instance == null) {
            _instance = this;
        }
    }

    private void Start () {
        if (_impulseListener == null)
            Debug.Log("CameraShakeManager: Impulse listener not found.");
    }

    public void Shake (CinemachineImpulseSource impulseSource) {
        if (impulseSource == null)  return;
        
        impulseSource.GenerateImpulseWithForce(_defaultImpulseForce);
    }

    public void Shake(CameraShakeData data, CinemachineImpulseSource impulseSource) {
        if (impulseSource == null)  return;
        
        if(data == null) {
            Shake(impulseSource);
            return;
        }

        SetImpulseData(data,impulseSource);
        impulseSource.GenerateImpulseWithForce(data.ImpulseForce);
    }

    public void SetImpulseData (CameraShakeData data, CinemachineImpulseSource impulseSource) {
        impulseSource.ImpulseDefinition.ImpulseDuration     = data.ImpulseTime;
        impulseSource.DefaultVelocity                       = data.ImpulseDefaultVelocity;
        impulseSource.ImpulseDefinition.CustomImpulseShape  = data.ImpulseCurve;

        _impulseListener.ReactionSettings.AmplitudeGain     = data.ListenerAmplitude;
        _impulseListener.ReactionSettings.FrequencyGain     = data.ListenerFrecuency;
        _impulseListener.ReactionSettings.Duration          = data.ListenerDuration;
    }
}
