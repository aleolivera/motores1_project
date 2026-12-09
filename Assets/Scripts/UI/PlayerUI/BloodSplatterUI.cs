using System;
using UnityEngine;
using UnityEngine.UI;

public class BloodSplatterUI : MonoBehaviour {
    [Header("Settings")]
    [SerializeField]                    private Image _blood;
    [SerializeField, Range(0f,255f)]    private float _maxAlphaValue;

    private void OnEnable () {
        PlayerHealth.OnHealthDamage     += HandleOnHealthChange;
        PlayerHealth.OnHealthRestore    += HandleOnHealthChange;
    }
    private void OnDisable() {
        PlayerHealth.OnHealthDamage     -= HandleOnHealthChange;
        PlayerHealth.OnHealthRestore    -= HandleOnHealthChange;
    }

    private void Start () {
        _blood          = GetComponentInChildren<Image>();
        _blood.color    = Color.clear;
    }

    private void HandleOnHealthChange (int health, int maxHealth) {
        float splatterAlpha = 1f - ((float) health / maxHealth);
        _blood.color        = new Color(255f, 255f, 255f, splatterAlpha);
    }
}
