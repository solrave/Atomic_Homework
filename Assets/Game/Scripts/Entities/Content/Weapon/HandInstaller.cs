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
           
           hand.AddBehaviour(new HandAttackBehaviour(_hitDelay));
           
           hand.GetAttackCondition().Add(() => _cooldown.IsCompleted());
           
           hand.GetAttackAction().Add(_ => _cooldown.ResetTime());
           hand.GetAttackAction().Add(_ => _hitDelay.Start());
           
           hand.WhenTick(_cooldown.Tick);
           hand.WhenTick(_hitDelay.Tick);
        }
    }
}