using UnityEngine;
using TMPro;

public class BulletCounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bulletCountText;
    [SerializeField] private Camera targetCamera; // si es nulo, usa la main camera

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void Update()
    {
        int count = CountVisibleBullets();
        bulletCountText.text = "Bullets: " + count;
    }

    private int CountVisibleBullets()
    {
        int visibleCount = 0;

        foreach (Bullet bullet in BulletPool.Instance.GetAllBullets())
        {
            if (!bullet.gameObject.activeSelf)
                continue;

            Vector3 viewportPos = targetCamera.WorldToViewportPoint(bullet.transform.position);

            bool isVisible =
                viewportPos.z > 0 &&            // delante de la cámara
                viewportPos.x >= 0 && viewportPos.x <= 1 &&
                viewportPos.y >= 0 && viewportPos.y <= 1;

            if (isVisible)
                visibleCount++;
        }

        return visibleCount;
    }
}
