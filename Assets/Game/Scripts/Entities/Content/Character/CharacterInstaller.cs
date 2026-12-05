using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class CharacterInstaller : GameEntityInstaller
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
        private GameEntity _weapon;

        [SerializeField] 
        private TriggerEvents _pickupTrigger;
        
        public override void Install(IGameEntity character)
        {
           character.AddPlayerTag();
           character.AddRigidbody(_rigidbody);
           character.AddPosition(new InlineValue<Vector3>(() => character.GetRigidbody().position));
           character.AddTrigger(_pickupTrigger);
           character.AddWeapon(new Variable<IGameEntity>(_weapon));
           _weapon.WhenInstall(() => _weapon.GetAttackCommand()
               .AddCondition(_ => character.IsAliveTarget()));
           
           _moveInstaller.Install(character);
           _rotationInstaller.Install(character);
           _healthInstaller.Install(character);
           
           character.GetMoveCommand()
               .AddCondition((_, _) => character.HasAliveTag())
               .AddAction(character.MoveStep);
           
           character.AddBehaviour<CharacterFeetAnimBehaviour>();
           character.AddBehaviour<PickupBehaviour>();
        }
    }
}