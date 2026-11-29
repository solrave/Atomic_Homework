using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game
{
    public class HandInstaller : GameEntityInstaller
    {
        private readonly AttackInstaller _attackInstaller = new();
        
        [SerializeField] 
        private TriggerEvents _trigger;
        
        [SerializeField]
        private Cooldown _cooldown;

        [SerializeField] 
        private DownTimer _hitDelay;

        [SerializeField] 
        private int _damage;
        
        [SerializeField]
        private SphereCastInstaller _sphereCastInstaller;
        
        public override void Install(IGameEntity hand)
        {
           _attackInstaller.Install(hand);
           _sphereCastInstaller.Install(hand);

           hand.AddTrigger(_trigger);
           hand.AddDamage(new Variable<int>(_damage));
           
           hand.AddBehaviour(new HandAttackDelay(_hitDelay));

           hand.GetAttackCommand()
               .AddCondition(_ => _cooldown.IsCompleted())
               .AddAction(_ => _cooldown.ResetTime())
               .AddAction(_ => _hitDelay.Start());
           
           hand.WhenTick(_cooldown.Tick);
           hand.WhenTick(_hitDelay.Tick);
        }
    }
}