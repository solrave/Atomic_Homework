using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class AttackBehaviour : IGameEntityInit, IGameEntityTick
    {
        private IRequest<Vector3> _request;
        private ICommand<Vector3> _command;
        
        public void Init(IGameEntity entity)
        {
            _request = entity.GetAttackRequest();
            _command = entity.GetAttackCommand();
        }

        public void Tick(IGameEntity entity, float deltaTime)
        {
            if (_request.Consume(out var direction))
                _command.Invoke(direction);
        }
    }
}