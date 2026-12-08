using System;
using UnityEngine;

public class EnemyAttack : MonoBehaviour {
    [Header("Attack Settings")]
    [SerializeField] private FireWeapon _fireWeapon;
    [SerializeField] private MeleeWeapon _meleeWeapon;

    EnemyIA _enemyIA;
    
    public float ShootRange => _fireWeapon.ShootRange; 
    public float MeleeRange => _meleeWeapon.AttackRange;
    
    void Start() {
        _enemyIA = GetComponent<EnemyIA>();

        if(_enemyIA == null) {
            Debug.LogWarning("EnemyAttack: EnemyIA not found");
        }
        if(_fireWeapon == null) {
            Debug.LogWarning("EnemyAttack: Weapon not found");
        }
    }

    public void HandleShoot ()  => _fireWeapon.Fire();
    public void HandleKick ()   => _meleeWeapon.Hit();

    public void EnableMeleeHitCollider (bool enabled) => _meleeWeapon.EnableHitCollider(enabled);
    
    
}