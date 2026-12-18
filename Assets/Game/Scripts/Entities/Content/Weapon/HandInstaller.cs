using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class HandInstaller : GameEntityInstaller
    {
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
            hand.AddTransform(this.transform);
            hand.AddHitDelay(_hitDelay);
            hand.AddBehaviour<HandAttackBehaviour>();
            
           _sphereCastInstaller.Install(hand);

           hand.AddDamage(new Variable<int>(_damage));
           hand.AddPosition(new InlineValue<Vector3>(() => this.transform.position));
           
           hand.GetAttackCommand()
               .AddAction(hand.ApplyHit);
        }
    }
}