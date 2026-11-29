using System;
using UnityEngine;

namespace EnemyService
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Elf _elfPrefab;
        [SerializeField] private Ork _orkPrefab;
        [SerializeField] private Dragon _dragonPrefab;

        [SerializeField] private Transform _elfTransform;
        [SerializeField] private Transform _orkTransform;
        [SerializeField] private Transform _dragonTransform;

        private int _elfSpawnCount;
        private int _orkSpawnCount;
        private int _dragonSpawnCount;

        private TEnemy SpawnEnemy<TEnemy>(TEnemy prefab, Transform spawnPointRef, ref int counter) where TEnemy : Enemy
        {
            Vector3 spawnPoint = spawnPointRef.position + Vector3.right * counter;
            TEnemy enemy = Instantiate(prefab, spawnPoint, Quaternion.Euler(0, 180, 0), spawnPointRef);
            counter++;
            return enemy;
        }
        public Elf CreateElf(ElfSettings settings)
        {
            Elf elf = SpawnEnemy(_elfPrefab, _elfTransform, ref _elfSpawnCount);
            elf.Initialize(settings);
            return elf;
        }

        public Ork CreateOrk(OrkSettings settings)
        {
            Ork ork = SpawnEnemy(_orkPrefab, _orkTransform, ref _orkSpawnCount);
            ork.Initialize(settings);
            return ork;
        }

        public Dragon CreateDragon(DragonSettings settings)
        {
            Dragon dragon = SpawnEnemy(_dragonPrefab, _dragonTransform, ref _dragonSpawnCount);
            dragon.Initialize(settings);
            return dragon;
        }

        public Enemy CreateEnemy(EnemySettings enemySettings)
        {
            switch (enemySettings)
            {
                case ElfSettings elfSettings:
                    return CreateElf(elfSettings);
                
                case OrkSettings orkSettings:
                    return CreateOrk(orkSettings);

                case DragonSettings dragonSettings:
                    return CreateDragon(dragonSettings);
            }

            throw new ArgumentException("Неизвестный тип настроек врага");
        }
    }
    
}
