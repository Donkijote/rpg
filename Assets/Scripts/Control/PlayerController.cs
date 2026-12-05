using RPG.Combat;
using RPG.Movement;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.Image;

namespace RPG.Control
{
    [RequireComponent(typeof(Mover))]
    [RequireComponent(typeof(Fighter))]
    public class PlayerController : MonoBehaviour
    {

        void Update()
        {
            IntereactWithCombat(); 
            InteractWithMovement();
        }

        private void IntereactWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetRay());

            foreach (RaycastHit hit in hits)
            {
                if (!hit.transform.TryGetComponent<CombatTarget>(out var target)) continue;
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    GetComponent<Fighter>().Attack(target.gameObject);
                }
            }
        }

        private void InteractWithMovement()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.leftButton.isPressed)
            {
                MoveToCursor();
            }
        }

        private void MoveToCursor()
        {

            if (Physics.Raycast(GetRay(), out RaycastHit hit))
            {
                GetComponent<Mover>().MoveTo(hit.point);
            }
        }

        private static Ray GetRay()
        {
            return Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        }
    }
}
