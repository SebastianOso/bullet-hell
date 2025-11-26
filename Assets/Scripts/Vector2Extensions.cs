using UnityEngine;

/// <summary>
/// Adds helper methods to Vector2, including rotation in degrees.
/// </summary>
public static class Vector2Extensions
{
    /// <summary>
    /// Rotates a Vector2 by a specified number of degrees around the Z axis.
    /// </summary>
    public static Vector2 Rotate(this Vector2 originalVector, float rotateAngleInDegrees)
    {
        Quaternion rotation = Quaternion.AngleAxis(rotateAngleInDegrees, Vector3.forward);
        return rotation * originalVector;
    }
}
