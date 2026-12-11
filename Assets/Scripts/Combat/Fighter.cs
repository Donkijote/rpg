using Newtonsoft.Json.Linq;
using RPG.Core;
using RPG.Movement;
using RPG.Saving;
using System;
using UnityEngine;

namespace RPG.Combat
{
    [RequireComponent(typeof(Mover))]
    [RequireComponent(typeof(ActionScheduler))]
    [RequireComponent(typeof(Animator))]
    public class Fighter : MonoBehaviour, IAction, IJsonSavable
    {
        private static readonly int StopAttackHash = Animator.StringToHash("stopAttack");
        private static readonly int AttackHash = Animator.StringToHash("attack");

        [SerializeField] float timeBetweenAttacks = 1f;   
        [SerializeField] Transform rightHandTransform = null;
        [SerializeField] Transform leftHandTransform = null;
        [SerializeField] Weapon defaultWeapon = null;        

        Health target;
        Mover mover;
        Animator animator;
        Weapon currentWeapon = null;        

        float timeSinceLastAttack = Mathf.Infinity;

        private void Awake()
        {
            mover = GetComponent<Mover>();
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            if(currentWeapon == null)
            {                
                EquipWeapon(defaultWeapon);
            }
        }

        private void Update()
        {
            timeSinceLastAttack += Time.deltaTime;

            if (target == null) return;
            if (target.IsDead())
            {
                target = null;
                return;
            }

            if (!GetIsInRage())
            {
                mover.MoveTo(target.transform.position, 1f);
            }
            else
            {
                mover.Cancel();
                AttackBehaviour();
            }
        }

        private void AttackBehaviour()
        {
            transform.LookAt(target.transform);

            if (timeSinceLastAttack > timeBetweenAttacks)
            {
                animator.ResetTrigger(StopAttackHash);
                animator.SetTrigger(AttackHash);
                timeSinceLastAttack = 0;              
            }
        }

        public void EquipWeapon(Weapon weapon)
        {
            if(weapon == null) return;     
            currentWeapon = weapon;            
            weapon.Spawn(rightHandTransform, leftHandTransform, animator);
            Debug.Log(
                $"[EQUIP] " +
                $"GameObject: {gameObject.name} | " +
                $"Instance: {GetEntityId()} | " +
                $"Weapon: {currentWeapon?.name} | " +
                $"Frame: {Time.frameCount}"
            );
        }

        public Weapon GetCurrentWeapon()
        {
            return currentWeapon;
        }

        // Animation Event
        private void Hit()
        {            
            if(target == null) return;

            if (currentWeapon == null) return;

            if (currentWeapon.HasProjectile()) 
            {
                currentWeapon.LaunchProjectile(rightHandTransform, leftHandTransform, target);
            } else
            {
                target.TakeDamage(currentWeapon.GetWeaponDamage());
            }
        }

        private void Shoot()
        {
            Hit();
        }

        private bool GetIsInRage()
        {
            return currentWeapon != null && target != null && Vector3.Distance(transform.position, target.transform.position) < currentWeapon.GetWeaponRange();
        }

        public void Attack(GameObject combatTarget)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            target = combatTarget.GetComponent<Health>();
        }

        public bool CanAttack(GameObject combatTarget)
        {
            if (combatTarget == null) return false;
            Health targetToTest = combatTarget.GetComponent<Health>();
            return targetToTest != null && !targetToTest.IsDead();
        }

        public void Cancel()
        {
            animator.ResetTrigger(AttackHash);
            animator.SetTrigger(StopAttackHash);
            target = null;
            mover.Cancel();
        }

        public JToken CaptureAsJToken()
        {
            Debug.Log(
               $"[SAVE] " +
               $"GameObject: {gameObject.name} | " +
               $"Instance: {GetEntityId()} | " +
               $"Weapon: {currentWeapon?.name} | " +
               $"Frame: {Time.frameCount}"
           );
            return currentWeapon == null ? JValue.CreateNull() : JToken.FromObject(currentWeapon.name);
        }

        public void RestoreFromJToken(JToken state)
        {
            string weaponName = state == null || state.Type == JTokenType.Null ? null : state.ToObject<string>();

            Debug.Log(
              $"[RESTORE] " +
              $"GameObject: {gameObject.name} | " +
              $"Instance: {GetEntityId()} | " +
              $"Weapon: {weaponName} | " +
              $"Frame: {Time.frameCount}"
          );

            Weapon weapon = string.IsNullOrEmpty(weaponName) ? null : Resources.Load<Weapon>(weaponName);
            if (weapon == null)
            {
                Debug.LogWarning($"Could not restore weapon '{weaponName}' from Resources; using the character's default weapon.", this);
                weapon = defaultWeapon;
            }
            EquipWeapon(weapon);
        }
    }

}
