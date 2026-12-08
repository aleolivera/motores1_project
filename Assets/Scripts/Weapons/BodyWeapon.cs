using UnityEngine;

public class BodyWeapon : MeleeWeapon {
    [Header("Debug")]
    [SerializeField] private float _counter;
    [SerializeField] private bool _canAttack;
    
    SFXPlayer _player;

    private void Awake () {
        _counter    = 0f;
        _canAttack  = true;
    }

    void Start () {
        _hitCollider    = GetComponent<BoxCollider>();
        _player         = GetComponentInParent<SFXPlayer>();

        if (_hitCollider == null) {
            Debug.LogError("BodyWeapon: Collider not found");
        } else {
            _hitCollider.enabled   = false;
            _hitCollider.isTrigger = true;
        }

        if (_player == null) {
            Debug.LogError("BodyWeapon: SFX Player not found");
        }
    }

    void Update () {
        if (_counter > 0f)  _counter -= Time.deltaTime;
        else                _canAttack = true;
    }

    public override void Hit () {
        if (!_canAttack) return;

        _canAttack = false;
        _counter = _hitCooldown;
    }
    public override void EnableHitCollider (bool enabled) => _hitCollider.enabled = enabled;

    private void OnTriggerEnter (Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            _hitCollider.enabled = false;
            
            PlayerHealth player = other.gameObject.GetComponent<PlayerHealth>();
            player.DealDamage(_damage);

            _player.PlaySound(7, 1f);
        }
    }
}
