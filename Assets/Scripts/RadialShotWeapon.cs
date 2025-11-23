using UnityEngine;
using System.Collections;
using System.Collections.Generic; 

public class RadialShotWeapon : MonoBehaviour
{
    [SerializeField] private RadialShotPattern[] _patterns; // ← varios patrones
    private int _currentPatternIndex = 0;

    private bool _onShotPattern = false;

    private void Update()
    {
        if (_onShotPattern) 
            return;

        StartCoroutine(RunPatternFor10Seconds());
    }

    private IEnumerator RunPatternFor10Seconds()
    {
        _onShotPattern = true;

        RadialShotPattern pattern = _patterns[_currentPatternIndex];

        // Verificación para evitar IndexOutOfRange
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

