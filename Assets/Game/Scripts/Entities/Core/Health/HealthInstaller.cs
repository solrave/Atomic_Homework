using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class HealthInstaller : IEntityInstaller<IGameEntity>
    {
        [SerializeField] 
        private int _maxHealth;

        [SerializeField]
        private Collider _hitCollider;
        

        public void Install(IGameEntity entity)
        {
            entity.AddDamageableTag();
            entity.AddAliveTag();
            entity.AddMaxHealth(new Const<float>(_maxHealth));
            entity.AddCurrentHealth(new ReactiveVariable<float>(_maxHealth));
            entity.AddHitCollider(_hitCollider);
            
            entity.AddTakeDamageRequest(new Request<float>());
            entity.AddTakeDamageCommand(new Command<float>());
            
            entity.GetTakeDamageCommand()
                .AddCondition(_ => entity.HasDamageableTag())
                .AddCondition(_ => entity.HasAliveTag())
                .AddCondition(damage => damage > 0)
                .AddAction(entity.TakeDamage);
            
            entity.AddBehaviour<TakeDamageBehaviour>();
            entity.AddBehaviour<DeathBehaviour>();
            entity.AddBehaviour<DamageStunBehaviour>();
        }
    }
}