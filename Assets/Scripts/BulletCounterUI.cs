using UnityEngine;
using TMPro;

/// <summary>
/// Displays on-screen how many bullets from the bullet pool are currently visible
/// to a given camera.
/// </summary>
public class BulletCounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bulletCountText;
    [SerializeField] private Camera targetCamera; // If null, uses Camera.main

    /// <summary>
    /// Assigns a default camera if none is specified.
    /// </summary>
    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    /// <summary>
    /// Updates the bullet counter text every frame.
    /// </summary>
    private void Update()
    {
        int count = CountVisibleBullets();
        bulletCountText.text = "Bullets: " + count;
    }

    /// <summary>
    /// Counts the number of active bullets that are visible within the camera’s viewport.
    /// </summary>
    private int CountVisibleBullets()
    {
        int visibleCount = 0;

        foreach (Bullet bullet in BulletPool.Instance.GetAllBullets())
        {
            if (!bullet.gameObject.activeSelf)
                continue;

            Vector3 viewportPos = targetCamera.WorldToViewportPoint(bullet.transform.position);

            bool isVisible =
                viewportPos.z > 0 &&            // must be in front of the camera
                viewportPos.x >= 0 && viewportPos.x <= 1 &&
                viewportPos.y >= 0 && viewportPos.y <= 1;

            if (isVisible)
                visibleCount++;
        }

        return visibleCount;
    }
}
