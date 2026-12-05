using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using Event = Atomic.Elements.Event;

namespace Game
{
    public class BulletInstaller : GameEntityInstaller
    {
        [Header("CORE==============================")]
        [SerializeField]
        private Transform _transform;
        
        [SerializeField] 
        private MoveInstaller _moveInstaller;
        
        [SerializeField] 
        private TriggerEvents _trigger;
        [Header("====================================")]
        
        [Header("Damage")] 
        
        [SerializeField, Min(0)] 
        private int _damage;
        
        [Header("SphereCast")] 
        
        [SerializeField]
        private float _sphereCastRadius;

        [SerializeField]
        private LayerMask _layerMask;
        
        [SerializeField]
        private DownTimer _lifeTime;
        
        public override void Install(IGameEntity bullet)
        {
           _moveInstaller.Install(bullet);
            bullet.AddTransform(_transform);
            bullet.AddPosition(new InlineValue<Vector3>(() => bullet.GetTransform().position));
            bullet.AddLifeTime(_lifeTime);
            bullet.AddDamage(new Variable<int>(_damage));
            bullet.AddTrigger(_trigger);
            bullet.AddSphereCastRadius(_sphereCastRadius);
            bullet.AddLayerMask(_layerMask);
            bullet.AddDespawnEvent(new Event());

            bullet.GetMoveCommand()
                .AddAction(bullet.CheckHit)
                .AddAction(bullet.TransformMoveStep);
           
            bullet.WhenFixedTick(_ => bullet.GetMoveRequest().Invoke(bullet.GetTransform().rotation * Vector3.forward));
            
            bullet.AddBehaviour<BulletLifeTimeBehaviour>();
        }
    }
}