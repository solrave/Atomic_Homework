using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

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
            
            zombie.GetMoveCommand()
                .AddCondition((_, _) => zombie.HasAliveTag())
                .AddCondition((_, _) => !zombie.GetWeapon().Value.GetAttackInProgress().Value)
                .AddCondition((_, _) => !zombie.GetHitStunned().Value)
                .AddAction(zombie.MoveStep);

            zombie.GetAttackCommand()
                .AddCondition(_ => zombie.HasAliveTag())
                .AddAction(direction 
                    => zombie.GetWeapon().Value.GetAttackRequest().Invoke(direction));
            
            zombie.AddBehaviour<ZombieAIBehaviour>();
        }
    }
}