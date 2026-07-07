using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private List<GameObject> _enemies = new List<GameObject>();

    [SerializeField]
    private Enemy[] _enemyPrefabs;

    [SerializeField]
    private float _spawnTime;

    private int _wave = 1;

    private void Start()
    {  
        InvokeRepeating(nameof(SpawnWave), 0f, _spawnTime);
    }

    private void SpawnWave()
    {
        var budget = _wave * 10;
        
        var possibleEnemies = _enemyPrefabs.Where(e => e.Difficuly <= budget).ToArray();
        var enemyToSpawn = possibleEnemies[Random.Range(0, possibleEnemies.Count())];
        var numberOfEnemiesToSpawn = budget / enemyToSpawn.Difficuly;

        for (int i = 0; i < numberOfEnemiesToSpawn; i++)
        {
            _enemies.Add(Instantiate(enemyToSpawn.gameObject));            
        }
    }
}
