using UnityEngine;

/// <summary>
/// Represents a bullet in the scene. It moves using a velocity vector and
/// automatically disables itself after a maximum lifetime.
/// </summary>
public class Bullet : MonoBehaviour
{
    private const float MAX_LIFE_TIME = 3f;
    private float _lifetime = 0f;

    /// <summary>
    /// Current velocity of the bullet in world units per second.
    /// This value must be assigned externally when the bullet is spawned.
    /// </summary>
    public Vector2 Velocity;

    /// <summary>
    /// Moves the bullet every frame using its velocity and checks
    /// whether it has exceeded its maximum lifetime.
    /// </summary>
    private void Update()
    {
        transform.position += (Vector3)Velocity * Time.deltaTime;
        _lifetime += Time.deltaTime;

        if (_lifetime > MAX_LIFE_TIME)
            Disable();
    }

    /// <summary>
    /// Resets the bullet lifetime and disables the GameObject,
    /// returning it to the pool.
    /// </summary>
    private void Disable()
    {
        _lifetime = 0f;
        gameObject.SetActive(false);
    }
}
