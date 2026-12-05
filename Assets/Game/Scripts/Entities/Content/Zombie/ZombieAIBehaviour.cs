using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class ZombieAIBehaviour : IGameEntityInit, IGameEntityFixedTick
    {
        private IGameEntity _target;
        private float _attackDistance;
        
        public void Init(IGameEntity zombie)
        {
            _attackDistance = zombie.GetAttackDistance();
        }
        
        public void FixedTick(IGameEntity zombie, float deltaTime)
        {
            _target = zombie.GetTarget().Value;
            
            if (!_target.IsAliveTarget() || !zombie.IsAliveTarget()) return;
            
            var direction = _target.GetPosition().Value - zombie.GetPosition().Value;
            var flatDirection = new Vector3(direction.x, 0, direction.z);
            
            if (flatDirection.sqrMagnitude > _attackDistance * _attackDistance)
            {
                if (zombie.GetWeapon().Value.GetAttackInProgress().Value) 
                    return;
                
                zombie.GetMoveRequest().Invoke(flatDirection.normalized);
                zombie.GetLookDirection().Value = flatDirection.normalized;
            }
            else
            {
                zombie.GetLookDirection().Value = flatDirection.normalized;
                zombie.GetAttackRequest().Invoke(zombie.GetLookDirection().Value);
            }
        }
    }
}