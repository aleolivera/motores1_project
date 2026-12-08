using UnityEngine;
[RequireComponent(typeof(BoxCollider))]
public abstract class MeleeWeapon : MonoBehaviour, IMeleeWeapon {
    [Header("Melee Weapon Settings")]
    [SerializeField] protected int _damage = 10;
    [SerializeField] protected float _hitCooldown = 1f;
    [SerializeField] protected float _attackRange = 2f;

    protected BoxCollider _hitCollider;
    public float AttackRange => _attackRange;
    public int Damage => _damage;

    abstract public void Hit ();
    abstract public void EnableHitCollider (bool enabled);
}
