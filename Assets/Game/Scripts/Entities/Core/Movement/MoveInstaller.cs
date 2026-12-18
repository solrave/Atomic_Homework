using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class MoveInstaller : IEntityInstaller<IGameEntity>
    {
        [SerializeField]
        private float _moveSpeed;
        
        [SerializeField]
        private Const<float> _moveDuration;
        
        public void Install(IGameEntity entity)
        {
            entity.AddMoveDuration(_moveDuration);
            entity.AddMoveTime(new Variable<float>(-_moveDuration));
            entity.AddMoveSpeed(new Variable<float>(_moveSpeed));
            entity.AddSpeedMultiplier(new FloatMulExpression());
            
            entity.AddMoveRequest(new Request<Vector3>());
            entity.AddMoveCommand(new Command<Vector3, float>());
            entity.GetMoveCommand()
                .AddCondition((moveDirection, _) => moveDirection != Vector3.zero)
                .AddAction((_, _) => entity.GetMoveTime().Value = Time.time);
            
            entity.AddBehaviour<MoveBehaviour>();
        }
    }
}