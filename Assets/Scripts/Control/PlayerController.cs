using RPG.Attributes;
using RPG.Combat;
using RPG.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPG.Control
{
    [RequireComponent(typeof(Mover))]
    [RequireComponent(typeof(Fighter))]
    [RequireComponent(typeof(Health))]
    public class PlayerController : MonoBehaviour
    {

        Health health;

        private void Start()
        {
            health = GetComponent<Health>();
        }

        private void Update()
        {
            if(health.IsDead()) return;
            if(IntereactWithCombat()) return; 
            if (InteractWithMovement()) return;
        }

        private bool IntereactWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetRay());

            foreach (RaycastHit hit in hits)
            {
                if (!hit.transform.TryGetComponent<CombatTarget>(out CombatTarget target)) continue;
                if (!GetComponent<Fighter>().CanAttack(target.gameObject)) continue;
                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    GetComponent<Fighter>().Attack(target.gameObject);
                }
                return true;
            }
            return false;
        }

        private bool InteractWithMovement()
        {
            if (Physics.Raycast(GetRay(), out RaycastHit hit))
            {                

                if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.leftButton.isPressed)
                {
                    GetComponent<Mover>().StartMoveAction(hit.point, 1f);
                }
                return true;
            }
            return false;
        }    

        private static Ray GetRay()
        {
            return Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        }
    }
}
