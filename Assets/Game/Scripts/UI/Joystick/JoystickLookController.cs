using UnityEngine;
using Atomic.Entities;

namespace Game.UI
{
    public class JoystickLookController : IEntityInit<IGameUI>, IEntityTick<IGameUI>
    {
        private Joystick _lookPad;
        private IGameEntity _character;
        
        public void Init(IGameUI entity)
        {
            _lookPad = entity.GetLookPad();
            _character = entity.GetCharacter();
        }

        public void Tick(IGameUI entity, float deltaTime)
        {
            if (_lookPad.Direction != Vector2.zero)
            {
                var lookDirection = new Vector3(_lookPad.Direction.x, 0, _lookPad.Direction.y);
                _character.GetLookDirection().Value = lookDirection;
                _character.GetWeapon().Value.GetAttackRequest().Invoke(lookDirection);
            }
        }
    }
}