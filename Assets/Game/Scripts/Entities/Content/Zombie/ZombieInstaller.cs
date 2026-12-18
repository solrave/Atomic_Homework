using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using Event = Atomic.Elements.Event;

namespace Game
{
    public class ZombieInstaller : GameEntityInstaller
    {
        [Header("CORE==============================")]
        [SerializeField]
        private Rigidbody _rigidbody;
        
        [SerializeField] 
        private MoveInstaller _moveInstaller;
        
        [SerializeField] 
        private RotationInstaller _rotationInstaller;

        [SerializeField]
        private HealthInstaller _healthInstaller;
        [Header("====================================")]
        
        [SerializeField]
        private float _attackDistance;
        
        [SerializeField]
        private GameEntity _weapon;

        [SerializeField] 
        private Cooldown _cooldown;
        
        private readonly AttackInstaller _attackInstaller = new();
        
        public override void Install(IGameEntity zombie)
        {
            zombie.AddEnemyTag();
            zombie.AddRigidbody(_rigidbody);
            zombie.AddPosition(new InlineValue<Vector3>(() => zombie.GetRigidbody().position));
            zombie.AddTarget(new Variable<IGameEntity>());
            zombie.AddAttackDistance(_attackDistance);

            zombie.AddWeapon(new Variable<IGameEntity>(_weapon));
           _weapon.WhenInstall(() => _weapon.GetAttackCommand()
               .AddCondition(_ => zombie.IsAliveTarget()));
           
            _moveInstaller.Install(zombie);
            _rotationInstaller.Install(zombie);
            _healthInstaller.Install(zombie);
            _attackInstaller.Install(zombie);
            
            zombie.AddAttackInProgress(new InlineValue<bool>(()
                =>zombie.GetWeapon().Value.GetHitDelay().IsStarted()));
            zombie.AddAttackStartedEvent(new Event());
            
            zombie.GetMoveCommand()
                .AddCondition((_, _) => zombie.HasAliveTag())
                .AddCondition((_, _) => !zombie.GetAttackInProgress().Value)
                .AddCondition((_, _) => !zombie.GetHitStunned().Value)
                .AddAction(zombie.RigidbodyMoveStep);

            zombie.GetAttackCommand()
                .AddCondition(_ => zombie.HasAliveTag())
                .AddCondition(_ => _cooldown.IsCompleted())
                .AddAction(direction
                    => zombie.GetWeapon().Value.GetAttackRequest().Invoke(direction))
                .AddAction(_ => zombie.GetAttackStartedEvent().Invoke())
                .AddAction(_ => _cooldown.ResetTime());
            
            zombie.AddBehaviour<ZombieAIBehaviour>();
            zombie.WhenTick(_cooldown.Tick);
        }
    }
}