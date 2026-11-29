using System.Collections.Generic;
using UnityEngine;

namespace EnemyService
{
    public class EnemyExample : MonoBehaviour
    {
        [SerializeField] private int _countEnemy;
        [SerializeField] private ElfSettings[] _elfSettings;
        [SerializeField] private OrkSettings[] _orkSettings;
        [SerializeField] private DragonSettings[] _dragonSettings;
        [SerializeField] private EnemySpawner _spawner;
        private List<EnemySettings> _settings = new List<EnemySettings>();

        private void Start()
        {
            _settings.AddRange(_elfSettings);
            _settings.AddRange(_orkSettings);
            _settings.AddRange(_dragonSettings);

            for (int i = 0; i < _countEnemy; i++)
            {
                EnemySettings randomSettings = GetRandomSettings(_settings.ToArray());
                Enemy enemy = _spawner.CreateEnemy(randomSettings);
                ShowInfo(enemy);
            }
        }
        
        private T GetRandomSettings<T>(T[] settings)
        {
            int randomIndex = Random.Range(0, settings.Length);
            return settings[randomIndex];
        }
        
        private void ShowInfo(Enemy enemy) => Debug.Log($"у {enemy.name} {enemy.Health} жизней, {enemy.Mana} маны, и ловкость {enemy.Agility}");
    }
}
    

