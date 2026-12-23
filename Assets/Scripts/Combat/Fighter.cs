using System.Collections.Generic;
using GameDevTV.Utils;
using Newtonsoft.Json.Linq;
using RPG.Attributes;
using RPG.Core;
using RPG.Movement;
using RPG.Saving;
using RPG.Stats;
using UnityEngine;

namespace RPG.Combat
{
    [RequireComponent(typeof(Mover))]
    [RequireComponent(typeof(ActionScheduler))]
    [RequireComponent(typeof(Animator))]
    public class Fighter : MonoBehaviour, IAction, IJsonSavable, IModifierProvider
    {
        private static readonly int StopAttackHash = Animator.StringToHash("stopAttack");
        private static readonly int AttackHash = Animator.StringToHash("attack");

        [SerializeField] private float timeBetweenAttacks = 1f;
        [SerializeField] private Transform rightHandTransform;
        [SerializeField] private Transform leftHandTransform;
        [SerializeField] private WeaponConfig defaultWeapon;
        private Animator _animator;
        private LazyValue<Weapon> _currentWeapon;
        private WeaponConfig _currentWeaponConfig;
        private Mover _mover;

        private Health _target;

        private float _timeSinceLastAttack = Mathf.Infinity;

        private void Awake()
        {
            _mover = GetComponent<Mover>();
            _animator = GetComponent<Animator>();
            _currentWeaponConfig = defaultWeapon;
            _currentWeapon = new LazyValue<Weapon>(SetupDefaultWeapon);
        }

        private void Start()
        {
            _currentWeapon.ForceInit();
        }

        private void Update()
        {
            _timeSinceLastAttack += Time.deltaTime;

            if (!_target) return;
            if (_target.IsDead())
            {
                _target = null;
                return;
            }

            if (!GetIsInRage(_target.transform))
            {
                _mover.MoveTo(_target.transform.position, 1f);
            }
            else
            {
                _mover.Cancel();
                AttackBehaviour();
            }
        }

        public void Cancel()
        {
            _animator.ResetTrigger(AttackHash);
            _animator.SetTrigger(StopAttackHash);
            _target = null;
            _mover.Cancel();
        }

        public JToken CaptureAsJToken()
        {
            return !_currentWeaponConfig ? JValue.CreateNull() : JToken.FromObject(_currentWeaponConfig.name);
        }

        public void RestoreFromJToken(JToken state)
        {
            var weaponName = state == null || state.Type == JTokenType.Null ? null : state.ToObject<string>();

            var weaponConfig = string.IsNullOrEmpty(weaponName) ? null : Resources.Load<WeaponConfig>(weaponName);
            if (!weaponConfig)
            {
                Debug.LogWarning(
                    $"Could not restore weapon '{weaponName}' from Resources; using the character's default weapon.",
                    this);
                weaponConfig = defaultWeapon;
            }

            EquipWeapon(weaponConfig);
        }

        public IEnumerable<float> GetAdditiveModifiers(Stat stat)
        {
            if (stat == Stat.Damage) yield return _currentWeaponConfig.GetWeaponDamage();
        }

        public IEnumerable<float> GetPercentageModifiers(Stat stat)
        {
            if (stat == Stat.Damage) yield return _currentWeaponConfig.GetPercentageBonus();
        }

        private Weapon SetupDefaultWeapon()
        {
            return AttachWeapon(defaultWeapon);
        }

        private void AttackBehaviour()
        {
            transform.LookAt(_target.transform);

            if (_timeSinceLastAttack > timeBetweenAttacks)
            {
                _animator.ResetTrigger(StopAttackHash);
                _animator.SetTrigger(AttackHash);
                _timeSinceLastAttack = 0;
            }
        }

        public void EquipWeapon(WeaponConfig weaponConfig)
        {
            _currentWeaponConfig = weaponConfig;
            _currentWeapon.value = AttachWeapon(weaponConfig);
        }

        private Weapon AttachWeapon(WeaponConfig weaponConfig)
        {
            return weaponConfig.Spawn(rightHandTransform, leftHandTransform, _animator);
        }

        public Health GetTarget()
        {
            return _target;
        }

        public WeaponConfig GetCurrentWeapon()
        {
            return _currentWeaponConfig;
        }

        // Animation Event
        private void Hit()
        {
            if (_target == null) return;

            if (_currentWeaponConfig == null) return;

            var damage = GetComponent<BaseStats>().GetStat(Stat.Damage);

            if (_currentWeapon.value != null) _currentWeapon.value.OnHit();

            if (_currentWeaponConfig.HasProjectile())
                _currentWeaponConfig.LaunchProjectile(rightHandTransform, leftHandTransform, _target, gameObject,
                    damage);
            else
                _target.TakeDamage(gameObject, damage);
        }

        private void Shoot()
        {
            Hit();
        }

        private bool GetIsInRage(Transform targetTransform)
        {
            return _currentWeaponConfig && targetTransform &&
                   Vector3.Distance(transform.position, targetTransform.position) <
                   _currentWeaponConfig.GetWeaponRange();
        }

        public void Attack(GameObject combatTarget)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            _target = combatTarget.GetComponent<Health>();
        }

        public bool CanAttack(GameObject combatTarget)
        {
            if (!combatTarget) return false;
            if (!GetComponent<Mover>().CanMoveTo(combatTarget.transform.position) &&
                !GetIsInRage(combatTarget.transform)) return false;
            var targetToTest = combatTarget.GetComponent<Health>();
            return targetToTest && !targetToTest.IsDead();
        }
    }
}