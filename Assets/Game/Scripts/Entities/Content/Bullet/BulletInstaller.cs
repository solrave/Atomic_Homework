using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using Event = Atomic.Elements.Event;

namespace Game
{
    public class BulletInstaller : GameEntityInstaller
    {
        [Header("Core---------------------")] 
        [SerializeField, Min(0)] 
        private int _damage;

        [SerializeField]
        private float _speed;
        
        [SerializeField]
        private Transform _transform;
        
        [SerializeField] 
        private TriggerEvents _trigger;
        
        [Header("SphereCast ------------------------")] 
        
        [SerializeField]
        private float _sphereCastRadius;

        [SerializeField]
        private LayerMask _layerMask;
        
        [SerializeField]
        private DownTimer _lifeTime;
        
        public override void Install(IGameEntity bullet)
        {
            bullet.AddMoveSpeed(new Variable<float>(_speed));
            bullet.AddTransform(_transform);
            bullet.AddPosition(new InlineValue<Vector3>(() => bullet.GetTransform().position));
            bullet.AddLifeTime(_lifeTime);
            bullet.AddDamage(new Variable<int>(_damage));
            bullet.AddTrigger(_trigger);
            bullet.AddSphereCastRadius(_sphereCastRadius);
            bullet.AddLayerMask(_layerMask);
            bullet.AddDespawnEvent(new Event());

            bullet.WhenTick( time=>
            {
                var direction = bullet.GetTransform().rotation * Vector3.forward;
                bullet.CheckHit(direction, time);
                bullet.TransformMoveStep(direction, time);
            });
            
            bullet.AddBehaviour<BulletLifeTimeBehaviour>();
        }
    }
}