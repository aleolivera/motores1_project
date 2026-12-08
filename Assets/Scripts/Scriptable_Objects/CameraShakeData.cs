using UnityEngine;

[CreateAssetMenu(fileName = "CameraShakeData", menuName = "Scriptable Objects/CameraShakeData")]
public class CameraShakeData : ScriptableObject {
    [Header("Impulse Source Settings")]
    [SerializeField] private float _impulseTime = 0.3f;
    [SerializeField] private float _impulseForce = 1f;
    [SerializeField] private Vector3 _impulseDefaultVelocity = new Vector3(0f,-1f,0f);
    [SerializeField] private AnimationCurve _impulseCurve;

    [Header("Impulse Listener Settings")]
    [SerializeField] private float _listenerAmplitude = 1f;
    [SerializeField] private float _listenerFrecuency = 1f;
    [SerializeField] private float _listenerDuration = 1f;

    public float ImpulseTime                { get => _impulseTime; }
    public float ImpulseForce               { get => _impulseForce; }
    public Vector3 ImpulseDefaultVelocity   { get => _impulseDefaultVelocity; }
    public AnimationCurve ImpulseCurve      { get => _impulseCurve; }
    public float ListenerFrecuency          { get => _listenerFrecuency; }
    public float ListenerAmplitude          { get => _listenerAmplitude; }
    public float ListenerDuration           { get => _listenerDuration; }
}
