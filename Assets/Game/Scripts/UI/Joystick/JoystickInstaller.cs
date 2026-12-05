using Atomic.Entities;
using UnityEngine;

namespace Game.UI
{
    public class JoystickInstaller : SceneEntityInstaller<IGameUI>
    {
        [SerializeField]
        private Joystick _movePad;
        
        [SerializeField]
        private Joystick _lookPad;

        [SerializeField]
        private GameEntity _character;
        
        public override void Install(IGameUI entity)
        {
            entity.AddMovePad(_movePad);
            entity.AddLookPad(_lookPad);
            entity.AddCharacter(_character);
            entity.AddBehaviour<JoystickMoveController>();
            entity.AddBehaviour<JoystickLookController>();
        }
    }
}