using UnityEngine;

public class Bullet : MonoBehaviour
{
    private const float MAX_LIFE_TIME = 3f;
    private float _lifetime = 0f;

    public Vector2 Velocity;

    // Update is called once per frame
    private void Update()
    {
        transform.position += (Vector3)Velocity * Time.deltaTime;
        _lifetime += Time.deltaTime;

        if (_lifetime > MAX_LIFE_TIME)
            Disable();
    }

    private void Disable ()
    {
        _lifetime = 0f;
        gameObject.SetActive(false);
    }
}
