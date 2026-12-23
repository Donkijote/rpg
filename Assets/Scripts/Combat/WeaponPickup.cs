using System.Collections;
using RPG.Attributes;
using RPG.Control;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace RPG.Combat
{
    [RequireComponent(typeof(Collider))]
    public class WeaponPickup : MonoBehaviour, IRaycastable
    {
        [FormerlySerializedAs("weapon")] [SerializeField]
        private WeaponConfig weaponConfig;

        [SerializeField] private float respawntime = 5f;
        [SerializeField] private float healthToRestore;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) Pickup(other.gameObject);
        }

        public bool HandleRaycast(PlayerController callingController)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.leftButton.isPressed)
                Pickup(callingController.gameObject);
            return true;
        }

        public CursorType GetCursorType()
        {
            return CursorType.Pickup;
        }

        private void Pickup(GameObject subject)
        {
            if (weaponConfig != null) subject.GetComponent<Fighter>().EquipWeapon(weaponConfig);

            if (healthToRestore > 0f) subject.GetComponent<Health>().Heal(healthToRestore);
            StartCoroutine(HideForSeconds(respawntime));
        }

        private IEnumerator HideForSeconds(float seconds)
        {
            ShowPickup(false);
            yield return new WaitForSeconds(seconds);
            ShowPickup(true);
        }

        private void ShowPickup(bool shouldShow)
        {
            GetComponent<Collider>().enabled = shouldShow;

            foreach (Transform child in transform)
            {
                if (child.childCount == 0) continue;
                child.GetChild(0).gameObject.SetActive(shouldShow);
            }
        }
    }
}