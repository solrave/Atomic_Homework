using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using Event = Atomic.Elements.Event;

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

        private AttackInstaller _attackInstaller = new();
        
        public override void Install(IGameEntity character)
        {
           character.AddPlayerTag();
           character.AddRigidbody(_rigidbody);
           character.AddPosition(new InlineValue<Vector3>(() => character.GetRigidbody().position));
           character.AddTrigger(_pickupTrigger);
           character.AddSpeedMultiplier(new FloatMulExpression());
           character.AddEffects(new ReactiveList<Effect>());
           character.AddBehaviour<EffectRunner>();
           _attackInstaller.Install(character);
           
           character.AddWeapon(new Variable<IGameEntity>(_weapon));
           _weapon.WhenInstall(() => _weapon.GetAttackCommand()
               .AddCondition(_ => character.IsAliveTarget()));
           
           _moveInstaller.Install(character);
           _rotationInstaller.Install(character);
           _healthInstaller.Install(character);
           
           character.AddAttackStartedEvent(new Event());
           
           
           character.GetMoveCommand()
               .AddCondition((_, _) => character.HasAliveTag())
               .AddAction(character.MoveStep);
           
           character.GetAttackCommand()
               .AddCondition((_) => character.HasAliveTag())
               .AddAction(character.GetWeapon().Value.GetAttackCommand().Invoke)
               .AddAction(_ => character.GetAttackStartedEvent().Invoke());
           
           character.AddBehaviour<CharacterFeetAnimBehaviour>();
           character.AddBehaviour<PickupBehaviour>();
           character.AddBehaviour<AttackBehaviour>();
        }
    }
}