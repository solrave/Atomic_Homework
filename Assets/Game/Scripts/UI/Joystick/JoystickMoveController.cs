using Atomic.Entities;
using UnityEngine;

namespace Game.UI
{
    public class JoystickMoveController : IEntityInit<IGameUI>, IEntityTick<IGameUI>
    {
        private Joystick _movePad;
        private IGameEntity _character;

        public void Init(IGameUI entity)
        {
            _movePad = entity.GetMovePad();
            _character = entity.GetCharacter();
        }

        public void Tick(IGameUI entity, float deltaTime)
        {
            if (_movePad.Direction != Vector2.zero)
            {
                var moveDirection = new Vector3(_movePad.Direction.x, 0, _movePad.Direction.y);
                _character.GetMoveRequest().Invoke(moveDirection);
            }
        }
    }
}