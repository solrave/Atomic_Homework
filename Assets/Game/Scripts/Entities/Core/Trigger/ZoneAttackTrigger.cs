using System;
using System.Collections.Generic;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class ZoneAttackTrigger : MonoBehaviour
    {
        [SerializeField]
        private List<GameEntity> _enemies;

        [SerializeField]
        private TriggerEvents _trigger;

        private void Start()
        {
            _trigger.OnEntered += this.OnTriggerEntered;
            _trigger.OnExited += this.OnTriggerExited;
        }

        private void OnDestroy()
        {
            _trigger.OnEntered -= this.OnTriggerEntered;
            _trigger.OnExited -= this.OnTriggerExited;
        }
        
        private void OnTriggerEntered(Collider target)
        {
            foreach (var enemy in _enemies)
            {
                enemy.SetTarget(target);
            }
        }

        private void OnTriggerExited(Collider target)
        {
            foreach (var enemy in _enemies)
            {
                enemy.ReleaseTarget(target);
            }
        }
    }
}