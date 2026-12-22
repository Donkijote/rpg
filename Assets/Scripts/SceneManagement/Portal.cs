using System;
using System.Collections;
using System.Linq;
using RPG.Control;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace RPG.SceneManagement
{
    public class Portal : MonoBehaviour
    {
        [SerializeField] private int sceneToLoad = -1;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private DestinationIdentifier destination;
        [SerializeField] private float fadeOutTime = 0.5f;
        [SerializeField] private float fadeInTime = 1f;
        [SerializeField] private float fadeWaitTime = 0.5f;
        private NavMeshAgent _navMeshAgent;

        private GameObject _player;
        private PlayerController _playerController;

        private void Awake()
        {
            SetUpPlayer();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) StartCoroutine(Transition());
        }

        private IEnumerator Transition()
        {
            DontDestroyOnLoad(gameObject);

            var fader = FindAnyObjectByType<Fader>();
            var savingWrapper = FindAnyObjectByType<SavingWrapper>();
            _playerController.enabled = false;

            yield return fader.FadeOut(fadeOutTime);

            savingWrapper.Save();

            yield return SceneManager.LoadSceneAsync(sceneToLoad);
            SetUpPlayer();
            _playerController.enabled = false;

            savingWrapper.Load();

            var otherPortal = GetOtherPortal();
            UpdatePlayer(otherPortal);

            savingWrapper.Save();

            yield return new WaitForSeconds(fadeWaitTime);
            fader.FadeIn(fadeInTime);

            _playerController.enabled = true;
            Destroy(gameObject);
        }

        private void UpdatePlayer(Portal otherPortal)
        {
            _navMeshAgent.Warp(otherPortal.spawnPoint.position);
            _player.transform.rotation = otherPortal.spawnPoint.rotation;
        }

        private Portal GetOtherPortal()
        {
            return FindObjectsByType<Portal>().Where(portal => portal != this)
                .FirstOrDefault(portal => portal.destination == destination);
        }

        private void SetUpPlayer()
        {
            _player = GameObject.FindWithTag("Player");
            _playerController = _player.GetComponent<PlayerController>();
            _navMeshAgent = _player.GetComponent<NavMeshAgent>();
        }

        private enum DestinationIdentifier
        {
            A,
            B,
            C,
            D,
            E
        }
    }
}