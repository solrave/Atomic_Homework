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
        
        private DownTimer _hitStun = new DownTimer(0.4f);

        public void Install(IGameEntity entity)
        {
            entity.AddDamageableTag();
            entity.AddAliveTag();
            entity.AddMaxHealth(new Const<float>(_maxHealth));
            entity.AddCurrentHealth(new ReactiveVariable<float>(_maxHealth));
            entity.AddHitCollider(_hitCollider);
            entity.AddHitStunned(new InlineValue<bool>(() => _hitStun.IsStarted()));
            
            entity.AddTakeDamageRequest(new Request<float>());
            entity.AddTakeDamageCommand(new Command<float>());
            
            entity.GetTakeDamageCommand()
                .AddCondition(_ => entity.HasDamageableTag())
                .AddCondition(_ => entity.HasAliveTag())
                .AddCondition(damage => damage > 0)
                .AddAction(entity.TakeDamage)
                .AddAction(_ => _hitStun.Start());
            
            entity.AddBehaviour<TakeDamageBehaviour>();
            entity.AddBehaviour<DeathBehaviour>();

            entity.WhenTick(_hitStun.Tick);
        }
    }
}