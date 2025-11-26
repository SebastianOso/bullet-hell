using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Executes sequences of radial shot patterns over time,
/// automatically cycling between all assigned patterns.
/// </summary>
public class RadialShotWeapon : MonoBehaviour
{
    [SerializeField] private RadialShotPattern[] _patterns;
    private int _currentPatternIndex = 0;

    private bool _onShotPattern = false;

    /// <summary>
    /// Starts executing a pattern when none is currently active.
    /// </summary>
    private void Update()
    {
        if (_onShotPattern)
            return;

        StartCoroutine(RunPatternFor10Seconds());
    }

    /// <summary>
    /// Runs the current shot pattern for a fixed duration, applying
    /// each RadialShotSetting in sequence.
    /// Includes support for StartWait and EndWait.
    /// </summary>
    private IEnumerator RunPatternFor10Seconds()
    {
        _onShotPattern = true;

        RadialShotPattern pattern = _patterns[_currentPatternIndex];

        if (pattern.PatternSettings == null || pattern.PatternSettings.Length == 0)
        {
            Debug.LogError($"El patrón '{pattern.name}' no tiene PatternSettings asignados.");
            _onShotPattern = false;
            yield break;
        }

        float timer = 10f;
        int settingIndex = 0;

        yield return new WaitForSeconds(pattern.StartWait);

        while (timer > 0f)
        {
            RadialShotSettings setting = pattern.PatternSettings[settingIndex];

            Vector2 center = transform.position;
            Vector2 aimDirection = transform.up;

            ShotAttack.RadialShot(center, aimDirection, setting);

            yield return new WaitForSeconds(setting.CooldownAfterShot);
            timer -= setting.CooldownAfterShot;

            settingIndex = (settingIndex + 1) % pattern.PatternSettings.Length;
        }

        yield return new WaitForSeconds(pattern.EndWait);

        _currentPatternIndex = (_currentPatternIndex + 1) % _patterns.Length;
        _onShotPattern = false;
    }
}
