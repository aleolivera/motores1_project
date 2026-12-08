using UnityEngine;

public class EnemyAnimation : MonoBehaviour {
    const string IS_WALKING = "IsWalking";
    const string IS_RUNNING = "IsRunning";
    const string TRG_SHOOT = "Shoot";
    const string TRG_HIT = "Hit";
    const string TRG_UNCONSCIOUS = "Unconscious";
    const string TRG_WAKE_UP = "WakeUp";

    Animator _animator;
    EnemyAttack _attack;
    EnemyIA _enemy;
    EnemyStateMachine _stateMachine;
    SFXPlayer _sfxPlayer;

    private void Awake () {
        _animator       = GetComponent<Animator>();
        _attack         = GetComponentInParent<EnemyAttack>();
        _enemy          = GetComponentInParent<EnemyIA>();
        _stateMachine   = GetComponentInParent<EnemyStateMachine>();
        _sfxPlayer      = GetComponentInParent<SFXPlayer>();
    }

    private void OnEnable () {
        _stateMachine.OnStateChangeToIdle           += PlayIdle;
        _stateMachine.OnStateChangeToWalking        += PlayWalking;
        _stateMachine.OnStateChangeToRunning        += PlayRunning;
        _stateMachine.OnStateChangeToShooting       += PlayShooting;
        _stateMachine.OnStateChangeToMeleeHitting   += PlayHitting;
        _stateMachine.OnStateChangeToUnconcious     += PlayUnconscious;
        _stateMachine.OnStateChangeToWakeUp         += PlayWakeUp;
    }
    private void OnDisable () {
        _stateMachine.OnStateChangeToIdle           -= PlayIdle;
        _stateMachine.OnStateChangeToWalking        -= PlayWalking;
        _stateMachine.OnStateChangeToRunning        -= PlayRunning;
        _stateMachine.OnStateChangeToShooting       -= PlayShooting;
        _stateMachine.OnStateChangeToMeleeHitting   -= PlayHitting;
        _stateMachine.OnStateChangeToUnconcious     -= PlayUnconscious;
        _stateMachine.OnStateChangeToWakeUp         -= PlayWakeUp;
    }

    void Start () {
        if (_animator == null)
            Debug.LogError("EnemyAnimation: Animator not found.");
        if (_enemy == null)
            Debug.LogError("EnemyAnimation: Enemy IA not found.");
        if (_sfxPlayer == null)
            Debug.LogError("EnemyAnimation: SFXPlayer not found.");
    }

    public void PlayIdle () {
        _animator.SetBool(IS_WALKING, false);
        _animator.SetBool(IS_RUNNING, false);
    }

    public void PlayWalking () {
        if (_animator.GetBool(IS_WALKING)) return;

        _animator.SetBool(IS_WALKING, true);
        _animator.SetBool(IS_RUNNING, false);
    }

    public void PlayRunning () {
        if (_animator.GetBool(IS_RUNNING)) return;

        _animator.SetBool(IS_RUNNING, true);
        _animator.SetBool(IS_WALKING, false);
    }

    public void PlayShooting () {
        _animator.SetTrigger(TRG_SHOOT);

        _animator.SetBool(IS_WALKING, false);
        _animator.SetBool(IS_RUNNING, false);
    }

    public void PlayHitting () {
        _animator.SetTrigger(TRG_HIT);

        _animator.SetBool(IS_WALKING, false);
        _animator.SetBool(IS_RUNNING, false);
    }

    public void PlayUnconscious () {
        _animator.SetTrigger(TRG_UNCONSCIOUS);

        _animator.SetBool(IS_WALKING, false);
        _animator.SetBool(IS_RUNNING, false);
    }
    public void PlayWakeUp () {
        _animator.SetTrigger(TRG_WAKE_UP);

        _animator.SetBool(IS_WALKING, false);
        _animator.SetBool(IS_RUNNING, false);
    }

    public void Shoot ()                => _attack.HandleShoot();
    public void Hit ()                  => _attack.HandleKick();
    public void BackToPatrol ()         => _enemy.BackToPatrol();
    public void OnShotAnimationEnd ()   => _stateMachine.State = EnemyActionState.Idle;
    public void PlayGrassStepSfx ()     => _sfxPlayer.PlaySound(0, 1f);
    public void PlaySwipeSfx ()         => _sfxPlayer.PlaySound(6, 1f);
    public void EnableMeleeHitCollider (int enabled) {
        switch (enabled) {
            case 0:     _attack.EnableMeleeHitCollider(false);  return;
            case 1:     _attack.EnableMeleeHitCollider(true);   break;
            default:    return;
        }
    } 
}
