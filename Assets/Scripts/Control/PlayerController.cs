using UnityEngine;
using UnityEngine.InputSystem;
using RPG.Movement;

namespace RPG.Control
{
    [RequireComponent(typeof(Mover))]
    public class PlayerController : MonoBehaviour
    {

        void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.leftButton.isPressed)
            {
                MoveToCursor();
            }
        }

        private void MoveToCursor()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GetComponent<Mover>().MoveTo(hit.point);
            }
        }
    }
}
