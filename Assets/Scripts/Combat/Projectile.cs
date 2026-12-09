using RPG.Core;
using UnityEngine;

namespace RPG.Combat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 1f;

        Health target = null;

        private void Update()
        {
            if(target == null) return;

            transform.LookAt(GetAimLocation());
            transform.Translate(speed * Time.deltaTime * Vector3.forward);
        }

        public void SetTarget(Health target)
        {
            this.target = target;
        }

        private Vector3 GetAimLocation()
        {
            
            if(!target.TryGetComponent<CapsuleCollider>(out var targetCapsule)) return target.transform.position;

            return target.transform.position + Vector3.up *  targetCapsule.height / 2;
        }
    }
}
