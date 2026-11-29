using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class MoveBehaviour : IGameEntityFixedTick, IGameEntityInit
    {
        private IRequest<Vector3> _request;
        private ICommand<Vector3, float> _moveCommand;

        public void Init(IGameEntity entity)
        {
            _request = entity.GetMoveRequest();
            _moveCommand = entity.GetMoveCommand();
        }

        public void FixedTick(IGameEntity entity, float deltaTime)
        {
            if (_request.Consume(out var moveDirection))
                _moveCommand.Invoke(moveDirection, deltaTime);
            
            // if (!_request.Consume(out var moveDirection)
            //     || moveDirection == Vector3.zero
            //     || !_condition.Invoke(moveDirection)) return;
            
            // entity.GetMoveTime().Value = Time.time;
            // _action.Invoke(moveDirection, deltaTime);
            // _event.Invoke(moveDirection);
        }
    }
}