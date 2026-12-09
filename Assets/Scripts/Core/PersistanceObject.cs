using System;
using UnityEngine;

namespace RPG.Core
{
    public class PersistanceObject : MonoBehaviour
    {
        [SerializeField] GameObject persistenceObjectPrefab;

        static bool hasSpawned = false;

        private void Awake()
        {            
            GameObject spawner = GameObject.FindWithTag("Respawn");
            if (hasSpawned && spawner != null) return;

            SpawnPersistentObjects();

            hasSpawned = true;            

        }

        private void SpawnPersistentObjects()
        {
            GameObject persistentObject = Instantiate(persistenceObjectPrefab);
            DontDestroyOnLoad(persistentObject);
        }
    }
}
