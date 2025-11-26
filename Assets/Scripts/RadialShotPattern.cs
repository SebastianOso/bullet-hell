using UnityEngine;

/// <summary>
/// ScriptableObject that defines a full radial shot pattern, including repetitions,
/// wait times, and a sequence of RadialShotSettings.
/// </summary>
[CreateAssetMenu(menuName = "BulletHell System/Radial Shot Pattern")]
public class RadialShotPattern : ScriptableObject
{
    public int Repetitions;
    public float StartWait = 0f;
    public float EndWait = 0f;
    public RadialShotSettings[] PatternSettings;
}
