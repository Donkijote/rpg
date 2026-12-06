using UnityEngine;

namespace RPG.Combat
{
    public class Health : MonoBehaviour
    {
        [SerializeField] float health = 100f;

        public bool IsDead()
        {
            return health <= 0;
        }
        public void TakeDamage(float damage)
        {
            health = Mathf.Max(health - damage, 0);
            if (IsDead())
            {
                Die();
            }
        }
        private void Die()
        {
            // Handle death logic here (e.g., play animation, disable components, etc.)
            Debug.Log($"{gameObject.name} has died.");
        }
    }
}