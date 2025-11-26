using UnityEngine;

/// <summary>
/// Provides static helper methods to spawn bullets in different shot patterns.
/// </summary>
public static class ShotAttack
{
    /// <summary>
    /// Spawns a single bullet at a given origin with a specified velocity.
    /// </summary>
    public static void SimpleShot(Vector2 origin, Vector2 velocity)
    {
        Bullet bullet = BulletPool.Instance.RequestBullet();
        bullet.transform.position = origin;
        bullet.Velocity = velocity;
    }

    /// <summary>
    /// Shoots multiple bullets evenly spaced in a 360-degree radial pattern.
    /// Supports angle and phase offsets.
    /// </summary>
    public static void RadialShot(Vector2 origin, Vector2 aimDirection, RadialShotSettings settings)
    {
        float angleBetweenBullets = 360f / settings.NumberOfBullets;

        if (settings.AngleOffset != 0f || settings.PhaseOffset != 0f)
            aimDirection = aimDirection.Rotate(settings.AngleOffset + (settings.PhaseOffset * angleBetweenBullets));

        for (int i = 0; i < settings.NumberOfBullets; i++)
        {
            float bulletDirectionAngle = angleBetweenBullets * i;

            Vector2 bulletDirection = aimDirection.Rotate(bulletDirectionAngle);
            SimpleShot(origin, bulletDirection * settings.BulletSpeed);
        }
    }
}
