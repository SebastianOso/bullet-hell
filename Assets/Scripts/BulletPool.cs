using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages a pool of reusable Bullet objects to avoid expensive instantiation.
/// Provides access through a singleton pattern.
/// </summary>
public class BulletPool : MonoBehaviour
{
    private static BulletPool _instance;

    /// <summary>
    /// Singleton instance of the BulletPool. Logs an error if missing.
    /// </summary>
    public static BulletPool Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("BulletPool Instance missing");
            return _instance;
        }
    }

    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private int _initialPoolSize = 10;

    private List<Bullet> _bulletPool = new List<Bullet>();

    /// <summary>
    /// Initializes the singleton and creates the initial pool of bullets.
    /// </summary>
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            _instance = this;
        }

        AddBulletsToPool(_initialPoolSize);
    }

    /// <summary>
    /// Adds a number of bullets to the internal pool and disables them.
    /// </summary>
    private void AddBulletsToPool(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Bullet bullet = Instantiate(_bulletPrefab);
            bullet.gameObject.SetActive(false);
            _bulletPool.Add(bullet);
            bullet.transform.parent = transform;
        }
    }

    /// <summary>
    /// Returns an available bullet from the pool. 
    /// If none are available, expands the pool.
    /// </summary>
    public Bullet RequestBullet()
    {
        for (int i = 0; i < _bulletPool.Count; i++)
        {
            if (!_bulletPool[i].gameObject.activeSelf)
            {
                _bulletPool[i].gameObject.SetActive(true);
                return _bulletPool[i];
            }
        }

        AddBulletsToPool(1);
        _bulletPool[_bulletPool.Count - 1].gameObject.SetActive(true);
        return _bulletPool[_bulletPool.Count - 1];
    }

    /// <summary>
    /// Returns a list containing all bullets in the pool.
    /// </summary>
    public List<Bullet> GetAllBullets()
    {
        return _bulletPool;
    }
}
