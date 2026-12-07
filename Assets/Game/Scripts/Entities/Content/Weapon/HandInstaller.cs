using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using UnityEngine.Rendering;
using Event = Atomic.Elements.Event;

namespace Game
{
    public class HandInstaller : GameEntityInstaller
    {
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
            hand.AddAttackRequest(new Request<Vector3>());
            hand.AddAttackCommand(new Command<Vector3>());
            hand.AddAttackStartedEvent(new Event());
            hand.AddTransform(this.transform);
            hand.AddAttackInProgress(new InlineValue<bool>(()=> _hitDelay.IsStarted()));
            
            hand.AddBehaviour(new HandAttackBehaviour(_hitDelay));
            
           _sphereCastInstaller.Install(hand);

           hand.AddDamage(new Variable<int>(_damage));
           hand.AddPosition(new InlineValue<Vector3>(() => this.transform.position));
           
           hand.GetAttackCommand()
               .AddCondition(_ => _cooldown.IsCompleted())
               .AddAction(_ => _cooldown.ResetTime())
               .AddAction(hand.ApplyHit);

           hand.WhenTick(_cooldown.Tick);
        }
    }
}