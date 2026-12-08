using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShaker : MonoBehaviour {
    CinemachineImpulseSource _impulseSource;
    [Header("Settings")]
    [SerializeField] private CameraShakeData data;

    private void OnEnable () {
        PlayerHealth.OnHealthDamage += HandleOnHealthDamage;
    }
    private void OnDisable () {
        PlayerHealth.OnHealthDamage -= HandleOnHealthDamage;
    }

    private void Start () {
        _impulseSource = GetComponent<CinemachineImpulseSource>();

        if (data == null)
            Debug.LogError("CameraShaker: Camera Shake Data not found.");
    }

    private void HandleOnHealthDamage (int damage, int maxHealth) => 
        CameraShakeManager.Instance.Shake(_impulseSource);
    
}
