using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] Vector3 _spawnPos;
    [SerializeField] List<GameObject> _items;
    [SerializeField] float _timeToSpawn;
    float _currentTime = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        _currentTime += Time.deltaTime;

        if (_currentTime > _timeToSpawn)
        {
            _currentTime = 0;
            SpawnObstacle();
        }
    }

    private void SpawnObstacle()
    {
        Instantiate(_items[Random.Range(0, _items.Count)], _spawnPos, transform.rotation);
    }
}
