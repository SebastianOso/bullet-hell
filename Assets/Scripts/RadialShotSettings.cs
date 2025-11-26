using UnityEngine;

/// <summary>
/// Defines the configuration for a single radial shooting step within a pattern.
/// </summary>
[System.Serializable]
public class RadialShotSettings
{
    [Header("Base Settings")]
    public int NumberOfBullets = 5;
    public float BulletSpeed = 10f;
    public float CooldownAfterShot;

    [Header("Offsets")]
    [Range(-1f, 1f)] public float PhaseOffset = 0f;
    [Range(-180f, 180f)] public float AngleOffset;
}
